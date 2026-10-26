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
            this.buttonReadSettings = new System.Windows.Forms.Button();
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
            this.sequentialStart = new System.Windows.Forms.RadioButton();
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
            this.roiSettings = new System.Windows.Forms.TableLayoutPanel();
            this.roiTable = new System.Windows.Forms.TableLayoutPanel();
            this.groupHeightMapping = new System.Windows.Forms.GroupBox();
            this.labelRoiCamera = new System.Windows.Forms.Label();
            this.roiCameraSelection = new System.Windows.Forms.ComboBox();
            this.labelRoiParameter = new System.Windows.Forms.Label();
            this.labelRoiMin = new System.Windows.Forms.Label();
            this.labelRoiValue = new System.Windows.Forms.Label();
            this.labelRoiMax = new System.Windows.Forms.Label();
            this.roiXValue = new System.Windows.Forms.Panel();
            this.roiZValue = new System.Windows.Forms.Panel();
            this.heightHelp = new System.Windows.Forms.Label();
            this.roiWidthMin = new System.Windows.Forms.Label();
            this.roiWidthMax = new System.Windows.Forms.Label();
            this.roiHeightMin = new System.Windows.Forms.Label();
            this.roiHeightMax = new System.Windows.Forms.Label();
            this.roiXMin = new System.Windows.Forms.Label();
            this.roiXMax = new System.Windows.Forms.Label();
            this.roiZMin = new System.Windows.Forms.Label();
            this.roiZMax = new System.Windows.Forms.Label();
            this.setRoi = new System.Windows.Forms.CheckBox();
            this.labelRoiAX = new System.Windows.Forms.Label();
            this.roiAX = new System.Windows.Forms.NumericUpDown();
            this.labelRoiAZ = new System.Windows.Forms.Label();
            this.roiAZ = new System.Windows.Forms.NumericUpDown();
            this.roiBX = new System.Windows.Forms.NumericUpDown();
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
            this.roiSettings.SuspendLayout();
            this.roiTable.SuspendLayout();
            this.roiXValue.SuspendLayout();
            this.roiZValue.SuspendLayout();
            this.groupHeightMapping.SuspendLayout();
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
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 368F));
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
            this.profileBar.Controls.Add(this.buttonReadSettings);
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
            // buttonReadSettings
            //
            this.buttonReadSettings.Enabled = false;
            this.buttonReadSettings.Location = new System.Drawing.Point(546, 3);
            this.buttonReadSettings.Name = "buttonReadSettings";
            this.buttonReadSettings.Size = new System.Drawing.Size(116, 30);
            this.buttonReadSettings.TabIndex = 5;
            this.buttonReadSettings.Text = "读取相机参数";
            this.buttonReadSettings.UseVisualStyleBackColor = true;
            this.buttonReadSettings.Click += new System.EventHandler(this.ReadSettingsClick);
            //
            // buttonApply
            // 
            this.buttonApply.Location = new System.Drawing.Point(668, 3);
            this.buttonApply.Name = "buttonApply";
            this.buttonApply.Size = new System.Drawing.Size(86, 30);
            this.buttonApply.TabIndex = 6;
            this.buttonApply.Text = "应用参数";
            this.buttonApply.UseVisualStyleBackColor = true;
            this.buttonApply.Click += new System.EventHandler(this.ApplyClick);
            // 
            // buttonSaveSettings
            // 
            this.buttonSaveSettings.Location = new System.Drawing.Point(760, 3);
            this.buttonSaveSettings.Name = "buttonSaveSettings";
            this.buttonSaveSettings.Size = new System.Drawing.Size(86, 30);
            this.buttonSaveSettings.TabIndex = 7;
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
            this.parameters.Controls.Add(this.roiSettings, 2, 0);
            this.parameters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.parameters.Location = new System.Drawing.Point(11, 53);
            this.parameters.Name = "parameters";
            this.parameters.RowCount = 1;
            this.parameters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.parameters.Size = new System.Drawing.Size(1238, 362);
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
            this.groupAcquisition.Size = new System.Drawing.Size(406, 356);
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
            this.labelTriggerMode.Text = "轮廓触发：";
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
            this.labelStartMode.Text = "帧触发：";
            // 
            // startModePanel
            // 
            this.startModePanel.Controls.Add(this.sequentialStart);
            this.startModePanel.Controls.Add(this.ioStart);
            this.startModePanel.Controls.Add(this.softwareStart);
            this.startModePanel.Location = new System.Drawing.Point(179, 178);
            this.startModePanel.Name = "startModePanel";
            this.startModePanel.Size = new System.Drawing.Size(205, 27);
            this.startModePanel.TabIndex = 13;
            this.startModePanel.WrapContents = false;
            // sequentialStart
            this.sequentialStart.AutoSize = true;
            this.sequentialStart.Location = new System.Drawing.Point(3, 3);
            this.sequentialStart.Name = "sequentialStart";
            this.sequentialStart.Size = new System.Drawing.Size(50, 21);
            this.sequentialStart.TabIndex = 0;
            this.sequentialStart.Text = "顺序";
            this.sequentialStart.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // softwareStart
            // 
            this.softwareStart.AutoSize = true;
            this.softwareStart.Checked = true;
            this.softwareStart.Location = new System.Drawing.Point(3, 3);
            this.softwareStart.Name = "softwareStart";
            this.softwareStart.Size = new System.Drawing.Size(64, 21);
            this.softwareStart.TabIndex = 2;
            this.softwareStart.TabStop = true;
            this.softwareStart.Text = "软触发";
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
            this.groupImage.Size = new System.Drawing.Size(406, 356);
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
            // roiSettings
            this.roiSettings.Name = "roiSettings";
            this.roiSettings.ColumnCount = 1;
            this.roiSettings.RowCount = 2;
            this.roiSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiSettings.Location = new System.Drawing.Point(827, 3);
            this.roiSettings.Size = new System.Drawing.Size(408, 356);
            this.roiSettings.TabIndex = 2;
            this.roiSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.roiSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 256F));
            this.roiSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.roiSettings.Controls.Add(this.groupRoi, 0, 0);
            this.roiSettings.Controls.Add(this.groupHeightMapping, 0, 1);
            // groupRoi
            this.groupRoi.Name = "groupRoi";
            this.groupRoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupRoi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.groupRoi.Size = new System.Drawing.Size(408, 252);
            this.groupRoi.TabIndex = 0;
            this.groupRoi.TabStop = false;
            this.groupRoi.Text = "Active Area / 硬件 ROI（mm）";
            this.groupRoi.Controls.Add(this.setRoi);
            this.groupRoi.Controls.Add(this.labelRoiCamera);
            this.groupRoi.Controls.Add(this.roiCameraSelection);
            this.groupRoi.Controls.Add(this.roiTable);
            this.groupRoi.Controls.Add(this.roiHelp);
            // setRoi
            this.setRoi.Name = "setRoi";
            this.setRoi.AutoSize = true;
            this.setRoi.Location = new System.Drawing.Point(10, 22);
            this.setRoi.Text = "设置硬件 ROI（关闭时沿用设备 ROI）";
            this.setRoi.TabIndex = 0;
            this.setRoi.CheckedChanged += new System.EventHandler(this.Changed);
            // labelRoiCamera
            this.labelRoiCamera.Name = "labelRoiCamera";
            this.labelRoiCamera.Location = new System.Drawing.Point(10, 48);
            this.labelRoiCamera.Size = new System.Drawing.Size(62, 22);
            this.labelRoiCamera.Text = "传感器：";
            // roiCameraSelection
            this.roiCameraSelection.Name = "roiCameraSelection";
            this.roiCameraSelection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.roiCameraSelection.Location = new System.Drawing.Point(76, 45);
            this.roiCameraSelection.Size = new System.Drawing.Size(165, 25);
            this.roiCameraSelection.TabIndex = 1;
            this.roiCameraSelection.SelectedIndexChanged += new System.EventHandler(this.RoiCameraChanged);
            // roiTable
            this.roiTable.Name = "roiTable";
            this.roiTable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.roiTable.Location = new System.Drawing.Point(8, 76);
            this.roiTable.Size = new System.Drawing.Size(392, 148);
            this.roiTable.ColumnCount = 4;
            this.roiTable.RowCount = 5;
            this.roiTable.TabIndex = 2;
            this.roiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.roiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.roiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23F));
            this.roiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.roiTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.roiTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.roiTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.roiTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.roiTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            // labelRoiParameter
            this.labelRoiParameter.Name = "labelRoiParameter";
            this.labelRoiParameter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiParameter.Text = "参数（mm）";
            this.labelRoiParameter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelRoiParameter.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiTable.Controls.Add(this.labelRoiParameter, 0, 0);
            // labelRoiMin
            this.labelRoiMin.Name = "labelRoiMin";
            this.labelRoiMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiMin.Text = "Min";
            this.labelRoiMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRoiMin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiTable.Controls.Add(this.labelRoiMin, 1, 0);
            // labelRoiValue
            this.labelRoiValue.Name = "labelRoiValue";
            this.labelRoiValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiValue.Text = "Value";
            this.labelRoiValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRoiValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiTable.Controls.Add(this.labelRoiValue, 2, 0);
            // labelRoiMax
            this.labelRoiMax.Name = "labelRoiMax";
            this.labelRoiMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiMax.Text = "Max";
            this.labelRoiMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelRoiMax.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiTable.Controls.Add(this.labelRoiMax, 3, 0);
            // labelRoiWidth
            this.labelRoiWidth.Name = "labelRoiWidth";
            this.labelRoiWidth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiWidth.Text = "X Field of View\r\nX 视野宽度";
            this.labelRoiWidth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelRoiWidth.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiWidth.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiTable.Controls.Add(this.labelRoiWidth, 0, 1);
            this.roiTable.Controls.Add(this.roiWidthMin, 1, 1);
            this.roiTable.Controls.Add(this.roiWidth, 2, 1);
            this.roiTable.Controls.Add(this.roiWidthMax, 3, 1);
            // roiWidthMin
            this.roiWidthMin.Name = "roiWidthMin";
            this.roiWidthMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiWidthMin.Text = "—";
            this.roiWidthMin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.roiWidthMin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiWidthMin.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiWidthMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiWidthMin.BackColor = System.Drawing.SystemColors.Control;
            this.roiWidthMin.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            // roiWidthMax
            this.roiWidthMax.Name = "roiWidthMax";
            this.roiWidthMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiWidthMax.Text = "—";
            this.roiWidthMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.roiWidthMax.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiWidthMax.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiWidthMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiWidthMax.BackColor = System.Drawing.SystemColors.Control;
            this.roiWidthMax.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            // labelRoiHeight
            this.labelRoiHeight.Name = "labelRoiHeight";
            this.labelRoiHeight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiHeight.Text = "Measurement Range\r\nZ 测量范围";
            this.labelRoiHeight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelRoiHeight.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiHeight.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiTable.Controls.Add(this.labelRoiHeight, 0, 2);
            this.roiTable.Controls.Add(this.roiHeightMin, 1, 2);
            this.roiTable.Controls.Add(this.roiHeight, 2, 2);
            this.roiTable.Controls.Add(this.roiHeightMax, 3, 2);
            // roiHeightMin
            this.roiHeightMin.Name = "roiHeightMin";
            this.roiHeightMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiHeightMin.Text = "—";
            this.roiHeightMin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.roiHeightMin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiHeightMin.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiHeightMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiHeightMin.BackColor = System.Drawing.SystemColors.Control;
            this.roiHeightMin.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            // roiHeightMax
            this.roiHeightMax.Name = "roiHeightMax";
            this.roiHeightMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiHeightMax.Text = "—";
            this.roiHeightMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.roiHeightMax.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiHeightMax.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiHeightMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiHeightMax.BackColor = System.Drawing.SystemColors.Control;
            this.roiHeightMax.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            // labelRoiAX
            this.labelRoiAX.Name = "labelRoiAX";
            this.labelRoiAX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiAX.Text = "X Start / X 起点";
            this.labelRoiAX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelRoiAX.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiAX.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiTable.Controls.Add(this.labelRoiAX, 0, 3);
            this.roiTable.Controls.Add(this.roiXMin, 1, 3);
            this.roiTable.Controls.Add(this.roiXValue, 2, 3);
            this.roiTable.Controls.Add(this.roiXMax, 3, 3);
            // roiXMin
            this.roiXMin.Name = "roiXMin";
            this.roiXMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiXMin.Text = "—";
            this.roiXMin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.roiXMin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiXMin.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiXMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiXMin.BackColor = System.Drawing.SystemColors.Control;
            this.roiXMin.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            // roiXMax
            this.roiXMax.Name = "roiXMax";
            this.roiXMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiXMax.Text = "—";
            this.roiXMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.roiXMax.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiXMax.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiXMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiXMax.BackColor = System.Drawing.SystemColors.Control;
            this.roiXMax.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            // labelRoiAZ
            this.labelRoiAZ.Name = "labelRoiAZ";
            this.labelRoiAZ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiAZ.Text = "Z Start / Z 起点";
            this.labelRoiAZ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelRoiAZ.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiAZ.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiTable.Controls.Add(this.labelRoiAZ, 0, 4);
            this.roiTable.Controls.Add(this.roiZMin, 1, 4);
            this.roiTable.Controls.Add(this.roiZValue, 2, 4);
            this.roiTable.Controls.Add(this.roiZMax, 3, 4);
            // roiZMin
            this.roiZMin.Name = "roiZMin";
            this.roiZMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiZMin.Text = "—";
            this.roiZMin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.roiZMin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiZMin.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiZMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiZMin.BackColor = System.Drawing.SystemColors.Control;
            this.roiZMin.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            // roiZMax
            this.roiZMax.Name = "roiZMax";
            this.roiZMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiZMax.Text = "—";
            this.roiZMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.roiZMax.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.roiZMax.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiZMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiZMax.BackColor = System.Drawing.SystemColors.Control;
            this.roiZMax.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            // roiWidth
            this.roiWidth.Name = "roiWidth";
            this.roiWidth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiWidth.DecimalPlaces = 4;
            this.roiWidth.Increment = 0.001m;
            this.roiWidth.Minimum = 0.0001m;
            this.roiWidth.Maximum = 100000m;
            this.roiWidth.Value = 20m;
            this.roiWidth.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiWidth.Size = new System.Drawing.Size(86, 23);
            this.roiWidth.TabIndex = 0;
            this.roiWidth.ValueChanged += new System.EventHandler(this.Changed);
            // roiHeight
            this.roiHeight.Name = "roiHeight";
            this.roiHeight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiHeight.DecimalPlaces = 4;
            this.roiHeight.Increment = 0.001m;
            this.roiHeight.Minimum = 0.0001m;
            this.roiHeight.Maximum = 100000m;
            this.roiHeight.Value = 12m;
            this.roiHeight.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiHeight.Size = new System.Drawing.Size(86, 23);
            this.roiHeight.TabIndex = 1;
            this.roiHeight.ValueChanged += new System.EventHandler(this.Changed);
            // roiAX
            this.roiAX.Name = "roiAX";
            this.roiAX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiAX.DecimalPlaces = 4;
            this.roiAX.Increment = 0.001m;
            this.roiAX.Minimum = -100000m;
            this.roiAX.Maximum = 100000m;
            this.roiAX.Value = 0m;
            this.roiAX.Margin = new System.Windows.Forms.Padding(0);
            this.roiAX.Size = new System.Drawing.Size(86, 23);
            this.roiAX.TabIndex = 0;
            this.roiAX.ValueChanged += new System.EventHandler(this.Changed);
            // roiBX
            this.roiBX.Name = "roiBX";
            this.roiBX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiBX.DecimalPlaces = 4;
            this.roiBX.Increment = 0.001m;
            this.roiBX.Minimum = -100000m;
            this.roiBX.Maximum = 100000m;
            this.roiBX.Value = 0m;
            this.roiBX.Margin = new System.Windows.Forms.Padding(0);
            this.roiBX.Size = new System.Drawing.Size(86, 23);
            this.roiBX.TabIndex = 1;
            this.roiBX.ValueChanged += new System.EventHandler(this.Changed);
            // roiAZ
            this.roiAZ.Name = "roiAZ";
            this.roiAZ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiAZ.DecimalPlaces = 4;
            this.roiAZ.Increment = 0.001m;
            this.roiAZ.Minimum = -100000m;
            this.roiAZ.Maximum = 100000m;
            this.roiAZ.Value = 0m;
            this.roiAZ.Margin = new System.Windows.Forms.Padding(0);
            this.roiAZ.Size = new System.Drawing.Size(86, 23);
            this.roiAZ.TabIndex = 0;
            this.roiAZ.ValueChanged += new System.EventHandler(this.Changed);
            // roiBZ
            this.roiBZ.Name = "roiBZ";
            this.roiBZ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiBZ.DecimalPlaces = 4;
            this.roiBZ.Increment = 0.001m;
            this.roiBZ.Minimum = -100000m;
            this.roiBZ.Maximum = 100000m;
            this.roiBZ.Value = 0m;
            this.roiBZ.Margin = new System.Windows.Forms.Padding(0);
            this.roiBZ.Size = new System.Drawing.Size(86, 23);
            this.roiBZ.TabIndex = 1;
            this.roiBZ.ValueChanged += new System.EventHandler(this.Changed);
            // roiXValue
            this.roiXValue.Name = "roiXValue";
            this.roiXValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiXValue.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiXValue.Controls.Add(this.roiAX);
            this.roiXValue.Controls.Add(this.roiBX);
            // roiZValue
            this.roiZValue.Name = "roiZValue";
            this.roiZValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiZValue.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiZValue.Controls.Add(this.roiAZ);
            this.roiZValue.Controls.Add(this.roiBZ);
            // roiHelp
            this.roiHelp.Name = "roiHelp";
            this.roiHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.roiHelp.Location = new System.Drawing.Point(10, 228);
            this.roiHelp.Size = new System.Drawing.Size(390, 18);
            this.roiHelp.ForeColor = System.Drawing.Color.DimGray;
            this.roiHelp.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiHelp.Text = "单位：mm。Min / Max 为设备当前允许范围。";
            // groupHeightMapping
            this.groupHeightMapping.Name = "groupHeightMapping";
            this.groupHeightMapping.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupHeightMapping.Margin = new System.Windows.Forms.Padding(0);
            this.groupHeightMapping.Size = new System.Drawing.Size(408, 100);
            this.groupHeightMapping.TabIndex = 1;
            this.groupHeightMapping.TabStop = false;
            this.groupHeightMapping.Text = "软件高度换算（独立于硬件 ROI）";
            this.groupHeightMapping.Controls.Add(this.labelHeightCenter);
            this.groupHeightMapping.Controls.Add(this.heightCenter);
            this.groupHeightMapping.Controls.Add(this.autoHeightCenter);
            this.groupHeightMapping.Controls.Add(this.heightHelp);
            // labelHeightCenter
            this.labelHeightCenter.Name = "labelHeightCenter";
            this.labelHeightCenter.Location = new System.Drawing.Point(10, 27);
            this.labelHeightCenter.Size = new System.Drawing.Size(170, 22);
            this.labelHeightCenter.Text = "高度零位 (mm)：";
            // heightCenter
            this.heightCenter.Name = "heightCenter";
            this.heightCenter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.heightCenter.DecimalPlaces = 5;
            this.heightCenter.Increment = 0.001m;
            this.heightCenter.Minimum = -21474.83647m;
            this.heightCenter.Maximum = 21474.83647m;
            this.heightCenter.Location = new System.Drawing.Point(182, 24);
            this.heightCenter.Size = new System.Drawing.Size(207, 23);
            this.heightCenter.TabIndex = 0;
            this.heightCenter.ValueChanged += new System.EventHandler(this.Changed);
            // autoHeightCenter
            this.autoHeightCenter.Name = "autoHeightCenter";
            this.autoHeightCenter.AutoSize = true;
            this.autoHeightCenter.Location = new System.Drawing.Point(10, 51);
            this.autoHeightCenter.Text = "下次采集确定高度零位（仅一次）";
            this.autoHeightCenter.TabIndex = 1;
            this.autoHeightCenter.CheckedChanged += new System.EventHandler(this.Changed);
            // heightHelp
            this.heightHelp.Name = "heightHelp";
            this.heightHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.heightHelp.Location = new System.Drawing.Point(10, 76);
            this.heightHelp.Size = new System.Drawing.Size(390, 18);
            this.heightHelp.ForeColor = System.Drawing.Color.DimGray;
            this.heightHelp.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.heightHelp.Text = "A/B 共用零位；改变后需重做双相机标定并保存。";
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
            // Parameter hover descriptions
            this.toolTip.AutoPopDelay = 20000;
            this.toolTip.InitialDelay = 450;
            this.toolTip.ReshowDelay = 100;
            this.toolTip.ShowAlways = true;
            this.toolTip.IsBalloon = true;
            this.toolTip.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.toolTip.ToolTipTitle = "LMI 参数说明";
            this.toolTip.SetToolTip(this.names, "选择当前相机参数组。各参数组分别保存采集、ROI、固定零位及双相机标定。");
            this.toolTip.SetToolTip(this.labelProfile, "选择当前相机参数组。各参数组分别保存采集、ROI、固定零位及双相机标定。");
            this.toolTip.SetToolTip(this.buttonNew, "新建参数组，或复制现有参数组及其 LMI 标定；不会覆盖其他品牌相机参数。");
            this.toolTip.SetToolTip(this.buttonConnect, "使用当前 A/B IP 建立相机连接，读取设备型号和固件。连接成功后显示 ROI 允许范围。");
            this.toolTip.SetToolTip(this.buttonDisconnect, "停止采集并断开当前相机连接。");
            this.toolTip.SetToolTip(this.buttonReadSettings, "连接且停止采集后，读取相机当前硬件设置到当前参数组的编辑界面，不向相机写入参数。\r\n保留本地截取、超时、深度刻度、固定零位、标定及 ROI 写入开关；需点击“保存参数”写入本机文件。\r\n双相机一并读取；共用参数不一致或任一读取失败时保留原编辑值。");
            this.toolTip.SetToolTip(this.buttonApply, "先将界面编辑值应用到运行参数，再配置已连接的相机。修改参数后可点此检查设备是否接受；保存参数另行点击。");
            this.toolTip.SetToolTip(this.buttonSaveSettings, "将当前参数组保存到本机参数文件，供下次启动使用。要立即配置相机，请点击“应用参数”或开始采集。");
            this.toolTip.SetToolTip(this.ipA, "相机 A 的 IPv4 地址，应与本机网卡在可通信的网段内。");
            this.toolTip.SetToolTip(this.labelIpA, "相机 A 的 IPv4 地址，应与本机网卡在可通信的网段内。");
            this.toolTip.SetToolTip(this.ipB, "相机 B 的 IPv4 地址。双相机时应为另一台独立设备，不能与 A 使用相同地址。");
            this.toolTip.SetToolTip(this.labelIpB, "相机 B 的 IPv4 地址。双相机时应为另一台独立设备，不能与 A 使用相同地址。");
            this.toolTip.SetToolTip(this.twoCameras, "关闭：单相机 A。开启：独立 A/B 双相机，接收后标定拼接。\r\n严格同步需共同 IO 和编码器等硬件条件；依次发网络命令不保证严格同步。");
            this.toolTip.SetToolTip(this.outputGray, "同时接收与高度图配对的灰度强度图。强度反映表面反光，不代表高度，也不用于替代 16 位检测高度图。");
            this.toolTip.SetToolTip(this.triggerMode, "轮廓触发决定每一条轮廓何时采样：编码器按运动距离采样，连续模式按时间频率采样。\r\n下面的“帧触发”决定何时开始拼成一张固定长度曲面，两者分别设置。");
            this.toolTip.SetToolTip(this.labelTriggerMode, "轮廓触发决定每一条轮廓何时采样：编码器按运动距离采样，连续模式按时间频率采样。\r\n下面的“帧触发”决定何时开始拼成一张固定长度曲面，两者分别设置。");
            this.toolTip.SetToolTip(this.frequency, "连续模式每秒采集的轮廓数，单位 Hz。与 Y 采样间距共同确定移动速度：速度 = 频率 × Y 间距；以设备允许频率为准。");
            this.toolTip.SetToolTip(this.labelFrequency, "连续模式每秒采集的轮廓数，单位 Hz。与 Y 采样间距共同确定移动速度：速度 = 频率 × Y 间距；以设备允许频率为准。");
            this.toolTip.SetToolTip(this.exposure, "每条轮廓的曝光时间，单位 μs。根据被测表面亮度调整；过短可能缺点，过长可能饱和并限制采样频率。");
            this.toolTip.SetToolTip(this.labelExposure, "每条轮廓的曝光时间，单位 μs。根据被测表面亮度调整；过短可能缺点，过长可能饱和并限制采样频率。");
            this.toolTip.SetToolTip(this.startModePanel, "帧触发控制固定长度曲面的开始条件：顺序、IO 或软触发。\r\n无论哪种帧方式，都需要轮廓触发持续提供数据；编码器模式下需要实际运动。");
            this.toolTip.SetToolTip(this.labelStartMode, "帧触发控制固定长度曲面的开始条件：顺序、IO 或软触发。\r\n无论哪种帧方式，都需要轮廓触发持续提供数据；编码器模式下需要实际运动。");
            this.toolTip.SetToolTip(this.sequentialStart, "顺序（Sequential）：设备启动后连续生成相邻的固定长度曲面，不等待帧 IO 或帧软件命令。\r\n本程序每次开始接收一帧后停止；轮廓仍按编码器或时间触发。");
            this.toolTip.SetToolTip(this.ioStart, "IO（External Input）：设备启动后等待数字输入脉冲开始一帧固定长度曲面。\r\n双相机可共同接入帧开始信号；本程序每次接收一帧后停止。");
            this.toolTip.SetToolTip(this.softwareStart, "软触发（Software）：先启动相机进入等待，再由程序发送帧开始命令。\r\n5.3 以前的固件沿用顺序模式加软件启动兼容方式，不发送不支持的专用帧命令。");
            this.toolTip.SetToolTip(this.inputIndex, "IO 帧触发使用的数字输入索引，从 0 开始。仅支持一个开始输入的设备保持 0，不能据此选择任意物理引脚。");
            this.toolTip.SetToolTip(this.labelInputIndex, "IO 帧触发使用的数字输入索引，从 0 开始。仅支持一个开始输入的设备保持 0，不能据此选择任意物理引脚。");
            this.toolTip.SetToolTip(this.timeout, "一次采集允许等待完整曲面的最长时间，单位 ms，包括等待 IO、轮廓数据和运动完成的时间。超时会报告失败并停止相机。");
            this.toolTip.SetToolTip(this.labelTimeout, "一次采集允许等待完整曲面的最长时间，单位 ms，包括等待 IO、轮廓数据和运动完成的时间。超时会报告失败并停止相机。");
            this.toolTip.SetToolTip(this.startOffset, "额外采集并丢弃的前导行数。固定曲面长度 =（开始偏移 + 采集长度）× Y 采样间距。");
            this.toolTip.SetToolTip(this.labelStartOffset, "额外采集并丢弃的前导行数。固定曲面长度 =（开始偏移 + 采集长度）× Y 采样间距。");
            this.toolTip.SetToolTip(this.captureRows, "固定长度采集的有效行数，另加开始偏移行。图像起点 + 图像高度不能超过此值。");
            this.toolTip.SetToolTip(this.labelCaptureRows, "固定长度采集的有效行数，另加开始偏移行。图像起点 + 图像高度不能超过此值。");
            this.toolTip.SetToolTip(this.imageOffset, "从有效采集区开始再跳过的行数；与开始偏移相加后确定最终图像截取起点。");
            this.toolTip.SetToolTip(this.labelImageOffset, "从有效采集区开始再跳过的行数；与开始偏移相加后确定最终图像截取起点。");
            this.toolTip.SetToolTip(this.imageRows, "最终输出高度图的行数。图像起点 + 图像高度不能超过采集长度。");
            this.toolTip.SetToolTip(this.labelImageRows, "最终输出高度图的行数。图像起点 + 图像高度不能超过采集长度。");
            this.toolTip.SetToolTip(this.imageColumns, "最终输出高度图的列数。0 保留完整宽度；非 0 从左侧截取指定列数，不能大于实际返回宽度。");
            this.toolTip.SetToolTip(this.labelImageColumns, "最终输出高度图的列数。0 保留完整宽度；非 0 从左侧截取指定列数，不能大于实际返回宽度。");
            this.toolTip.SetToolTip(this.xSpacing, "相邻输出列的 X 间距，单位 mm。支持时设置设备间距，否则按实际坐标最近邻重采样；加密输出不会增加测量细节。");
            this.toolTip.SetToolTip(this.labelXSpacing, "相邻输出列的 X 间距，单位 mm。支持时设置设备间距，否则按实际坐标最近邻重采样；加密输出不会增加测量细节。");
            this.toolTip.SetToolTip(this.ySpacing, "相邻轮廓的 Y 间距，单位 mm。编码器模式每移动该距离采一条；连续模式结合采集频率确定移动速度。");
            this.toolTip.SetToolTip(this.labelYSpacing, "相邻轮廓的 Y 间距，单位 mm。编码器模式每移动该距离采一条；连续模式结合采集频率确定移动速度。");
            this.toolTip.SetToolTip(this.encoderResolution, "编码器每 tick 对应的实际位移，单位 mm/tick，应按编码器及传动机构设置。与 Y 间距共同决定运动采样。");
            this.toolTip.SetToolTip(this.labelEncoderResolution, "编码器每 tick 对应的实际位移，单位 mm/tick，应按编码器及传动机构设置。与 Y 间距共同决定运动采样。");
            this.toolTip.SetToolTip(this.depthRange, "软件将固定高度零位两侧的此高度范围映射为 16 位整数灰度；每灰度 = 此值 / 65535 mm，超范围记为无效点 0。\r\n它决定算法的高度刻度，不是硬件 ROI 的 Measurement Range。");
            this.toolTip.SetToolTip(this.labelDepthRange, "软件将固定高度零位两侧的此高度范围映射为 16 位整数灰度；每灰度 = 此值 / 65535 mm，超范围记为无效点 0。\r\n它决定算法的高度刻度，不是硬件 ROI 的 Measurement Range。");
            this.toolTip.SetToolTip(this.depthScale, "检测高度图中每个灰度等级对应的毫米数 = 深度视野 / 65535。0 表示无效点，固定零位对应约 32768。");
            this.toolTip.SetToolTip(this.labelDepthScale, "检测高度图中每个灰度等级对应的毫米数 = 深度视野 / 65535。0 表示无效点，固定零位对应约 32768。");
            this.toolTip.SetToolTip(this.setRoi, "开启时应用下方 Active Area 尺寸和起点到设备。关闭时沿用设备已有 ROI；软件截取、重采样与固定高度零位仍生效。");
            this.toolTip.SetToolTip(this.roiCameraSelection, "选择查看和编辑相机 A 或 B 的 ROI 起点，并显示该设备的 Min / Max。双相机共用 X 视野宽度和 Z 测量范围。");
            this.toolTip.SetToolTip(this.labelRoiCamera, "选择查看和编辑相机 A 或 B 的 ROI 起点，并显示该设备的 Min / Max。双相机共用 X 视野宽度和 Z 测量范围。");
            this.toolTip.SetToolTip(this.roiWidth, "X Field of View：硬件 ROI 的 X 视野宽度，单位 mm。\r\nX 右边界 = X Start + 宽度；X 中心 = X Start + 宽度 / 2。");
            this.toolTip.SetToolTip(this.labelRoiWidth, "X Field of View：硬件 ROI 的 X 视野宽度，单位 mm。\r\nX 右边界 = X Start + 宽度；X 中心 = X Start + 宽度 / 2。");
            this.toolTip.SetToolTip(this.roiHeight, "Measurement Range：硬件 ROI 的 Z 测量范围，单位 mm。\r\nZ 上边界 = Z Start + 此范围；与软件灰度换算的深度视野分别设置。");
            this.toolTip.SetToolTip(this.labelRoiHeight, "Measurement Range：硬件 ROI 的 Z 测量范围，单位 mm。\r\nZ 上边界 = Z Start + 此范围；与软件灰度换算的深度视野分别设置。");
            this.toolTip.SetToolTip(this.roiAX, "相机 A 的 X Start：ROI 左边界在传感器坐标系中的位置，单位 mm。\r\n这是起点，不是中心；让 ROI 中心为 0 时应设置为 −宽度 / 2。");
            this.toolTip.SetToolTip(this.labelRoiAX, "当前所选相机的 X Start：ROI 左边界位置，单位 mm。\r\n中心 = X Start + 宽度 / 2；让中心为 0 时起点设为 −宽度 / 2。");
            this.toolTip.SetToolTip(this.roiBX, "相机 B 的 X Start：ROI 左边界位置，单位 mm。B 起点单独保存；中心 = 此值 + 宽度 / 2。");
            this.toolTip.SetToolTip(this.roiAZ, "相机 A 的 Z Start：ROI 下边界在传感器坐标系中的位置，单位 mm。\r\n这是硬件区域的位置，与软件高度零位分别设置。");
            this.toolTip.SetToolTip(this.labelRoiAZ, "当前所选相机的 Z Start：ROI 下边界在传感器坐标系中的位置，单位 mm；与软件高度零位分别设置。");
            this.toolTip.SetToolTip(this.roiBZ, "相机 B 的 Z Start：ROI 下边界在传感器坐标系中的位置，单位 mm。B 起点单独保存。");
            this.toolTip.SetToolTip(this.roiTable, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围可能变化。");
            this.toolTip.SetToolTip(this.heightCenter, "软件将 LMI 原始 Z 减去此固定值，再按原项目规则转成 16 位高度图。A/B 共用此零位。\r\n改变零位后需重新进行双相机标定并保存；不修改硬件 ROI。");
            this.toolTip.SetToolTip(this.labelHeightCenter, "软件将 LMI 原始 Z 减去此固定值，再按原项目规则转成 16 位高度图。A/B 共用此零位。\r\n改变零位后需重新进行双相机标定并保存；不修改硬件 ROI。");
            this.toolTip.SetToolTip(this.autoHeightCenter, "仅用下一次有效采集确定一次高度零位，随后自动取消；确定后请保存参数。\r\n后续使用同一固定值，不逐帧归零，也不自动改变深度视野。");
            this.toolTip.SetToolTip(this.buttonStart, "按当前帧触发方式开始一次采集：顺序启动即生成、IO 等待外部脉冲、软触发发送命令。接收一帧后停止。");
            this.toolTip.SetToolTip(this.buttonImmediate, "本次临时按软触发开始采图，跳过已选择的 IO 等待或顺序方式。不会改写保存的帧触发选择；编码器采样仍需要运动。");
            this.toolTip.SetToolTip(this.buttonStop, "取消当前等待和采集，停止已连接的 A/B 相机。本次未完整接收的图像不作为检测结果。");
            this.toolTip.SetToolTip(this.calibration, "使用 A/B 完整高度数据进行双相机标定。尚未标定可查看原图；标定后才能输出拼接图用于检测。");
            this.toolTip.SetToolTip(this.cameraSelection, "选择当前要保存或 3D 查看的是相机 A 还是 B；在拼接页中使用拼接结果。");
            this.toolTip.SetToolTip(this.displayMode, "高度彩色、灰度为预览效果；16 位高度保留检测用灰度刻度；灰度强度为表面反光数据。\r\n预览方式不改变默认保存的检测高度图。");
            this.toolTip.SetToolTip(this.buttonSaveImage, "默认保存单通道 16 位高度 PNG（0～65535），用于原算法。预览图仅供显示。\r\nintZip 保留原始整数高度；PLY / PCD 点云使用实际毫米坐标。");
            this.toolTip.SetToolTip(this.buttonShow3D, "以实际毫米坐标查看当前 A/B 或拼接高度数据。3D 中显示的尺寸与检测 PNG 的整数灰度分别表达同一份高度。");
            this.toolTip.SetToolTip(this.roiWidthMin, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围可能变化。");
            this.toolTip.SetToolTip(this.roiWidthMax, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围可能变化。");
            this.toolTip.SetToolTip(this.roiHeightMin, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围可能变化。");
            this.toolTip.SetToolTip(this.roiHeightMax, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围可能变化。");
            this.toolTip.SetToolTip(this.roiXMin, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围可能变化。");
            this.toolTip.SetToolTip(this.roiXMax, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围可能变化。");
            this.toolTip.SetToolTip(this.roiZMin, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围可能变化。");
            this.toolTip.SetToolTip(this.roiZMax, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围可能变化。");
            this.toolTip.SetToolTip(this.labelRoiMin, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围可能变化。");
            this.toolTip.SetToolTip(this.labelRoiMax, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围可能变化。");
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
            this.roiSettings.ResumeLayout(false);
            this.roiTable.ResumeLayout(false);
            this.roiXValue.ResumeLayout(false);
            this.roiZValue.ResumeLayout(false);
            this.groupHeightMapping.ResumeLayout(false);
            this.groupHeightMapping.PerformLayout();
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
        private System.Windows.Forms.TableLayoutPanel roiSettings;
        private System.Windows.Forms.TableLayoutPanel roiTable;
        private System.Windows.Forms.GroupBox groupHeightMapping;
        private System.Windows.Forms.Label labelRoiCamera;
        private System.Windows.Forms.ComboBox roiCameraSelection;
        private System.Windows.Forms.Label labelRoiParameter;
        private System.Windows.Forms.Label labelRoiMin;
        private System.Windows.Forms.Label labelRoiValue;
        private System.Windows.Forms.Label labelRoiMax;
        private System.Windows.Forms.Panel roiXValue;
        private System.Windows.Forms.Panel roiZValue;
        private System.Windows.Forms.Label heightHelp;
        private System.Windows.Forms.Label roiWidthMin;
        private System.Windows.Forms.Label roiWidthMax;
        private System.Windows.Forms.Label roiHeightMin;
        private System.Windows.Forms.Label roiHeightMax;
        private System.Windows.Forms.Label roiXMin;
        private System.Windows.Forms.Label roiXMax;
        private System.Windows.Forms.Label roiZMin;
        private System.Windows.Forms.Label roiZMax;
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
        private System.Windows.Forms.RadioButton sequentialStart;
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
        private System.Windows.Forms.NumericUpDown roiBX;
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
        private System.Windows.Forms.Button buttonReadSettings;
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

