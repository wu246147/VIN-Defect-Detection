namespace BaslerCamera
{
    partial class FormBaslerCam
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBaslerCam));
            this.btn_FindCam = new System.Windows.Forms.Button();
            this.btn_OpenCam = new System.Windows.Forms.Button();
            this.comboBox_CamID = new System.Windows.Forms.ComboBox();
            this.btn_OneShot = new System.Windows.Forms.Button();
            this.btn_KeepShot = new System.Windows.Forms.Button();
            this.btn_Stop = new System.Windows.Forms.Button();
            this.btn_CloseCam = new System.Windows.Forms.Button();
            this.btn_SetCamExposure = new System.Windows.Forms.Button();
            this.numericUpDown_time = new System.Windows.Forms.NumericUpDown();
            this.btn_GetCamExposure = new System.Windows.Forms.Button();
            this.numericUpDown_SizeWidth = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_SizeHeight = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_SetSize = new System.Windows.Forms.Button();
            this.btn_SaveNowImage = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btn_GetSize = new System.Windows.Forms.Button();
            this.numericUpDown_offsetX = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_offsetY = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.button_SetOffset = new System.Windows.Forms.Button();
            this.button_GetOffset = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button_ShowRegion = new System.Windows.Forms.Button();
            this.btn_OneShotByGray = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.numericUpDown_right = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_down = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_top = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_left = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_grayMin = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_grayMax = new System.Windows.Forms.NumericUpDown();
            this.buttonSaveSet = new System.Windows.Forms.Button();
            this.panelWindow = new System.Windows.Forms.Panel();
            this.comboBox_ImageFormat = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.checkBoxEnable = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_time)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_SizeWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_SizeHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_offsetX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_offsetY)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_right)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_down)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_top)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_left)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_grayMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_grayMax)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_FindCam
            // 
            this.btn_FindCam.Location = new System.Drawing.Point(882, 36);
            this.btn_FindCam.Name = "btn_FindCam";
            this.btn_FindCam.Size = new System.Drawing.Size(75, 23);
            this.btn_FindCam.TabIndex = 1;
            this.btn_FindCam.Text = "扫描相机";
            this.btn_FindCam.UseVisualStyleBackColor = true;
            this.btn_FindCam.Click += new System.EventHandler(this.btn_FindCam_Click);
            // 
            // btn_OpenCam
            // 
            this.btn_OpenCam.Location = new System.Drawing.Point(800, 65);
            this.btn_OpenCam.Name = "btn_OpenCam";
            this.btn_OpenCam.Size = new System.Drawing.Size(75, 23);
            this.btn_OpenCam.TabIndex = 3;
            this.btn_OpenCam.Text = "打开相机";
            this.btn_OpenCam.UseVisualStyleBackColor = true;
            this.btn_OpenCam.Click += new System.EventHandler(this.btn_OpenCam_Click);
            // 
            // comboBox_CamID
            // 
            this.comboBox_CamID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_CamID.FormattingEnabled = true;
            this.comboBox_CamID.Location = new System.Drawing.Point(800, 37);
            this.comboBox_CamID.Name = "comboBox_CamID";
            this.comboBox_CamID.Size = new System.Drawing.Size(73, 20);
            this.comboBox_CamID.TabIndex = 4;
            this.comboBox_CamID.TextChanged += new System.EventHandler(this.comboBox_CamID_TextChanged);
            // 
            // btn_OneShot
            // 
            this.btn_OneShot.Location = new System.Drawing.Point(800, 95);
            this.btn_OneShot.Name = "btn_OneShot";
            this.btn_OneShot.Size = new System.Drawing.Size(75, 23);
            this.btn_OneShot.TabIndex = 5;
            this.btn_OneShot.Text = "单帧采集";
            this.btn_OneShot.UseVisualStyleBackColor = true;
            this.btn_OneShot.Click += new System.EventHandler(this.btn_OneShot_Click);
            // 
            // btn_KeepShot
            // 
            this.btn_KeepShot.Location = new System.Drawing.Point(882, 95);
            this.btn_KeepShot.Name = "btn_KeepShot";
            this.btn_KeepShot.Size = new System.Drawing.Size(75, 23);
            this.btn_KeepShot.TabIndex = 6;
            this.btn_KeepShot.Text = "连续采集";
            this.btn_KeepShot.UseVisualStyleBackColor = true;
            this.btn_KeepShot.Click += new System.EventHandler(this.btn_KeepShot_Click);
            // 
            // btn_Stop
            // 
            this.btn_Stop.Location = new System.Drawing.Point(882, 124);
            this.btn_Stop.Name = "btn_Stop";
            this.btn_Stop.Size = new System.Drawing.Size(75, 23);
            this.btn_Stop.TabIndex = 7;
            this.btn_Stop.Text = "停止";
            this.btn_Stop.UseVisualStyleBackColor = true;
            this.btn_Stop.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // btn_CloseCam
            // 
            this.btn_CloseCam.Location = new System.Drawing.Point(882, 65);
            this.btn_CloseCam.Name = "btn_CloseCam";
            this.btn_CloseCam.Size = new System.Drawing.Size(75, 23);
            this.btn_CloseCam.TabIndex = 8;
            this.btn_CloseCam.Text = "关闭相机";
            this.btn_CloseCam.UseVisualStyleBackColor = true;
            this.btn_CloseCam.Click += new System.EventHandler(this.btn_CloseCam_Click);
            // 
            // btn_SetCamExposure
            // 
            this.btn_SetCamExposure.Location = new System.Drawing.Point(882, 179);
            this.btn_SetCamExposure.Name = "btn_SetCamExposure";
            this.btn_SetCamExposure.Size = new System.Drawing.Size(75, 21);
            this.btn_SetCamExposure.TabIndex = 9;
            this.btn_SetCamExposure.Text = "设置曝光";
            this.btn_SetCamExposure.UseVisualStyleBackColor = true;
            this.btn_SetCamExposure.Click += new System.EventHandler(this.btn_SetCamExposure_Click);
            // 
            // numericUpDown_time
            // 
            this.numericUpDown_time.Increment = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDown_time.Location = new System.Drawing.Point(800, 153);
            this.numericUpDown_time.Maximum = new decimal(new int[] {
            1600000,
            0,
            0,
            0});
            this.numericUpDown_time.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDown_time.Name = "numericUpDown_time";
            this.numericUpDown_time.Size = new System.Drawing.Size(75, 21);
            this.numericUpDown_time.TabIndex = 10;
            this.numericUpDown_time.Value = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            // 
            // btn_GetCamExposure
            // 
            this.btn_GetCamExposure.Location = new System.Drawing.Point(800, 179);
            this.btn_GetCamExposure.Name = "btn_GetCamExposure";
            this.btn_GetCamExposure.Size = new System.Drawing.Size(75, 23);
            this.btn_GetCamExposure.TabIndex = 11;
            this.btn_GetCamExposure.Text = "获取曝光";
            this.btn_GetCamExposure.UseVisualStyleBackColor = true;
            this.btn_GetCamExposure.Click += new System.EventHandler(this.btn_GetCamExposure_Click);
            // 
            // numericUpDown_SizeWidth
            // 
            this.numericUpDown_SizeWidth.Location = new System.Drawing.Point(800, 215);
            this.numericUpDown_SizeWidth.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDown_SizeWidth.Name = "numericUpDown_SizeWidth";
            this.numericUpDown_SizeWidth.Size = new System.Drawing.Size(66, 21);
            this.numericUpDown_SizeWidth.TabIndex = 12;
            this.numericUpDown_SizeWidth.Value = new decimal(new int[] {
            640,
            0,
            0,
            0});
            // 
            // numericUpDown_SizeHeight
            // 
            this.numericUpDown_SizeHeight.Location = new System.Drawing.Point(891, 215);
            this.numericUpDown_SizeHeight.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDown_SizeHeight.Name = "numericUpDown_SizeHeight";
            this.numericUpDown_SizeHeight.Size = new System.Drawing.Size(66, 21);
            this.numericUpDown_SizeHeight.TabIndex = 13;
            this.numericUpDown_SizeHeight.Value = new decimal(new int[] {
            480,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(873, 217);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(11, 12);
            this.label1.TabIndex = 14;
            this.label1.Text = "*";
            // 
            // btn_SetSize
            // 
            this.btn_SetSize.Location = new System.Drawing.Point(882, 242);
            this.btn_SetSize.Name = "btn_SetSize";
            this.btn_SetSize.Size = new System.Drawing.Size(75, 23);
            this.btn_SetSize.TabIndex = 15;
            this.btn_SetSize.Text = "设置尺寸";
            this.btn_SetSize.UseVisualStyleBackColor = true;
            this.btn_SetSize.Click += new System.EventHandler(this.btn_SetSize_Click);
            // 
            // btn_SaveNowImage
            // 
            this.btn_SaveNowImage.Location = new System.Drawing.Point(834, 614);
            this.btn_SaveNowImage.Name = "btn_SaveNowImage";
            this.btn_SaveNowImage.Size = new System.Drawing.Size(96, 35);
            this.btn_SaveNowImage.TabIndex = 20;
            this.btn_SaveNowImage.Text = "保存当前图片";
            this.btn_SaveNowImage.UseVisualStyleBackColor = true;
            this.btn_SaveNowImage.Click += new System.EventHandler(this.btn_SaveNowImage_Click);
            // 
            // listView1
            // 
            this.listView1.BackColor = System.Drawing.Color.DarkGray;
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 522);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(761, 127);
            this.listView1.Sorting = System.Windows.Forms.SortOrder.Descending;
            this.listView1.TabIndex = 22;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "时间";
            this.columnHeader1.Width = 140;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "事件";
            this.columnHeader2.Width = 600;
            // 
            // btn_GetSize
            // 
            this.btn_GetSize.Location = new System.Drawing.Point(800, 242);
            this.btn_GetSize.Name = "btn_GetSize";
            this.btn_GetSize.Size = new System.Drawing.Size(75, 23);
            this.btn_GetSize.TabIndex = 24;
            this.btn_GetSize.Text = "获取尺寸";
            this.btn_GetSize.UseVisualStyleBackColor = true;
            this.btn_GetSize.Click += new System.EventHandler(this.btn_GetSize_Click);
            // 
            // numericUpDown_offsetX
            // 
            this.numericUpDown_offsetX.Location = new System.Drawing.Point(800, 271);
            this.numericUpDown_offsetX.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDown_offsetX.Name = "numericUpDown_offsetX";
            this.numericUpDown_offsetX.Size = new System.Drawing.Size(66, 21);
            this.numericUpDown_offsetX.TabIndex = 12;
            // 
            // numericUpDown_offsetY
            // 
            this.numericUpDown_offsetY.Location = new System.Drawing.Point(891, 271);
            this.numericUpDown_offsetY.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDown_offsetY.Name = "numericUpDown_offsetY";
            this.numericUpDown_offsetY.Size = new System.Drawing.Size(66, 21);
            this.numericUpDown_offsetY.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(873, 273);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(11, 12);
            this.label2.TabIndex = 14;
            this.label2.Text = "*";
            // 
            // button_SetOffset
            // 
            this.button_SetOffset.Location = new System.Drawing.Point(882, 298);
            this.button_SetOffset.Name = "button_SetOffset";
            this.button_SetOffset.Size = new System.Drawing.Size(75, 23);
            this.button_SetOffset.TabIndex = 15;
            this.button_SetOffset.Text = "设置偏移";
            this.button_SetOffset.UseVisualStyleBackColor = true;
            this.button_SetOffset.Click += new System.EventHandler(this.button_SetOffset_Click);
            // 
            // button_GetOffset
            // 
            this.button_GetOffset.Location = new System.Drawing.Point(800, 298);
            this.button_GetOffset.Name = "button_GetOffset";
            this.button_GetOffset.Size = new System.Drawing.Size(75, 23);
            this.button_GetOffset.TabIndex = 24;
            this.button_GetOffset.Text = "获取偏移";
            this.button_GetOffset.UseVisualStyleBackColor = true;
            this.button_GetOffset.Click += new System.EventHandler(this.button_GetOffset_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.button_ShowRegion);
            this.groupBox2.Controls.Add(this.btn_OneShotByGray);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.numericUpDown_right);
            this.groupBox2.Controls.Add(this.numericUpDown_down);
            this.groupBox2.Controls.Add(this.numericUpDown_top);
            this.groupBox2.Controls.Add(this.numericUpDown_left);
            this.groupBox2.Controls.Add(this.numericUpDown_grayMin);
            this.groupBox2.Controls.Add(this.numericUpDown_grayMax);
            this.groupBox2.Location = new System.Drawing.Point(792, 339);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(180, 181);
            this.groupBox2.TabIndex = 25;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "自动曝光";
            // 
            // button_ShowRegion
            // 
            this.button_ShowRegion.Location = new System.Drawing.Point(6, 146);
            this.button_ShowRegion.Name = "button_ShowRegion";
            this.button_ShowRegion.Size = new System.Drawing.Size(75, 23);
            this.button_ShowRegion.TabIndex = 15;
            this.button_ShowRegion.Text = "显示区域";
            this.button_ShowRegion.UseVisualStyleBackColor = true;
            this.button_ShowRegion.Click += new System.EventHandler(this.button_ShowRegion_Click);
            // 
            // btn_OneShotByGray
            // 
            this.btn_OneShotByGray.Location = new System.Drawing.Point(98, 146);
            this.btn_OneShotByGray.Name = "btn_OneShotByGray";
            this.btn_OneShotByGray.Size = new System.Drawing.Size(75, 23);
            this.btn_OneShotByGray.TabIndex = 14;
            this.btn_OneShotByGray.Text = "采集";
            this.btn_OneShotByGray.UseVisualStyleBackColor = true;
            this.btn_OneShotByGray.Click += new System.EventHandler(this.button_OneShotByGray_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(98, 95);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 12);
            this.label7.TabIndex = 13;
            this.label7.Text = "灰度上限";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(4, 63);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 12);
            this.label8.TabIndex = 13;
            this.label8.Text = "竖向范围";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(4, 32);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 12);
            this.label9.TabIndex = 13;
            this.label9.Text = "横向范围";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(4, 95);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(53, 12);
            this.label10.TabIndex = 13;
            this.label10.Text = "灰度下限";
            // 
            // numericUpDown_right
            // 
            this.numericUpDown_right.DecimalPlaces = 3;
            this.numericUpDown_right.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDown_right.Location = new System.Drawing.Point(121, 30);
            this.numericUpDown_right.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_right.Name = "numericUpDown_right";
            this.numericUpDown_right.Size = new System.Drawing.Size(52, 21);
            this.numericUpDown_right.TabIndex = 12;
            this.numericUpDown_right.Value = new decimal(new int[] {
            75,
            0,
            0,
            131072});
            // 
            // numericUpDown_down
            // 
            this.numericUpDown_down.DecimalPlaces = 3;
            this.numericUpDown_down.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDown_down.Location = new System.Drawing.Point(121, 61);
            this.numericUpDown_down.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_down.Name = "numericUpDown_down";
            this.numericUpDown_down.Size = new System.Drawing.Size(52, 21);
            this.numericUpDown_down.TabIndex = 12;
            this.numericUpDown_down.Value = new decimal(new int[] {
            75,
            0,
            0,
            131072});
            // 
            // numericUpDown_top
            // 
            this.numericUpDown_top.DecimalPlaces = 3;
            this.numericUpDown_top.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDown_top.Location = new System.Drawing.Point(63, 61);
            this.numericUpDown_top.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_top.Name = "numericUpDown_top";
            this.numericUpDown_top.Size = new System.Drawing.Size(52, 21);
            this.numericUpDown_top.TabIndex = 12;
            this.numericUpDown_top.Value = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            // 
            // numericUpDown_left
            // 
            this.numericUpDown_left.DecimalPlaces = 3;
            this.numericUpDown_left.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDown_left.Location = new System.Drawing.Point(63, 30);
            this.numericUpDown_left.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_left.Name = "numericUpDown_left";
            this.numericUpDown_left.Size = new System.Drawing.Size(52, 21);
            this.numericUpDown_left.TabIndex = 12;
            this.numericUpDown_left.Value = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            // 
            // numericUpDown_grayMin
            // 
            this.numericUpDown_grayMin.Location = new System.Drawing.Point(6, 110);
            this.numericUpDown_grayMin.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_grayMin.Name = "numericUpDown_grayMin";
            this.numericUpDown_grayMin.Size = new System.Drawing.Size(73, 21);
            this.numericUpDown_grayMin.TabIndex = 12;
            this.numericUpDown_grayMin.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // numericUpDown_grayMax
            // 
            this.numericUpDown_grayMax.Location = new System.Drawing.Point(100, 110);
            this.numericUpDown_grayMax.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_grayMax.Name = "numericUpDown_grayMax";
            this.numericUpDown_grayMax.Size = new System.Drawing.Size(73, 21);
            this.numericUpDown_grayMax.TabIndex = 12;
            this.numericUpDown_grayMax.Value = new decimal(new int[] {
            160,
            0,
            0,
            0});
            // 
            // buttonSaveSet
            // 
            this.buttonSaveSet.Location = new System.Drawing.Point(834, 564);
            this.buttonSaveSet.Name = "buttonSaveSet";
            this.buttonSaveSet.Size = new System.Drawing.Size(96, 35);
            this.buttonSaveSet.TabIndex = 20;
            this.buttonSaveSet.Text = "保存参数";
            this.buttonSaveSet.UseVisualStyleBackColor = true;
            this.buttonSaveSet.Click += new System.EventHandler(this.buttonSaveSet_Click);
            // 
            // panelWindow
            // 
            this.panelWindow.Location = new System.Drawing.Point(12, 12);
            this.panelWindow.Name = "panelWindow";
            this.panelWindow.Size = new System.Drawing.Size(761, 495);
            this.panelWindow.TabIndex = 26;
            // 
            // comboBox_ImageFormat
            // 
            this.comboBox_ImageFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_ImageFormat.FormattingEnabled = true;
            this.comboBox_ImageFormat.Location = new System.Drawing.Point(882, 530);
            this.comboBox_ImageFormat.Name = "comboBox_ImageFormat";
            this.comboBox_ImageFormat.Size = new System.Drawing.Size(90, 20);
            this.comboBox_ImageFormat.TabIndex = 27;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(796, 534);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 12);
            this.label3.TabIndex = 28;
            this.label3.Text = "图片保存格式";
            // 
            // checkBoxEnable
            // 
            this.checkBoxEnable.AutoSize = true;
            this.checkBoxEnable.BackColor = System.Drawing.Color.Transparent;
            this.checkBoxEnable.Checked = true;
            this.checkBoxEnable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxEnable.Location = new System.Drawing.Point(800, 12);
            this.checkBoxEnable.Name = "checkBoxEnable";
            this.checkBoxEnable.Size = new System.Drawing.Size(48, 16);
            this.checkBoxEnable.TabIndex = 29;
            this.checkBoxEnable.Text = "启用";
            this.checkBoxEnable.UseVisualStyleBackColor = false;
            // 
            // FormBaslerCam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.checkBoxEnable);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.comboBox_ImageFormat);
            this.Controls.Add(this.panelWindow);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.button_GetOffset);
            this.Controls.Add(this.btn_GetSize);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.buttonSaveSet);
            this.Controls.Add(this.btn_SaveNowImage);
            this.Controls.Add(this.button_SetOffset);
            this.Controls.Add(this.btn_SetSize);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numericUpDown_offsetY);
            this.Controls.Add(this.numericUpDown_SizeHeight);
            this.Controls.Add(this.numericUpDown_offsetX);
            this.Controls.Add(this.numericUpDown_SizeWidth);
            this.Controls.Add(this.btn_GetCamExposure);
            this.Controls.Add(this.numericUpDown_time);
            this.Controls.Add(this.btn_SetCamExposure);
            this.Controls.Add(this.btn_CloseCam);
            this.Controls.Add(this.btn_Stop);
            this.Controls.Add(this.btn_KeepShot);
            this.Controls.Add(this.btn_OneShot);
            this.Controls.Add(this.comboBox_CamID);
            this.Controls.Add(this.btn_OpenCam);
            this.Controls.Add(this.btn_FindCam);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormBaslerCam";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "2D相机设置";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.mainForm_FormClosing);
            this.Load += new System.EventHandler(this.mainForm_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormBaslerCam_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_time)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_SizeWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_SizeHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_offsetX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_offsetY)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_right)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_down)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_top)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_left)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_grayMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_grayMax)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_FindCam;
        private System.Windows.Forms.Button btn_OpenCam;
        private System.Windows.Forms.ComboBox comboBox_CamID;
        private System.Windows.Forms.Button btn_OneShot;
        private System.Windows.Forms.Button btn_KeepShot;
        private System.Windows.Forms.Button btn_Stop;
        private System.Windows.Forms.Button btn_CloseCam;
        private System.Windows.Forms.Button btn_SetCamExposure;
        private System.Windows.Forms.NumericUpDown numericUpDown_time;
        private System.Windows.Forms.Button btn_GetCamExposure;
        private System.Windows.Forms.NumericUpDown numericUpDown_SizeWidth;
        private System.Windows.Forms.NumericUpDown numericUpDown_SizeHeight;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_SetSize;
        private System.Windows.Forms.Button btn_SaveNowImage;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Button btn_GetSize;
        private System.Windows.Forms.NumericUpDown numericUpDown_offsetX;
        private System.Windows.Forms.NumericUpDown numericUpDown_offsetY;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button_SetOffset;
        private System.Windows.Forms.Button button_GetOffset;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_OneShotByGray;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown numericUpDown_right;
        private System.Windows.Forms.NumericUpDown numericUpDown_down;
        private System.Windows.Forms.NumericUpDown numericUpDown_top;
        private System.Windows.Forms.NumericUpDown numericUpDown_left;
        private System.Windows.Forms.NumericUpDown numericUpDown_grayMin;
        private System.Windows.Forms.NumericUpDown numericUpDown_grayMax;
        private System.Windows.Forms.Button buttonSaveSet;
        private System.Windows.Forms.Panel panelWindow;
        private System.Windows.Forms.Button button_ShowRegion;
        private System.Windows.Forms.ComboBox comboBox_ImageFormat;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox checkBoxEnable;
    }
}

