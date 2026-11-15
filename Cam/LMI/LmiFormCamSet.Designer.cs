namespace Camera
{
    /// <summary>
    /// LMI 参数窗体的设计器分部，在 InitializeComponent 中创建布局、控件、事件绑定和悬浮说明。
    /// 控件由窗体和 components 管理，动态显示及业务操作位于同名业务分部；界面需在 UI 线程创建、使用和释放。
    /// </summary>
    partial class LmiFormCamSet
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (cam != null) cam.ErrStr -= OnError;
                if (cam != null) cam.DiagnosticLog -= OnDiagnosticLog;
                if (components != null) components.Dispose();
                // 单相机模式下，拼接页已从 TabControl 移除，也需释放。
                if (pageMerged != null) pageMerged.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码
        /// <summary>
        /// 创建单/双相机参数、ROI、预览和操作控件，设置设计时属性、提示文本并绑定业务事件。
        /// 连接提示区分物理 IP、Accelerator 地址及网页端口，避免将 8080 填作 SDK 通信端口。
        /// </summary>
        /// <remarks>
        /// 由构造函数在 UI 线程调用一次；创建的控件归窗体所有，组件由 Dispose 释放。
        /// 此方法仅部署界面，不发现、连接或配置真实相机。
        /// </remarks>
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
            this.settingsTabs = new System.Windows.Forms.TabControl();
            this.cameraSettingsPage = new System.Windows.Forms.TabPage();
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
            this.labelEncoderBehavior = new System.Windows.Forms.Label();
            this.encoderBehavior = new System.Windows.Forms.ComboBox();
            this.labelFrequency = new System.Windows.Forms.Label();
            this.frequency = new System.Windows.Forms.NumericUpDown();
            this.labelExposure = new System.Windows.Forms.Label();
            this.exposure = new System.Windows.Forms.NumericUpDown();
            this.labelStartMode = new System.Windows.Forms.Label();
            this.startModePanel = new System.Windows.Forms.FlowLayoutPanel();
            this.sequentialStart = new System.Windows.Forms.RadioButton();
            this.ioStart = new System.Windows.Forms.RadioButton();
            this.softwareStart = new System.Windows.Forms.RadioButton();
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
            this.roiSettings = new System.Windows.Forms.TableLayoutPanel();
            this.groupRoi = new System.Windows.Forms.GroupBox();
            this.setRoi = new System.Windows.Forms.CheckBox();
            this.labelRoiCamera = new System.Windows.Forms.Label();
            this.roiCameraSelection = new System.Windows.Forms.ComboBox();
            this.roiTable = new System.Windows.Forms.TableLayoutPanel();
            this.labelRoiParameter = new System.Windows.Forms.Label();
            this.labelRoiMin = new System.Windows.Forms.Label();
            this.labelRoiValue = new System.Windows.Forms.Label();
            this.labelRoiMax = new System.Windows.Forms.Label();
            this.labelRoiWidth = new System.Windows.Forms.Label();
            this.roiWidthMin = new System.Windows.Forms.Label();
            this.roiWidth = new System.Windows.Forms.NumericUpDown();
            this.roiWidthMax = new System.Windows.Forms.Label();
            this.labelRoiHeight = new System.Windows.Forms.Label();
            this.roiHeightMin = new System.Windows.Forms.Label();
            this.roiHeight = new System.Windows.Forms.NumericUpDown();
            this.roiHeightMax = new System.Windows.Forms.Label();
            this.labelRoiAX = new System.Windows.Forms.Label();
            this.roiXMin = new System.Windows.Forms.Label();
            this.roiXValue = new System.Windows.Forms.Panel();
            this.roiAX = new System.Windows.Forms.NumericUpDown();
            this.roiBX = new System.Windows.Forms.NumericUpDown();
            this.roiXMax = new System.Windows.Forms.Label();
            this.labelRoiAZ = new System.Windows.Forms.Label();
            this.roiZMin = new System.Windows.Forms.Label();
            this.roiZValue = new System.Windows.Forms.Panel();
            this.roiAZ = new System.Windows.Forms.NumericUpDown();
            this.roiBZ = new System.Windows.Forms.NumericUpDown();
            this.roiZMax = new System.Windows.Forms.Label();
            this.roiHelp = new System.Windows.Forms.Label();
            this.groupHeightMapping = new System.Windows.Forms.GroupBox();
            this.labelHeightCenter = new System.Windows.Forms.Label();
            this.heightCenter = new System.Windows.Forms.NumericUpDown();
            this.autoHeightCenter = new System.Windows.Forms.CheckBox();
            this.heightHelp = new System.Windows.Forms.Label();
            this.motorPage = new System.Windows.Forms.TabPage();
            this.motorColumns = new System.Windows.Forms.TableLayoutPanel();
            this.motorCommunicationGroup = new System.Windows.Forms.GroupBox();
            this.motorCommunicationTable = new System.Windows.Forms.TableLayoutPanel();
            this.motorPortLabel = new System.Windows.Forms.Label();
            this.motorPort = new System.Windows.Forms.TextBox();
            this.motorBaudLabel = new System.Windows.Forms.Label();
            this.motorBaud = new System.Windows.Forms.ComboBox();
            this.motorDataBitsLabel = new System.Windows.Forms.Label();
            this.motorDataBits = new System.Windows.Forms.ComboBox();
            this.motorParityLabel = new System.Windows.Forms.Label();
            this.motorParity = new System.Windows.Forms.ComboBox();
            this.motorStopBitsLabel = new System.Windows.Forms.Label();
            this.motorStopBits = new System.Windows.Forms.ComboBox();
            this.motorStationLabel = new System.Windows.Forms.Label();
            this.motorStation = new System.Windows.Forms.NumericUpDown();
            this.motorCommunicationTimeoutLabel = new System.Windows.Forms.Label();
            this.motorCommunicationTimeout = new System.Windows.Forms.NumericUpDown();
            this.motorMoveTimeoutLabel = new System.Windows.Forms.Label();
            this.motorMoveTimeout = new System.Windows.Forms.NumericUpDown();
            this.motorMechanicsGroup = new System.Windows.Forms.GroupBox();
            this.motorMechanicsTable = new System.Windows.Forms.TableLayoutPanel();
            this.motorPulsesLabel = new System.Windows.Forms.Label();
            this.motorPulses = new System.Windows.Forms.NumericUpDown();
            this.motorLeadLabel = new System.Windows.Forms.Label();
            this.motorLead = new System.Windows.Forms.NumericUpDown();
            this.motorTravelLabel = new System.Windows.Forms.Label();
            this.motorTravel = new System.Windows.Forms.NumericUpDown();
            this.motorReturnSpeedLabel = new System.Windows.Forms.Label();
            this.motorReturnSpeed = new System.Windows.Forms.NumericUpDown();
            this.motorRunSpeedLabel = new System.Windows.Forms.Label();
            this.motorRunSpeed = new System.Windows.Forms.NumericUpDown();
            this.motorToleranceLabel = new System.Windows.Forms.Label();
            this.motorTolerance = new System.Windows.Forms.NumericUpDown();
            this.motorAccelerationLabel = new System.Windows.Forms.Label();
            this.motorAcceleration = new System.Windows.Forms.NumericUpDown();
            this.motorDecelerationLabel = new System.Windows.Forms.Label();
            this.motorDeceleration = new System.Windows.Forms.NumericUpDown();
            this.motorScanGroup = new System.Windows.Forms.GroupBox();
            this.motorScanTable = new System.Windows.Forms.TableLayoutPanel();
            this.motorEnabled = new System.Windows.Forms.CheckBox();
            this.motorStartLabel = new System.Windows.Forms.Label();
            this.motorStart = new System.Windows.Forms.NumericUpDown();
            this.motorEndLabel = new System.Windows.Forms.Label();
            this.motorEnd = new System.Windows.Forms.NumericUpDown();
            this.motorStandbyLabel = new System.Windows.Forms.Label();
            this.motorStandby = new System.Windows.Forms.NumericUpDown();
            this.motorSequence = new System.Windows.Forms.Label();
            this.motorShowProtocol = new System.Windows.Forms.CheckBox();
            this.motorDebugGroup = new System.Windows.Forms.GroupBox();
            this.motorDebugTable = new System.Windows.Forms.TableLayoutPanel();
            this.motorPositionLabel = new System.Windows.Forms.Label();
            this.motorPosition = new System.Windows.Forms.Label();
            this.motorTargetLabel = new System.Windows.Forms.Label();
            this.motorTarget = new System.Windows.Forms.NumericUpDown();
            this.motorButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.motorConnect = new System.Windows.Forms.Button();
            this.motorRead = new System.Windows.Forms.Button();
            this.motorMove = new System.Windows.Forms.Button();
            this.motorToZero = new System.Windows.Forms.Button();
            this.motorToStart = new System.Windows.Forms.Button();
            this.motorToEnd = new System.Windows.Forms.Button();
            this.motorToStandby = new System.Windows.Forms.Button();
            this.motorCapture = new System.Windows.Forms.Button();
            this.motorStop = new System.Windows.Forms.Button();
            this.motorCopyDiagnostics = new System.Windows.Forms.Button();
            this.motorOpenLog = new System.Windows.Forms.Button();
            this.motorClearLog = new System.Windows.Forms.Button();
            this.motorStage = new System.Windows.Forms.Label();
            this.motorHelp = new System.Windows.Forms.Label();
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
            this.settingsTabs.SuspendLayout();
            this.cameraSettingsPage.SuspendLayout();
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
            this.groupRoi.SuspendLayout();
            this.roiTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.roiWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiHeight)).BeginInit();
            this.roiXValue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.roiAX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiBX)).BeginInit();
            this.roiZValue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.roiAZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiBZ)).BeginInit();
            this.groupHeightMapping.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.heightCenter)).BeginInit();
            this.motorPage.SuspendLayout();
            this.motorColumns.SuspendLayout();
            this.motorCommunicationGroup.SuspendLayout();
            this.motorCommunicationTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.motorStation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorCommunicationTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorMoveTimeout)).BeginInit();
            this.motorMechanicsGroup.SuspendLayout();
            this.motorMechanicsTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.motorPulses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorLead)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorTravel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorReturnSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorRunSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorTolerance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorAcceleration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorDeceleration)).BeginInit();
            this.motorScanGroup.SuspendLayout();
            this.motorScanTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.motorStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorEnd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorStandby)).BeginInit();
            this.motorDebugGroup.SuspendLayout();
            this.motorDebugTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.motorTarget)).BeginInit();
            this.motorButtons.SuspendLayout();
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
            this.layout.Controls.Add(this.settingsTabs, 0, 1);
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
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 396F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 148F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.layout.Size = new System.Drawing.Size(1260, 858);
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
            this.toolTip.SetToolTip(this.labelProfile, "选择当前相机参数组。各参数组分别保存采集、ROI、固定零位及双相机标定。");
            // 
            // names
            // 
            this.names.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.names.Location = new System.Drawing.Point(65, 3);
            this.names.Name = "names";
            this.names.Size = new System.Drawing.Size(185, 25);
            this.names.TabIndex = 1;
            this.toolTip.SetToolTip(this.names, "选择当前相机参数组。各参数组分别保存采集、ROI、固定零位及双相机标定。");
            this.names.SelectedIndexChanged += new System.EventHandler(this.SelectProfile);
            // 
            // buttonNew
            // 
            this.buttonNew.Location = new System.Drawing.Point(256, 3);
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(100, 30);
            this.buttonNew.TabIndex = 2;
            this.buttonNew.Text = "新建 / 复制";
            this.toolTip.SetToolTip(this.buttonNew, "新建参数组，或复制现有参数组及其 LMI 标定；不会覆盖其他品牌相机参数。");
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
            this.toolTip.SetToolTip(this.buttonConnect, "使用当前 A/B IP 连接相机，读取型号、固件和 ROI 范围。\r\n使用 Accelerator 时，可按相机物理 IP 自动匹配已发现的加速设备及 SDK 端" +
        "口；不接管或停止加速器。连接成功后日志显示实际通信地址和端口。");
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
            this.toolTip.SetToolTip(this.buttonDisconnect, "停止采集并断开当前相机连接。");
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
            this.toolTip.SetToolTip(this.buttonReadSettings, "连接且停止采集后，读取相机当前硬件设置到当前参数组的编辑界面，不向相机写入参数。\r\n保留本地截取、超时、深度刻度、固定零位、标定及 ROI 写入开关；需点击“保存" +
        "参数”写入本机文件。\r\n双相机一并读取；共用参数不一致或任一读取失败时保留原编辑值。");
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
            this.toolTip.SetToolTip(this.buttonApply, "先将界面编辑值应用到运行参数，再配置已连接的相机。修改参数后可点此检查设备是否接受；保存参数另行点击。");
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
            this.toolTip.SetToolTip(this.buttonSaveSettings, "将当前参数组保存到本机参数文件，供下次启动使用。要立即配置相机，请点击“应用参数”或开始采集。");
            this.buttonSaveSettings.UseVisualStyleBackColor = true;
            this.buttonSaveSettings.Click += new System.EventHandler(this.SaveSettingsClick);
            // 
            // settingsTabs
            // 
            this.settingsTabs.Controls.Add(this.cameraSettingsPage);
            this.settingsTabs.Controls.Add(this.motorPage);
            this.settingsTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsTabs.Location = new System.Drawing.Point(11, 53);
            this.settingsTabs.Name = "settingsTabs";
            this.settingsTabs.SelectedIndex = 0;
            this.settingsTabs.Size = new System.Drawing.Size(1238, 390);
            this.settingsTabs.TabIndex = 1;
            // 
            // cameraSettingsPage
            // 
            this.cameraSettingsPage.Controls.Add(this.parameters);
            this.cameraSettingsPage.Location = new System.Drawing.Point(4, 26);
            this.cameraSettingsPage.Name = "cameraSettingsPage";
            this.cameraSettingsPage.Size = new System.Drawing.Size(1230, 360);
            this.cameraSettingsPage.TabIndex = 0;
            this.cameraSettingsPage.Text = "相机参数";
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
            this.parameters.Location = new System.Drawing.Point(0, 0);
            this.parameters.Name = "parameters";
            this.parameters.RowCount = 1;
            this.parameters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.parameters.Size = new System.Drawing.Size(1230, 360);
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
            this.groupAcquisition.Controls.Add(this.labelEncoderBehavior);
            this.groupAcquisition.Controls.Add(this.encoderBehavior);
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
            this.groupAcquisition.Size = new System.Drawing.Size(403, 354);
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
            this.toolTip.SetToolTip(this.labelIpA, "相机 A 的 IPv4 地址，仅填写 IP，不填写 http:// 或 :8080。\r\n使用 Accelerator 时建议仍填相机物理 IP，程序自动匹配发现列" +
        "表中的加速入口。若填写加速电脑 IP，该地址必须只对应一台已发现设备。");
            // 
            // ipA
            // 
            this.ipA.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ipA.Location = new System.Drawing.Point(182, 24);
            this.ipA.Name = "ipA";
            this.ipA.Size = new System.Drawing.Size(209, 23);
            this.ipA.TabIndex = 1;
            this.toolTip.SetToolTip(this.ipA, "相机 A 的 IPv4 地址，仅填写 IP，不填写 http:// 或 :8080。\r\n使用 Accelerator 时建议仍填相机物理 IP，程序自动匹配发现列" +
        "表中的加速入口。若填写加速电脑 IP，该地址必须只对应一台已发现设备。");
            this.ipA.TextChanged += new System.EventHandler(this.Changed);
            // 
            // labelIpB
            // 
            this.labelIpB.Location = new System.Drawing.Point(10, 54);
            this.labelIpB.Name = "labelIpB";
            this.labelIpB.Size = new System.Drawing.Size(170, 20);
            this.labelIpB.TabIndex = 2;
            this.labelIpB.Text = "相机 B IP：";
            this.toolTip.SetToolTip(this.labelIpB, "相机 B 的物理 IPv4 地址，不填写网页端口。双相机时必须指向另一台独立相机。\r\n两台相机由同一 Accelerator 电脑加速时，请分别填写各自物理 IP" +
        "，程序使用各自的 SDK 端口，避免混淆 A/B。");
            // 
            // ipB
            // 
            this.ipB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ipB.Location = new System.Drawing.Point(182, 50);
            this.ipB.Name = "ipB";
            this.ipB.Size = new System.Drawing.Size(209, 23);
            this.ipB.TabIndex = 3;
            this.toolTip.SetToolTip(this.ipB, "相机 B 的物理 IPv4 地址，不填写网页端口。双相机时必须指向另一台独立相机。\r\n两台相机由同一 Accelerator 电脑加速时，请分别填写各自物理 IP" +
        "，程序使用各自的 SDK 端口，避免混淆 A/B。");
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
            this.toolTip.SetToolTip(this.twoCameras, "关闭：单相机 A。开启：独立 A/B 双相机，接收后标定拼接。\r\n严格同步需共同 IO 和编码器等硬件条件；依次发网络命令不保证严格同步。");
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
            this.toolTip.SetToolTip(this.outputGray, "同时接收与高度图配对的灰度强度图。强度反映表面反光，不代表高度，也不用于替代 16 位检测高度图。");
            this.outputGray.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // labelTriggerMode
            // 
            this.labelTriggerMode.Location = new System.Drawing.Point(10, 106);
            this.labelTriggerMode.Name = "labelTriggerMode";
            this.labelTriggerMode.Size = new System.Drawing.Size(170, 20);
            this.labelTriggerMode.TabIndex = 6;
            this.labelTriggerMode.Text = "轮廓触发：";
            this.toolTip.SetToolTip(this.labelTriggerMode, "轮廓触发决定每一条轮廓何时采样：编码器按运动距离采样，连续模式按时间频率采样。\r\n下面的“帧触发”决定何时开始拼成一张固定长度曲面，两者分别设置。");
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
            this.triggerMode.Size = new System.Drawing.Size(209, 25);
            this.triggerMode.TabIndex = 7;
            this.toolTip.SetToolTip(this.triggerMode, "轮廓触发决定每一条轮廓何时采样：编码器按运动距离采样，连续模式按时间频率采样。\r\n下面的“帧触发”决定何时开始拼成一张固定长度曲面，两者分别设置。");
            this.triggerMode.SelectedIndexChanged += new System.EventHandler(this.Changed);
            // 
            // labelEncoderBehavior
            //
            this.labelEncoderBehavior.Location = new System.Drawing.Point(10, 132);
            this.labelEncoderBehavior.Name = "labelEncoderBehavior";
            this.labelEncoderBehavior.Size = new System.Drawing.Size(170, 20);
            this.labelEncoderBehavior.Text = "编码器触发行为：";
            this.labelEncoderBehavior.Visible = false;
            //
            // encoderBehavior
            //
            this.encoderBehavior.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.encoderBehavior.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.encoderBehavior.Items.AddRange(new object[] { "保持相机设置", "跟踪后移", "忽略后移", "双向触发" });
            this.encoderBehavior.Location = new System.Drawing.Point(182, 128);
            this.encoderBehavior.Name = "encoderBehavior";
            this.encoderBehavior.Size = new System.Drawing.Size(209, 25);
            this.encoderBehavior.TabIndex = 9;
            this.encoderBehavior.Visible = false;
            this.toolTip.SetToolTip(this.encoderBehavior, "保持相机设置：不写入设备触发行为。\r\n跟踪后移：后移后须越过原先位置才继续采样。\r\n忽略后移：不补回退距离，恢复正向后继续采样。\r\n双向触发：正反两个方向都按编码器距离采样。");
            this.encoderBehavior.SelectedIndexChanged += new System.EventHandler(this.Changed);
            //
            // labelFrequency
            // 
            this.labelFrequency.Location = new System.Drawing.Point(10, 132);
            this.labelFrequency.Name = "labelFrequency";
            this.labelFrequency.Size = new System.Drawing.Size(170, 20);
            this.labelFrequency.TabIndex = 8;
            this.labelFrequency.Text = "连续采集频率 (Hz)：";
            this.toolTip.SetToolTip(this.labelFrequency, "连续模式每秒采集的轮廓数，单位 Hz。与 Y 采样间距共同确定移动速度：速度 = 频率 × Y 间距；以设备允许频率为准。");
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
            this.frequency.Size = new System.Drawing.Size(209, 23);
            this.frequency.TabIndex = 9;
            this.toolTip.SetToolTip(this.frequency, "连续模式每秒采集的轮廓数，单位 Hz。与 Y 采样间距共同确定移动速度：速度 = 频率 × Y 间距；以设备允许频率为准。");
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
            this.toolTip.SetToolTip(this.labelExposure, "每条轮廓的曝光时间，单位 μs。根据被测表面亮度调整；过短可能缺点，过长可能饱和并限制采样频率。");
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
            this.exposure.Size = new System.Drawing.Size(209, 23);
            this.exposure.TabIndex = 11;
            this.toolTip.SetToolTip(this.exposure, "每条轮廓的曝光时间，单位 μs。根据被测表面亮度调整；过短可能缺点，过长可能饱和并限制采样频率。");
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
            this.toolTip.SetToolTip(this.labelStartMode, "帧触发控制固定长度曲面的开始条件：顺序、IO 或软触发。\r\n无论哪种帧方式，都需要轮廓触发持续提供数据；编码器模式下需要实际运动。");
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
            this.toolTip.SetToolTip(this.startModePanel, "帧触发控制固定长度曲面的开始条件：顺序、IO 或软触发。\r\n无论哪种帧方式，都需要轮廓触发持续提供数据；编码器模式下需要实际运动。");
            this.startModePanel.WrapContents = false;
            // 
            // sequentialStart
            // 
            this.sequentialStart.AutoSize = true;
            this.sequentialStart.Location = new System.Drawing.Point(3, 3);
            this.sequentialStart.Name = "sequentialStart";
            this.sequentialStart.Size = new System.Drawing.Size(50, 21);
            this.sequentialStart.TabIndex = 0;
            this.sequentialStart.Text = "顺序";
            this.toolTip.SetToolTip(this.sequentialStart, "顺序（Sequential）：设备启动后连续生成相邻的固定长度曲面，不等待帧 IO 或帧软件命令。\r\n本程序每次开始接收一帧后停止；轮廓仍按编码器或时间触发。");
            this.sequentialStart.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // ioStart
            // 
            this.ioStart.AutoSize = true;
            this.ioStart.Location = new System.Drawing.Point(59, 3);
            this.ioStart.Name = "ioStart";
            this.ioStart.Size = new System.Drawing.Size(40, 21);
            this.ioStart.TabIndex = 1;
            this.ioStart.Text = "IO";
            this.toolTip.SetToolTip(this.ioStart, "IO（External Input）：设备启动后等待数字输入脉冲开始一帧固定长度曲面。\r\n双相机可共同接入帧开始信号；本程序每次接收一帧后停止。");
            this.ioStart.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // softwareStart
            // 
            this.softwareStart.AutoSize = true;
            this.softwareStart.Checked = true;
            this.softwareStart.Location = new System.Drawing.Point(105, 3);
            this.softwareStart.Name = "softwareStart";
            this.softwareStart.Size = new System.Drawing.Size(62, 21);
            this.softwareStart.TabIndex = 2;
            this.softwareStart.TabStop = true;
            this.softwareStart.Text = "软触发";
            this.toolTip.SetToolTip(this.softwareStart, "软触发（Software）：先启动相机进入等待，再由程序发送帧开始命令。\r\n5.3 以前的固件沿用顺序模式加软件启动兼容方式，不发送不支持的专用帧命令。");
            this.softwareStart.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // labelInputIndex
            // 
            this.labelInputIndex.Location = new System.Drawing.Point(10, 210);
            this.labelInputIndex.Name = "labelInputIndex";
            this.labelInputIndex.Size = new System.Drawing.Size(170, 20);
            this.labelInputIndex.TabIndex = 14;
            this.labelInputIndex.Text = "开始输入索引：";
            this.toolTip.SetToolTip(this.labelInputIndex, "IO 帧触发使用的数字输入索引，从 0 开始。仅支持一个开始输入的设备保持 0，不能据此选择任意物理引脚。");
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
            this.inputIndex.Size = new System.Drawing.Size(209, 23);
            this.inputIndex.TabIndex = 15;
            this.toolTip.SetToolTip(this.inputIndex, "IO 帧触发使用的数字输入索引，从 0 开始。仅支持一个开始输入的设备保持 0，不能据此选择任意物理引脚。");
            this.inputIndex.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelTimeout
            // 
            this.labelTimeout.Location = new System.Drawing.Point(10, 236);
            this.labelTimeout.Name = "labelTimeout";
            this.labelTimeout.Size = new System.Drawing.Size(170, 20);
            this.labelTimeout.TabIndex = 16;
            this.labelTimeout.Text = "采集超时 (ms)：";
            this.toolTip.SetToolTip(this.labelTimeout, "一次采集允许等待完整曲面的最长时间，单位 ms，包括等待 IO、轮廓数据和运动完成的时间。超时会报告失败并停止相机。");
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
            this.timeout.Size = new System.Drawing.Size(209, 23);
            this.timeout.TabIndex = 17;
            this.toolTip.SetToolTip(this.timeout, "一次采集允许等待完整曲面的最长时间，单位 ms，包括等待 IO、轮廓数据和运动完成的时间。超时会报告失败并停止相机。");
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
            this.groupImage.Location = new System.Drawing.Point(412, 3);
            this.groupImage.Name = "groupImage";
            this.groupImage.Size = new System.Drawing.Size(403, 354);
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
            this.toolTip.SetToolTip(this.labelStartOffset, "额外采集并丢弃的前导行数。固定曲面长度 =（开始偏移 + 采集长度）× Y 采样间距。");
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
            this.startOffset.Size = new System.Drawing.Size(209, 23);
            this.startOffset.TabIndex = 1;
            this.toolTip.SetToolTip(this.startOffset, "额外采集并丢弃的前导行数。固定曲面长度 =（开始偏移 + 采集长度）× Y 采样间距。");
            this.startOffset.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelCaptureRows
            // 
            this.labelCaptureRows.Location = new System.Drawing.Point(10, 54);
            this.labelCaptureRows.Name = "labelCaptureRows";
            this.labelCaptureRows.Size = new System.Drawing.Size(170, 20);
            this.labelCaptureRows.TabIndex = 2;
            this.labelCaptureRows.Text = "采集长度 (行)：";
            this.toolTip.SetToolTip(this.labelCaptureRows, "固定长度采集的有效行数，另加开始偏移行。图像起点 + 图像高度不能超过此值。");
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
            this.captureRows.Size = new System.Drawing.Size(209, 23);
            this.captureRows.TabIndex = 3;
            this.toolTip.SetToolTip(this.captureRows, "固定长度采集的有效行数，另加开始偏移行。图像起点 + 图像高度不能超过此值。");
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
            this.toolTip.SetToolTip(this.labelImageOffset, "从有效采集区开始再跳过的行数；与开始偏移相加后确定最终图像截取起点。");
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
            this.imageOffset.Size = new System.Drawing.Size(209, 23);
            this.imageOffset.TabIndex = 5;
            this.toolTip.SetToolTip(this.imageOffset, "从有效采集区开始再跳过的行数；与开始偏移相加后确定最终图像截取起点。");
            this.imageOffset.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelImageRows
            // 
            this.labelImageRows.Location = new System.Drawing.Point(10, 106);
            this.labelImageRows.Name = "labelImageRows";
            this.labelImageRows.Size = new System.Drawing.Size(170, 20);
            this.labelImageRows.TabIndex = 6;
            this.labelImageRows.Text = "图像高度 (行)：";
            this.toolTip.SetToolTip(this.labelImageRows, "最终输出高度图的行数。图像起点 + 图像高度不能超过采集长度。");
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
            this.imageRows.Size = new System.Drawing.Size(209, 23);
            this.imageRows.TabIndex = 7;
            this.toolTip.SetToolTip(this.imageRows, "最终输出高度图的行数。图像起点 + 图像高度不能超过采集长度。");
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
            this.toolTip.SetToolTip(this.labelImageColumns, "最终输出高度图的列数。0 保留完整宽度；非 0 从左侧截取指定列数，不能大于实际返回宽度。");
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
            this.imageColumns.Size = new System.Drawing.Size(209, 23);
            this.imageColumns.TabIndex = 9;
            this.toolTip.SetToolTip(this.imageColumns, "最终输出高度图的列数。0 保留完整宽度；非 0 从左侧截取指定列数，不能大于实际返回宽度。");
            this.imageColumns.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // labelXSpacing
            // 
            this.labelXSpacing.Location = new System.Drawing.Point(10, 158);
            this.labelXSpacing.Name = "labelXSpacing";
            this.labelXSpacing.Size = new System.Drawing.Size(170, 20);
            this.labelXSpacing.TabIndex = 10;
            this.labelXSpacing.Text = "X 输出间距 (mm)：";
            this.toolTip.SetToolTip(this.labelXSpacing, "相邻输出列的 X 间距，单位 mm。支持时设置设备间距，否则按实际坐标最近邻重采样；加密输出不会增加测量细节。");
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
            this.xSpacing.Size = new System.Drawing.Size(209, 23);
            this.xSpacing.TabIndex = 11;
            this.toolTip.SetToolTip(this.xSpacing, "相邻输出列的 X 间距，单位 mm。支持时设置设备间距，否则按实际坐标最近邻重采样；加密输出不会增加测量细节。");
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
            this.toolTip.SetToolTip(this.labelYSpacing, "相邻轮廓的 Y 间距，单位 mm。编码器模式每移动该距离采一条；连续模式结合采集频率确定移动速度。");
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
            this.ySpacing.Size = new System.Drawing.Size(209, 23);
            this.ySpacing.TabIndex = 13;
            this.toolTip.SetToolTip(this.ySpacing, "相邻轮廓的 Y 间距，单位 mm。编码器模式每移动该距离采一条；连续模式结合采集频率确定移动速度。");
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
            this.toolTip.SetToolTip(this.labelEncoderResolution, "编码器每 tick 对应的实际位移，单位 mm/tick，应按编码器及传动机构设置。与 Y 间距共同决定运动采样。");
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
            this.encoderResolution.Size = new System.Drawing.Size(209, 23);
            this.encoderResolution.TabIndex = 15;
            this.toolTip.SetToolTip(this.encoderResolution, "编码器每 tick 对应的实际位移，单位 mm/tick，应按编码器及传动机构设置。与 Y 间距共同决定运动采样。");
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
            this.toolTip.SetToolTip(this.labelDepthRange, "软件将固定高度零位两侧的此高度范围映射为 16 位整数灰度；每灰度 = 此值 / 65535 mm，超范围记为无效点 0。\r\n它决定算法的高度刻度，不是硬件 RO" +
        "I 的 Measurement Range。");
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
            this.depthRange.Size = new System.Drawing.Size(209, 23);
            this.depthRange.TabIndex = 17;
            this.toolTip.SetToolTip(this.depthRange, "软件将固定高度零位两侧的此高度范围映射为 16 位整数灰度；每灰度 = 此值 / 65535 mm，超范围记为无效点 0。\r\n它决定算法的高度刻度，不是硬件 RO" +
        "I 的 Measurement Range。");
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
            this.toolTip.SetToolTip(this.labelDepthScale, "检测高度图中每个灰度等级对应的毫米数 = 深度视野 / 65535。0 表示无效点，固定零位对应约 32768。");
            // 
            // depthScale
            // 
            this.depthScale.Location = new System.Drawing.Point(182, 262);
            this.depthScale.Name = "depthScale";
            this.depthScale.Size = new System.Drawing.Size(205, 20);
            this.depthScale.TabIndex = 19;
            this.depthScale.Text = "-- mm/灰度";
            this.toolTip.SetToolTip(this.depthScale, "检测高度图中每个灰度等级对应的毫米数 = 深度视野 / 65535。0 表示无效点，固定零位对应约 32768。");
            // 
            // roiSettings
            // 
            this.roiSettings.ColumnCount = 1;
            this.roiSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.roiSettings.Controls.Add(this.groupRoi, 0, 0);
            this.roiSettings.Controls.Add(this.groupHeightMapping, 0, 1);
            this.roiSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiSettings.Location = new System.Drawing.Point(821, 3);
            this.roiSettings.Name = "roiSettings";
            this.roiSettings.RowCount = 2;
            this.roiSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 256F));
            this.roiSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.roiSettings.Size = new System.Drawing.Size(406, 354);
            this.roiSettings.TabIndex = 2;
            // 
            // groupRoi
            // 
            this.groupRoi.Controls.Add(this.setRoi);
            this.groupRoi.Controls.Add(this.labelRoiCamera);
            this.groupRoi.Controls.Add(this.roiCameraSelection);
            this.groupRoi.Controls.Add(this.roiTable);
            this.groupRoi.Controls.Add(this.roiHelp);
            this.groupRoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupRoi.Location = new System.Drawing.Point(0, 0);
            this.groupRoi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.groupRoi.Name = "groupRoi";
            this.groupRoi.Size = new System.Drawing.Size(406, 252);
            this.groupRoi.TabIndex = 0;
            this.groupRoi.TabStop = false;
            this.groupRoi.Text = "Active Area / 硬件 ROI（mm）";
            // 
            // setRoi
            // 
            this.setRoi.AutoSize = true;
            this.setRoi.Location = new System.Drawing.Point(10, 22);
            this.setRoi.Name = "setRoi";
            this.setRoi.Size = new System.Drawing.Size(235, 21);
            this.setRoi.TabIndex = 0;
            this.setRoi.Text = "设置硬件 ROI（关闭时沿用设备 ROI）";
            this.toolTip.SetToolTip(this.setRoi, "开启时应用下方 Active Area 尺寸和起点到设备。关闭时沿用设备已有 ROI；软件截取、重采样与固定高度零位仍生效。");
            this.setRoi.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // labelRoiCamera
            // 
            this.labelRoiCamera.Location = new System.Drawing.Point(10, 48);
            this.labelRoiCamera.Name = "labelRoiCamera";
            this.labelRoiCamera.Size = new System.Drawing.Size(62, 22);
            this.labelRoiCamera.TabIndex = 1;
            this.labelRoiCamera.Text = "传感器：";
            this.toolTip.SetToolTip(this.labelRoiCamera, "选择查看和编辑相机 A 或 B 的 ROI 起点，并显示该设备的 Min / Max。双相机共用 X 视野宽度和 Z 测量范围。");
            // 
            // roiCameraSelection
            // 
            this.roiCameraSelection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.roiCameraSelection.Location = new System.Drawing.Point(76, 45);
            this.roiCameraSelection.Name = "roiCameraSelection";
            this.roiCameraSelection.Size = new System.Drawing.Size(165, 25);
            this.roiCameraSelection.TabIndex = 1;
            this.toolTip.SetToolTip(this.roiCameraSelection, "选择查看和编辑相机 A 或 B 的 ROI 起点，并显示该设备的 Min / Max。双相机共用 X 视野宽度和 Z 测量范围。");
            this.roiCameraSelection.SelectedIndexChanged += new System.EventHandler(this.RoiCameraChanged);
            // 
            // roiTable
            // 
            this.roiTable.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.roiTable.ColumnCount = 4;
            this.roiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.roiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.roiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23F));
            this.roiTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.roiTable.Controls.Add(this.labelRoiParameter, 0, 0);
            this.roiTable.Controls.Add(this.labelRoiMin, 1, 0);
            this.roiTable.Controls.Add(this.labelRoiValue, 2, 0);
            this.roiTable.Controls.Add(this.labelRoiMax, 3, 0);
            this.roiTable.Controls.Add(this.labelRoiWidth, 0, 1);
            this.roiTable.Controls.Add(this.roiWidthMin, 1, 1);
            this.roiTable.Controls.Add(this.roiWidth, 2, 1);
            this.roiTable.Controls.Add(this.roiWidthMax, 3, 1);
            this.roiTable.Controls.Add(this.labelRoiHeight, 0, 2);
            this.roiTable.Controls.Add(this.roiHeightMin, 1, 2);
            this.roiTable.Controls.Add(this.roiHeight, 2, 2);
            this.roiTable.Controls.Add(this.roiHeightMax, 3, 2);
            this.roiTable.Controls.Add(this.labelRoiAX, 0, 3);
            this.roiTable.Controls.Add(this.roiXMin, 1, 3);
            this.roiTable.Controls.Add(this.roiXValue, 2, 3);
            this.roiTable.Controls.Add(this.roiXMax, 3, 3);
            this.roiTable.Controls.Add(this.labelRoiAZ, 0, 4);
            this.roiTable.Controls.Add(this.roiZMin, 1, 4);
            this.roiTable.Controls.Add(this.roiZValue, 2, 4);
            this.roiTable.Controls.Add(this.roiZMax, 3, 4);
            this.roiTable.Location = new System.Drawing.Point(8, 76);
            this.roiTable.Name = "roiTable";
            this.roiTable.RowCount = 5;
            this.roiTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.roiTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.roiTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.roiTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.roiTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.roiTable.Size = new System.Drawing.Size(390, 148);
            this.roiTable.TabIndex = 2;
            this.toolTip.SetToolTip(this.roiTable, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围" +
        "可能变化。");
            // 
            // labelRoiParameter
            // 
            this.labelRoiParameter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiParameter.Location = new System.Drawing.Point(2, 0);
            this.labelRoiParameter.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiParameter.Name = "labelRoiParameter";
            this.labelRoiParameter.Size = new System.Drawing.Size(163, 20);
            this.labelRoiParameter.TabIndex = 0;
            this.labelRoiParameter.Text = "参数（mm）";
            this.labelRoiParameter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelRoiMin
            // 
            this.labelRoiMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiMin.Location = new System.Drawing.Point(169, 0);
            this.labelRoiMin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiMin.Name = "labelRoiMin";
            this.labelRoiMin.Size = new System.Drawing.Size(62, 20);
            this.labelRoiMin.TabIndex = 1;
            this.labelRoiMin.Text = "Min";
            this.labelRoiMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolTip.SetToolTip(this.labelRoiMin, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围" +
        "可能变化。");
            // 
            // labelRoiValue
            // 
            this.labelRoiValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiValue.Location = new System.Drawing.Point(235, 0);
            this.labelRoiValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiValue.Name = "labelRoiValue";
            this.labelRoiValue.Size = new System.Drawing.Size(85, 20);
            this.labelRoiValue.TabIndex = 2;
            this.labelRoiValue.Text = "Value";
            this.labelRoiValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelRoiMax
            // 
            this.labelRoiMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiMax.Location = new System.Drawing.Point(324, 0);
            this.labelRoiMax.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiMax.Name = "labelRoiMax";
            this.labelRoiMax.Size = new System.Drawing.Size(64, 20);
            this.labelRoiMax.TabIndex = 3;
            this.labelRoiMax.Text = "Max";
            this.labelRoiMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolTip.SetToolTip(this.labelRoiMax, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围" +
        "可能变化。");
            // 
            // labelRoiWidth
            // 
            this.labelRoiWidth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiWidth.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.labelRoiWidth.Location = new System.Drawing.Point(2, 20);
            this.labelRoiWidth.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiWidth.Name = "labelRoiWidth";
            this.labelRoiWidth.Size = new System.Drawing.Size(163, 32);
            this.labelRoiWidth.TabIndex = 4;
            this.labelRoiWidth.Text = "X Field of View\r\nX 视野宽度";
            this.labelRoiWidth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTip.SetToolTip(this.labelRoiWidth, "X Field of View：硬件 ROI 的 X 视野宽度，单位 mm。\r\nX 右边界 = X Start + 宽度；X 中心 = X Start + 宽度 " +
        "/ 2。");
            // 
            // roiWidthMin
            // 
            this.roiWidthMin.BackColor = System.Drawing.SystemColors.Control;
            this.roiWidthMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiWidthMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiWidthMin.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiWidthMin.Location = new System.Drawing.Point(169, 25);
            this.roiWidthMin.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiWidthMin.Name = "roiWidthMin";
            this.roiWidthMin.Size = new System.Drawing.Size(62, 23);
            this.roiWidthMin.TabIndex = 5;
            this.roiWidthMin.Text = "—";
            this.roiWidthMin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip.SetToolTip(this.roiWidthMin, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围" +
        "可能变化。");
            // 
            // roiWidth
            // 
            this.roiWidth.DecimalPlaces = 4;
            this.roiWidth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiWidth.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiWidth.Location = new System.Drawing.Point(235, 25);
            this.roiWidth.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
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
            this.roiWidth.Size = new System.Drawing.Size(85, 23);
            this.roiWidth.TabIndex = 0;
            this.toolTip.SetToolTip(this.roiWidth, "X Field of View：硬件 ROI 的 X 视野宽度，单位 mm。\r\nX 右边界 = X Start + 宽度；X 中心 = X Start + 宽度 " +
        "/ 2。");
            this.roiWidth.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.roiWidth.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // roiWidthMax
            // 
            this.roiWidthMax.BackColor = System.Drawing.SystemColors.Control;
            this.roiWidthMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiWidthMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiWidthMax.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiWidthMax.Location = new System.Drawing.Point(324, 25);
            this.roiWidthMax.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiWidthMax.Name = "roiWidthMax";
            this.roiWidthMax.Size = new System.Drawing.Size(64, 23);
            this.roiWidthMax.TabIndex = 6;
            this.roiWidthMax.Text = "—";
            this.roiWidthMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip.SetToolTip(this.roiWidthMax, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围" +
        "可能变化。");
            // 
            // labelRoiHeight
            // 
            this.labelRoiHeight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiHeight.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.labelRoiHeight.Location = new System.Drawing.Point(2, 52);
            this.labelRoiHeight.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiHeight.Name = "labelRoiHeight";
            this.labelRoiHeight.Size = new System.Drawing.Size(163, 32);
            this.labelRoiHeight.TabIndex = 7;
            this.labelRoiHeight.Text = "Measurement Range\r\nZ 测量范围";
            this.labelRoiHeight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTip.SetToolTip(this.labelRoiHeight, "Measurement Range：硬件 ROI 的 Z 测量范围，单位 mm。\r\nZ 上边界 = Z Start + 此范围；与软件灰度换算的深度视野分别设置。" +
        "");
            // 
            // roiHeightMin
            // 
            this.roiHeightMin.BackColor = System.Drawing.SystemColors.Control;
            this.roiHeightMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiHeightMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiHeightMin.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiHeightMin.Location = new System.Drawing.Point(169, 57);
            this.roiHeightMin.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiHeightMin.Name = "roiHeightMin";
            this.roiHeightMin.Size = new System.Drawing.Size(62, 23);
            this.roiHeightMin.TabIndex = 8;
            this.roiHeightMin.Text = "—";
            this.roiHeightMin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip.SetToolTip(this.roiHeightMin, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围" +
        "可能变化。");
            // 
            // roiHeight
            // 
            this.roiHeight.DecimalPlaces = 4;
            this.roiHeight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiHeight.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiHeight.Location = new System.Drawing.Point(235, 57);
            this.roiHeight.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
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
            this.roiHeight.Size = new System.Drawing.Size(85, 23);
            this.roiHeight.TabIndex = 1;
            this.toolTip.SetToolTip(this.roiHeight, "Measurement Range：硬件 ROI 的 Z 测量范围，单位 mm。\r\nZ 上边界 = Z Start + 此范围；与软件灰度换算的深度视野分别设置。" +
        "");
            this.roiHeight.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.roiHeight.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // roiHeightMax
            // 
            this.roiHeightMax.BackColor = System.Drawing.SystemColors.Control;
            this.roiHeightMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiHeightMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiHeightMax.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiHeightMax.Location = new System.Drawing.Point(324, 57);
            this.roiHeightMax.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiHeightMax.Name = "roiHeightMax";
            this.roiHeightMax.Size = new System.Drawing.Size(64, 23);
            this.roiHeightMax.TabIndex = 9;
            this.roiHeightMax.Text = "—";
            this.roiHeightMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip.SetToolTip(this.roiHeightMax, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围" +
        "可能变化。");
            // 
            // labelRoiAX
            // 
            this.labelRoiAX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiAX.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.labelRoiAX.Location = new System.Drawing.Point(2, 84);
            this.labelRoiAX.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiAX.Name = "labelRoiAX";
            this.labelRoiAX.Size = new System.Drawing.Size(163, 32);
            this.labelRoiAX.TabIndex = 10;
            this.labelRoiAX.Text = "X Start / X 起点";
            this.labelRoiAX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTip.SetToolTip(this.labelRoiAX, "当前所选相机的 X Start：ROI 左边界位置，单位 mm。\r\n中心 = X Start + 宽度 / 2；让中心为 0 时起点设为 −宽度 / 2。");
            // 
            // roiXMin
            // 
            this.roiXMin.BackColor = System.Drawing.SystemColors.Control;
            this.roiXMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiXMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiXMin.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiXMin.Location = new System.Drawing.Point(169, 89);
            this.roiXMin.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiXMin.Name = "roiXMin";
            this.roiXMin.Size = new System.Drawing.Size(62, 23);
            this.roiXMin.TabIndex = 11;
            this.roiXMin.Text = "—";
            this.roiXMin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip.SetToolTip(this.roiXMin, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围" +
        "可能变化。");
            // 
            // roiXValue
            // 
            this.roiXValue.Controls.Add(this.roiAX);
            this.roiXValue.Controls.Add(this.roiBX);
            this.roiXValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiXValue.Location = new System.Drawing.Point(235, 89);
            this.roiXValue.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiXValue.Name = "roiXValue";
            this.roiXValue.Size = new System.Drawing.Size(85, 23);
            this.roiXValue.TabIndex = 12;
            // 
            // roiAX
            // 
            this.roiAX.DecimalPlaces = 4;
            this.roiAX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiAX.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiAX.Location = new System.Drawing.Point(0, 0);
            this.roiAX.Margin = new System.Windows.Forms.Padding(0);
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
            this.roiAX.Size = new System.Drawing.Size(85, 23);
            this.roiAX.TabIndex = 0;
            this.toolTip.SetToolTip(this.roiAX, "相机 A 的 X Start：ROI 左边界在传感器坐标系中的位置，单位 mm。\r\n这是起点，不是中心；让 ROI 中心为 0 时应设置为 −宽度 / 2。");
            this.roiAX.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // roiBX
            // 
            this.roiBX.DecimalPlaces = 4;
            this.roiBX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiBX.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiBX.Location = new System.Drawing.Point(0, 0);
            this.roiBX.Margin = new System.Windows.Forms.Padding(0);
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
            this.roiBX.Size = new System.Drawing.Size(85, 23);
            this.roiBX.TabIndex = 1;
            this.toolTip.SetToolTip(this.roiBX, "相机 B 的 X Start：ROI 左边界位置，单位 mm。B 起点单独保存；中心 = 此值 + 宽度 / 2。");
            this.roiBX.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // roiXMax
            // 
            this.roiXMax.BackColor = System.Drawing.SystemColors.Control;
            this.roiXMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiXMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiXMax.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiXMax.Location = new System.Drawing.Point(324, 89);
            this.roiXMax.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiXMax.Name = "roiXMax";
            this.roiXMax.Size = new System.Drawing.Size(64, 23);
            this.roiXMax.TabIndex = 13;
            this.roiXMax.Text = "—";
            this.roiXMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip.SetToolTip(this.roiXMax, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围" +
        "可能变化。");
            // 
            // labelRoiAZ
            // 
            this.labelRoiAZ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRoiAZ.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.labelRoiAZ.Location = new System.Drawing.Point(2, 116);
            this.labelRoiAZ.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRoiAZ.Name = "labelRoiAZ";
            this.labelRoiAZ.Size = new System.Drawing.Size(163, 32);
            this.labelRoiAZ.TabIndex = 14;
            this.labelRoiAZ.Text = "Z Start / Z 起点";
            this.labelRoiAZ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTip.SetToolTip(this.labelRoiAZ, "当前所选相机的 Z Start：ROI 下边界在传感器坐标系中的位置，单位 mm；与软件高度零位分别设置。");
            // 
            // roiZMin
            // 
            this.roiZMin.BackColor = System.Drawing.SystemColors.Control;
            this.roiZMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiZMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiZMin.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiZMin.Location = new System.Drawing.Point(169, 121);
            this.roiZMin.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiZMin.Name = "roiZMin";
            this.roiZMin.Size = new System.Drawing.Size(62, 23);
            this.roiZMin.TabIndex = 15;
            this.roiZMin.Text = "—";
            this.roiZMin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip.SetToolTip(this.roiZMin, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围" +
        "可能变化。");
            // 
            // roiZValue
            // 
            this.roiZValue.Controls.Add(this.roiAZ);
            this.roiZValue.Controls.Add(this.roiBZ);
            this.roiZValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiZValue.Location = new System.Drawing.Point(235, 121);
            this.roiZValue.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiZValue.Name = "roiZValue";
            this.roiZValue.Size = new System.Drawing.Size(85, 23);
            this.roiZValue.TabIndex = 16;
            // 
            // roiAZ
            // 
            this.roiAZ.DecimalPlaces = 4;
            this.roiAZ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiAZ.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiAZ.Location = new System.Drawing.Point(0, 0);
            this.roiAZ.Margin = new System.Windows.Forms.Padding(0);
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
            this.roiAZ.Size = new System.Drawing.Size(85, 23);
            this.roiAZ.TabIndex = 0;
            this.toolTip.SetToolTip(this.roiAZ, "相机 A 的 Z Start：ROI 下边界在传感器坐标系中的位置，单位 mm。\r\n这是硬件区域的位置，与软件高度零位分别设置。");
            this.roiAZ.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // roiBZ
            // 
            this.roiBZ.DecimalPlaces = 4;
            this.roiBZ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiBZ.Increment = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.roiBZ.Location = new System.Drawing.Point(0, 0);
            this.roiBZ.Margin = new System.Windows.Forms.Padding(0);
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
            this.roiBZ.Size = new System.Drawing.Size(85, 23);
            this.roiBZ.TabIndex = 1;
            this.toolTip.SetToolTip(this.roiBZ, "相机 B 的 Z Start：ROI 下边界在传感器坐标系中的位置，单位 mm。B 起点单独保存。");
            this.roiBZ.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // roiZMax
            // 
            this.roiZMax.BackColor = System.Drawing.SystemColors.Control;
            this.roiZMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roiZMax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.roiZMax.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiZMax.Location = new System.Drawing.Point(324, 121);
            this.roiZMax.Margin = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.roiZMax.Name = "roiZMax";
            this.roiZMax.Size = new System.Drawing.Size(64, 23);
            this.roiZMax.TabIndex = 17;
            this.roiZMax.Text = "—";
            this.roiZMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip.SetToolTip(this.roiZMax, "Min / Max 是所选设备返回的当前允许范围，只读，连接或应用参数后读取；未连接时显示 —。\r\nValue 是当前参数组准备应用的数值；修改尺寸后起点允许范围" +
        "可能变化。");
            // 
            // roiHelp
            // 
            this.roiHelp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.roiHelp.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.roiHelp.ForeColor = System.Drawing.Color.DimGray;
            this.roiHelp.Location = new System.Drawing.Point(10, 228);
            this.roiHelp.Name = "roiHelp";
            this.roiHelp.Size = new System.Drawing.Size(388, 18);
            this.roiHelp.TabIndex = 3;
            this.roiHelp.Text = "单位：mm。Min / Max 为设备当前允许范围。";
            // 
            // groupHeightMapping
            // 
            this.groupHeightMapping.Controls.Add(this.labelHeightCenter);
            this.groupHeightMapping.Controls.Add(this.heightCenter);
            this.groupHeightMapping.Controls.Add(this.autoHeightCenter);
            this.groupHeightMapping.Controls.Add(this.heightHelp);
            this.groupHeightMapping.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupHeightMapping.Location = new System.Drawing.Point(0, 256);
            this.groupHeightMapping.Margin = new System.Windows.Forms.Padding(0);
            this.groupHeightMapping.Name = "groupHeightMapping";
            this.groupHeightMapping.Size = new System.Drawing.Size(406, 98);
            this.groupHeightMapping.TabIndex = 1;
            this.groupHeightMapping.TabStop = false;
            this.groupHeightMapping.Text = "软件高度换算（独立于硬件 ROI）";
            // 
            // labelHeightCenter
            // 
            this.labelHeightCenter.Location = new System.Drawing.Point(10, 27);
            this.labelHeightCenter.Name = "labelHeightCenter";
            this.labelHeightCenter.Size = new System.Drawing.Size(170, 22);
            this.labelHeightCenter.TabIndex = 0;
            this.labelHeightCenter.Text = "高度零位 (mm)：";
            this.toolTip.SetToolTip(this.labelHeightCenter, "软件将 LMI 原始 Z 减去此固定值，再按原项目规则转成 16 位高度图。A/B 共用此零位。\r\n改变零位后需重新进行双相机标定并保存；不修改硬件 ROI。");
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
            this.heightCenter.Location = new System.Drawing.Point(182, 24);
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
            this.heightCenter.Size = new System.Drawing.Size(212, 23);
            this.heightCenter.TabIndex = 0;
            this.toolTip.SetToolTip(this.heightCenter, "软件将 LMI 原始 Z 减去此固定值，再按原项目规则转成 16 位高度图。A/B 共用此零位。\r\n改变零位后需重新进行双相机标定并保存；不修改硬件 ROI。");
            this.heightCenter.ValueChanged += new System.EventHandler(this.Changed);
            // 
            // autoHeightCenter
            // 
            this.autoHeightCenter.AutoSize = true;
            this.autoHeightCenter.Location = new System.Drawing.Point(10, 51);
            this.autoHeightCenter.Name = "autoHeightCenter";
            this.autoHeightCenter.Size = new System.Drawing.Size(207, 21);
            this.autoHeightCenter.TabIndex = 1;
            this.autoHeightCenter.Text = "下次采集确定高度零位（仅一次）";
            this.toolTip.SetToolTip(this.autoHeightCenter, "仅用下一次有效采集确定一次高度零位，随后自动取消；确定后请保存参数。\r\n后续使用同一固定值，不逐帧归零，也不自动改变深度视野。");
            this.autoHeightCenter.CheckedChanged += new System.EventHandler(this.Changed);
            // 
            // heightHelp
            // 
            this.heightHelp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.heightHelp.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F);
            this.heightHelp.ForeColor = System.Drawing.Color.DimGray;
            this.heightHelp.Location = new System.Drawing.Point(10, 76);
            this.heightHelp.Name = "heightHelp";
            this.heightHelp.Size = new System.Drawing.Size(388, 18);
            this.heightHelp.TabIndex = 2;
            this.heightHelp.Text = "A/B 共用零位；改变后需重做双相机标定并保存。";
            // 
            // motorPage
            // 
            this.motorPage.AutoScroll = true;
            this.motorPage.Controls.Add(this.motorColumns);
            this.motorPage.Location = new System.Drawing.Point(4, 26);
            this.motorPage.Name = "motorPage";
            this.motorPage.Size = new System.Drawing.Size(1230, 360);
            this.motorPage.TabIndex = 1;
            this.motorPage.Text = "电机参数与调试";
            // 
            // motorColumns
            // 
            this.motorColumns.AutoSize = true;
            this.motorColumns.ColumnCount = 4;
            this.motorColumns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.motorColumns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.motorColumns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.motorColumns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.motorColumns.Controls.Add(this.motorCommunicationGroup, 0, 0);
            this.motorColumns.Controls.Add(this.motorMechanicsGroup, 1, 0);
            this.motorColumns.Controls.Add(this.motorScanGroup, 2, 0);
            this.motorColumns.Controls.Add(this.motorDebugGroup, 3, 0);
            this.motorColumns.Controls.Add(this.motorHelp, 0, 1);
            this.motorColumns.Dock = System.Windows.Forms.DockStyle.Top;
            this.motorColumns.Location = new System.Drawing.Point(0, 0);
            this.motorColumns.Name = "motorColumns";
            this.motorColumns.Padding = new System.Windows.Forms.Padding(2);
            this.motorColumns.RowCount = 2;
            this.motorColumns.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.motorColumns.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorColumns.Size = new System.Drawing.Size(1230, 313);
            this.motorColumns.TabIndex = 0;
            // 
            // motorCommunicationGroup
            // 
            this.motorCommunicationGroup.Controls.Add(this.motorCommunicationTable);
            this.motorCommunicationGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorCommunicationGroup.Location = new System.Drawing.Point(5, 5);
            this.motorCommunicationGroup.Name = "motorCommunicationGroup";
            this.motorCommunicationGroup.Padding = new System.Windows.Forms.Padding(5, 18, 5, 5);
            this.motorCommunicationGroup.Size = new System.Drawing.Size(300, 274);
            this.motorCommunicationGroup.TabIndex = 0;
            this.motorCommunicationGroup.TabStop = false;
            this.motorCommunicationGroup.Text = "通信串口";
            // 
            // motorCommunicationTable
            // 
            this.motorCommunicationTable.AutoSize = true;
            this.motorCommunicationTable.ColumnCount = 2;
            this.motorCommunicationTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.motorCommunicationTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.motorCommunicationTable.Controls.Add(this.motorPortLabel, 0, 0);
            this.motorCommunicationTable.Controls.Add(this.motorPort, 1, 0);
            this.motorCommunicationTable.Controls.Add(this.motorBaudLabel, 0, 1);
            this.motorCommunicationTable.Controls.Add(this.motorBaud, 1, 1);
            this.motorCommunicationTable.Controls.Add(this.motorDataBitsLabel, 0, 2);
            this.motorCommunicationTable.Controls.Add(this.motorDataBits, 1, 2);
            this.motorCommunicationTable.Controls.Add(this.motorParityLabel, 0, 3);
            this.motorCommunicationTable.Controls.Add(this.motorParity, 1, 3);
            this.motorCommunicationTable.Controls.Add(this.motorStopBitsLabel, 0, 4);
            this.motorCommunicationTable.Controls.Add(this.motorStopBits, 1, 4);
            this.motorCommunicationTable.Controls.Add(this.motorStationLabel, 0, 5);
            this.motorCommunicationTable.Controls.Add(this.motorStation, 1, 5);
            this.motorCommunicationTable.Controls.Add(this.motorCommunicationTimeoutLabel, 0, 6);
            this.motorCommunicationTable.Controls.Add(this.motorCommunicationTimeout, 1, 6);
            this.motorCommunicationTable.Controls.Add(this.motorMoveTimeoutLabel, 0, 7);
            this.motorCommunicationTable.Controls.Add(this.motorMoveTimeout, 1, 7);
            this.motorCommunicationTable.Dock = System.Windows.Forms.DockStyle.Top;
            this.motorCommunicationTable.Location = new System.Drawing.Point(5, 34);
            this.motorCommunicationTable.Name = "motorCommunicationTable";
            this.motorCommunicationTable.RowCount = 8;
            this.motorCommunicationTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorCommunicationTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorCommunicationTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorCommunicationTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorCommunicationTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorCommunicationTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorCommunicationTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorCommunicationTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorCommunicationTable.Size = new System.Drawing.Size(290, 240);
            this.motorCommunicationTable.TabIndex = 0;
            // 
            // motorPortLabel
            // 
            this.motorPortLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorPortLabel.AutoSize = true;
            this.motorPortLabel.Location = new System.Drawing.Point(3, 7);
            this.motorPortLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorPortLabel.Name = "motorPortLabel";
            this.motorPortLabel.Size = new System.Drawing.Size(44, 17);
            this.motorPortLabel.TabIndex = 0;
            this.motorPortLabel.Text = "串口号";
            // 
            // motorPort
            // 
            this.motorPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorPort.Location = new System.Drawing.Point(159, 3);
            this.motorPort.Name = "motorPort";
            this.motorPort.Size = new System.Drawing.Size(128, 23);
            this.motorPort.TabIndex = 1;
            this.motorPort.Text = "COM2";
            this.motorPort.TextChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorBaudLabel
            // 
            this.motorBaudLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorBaudLabel.AutoSize = true;
            this.motorBaudLabel.Location = new System.Drawing.Point(3, 37);
            this.motorBaudLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorBaudLabel.Name = "motorBaudLabel";
            this.motorBaudLabel.Size = new System.Drawing.Size(44, 17);
            this.motorBaudLabel.TabIndex = 2;
            this.motorBaudLabel.Text = "波特率";
            // 
            // motorBaud
            // 
            this.motorBaud.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.motorBaud.Items.AddRange(new object[] {
            9600,
            19200,
            38400,
            115200});
            this.motorBaud.Location = new System.Drawing.Point(159, 32);
            this.motorBaud.Name = "motorBaud";
            this.motorBaud.Size = new System.Drawing.Size(128, 25);
            this.motorBaud.TabIndex = 3;
            this.motorBaud.SelectedIndexChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorDataBitsLabel
            // 
            this.motorDataBitsLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorDataBitsLabel.AutoSize = true;
            this.motorDataBitsLabel.Location = new System.Drawing.Point(3, 68);
            this.motorDataBitsLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorDataBitsLabel.Name = "motorDataBitsLabel";
            this.motorDataBitsLabel.Size = new System.Drawing.Size(56, 17);
            this.motorDataBitsLabel.TabIndex = 4;
            this.motorDataBitsLabel.Text = "数据位数";
            // 
            // motorDataBits
            // 
            this.motorDataBits.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorDataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.motorDataBits.Items.AddRange(new object[] {
            5,
            6,
            7,
            8});
            this.motorDataBits.Location = new System.Drawing.Point(159, 63);
            this.motorDataBits.Name = "motorDataBits";
            this.motorDataBits.Size = new System.Drawing.Size(128, 25);
            this.motorDataBits.TabIndex = 5;
            this.toolTip.SetToolTip(this.motorDataBits, "串口数据位数，默认8位，必须与设备设置一致。α7E Modbus RTU 使用8位。");
            this.motorDataBits.SelectedIndexChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorParityLabel
            // 
            this.motorParityLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorParityLabel.AutoSize = true;
            this.motorParityLabel.Location = new System.Drawing.Point(3, 99);
            this.motorParityLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorParityLabel.Name = "motorParityLabel";
            this.motorParityLabel.Size = new System.Drawing.Size(44, 17);
            this.motorParityLabel.TabIndex = 6;
            this.motorParityLabel.Text = "校验位";
            // 
            // motorParity
            // 
            this.motorParity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.motorParity.Items.AddRange(new object[] {
            "无",
            "奇",
            "偶"});
            this.motorParity.Location = new System.Drawing.Point(159, 94);
            this.motorParity.Name = "motorParity";
            this.motorParity.Size = new System.Drawing.Size(128, 25);
            this.motorParity.TabIndex = 7;
            this.motorParity.SelectedIndexChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorStopBitsLabel
            // 
            this.motorStopBitsLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorStopBitsLabel.AutoSize = true;
            this.motorStopBitsLabel.Location = new System.Drawing.Point(3, 130);
            this.motorStopBitsLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorStopBitsLabel.Name = "motorStopBitsLabel";
            this.motorStopBitsLabel.Size = new System.Drawing.Size(44, 17);
            this.motorStopBitsLabel.TabIndex = 8;
            this.motorStopBitsLabel.Text = "停止位";
            // 
            // motorStopBits
            // 
            this.motorStopBits.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.motorStopBits.Items.AddRange(new object[] {
            "1",
            "2"});
            this.motorStopBits.Location = new System.Drawing.Point(159, 125);
            this.motorStopBits.Name = "motorStopBits";
            this.motorStopBits.Size = new System.Drawing.Size(128, 25);
            this.motorStopBits.TabIndex = 9;
            this.motorStopBits.SelectedIndexChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorStationLabel
            // 
            this.motorStationLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorStationLabel.AutoSize = true;
            this.motorStationLabel.Location = new System.Drawing.Point(3, 160);
            this.motorStationLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorStationLabel.Name = "motorStationLabel";
            this.motorStationLabel.Size = new System.Drawing.Size(32, 17);
            this.motorStationLabel.TabIndex = 10;
            this.motorStationLabel.Text = "局号";
            // 
            // motorStation
            // 
            this.motorStation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorStation.Location = new System.Drawing.Point(159, 156);
            this.motorStation.Maximum = new decimal(new int[] {
            31,
            0,
            0,
            0});
            this.motorStation.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.motorStation.Name = "motorStation";
            this.motorStation.Size = new System.Drawing.Size(128, 23);
            this.motorStation.TabIndex = 11;
            this.motorStation.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.motorStation.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorCommunicationTimeoutLabel
            // 
            this.motorCommunicationTimeoutLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorCommunicationTimeoutLabel.AutoSize = true;
            this.motorCommunicationTimeoutLabel.Location = new System.Drawing.Point(3, 189);
            this.motorCommunicationTimeoutLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorCommunicationTimeoutLabel.Name = "motorCommunicationTimeoutLabel";
            this.motorCommunicationTimeoutLabel.Size = new System.Drawing.Size(77, 17);
            this.motorCommunicationTimeoutLabel.TabIndex = 12;
            this.motorCommunicationTimeoutLabel.Text = "通信超时 ms";
            // 
            // motorCommunicationTimeout
            // 
            this.motorCommunicationTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorCommunicationTimeout.Location = new System.Drawing.Point(159, 185);
            this.motorCommunicationTimeout.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.motorCommunicationTimeout.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.motorCommunicationTimeout.Name = "motorCommunicationTimeout";
            this.motorCommunicationTimeout.Size = new System.Drawing.Size(128, 23);
            this.motorCommunicationTimeout.TabIndex = 13;
            this.motorCommunicationTimeout.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.motorCommunicationTimeout.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorMoveTimeoutLabel
            // 
            this.motorMoveTimeoutLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorMoveTimeoutLabel.AutoSize = true;
            this.motorMoveTimeoutLabel.Location = new System.Drawing.Point(3, 218);
            this.motorMoveTimeoutLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorMoveTimeoutLabel.Name = "motorMoveTimeoutLabel";
            this.motorMoveTimeoutLabel.Size = new System.Drawing.Size(77, 17);
            this.motorMoveTimeoutLabel.TabIndex = 14;
            this.motorMoveTimeoutLabel.Text = "移动超时 ms";
            // 
            // motorMoveTimeout
            // 
            this.motorMoveTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorMoveTimeout.Location = new System.Drawing.Point(159, 214);
            this.motorMoveTimeout.Maximum = new decimal(new int[] {
            3600000,
            0,
            0,
            0});
            this.motorMoveTimeout.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.motorMoveTimeout.Name = "motorMoveTimeout";
            this.motorMoveTimeout.Size = new System.Drawing.Size(128, 23);
            this.motorMoveTimeout.TabIndex = 15;
            this.motorMoveTimeout.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.motorMoveTimeout.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorMechanicsGroup
            // 
            this.motorMechanicsGroup.Controls.Add(this.motorMechanicsTable);
            this.motorMechanicsGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorMechanicsGroup.Location = new System.Drawing.Point(311, 5);
            this.motorMechanicsGroup.Name = "motorMechanicsGroup";
            this.motorMechanicsGroup.Padding = new System.Windows.Forms.Padding(5, 18, 5, 5);
            this.motorMechanicsGroup.Size = new System.Drawing.Size(300, 274);
            this.motorMechanicsGroup.TabIndex = 1;
            this.motorMechanicsGroup.TabStop = false;
            this.motorMechanicsGroup.Text = "轴与伺服参数";
            // 
            // motorMechanicsTable
            // 
            this.motorMechanicsTable.AutoSize = true;
            this.motorMechanicsTable.ColumnCount = 2;
            this.motorMechanicsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.motorMechanicsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.motorMechanicsTable.Controls.Add(this.motorPulsesLabel, 0, 0);
            this.motorMechanicsTable.Controls.Add(this.motorPulses, 1, 0);
            this.motorMechanicsTable.Controls.Add(this.motorLeadLabel, 0, 1);
            this.motorMechanicsTable.Controls.Add(this.motorLead, 1, 1);
            this.motorMechanicsTable.Controls.Add(this.motorTravelLabel, 0, 2);
            this.motorMechanicsTable.Controls.Add(this.motorTravel, 1, 2);
            this.motorMechanicsTable.Controls.Add(this.motorReturnSpeedLabel, 0, 3);
            this.motorMechanicsTable.Controls.Add(this.motorReturnSpeed, 1, 3);
            this.motorMechanicsTable.Controls.Add(this.motorRunSpeedLabel, 0, 4);
            this.motorMechanicsTable.Controls.Add(this.motorRunSpeed, 1, 4);
            this.motorMechanicsTable.Controls.Add(this.motorToleranceLabel, 0, 5);
            this.motorMechanicsTable.Controls.Add(this.motorTolerance, 1, 5);
            this.motorMechanicsTable.Controls.Add(this.motorAccelerationLabel, 0, 6);
            this.motorMechanicsTable.Controls.Add(this.motorAcceleration, 1, 6);
            this.motorMechanicsTable.Controls.Add(this.motorDecelerationLabel, 0, 7);
            this.motorMechanicsTable.Controls.Add(this.motorDeceleration, 1, 7);
            this.motorMechanicsTable.Dock = System.Windows.Forms.DockStyle.Top;
            this.motorMechanicsTable.Location = new System.Drawing.Point(5, 34);
            this.motorMechanicsTable.Name = "motorMechanicsTable";
            this.motorMechanicsTable.RowCount = 8;
            this.motorMechanicsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorMechanicsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorMechanicsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorMechanicsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorMechanicsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorMechanicsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorMechanicsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorMechanicsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorMechanicsTable.Size = new System.Drawing.Size(290, 232);
            this.motorMechanicsTable.TabIndex = 0;
            // 
            // motorPulsesLabel
            // 
            this.motorPulsesLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorPulsesLabel.AutoSize = true;
            this.motorPulsesLabel.Location = new System.Drawing.Point(3, 7);
            this.motorPulsesLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorPulsesLabel.Name = "motorPulsesLabel";
            this.motorPulsesLabel.Size = new System.Drawing.Size(68, 17);
            this.motorPulsesLabel.TabIndex = 0;
            this.motorPulsesLabel.Text = "每转脉冲数";
            // 
            // motorPulses
            // 
            this.motorPulses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorPulses.Location = new System.Drawing.Point(159, 3);
            this.motorPulses.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.motorPulses.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.motorPulses.Name = "motorPulses";
            this.motorPulses.Size = new System.Drawing.Size(128, 23);
            this.motorPulses.TabIndex = 1;
            this.toolTip.SetToolTip(this.motorPulses, "每转对应电子齿轮换算后的驱动器单位量，用于毫米换算，不是编码器原始分辨率。");
            this.motorPulses.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.motorPulses.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorLeadLabel
            // 
            this.motorLeadLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorLeadLabel.AutoSize = true;
            this.motorLeadLabel.Location = new System.Drawing.Point(3, 36);
            this.motorLeadLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorLeadLabel.Name = "motorLeadLabel";
            this.motorLeadLabel.Size = new System.Drawing.Size(58, 17);
            this.motorLeadLabel.TabIndex = 2;
            this.motorLeadLabel.Text = "导程 mm";
            // 
            // motorLead
            // 
            this.motorLead.DecimalPlaces = 4;
            this.motorLead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorLead.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.motorLead.Location = new System.Drawing.Point(159, 32);
            this.motorLead.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.motorLead.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.motorLead.Name = "motorLead";
            this.motorLead.Size = new System.Drawing.Size(128, 23);
            this.motorLead.TabIndex = 3;
            this.motorLead.Value = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.motorLead.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorTravelLabel
            // 
            this.motorTravelLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorTravelLabel.AutoSize = true;
            this.motorTravelLabel.Location = new System.Drawing.Point(3, 65);
            this.motorTravelLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorTravelLabel.Name = "motorTravelLabel";
            this.motorTravelLabel.Size = new System.Drawing.Size(58, 17);
            this.motorTravelLabel.TabIndex = 4;
            this.motorTravelLabel.Text = "行程 mm";
            // 
            // motorTravel
            // 
            this.motorTravel.DecimalPlaces = 3;
            this.motorTravel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorTravel.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.motorTravel.Location = new System.Drawing.Point(159, 61);
            this.motorTravel.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.motorTravel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.motorTravel.Name = "motorTravel";
            this.motorTravel.Size = new System.Drawing.Size(128, 23);
            this.motorTravel.TabIndex = 5;
            this.toolTip.SetToolTip(this.motorTravel, "正数，限制目标坐标绝对值；150允许-150～+150 mm，实际机械限位按现场配置。");
            this.motorTravel.Value = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.motorTravel.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorReturnSpeedLabel
            // 
            this.motorReturnSpeedLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorReturnSpeedLabel.AutoSize = true;
            this.motorReturnSpeedLabel.Location = new System.Drawing.Point(3, 94);
            this.motorReturnSpeedLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorReturnSpeedLabel.Name = "motorReturnSpeedLabel";
            this.motorReturnSpeedLabel.Size = new System.Drawing.Size(93, 17);
            this.motorReturnSpeedLabel.TabIndex = 6;
            this.motorReturnSpeedLabel.Text = "回程速度 mm/s";
            // 
            // motorReturnSpeed
            // 
            this.motorReturnSpeed.DecimalPlaces = 3;
            this.motorReturnSpeed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorReturnSpeed.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.motorReturnSpeed.Location = new System.Drawing.Point(159, 90);
            this.motorReturnSpeed.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.motorReturnSpeed.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.motorReturnSpeed.Name = "motorReturnSpeed";
            this.motorReturnSpeed.Size = new System.Drawing.Size(128, 23);
            this.motorReturnSpeed.TabIndex = 7;
            this.toolTip.SetToolTip(this.motorReturnSpeed, "用于移到拍照起点及所有手动移动，包括原点定位（移动到绝对坐标0mm）。");
            this.motorReturnSpeed.Value = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.motorReturnSpeed.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorRunSpeedLabel
            // 
            this.motorRunSpeedLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorRunSpeedLabel.AutoSize = true;
            this.motorRunSpeedLabel.Location = new System.Drawing.Point(3, 123);
            this.motorRunSpeedLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorRunSpeedLabel.Name = "motorRunSpeedLabel";
            this.motorRunSpeedLabel.Size = new System.Drawing.Size(93, 17);
            this.motorRunSpeedLabel.TabIndex = 8;
            this.motorRunSpeedLabel.Text = "运行速度 mm/s";
            // 
            // motorRunSpeed
            // 
            this.motorRunSpeed.DecimalPlaces = 3;
            this.motorRunSpeed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorRunSpeed.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.motorRunSpeed.Location = new System.Drawing.Point(159, 119);
            this.motorRunSpeed.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.motorRunSpeed.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.motorRunSpeed.Name = "motorRunSpeed";
            this.motorRunSpeed.Size = new System.Drawing.Size(128, 23);
            this.motorRunSpeed.TabIndex = 9;
            this.motorRunSpeed.Value = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.motorRunSpeed.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorToleranceLabel
            // 
            this.motorToleranceLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorToleranceLabel.AutoSize = true;
            this.motorToleranceLabel.Location = new System.Drawing.Point(3, 152);
            this.motorToleranceLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorToleranceLabel.Name = "motorToleranceLabel";
            this.motorToleranceLabel.Size = new System.Drawing.Size(82, 17);
            this.motorToleranceLabel.TabIndex = 10;
            this.motorToleranceLabel.Text = "到位容差 mm";
            // 
            // motorTolerance
            // 
            this.motorTolerance.DecimalPlaces = 4;
            this.motorTolerance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorTolerance.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.motorTolerance.Location = new System.Drawing.Point(159, 148);
            this.motorTolerance.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.motorTolerance.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.motorTolerance.Name = "motorTolerance";
            this.motorTolerance.Size = new System.Drawing.Size(128, 23);
            this.motorTolerance.TabIndex = 11;
            this.motorTolerance.Value = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.motorTolerance.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorAccelerationLabel
            // 
            this.motorAccelerationLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorAccelerationLabel.AutoSize = true;
            this.motorAccelerationLabel.Location = new System.Drawing.Point(3, 181);
            this.motorAccelerationLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorAccelerationLabel.Name = "motorAccelerationLabel";
            this.motorAccelerationLabel.Size = new System.Drawing.Size(77, 17);
            this.motorAccelerationLabel.TabIndex = 12;
            this.motorAccelerationLabel.Text = "加速时间 ms";
            // 
            // motorAcceleration
            // 
            this.motorAcceleration.DecimalPlaces = 1;
            this.motorAcceleration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorAcceleration.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.motorAcceleration.Location = new System.Drawing.Point(159, 177);
            this.motorAcceleration.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            65536});
            this.motorAcceleration.Name = "motorAcceleration";
            this.motorAcceleration.Size = new System.Drawing.Size(128, 23);
            this.motorAcceleration.TabIndex = 13;
            this.motorAcceleration.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorDecelerationLabel
            // 
            this.motorDecelerationLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorDecelerationLabel.AutoSize = true;
            this.motorDecelerationLabel.Location = new System.Drawing.Point(3, 210);
            this.motorDecelerationLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorDecelerationLabel.Name = "motorDecelerationLabel";
            this.motorDecelerationLabel.Size = new System.Drawing.Size(77, 17);
            this.motorDecelerationLabel.TabIndex = 14;
            this.motorDecelerationLabel.Text = "减速时间 ms";
            // 
            // motorDeceleration
            // 
            this.motorDeceleration.DecimalPlaces = 1;
            this.motorDeceleration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorDeceleration.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.motorDeceleration.Location = new System.Drawing.Point(159, 206);
            this.motorDeceleration.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            65536});
            this.motorDeceleration.Name = "motorDeceleration";
            this.motorDeceleration.Size = new System.Drawing.Size(128, 23);
            this.motorDeceleration.TabIndex = 15;
            this.motorDeceleration.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorScanGroup
            // 
            this.motorScanGroup.Controls.Add(this.motorScanTable);
            this.motorScanGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorScanGroup.Location = new System.Drawing.Point(617, 5);
            this.motorScanGroup.Name = "motorScanGroup";
            this.motorScanGroup.Padding = new System.Windows.Forms.Padding(5, 18, 5, 5);
            this.motorScanGroup.Size = new System.Drawing.Size(300, 274);
            this.motorScanGroup.TabIndex = 2;
            this.motorScanGroup.TabStop = false;
            this.motorScanGroup.Text = "当前参数组的拍照坐标";
            // 
            // motorScanTable
            // 
            this.motorScanTable.AutoSize = true;
            this.motorScanTable.ColumnCount = 2;
            this.motorScanTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.motorScanTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.motorScanTable.Controls.Add(this.motorEnabled, 0, 0);
            this.motorScanTable.Controls.Add(this.motorStartLabel, 0, 1);
            this.motorScanTable.Controls.Add(this.motorStart, 1, 1);
            this.motorScanTable.Controls.Add(this.motorEndLabel, 0, 2);
            this.motorScanTable.Controls.Add(this.motorEnd, 1, 2);
            this.motorScanTable.Controls.Add(this.motorStandbyLabel, 0, 3);
            this.motorScanTable.Controls.Add(this.motorStandby, 1, 3);
            this.motorScanTable.Controls.Add(this.motorSequence, 0, 4);
            this.motorScanTable.Controls.Add(this.motorShowProtocol, 0, 5);
            this.motorScanTable.Dock = System.Windows.Forms.DockStyle.Top;
            this.motorScanTable.Location = new System.Drawing.Point(5, 34);
            this.motorScanTable.Name = "motorScanTable";
            this.motorScanTable.RowCount = 6;
            this.motorScanTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorScanTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorScanTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorScanTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorScanTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorScanTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorScanTable.Size = new System.Drawing.Size(290, 243);
            this.motorScanTable.TabIndex = 0;
            // 
            // motorEnabled
            // 
            this.motorEnabled.AutoSize = true;
            this.motorScanTable.SetColumnSpan(this.motorEnabled, 2);
            this.motorEnabled.Location = new System.Drawing.Point(3, 3);
            this.motorEnabled.Name = "motorEnabled";
            this.motorEnabled.Size = new System.Drawing.Size(123, 21);
            this.motorEnabled.TabIndex = 0;
            this.motorEnabled.Text = "启用电机联动取像";
            this.toolTip.SetToolTip(this.motorEnabled, "起点到位后软触发拍照，终点到位且取像完成后后台返回0mm；图像处理和检测继续进行，下一轮电机动作等待返回结束。");
            this.motorEnabled.CheckedChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorStartLabel
            // 
            this.motorStartLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorStartLabel.AutoSize = true;
            this.motorStartLabel.Location = new System.Drawing.Point(3, 34);
            this.motorStartLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorStartLabel.Name = "motorStartLabel";
            this.motorStartLabel.Size = new System.Drawing.Size(82, 17);
            this.motorStartLabel.TabIndex = 1;
            this.motorStartLabel.Text = "拍照起始 mm";
            // 
            // motorStart
            // 
            this.motorStart.DecimalPlaces = 3;
            this.motorStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorStart.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.motorStart.Location = new System.Drawing.Point(159, 30);
            this.motorStart.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.motorStart.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.motorStart.Name = "motorStart";
            this.motorStart.Size = new System.Drawing.Size(128, 23);
            this.motorStart.TabIndex = 2;
            this.toolTip.SetToolTip(this.motorStart, "驱动器当前坐标系的绝对位置，单位mm，允许正负坐标；坐标绝对值不能超过行程。");
            this.motorStart.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorEndLabel
            // 
            this.motorEndLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorEndLabel.AutoSize = true;
            this.motorEndLabel.Location = new System.Drawing.Point(3, 63);
            this.motorEndLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorEndLabel.Name = "motorEndLabel";
            this.motorEndLabel.Size = new System.Drawing.Size(82, 17);
            this.motorEndLabel.TabIndex = 3;
            this.motorEndLabel.Text = "拍照结束 mm";
            // 
            // motorEnd
            // 
            this.motorEnd.DecimalPlaces = 3;
            this.motorEnd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorEnd.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.motorEnd.Location = new System.Drawing.Point(159, 59);
            this.motorEnd.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.motorEnd.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.motorEnd.Name = "motorEnd";
            this.motorEnd.Size = new System.Drawing.Size(128, 23);
            this.motorEnd.TabIndex = 4;
            this.toolTip.SetToolTip(this.motorEnd, "驱动器当前坐标系的绝对位置，单位mm，允许正负坐标；坐标绝对值不能超过行程。");
            this.motorEnd.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorStandbyLabel
            // 
            this.motorStandbyLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorStandbyLabel.AutoSize = true;
            this.motorStandbyLabel.Location = new System.Drawing.Point(3, 92);
            this.motorStandbyLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorStandbyLabel.Name = "motorStandbyLabel";
            this.motorStandbyLabel.Size = new System.Drawing.Size(82, 17);
            this.motorStandbyLabel.TabIndex = 5;
            this.motorStandbyLabel.Text = "拍照待命 mm";
            // 
            // motorStandby
            // 
            this.motorStandby.DecimalPlaces = 3;
            this.motorStandby.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorStandby.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.motorStandby.Location = new System.Drawing.Point(159, 88);
            this.motorStandby.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.motorStandby.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.motorStandby.Name = "motorStandby";
            this.motorStandby.Size = new System.Drawing.Size(128, 23);
            this.motorStandby.TabIndex = 6;
            this.toolTip.SetToolTip(this.motorStandby, "驱动器当前坐标系的绝对位置，单位mm，允许正负坐标；坐标绝对值不能超过行程。");
            this.motorStandby.ValueChanged += new System.EventHandler(this.MotorChanged);
            // 
            // motorSequence
            // 
            this.motorSequence.AutoSize = true;
            this.motorScanTable.SetColumnSpan(this.motorSequence, 2);
            this.motorSequence.Location = new System.Drawing.Point(5, 126);
            this.motorSequence.Margin = new System.Windows.Forms.Padding(5, 12, 5, 5);
            this.motorSequence.MaximumSize = new System.Drawing.Size(270, 0);
            this.motorSequence.Name = "motorSequence";
            this.motorSequence.Size = new System.Drawing.Size(193, 85);
            this.motorSequence.TabIndex = 7;
            this.motorSequence.Text = "起点到位 → 软触发拍照 →\r\n终点到位且取像完成 → 后台返回0mm\r\n返回与图像处理、检测同时进行。\r\n原点定位：移动到绝对坐标0mm。\r\n待命坐标供手动调试使用。";
            // 
            // motorShowProtocol
            // 
            this.motorShowProtocol.AutoSize = true;
            this.motorScanTable.SetColumnSpan(this.motorShowProtocol, 2);
            this.motorShowProtocol.Location = new System.Drawing.Point(3, 219);
            this.motorShowProtocol.Name = "motorShowProtocol";
            this.motorShowProtocol.Size = new System.Drawing.Size(219, 21);
            this.motorShowProtocol.TabIndex = 8;
            this.motorShowProtocol.Text = "界面显示通信报文（文件始终记录）";
            this.toolTip.SetToolTip(this.motorShowProtocol, "仅切换界面是否显示原始收发报文；文件始终记录完整报文、地址、耗时和错误。");
            this.motorShowProtocol.CheckedChanged += new System.EventHandler(this.ProtocolLogChanged);
            // 
            // motorDebugGroup
            // 
            this.motorDebugGroup.Controls.Add(this.motorDebugTable);
            this.motorDebugGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorDebugGroup.Location = new System.Drawing.Point(923, 5);
            this.motorDebugGroup.Name = "motorDebugGroup";
            this.motorDebugGroup.Padding = new System.Windows.Forms.Padding(5, 18, 5, 5);
            this.motorDebugGroup.Size = new System.Drawing.Size(302, 274);
            this.motorDebugGroup.TabIndex = 3;
            this.motorDebugGroup.TabStop = false;
            this.motorDebugGroup.Text = "手动调试与诊断";
            // 
            // motorDebugTable
            // 
            this.motorDebugTable.AutoSize = true;
            this.motorDebugTable.ColumnCount = 2;
            this.motorDebugTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.motorDebugTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.motorDebugTable.Controls.Add(this.motorPositionLabel, 0, 0);
            this.motorDebugTable.Controls.Add(this.motorPosition, 1, 0);
            this.motorDebugTable.Controls.Add(this.motorTargetLabel, 0, 1);
            this.motorDebugTable.Controls.Add(this.motorTarget, 1, 1);
            this.motorDebugTable.Controls.Add(this.motorButtons, 0, 2);
            this.motorDebugTable.Controls.Add(this.motorStage, 0, 3);
            this.motorDebugTable.Dock = System.Windows.Forms.DockStyle.Top;
            this.motorDebugTable.Location = new System.Drawing.Point(5, 34);
            this.motorDebugTable.Name = "motorDebugTable";
            this.motorDebugTable.RowCount = 4;
            this.motorDebugTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorDebugTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorDebugTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorDebugTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.motorDebugTable.Size = new System.Drawing.Size(292, 214);
            this.motorDebugTable.TabIndex = 0;
            // 
            // motorPositionLabel
            // 
            this.motorPositionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorPositionLabel.AutoSize = true;
            this.motorPositionLabel.Location = new System.Drawing.Point(3, 6);
            this.motorPositionLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorPositionLabel.Name = "motorPositionLabel";
            this.motorPositionLabel.Size = new System.Drawing.Size(82, 17);
            this.motorPositionLabel.TabIndex = 0;
            this.motorPositionLabel.Text = "当前位置 mm";
            // 
            // motorPosition
            // 
            this.motorPosition.AutoSize = true;
            this.motorPosition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorPosition.Location = new System.Drawing.Point(160, 0);
            this.motorPosition.Name = "motorPosition";
            this.motorPosition.Size = new System.Drawing.Size(129, 26);
            this.motorPosition.TabIndex = 1;
            this.motorPosition.Text = "未读取";
            // 
            // motorTargetLabel
            // 
            this.motorTargetLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.motorTargetLabel.AutoSize = true;
            this.motorTargetLabel.Location = new System.Drawing.Point(3, 33);
            this.motorTargetLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.motorTargetLabel.Name = "motorTargetLabel";
            this.motorTargetLabel.Size = new System.Drawing.Size(82, 17);
            this.motorTargetLabel.TabIndex = 2;
            this.motorTargetLabel.Text = "手动目标 mm";
            // 
            // motorTarget
            // 
            this.motorTarget.DecimalPlaces = 3;
            this.motorTarget.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorTarget.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.motorTarget.Location = new System.Drawing.Point(160, 29);
            this.motorTarget.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.motorTarget.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.motorTarget.Name = "motorTarget";
            this.motorTarget.Size = new System.Drawing.Size(129, 23);
            this.motorTarget.TabIndex = 3;
            this.toolTip.SetToolTip(this.motorTarget, "驱动器当前坐标系的绝对位置，单位mm，允许正负坐标；坐标绝对值不能超过行程。");
            // 
            // motorButtons
            // 
            this.motorButtons.AutoSize = true;
            this.motorDebugTable.SetColumnSpan(this.motorButtons, 2);
            this.motorButtons.Controls.Add(this.motorConnect);
            this.motorButtons.Controls.Add(this.motorRead);
            this.motorButtons.Controls.Add(this.motorMove);
            this.motorButtons.Controls.Add(this.motorToZero);
            this.motorButtons.Controls.Add(this.motorToStart);
            this.motorButtons.Controls.Add(this.motorToEnd);
            this.motorButtons.Controls.Add(this.motorToStandby);
            this.motorButtons.Controls.Add(this.motorCapture);
            this.motorButtons.Controls.Add(this.motorStop);
            this.motorButtons.Controls.Add(this.motorCopyDiagnostics);
            this.motorButtons.Controls.Add(this.motorOpenLog);
            this.motorButtons.Controls.Add(this.motorClearLog);
            this.motorButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motorButtons.Location = new System.Drawing.Point(3, 58);
            this.motorButtons.Name = "motorButtons";
            this.motorButtons.Size = new System.Drawing.Size(286, 136);
            this.motorButtons.TabIndex = 4;
            // 
            // motorConnect
            // 
            this.motorConnect.AutoSize = true;
            this.motorConnect.Location = new System.Drawing.Point(3, 3);
            this.motorConnect.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorConnect.Name = "motorConnect";
            this.motorConnect.Size = new System.Drawing.Size(78, 28);
            this.motorConnect.TabIndex = 0;
            this.motorConnect.Text = "连接电机";
            this.motorConnect.Click += new System.EventHandler(this.MotorConnectClick);
            // 
            // motorRead
            // 
            this.motorRead.AutoSize = true;
            this.motorRead.Location = new System.Drawing.Point(87, 3);
            this.motorRead.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorRead.Name = "motorRead";
            this.motorRead.Size = new System.Drawing.Size(78, 28);
            this.motorRead.TabIndex = 1;
            this.motorRead.Text = "读取状态";
            this.toolTip.SetToolTip(this.motorRead, "只读取位置、当前报警、历史报警、输入状态和机械换算参数；不发送移动或报警复位指令。");
            this.motorRead.Click += new System.EventHandler(this.MotorReadClick);
            // 
            // motorMove
            // 
            this.motorMove.AutoSize = true;
            this.motorMove.Location = new System.Drawing.Point(171, 3);
            this.motorMove.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorMove.Name = "motorMove";
            this.motorMove.Size = new System.Drawing.Size(78, 28);
            this.motorMove.TabIndex = 2;
            this.motorMove.Text = "移动到";
            this.toolTip.SetToolTip(this.motorMove, "直接移动到指定绝对坐标，保留报警、就绪、到位及超时检查。");
            this.motorMove.Click += new System.EventHandler(this.MotorMoveClick);
            // 
            // motorToZero
            // 
            this.motorToZero.AutoSize = true;
            this.motorToZero.Location = new System.Drawing.Point(3, 37);
            this.motorToZero.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorToZero.Name = "motorToZero";
            this.motorToZero.Size = new System.Drawing.Size(78, 28);
            this.motorToZero.TabIndex = 3;
            this.motorToZero.Text = "原点定位";
            this.toolTip.SetToolTip(this.motorToZero, "按回程速度移动到驱动器坐标系的绝对坐标0mm，等同于“移动到0”；保留当前坐标系。");
            this.motorToZero.Click += new System.EventHandler(this.MotorToZeroClick);
            // 
            // motorToStart
            // 
            this.motorToStart.AutoSize = true;
            this.motorToStart.Location = new System.Drawing.Point(87, 37);
            this.motorToStart.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorToStart.Name = "motorToStart";
            this.motorToStart.Size = new System.Drawing.Size(78, 28);
            this.motorToStart.TabIndex = 4;
            this.motorToStart.Text = "移到起点";
            this.toolTip.SetToolTip(this.motorToStart, "直接移动到指定绝对坐标，保留报警、就绪、到位及超时检查。");
            this.motorToStart.Click += new System.EventHandler(this.MotorToStartClick);
            // 
            // motorToEnd
            // 
            this.motorToEnd.AutoSize = true;
            this.motorToEnd.Location = new System.Drawing.Point(171, 37);
            this.motorToEnd.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorToEnd.Name = "motorToEnd";
            this.motorToEnd.Size = new System.Drawing.Size(78, 28);
            this.motorToEnd.TabIndex = 5;
            this.motorToEnd.Text = "移到终点";
            this.toolTip.SetToolTip(this.motorToEnd, "直接移动到指定绝对坐标，保留报警、就绪、到位及超时检查。");
            this.motorToEnd.Click += new System.EventHandler(this.MotorToEndClick);
            // 
            // motorToStandby
            // 
            this.motorToStandby.AutoSize = true;
            this.motorToStandby.Location = new System.Drawing.Point(3, 71);
            this.motorToStandby.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorToStandby.Name = "motorToStandby";
            this.motorToStandby.Size = new System.Drawing.Size(78, 28);
            this.motorToStandby.TabIndex = 6;
            this.motorToStandby.Text = "移到待命";
            this.toolTip.SetToolTip(this.motorToStandby, "直接移动到指定绝对坐标，保留报警、就绪、到位及超时检查。");
            this.motorToStandby.Click += new System.EventHandler(this.MotorToStandbyClick);
            // 
            // motorCapture
            // 
            this.motorCapture.AutoSize = true;
            this.motorCapture.Location = new System.Drawing.Point(87, 71);
            this.motorCapture.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorCapture.Name = "motorCapture";
            this.motorCapture.Size = new System.Drawing.Size(78, 28);
            this.motorCapture.TabIndex = 7;
            this.motorCapture.Text = "联动试拍";
            this.motorCapture.Click += new System.EventHandler(this.MotorCaptureClick);
            // 
            // motorStop
            // 
            this.motorStop.AutoSize = true;
            this.motorStop.ForeColor = System.Drawing.Color.Firebrick;
            this.motorStop.Location = new System.Drawing.Point(171, 71);
            this.motorStop.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorStop.Name = "motorStop";
            this.motorStop.Size = new System.Drawing.Size(78, 28);
            this.motorStop.TabIndex = 8;
            this.motorStop.Text = "停止";
            this.motorStop.Click += new System.EventHandler(this.StopClick);
            // 
            // motorCopyDiagnostics
            // 
            this.motorCopyDiagnostics.AutoSize = true;
            this.motorCopyDiagnostics.Location = new System.Drawing.Point(3, 105);
            this.motorCopyDiagnostics.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorCopyDiagnostics.Name = "motorCopyDiagnostics";
            this.motorCopyDiagnostics.Size = new System.Drawing.Size(78, 28);
            this.motorCopyDiagnostics.TabIndex = 9;
            this.motorCopyDiagnostics.Text = "复制诊断";
            this.toolTip.SetToolTip(this.motorCopyDiagnostics, "复制界面编辑值、运行值、信号来源、只读状态、日志路径和最近界面日志。");
            this.motorCopyDiagnostics.Click += new System.EventHandler(this.CopyMotorDiagnosticClick);
            // 
            // motorOpenLog
            // 
            this.motorOpenLog.AutoSize = true;
            this.motorOpenLog.Location = new System.Drawing.Point(87, 105);
            this.motorOpenLog.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorOpenLog.Name = "motorOpenLog";
            this.motorOpenLog.Size = new System.Drawing.Size(78, 28);
            this.motorOpenLog.TabIndex = 10;
            this.motorOpenLog.Text = "日志目录";
            this.toolTip.SetToolTip(this.motorOpenLog, "打开完整诊断日志目录，每个文件5MB，保留10个轮转备份。");
            this.motorOpenLog.Click += new System.EventHandler(this.OpenMotorLogClick);
            // 
            // motorClearLog
            // 
            this.motorClearLog.AutoSize = true;
            this.motorClearLog.Location = new System.Drawing.Point(171, 105);
            this.motorClearLog.MinimumSize = new System.Drawing.Size(78, 28);
            this.motorClearLog.Name = "motorClearLog";
            this.motorClearLog.Size = new System.Drawing.Size(78, 28);
            this.motorClearLog.TabIndex = 11;
            this.motorClearLog.Text = "清空显示";
            this.toolTip.SetToolTip(this.motorClearLog, "仅清空界面显示，不删除文件日志。");
            this.motorClearLog.Click += new System.EventHandler(this.ClearMotorLogClick);
            // 
            // motorStage
            // 
            this.motorStage.AutoSize = true;
            this.motorDebugTable.SetColumnSpan(this.motorStage, 2);
            this.motorStage.Location = new System.Drawing.Point(3, 197);
            this.motorStage.MaximumSize = new System.Drawing.Size(270, 48);
            this.motorStage.Name = "motorStage";
            this.motorStage.Size = new System.Drawing.Size(68, 17);
            this.motorStage.TabIndex = 5;
            this.motorStage.Text = "电机未连接";
            // 
            // motorHelp
            // 
            this.motorHelp.AutoSize = true;
            this.motorColumns.SetColumnSpan(this.motorHelp, 4);
            this.motorHelp.Dock = System.Windows.Forms.DockStyle.Top;
            this.motorHelp.Location = new System.Drawing.Point(5, 282);
            this.motorHelp.MaximumSize = new System.Drawing.Size(1200, 0);
            this.motorHelp.Name = "motorHelp";
            this.motorHelp.Padding = new System.Windows.Forms.Padding(6);
            this.motorHelp.Size = new System.Drawing.Size(1200, 29);
            this.motorHelp.TabIndex = 4;
            this.motorHelp.Text = "α7E VV / RS-485 Modbus RTU：使用现有驱动器坐标系直接做绝对定位，原点定位就是移动到0mm。连接日志显示实际 START、定位取消、INP" +
    "、RDY 分配；每转脉冲数须与电子齿轮的单位量一致。";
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
            this.actions.Location = new System.Drawing.Point(11, 449);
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
            this.toolTip.SetToolTip(this.buttonStart, "按当前帧触发方式开始一次采集：顺序启动即生成、IO 等待外部脉冲、软触发发送命令。接收一帧后停止。");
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
            this.toolTip.SetToolTip(this.buttonImmediate, "本次临时按软触发开始采图，跳过已选择的 IO 等待或顺序方式。不会改写保存的帧触发选择；编码器采样仍需要运动。");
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
            this.toolTip.SetToolTip(this.buttonStop, "取消当前等待和采集，停止已连接的 A/B 相机。本次未完整接收的图像不作为检测结果。");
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
            this.toolTip.SetToolTip(this.calibration, "使用 A/B 完整高度数据进行双相机标定。尚未标定可查看原图；标定后才能输出拼接图用于检测。");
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
            this.toolTip.SetToolTip(this.cameraSelection, "选择当前要保存或 3D 查看的是相机 A 还是 B；在拼接页中使用拼接结果。");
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
            this.toolTip.SetToolTip(this.displayMode, "高度彩色、灰度为预览效果；16 位高度保留检测用灰度刻度；灰度强度为表面反光数据。\r\n预览方式不改变默认保存的检测高度图。");
            this.displayMode.SelectedIndexChanged += new System.EventHandler(this.PreviewChanged);
            // 
            // buttonSaveImage
            // 
            this.buttonSaveImage.Location = new System.Drawing.Point(618, 3);
            this.buttonSaveImage.Name = "buttonSaveImage";
            this.buttonSaveImage.Size = new System.Drawing.Size(110, 30);
            this.buttonSaveImage.TabIndex = 6;
            this.buttonSaveImage.Text = "保存当前图像";
            this.toolTip.SetToolTip(this.buttonSaveImage, "默认保存单通道 16 位高度 PNG（0～65535），用于原算法。预览图仅供显示。\r\nintZip 保留原始整数高度；PLY / PCD 点云使用实际毫米坐标。" +
        "");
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
            this.toolTip.SetToolTip(this.buttonShow3D, "以实际毫米坐标查看当前 A/B 或拼接高度数据。3D 中显示的尺寸与检测 PNG 的整数灰度分别表达同一份高度。");
            this.buttonShow3D.UseVisualStyleBackColor = true;
            this.buttonShow3D.Click += new System.EventHandler(this.Show3DClick);
            // 
            // previews
            // 
            this.previews.Controls.Add(this.pageCameras);
            this.previews.Controls.Add(this.pageMerged);
            this.previews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previews.Location = new System.Drawing.Point(11, 491);
            this.previews.Name = "previews";
            this.previews.SelectedIndex = 0;
            this.previews.Size = new System.Drawing.Size(1238, 182);
            this.previews.TabIndex = 3;
            this.previews.SelectedIndexChanged += new System.EventHandler(this.PreviewChanged);
            // 
            // pageCameras
            // 
            this.pageCameras.Controls.Add(this.previewLayout);
            this.pageCameras.Location = new System.Drawing.Point(4, 26);
            this.pageCameras.Name = "pageCameras";
            this.pageCameras.Size = new System.Drawing.Size(1230, 152);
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
            this.previewLayout.Size = new System.Drawing.Size(1230, 152);
            this.previewLayout.TabIndex = 0;
            // 
            // groupPreviewA
            // 
            this.groupPreviewA.Controls.Add(this.windowA);
            this.groupPreviewA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupPreviewA.Location = new System.Drawing.Point(3, 3);
            this.groupPreviewA.Name = "groupPreviewA";
            this.groupPreviewA.Size = new System.Drawing.Size(609, 146);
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
            this.windowA.Size = new System.Drawing.Size(603, 124);
            this.windowA.TabIndex = 0;
            this.windowA.WindowSize = new System.Drawing.Size(603, 124);
            // 
            // groupPreviewB
            // 
            this.groupPreviewB.Controls.Add(this.windowB);
            this.groupPreviewB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupPreviewB.Location = new System.Drawing.Point(618, 3);
            this.groupPreviewB.Name = "groupPreviewB";
            this.groupPreviewB.Size = new System.Drawing.Size(609, 146);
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
            this.windowB.Size = new System.Drawing.Size(603, 124);
            this.windowB.TabIndex = 0;
            this.windowB.WindowSize = new System.Drawing.Size(603, 124);
            // 
            // pageMerged
            // 
            this.pageMerged.Controls.Add(this.windowMerged);
            this.pageMerged.Location = new System.Drawing.Point(4, 26);
            this.pageMerged.Name = "pageMerged";
            this.pageMerged.Size = new System.Drawing.Size(1230, 152);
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
            this.windowMerged.Size = new System.Drawing.Size(1230, 152);
            this.windowMerged.TabIndex = 0;
            this.windowMerged.WindowSize = new System.Drawing.Size(1230, 152);
            // 
            // log
            // 
            this.log.Dock = System.Windows.Forms.DockStyle.Fill;
            this.log.Location = new System.Drawing.Point(11, 679);
            this.log.Multiline = true;
            this.log.Name = "log";
            this.log.ReadOnly = true;
            this.log.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.log.Size = new System.Drawing.Size(1238, 142);
            this.log.TabIndex = 4;
            // 
            // status
            // 
            this.status.AutoEllipsis = true;
            this.status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status.Location = new System.Drawing.Point(11, 824);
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
            // toolTip
            // 
            this.toolTip.AutoPopDelay = 20000;
            this.toolTip.InitialDelay = 450;
            this.toolTip.IsBalloon = true;
            this.toolTip.ReshowDelay = 100;
            this.toolTip.ShowAlways = true;
            this.toolTip.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.toolTip.ToolTipTitle = "LMI 参数说明";
            // 
            // LmiFormCamSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1260, 858);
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
            this.settingsTabs.ResumeLayout(false);
            this.cameraSettingsPage.ResumeLayout(false);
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
            this.groupRoi.ResumeLayout(false);
            this.groupRoi.PerformLayout();
            this.roiTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.roiWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiHeight)).EndInit();
            this.roiXValue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.roiAX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiBX)).EndInit();
            this.roiZValue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.roiAZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roiBZ)).EndInit();
            this.groupHeightMapping.ResumeLayout(false);
            this.groupHeightMapping.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.heightCenter)).EndInit();
            this.motorPage.ResumeLayout(false);
            this.motorPage.PerformLayout();
            this.motorColumns.ResumeLayout(false);
            this.motorColumns.PerformLayout();
            this.motorCommunicationGroup.ResumeLayout(false);
            this.motorCommunicationGroup.PerformLayout();
            this.motorCommunicationTable.ResumeLayout(false);
            this.motorCommunicationTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.motorStation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorCommunicationTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorMoveTimeout)).EndInit();
            this.motorMechanicsGroup.ResumeLayout(false);
            this.motorMechanicsGroup.PerformLayout();
            this.motorMechanicsTable.ResumeLayout(false);
            this.motorMechanicsTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.motorPulses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorLead)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorTravel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorReturnSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorRunSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorTolerance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorAcceleration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorDeceleration)).EndInit();
            this.motorScanGroup.ResumeLayout(false);
            this.motorScanGroup.PerformLayout();
            this.motorScanTable.ResumeLayout(false);
            this.motorScanTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.motorStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorEnd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.motorStandby)).EndInit();
            this.motorDebugGroup.ResumeLayout(false);
            this.motorDebugGroup.PerformLayout();
            this.motorDebugTable.ResumeLayout(false);
            this.motorDebugTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.motorTarget)).EndInit();
            this.motorButtons.ResumeLayout(false);
            this.motorButtons.PerformLayout();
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
        private System.Windows.Forms.Label labelEncoderBehavior;
        private System.Windows.Forms.ComboBox encoderBehavior;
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
        private System.Windows.Forms.TabControl settingsTabs;
        private System.Windows.Forms.TabPage cameraSettingsPage;
        private System.Windows.Forms.TabPage motorPage;
        private System.Windows.Forms.TableLayoutPanel motorColumns;
        private System.Windows.Forms.GroupBox motorCommunicationGroup;
        private System.Windows.Forms.TableLayoutPanel motorCommunicationTable;
        private System.Windows.Forms.Label motorPortLabel;
        private System.Windows.Forms.TextBox motorPort;
        private System.Windows.Forms.Label motorBaudLabel;
        private System.Windows.Forms.ComboBox motorBaud;
        private System.Windows.Forms.Label motorDataBitsLabel;
        private System.Windows.Forms.ComboBox motorDataBits;
        private System.Windows.Forms.Label motorParityLabel;
        private System.Windows.Forms.ComboBox motorParity;
        private System.Windows.Forms.Label motorStopBitsLabel;
        private System.Windows.Forms.ComboBox motorStopBits;
        private System.Windows.Forms.Label motorStationLabel;
        private System.Windows.Forms.NumericUpDown motorStation;
        private System.Windows.Forms.Label motorCommunicationTimeoutLabel;
        private System.Windows.Forms.NumericUpDown motorCommunicationTimeout;
        private System.Windows.Forms.Label motorMoveTimeoutLabel;
        private System.Windows.Forms.NumericUpDown motorMoveTimeout;
        private System.Windows.Forms.GroupBox motorMechanicsGroup;
        private System.Windows.Forms.TableLayoutPanel motorMechanicsTable;
        private System.Windows.Forms.Label motorPulsesLabel;
        private System.Windows.Forms.NumericUpDown motorPulses;
        private System.Windows.Forms.Label motorLeadLabel;
        private System.Windows.Forms.NumericUpDown motorLead;
        private System.Windows.Forms.Label motorTravelLabel;
        private System.Windows.Forms.NumericUpDown motorTravel;
        private System.Windows.Forms.Label motorReturnSpeedLabel;
        private System.Windows.Forms.NumericUpDown motorReturnSpeed;
        private System.Windows.Forms.Label motorRunSpeedLabel;
        private System.Windows.Forms.NumericUpDown motorRunSpeed;
        private System.Windows.Forms.Label motorToleranceLabel;
        private System.Windows.Forms.NumericUpDown motorTolerance;
        private System.Windows.Forms.Label motorAccelerationLabel;
        private System.Windows.Forms.NumericUpDown motorAcceleration;
        private System.Windows.Forms.Label motorDecelerationLabel;
        private System.Windows.Forms.NumericUpDown motorDeceleration;
        private System.Windows.Forms.GroupBox motorScanGroup;
        private System.Windows.Forms.TableLayoutPanel motorScanTable;
        private System.Windows.Forms.CheckBox motorEnabled;
        private System.Windows.Forms.Label motorStartLabel;
        private System.Windows.Forms.NumericUpDown motorStart;
        private System.Windows.Forms.Label motorEndLabel;
        private System.Windows.Forms.NumericUpDown motorEnd;
        private System.Windows.Forms.Label motorStandbyLabel;
        private System.Windows.Forms.NumericUpDown motorStandby;
        private System.Windows.Forms.Label motorSequence;
        private System.Windows.Forms.CheckBox motorShowProtocol;
        private System.Windows.Forms.GroupBox motorDebugGroup;
        private System.Windows.Forms.TableLayoutPanel motorDebugTable;
        private System.Windows.Forms.Label motorPositionLabel;
        private System.Windows.Forms.Label motorPosition;
        private System.Windows.Forms.Label motorTargetLabel;
        private System.Windows.Forms.NumericUpDown motorTarget;
        private System.Windows.Forms.FlowLayoutPanel motorButtons;
        private System.Windows.Forms.Button motorConnect;
        private System.Windows.Forms.Button motorRead;
        private System.Windows.Forms.Button motorMove;
        private System.Windows.Forms.Button motorToZero;
        private System.Windows.Forms.Button motorToStart;
        private System.Windows.Forms.Button motorToEnd;
        private System.Windows.Forms.Button motorToStandby;
        private System.Windows.Forms.Button motorCapture;
        private System.Windows.Forms.Button motorStop;
        private System.Windows.Forms.Button motorCopyDiagnostics;
        private System.Windows.Forms.Button motorOpenLog;
        private System.Windows.Forms.Button motorClearLog;
        private System.Windows.Forms.Label motorStage;
        private System.Windows.Forms.Label motorHelp;
    }
}

