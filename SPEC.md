# SerialDebugger for HDMI Text Mode

SerialDebugger for HDMI Text Mode is a windows WinForm App for debugging `hdmi_text_ddr`. 
It provides a user-friendly interface for sending and receiving data over serial ports, 
making it easier for developers to test and debug HDMI text mode.

## Specification

### Initialize combo box's dropdown list

When the App starts, it initialize combo box's dropdown list.

For baud rate, it will list common baud rates defined as constant: 

```
const int[] BAUD_RATE_VALUES = { 1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200, 230400, 460800, 921600};
```

For parity, it will list text from `PARITY_TEXTS` and get value from `PARITY_VALUES` by selected index:

```
const string[] PARITY_TEXTS = { "None", "Even", "Odd", "Mark" };
const Parity[] PARITY_VALUES = { Parity.None, Parity.Even, Parity.Odd, Parity.Mark };
```

For stop bits, it will list text from `STOP_BITS_TEXTS` and get value from `STOP_BITS_VALUES` by selected index:

```
const string[] STOP_BITS_TEXTS = { "1", "1.5", "2" };
const StopBits[] STOP_BITS_VALUES = { StopBits.One, StopBits.OnePointFive, StopBits.Two };
```

### load user settings

Load the user settings from a JSON file. If the file does not exist, it will create a new one with default values. The settings include baud rate, data bits, parity, stop bits, text encoding, newline character, and auto break time.

SerialDebugger stores user settings in a JSON file located at `C:\Users\{username}\AppData\Roaming\SerialDebugger\settings_hdmi_text.json`.

| Setting Key  | Type | Default Value | UI Control            | Description |
|--------------|------|---------------|-----------------------|-------------|
| baudRate     | str  | "921600"      | comboBoxBaudRate      | The baud rate for serial communication (e.g., 9600, 115200). |
| dataBits     | str  | "8"           | comboBoxDataBits      | The number of data bits (e.g., 7, 8). |
| parity       | str  | "None"        | comboBoxParity        | The parity setting (e.g., None, Even, Odd). |
| stopBits     | str  | "1"           | comboBoxStopBits      | The number of stop bits (e.g., 1, 2). |

When App starts, it will load the settings from the JSON file. If the file does not exist, it will create a new one with default values. 

Settings must be validated after loading. If any setting is invalid, it will be reset to the default value and saved back to the JSON file.

Update the UI controls to reflect the loaded settings. For example, if the loaded baud rate is "115200", it will set the selected index of `comboBoxBaudRate` to the index of "115200" in the dropdown list.

When settings changed, it will save the current settings to the JSON file.

### Refresh serial port list

When app starts or user click the "Refresh" (label `labelRefresh`), it will refresh the serial port list and display the available serial ports in the combo box.

### Open and close serial port

The button `buttonOpenClose` is used to open and close the serial port. It displays "Open Port" when the serial port is closed, and displays "Close Port" when the serial port is open.

When user click the open button, it will try to open the serial port with the settings defined in the combo boxes. If failed to open serial port, show error message and return. 

If the serial port has been removed while it is open, it will show error message and close the serial port. The button will be switched to "Open Port". 

### Input

User can input text in the text input named `textScreen`:

```
Hello, world.
This is a message...
support multiline
copyright(c)
22/12/2026
```

The text should have 80 characters per line, and 25 lines.

The combo box `comboScreens` fills `textScreen` with an example screen: selecting item `<index>` loads
`download\<index>.txt` (embedded in the exe as resource `screens.<index>.txt`).

How to convert text to short[80][25] data:

1. fill 0x2070 for each cell of data: '0x20' is blank char, '0x70' is index color;
2. skip a char if its unicode > 255;
3. fill each ascii of chars line by line into data, trim if a line has more than 80 chars, and only process the first 25 lines;
4. convert to a flat byte[4000] array as payload.

### Send Data

The payload will be sent when user click the "Send Text" button `btnSendText` on the Text Mode tab.

Address is set to 0x00000000, and each time only 64 bytes can be sent:

```
02 00 00 00 00 <64 bytes>
```

Append 32 bytes '00, 00, ..., 00' for send last 32 bytes.

Log each sent command and response to textLog as hex format:

```
>>> 02 00 00 00 00 65 70 66 70 ...
<<< 00
```

If the serial port is not open, try open serial port with the settings defined in the combo boxes. If failed to open serial port, show error message and return. 

Display log will be updated in a thread-safe way, which means it can be updated from background thread without causing cross-thread operation exception.

### Hardware scroll

The combo box `comboLineStart` lists 0 .. 24 and starts at 0 (the device's reset value).
When user selects a line, it sends the set-line command right away:

```
04 LL      (LL = selected line, 00 .. 18 hex)
```

and logs the command and response like Send Data. If the serial port is not open, it tries
to open it first. If opening fails or the response is not `00`, it shows the error and the
combo box goes back to the last line the device accepted.

The combo box, the send buttons `btnSendText` / `btnSendImage` and `buttonOpenClose` are disabled while commands are in flight.

### Display mode

The tab control `tabMode` selects the display mode of `hdmi_display_ddr`. Each mode picks its frame buffer address
from a fixed, non-editable list, so several frame buffers of both modes can stay in DDR:

| Combo box           | Mode     | Addresses                                     |
|---------------------|----------|-----------------------------------------------|
| `comboTextAddr`     | text     | `0x2000`, `0x4000`, `0x6000`, `0x8000` (4 KB each)        |
| `comboGraphicsAddr` | graphics | `0x100000`, `0x200000`, `0x300000`, `0x400000` (900 KB each) |

The first address of each list is selected at startup.

When user switches to the Text Mode / Graphics Mode tab or selects an address, it sends right away (opening the serial
port first if needed, like Send Data). Switching to any other tab (Audio) sends nothing and leaves the display mode as it is:

```
03 <fb addr of the mode>     set fb address (comboTextAddr or comboGraphicsAddr)
05 MM                        set mode: 00 = text ("Text Mode"), 01 = graphics ("Graphics Mode")
```

This also works before any data was sent (e.g. first boot): the display then shows whatever the DDR holds.

Each tab has its own send button, which also sends set fb + set mode for its mode, so the display always shows what
was sent:

- `btnSendText` (Text Mode tab): the screen text to `comboTextAddr`, then set fb + set mode 00.
- `btnSendImage` (Graphics Mode tab): the image in `picturePreview` to `comboGraphicsAddr` as 921600 bytes
  (640 x 480 pixels, R, G, B per pixel, row by row; other
  image sizes are stretched to 640 x 480), in 14400 write commands of 64 bytes, then set fb + set mode 01.
  Only every 1000th command, the last one and any failure are logged. The progress bar `progressSendImage`
  shows the number of commands done; it stays where it stopped if a command fails.

Switching `tabMode` is blocked while commands are in flight (the tab control itself stays enabled, so the progress
bar keeps updating).

### Images

`pictureBox0` .. `pictureBox8` (the `pictureBoxes` array) hold the sample images. Clicking one copies its image to
`picturePreview`; at startup `picturePreview` shows the image of `pictureBox0`.

### Audio

The Audio tab sends raw PCM audio to DDR and plays it through the HDMI audio of `hdmi_display_audio_ddr`.
Only raw `.pcm` files are supported: 48 kHz, 2 channels, 16-bit little endian, interleaved L, R (no header).

- `btnOpenAudioFile` loads the file and pads it with `00` to a multiple of 1024 bytes (one play chunk, so also 64-byte
  aligned); the padding plays as silence. A file larger than the DDR from `txtAudioStartAddress` to 256 MB is
  rejected. Loading a file enables `btnSendAudio`, clears `txtAudioEndAddress` and disables `btnPlayAudio`.
- `btnSendAudio` ("Send Audio Data") writes the data to DDR at `txtAudioStartAddress` (read-only, `0x1000000`) in
  64-byte write commands, logged and shown on `progressSendAudioData` like the image upload. When all commands
  succeed, `txtAudioEndAddress` (read-only) shows the end address, start + padded size (exclusive), and
  `btnPlayAudio` is enabled. At 115200 baud the upload runs at about 10 KB/s, i.e. about 18 s per second of audio.
- `btnPlayAudio` ("Play") sends one play command per 1024-byte chunk from the start address to the end address:

  ```
  06 <start + 1024 * n>
  ```

  Each command waits for its `00` (the device replies when the chunk is in its audio FIFO, which holds 8 chunks and
  is drained at 48 kHz, i.e. one chunk per 5.333 ms). The first 6 chunks are sent back to back to fill the FIFO;
  after that chunk n is sent at (n - 6) * 5.333 ms after Play, measured on a Stopwatch, so a late timer is made up on
  the next chunks. While playing, the button reads "Stop" and stops after the current command;
  `progressPlay` shows the chunks sent. Only every 1000th command, the last one and any failure are logged.
  Playback stops at the first failed command.

The other send controls, `buttonOpenClose` and the tab switch are blocked while audio is uploaded or played.
