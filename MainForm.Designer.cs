namespace SerialDebugger
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panelLeft = new Panel();
            textLog = new TextBox();
            buttonOpenClose = new Button();
            groupBoxSerialPortSetting = new GroupBox();
            labelRefresh = new Label();
            label5 = new Label();
            comboBoxStopBits = new ComboBox();
            label4 = new Label();
            comboBoxParity = new ComboBox();
            comboBoxDataBits = new ComboBox();
            label3 = new Label();
            comboBoxBaudRate = new ComboBox();
            label2 = new Label();
            comboBoxPortName = new ComboBox();
            labelPortName = new Label();
            textScreen = new TextBox();
            comboLineStart = new ComboBox();
            tabMode = new TabControl();
            tabTextMode = new TabPage();
            comboCursor = new ComboBox();
            btnCursorRight = new Button();
            btnCursorDown = new Button();
            btnCursorUp = new Button();
            btnCursorLeft = new Button();
            btnSendText = new Button();
            comboScreens = new ComboBox();
            comboTextAddr = new ComboBox();
            tabGraphicsMode = new TabPage();
            btnSendImage = new Button();
            comboGraphicsAddr = new ComboBox();
            progressSendImage = new ProgressBar();
            pictureBox8 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox0 = new PictureBox();
            picturePreview = new PictureBox();
            tabAudio = new TabPage();
            progressPlay = new ProgressBar();
            btnPlayAudio = new Button();
            txtAudioEndAddress = new TextBox();
            label6 = new Label();
            txtAudioStartAddress = new TextBox();
            label1 = new Label();
            btnSendAudio = new Button();
            progressSendAudioData = new ProgressBar();
            btnOpenAudioFile = new Button();
            panelLeft.SuspendLayout();
            groupBoxSerialPortSetting.SuspendLayout();
            tabMode.SuspendLayout();
            tabTextMode.SuspendLayout();
            tabGraphicsMode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox0).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picturePreview).BeginInit();
            tabAudio.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(textLog);
            panelLeft.Controls.Add(buttonOpenClose);
            panelLeft.Controls.Add(groupBoxSerialPortSetting);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(6, 6);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(6);
            panelLeft.Size = new Size(320, 656);
            panelLeft.TabIndex = 0;
            // 
            // textLog
            // 
            textLog.Dock = DockStyle.Bottom;
            textLog.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textLog.Location = new Point(6, 310);
            textLog.Multiline = true;
            textLog.Name = "textLog";
            textLog.PlaceholderText = "UART LOGS";
            textLog.ScrollBars = ScrollBars.Vertical;
            textLog.Size = new Size(308, 340);
            textLog.TabIndex = 14;
            // 
            // buttonOpenClose
            // 
            buttonOpenClose.Location = new Point(12, 256);
            buttonOpenClose.Name = "buttonOpenClose";
            buttonOpenClose.Size = new Size(293, 35);
            buttonOpenClose.TabIndex = 13;
            buttonOpenClose.Text = "Open Port";
            buttonOpenClose.UseVisualStyleBackColor = true;
            // 
            // groupBoxSerialPortSetting
            // 
            groupBoxSerialPortSetting.Controls.Add(labelRefresh);
            groupBoxSerialPortSetting.Controls.Add(label5);
            groupBoxSerialPortSetting.Controls.Add(comboBoxStopBits);
            groupBoxSerialPortSetting.Controls.Add(label4);
            groupBoxSerialPortSetting.Controls.Add(comboBoxParity);
            groupBoxSerialPortSetting.Controls.Add(comboBoxDataBits);
            groupBoxSerialPortSetting.Controls.Add(label3);
            groupBoxSerialPortSetting.Controls.Add(comboBoxBaudRate);
            groupBoxSerialPortSetting.Controls.Add(label2);
            groupBoxSerialPortSetting.Controls.Add(comboBoxPortName);
            groupBoxSerialPortSetting.Controls.Add(labelPortName);
            groupBoxSerialPortSetting.Location = new Point(12, 12);
            groupBoxSerialPortSetting.Name = "groupBoxSerialPortSetting";
            groupBoxSerialPortSetting.Size = new Size(293, 234);
            groupBoxSerialPortSetting.TabIndex = 10;
            groupBoxSerialPortSetting.TabStop = false;
            groupBoxSerialPortSetting.Text = "Serial Port Setting";
            // 
            // labelRefresh
            // 
            labelRefresh.Cursor = Cursors.Hand;
            labelRefresh.Image = (Image)resources.GetObject("labelRefresh.Image");
            labelRefresh.Location = new Point(261, 31);
            labelRefresh.Name = "labelRefresh";
            labelRefresh.Size = new Size(18, 19);
            labelRefresh.TabIndex = 20;
            // 
            // label5
            // 
            label5.Location = new Point(6, 193);
            label5.Name = "label5";
            label5.Size = new Size(119, 25);
            label5.TabIndex = 19;
            label5.Text = "Stop Bits:";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // comboBoxStopBits
            // 
            comboBoxStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStopBits.FormattingEnabled = true;
            comboBoxStopBits.Location = new Point(131, 193);
            comboBoxStopBits.Name = "comboBoxStopBits";
            comboBoxStopBits.Size = new Size(148, 25);
            comboBoxStopBits.TabIndex = 18;
            // 
            // label4
            // 
            label4.Location = new Point(6, 153);
            label4.Name = "label4";
            label4.Size = new Size(119, 25);
            label4.TabIndex = 17;
            label4.Text = "Parity:";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // comboBoxParity
            // 
            comboBoxParity.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxParity.FormattingEnabled = true;
            comboBoxParity.Location = new Point(131, 153);
            comboBoxParity.Name = "comboBoxParity";
            comboBoxParity.Size = new Size(148, 25);
            comboBoxParity.TabIndex = 16;
            // 
            // comboBoxDataBits
            // 
            comboBoxDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDataBits.FormattingEnabled = true;
            comboBoxDataBits.Location = new Point(131, 111);
            comboBoxDataBits.Name = "comboBoxDataBits";
            comboBoxDataBits.Size = new Size(148, 25);
            comboBoxDataBits.TabIndex = 15;
            // 
            // label3
            // 
            label3.Location = new Point(6, 111);
            label3.Name = "label3";
            label3.Size = new Size(119, 25);
            label3.TabIndex = 14;
            label3.Text = "Data Bits:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // comboBoxBaudRate
            // 
            comboBoxBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBaudRate.FormattingEnabled = true;
            comboBoxBaudRate.Location = new Point(131, 69);
            comboBoxBaudRate.Name = "comboBoxBaudRate";
            comboBoxBaudRate.Size = new Size(148, 25);
            comboBoxBaudRate.TabIndex = 13;
            // 
            // label2
            // 
            label2.Location = new Point(6, 69);
            label2.Name = "label2";
            label2.Size = new Size(119, 25);
            label2.TabIndex = 12;
            label2.Text = "Baud Rate:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // comboBoxPortName
            // 
            comboBoxPortName.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPortName.FormattingEnabled = true;
            comboBoxPortName.Location = new Point(131, 28);
            comboBoxPortName.Name = "comboBoxPortName";
            comboBoxPortName.Size = new Size(119, 25);
            comboBoxPortName.TabIndex = 11;
            // 
            // labelPortName
            // 
            labelPortName.Location = new Point(6, 28);
            labelPortName.Name = "labelPortName";
            labelPortName.Size = new Size(119, 25);
            labelPortName.TabIndex = 10;
            labelPortName.Text = "Port Name:";
            labelPortName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textScreen
            // 
            textScreen.Dock = DockStyle.Top;
            textScreen.Font = new Font("Consolas", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textScreen.Location = new Point(3, 3);
            textScreen.Multiline = true;
            textScreen.Name = "textScreen";
            textScreen.PlaceholderText = "80 x 25 Text";
            textScreen.ScrollBars = ScrollBars.Both;
            textScreen.Size = new Size(679, 534);
            textScreen.TabIndex = 1;
            textScreen.Text = resources.GetString("textScreen.Text");
            textScreen.WordWrap = false;
            // 
            // comboLineStart
            // 
            comboLineStart.DropDownStyle = ComboBoxStyle.DropDownList;
            comboLineStart.FormattingEnabled = true;
            comboLineStart.Location = new Point(108, 560);
            comboLineStart.Name = "comboLineStart";
            comboLineStart.Size = new Size(79, 25);
            comboLineStart.TabIndex = 4;
            // 
            // tabMode
            // 
            tabMode.Alignment = TabAlignment.Bottom;
            tabMode.Controls.Add(tabTextMode);
            tabMode.Controls.Add(tabGraphicsMode);
            tabMode.Controls.Add(tabAudio);
            tabMode.Dock = DockStyle.Fill;
            tabMode.Location = new Point(326, 6);
            tabMode.Name = "tabMode";
            tabMode.Padding = new Point(6, 6);
            tabMode.SelectedIndex = 0;
            tabMode.Size = new Size(693, 656);
            tabMode.TabIndex = 5;
            // 
            // tabTextMode
            // 
            tabTextMode.Controls.Add(comboCursor);
            tabTextMode.Controls.Add(btnCursorRight);
            tabTextMode.Controls.Add(btnCursorDown);
            tabTextMode.Controls.Add(btnCursorUp);
            tabTextMode.Controls.Add(btnCursorLeft);
            tabTextMode.Controls.Add(btnSendText);
            tabTextMode.Controls.Add(comboScreens);
            tabTextMode.Controls.Add(comboTextAddr);
            tabTextMode.Controls.Add(textScreen);
            tabTextMode.Controls.Add(comboLineStart);
            tabTextMode.Location = new Point(4, 4);
            tabTextMode.Name = "tabTextMode";
            tabTextMode.Padding = new Padding(3);
            tabTextMode.Size = new Size(685, 620);
            tabTextMode.TabIndex = 0;
            tabTextMode.Text = "Text Mode";
            tabTextMode.UseVisualStyleBackColor = true;
            // 
            // comboCursor
            // 
            comboCursor.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCursor.FormattingEnabled = true;
            comboCursor.Items.AddRange(new object[] { "Hide", "Show", "Show & Blink" });
            comboCursor.Location = new Point(309, 560);
            comboCursor.Name = "comboCursor";
            comboCursor.Size = new Size(111, 25);
            comboCursor.TabIndex = 13;
            // 
            // btnCursorRight
            // 
            btnCursorRight.Location = new Point(502, 560);
            btnCursorRight.Name = "btnCursorRight";
            btnCursorRight.Size = new Size(26, 26);
            btnCursorRight.TabIndex = 12;
            btnCursorRight.Text = "▶";
            btnCursorRight.UseVisualStyleBackColor = true;
            // 
            // btnCursorDown
            // 
            btnCursorDown.Location = new Point(470, 575);
            btnCursorDown.Name = "btnCursorDown";
            btnCursorDown.Size = new Size(26, 26);
            btnCursorDown.TabIndex = 11;
            btnCursorDown.Text = "▼";
            btnCursorDown.UseVisualStyleBackColor = true;
            // 
            // btnCursorUp
            // 
            btnCursorUp.Location = new Point(470, 543);
            btnCursorUp.Name = "btnCursorUp";
            btnCursorUp.Size = new Size(26, 26);
            btnCursorUp.TabIndex = 10;
            btnCursorUp.Text = "▲";
            btnCursorUp.UseVisualStyleBackColor = true;
            // 
            // btnCursorLeft
            // 
            btnCursorLeft.Location = new Point(438, 560);
            btnCursorLeft.Name = "btnCursorLeft";
            btnCursorLeft.Size = new Size(26, 26);
            btnCursorLeft.TabIndex = 9;
            btnCursorLeft.Text = "◀";
            btnCursorLeft.UseVisualStyleBackColor = true;
            // 
            // btnSendText
            // 
            btnSendText.Location = new Point(549, 553);
            btnSendText.Name = "btnSendText";
            btnSendText.Size = new Size(119, 36);
            btnSendText.TabIndex = 7;
            btnSendText.Text = "Send Text";
            btnSendText.UseVisualStyleBackColor = true;
            // 
            // comboScreens
            // 
            comboScreens.DropDownStyle = ComboBoxStyle.DropDownList;
            comboScreens.FormattingEnabled = true;
            comboScreens.Items.AddRange(new object[] { "Example 1", "Example 2", "Example 3", "Example 4" });
            comboScreens.Location = new Point(193, 560);
            comboScreens.Name = "comboScreens";
            comboScreens.Size = new Size(110, 25);
            comboScreens.TabIndex = 6;
            // 
            // comboTextAddr
            // 
            comboTextAddr.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTextAddr.FormattingEnabled = true;
            comboTextAddr.Items.AddRange(new object[] { "0x2000", "0x4000", "0x6000", "0x8000" });
            comboTextAddr.Location = new Point(6, 560);
            comboTextAddr.Name = "comboTextAddr";
            comboTextAddr.Size = new Size(96, 25);
            comboTextAddr.TabIndex = 5;
            // 
            // tabGraphicsMode
            // 
            tabGraphicsMode.Controls.Add(btnSendImage);
            tabGraphicsMode.Controls.Add(comboGraphicsAddr);
            tabGraphicsMode.Controls.Add(progressSendImage);
            tabGraphicsMode.Controls.Add(pictureBox8);
            tabGraphicsMode.Controls.Add(pictureBox7);
            tabGraphicsMode.Controls.Add(pictureBox6);
            tabGraphicsMode.Controls.Add(pictureBox5);
            tabGraphicsMode.Controls.Add(pictureBox4);
            tabGraphicsMode.Controls.Add(pictureBox3);
            tabGraphicsMode.Controls.Add(pictureBox2);
            tabGraphicsMode.Controls.Add(pictureBox1);
            tabGraphicsMode.Controls.Add(pictureBox0);
            tabGraphicsMode.Controls.Add(picturePreview);
            tabGraphicsMode.Location = new Point(4, 4);
            tabGraphicsMode.Name = "tabGraphicsMode";
            tabGraphicsMode.Padding = new Padding(3);
            tabGraphicsMode.Size = new Size(685, 620);
            tabGraphicsMode.TabIndex = 1;
            tabGraphicsMode.Text = "Graphics Mode";
            tabGraphicsMode.UseVisualStyleBackColor = true;
            // 
            // btnSendImage
            // 
            btnSendImage.Location = new Point(550, 559);
            btnSendImage.Name = "btnSendImage";
            btnSendImage.Size = new Size(111, 31);
            btnSendImage.TabIndex = 13;
            btnSendImage.Text = "Send Image";
            btnSendImage.UseVisualStyleBackColor = true;
            // 
            // comboGraphicsAddr
            // 
            comboGraphicsAddr.DropDownStyle = ComboBoxStyle.DropDownList;
            comboGraphicsAddr.FormattingEnabled = true;
            comboGraphicsAddr.Items.AddRange(new object[] { "0x200000", "0x400000", "0x600000", "0x800000" });
            comboGraphicsAddr.Location = new Point(21, 563);
            comboGraphicsAddr.Name = "comboGraphicsAddr";
            comboGraphicsAddr.Size = new Size(104, 25);
            comboGraphicsAddr.TabIndex = 12;
            // 
            // progressSendImage
            // 
            progressSendImage.Location = new Point(141, 567);
            progressSendImage.Name = "progressSendImage";
            progressSendImage.Size = new Size(392, 17);
            progressSendImage.TabIndex = 11;
            // 
            // pictureBox8
            // 
            pictureBox8.BorderStyle = BorderStyle.FixedSingle;
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(589, 494);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(64, 48);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 9;
            pictureBox8.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.BorderStyle = BorderStyle.FixedSingle;
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(519, 494);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(64, 48);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 8;
            pictureBox7.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BorderStyle = BorderStyle.FixedSingle;
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(449, 494);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(64, 48);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 7;
            pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BorderStyle = BorderStyle.FixedSingle;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(379, 494);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(64, 48);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 6;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BorderStyle = BorderStyle.FixedSingle;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(309, 494);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(64, 48);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 5;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(240, 494);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(64, 48);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(170, 494);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(64, 48);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(100, 494);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(64, 48);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // pictureBox0
            // 
            pictureBox0.BorderStyle = BorderStyle.FixedSingle;
            pictureBox0.Image = (Image)resources.GetObject("pictureBox0.Image");
            pictureBox0.Location = new Point(30, 494);
            pictureBox0.Name = "pictureBox0";
            pictureBox0.Size = new Size(64, 48);
            pictureBox0.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox0.TabIndex = 1;
            pictureBox0.TabStop = false;
            // 
            // picturePreview
            // 
            picturePreview.Location = new Point(21, 8);
            picturePreview.Name = "picturePreview";
            picturePreview.Size = new Size(640, 480);
            picturePreview.TabIndex = 0;
            picturePreview.TabStop = false;
            // 
            // tabAudio
            // 
            tabAudio.Controls.Add(progressPlay);
            tabAudio.Controls.Add(btnPlayAudio);
            tabAudio.Controls.Add(txtAudioEndAddress);
            tabAudio.Controls.Add(label6);
            tabAudio.Controls.Add(txtAudioStartAddress);
            tabAudio.Controls.Add(label1);
            tabAudio.Controls.Add(btnSendAudio);
            tabAudio.Controls.Add(progressSendAudioData);
            tabAudio.Controls.Add(btnOpenAudioFile);
            tabAudio.Location = new Point(4, 4);
            tabAudio.Name = "tabAudio";
            tabAudio.Padding = new Padding(3);
            tabAudio.Size = new Size(685, 620);
            tabAudio.TabIndex = 2;
            tabAudio.Text = "Audio";
            tabAudio.UseVisualStyleBackColor = true;
            // 
            // progressPlay
            // 
            progressPlay.Location = new Point(186, 252);
            progressPlay.Name = "progressPlay";
            progressPlay.Size = new Size(430, 14);
            progressPlay.TabIndex = 8;
            // 
            // btnPlayAudio
            // 
            btnPlayAudio.Enabled = false;
            btnPlayAudio.Location = new Point(25, 239);
            btnPlayAudio.Name = "btnPlayAudio";
            btnPlayAudio.Size = new Size(144, 32);
            btnPlayAudio.TabIndex = 7;
            btnPlayAudio.Text = "Play";
            btnPlayAudio.UseVisualStyleBackColor = true;
            // 
            // txtAudioEndAddress
            // 
            txtAudioEndAddress.Location = new Point(121, 185);
            txtAudioEndAddress.Name = "txtAudioEndAddress";
            txtAudioEndAddress.ReadOnly = true;
            txtAudioEndAddress.Size = new Size(125, 23);
            txtAudioEndAddress.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 188);
            label6.Name = "label6";
            label6.Size = new Size(85, 17);
            label6.TabIndex = 5;
            label6.Text = "End Address:";
            // 
            // txtAudioStartAddress
            // 
            txtAudioStartAddress.Location = new Point(121, 139);
            txtAudioStartAddress.Name = "txtAudioStartAddress";
            txtAudioStartAddress.ReadOnly = true;
            txtAudioStartAddress.Size = new Size(125, 23);
            txtAudioStartAddress.TabIndex = 4;
            txtAudioStartAddress.Text = "0x1000000";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 145);
            label1.Name = "label1";
            label1.Size = new Size(90, 17);
            label1.TabIndex = 3;
            label1.Text = "Start Address:";
            // 
            // btnSendAudio
            // 
            btnSendAudio.Enabled = false;
            btnSendAudio.Location = new Point(25, 77);
            btnSendAudio.Name = "btnSendAudio";
            btnSendAudio.Size = new Size(144, 34);
            btnSendAudio.TabIndex = 2;
            btnSendAudio.Text = "Send Audio Data";
            btnSendAudio.UseVisualStyleBackColor = true;
            // 
            // progressSendAudioData
            // 
            progressSendAudioData.Location = new Point(186, 89);
            progressSendAudioData.Name = "progressSendAudioData";
            progressSendAudioData.Size = new Size(430, 13);
            progressSendAudioData.TabIndex = 1;
            // 
            // btnOpenAudioFile
            // 
            btnOpenAudioFile.Location = new Point(25, 27);
            btnOpenAudioFile.Name = "btnOpenAudioFile";
            btnOpenAudioFile.Size = new Size(144, 33);
            btnOpenAudioFile.TabIndex = 0;
            btnOpenAudioFile.Text = "Open Audio File ...";
            btnOpenAudioFile.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1025, 668);
            Controls.Add(tabMode);
            Controls.Add(panelLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "MainForm";
            Padding = new Padding(6);
            Text = "Serial Debugger Gfx";
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            groupBoxSerialPortSetting.ResumeLayout(false);
            tabMode.ResumeLayout(false);
            tabTextMode.ResumeLayout(false);
            tabTextMode.PerformLayout();
            tabGraphicsMode.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox0).EndInit();
            ((System.ComponentModel.ISupportInitialize)picturePreview).EndInit();
            tabAudio.ResumeLayout(false);
            tabAudio.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLeft;
        private GroupBox groupBoxSerialPortSetting;
        private Label label5;
        private ComboBox comboBoxStopBits;
        private Label label4;
        private ComboBox comboBoxParity;
        private ComboBox comboBoxDataBits;
        private Label label3;
        private ComboBox comboBoxBaudRate;
        private Label label2;
        private ComboBox comboBoxPortName;
        private Label labelPortName;
        private Button buttonOpenClose;
        private Label labelRefresh;
        private TextBox textLog;
        private TextBox textScreen;
        private ComboBox comboLineStart;
        private TabControl tabMode;
        private TabPage tabTextMode;
        private TabPage tabGraphicsMode;
        private PictureBox picturePreview;
        private PictureBox pictureBox0;
        private PictureBox pictureBox8;
        private PictureBox pictureBox7;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private ProgressBar progressSendImage;
        private ComboBox comboTextAddr;
        private ComboBox comboGraphicsAddr;
        private ComboBox comboScreens;
        private TabPage tabAudio;
        private Button btnSendAudio;
        private ProgressBar progressSendAudioData;
        private Button btnOpenAudioFile;
        private Label label1;
        private Label label6;
        private TextBox txtAudioStartAddress;
        private TextBox txtAudioEndAddress;
        private Button btnPlayAudio;
        private Button btnSendText;
        private Button btnSendImage;
        private ProgressBar progressPlay;
        private Button btnCursorRight;
        private Button btnCursorDown;
        private Button btnCursorUp;
        private Button btnCursorLeft;
        private ComboBox comboCursor;
    }
}
