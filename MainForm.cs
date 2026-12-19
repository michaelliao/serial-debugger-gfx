using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Threading.Channels;

namespace SerialDebugger
{
    public partial class MainForm : Form
    {
        // Screen layout of hdmi_text_ddr: 80 x 25 cells, 2 bytes per cell
        // ({ASCII, color index} in ascending address order).
        private const int COLS = 80;
        private const int ROWS = 25;
        private const byte BLANK_CHAR = 0x20;
        private const byte DEFAULT_COLOR = 0x70;   // BG = 7, FG = 0

        // Graphics mode of hdmi_display_ddr: 640 x 480 pixels, 3 bytes per
        // pixel (R, G, B in ascending address order), row by row.
        private const int GFX_WIDTH = 640;
        private const int GFX_HEIGHT = 480;

        // UART protocol of hdmi_display_ddr (rtl/uart_cmd.sv).
        private const byte OP_WRITE = 0x02;
        private const byte OP_SET_FB = 0x03;
        private const byte OP_SET_LINE = 0x04;
        private const byte OP_SET_MODE = 0x05;
        private const byte OP_PLAY = 0x06;
        private const byte OP_SET_CURSOR = 0x07;
        private const byte MODE_TEXT = 0x00;
        private const byte MODE_GRAPHICS = 0x01;
        private const byte RESP_OK = 0x00;
        private const int BLOCK_BYTES = 64;
        // F* replies mean the frame was lost on the wire: CRC mismatch
        // (FF) or a partial command (FE). The command is resent up to
        // MAX_ATTEMPTS times in total; anything else (01 = bad argument,
        // 03 = DDR stall) fails right away.
        private const int MAX_ATTEMPTS = 20;
        private const uint GFX_FB_BYTES = GFX_WIDTH * GFX_HEIGHT * 4;     // 1228800 = 1200 KB
        private const uint DDR_BYTES = 0x1000_0000;                        // 256 MB
        private const int RESPONSE_TIMEOUT_MS = 1000;

        // Large uploads (14400 blocks for an image) only log every N-th
        // command, so textLog stays responsive.
        private const int QUIET_LOG_EVERY = 1000;

        // Audio of hdmi_display_audio_ddr: raw PCM, 48 kHz, 2 channels,
        // 16-bit little endian, interleaved L, R. One play command (06 A)
        // copies AUDIO_CHUNK_BYTES from DDR into the device's audio FIFO
        // (2048 samples = 8 chunks), which the HDMI side drains at 48 kHz.
        private const int AUDIO_CHUNK_BYTES = 1024;                       // 256 samples
        private const int AUDIO_BYTES_PER_SEC = 48000 * 2 * 2;            // 192000
        private const double AUDIO_CHUNK_MS = 1000.0 * AUDIO_CHUNK_BYTES / AUDIO_BYTES_PER_SEC;  // 5.333
        // Chunks sent back to back before pacing starts: ~32 ms of audio
        // (1536 samples) buffered in the FIFO, below its almost-full limit
        // (1920), to ride out Windows timer jitter.
        private const int AUDIO_PREFILL_CHUNKS = 6;

        private const int WM_DEVICECHANGE = 0x0219;

        private readonly AppSettings _settings;
        private readonly SerialPort _port = new();

        // Bytes from the port, written by the DataReceived thread and read
        // by the send loop while it waits for a response.
        private readonly Channel<byte> _rxBytes = Channel.CreateUnbounded<byte>();

        private long _sentCount;
        private long _receivedCount;

        private bool _suspendSettingsSave;
        private bool _sending;

        // start_line last accepted by the device (resets to 0 with it); the
        // combo goes back to it when a set-line command fails.
        private int _lineStart;
        private bool _suspendLineStart;

        // Text cursor of hdmi_display_audio_ddr (07 XX YY SS): frame buffer
        // position, moved with the direction buttons, and the show status
        // from comboCursor (Hide = 0, Show = 1, Show & Blink = 3). Both
        // reset to (0, 0, hidden) like the device's registers.
        private int _cursorX;
        private int _cursorY;
        private bool _suspendCursor;

        // Image thumbnails on the Graphics Mode tab; a click shows the image
        // in picturePreview, which is what btnSendImage uploads.
        private PictureBox[] pictureBoxes = Array.Empty<PictureBox>();

        // Audio tab: the loaded PCM file, padded to whole play chunks; the
        // end address (exclusive) once it has been sent to DDR, which
        // enables Play; and the running playback (Play turns into Stop).
        private byte[]? _audioData;
        private uint? _audioEnd;
        private CancellationTokenSource? _playCts;

        public MainForm()
        {
            InitializeComponent();

            _settings = AppSettings.LoadOrCreate();

            InitializePictureBoxes();
            InitializeComboItems();
            ApplySettingsToUi();
            WireEvents();
            RefreshPortList();
        }

        // ---------- initialization ----------

        private void InitializeComboItems()
        {
            comboBoxBaudRate.Items.Clear();
            foreach (int v in AppSettings.BaudRateValues)
                comboBoxBaudRate.Items.Add(v.ToString());

            comboBoxDataBits.Items.Clear();
            comboBoxDataBits.Items.AddRange(AppSettings.DataBitsTexts);

            comboBoxParity.Items.Clear();
            comboBoxParity.Items.AddRange(AppSettings.ParityTexts);

            comboBoxStopBits.Items.Clear();
            comboBoxStopBits.Items.AddRange(AppSettings.StopBitsTexts);

            // Hardware scroll: frame buffer line shown on the first text row.
            comboLineStart.Items.Clear();
            for (int line = 0; line < ROWS; line++)
                comboLineStart.Items.Add(line.ToString());
            comboLineStart.SelectedIndex = 0;

            // Text cursor: the combo's index maps to the SS byte (bit0 =
            // show, bit1 = blink). Hide matches the device's reset state.
            comboCursor.SelectedIndex = 0;

            // Frame buffer addresses (hex items from the designer), one list
            // per mode; pick-only. The first one is selected at startup.
            foreach (ComboBox combo in new[] { comboTextAddr, comboGraphicsAddr })
            {
                combo.DropDownStyle = ComboBoxStyle.DropDownList;
                combo.SelectedIndex = 0;
            }
        }

        private void InitializePictureBoxes()
        {
            pictureBoxes = new[]
            {
                pictureBox0, pictureBox1, pictureBox2, pictureBox3, pictureBox4,
                pictureBox5, pictureBox6, pictureBox7, pictureBox8
            };
            foreach (PictureBox box in pictureBoxes)
            {
                box.Cursor = Cursors.Hand;
                box.Click += (_, _) => picturePreview.Image = box.Image;
            }
            picturePreview.Image = pictureBoxes[0].Image;
        }

        private void ApplySettingsToUi()
        {
            _suspendSettingsSave = true;
            try
            {
                comboBoxBaudRate.SelectedItem = _settings.BaudRateConf;
                comboBoxDataBits.SelectedItem = _settings.DataBitsConf;
                comboBoxParity.SelectedItem = _settings.ParityConf;
                comboBoxStopBits.SelectedItem = _settings.StopBitsConf;
            }
            finally
            {
                _suspendSettingsSave = false;
            }
        }

        private void WireEvents()
        {
            comboBoxPortName.SelectedIndexChanged += (_, _) => OnSettingChanged();
            comboBoxBaudRate.SelectedIndexChanged += (_, _) => OnSettingChanged();
            comboBoxDataBits.SelectedIndexChanged += (_, _) => OnSettingChanged();
            comboBoxParity.SelectedIndexChanged += (_, _) => OnSettingChanged();
            comboBoxStopBits.SelectedIndexChanged += (_, _) => OnSettingChanged();

            buttonOpenClose.Click += (_, _) => OnOpenCloseClick();
            btnSendText.Click += async (_, _) => await OnSendTextAsync();
            btnSendImage.Click += async (_, _) => await OnSendImageAsync();
            btnOpenAudioFile.Click += (_, _) => OnOpenAudioFile();
            btnSendAudio.Click += async (_, _) => await OnSendAudioAsync();
            btnPlayAudio.Click += async (_, _) => await OnPlayAudioClickAsync();
            comboLineStart.SelectedIndexChanged += async (_, _) => await OnLineStartChangedAsync();
            comboCursor.SelectedIndexChanged += async (_, _) => await OnCursorStatusChangedAsync();
            btnCursorLeft.Click  += async (_, _) => await OnCursorMoveAsync(-1, 0);
            btnCursorRight.Click += async (_, _) => await OnCursorMoveAsync(1, 0);
            btnCursorUp.Click    += async (_, _) => await OnCursorMoveAsync(0, -1);
            btnCursorDown.Click   += async (_, _) => await OnCursorMoveAsync(0, 1);
            comboScreens.SelectedIndexChanged += (_, _) => LoadScreen(comboScreens.SelectedIndex);
            tabMode.SelectedIndexChanged += async (_, _) => await ApplyModeAsync();
            comboTextAddr.SelectedIndexChanged += async (_, _) => await ApplyModeAsync();
            comboGraphicsAddr.SelectedIndexChanged += async (_, _) => await ApplyModeAsync();
            // No mode switch while commands are in flight (tabMode stays
            // enabled so progressSendImage keeps updating).
            tabMode.Selecting += (_, e) => { if (_sending) e.Cancel = true; };
            labelRefresh.Click += (_, _) => RefreshPortList();

            _port.DataReceived += OnPortDataReceived;
            _port.ErrorReceived += OnPortErrorReceived;

            FormClosing += (_, _) =>
            {
                _playCts?.Cancel();
                try { if (_port.IsOpen) _port.Close(); } catch { }
            };
        }

        // ---------- settings ----------

        private void OnSettingChanged()
        {
            if (_suspendSettingsSave) return;

            string? selectedPort = comboBoxPortName.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(selectedPort))
            {
                _settings.PortNameConf = selectedPort;
            }
            _settings.BaudRateConf = comboBoxBaudRate.SelectedItem?.ToString() ?? _settings.BaudRateConf;
            _settings.DataBitsConf = comboBoxDataBits.SelectedItem?.ToString() ?? _settings.DataBitsConf;
            _settings.ParityConf = comboBoxParity.SelectedItem?.ToString() ?? _settings.ParityConf;
            _settings.StopBitsConf = comboBoxStopBits.SelectedItem?.ToString() ?? _settings.StopBitsConf;

            _settings.Save();
        }

        // ---------- ports ----------

        private void RefreshPortList()
        {
            string? current = comboBoxPortName.SelectedItem?.ToString();
            string preferred = !string.IsNullOrEmpty(current) ? current : _settings.PortNameConf;

            _suspendSettingsSave = true;
            try
            {
                comboBoxPortName.Items.Clear();
                string[] ports = SerialPort.GetPortNames();
                Array.Sort(ports);
                comboBoxPortName.Items.AddRange(ports);

                if (!string.IsNullOrEmpty(preferred) && comboBoxPortName.Items.Contains(preferred))
                {
                    comboBoxPortName.SelectedItem = preferred;
                }
                else if (comboBoxPortName.Items.Count > 0)
                {
                    comboBoxPortName.SelectedIndex = 0;
                }
            }
            finally
            {
                _suspendSettingsSave = false;
            }
        }

        private void OnOpenCloseClick()
        {
            if (_port.IsOpen)
            {
                ClosePort();
            }
            else
            {
                TryOpenPort();
            }
        }

        private bool TryOpenPort()
        {
            if (_port.IsOpen) return true;

            string? portName = comboBoxPortName.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(portName))
            {
                ShowError("No serial port selected.");
                return false;
            }

            try
            {
                _port.PortName = portName;
                _port.BaudRate = int.Parse(_settings.BaudRateConf);
                _port.DataBits = int.Parse(_settings.DataBitsConf);
                _port.Parity = AppSettings.ParityValues[Array.IndexOf(AppSettings.ParityTexts, _settings.ParityConf)];
                _port.StopBits = AppSettings.StopBitsValues[Array.IndexOf(AppSettings.StopBitsTexts, _settings.StopBitsConf)];
                _port.ReadTimeout = 500;
                _port.WriteTimeout = 500;
                _port.Open();

                buttonOpenClose.Text = "Close Port";
                SetPortSettingsEnabled(false);
                Debug.Print($"Opened port {_port.PortName} @ {_port.BaudRate} {_port.DataBits}-{_port.Parity}-{_port.StopBits}");
                return true;
            }
            catch (Exception ex)
            {
                ShowError($"Failed to open port {portName}: {ex.Message}");
                return false;
            }
        }

        private void ClosePort()
        {
            string name = _port.PortName;
            bool wasOpen = _port.IsOpen;
            try { if (_port.IsOpen) _port.Close(); } catch { /* swallow */ }
            buttonOpenClose.Text = "Open Port";
            SetPortSettingsEnabled(true);
            if (wasOpen) Debug.Print($"Closed port {name}");
        }

        private void SetPortSettingsEnabled(bool enabled)
        {
            comboBoxPortName.Enabled = enabled;
            comboBoxBaudRate.Enabled = enabled;
            comboBoxDataBits.Enabled = enabled;
            comboBoxParity.Enabled = enabled;
            comboBoxStopBits.Enabled = enabled;
            labelRefresh.Enabled = enabled;
        }

        // A USB serial adapter unplugged while open: SerialPort does not
        // always raise an error, so check the port list on device changes.
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_DEVICECHANGE)
            {
                BeginInvokeSafe(CheckPortRemoved);
            }
        }

        private void CheckPortRemoved()
        {
            if (!_port.IsOpen) return;
            if (Array.IndexOf(SerialPort.GetPortNames(), _port.PortName) >= 0) return;

            string name = _port.PortName;
            ClosePort();
            RefreshPortList();
            ShowError($"Serial port {name} has been removed.");
        }

        // ---------- screen text -> payload ----------

        // Fills textScreen with example screen <index>.txt, embedded from
        // download\<index>.txt (see SerialDebugger.csproj).
        private void LoadScreen(int index)
        {
            if (index < 0) return;

            using Stream? stream = typeof(MainForm).Assembly.GetManifestResourceStream($"screens.{index}.txt");
            if (stream == null)
            {
                ShowError($"Example screen {index}.txt not found.");
                return;
            }
            using var reader = new StreamReader(stream);
            // The files use LF; a multiline TextBox needs CRLF.
            textScreen.Text = reader.ReadToEnd().ReplaceLineEndings("\r\n");
        }

        // Converts the screen text to the 80 x 25 frame buffer image:
        //   1. every cell starts as {0x20 (blank), 0x70 (color)};
        //   2. chars with code > 255 are skipped;
        //   3. lines are filled in order, each trimmed to 80 chars, only
        //      the first 25 lines are used;
        //   4. flattened row by row, 2 bytes per cell: ASCII, then color.
        internal static byte[] TextToPayload(string text)
        {
            var cells = new ushort[ROWS, COLS];
            for (int row = 0; row < ROWS; row++)
                for (int col = 0; col < COLS; col++)
                    cells[row, col] = (ushort)((BLANK_CHAR << 8) | DEFAULT_COLOR);

            string[] lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            for (int row = 0; row < ROWS && row < lines.Length; row++)
            {
                int col = 0;
                foreach (char c in lines[row])
                {
                    if (col >= COLS) break;
                    if (c > 255) continue;
                    cells[row, col] = (ushort)((c << 8) | DEFAULT_COLOR);
                    col++;
                }
            }

            var payload = new byte[ROWS * COLS * 2];
            int i = 0;
            for (int row = 0; row < ROWS; row++)
            {
                for (int col = 0; col < COLS; col++)
                {
                    payload[i++] = (byte)(cells[row, col] >> 8);    // ASCII
                    payload[i++] = (byte)(cells[row, col] & 0xFF);  // color
                }
            }
            return payload;
        }

        // Builds a 5-byte command header: opcode + big-endian address.
        private static byte[] CommandHeader(byte opcode, uint address) => new[]
        {
            opcode,
            (byte)(address >> 24), (byte)(address >> 16), (byte)(address >> 8), (byte)address
        };

        // Converts an image to the 640 x 480 graphics frame buffer: 4 bytes
        // per pixel, R, G, B, X (X = 0x00, ignored), row by row (1228800
        // bytes). Other sizes are stretched to 640 x 480.
        internal static byte[] ImageToPayload(Image image)
        {
            using var bitmap = new Bitmap(GFX_WIDTH, GFX_HEIGHT, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.DrawImage(image, 0, 0, GFX_WIDTH, GFX_HEIGHT);
            }

            // Format24bppRgb rows are B, G, R per pixel, padded to stride.
            BitmapData data = bitmap.LockBits(new Rectangle(0, 0, GFX_WIDTH, GFX_HEIGHT),
                                              ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            try
            {
                var row = new byte[Math.Abs(data.Stride)];
                var payload = new byte[GFX_FB_BYTES];
                int i = 0;
                for (int y = 0; y < GFX_HEIGHT; y++)
                {
                    Marshal.Copy(data.Scan0 + y * data.Stride, row, 0, row.Length);
                    for (int x = 0; x < GFX_WIDTH; x++)
                    {
                        payload[i++] = row[3 * x + 2];  // R
                        payload[i++] = row[3 * x + 1];  // G
                        payload[i++] = row[3 * x];      // B
                        payload[i++] = 0x00;            // X
                    }
                }
                return payload;
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }

        // Splits the payload into 64-byte write commands to fbAddress + offset;
        // a short last block is padded with 0x00.
        private static List<byte[]> WriteCommands(byte[] payload, uint fbAddress)
        {
            var writes = new List<byte[]>();
            for (int offset = 0; offset < payload.Length; offset += BLOCK_BYTES)
            {
                var cmd = new byte[5 + BLOCK_BYTES];
                CommandHeader(OP_WRITE, fbAddress + (uint)offset).CopyTo(cmd, 0);
                Array.Copy(payload, offset, cmd, 5, Math.Min(BLOCK_BYTES, payload.Length - offset));
                writes.Add(cmd);
            }
            return writes;
        }

        // Parses a hex address such as "0x2000" (the "0x" is optional).
        private static uint ParseHex(string s)
        {
            s = s.Trim();
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) s = s[2..];
            return uint.Parse(s, System.Globalization.NumberStyles.AllowHexSpecifier);
        }

        // Frame buffer address picked in comboTextAddr / comboGraphicsAddr.
        private static uint FbAddress(ComboBox combo) => ParseHex(combo.SelectedItem?.ToString() ?? "0");

        private uint TextFbAddress => FbAddress(comboTextAddr);
        private uint GraphicsFbAddress => FbAddress(comboGraphicsAddr);

        // Audio buffer start in DDR, from the read-only txtAudioStartAddress.
        private uint AudioStartAddress => ParseHex(txtAudioStartAddress.Text);

        // ---------- send / receive ----------

        // btnSendText: the screen text (63 blocks; the last one carries 32
        // bytes of payload and 32 bytes of 0x00) to comboTextAddr, then set
        // fb + set mode 00.
        private async Task OnSendTextAsync()
        {
            if (_sending) return;

            uint fbAddress = TextFbAddress;
            List<byte[]> commands = WriteCommands(TextToPayload(textScreen.Text), fbAddress);
            commands.AddRange(ModeCommands(fbAddress, MODE_TEXT));
            await RunCommandsAsync(commands);
        }

        // btnSendImage: the picturePreview image (14400 blocks) to
        // comboGraphicsAddr, then set fb + set mode 01.
        private async Task OnSendImageAsync()
        {
            if (_sending) return;

            if (picturePreview.Image == null)
            {
                ShowError("No image selected.");
                return;
            }

            uint fbAddress = GraphicsFbAddress;
            List<byte[]> commands = WriteCommands(ImageToPayload(picturePreview.Image), fbAddress);
            commands.AddRange(ModeCommands(fbAddress, MODE_GRAPHICS));

            // The image upload takes minutes at 921600 baud: show progress.
            progressSendImage.Minimum = 0;
            progressSendImage.Maximum = commands.Count;
            progressSendImage.Value = 0;
            await RunCommandsAsync(commands, verbose: false,
                                   onProgress: done => progressSendImage.Value = done);
        }

        // Set fb to the mode's frame buffer, then switch the mode; both take
        // effect at the next frame.
        private static List<byte[]> ModeCommands(uint fbAddress, byte mode) => new()
        {
            CommandHeader(OP_SET_FB, fbAddress),
            new[] { OP_SET_MODE, mode }
        };

        // ---------- audio ----------

        // btnOpenAudioFile: loads a raw .pcm file (48 kHz, 16-bit, stereo)
        // into _audioData, zero padded to whole 1024-byte play chunks (so
        // also 64-byte aligned): the padding plays as silence. A new file
        // has not been sent yet, so Play is disabled until Send Audio Data.
        private void OnOpenAudioFile()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Open Audio File",
                Filter = "Raw PCM, 48 kHz 16-bit stereo (*.pcm)|*.pcm|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            byte[] raw;
            try
            {
                raw = File.ReadAllBytes(dialog.FileName);
            }
            catch (Exception ex)
            {
                ShowError($"Failed to read {dialog.FileName}: {ex.Message}");
                return;
            }

            if (raw.Length == 0)
            {
                ShowError("The audio file is empty.");
                return;
            }

            long padded = (raw.Length + AUDIO_CHUNK_BYTES - 1L) / AUDIO_CHUNK_BYTES * AUDIO_CHUNK_BYTES;
            uint start = AudioStartAddress;
            if (padded > DDR_BYTES - start)
            {
                ShowError($"The audio file is too large: {raw.Length} bytes, at most " +
                          $"{DDR_BYTES - start} bytes fit from 0x{start:X} to the end of DDR.");
                return;
            }

            var data = new byte[padded];
            raw.CopyTo(data, 0);
            _audioData = data;
            _audioEnd = null;
            txtAudioEndAddress.Text = "";
            progressSendAudioData.Value = 0;
            progressPlay.Value = 0;
            btnSendAudio.Enabled = !_sending;
            btnPlayAudio.Enabled = false;

            AppendLog($"--- audio file {Path.GetFileName(dialog.FileName)}: {raw.Length} bytes " +
                      $"({raw.Length / (double)AUDIO_BYTES_PER_SEC:F2} s), padded to {padded} bytes " +
                      $"({padded / AUDIO_CHUNK_BYTES} play chunks)");
        }

        // btnSendAudio: writes _audioData to DDR at txtAudioStartAddress in
        // 64-byte write commands (progressSendAudioData shows the commands
        // done), then shows the end address (start + size, exclusive) in
        // txtAudioEndAddress, which enables Play.
        private async Task OnSendAudioAsync()
        {
            if (_sending || _audioData == null) return;

            uint start = AudioStartAddress;
            List<byte[]> commands = WriteCommands(_audioData, start);

            _audioEnd = null;
            txtAudioEndAddress.Text = "";
            progressSendAudioData.Minimum = 0;
            progressSendAudioData.Maximum = commands.Count;
            progressSendAudioData.Value = 0;

            AppendLog($"--- audio: {_audioData.Length} bytes to 0x{start:X8}");
            if (await RunCommandsAsync(commands, verbose: false,
                                       onProgress: done => progressSendAudioData.Value = done))
            {
                _audioEnd = start + (uint)_audioData.Length;
                txtAudioEndAddress.Text = $"0x{_audioEnd:X}";
                btnPlayAudio.Enabled = true;
            }
        }

        // btnPlayAudio: plays txtAudioStartAddress .. txtAudioEndAddress with
        // one play command per 1024-byte chunk:
        //   06 <start + 1024 * n>
        // Each command waits for its status (the device answers when the
        // chunk is in its audio FIFO). The first AUDIO_PREFILL_CHUNKS go out
        // back to back to fill the FIFO; after that chunk n is sent at
        // (n - AUDIO_PREFILL_CHUNKS) * 5.333 ms on a Stopwatch, the time the
        // device takes to play a chunk, so a late Task.Delay is made up on
        // the next chunks instead of drifting. Sending early is safe: the
        // device holds the reply until the FIFO has room.
        // While playing the button reads "Stop"; clicking it stops after the
        // current command. progressPlay shows the chunks sent.
        private async Task OnPlayAudioClickAsync()
        {
            if (_playCts != null)
            {
                _playCts.Cancel();
                return;
            }
            if (_sending || _audioEnd == null) return;
            if (!_port.IsOpen && !TryOpenPort()) return;

            uint start = AudioStartAddress;
            int chunks = (int)((_audioEnd.Value - start) / AUDIO_CHUNK_BYTES);

            _playCts = new CancellationTokenSource();
            CancellationToken token = _playCts.Token;
            _sending = true;
            SetSendControlsEnabled(false);
            btnPlayAudio.Text = "Stop";
            btnPlayAudio.Enabled = true;
            progressPlay.Minimum = 0;
            progressPlay.Maximum = chunks;
            progressPlay.Value = 0;

            AppendLog($"--- play {chunks} chunk(s) from 0x{start:X8} " +
                      $"({chunks * AUDIO_CHUNK_MS / 1000.0:F2} s)");
            var clock = Stopwatch.StartNew();
            try
            {
                DrainStaleBytes();
                for (int n = 0; n < chunks; n++)
                {
                    double wait = (n - AUDIO_PREFILL_CHUNKS) * AUDIO_CHUNK_MS - clock.Elapsed.TotalMilliseconds;
                    if (wait >= 1.0)
                    {
                        try { await Task.Delay(TimeSpan.FromMilliseconds(wait), token); }
                        catch (OperationCanceledException) { }
                    }
                    if (token.IsCancellationRequested)
                    {
                        AppendLog($"--- play stopped after {n} chunk(s)");
                        return;
                    }

                    bool log = n % QUIET_LOG_EVERY == 0 || n == chunks - 1;
                    if (log) AppendLog($"--- play chunk {n + 1} / {chunks}");
                    if (!await SendCommandAsync(CommandHeader(OP_PLAY, start + (uint)(n * AUDIO_CHUNK_BYTES)), log))
                        return;
                    progressPlay.Value = n + 1;
                }
                AppendLog($"--- played {chunks} chunk(s) OK in {clock.Elapsed.TotalSeconds:F2} s");
            }
            finally
            {
                _playCts.Dispose();
                _playCts = null;
                _sending = false;
                btnPlayAudio.Text = "Play";
                SetSendControlsEnabled(true);
            }
        }

        // Switching to the Text Mode / Graphics Mode tab or picking an
        // address in comboTextAddr / comboGraphicsAddr applies it right away
        // (opening the port if needed), even before any data was sent: the
        // display then shows whatever the DDR holds at the frame buffer
        // address. Other tabs (Audio) leave the display mode alone.
        //   03 <comboTextAddr / comboGraphicsAddr>, 05 00 / 05 01
        private async Task ApplyModeAsync()
        {
            uint fbAddress;
            byte mode;
            if (tabMode.SelectedTab == tabTextMode)
            {
                fbAddress = TextFbAddress;
                mode = MODE_TEXT;
            }
            else if (tabMode.SelectedTab == tabGraphicsMode)
            {
                fbAddress = GraphicsFbAddress;
                mode = MODE_GRAPHICS;
            }
            else
            {
                return;
            }

            AppendLog($"--- {(mode == MODE_GRAPHICS ? "graphics" : "text")} mode, fb 0x{fbAddress:X8}");
            await RunCommandsAsync(ModeCommands(fbAddress, mode));
        }

        // Selecting a line in comboLineStart scrolls the display right away:
        //   04 LL   (LL = 0 .. 24)
        private async Task OnLineStartChangedAsync()
        {
            if (_suspendLineStart || comboLineStart.SelectedIndex < 0) return;

            int line = comboLineStart.SelectedIndex;

            if (await RunCommandsAsync(new List<byte[]> { new[] { OP_SET_LINE, (byte)line } }))
            {
                _lineStart = line;
            }
            else
            {
                _suspendLineStart = true;
                try { comboLineStart.SelectedIndex = _lineStart; }
                finally { _suspendLineStart = false; }
            }
        }

        // ---------- text cursor (hdmi_display_audio_ddr 07 XX YY SS) ----------

        // comboCursor's index -> SS byte: Hide = 0, Show = 1 (bit0),
        // Show & Blink = 3 (bit0 + bit1).
        private byte CursorStatus => comboCursor.SelectedIndex switch
        {
            1 => 0x01,
            2 => 0x03,
            _ => 0x00,
        };

        private static byte[] CursorCommand(int x, int y, byte status) => new[]
        {
            OP_SET_CURSOR, (byte)x, (byte)y, status
        };

        // comboCursor: re-send the current position with the new status.
        private async Task OnCursorStatusChangedAsync()
        {
            if (_suspendCursor) return;
            await RunCommandsAsync(new List<byte[]> { CursorCommand(_cursorX, _cursorY, CursorStatus) });
        }

        // Direction buttons: move within 0 .. COLS-1 / 0 .. ROWS-1; at the
        // edge the click is a no-op (no command, no wrap).
        private async Task OnCursorMoveAsync(int dx, int dy)
        {
            int x = _cursorX + dx;
            int y = _cursorY + dy;
            if (x < 0 || x >= COLS || y < 0 || y >= ROWS) return;

            if (await RunCommandsAsync(new List<byte[]> { CursorCommand(x, y, CursorStatus) }))
            {
                _cursorX = x;
                _cursorY = y;
            }
        }

        // Opens the port if needed, then sends the commands in order, each
        // waiting for its status; stops at the first failure. The send
        // controls are disabled meanwhile. Returns true if all succeeded.
        // verbose = false logs only every QUIET_LOG_EVERY-th command, the
        // last one and any failure. onProgress gets the number of commands
        // done after each one (on the UI thread).
        private async Task<bool> RunCommandsAsync(List<byte[]> commands, bool verbose = true,
                                                  Action<int>? onProgress = null)
        {
            if (_sending) return false;
            if (!_port.IsOpen && !TryOpenPort()) return false;

            _sending = true;
            SetSendControlsEnabled(false);
            try
            {
                DrainStaleBytes();
                for (int n = 0; n < commands.Count; n++)
                {
                    bool log = verbose || n % QUIET_LOG_EVERY == 0 || n == commands.Count - 1;
                    if (log && !verbose) AppendLog($"--- command {n + 1} / {commands.Count}");
                    if (!await SendCommandAsync(commands[n], log)) return false;
                    onProgress?.Invoke(n + 1);
                }
                AppendLog($"--- sent {commands.Count} command(s) OK");
                return true;
            }
            finally
            {
                _sending = false;
                SetSendControlsEnabled(true);
            }
        }

        private void SetSendControlsEnabled(bool enabled)
        {
            btnSendText.Enabled = enabled;
            btnSendImage.Enabled = enabled;
            btnOpenAudioFile.Enabled = enabled;
            btnSendAudio.Enabled = enabled && _audioData != null;
            btnPlayAudio.Enabled = enabled && _audioEnd != null;
            buttonOpenClose.Enabled = enabled;
            comboLineStart.Enabled = enabled;
            comboCursor.Enabled = enabled;
            btnCursorLeft.Enabled = enabled;
            btnCursorRight.Enabled = enabled;
            btnCursorUp.Enabled = enabled;
            btnCursorDown.Enabled = enabled;
            comboTextAddr.Enabled = enabled;
            comboGraphicsAddr.Enabled = enabled;
        }

        // Sends one command (with its 4 big-endian CRC check bytes appended
        // by Crc32.Append) and waits for its 1-byte status. A reply with the
        // high nibble F (FF = CRC mismatch, FE = partial command on the
        // device) means the frame was lost in flight, so the command is
        // resent, up to MAX_ATTEMPTS attempts in total. Returns false
        // (after logging / reporting) on any failure; log = false skips the
        // >>> / <<< lines unless the command fails.
        private async Task<bool> SendCommandAsync(byte[] cmd, bool log = true)
        {
            byte[] frame = Crc32.Append(cmd);

            for (int attempt = 1; ; attempt++)
            {
                Exception? writeError = await Task.Run(() =>
                {
                    try { _port.Write(frame, 0, frame.Length); return (Exception?)null; }
                    catch (Exception ex) { return ex; }
                });

                if (writeError != null)
                {
                    AppendLog($"!!! write failed: {writeError.Message}");
                    ShowError($"Failed to send: {writeError.Message}");
                    ClosePort();
                    return false;
                }

                Interlocked.Add(ref _sentCount, frame.Length);
                if (log) AppendLog(">>> " + HexHelper.FormatHex(frame));

                using var cts = new CancellationTokenSource(RESPONSE_TIMEOUT_MS);
                byte status;
                try
                {
                    status = await _rxBytes.Reader.ReadAsync(cts.Token);
                }
                catch (OperationCanceledException)
                {
                    if (!log) AppendLog(">>> " + HexHelper.FormatHex(frame));
                    AppendLog("<<< (no response)");
                    ShowError($"No response within {RESPONSE_TIMEOUT_MS} ms.");
                    return false;
                }

                if (log || status != RESP_OK)
                {
                    if (!log) AppendLog(">>> " + HexHelper.FormatHex(frame));
                    AppendLog("<<< " + status.ToString("X2"));
                }

                // F* = the frame did not arrive intact: resend the same
                // command (a fresh CRC would be identical anyway).
                if ((status & 0xF0) == 0xF0)
                {
                    if (attempt < MAX_ATTEMPTS)
                    {
                        if (log) AppendLog($"--- retry {attempt + 1}/{MAX_ATTEMPTS} " +
                                           $"(reply {status:X2})");
                        await Task.Delay(1);
                        continue;
                    }
                    ShowError($"Command failed with status {status:X2} after " +
                              $"{MAX_ATTEMPTS} attempts.");
                    return false;
                }

                if (status != RESP_OK)
                {
                    ShowError($"Command failed with status {status:X2}.");
                    return false;
                }
                return true;
            }
        }

        // Bytes that arrived outside a command (e.g. a late reply) would be
        // taken as the next status: log and drop them first.
        private void DrainStaleBytes()
        {
            var stale = new List<byte>();
            while (_rxBytes.Reader.TryRead(out byte b)) stale.Add(b);
            if (stale.Count > 0)
            {
                AppendLog("<<< (unexpected) " + HexHelper.FormatHex(stale.ToArray()));
            }
        }

        private void OnPortDataReceived(object? sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (!_port.IsOpen) return;
                int available = _port.BytesToRead;
                if (available <= 0) return;

                var buffer = new byte[available];
                int read = _port.Read(buffer, 0, available);
                if (read <= 0) return;

                Interlocked.Add(ref _receivedCount, read);
                Debug.Print($"Received {read} bytes: {HexHelper.FormatHex(buffer[..read])}");

                for (int i = 0; i < read; i++) _rxBytes.Writer.TryWrite(buffer[i]);

                // Not part of a command: log it. Checked on the UI thread,
                // which owns _sending, so a reply is never drained.
                BeginInvokeSafe(() => { if (!_sending) DrainStaleBytes(); });
            }
            catch (Exception ex)
            {
                BeginInvokeSafe(() =>
                {
                    ShowError($"Serial port error: {ex.Message}");
                    ClosePort();
                });
            }
        }

        private void OnPortErrorReceived(object? sender, SerialErrorReceivedEventArgs e)
        {
            BeginInvokeSafe(() =>
            {
                ShowError($"Serial port error: {e.EventType}");
                ClosePort();
            });
        }

        // ---------- display ----------

        // Appends one line to textLog; safe to call from any thread.
        private void AppendLog(string line)
        {
            if (InvokeRequired)
            {
                BeginInvokeSafe(() => AppendLog(line));
                return;
            }
            textLog.AppendText(line + Environment.NewLine);
        }

        // ---------- helpers ----------

        private void BeginInvokeSafe(Action action)
        {
            if (!IsHandleCreated || IsDisposed) return;
            try { BeginInvoke(action); } catch { /* form going away */ }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Serial Debugger", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
