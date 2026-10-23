namespace Camera
{
    partial class LmiFormCamSet
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (cam != null) cam.ErrStr -= OnError;
                if (components != null) components.Dispose();
                // 单相机模式下，拼接页已从 TabControl 移除，也需释放。
                if (pageMerged != null) pageMerged.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LmiFormCamSet));
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.profileBar = new System.Windows.Forms.FlowLayoutPanel();
            this.labelProfile = new System.Windows.Forms.Label();
            this.names = new System.Windows.Forms.ComboBox();
            this.buttonNew = new System.Windows.Forms.Button();
            this.buttonConnect = new System.Windows.Forms.Button();
            this.buttonDisconnect = new System.Windows.Forms.Button();
            this.buttonApply = new System.Windows.Forms.Button();
            this.buttonSaveSettings = new System.Windows.Forms.Button();
            this.parameters = new System.Windows.Forms.TableLayoutPanel();
            this.groupAcquisition = new System.Windows.Forms.GroupBox();
            this.labelIpA = new System.Windows.Forms.Label();
            this.ipA = new System.Windows.Forms.TextBox();
            this.labelIpB = new System.Windows.Forms.Label();
            this.ipB = new System.Windows.Forms.TextBox();
            this.twoCameras = new System.Windows.Forms.CheckBox();
            this.outputGray = new System.Windows.Forms.CheckBox();
            this.labelTriggerMode = new System.Windows.Forms.Label();
            this.triggerMode = new System.Windows.Forms.ComboBox();
            this.labelFrequency = new System.Windows.Forms.Label();
            this.frequency = new System.Windows.Forms.NumericUpDown();
            this.labelExposure = new System.Windows.Forms.Label();
            this.exposure = new System.Windows.Forms.NumericUpDown();
            this.labelStartMode = new System.Windows.Forms.Label();
            this.startModePanel = new System.Windows.Forms.FlowLayoutPanel();
            this.softwareStart = new System.Windows.Forms.RadioButton();
            this.ioStart = new System.Windows.Forms.RadioButton();
            this.labelInputIndex = new System.Windows.Forms.Label();
            this.inputIndex = new System.Windows.Forms.NumericUpDown();
            this.labelTimeout = new System.Windows.Forms.Label();
            this.timeout = new System.Windows.Forms.NumericUpDown();
            this.groupImage = new System.Windows.Forms.GroupBox();
            this.labelStartOffset = new System.Windows.Forms.Label();
            this.startOffset = new System.Windows.Forms.NumericUpDown();
            this.labelCaptureRows = new System.Windows.Forms.Label();
            this.captureRows = new System.Windows.Forms.NumericUpDown();
            this.labelImageOffset = new System.Windows.Forms.Label();
            this.imageOffset = new System.Windows.Forms.NumericUpDown();
            this.labelImageRows = new System.Windows.Forms.Label();
            this.imageRows = new System.Windows.Forms.NumericUpDown();
            this.labelImageColumns = new System.Windows.Forms.Label();
            this.imageColumns = new System.Windows.Forms.NumericUpDown();
            this.labelXSpacing = new System.Windows.Forms.Label();
            this.xSpacing = new System.Windows.Forms.NumericUpDown();
            this.labelYSpacing = new System.Windows.Forms.Label();
            this.ySpacing = new System.Windows.Forms.NumericUpDown();
            this.labelEncoderResolution = new System.Windows.Forms.Label();
            this.encoderResolution = new System.Windows.Forms.NumericUpDown();
            this.labelDepthRange = new System.Windows.Forms.Label();
            this.depthRange = new System.Windows.Forms.NumericUpDown();
            this.labelDepthScale = new System.Windows.Forms.Label();
            this.depthScale = new System.Windows.Forms.Label();
            this.groupRoi = new System.Windows.Forms.GroupBox();
            this.setRoi = new System.Windows.Forms.CheckBox();
            this.labelRoiAX = new System.Windows.Forms.Label();
            this.roiAX = new System.Windows.Forms.NumericUpDown();
            this.labelRoiAZ = new System.Windows.Forms.Label();
            this.roiAZ = new System.Windows.Forms.NumericUpDown();
            this.labelRoiBX = new System.Windows.Forms.Label();
            this.roiBX = new System.Windows.Forms.NumericUpDown();
            this.labelRoiBZ = new System.Windows.Forms.Label();
            this.roiBZ = new System.Windows.Forms.NumericUpDown();
            this.labelRoiWidth = new System.Windows.Forms.Label();
            this.roiWidth = new System.Windows.Forms.NumericUpDown();
            this.labelRoiHeight = new System.Windows.Forms.Label();
            this.roiHeight = new System.Windows.Forms.NumericUpDown();
            this.roiHelp = new System.Windows.Forms.Label();
            this.labelHeightCenter = new System.Windows.Forms.Label();
            this.heightCenter = new System.Windows.Forms.NumericUpDown();
            this.autoHeightCenter = new System.Windows.Forms.CheckBox();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.buttonStart = new System.Windows.Forms.Button();
            this.buttonImmediate = new System.Windows.Forms.Button();
            this.buttonStop = new System.Windows.Forms.Button();
            this.calibration = new System.Windows.Forms.Button();
            this.cameraSelection = new System.Windows.Forms.ComboBox();
            this.displayMode = new System.Windows.Forms.ComboBox();
            this.buttonSaveImage = new System.Windows.Forms.Button();
            this.buttonShow3D = new System.Windows.Forms.Button();
            this.previews = new System.Windows.Forms.TabControl();
            this.pageCameras = new System.Windows.Forms.TabPage();
            this.previewLayout = new System.Windows.Forms.TableLayoutPanel();
            this.groupPreviewA = new System.Windows.Forms.GroupBox();
            this.windowA = new HalconDotNet.HWindowControl();
            this.groupPreviewB = new System.Windows.Forms.GroupBox();
            this.windowB = new HalconDotNet.HWindowControl();
            this.pageMerged = new System.Windows.Forms.TabPage();
            this.windowMerged = new HalconDotNet.HWindowControl();
            this.log = new System.Windows.Forms.TextBox();
            this.status = new System.Windows.Forms.Label();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.layout.SuspendLayout();
            this.profileBar.SuspendLayout();
            this.parameters.SuspendLayout();
            this.groupAcquisition.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.frequency)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.exposure)).BeginInit();
            this.startModePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inputIndex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeout)).BeginInit();
            this.groupImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.startOffset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.captureRows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageOffset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageRows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageColumns)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xSpacing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ySpacing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.encoderResolution)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.depthRange)).BeginInit();
            this.groupRoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.roiAX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiAZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiBX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiBZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightCenter)).BeginInit();
            this.actions.SuspendLayout();
            this.previews.SuspendLayout();
            this.pageCameras.SuspendLayout();
            this.previewLayout.SuspendLayout();
            this.groupPreviewA.SuspendLayout();
            this.groupPreviewB.SuspendLayout();
            this.pageMerged.SuspendLayout();
            this.SuspendLayout();
            // 
            // layout
            // 
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.profileBar, 0, 0);
            this.layout.Controls.Add(this.parameters, 0, 1);
            this.layout.Controls.Add(this.actions, 0, 2);
            this.layout.Controls.Add(this.previews, 0, 3);
            this.layout.Controls.Add(this.log, 0, 4);
            this.layout.Controls.Add(this.status, 0, 5);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(8);
            this.layout.RowCount = 6;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 298F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.layout.Size = new System.Drawing.Size(1260, 830);
            this.layout.TabIndex = 0;
            // 
            // profileBar
            // 
            this.profileBar.Controls.Add(this.labelProfile);
            this.profileBar.Controls.Add(this.names);
            this.profileBar.Controls.Add(this.buttonNew);
            this.profileBar.Controls.Add(this.buttonConnect);
            this.profileBar.Controls.Add(this.buttonDisconnect);
            this.profileBar.Controls.Add(this.buttonApply);
            this.profileBar.Controls.Add(this.buttonSaveSettings);
            this.profileBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.profileBar.Location = new System.Drawing.Point(11, 11);
            this.profileBar.Name = "profileBar";
            this.profileBar.Size = new System.Drawing.Size(1238, 36);
            this.profileBar.TabIndex = 0;
            this.profileBar.WrapContents = false;
            // 
            // labelProfile
            // 
            this.labelProfile.AutoSize = true;
            this.labelProfile.Location = new System.Drawing.Point(3, 8);
            this.labelProfile.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.labelProfile.Name = "labelProfile";
            this.labelProfile.Size = new System.Drawing.Size(56, 17);
            this.labelProfile.TabIndex = 0;
            this.labelProfile.Text = "参数组：";
            // 
            // names
            // 
            this.names.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.names.Location = new System.Drawing.Point(65, 3);
            this.names.Name = "names";
            this.names.Size = new System.Drawing.Size(185, 25);
            this.names.TabIndex = 1;
            this.names.SelectedIndexChanged += new System.EventHandler(this.SelectProfile);
            // 
            // buttonNew
            // 
            this.buttonNew.Location = new System.Drawing.Point(256, 3);
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(100, 30);
            this.buttonNew.TabIndex = 2;
            this.buttonNew.Text = "新建 / 复制";
            this.buttonNew.UseVisualStyleBackColor = true;
            this.buttonNew.Click += new System.EventHandler(this.NewProfileClick);
            // 
            // buttonConnect
            // 
            this.buttonConnect.Location = new System.Drawing.Point(362, 3);
            this.buttonConnect.Name = "buttonConnect";
            this.buttonConnect.Size = new System.Drawing.Size(86, 30);
            this.buttonConnect.TabIndex = 3;
            this.buttonConnect.Text = "打开连接";
            this.buttonConnect.UseVisualStyleBackColor = true;
            this.buttonConnect.Click += new System.EventHandler(this.ConnectClick);
            // 
            // buttonDisconnect
            // 
            this.buttonDisconnect.Location = new System.Drawing.Point(454, 3);
            this.buttonDisconnect.Name = "buttonDisconnect";
            this.buttonDisconnect.Size = new System.Drawing.Size(86, 30);
            this.buttonDisconnect.TabIndex = 4;
            this.buttonDisconnect.Text = "关闭连接";
            this.buttonDisconnect.UseVisualStyleBackColor = true;
            this.buttonDisconnect.Click += new System.EventHandler(this.DisconnectClick);
            // 
            // buttonApply
            // 
            this.buttonApply.Location = new System.Drawing.Point(546, 3);
            this.buttonApply.Name = "buttonApply";
            this.buttonApply.Size = new System.Drawing.Size(86, 30);
            this.buttonApply.TabIndex = 5;
            this.buttonApply.Text = "应用参数";
            this.buttonApply.UseVisualStyleBackColor = true;
            this.buttonApply.Click += new System.EventHandler(this.ApplyClick);
            // 
            // buttonSaveSettings
            // 
            this.buttonSaveSettings.Location = new System.Drawing.Point(638, 3);
            this.buttonSaveSettings.Name = "buttonSaveSettings";
            this.buttonSaveSettings.Size = new System.Drawing.Size(86, 30);
            this.buttonSaveSettings.TabIndex = 6;
            this.buttonSaveSettings.Text = "保存参数";
            this.buttonSaveSettings.UseVisualStyleBackColor = true;
            this.buttonSaveSettings.Click += new System.EventHandler(this.SaveSettingsClick);
            // 
            // parameters
            // 
            this.parameters.ColumnCount = 3;
            this.parameters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.parameters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.parameters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.parameters.Controls.Add(this.groupAcquisition, 0, 0);
            this.parameters.Controls.Add(this.groupImage, 1, 0);
            this.parameters.Controls.Add(this.groupRoi, 2, 0);
            this.parameters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.parameters.Location = new System.Drawing.Point(11, 53);
            this.parameters.Name = "parameters";
            this.parameters.RowCount = 1;
            this.parameters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.parameters.Size = new System.Drawing.Size(1238, 292);
            this.parameters.TabIndex = 1;
            // 
            // groupAcquisition
            // 
            this.groupAcquisition.Controls.Add(this.labelIpA);
            this.groupAcquisition.Controls.Add(this.ipA);
            this.groupAcquisition.Controls.Add(this.labelIpB);
            this.groupAcquisition.Controls.Add(this.ipB);
            this.groupAcquisition.Controls.Add(this.twoCameras);
            this.groupAcquisition.Controls.Add(this.outputGray);
            this.groupAcquisition.Controls.Add(this.labelTriggerMode);
            this.groupAcquisition.Controls.Add(this.triggerMode);
            this.groupAcquisition.Controls.Add(this.labelFrequency);
            this.groupAcquisition.Controls.Add(this.frequency);
            this.groupAcquisition.Controls.Add(this.labelExposure);
            this.groupAcquisition.Controls.Add(this.exposure);
            this.groupAcquisition.Controls.Add(this.labelStartMode);
            this.groupAcquisition.Controls.Add(this.startModePanel);
            this.groupAcquisition.Controls.Add(this.labelInputIndex);
            this.groupAcquisition.Controls.Add(this.inputIndex);
            this.groupAcquisition.Controls.Add(this.labelTimeout);
            this.groupAcquisition.Controls.Add(this.timeout);
            this.groupAcquisition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupAcquisition.Location = new System.Drawing.Point(3, 3);
            this.groupAcquisition.Name = "groupAcquisition";
            this.groupAcquisition.Size = new System.Drawing.Size(406, 286);
            this.groupAcquisition.TabIndex = 0;
            this.groupAcquisition.TabStop = false;
            this.groupAcquisition.Text = "连接与采集";
            // 
            // labelIpA
            // 
            this.labelIpA.Location = new System.Drawing.Point(10, 28);
            this.labelIpA.Name = "labelIpA";
            this.labelIpA.Size = new System.Drawing.Size(170, 20);
            this.labelIpA.TabIndex = 0;
            this.labelIpA.Text = "相机 A IP：";
            // 
            // ipA
            // 
            this.ipA.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ipA.Location = new System.Drawing.Point(182, 24);
            this.ipA.Name = "ipA";
            this.ipA.Size = new System.Drawing.Size(205, 23);
            this.ipA.TabIndex = 1;
            this.ipA.TextChanged += new System.EventHandler(this.Changed);
            // 
            // labelIpB
            // 
            this.labelIpB.Location = new System.Drawing.Point(10, 54);
            this.labelIpB.Name = "labelIpB";
            this.labelIpB.Size = new System.Drawing.Size(170, 20);
            this.labelIpB.TabIndex = 2;
            this.labelIpB.Text = "相机 B IP：";
            // 
            // ipB
            // 
            this.ipB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ipB.Location = new System.Drawing.Point(182, 50);
            this.ipB.Name = "ipB";
            this.ipB.Size = new System.Drawing.Size(205, 23);
            this.ipB.TabIndex = 3;
            this.ipB.TextChanged += new System.EventHandler(this.Changed);
            // 
            // twoCameras
            // 
            this.twoCameras.AutoSize = true;
            this.twoCameras.Location = new System.Drawing.Point(10, 79);
            this.twoCameras.Name = "twoCameras";
            this.twoCameras.Size = new System.Drawing.Size(112, 21);
            this.twoCameras.TabIndex = 4;
            this.twoCameras.Text = "双相机（A+B）";
            this.twoCameras.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // outputGray
            // 
            this.outputGray.AutoSize = true;
            this.outputGray.Location = new System.Drawing.Point(218, 79);
            this.outputGray.Name = "outputGray";
            this.outputGray.Size = new System.Drawing.Size(75, 21);
            this.outputGray.TabIndex = 5;
            this.outputGray.Text = "输出灰度";
            this.outputGray.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // labelTriggerMode
            // 
            this.labelTriggerMode.Location = new System.Drawing.Point(10, 106);
            this.labelTriggerMode.Name = "labelTriggerMode";
            this.labelTriggerMode.Size = new System.Drawing.Size(170, 20);
            this.labelTriggerMode.TabIndex = 6;
            this.labelTriggerMode.Text = "触发模式：";
            // 
            // triggerMode
            // 
            this.triggerMode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.triggerMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.triggerMode.Items.AddRange(new object[] {
            "编码器触发",
            "连续触发"});
            this.triggerMode.Location = new System.Drawing.Point(182, 102);
            this.triggerMode.Name = "triggerMode";
            this.triggerMode.Size = new System.Drawing.Size(205, 25);
            this.triggerMode.TabIndex = 7;
            this.triggerMode.SelectedIndexChanged += new System.EventHandler(this.Changed);
            // 
            // labelFrequency
            // 
            this.labelFrequency.Location = new System.Drawing.Point(10, 132);
            this.labelFrequency.Name = "labelFrequency";
            this.labelFrequency.Size = new System.Drawing.Size(170, 20);
            this.labelFrequency.TabIndex = 8;
            this.labelFrequency.Text = "连续采集频率 (Hz)：";
            // 
            // frequency
            // 
            this.frequency.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.frequency.DecimalPlaces = 2;
            this.frequency.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.frequency.Location = new System.Drawing.Point(182, 128);
            this.frequency.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.frequency.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.frequency.Name = "frequency";
            this.frequency.Size = new System.Drawing.Size(205, 23);
            this.frequency.TabIndex = 9;
            this.frequency.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.frequency.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelExposure
            // 
            this.labelExposure.Location = new System.Drawing.Point(10, 158);
            this.labelExposure.Name = "labelExposure";
            this.labelExposure.Size = new System.Drawing.Size(170, 20);
            this.labelExposure.TabIndex = 10;
            this.labelExposure.Text = "曝光时间 (μs)：";
            // 
            // exposure
            // 
            this.exposure.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.exposure.DecimalPlaces = 2;
            this.exposure.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.exposure.Location = new System.Drawing.Point(182, 154);
            this.exposure.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.exposure.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.exposure.Name = "exposure";
            this.exposure.Size = new System.Drawing.Size(205, 23);
            this.exposure.TabIndex = 11;
            this.exposure.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.exposure.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelStartMode
            // 
            this.labelStartMode.Location = new System.Drawing.Point(10, 184);
            this.labelStartMode.Name = "labelStartMode";
            this.labelStartMode.Size = new System.Drawing.Size(170, 20);
            this.labelStartMode.TabIndex = 12;
            this.labelStartMode.Text = "开始方式：";
            // 
            // startModePanel
            // 
            this.startModePanel.Controls.Add(this.softwareStart);
            this.startModePanel.Controls.Add(this.ioStart);
            this.startModePanel.Location = new System.Drawing.Point(179, 178);
            this.startModePanel.Name = "startModePanel";
            this.startModePanel.Size = new System.Drawing.Size(205, 27);
            this.startModePanel.TabIndex = 13;
            // 
            // softwareStart
            // 
            this.softwareStart.AutoSize = true;
            this.softwareStart.Checked = true;
            this.softwareStart.Location = new System.Drawing.Point(3, 3);
            this.softwareStart.Name = "softwareStart";
            this.softwareStart.Size = new System.Drawing.Size(50, 21);
            this.softwareStart.TabIndex = 0;
            this.softwareStart.TabStop = true;
            this.softwareStart.Text = "软件";
            this.softwareStart.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // ioStart
            // 
            this.ioStart.AutoSize = true;
            this.ioStart.Location = new System.Drawing.Point(59, 3);
            this.ioStart.Name = "ioStart";
            this.ioStart.Size = new System.Drawing.Size(40, 21);
            this.ioStart.TabIndex = 1;
            this.ioStart.Text = "IO";
            this.ioStart.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // labelInputIndex
            // 
            this.labelInputIndex.Location = new System.Drawing.Point(10, 210);
            this.labelInputIndex.Name = "labelInputIndex";
            this.labelInputIndex.Size = new System.Drawing.Size(170, 20);
            this.labelInputIndex.TabIndex = 14;
            this.labelInputIndex.Text = "开始输入索引：";
            // 
            // inputIndex
            // 
            this.inputIndex.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.inputIndex.Location = new System.Drawing.Point(182, 206);
            this.inputIndex.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.inputIndex.Name = "inputIndex";
            this.inputIndex.Size = new System.Drawing.Size(205, 23);
            this.inputIndex.TabIndex = 15;
            this.inputIndex.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelTimeout
            // 
            this.labelTimeout.Location = new System.Drawing.Point(10, 236);
            this.labelTimeout.Name = "labelTimeout";
            this.labelTimeout.Size = new System.Drawing.Size(170, 20);
            this.labelTimeout.TabIndex = 16;
            this.labelTimeout.Text = "采集超时 (ms)：";
            // 
            // timeout
            // 
            this.timeout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.timeout.Location = new System.Drawing.Point(182, 232);
            this.timeout.Maximum = new decimal(new int[] {
            3600000,
            0,
            0,
            0});
            this.timeout.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.timeout.Name = "timeout";
            this.timeout.Size = new System.Drawing.Size(205, 23);
            this.timeout.TabIndex = 17;
            this.timeout.Value = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.timeout.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // groupImage
            // 
            this.groupImage.Controls.Add(this.labelStartOffset);
            this.groupImage.Controls.Add(this.startOffset);
            this.groupImage.Controls.Add(this.labelCaptureRows);
            this.groupImage.Controls.Add(this.captureRows);
            this.groupImage.Controls.Add(this.labelImageOffset);
            this.groupImage.Controls.Add(this.imageOffset);
            this.groupImage.Controls.Add(this.labelImageRows);
            this.groupImage.Controls.Add(this.imageRows);
            this.groupImage.Controls.Add(this.labelImageColumns);
            this.groupImage.Controls.Add(this.imageColumns);
            this.groupImage.Controls.Add(this.labelXSpacing);
            this.groupImage.Controls.Add(this.xSpacing);
            this.groupImage.Controls.Add(this.labelYSpacing);
            this.groupImage.Controls.Add(this.ySpacing);
            this.groupImage.Controls.Add(this.labelEncoderResolution);
            this.groupImage.Controls.Add(this.encoderResolution);
            this.groupImage.Controls.Add(this.labelDepthRange);
            this.groupImage.Controls.Add(this.depthRange);
            this.groupImage.Controls.Add(this.labelDepthScale);
            this.groupImage.Controls.Add(this.depthScale);
            this.groupImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupImage.Location = new System.Drawing.Point(415, 3);
            this.groupImage.Name = "groupImage";
            this.groupImage.Size = new System.Drawing.Size(406, 286);
            this.groupImage.TabIndex = 1;
            this.groupImage.TabStop = false;
            this.groupImage.Text = "图像与分辨率";
            // 
            // labelStartOffset
            // 
            this.labelStartOffset.Location = new System.Drawing.Point(10, 28);
            this.labelStartOffset.Name = "labelStartOffset";
            this.labelStartOffset.Size = new System.Drawing.Size(170, 20);
            this.labelStartOffset.TabIndex = 0;
            this.labelStartOffset.Text = "开始偏移 (行)：";
            // 
            // startOffset
            // 
            this.startOffset.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.startOffset.Location = new System.Drawing.Point(182, 24);
            this.startOffset.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.startOffset.Name = "startOffset";
            this.startOffset.Size = new System.Drawing.Size(205, 23);
            this.startOffset.TabIndex = 1;
            this.toolTip.SetToolTip(this.startOffset, "额外采集并丢弃的前导行；与图像起点相加后截取。");
            this.startOffset.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelCaptureRows
            // 
            this.labelCaptureRows.Location = new System.Drawing.Point(10, 54);
            this.labelCaptureRows.Name = "labelCaptureRows";
            this.labelCaptureRows.Size = new System.Drawing.Size(170, 20);
            this.labelCaptureRows.TabIndex = 2;
            this.labelCaptureRows.Text = "采集长度 (行)：";
            // 
            // captureRows
            // 
            this.captureRows.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.captureRows.Location = new System.Drawing.Point(182, 50);
            this.captureRows.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.captureRows.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.captureRows.Name = "captureRows";
            this.captureRows.Size = new System.Drawing.Size(205, 23);
            this.captureRows.TabIndex = 3;
            this.captureRows.Value = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.captureRows.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelImageOffset
            // 
            this.labelImageOffset.Location = new System.Drawing.Point(10, 80);
            this.labelImageOffset.Name = "labelImageOffset";
            this.labelImageOffset.Size = new System.Drawing.Size(170, 20);
            this.labelImageOffset.TabIndex = 4;
            this.labelImageOffset.Text = "图像起点 (行)：";
            // 
            // imageOffset
            // 
            this.imageOffset.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.imageOffset.Location = new System.Drawing.Point(182, 76);
            this.imageOffset.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.imageOffset.Name = "imageOffset";
            this.imageOffset.Size = new System.Drawing.Size(205, 23);
            this.imageOffset.TabIndex = 5;
            this.imageOffset.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelImageRows
            // 
            this.labelImageRows.Location = new System.Drawing.Point(10, 106);
            this.labelImageRows.Name = "labelImageRows";
            this.labelImageRows.Size = new System.Drawing.Size(170, 20);
            this.labelImageRows.TabIndex = 6;
            this.labelImageRows.Text = "图像高度 (行)：";
            // 
            // imageRows
            // 
            this.imageRows.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.imageRows.Location = new System.Drawing.Point(182, 102);
            this.imageRows.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.imageRows.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.imageRows.Name = "imageRows";
            this.imageRows.Size = new System.Drawing.Size(205, 23);
            this.imageRows.TabIndex = 7;
            this.imageRows.Value = new decimal(new int[] {
            9000,
            0,
            0,
            0});
            this.imageRows.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelImageColumns
            // 
            this.labelImageColumns.Location = new System.Drawing.Point(10, 132);
            this.labelImageColumns.Name = "labelImageColumns";
            this.labelImageColumns.Size = new System.Drawing.Size(170, 20);
            this.labelImageColumns.TabIndex = 8;
            this.labelImageColumns.Text = "图像宽度 (0=完整)：";
            // 
            // imageColumns
            // 
            this.imageColumns.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.imageColumns.Location = new System.Drawing.Point(182, 128);
            this.imageColumns.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.imageColumns.Name = "imageColumns";
            this.imageColumns.Size = new System.Drawing.Size(205, 23);
            this.imageColumns.TabIndex = 9;
            this.toolTip.SetToolTip(this.imageColumns, "0 使用设备返回的完整宽度；非 0 时从左侧截取指定宽度。");
            this.imageColumns.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelXSpacing
            // 
            this.labelXSpacing.Location = new System.Drawing.Point(10, 158);
            this.labelXSpacing.Name = "labelXSpacing";
            this.labelXSpacing.Size = new System.Drawing.Size(170, 20);
            this.labelXSpacing.TabIndex = 10;
            this.labelXSpacing.Text = "X 输出间距 (mm)：";
            // 
            // xSpacing
            // 
            this.xSpacing.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.xSpacing.DecimalPlaces = 6;
            this.xSpacing.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.xSpacing.Location = new System.Drawing.Point(182, 154);
            this.xSpacing.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.xSpacing.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            393216});
            this.xSpacing.Name = "xSpacing";
            this.xSpacing.Size = new System.Drawing.Size(205, 23);
            this.xSpacing.TabIndex = 11;
            this.toolTip.SetToolTip(this.xSpacing, "支持时设置硬件间距，否则依据实际 X 坐标最近邻重采样。");
            this.xSpacing.Value = new decimal(new int[] {
            2,
            0,
            0,
            131072});
            this.xSpacing.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelYSpacing
            // 
            this.labelYSpacing.Location = new System.Drawing.Point(10, 184);
            this.labelYSpacing.Name = "labelYSpacing";
            this.labelYSpacing.Size = new System.Drawing.Size(170, 20);
            this.labelYSpacing.TabIndex = 12;
            this.labelYSpacing.Text = "Y 采样间距 (mm)：";
            // 
            // ySpacing
            // 
            this.ySpacing.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ySpacing.DecimalPlaces = 6;
            this.ySpacing.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.ySpacing.Location = new System.Drawing.Point(182, 180);
            this.ySpacing.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.ySpacing.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            393216});
            this.ySpacing.Name = "ySpacing";
            this.ySpacing.Size = new System.Drawing.Size(205, 23);
            this.ySpacing.TabIndex = 13;
            this.ySpacing.Value = new decimal(new int[] {
            2,
            0,
            0,
            131072});
            this.ySpacing.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelEncoderResolution
            // 
            this.labelEncoderResolution.Location = new System.Drawing.Point(10, 210);
            this.labelEncoderResolution.Name = "labelEncoderResolution";
            this.labelEncoderResolution.Size = new System.Drawing.Size(170, 20);
            this.labelEncoderResolution.TabIndex = 14;
            this.labelEncoderResolution.Text = "编码器分辨率 (mm/tick)：";
            // 
            // encoderResolution
            // 
            this.encoderResolution.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.encoderResolution.DecimalPlaces = 8;
            this.encoderResolution.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.encoderResolution.Location = new System.Drawing.Point(182, 206);
            this.encoderResolution.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.encoderResolution.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            524288});
            this.encoderResolution.Name = "encoderResolution";
            this.encoderResolution.Size = new System.Drawing.Size(205, 23);
            this.encoderResolution.TabIndex = 15;
            this.toolTip.SetToolTip(this.encoderResolution, "编码器和机械机构对应的 mm/tick，替代其他厂商的编码器分频参数。");
            this.encoderResolution.Value = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.encoderResolution.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelDepthRange
            // 
            this.labelDepthRange.Location = new System.Drawing.Point(10, 236);
            this.labelDepthRange.Name = "labelDepthRange";
            this.labelDepthRange.Size = new System.Drawing.Size(170, 20);
            this.labelDepthRange.TabIndex = 16;
            this.labelDepthRange.Text = "深度视野 (mm)：";
            // 
            // depthRange
            // 
            this.depthRange.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.depthRange.DecimalPlaces = 4;
            this.depthRange.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.depthRange.Location = new System.Drawing.Point(182, 232);
            this.depthRange.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.depthRange.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.depthRange.Name = "depthRange";
            this.depthRange.Size = new System.Drawing.Size(205, 23);
            this.depthRange.TabIndex = 17;
            this.toolTip.SetToolTip(this.depthRange, "16 位高度图以 0 为中心映射；超出范围的高度在 16 位图中为无效点。");
            this.depthRange.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.depthRange.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelDepthScale
            // 
            this.labelDepthScale.Location = new System.Drawing.Point(10, 262);
            this.labelDepthScale.Name = "labelDepthScale";
            this.labelDepthScale.Size = new System.Drawing.Size(170, 20);
            this.labelDepthScale.TabIndex = 18;
            this.labelDepthScale.Text = "高度图换算：";
            // 
            // depthScale
            // 
            this.depthScale.Location = new System.Drawing.Point(182, 262);
            this.depthScale.Name = "depthScale";
            this.depthScale.Size = new System.Drawing.Size(205, 20);
            this.depthScale.TabIndex = 19;
            this.depthScale.Text = "-- mm/灰度";
            // 
            // groupRoi
            // 
            this.groupRoi.Controls.Add(this.setRoi);
            this.groupRoi.Controls.Add(this.labelRoiAX);
            this.groupRoi.Controls.Add(this.roiAX);
            this.groupRoi.Controls.Add(this.labelRoiAZ);
            this.groupRoi.Controls.Add(this.roiAZ);
            this.groupRoi.Controls.Add(this.labelRoiBX);
            this.groupRoi.Controls.Add(this.roiBX);
            this.groupRoi.Controls.Add(this.labelRoiBZ);
            this.groupRoi.Controls.Add(this.roiBZ);
            this.groupRoi.Controls.Add(this.labelRoiWidth);
            this.groupRoi.Controls.Add(this.roiWidth);
            this.groupRoi.Controls.Add(this.labelRoiHeight);
            this.groupRoi.Controls.Add(this.roiHeight);
            this.groupRoi.Controls.Add(this.roiHelp);
            this.groupRoi.Controls.Add(this.labelHeightCenter);
            this.groupRoi.Controls.Add(this.heightCenter);
            this.groupRoi.Controls.Add(this.autoHeightCenter);
            this.groupRoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupRoi.Location = new System.Drawing.Point(827, 3);
            this.groupRoi.Name = "groupRoi";
            this.groupRoi.Size = new System.Drawing.Size(408, 286);
            this.groupRoi.TabIndex = 2;
            this.groupRoi.TabStop = false;
            this.groupRoi.Text = "硬件 ROI（mm）";
            // 
            // setRoi
            // 
            this.setRoi.AutoSize = true;
            this.setRoi.Location = new System.Drawing.Point(10, 27);
            this.setRoi.Name = "setRoi";
            this.setRoi.Size = new System.Drawing.Size(235, 21);
            this.setRoi.TabIndex = 0;
            this.setRoi.Text = "设置硬件 ROI（关闭时沿用设备 ROI）";
            this.setRoi.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // labelRoiAX
            // 
            this.labelRoiAX.Location = new System.Drawing.Point(10, 54);
            this.labelRoiAX.Name = "labelRoiAX";
            this.labelRoiAX.Size = new System.Drawing.Size(170, 20);
            this.labelRoiAX.TabIndex = 1;
            this.labelRoiAX.Text = "A 头 X 起点：";
            // 
            // roiAX
            // 
            this.roiAX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.roiAX.DecimalPlaces = 4;
            this.roiAX.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiAX.Location = new System.Drawing.Point(182, 50);
            this.roiAX.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.roiAX.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.roiAX.Name = "roiAX";
            this.roiAX.Size = new System.Drawing.Size(207, 23);
            this.roiAX.TabIndex = 2;
            this.roiAX.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelRoiAZ
            // 
            this.labelRoiAZ.Location = new System.Drawing.Point(10, 80);
            this.labelRoiAZ.Name = "labelRoiAZ";
            this.labelRoiAZ.Size = new System.Drawing.Size(170, 20);
            this.labelRoiAZ.TabIndex = 3;
            this.labelRoiAZ.Text = "A 头 Z 起点：";
            // 
            // roiAZ
            // 
            this.roiAZ.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.roiAZ.DecimalPlaces = 4;
            this.roiAZ.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiAZ.Location = new System.Drawing.Point(182, 76);
            this.roiAZ.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.roiAZ.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.roiAZ.Name = "roiAZ";
            this.roiAZ.Size = new System.Drawing.Size(207, 23);
            this.roiAZ.TabIndex = 4;
            this.roiAZ.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelRoiBX
            // 
            this.labelRoiBX.Location = new System.Drawing.Point(10, 106);
            this.labelRoiBX.Name = "labelRoiBX";
            this.labelRoiBX.Size = new System.Drawing.Size(170, 20);
            this.labelRoiBX.TabIndex = 5;
            this.labelRoiBX.Text = "B 头 X 起点：";
            // 
            // roiBX
            // 
            this.roiBX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.roiBX.DecimalPlaces = 4;
            this.roiBX.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiBX.Location = new System.Drawing.Point(182, 102);
            this.roiBX.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.roiBX.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.roiBX.Name = "roiBX";
            this.roiBX.Size = new System.Drawing.Size(207, 23);
            this.roiBX.TabIndex = 6;
            this.roiBX.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelRoiBZ
            // 
            this.labelRoiBZ.Location = new System.Drawing.Point(10, 132);
            this.labelRoiBZ.Name = "labelRoiBZ";
            this.labelRoiBZ.Size = new System.Drawing.Size(170, 20);
            this.labelRoiBZ.TabIndex = 7;
            this.labelRoiBZ.Text = "B 头 Z 起点：";
            // 
            // roiBZ
            // 
            this.roiBZ.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.roiBZ.DecimalPlaces = 4;
            this.roiBZ.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiBZ.Location = new System.Drawing.Point(182, 128);
            this.roiBZ.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.roiBZ.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.roiBZ.Name = "roiBZ";
            this.roiBZ.Size = new System.Drawing.Size(207, 23);
            this.roiBZ.TabIndex = 8;
            this.roiBZ.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelRoiWidth
            // 
            this.labelRoiWidth.Location = new System.Drawing.Point(10, 158);
            this.labelRoiWidth.Name = "labelRoiWidth";
            this.labelRoiWidth.Size = new System.Drawing.Size(170, 20);
            this.labelRoiWidth.TabIndex = 9;
            this.labelRoiWidth.Text = "ROI 宽度：";
            // 
            // roiWidth
            // 
            this.roiWidth.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.roiWidth.DecimalPlaces = 4;
            this.roiWidth.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiWidth.Location = new System.Drawing.Point(182, 154);
            this.roiWidth.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.roiWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.roiWidth.Name = "roiWidth";
            this.roiWidth.Size = new System.Drawing.Size(207, 23);
            this.roiWidth.TabIndex = 10;
            this.roiWidth.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.roiWidth.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelRoiHeight
            // 
            this.labelRoiHeight.Location = new System.Drawing.Point(10, 184);
            this.labelRoiHeight.Name = "labelRoiHeight";
            this.labelRoiHeight.Size = new System.Drawing.Size(170, 20);
            this.labelRoiHeight.TabIndex = 11;
            this.labelRoiHeight.Text = "ROI 深度：";
            // 
            // roiHeight
            // 
            this.roiHeight.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.roiHeight.DecimalPlaces = 4;
            this.roiHeight.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiHeight.Location = new System.Drawing.Point(182, 180);
            this.roiHeight.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.roiHeight.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.roiHeight.Name = "roiHeight";
            this.roiHeight.Size = new System.Drawing.Size(207, 23);
            this.roiHeight.TabIndex = 12;
            this.roiHeight.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.roiHeight.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // roiHelp
            // 
            this.roiHelp.ForeColor = System.Drawing.Color.DimGray;
            this.roiHelp.Location = new System.Drawing.Point(10, 259);
            this.roiHelp.Name = "roiHelp";
            this.roiHelp.Size = new System.Drawing.Size(380, 20);
            this.roiHelp.TabIndex = 13;
            this.roiHelp.Text = "A/B 共用零位；修改后请重新标定并保存。";
            // 
            // labelHeightCenter
            // 
            this.labelHeightCenter.Location = new System.Drawing.Point(10, 210);
            this.labelHeightCenter.Name = "labelHeightCenter";
            this.labelHeightCenter.Size = new System.Drawing.Size(170, 20);
            this.labelHeightCenter.TabIndex = 14;
            this.labelHeightCenter.Text = "高度零位 (mm)：";
            // 
            // heightCenter
            // 
            this.heightCenter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.heightCenter.DecimalPlaces = 5;
            this.heightCenter.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.heightCenter.Location = new System.Drawing.Point(182, 206);
            this.heightCenter.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            327680});
            this.heightCenter.Minimum = new decimal(new int[] {
            2147483647,
            0,
            0,
            -2147155968});
            this.heightCenter.Name = "heightCenter";
            this.heightCenter.Size = new System.Drawing.Size(207, 23);
            this.heightCenter.TabIndex = 15;
            this.toolTip.SetToolTip(this.heightCenter, "固定高度零位只平移 LMI 高度，不修改深度视野、深度刻度或旧算法。A/B 共用同一零位。");
            this.heightCenter.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // autoHeightCenter
            // 
            this.autoHeightCenter.AutoSize = true;
            this.autoHeightCenter.Location = new System.Drawing.Point(10, 235);
            this.autoHeightCenter.Name = "autoHeightCenter";
            this.autoHeightCenter.Size = new System.Drawing.Size(207, 21);
            this.autoHeightCenter.TabIndex = 16;
            this.autoHeightCenter.Text = "下次采集确定高度零位（仅一次）";
            this.toolTip.SetToolTip(this.autoHeightCenter, "仅下一次有效采集确定一次，随后关闭；确定后请保存参数。不会逐帧自动归零。");
            this.autoHeightCenter.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // actions
            // 
            this.actions.Controls.Add(this.buttonStart);
            this.actions.Controls.Add(this.buttonImmediate);
            this.actions.Controls.Add(this.buttonStop);
            this.actions.Controls.Add(this.calibration);
            this.actions.Controls.Add(this.cameraSelection);
            this.actions.Controls.Add(this.displayMode);
            this.actions.Controls.Add(this.buttonSaveImage);
            this.actions.Controls.Add(this.buttonShow3D);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.Location = new System.Drawing.Point(11, 351);
            this.actions.Name = "actions";
            this.actions.Size = new System.Drawing.Size(1238, 36);
            this.actions.TabIndex = 2;
            this.actions.WrapContents = false;
            // 
            // buttonStart
            // 
            this.buttonStart.Location = new System.Drawing.Point(3, 3);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(70, 30);
            this.buttonStart.TabIndex = 0;
            this.buttonStart.Text = "开始";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.StartClick);
            // 
            // buttonImmediate
            // 
            this.buttonImmediate.Location = new System.Drawing.Point(79, 3);
            this.buttonImmediate.Name = "buttonImmediate";
            this.buttonImmediate.Size = new System.Drawing.Size(110, 30);
            this.buttonImmediate.TabIndex = 1;
            this.buttonImmediate.Text = "立即开始采图";
            this.buttonImmediate.UseVisualStyleBackColor = true;
            this.buttonImmediate.Click += new System.EventHandler(this.ImmediateClick);
            // 
            // buttonStop
            // 
            this.buttonStop.Location = new System.Drawing.Point(195, 3);
            this.buttonStop.Name = "buttonStop";
            this.buttonStop.Size = new System.Drawing.Size(70, 30);
            this.buttonStop.TabIndex = 2;
            this.buttonStop.Text = "停止";
            this.buttonStop.UseVisualStyleBackColor = true;
            this.buttonStop.Click += new System.EventHandler(this.StopClick);
            // 
            // calibration
            // 
            this.calibration.Location = new System.Drawing.Point(271, 3);
            this.calibration.Name = "calibration";
            this.calibration.Size = new System.Drawing.Size(100, 30);
            this.calibration.TabIndex = 3;
            this.calibration.Text = "双相机标定";
            this.calibration.UseVisualStyleBackColor = true;
            this.calibration.Click += new System.EventHandler(this.CalibrationClick);
            // 
            // cameraSelection
            // 
            this.cameraSelection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cameraSelection.Location = new System.Drawing.Point(386, 5);
            this.cameraSelection.Margin = new System.Windows.Forms.Padding(12, 5, 3, 3);
            this.cameraSelection.Name = "cameraSelection";
            this.cameraSelection.Size = new System.Drawing.Size(105, 25);
            this.cameraSelection.TabIndex = 4;
            this.cameraSelection.SelectedIndexChanged += new System.EventHandler(this.PreviewChanged);
            // 
            // displayMode
            // 
            this.displayMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.displayMode.Location = new System.Drawing.Point(497, 5);
            this.displayMode.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.displayMode.Name = "displayMode";
            this.displayMode.Size = new System.Drawing.Size(115, 25);
            this.displayMode.TabIndex = 5;
            this.displayMode.SelectedIndexChanged += new System.EventHandler(this.PreviewChanged);
            // 
            // buttonSaveImage
            // 
            this.buttonSaveImage.Location = new System.Drawing.Point(618, 3);
            this.buttonSaveImage.Name = "buttonSaveImage";
            this.buttonSaveImage.Size = new System.Drawing.Size(110, 30);
            this.buttonSaveImage.TabIndex = 6;
            this.buttonSaveImage.Text = "保存当前图像";
            this.toolTip.SetToolTip(this.buttonSaveImage, "默认保存检测用 16 位单通道高度图，与当前预览模式无关。当前显示图可单独导出用于预览。");
            this.buttonSaveImage.UseVisualStyleBackColor = true;
            this.buttonSaveImage.Click += new System.EventHandler(this.SaveImageClick);
            // 
            // buttonShow3D
            // 
            this.buttonShow3D.Location = new System.Drawing.Point(734, 3);
            this.buttonShow3D.Name = "buttonShow3D";
            this.buttonShow3D.Size = new System.Drawing.Size(85, 30);
            this.buttonShow3D.TabIndex = 7;
            this.buttonShow3D.Text = "3D 查看";
            this.buttonShow3D.UseVisualStyleBackColor = true;
            this.buttonShow3D.Click += new System.EventHandler(this.Show3DClick);
            // 
            // previews
            // 
            this.previews.Controls.Add(this.pageCameras);
            this.previews.Controls.Add(this.pageMerged);
            this.previews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previews.Location = new System.Drawing.Point(11, 393);
            this.previews.Name = "previews";
            this.previews.SelectedIndex = 0;
            this.previews.Size = new System.Drawing.Size(1238, 324);
            this.previews.TabIndex = 3;
            this.previews.SelectedIndexChanged += new System.EventHandler(this.PreviewChanged);
            // 
            // pageCameras
            // 
            this.pageCameras.Controls.Add(this.previewLayout);
            this.pageCameras.Location = new System.Drawing.Point(4, 26);
            this.pageCameras.Name = "pageCameras";
            this.pageCameras.Size = new System.Drawing.Size(1230, 294);
            this.pageCameras.TabIndex = 0;
            this.pageCameras.Text = "相机图像";
            this.pageCameras.UseVisualStyleBackColor = true;
            // 
            // previewLayout
            // 
            this.previewLayout.ColumnCount = 2;
            this.previewLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.previewLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.previewLayout.Controls.Add(this.groupPreviewA, 0, 0);
            this.previewLayout.Controls.Add(this.groupPreviewB, 1, 0);
            this.previewLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewLayout.Location = new System.Drawing.Point(0, 0);
            this.previewLayout.Name = "previewLayout";
            this.previewLayout.RowCount = 1;
            this.previewLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.previewLayout.Size = new System.Drawing.Size(1230, 294);
            this.previewLayout.TabIndex = 0;
            // 
            // groupPreviewA
            // 
            this.groupPreviewA.Controls.Add(this.windowA);
            this.groupPreviewA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupPreviewA.Location = new System.Drawing.Point(3, 3);
            this.groupPreviewA.Name = "groupPreviewA";
            this.groupPreviewA.Size = new System.Drawing.Size(609, 288);
            this.groupPreviewA.TabIndex = 0;
            this.groupPreviewA.TabStop = false;
            this.groupPreviewA.Text = "相机 A";
            // 
            // windowA
            // 
            this.windowA.BackColor = System.Drawing.Color.Black;
            this.windowA.BorderColor = System.Drawing.Color.Black;
            this.windowA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.windowA.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.windowA.Location = new System.Drawing.Point(3, 19);
            this.windowA.Name = "windowA";
            this.windowA.Size = new System.Drawing.Size(603, 266);
            this.windowA.TabIndex = 0;
            this.windowA.WindowSize = new System.Drawing.Size(603, 266);
            // 
            // groupPreviewB
            // 
            this.groupPreviewB.Controls.Add(this.windowB);
            this.groupPreviewB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupPreviewB.Location = new System.Drawing.Point(618, 3);
            this.groupPreviewB.Name = "groupPreviewB";
            this.groupPreviewB.Size = new System.Drawing.Size(609, 288);
            this.groupPreviewB.TabIndex = 1;
            this.groupPreviewB.TabStop = false;
            this.groupPreviewB.Text = "相机 B";
            // 
            // windowB
            // 
            this.windowB.BackColor = System.Drawing.Color.Black;
            this.windowB.BorderColor = System.Drawing.Color.Black;
            this.windowB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.windowB.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.windowB.Location = new System.Drawing.Point(3, 19);
            this.windowB.Name = "windowB";
            this.windowB.Size = new System.Drawing.Size(603, 266);
            this.windowB.TabIndex = 0;
            this.windowB.WindowSize = new System.Drawing.Size(603, 266);
            // 
            // pageMerged
            // 
            this.pageMerged.Controls.Add(this.windowMerged);
            this.pageMerged.Location = new System.Drawing.Point(4, 26);
            this.pageMerged.Name = "pageMerged";
            this.pageMerged.Size = new System.Drawing.Size(1230, 294);
            this.pageMerged.TabIndex = 1;
            this.pageMerged.Text = "双相机拼接";
            this.pageMerged.UseVisualStyleBackColor = true;
            // 
            // windowMerged
            // 
            this.windowMerged.BackColor = System.Drawing.Color.Black;
            this.windowMerged.BorderColor = System.Drawing.Color.Black;
            this.windowMerged.Dock = System.Windows.Forms.DockStyle.Fill;
            this.windowMerged.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.windowMerged.Location = new System.Drawing.Point(0, 0);
            this.windowMerged.Name = "windowMerged";
            this.windowMerged.Size = new System.Drawing.Size(1230, 294);
            this.windowMerged.TabIndex = 0;
            this.windowMerged.WindowSize = new System.Drawing.Size(1230, 294);
            // 
            // log
            // 
            this.log.Dock = System.Windows.Forms.DockStyle.Fill;
            this.log.Location = new System.Drawing.Point(11, 723);
            this.log.Multiline = true;
            this.log.Name = "log";
            this.log.ReadOnly = true;
            this.log.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.log.Size = new System.Drawing.Size(1238, 70);
            this.log.TabIndex = 4;
            // 
            // status
            // 
            this.status.AutoEllipsis = true;
            this.status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status.Location = new System.Drawing.Point(11, 796);
            this.status.Name = "status";
            this.status.Padding = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.status.Size = new System.Drawing.Size(1238, 26);
            this.status.TabIndex = 5;
            this.status.Text = "就绪";
            // 
            // timer
            // 
            this.timer.Tick += new System.EventHandler(this.Poll);
            // 
            // LmiFormCamSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1260, 830);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1120, 780);
            this.Name = "LmiFormCamSet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "LMI Gocator 相机参数设置";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OnFormClosing);
            this.Load += new System.EventHandler(this.OnFormLoad);
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.profileBar.ResumeLayout(false);
            this.profileBar.PerformLayout();
            this.parameters.ResumeLayout(false);
            this.groupAcquisition.ResumeLayout(false);
            this.groupAcquisition.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.frequency)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.exposure)).EndInit();
            this.startModePanel.ResumeLayout(false);
            this.startModePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inputIndex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeout)).EndInit();
            this.groupImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.startOffset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.captureRows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageOffset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageRows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageColumns)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xSpacing)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ySpacing)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.encoderResolution)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.depthRange)).EndInit();
            this.groupRoi.ResumeLayout(false);
            this.groupRoi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.roiAX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiAZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiBX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiBZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.heightCenter)).EndInit();
            this.actions.ResumeLayout(false);
            this.previews.ResumeLayout(false);
            this.pageCameras.ResumeLayout(false);
            this.previewLayout.ResumeLayout(false);
            this.groupPreviewA.ResumeLayout(false);
            this.groupPreviewB.ResumeLayout(false);
            this.pageMerged.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.FlowLayoutPanel profileBar;
        private System.Windows.Forms.Label labelProfile;
        private System.Windows.Forms.ComboBox names;
        private System.Windows.Forms.TableLayoutPanel parameters;
        private System.Windows.Forms.GroupBox groupAcquisition;
        private System.Windows.Forms.GroupBox groupImage;
        private System.Windows.Forms.GroupBox groupRoi;
        private System.Windows.Forms.Label labelIpA;
        private System.Windows.Forms.TextBox ipA;
        private System.Windows.Forms.Label labelIpB;
        private System.Windows.Forms.TextBox ipB;
        private System.Windows.Forms.CheckBox twoCameras;
        private System.Windows.Forms.CheckBox outputGray;
        private System.Windows.Forms.Label labelTriggerMode;
        private System.Windows.Forms.ComboBox triggerMode;
        private System.Windows.Forms.Label labelFrequency;
        private System.Windows.Forms.NumericUpDown frequency;
        private System.Windows.Forms.Label labelExposure;
        private System.Windows.Forms.NumericUpDown exposure;
        private System.Windows.Forms.Label labelStartMode;
        private System.Windows.Forms.FlowLayoutPanel startModePanel;
        private System.Windows.Forms.RadioButton softwareStart;
        private System.Windows.Forms.RadioButton ioStart;
        private System.Windows.Forms.Label labelInputIndex;
        private System.Windows.Forms.NumericUpDown inputIndex;
        private System.Windows.Forms.Label labelTimeout;
        private System.Windows.Forms.NumericUpDown timeout;
        private System.Windows.Forms.Label labelStartOffset;
        private System.Windows.Forms.NumericUpDown startOffset;
        private System.Windows.Forms.Label labelCaptureRows;
        private System.Windows.Forms.NumericUpDown captureRows;
        private System.Windows.Forms.Label labelImageOffset;
        private System.Windows.Forms.NumericUpDown imageOffset;
        private System.Windows.Forms.Label labelImageRows;
        private System.Windows.Forms.NumericUpDown imageRows;
        private System.Windows.Forms.Label labelImageColumns;
        private System.Windows.Forms.NumericUpDown imageColumns;
        private System.Windows.Forms.Label labelXSpacing;
        private System.Windows.Forms.NumericUpDown xSpacing;
        private System.Windows.Forms.Label labelYSpacing;
        private System.Windows.Forms.NumericUpDown ySpacing;
        private System.Windows.Forms.Label labelEncoderResolution;
        private System.Windows.Forms.NumericUpDown encoderResolution;
        private System.Windows.Forms.Label labelDepthRange;
        private System.Windows.Forms.NumericUpDown depthRange;
        private System.Windows.Forms.Label labelDepthScale;
        private System.Windows.Forms.Label depthScale;
        private System.Windows.Forms.CheckBox setRoi;
        private System.Windows.Forms.Label labelRoiAX;
        private System.Windows.Forms.NumericUpDown roiAX;
        private System.Windows.Forms.Label labelRoiAZ;
        private System.Windows.Forms.NumericUpDown roiAZ;
        private System.Windows.Forms.Label labelRoiBX;
        private System.Windows.Forms.NumericUpDown roiBX;
        private System.Windows.Forms.Label labelRoiBZ;
        private System.Windows.Forms.NumericUpDown roiBZ;
        private System.Windows.Forms.Label labelRoiWidth;
        private System.Windows.Forms.NumericUpDown roiWidth;
        private System.Windows.Forms.Label labelRoiHeight;
        private System.Windows.Forms.NumericUpDown roiHeight;
        private System.Windows.Forms.Label roiHelp;
        private System.Windows.Forms.Label labelHeightCenter;
        private System.Windows.Forms.NumericUpDown heightCenter;
        private System.Windows.Forms.CheckBox autoHeightCenter;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.ComboBox cameraSelection;
        private System.Windows.Forms.ComboBox displayMode;
        private System.Windows.Forms.Button buttonNew;
        private System.Windows.Forms.Button buttonConnect;
        private System.Windows.Forms.Button buttonDisconnect;
        private System.Windows.Forms.Button buttonApply;
        private System.Windows.Forms.Button buttonSaveSettings;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonImmediate;
        private System.Windows.Forms.Button buttonStop;
        private System.Windows.Forms.Button calibration;
        private System.Windows.Forms.Button buttonSaveImage;
        private System.Windows.Forms.Button buttonShow3D;
        private System.Windows.Forms.TabControl previews;
        private System.Windows.Forms.TabPage pageCameras;
        private System.Windows.Forms.TabPage pageMerged;
        private System.Windows.Forms.TableLayoutPanel previewLayout;
        private System.Windows.Forms.GroupBox groupPreviewA;
        private System.Windows.Forms.GroupBox groupPreviewB;
        private HalconDotNet.HWindowControl windowA;
        private HalconDotNet.HWindowControl windowB;
        private HalconDotNet.HWindowControl windowMerged;
        private System.Windows.Forms.TextBox log;
        private System.Windows.Forms.Label status;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.ToolTip toolTip;
    }
}

