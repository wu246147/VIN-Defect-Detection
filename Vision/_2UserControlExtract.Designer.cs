namespace VisionLin
{
    partial class _2UserControlExtract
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

        #region 组件设计器生成的代码

        /// <summary> 
        /// 创建全部提取设置控件，统一定义布局、文字、默认值及参数提示，供设计器和运行时共同使用。
        /// 布局调整应通过 WinForms 设计器进行，业务代码只更新参数值和启用状态。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.labelRectangleMode = new System.Windows.Forms.Label();
            this.comboBoxRectangleMode = new System.Windows.Forms.ComboBox();
            this.labelIndependentModeHint = new System.Windows.Forms.Label();
            this.labelOpeningRadius = new System.Windows.Forms.Label();
            this.numericUpDownOpening = new System.Windows.Forms.NumericUpDown();
            this.labelMaxArea = new System.Windows.Forms.Label();
            this.numericUpDownMaxArea = new System.Windows.Forms.NumericUpDown();
            this.labelExpandX = new System.Windows.Forms.Label();
            this.numericUpDownExpandX = new System.Windows.Forms.NumericUpDown();
            this.labelExpandY = new System.Windows.Forms.Label();
            this.numericUpDownExpandY = new System.Windows.Forms.NumericUpDown();
            this.toolTipExtraction = new System.Windows.Forms.ToolTip(this.components);
            this.buttonRun = new System.Windows.Forms.Button();
            this.numericUpDownMin = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonDrawRectangle = new System.Windows.Forms.Button();
            this.numericUpDownMax = new System.Windows.Forms.NumericUpDown();
            this.trackBarMin = new System.Windows.Forms.TrackBar();
            this.trackBarMax = new System.Windows.Forms.TrackBar();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDownCount = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDownHalfWidth = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownHalfHeight = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownColumnLast = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownRowLast = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.numericUpDownColumnFirst = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.numericUpDownRowFirst = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.numericUpDownClosing = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.checkBox_FindLocation = new System.Windows.Forms.CheckBox();
            this.textBox_FindString = new System.Windows.Forms.TextBox();
            this.numericUpDown均值大小 = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.numericUpDown差异阈值 = new System.Windows.Forms.NumericUpDown();
            this.label16 = new System.Windows.Forms.Label();
            this.numericUpDown填充面积 = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton动态阈值 = new System.Windows.Forms.RadioButton();
            this.radioButton固定阈值 = new System.Windows.Forms.RadioButton();
            this.groupBox固定阈值 = new System.Windows.Forms.GroupBox();
            this.groupBox动态阈值 = new System.Windows.Forms.GroupBox();
            this.label17 = new System.Windows.Forms.Label();
            this.numericUpDown剔除面积 = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownOpening)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownExpandX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownExpandY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHalfWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHalfHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownColumnLast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRowLast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownColumnFirst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRowFirst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownClosing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown均值大小)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown差异阈值)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown填充面积)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox固定阈值.SuspendLayout();
            this.groupBox动态阈值.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown剔除面积)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonRun
            // 
            this.buttonRun.Image = global::VisionLin.Properties.Resources.Start_32px1;
            this.buttonRun.Location = new System.Drawing.Point(791, 371);
            this.buttonRun.Name = "buttonRun";
            this.buttonRun.Size = new System.Drawing.Size(76, 43);
            this.buttonRun.TabIndex = 13;
            this.buttonRun.Text = " 运行";
            this.buttonRun.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonRun.UseVisualStyleBackColor = true;
            this.buttonRun.Click += new System.EventHandler(this.buttonRun_Click);
            // 
            // numericUpDownMin
            // 
            this.numericUpDownMin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numericUpDownMin.Location = new System.Drawing.Point(613, 23);
            this.numericUpDownMin.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDownMin.Name = "numericUpDownMin";
            this.numericUpDownMin.Size = new System.Drawing.Size(61, 21);
            this.numericUpDownMin.TabIndex = 14;
            this.numericUpDownMin.Value = new decimal(new int[] {
            220,
            0,
            0,
            0});
            this.numericUpDownMin.ValueChanged += new System.EventHandler(this.numericUpDownMin_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 16;
            this.label1.Text = "阈值上限";
            // 
            // buttonDrawRectangle
            // 
            this.buttonDrawRectangle.Image = global::VisionLin.Properties.Resources.AOI;
            this.buttonDrawRectangle.Location = new System.Drawing.Point(672, 312);
            this.buttonDrawRectangle.Name = "buttonDrawRectangle";
            this.buttonDrawRectangle.Size = new System.Drawing.Size(100, 43);
            this.buttonDrawRectangle.TabIndex = 17;
            this.buttonDrawRectangle.Text = "自动分割";
            this.buttonDrawRectangle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonDrawRectangle.UseVisualStyleBackColor = true;
            this.buttonDrawRectangle.Click += new System.EventHandler(this.buttonDrawRectangle_Click);
            // 
            // numericUpDownMax
            // 
            this.numericUpDownMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numericUpDownMax.Location = new System.Drawing.Point(613, 73);
            this.numericUpDownMax.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDownMax.Name = "numericUpDownMax";
            this.numericUpDownMax.Size = new System.Drawing.Size(61, 21);
            this.numericUpDownMax.TabIndex = 15;
            this.numericUpDownMax.Value = new decimal(new int[] {
            2800,
            0,
            0,
            0});
            this.numericUpDownMax.ValueChanged += new System.EventHandler(this.numericUpDownMax_ValueChanged);
            // 
            // trackBarMin
            // 
            this.trackBarMin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.trackBarMin.BackColor = System.Drawing.SystemColors.Control;
            this.trackBarMin.Location = new System.Drawing.Point(65, 23);
            this.trackBarMin.Maximum = 65535;
            this.trackBarMin.Name = "trackBarMin";
            this.trackBarMin.Size = new System.Drawing.Size(542, 45);
            this.trackBarMin.TabIndex = 18;
            this.trackBarMin.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBarMin.ValueChanged += new System.EventHandler(this.trackBarMin_ValueChanged);
            // 
            // trackBarMax
            // 
            this.trackBarMax.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.trackBarMax.BackColor = System.Drawing.SystemColors.Control;
            this.trackBarMax.Location = new System.Drawing.Point(65, 73);
            this.trackBarMax.Maximum = 65535;
            this.trackBarMax.Name = "trackBarMax";
            this.trackBarMax.Size = new System.Drawing.Size(542, 45);
            this.trackBarMax.TabIndex = 19;
            this.trackBarMax.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBarMax.Value = 65535;
            this.trackBarMax.ValueChanged += new System.EventHandler(this.trackBarMax_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 16;
            this.label2.Text = "阈值下限";
            // 
            // numericUpDownCount
            // 
            this.numericUpDownCount.Location = new System.Drawing.Point(563, 215);
            this.numericUpDownCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownCount.Name = "numericUpDownCount";
            this.numericUpDownCount.Size = new System.Drawing.Size(50, 21);
            this.numericUpDownCount.TabIndex = 20;
            this.numericUpDownCount.Value = new decimal(new int[] {
            19,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(528, 219);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 21;
            this.label3.Text = "数量";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(488, 314);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 12);
            this.label4.TabIndex = 22;
            this.label4.Text = "半宽";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(488, 343);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 12);
            this.label5.TabIndex = 23;
            this.label5.Text = "半高";
            // 
            // numericUpDownHalfWidth
            // 
            this.numericUpDownHalfWidth.Location = new System.Drawing.Point(523, 310);
            this.numericUpDownHalfWidth.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numericUpDownHalfWidth.Name = "numericUpDownHalfWidth";
            this.numericUpDownHalfWidth.Size = new System.Drawing.Size(64, 21);
            this.numericUpDownHalfWidth.TabIndex = 24;
            this.numericUpDownHalfWidth.Value = new decimal(new int[] {
            212,
            0,
            0,
            0});
            // 
            // numericUpDownHalfHeight
            // 
            this.numericUpDownHalfHeight.Location = new System.Drawing.Point(523, 339);
            this.numericUpDownHalfHeight.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numericUpDownHalfHeight.Name = "numericUpDownHalfHeight";
            this.numericUpDownHalfHeight.Size = new System.Drawing.Size(64, 21);
            this.numericUpDownHalfHeight.TabIndex = 25;
            this.numericUpDownHalfHeight.Value = new decimal(new int[] {
            250,
            0,
            0,
            0});
            // 
            // numericUpDownColumnLast
            // 
            this.numericUpDownColumnLast.DecimalPlaces = 1;
            this.numericUpDownColumnLast.Location = new System.Drawing.Point(363, 313);
            this.numericUpDownColumnLast.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numericUpDownColumnLast.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.numericUpDownColumnLast.Name = "numericUpDownColumnLast";
            this.numericUpDownColumnLast.Size = new System.Drawing.Size(100, 21);
            this.numericUpDownColumnLast.TabIndex = 40;
            // 
            // numericUpDownRowLast
            // 
            this.numericUpDownRowLast.DecimalPlaces = 1;
            this.numericUpDownRowLast.Location = new System.Drawing.Point(363, 339);
            this.numericUpDownRowLast.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numericUpDownRowLast.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.numericUpDownRowLast.Name = "numericUpDownRowLast";
            this.numericUpDownRowLast.Size = new System.Drawing.Size(100, 21);
            this.numericUpDownRowLast.TabIndex = 41;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(140, 315);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 12);
            this.label6.TabIndex = 36;
            this.label6.Text = "横坐标";
            // 
            // numericUpDownColumnFirst
            // 
            this.numericUpDownColumnFirst.DecimalPlaces = 1;
            this.numericUpDownColumnFirst.Location = new System.Drawing.Point(187, 312);
            this.numericUpDownColumnFirst.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numericUpDownColumnFirst.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.numericUpDownColumnFirst.Name = "numericUpDownColumnFirst";
            this.numericUpDownColumnFirst.Size = new System.Drawing.Size(100, 21);
            this.numericUpDownColumnFirst.TabIndex = 42;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(140, 343);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 12);
            this.label7.TabIndex = 37;
            this.label7.Text = "纵坐标";
            // 
            // numericUpDownRowFirst
            // 
            this.numericUpDownRowFirst.DecimalPlaces = 1;
            this.numericUpDownRowFirst.Location = new System.Drawing.Point(187, 339);
            this.numericUpDownRowFirst.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numericUpDownRowFirst.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.numericUpDownRowFirst.Name = "numericUpDownRowFirst";
            this.numericUpDownRowFirst.Size = new System.Drawing.Size(100, 21);
            this.numericUpDownRowFirst.TabIndex = 43;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(316, 343);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(41, 12);
            this.label8.TabIndex = 38;
            this.label8.Text = "纵坐标";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(316, 315);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(41, 12);
            this.label9.TabIndex = 39;
            this.label9.Text = "横坐标";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(361, 294);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(101, 12);
            this.label11.TabIndex = 35;
            this.label11.Text = "末个标准参考中心";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(185, 294);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 12);
            this.label10.TabIndex = 34;
            this.label10.Text = "首个标准参考中心";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(521, 292);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(53, 12);
            this.label12.TabIndex = 44;
            this.label12.Text = "矩形宽高";
            // 
            // numericUpDownClosing
            // 
            this.numericUpDownClosing.DecimalPlaces = 1;
            this.numericUpDownClosing.Location = new System.Drawing.Point(172, 215);
            this.numericUpDownClosing.Name = "numericUpDownClosing";
            this.numericUpDownClosing.Size = new System.Drawing.Size(50, 21);
            this.numericUpDownClosing.TabIndex = 45;
            this.numericUpDownClosing.Value = new decimal(new int[] {
            45,
            0,
            0,
            65536});
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(89, 219);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(65, 12);
            this.label13.TabIndex = 46;
            this.label13.Text = "闭运算半径";
            // 
            // checkBox_FindLocation
            // 
            this.checkBox_FindLocation.AutoSize = true;
            this.checkBox_FindLocation.Location = new System.Drawing.Point(250, 388);
            this.checkBox_FindLocation.Name = "checkBox_FindLocation";
            this.checkBox_FindLocation.Size = new System.Drawing.Size(108, 16);
            this.checkBox_FindLocation.TabIndex = 47;
            this.checkBox_FindLocation.Text = "自动定位标志符";
            this.checkBox_FindLocation.UseVisualStyleBackColor = true;
            // 
            // textBox_FindString
            // 
            this.textBox_FindString.Location = new System.Drawing.Point(364, 386);
            this.textBox_FindString.MaxLength = 1;
            this.textBox_FindString.Name = "textBox_FindString";
            this.textBox_FindString.Size = new System.Drawing.Size(20, 21);
            this.textBox_FindString.TabIndex = 48;
            this.textBox_FindString.Text = "~";
            // 
            // numericUpDown均值大小
            // 
            this.numericUpDown均值大小.Location = new System.Drawing.Point(65, 23);
            this.numericUpDown均值大小.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDown均值大小.Name = "numericUpDown均值大小";
            this.numericUpDown均值大小.Size = new System.Drawing.Size(62, 21);
            this.numericUpDown均值大小.TabIndex = 49;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(6, 27);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(53, 12);
            this.label14.TabIndex = 46;
            this.label14.Text = "均值大小";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(6, 77);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(53, 12);
            this.label15.TabIndex = 46;
            this.label15.Text = "差异阈值";
            // 
            // numericUpDown差异阈值
            // 
            this.numericUpDown差异阈值.Location = new System.Drawing.Point(65, 73);
            this.numericUpDown差异阈值.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDown差异阈值.Name = "numericUpDown差异阈值";
            this.numericUpDown差异阈值.Size = new System.Drawing.Size(62, 21);
            this.numericUpDown差异阈值.TabIndex = 49;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(242, 219);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(53, 12);
            this.label16.TabIndex = 46;
            this.label16.Text = "孔洞面积";
            // 
            // numericUpDown填充面积
            // 
            this.numericUpDown填充面积.Location = new System.Drawing.Point(301, 215);
            this.numericUpDown填充面积.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numericUpDown填充面积.Name = "numericUpDown填充面积";
            this.numericUpDown填充面积.Size = new System.Drawing.Size(60, 21);
            this.numericUpDown填充面积.TabIndex = 49;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton动态阈值);
            this.groupBox1.Controls.Add(this.radioButton固定阈值);
            this.groupBox1.Location = new System.Drawing.Point(19, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(217, 45);
            this.groupBox1.TabIndex = 50;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "提取方式";
            // 
            // radioButton动态阈值
            // 
            this.radioButton动态阈值.AutoSize = true;
            this.radioButton动态阈值.Location = new System.Drawing.Point(123, 20);
            this.radioButton动态阈值.Name = "radioButton动态阈值";
            this.radioButton动态阈值.Size = new System.Drawing.Size(71, 16);
            this.radioButton动态阈值.TabIndex = 0;
            this.radioButton动态阈值.Text = "动态阈值";
            this.radioButton动态阈值.UseVisualStyleBackColor = true;
            this.radioButton动态阈值.CheckedChanged += new System.EventHandler(this.radioButton固定阈值_CheckedChanged);
            // 
            // radioButton固定阈值
            // 
            this.radioButton固定阈值.AutoSize = true;
            this.radioButton固定阈值.Checked = true;
            this.radioButton固定阈值.Location = new System.Drawing.Point(25, 20);
            this.radioButton固定阈值.Name = "radioButton固定阈值";
            this.radioButton固定阈值.Size = new System.Drawing.Size(71, 16);
            this.radioButton固定阈值.TabIndex = 0;
            this.radioButton固定阈值.TabStop = true;
            this.radioButton固定阈值.Text = "固定阈值";
            this.radioButton固定阈值.UseVisualStyleBackColor = true;
            this.radioButton固定阈值.CheckedChanged += new System.EventHandler(this.radioButton固定阈值_CheckedChanged);
            // 
            // groupBox固定阈值
            // 
            this.groupBox固定阈值.Controls.Add(this.label1);
            this.groupBox固定阈值.Controls.Add(this.numericUpDownMin);
            this.groupBox固定阈值.Controls.Add(this.numericUpDownMax);
            this.groupBox固定阈值.Controls.Add(this.label2);
            this.groupBox固定阈值.Controls.Add(this.trackBarMin);
            this.groupBox固定阈值.Controls.Add(this.trackBarMax);
            this.groupBox固定阈值.Location = new System.Drawing.Point(19, 65);
            this.groupBox固定阈值.Name = "groupBox固定阈值";
            this.groupBox固定阈值.Size = new System.Drawing.Size(683, 129);
            this.groupBox固定阈值.TabIndex = 51;
            this.groupBox固定阈值.TabStop = false;
            this.groupBox固定阈值.Text = "固定阈值";
            // 
            // groupBox动态阈值
            // 
            this.groupBox动态阈值.Controls.Add(this.numericUpDown均值大小);
            this.groupBox动态阈值.Controls.Add(this.label14);
            this.groupBox动态阈值.Controls.Add(this.label15);
            this.groupBox动态阈值.Controls.Add(this.numericUpDown差异阈值);
            this.groupBox动态阈值.Enabled = false;
            this.groupBox动态阈值.Location = new System.Drawing.Point(708, 65);
            this.groupBox动态阈值.Name = "groupBox动态阈值";
            this.groupBox动态阈值.Size = new System.Drawing.Size(141, 129);
            this.groupBox动态阈值.TabIndex = 51;
            this.groupBox动态阈值.TabStop = false;
            this.groupBox动态阈值.Text = "动态阈值";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(382, 219);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(53, 12);
            this.label17.TabIndex = 46;
            this.label17.Text = "面积下限";
            // 
            // numericUpDown剔除面积
            // 
            this.numericUpDown剔除面积.Location = new System.Drawing.Point(441, 215);
            this.numericUpDown剔除面积.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numericUpDown剔除面积.Name = "numericUpDown剔除面积";
            this.numericUpDown剔除面积.Size = new System.Drawing.Size(60, 21);
            this.numericUpDown剔除面积.TabIndex = 49;
            // 检测框模式标签
            this.labelRectangleMode.AutoSize = true;
            this.labelRectangleMode.Location = new System.Drawing.Point(272, 32);
            this.labelRectangleMode.Name = "labelRectangleMode";
            this.labelRectangleMode.Size = new System.Drawing.Size(65, 12);
            this.labelRectangleMode.TabIndex = 52;
            this.labelRectangleMode.Text = "检测框模式";
            // 检测框模式选择
            this.comboBoxRectangleMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxRectangleMode.FormattingEnabled = true;
            this.comboBoxRectangleMode.Items.AddRange(new object[] {
            "统一宽高、等间距",
            "独立宽高、逐帧分割"});
            this.comboBoxRectangleMode.Location = new System.Drawing.Point(344, 27);
            this.comboBoxRectangleMode.Name = "comboBoxRectangleMode";
            this.comboBoxRectangleMode.Size = new System.Drawing.Size(165, 20);
            this.comboBoxRectangleMode.TabIndex = 53;
            this.comboBoxRectangleMode.SelectedIndex = 0;
            // 独立模式说明
            this.labelIndependentModeHint.AutoSize = true;
            this.labelIndependentModeHint.Location = new System.Drawing.Point(530, 32);
            this.labelIndependentModeHint.Name = "labelIndependentModeHint";
            this.labelIndependentModeHint.Size = new System.Drawing.Size(185, 12);
            this.labelIndependentModeHint.TabIndex = 54;
            this.labelIndependentModeHint.Text = "独立模式不检测逐字符左右字偏";
            // 开运算半径标签
            this.labelOpeningRadius.AutoSize = true;
            this.labelOpeningRadius.Location = new System.Drawing.Point(24, 249);
            this.labelOpeningRadius.Name = "labelOpeningRadius";
            this.labelOpeningRadius.Size = new System.Drawing.Size(65, 12);
            this.labelOpeningRadius.TabIndex = 55;
            this.labelOpeningRadius.Text = "开运算半径";
            // 开运算半径输入
            this.numericUpDownOpening.DecimalPlaces = 1;
            this.numericUpDownOpening.Enabled = false;
            this.numericUpDownOpening.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numericUpDownOpening.Location = new System.Drawing.Point(94, 245);
            this.numericUpDownOpening.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numericUpDownOpening.Name = "numericUpDownOpening";
            this.numericUpDownOpening.Size = new System.Drawing.Size(95, 21);
            this.numericUpDownOpening.TabIndex = 56;
            this.numericUpDownOpening.Value = new decimal(new int[] { 0, 0, 0, 0 });
            // 面积上限标签
            this.labelMaxArea.AutoSize = true;
            this.labelMaxArea.Location = new System.Drawing.Point(222, 249);
            this.labelMaxArea.Name = "labelMaxArea";
            this.labelMaxArea.Size = new System.Drawing.Size(53, 12);
            this.labelMaxArea.TabIndex = 57;
            this.labelMaxArea.Text = "面积上限";
            // 面积上限输入
            this.numericUpDownMaxArea.DecimalPlaces = 0;
            this.numericUpDownMaxArea.Enabled = false;
            this.numericUpDownMaxArea.Location = new System.Drawing.Point(282, 245);
            this.numericUpDownMaxArea.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.numericUpDownMaxArea.Name = "numericUpDownMaxArea";
            this.numericUpDownMaxArea.Size = new System.Drawing.Size(95, 21);
            this.numericUpDownMaxArea.TabIndex = 58;
            this.numericUpDownMaxArea.Value = new decimal(new int[] { 10000000, 0, 0, 0 });
            // 水平扩展标签
            this.labelExpandX.AutoSize = true;
            this.labelExpandX.Location = new System.Drawing.Point(422, 249);
            this.labelExpandX.Name = "labelExpandX";
            this.labelExpandX.Size = new System.Drawing.Size(53, 12);
            this.labelExpandX.TabIndex = 59;
            this.labelExpandX.Text = "水平扩展";
            // 水平扩展输入
            this.numericUpDownExpandX.DecimalPlaces = 0;
            this.numericUpDownExpandX.Enabled = false;
            this.numericUpDownExpandX.Location = new System.Drawing.Point(482, 245);
            this.numericUpDownExpandX.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            this.numericUpDownExpandX.Name = "numericUpDownExpandX";
            this.numericUpDownExpandX.Size = new System.Drawing.Size(95, 21);
            this.numericUpDownExpandX.TabIndex = 60;
            this.numericUpDownExpandX.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 垂直扩展标签
            this.labelExpandY.AutoSize = true;
            this.labelExpandY.Location = new System.Drawing.Point(632, 249);
            this.labelExpandY.Name = "labelExpandY";
            this.labelExpandY.Size = new System.Drawing.Size(53, 12);
            this.labelExpandY.TabIndex = 61;
            this.labelExpandY.Text = "垂直扩展";
            // 垂直扩展输入
            this.numericUpDownExpandY.DecimalPlaces = 0;
            this.numericUpDownExpandY.Enabled = false;
            this.numericUpDownExpandY.Location = new System.Drawing.Point(692, 245);
            this.numericUpDownExpandY.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            this.numericUpDownExpandY.Name = "numericUpDownExpandY";
            this.numericUpDownExpandY.Size = new System.Drawing.Size(95, 21);
            this.numericUpDownExpandY.TabIndex = 62;
            this.numericUpDownExpandY.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 字符提取参数提示，由组件容器统一释放
            this.toolTipExtraction.SetToolTip(this.numericUpDownOpening, "独立模式：先开运算去除细小连接和噪点，半径单位为像素，0 表示关闭。");
            this.toolTipExtraction.SetToolTip(this.numericUpDownClosing, "闭运算圆半径，单位为像素；小于 0.5 时关闭，半径过大可能连接邻字。");
            this.toolTipExtraction.SetToolTip(this.numericUpDown填充面积, "填充不超过此面积的内部孔洞，单位为像素数；0 表示关闭。");
            this.toolTipExtraction.SetToolTip(this.numericUpDown剔除面积, "连通域面积下限，单位为像素数；保留面积等于下限的区域。");
            this.toolTipExtraction.SetToolTip(this.numericUpDownMaxArea, "独立模式连通域面积上限，包含边界，必须大于等于面积下限。");
            this.toolTipExtraction.SetToolTip(this.numericUpDownExpandX, "每个字符外接矩形左、右每侧向外扩展的像素数，0 表示不扩展。");
            this.toolTipExtraction.SetToolTip(this.numericUpDownExpandY, "每个字符外接矩形上、下每侧向外扩展的像素数，0 表示不扩展。");
            this.toolTipExtraction.SetToolTip(this.buttonDrawRectangle, "独立模式：按当前图像分割，并将首尾字符中心保存为标准参考线；运行时不重新学习参考线。");
            // 
            // UserControlExtract
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.labelRectangleMode);
            this.Controls.Add(this.comboBoxRectangleMode);
            this.Controls.Add(this.labelIndependentModeHint);
            this.Controls.Add(this.labelOpeningRadius);
            this.Controls.Add(this.numericUpDownOpening);
            this.Controls.Add(this.labelMaxArea);
            this.Controls.Add(this.numericUpDownMaxArea);
            this.Controls.Add(this.labelExpandX);
            this.Controls.Add(this.numericUpDownExpandX);
            this.Controls.Add(this.labelExpandY);
            this.Controls.Add(this.numericUpDownExpandY);
            this.Controls.Add(this.groupBox动态阈值);
            this.Controls.Add(this.groupBox固定阈值);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.numericUpDown剔除面积);
            this.Controls.Add(this.numericUpDown填充面积);
            this.Controls.Add(this.textBox_FindString);
            this.Controls.Add(this.checkBox_FindLocation);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.numericUpDownClosing);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.numericUpDownColumnLast);
            this.Controls.Add(this.numericUpDownRowLast);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.numericUpDownColumnFirst);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.numericUpDownRowFirst);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.numericUpDownHalfHeight);
            this.Controls.Add(this.numericUpDownHalfWidth);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.numericUpDownCount);
            this.Controls.Add(this.buttonDrawRectangle);
            this.Controls.Add(this.buttonRun);
            this.Name = "UserControlExtract";
            this.Size = new System.Drawing.Size(870, 417);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHalfWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHalfHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownColumnLast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRowLast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownColumnFirst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRowFirst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownClosing)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown均值大小)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown差异阈值)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown填充面积)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox固定阈值.ResumeLayout(false);
            this.groupBox固定阈值.PerformLayout();
            this.groupBox动态阈值.ResumeLayout(false);
            this.groupBox动态阈值.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown剔除面积)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownOpening)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownExpandX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownExpandY)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        /// <summary>检测框模式标题，位置和文字由设计器维护。</summary>
        private System.Windows.Forms.Label labelRectangleMode;
        /// <summary>检测框模式选择，索引 0 为统一模式、1 为独立模式。</summary>
        private System.Windows.Forms.ComboBox comboBoxRectangleMode;
        /// <summary>说明独立模式不检测逐字符左右字偏的界面提示。</summary>
        private System.Windows.Forms.Label labelIndependentModeHint;
        /// <summary>开运算半径输入的中文标签。</summary>
        private System.Windows.Forms.Label labelOpeningRadius;
        /// <summary>独立模式开运算圆半径输入，单位为像素，0 表示关闭。</summary>
        private System.Windows.Forms.NumericUpDown numericUpDownOpening;
        /// <summary>连通域面积上限输入的中文标签。</summary>
        private System.Windows.Forms.Label labelMaxArea;
        /// <summary>独立模式连通域面积上限输入，单位为像素数。</summary>
        private System.Windows.Forms.NumericUpDown numericUpDownMaxArea;
        /// <summary>水平每侧扩展像素输入的中文标签。</summary>
        private System.Windows.Forms.Label labelExpandX;
        /// <summary>独立检测框左、右每侧扩展像素数输入。</summary>
        private System.Windows.Forms.NumericUpDown numericUpDownExpandX;
        /// <summary>垂直每侧扩展像素输入的中文标签。</summary>
        private System.Windows.Forms.Label labelExpandY;
        /// <summary>独立检测框上、下每侧扩展像素数输入。</summary>
        private System.Windows.Forms.NumericUpDown numericUpDownExpandY;
        /// <summary>提取参数单位、范围和使用说明的提示组件，由 components 容器负责释放。</summary>
        private System.Windows.Forms.ToolTip toolTipExtraction;
        private System.Windows.Forms.Button buttonRun;
        private System.Windows.Forms.NumericUpDown numericUpDownMin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonDrawRectangle;
        private System.Windows.Forms.NumericUpDown numericUpDownMax;
        private System.Windows.Forms.TrackBar trackBarMin;
        private System.Windows.Forms.TrackBar trackBarMax;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDownCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericUpDownHalfWidth;
        private System.Windows.Forms.NumericUpDown numericUpDownHalfHeight;
        private System.Windows.Forms.NumericUpDown numericUpDownColumnLast;
        private System.Windows.Forms.NumericUpDown numericUpDownRowLast;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numericUpDownColumnFirst;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numericUpDownRowFirst;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown numericUpDownClosing;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.CheckBox checkBox_FindLocation;
        private System.Windows.Forms.TextBox textBox_FindString;
        private System.Windows.Forms.NumericUpDown numericUpDown均值大小;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.NumericUpDown numericUpDown差异阈值;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.NumericUpDown numericUpDown填充面积;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton动态阈值;
        private System.Windows.Forms.RadioButton radioButton固定阈值;
        private System.Windows.Forms.GroupBox groupBox固定阈值;
        private System.Windows.Forms.GroupBox groupBox动态阈值;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.NumericUpDown numericUpDown剔除面积;
    }
}
