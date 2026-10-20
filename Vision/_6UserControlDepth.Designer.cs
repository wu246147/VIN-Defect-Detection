namespace VisionLin
{
    partial class _6UserControlDepth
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
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonRun = new System.Windows.Forms.Button();
            this.numericUpDownErosion = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewResult = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDown_depthMin = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownDilationIn = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.numericUpDownDilationOut = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButtonTwoPercent = new System.Windows.Forms.RadioButton();
            this.radioButtonTwoMean = new System.Windows.Forms.RadioButton();
            this.radioButtonOnePercent = new System.Windows.Forms.RadioButton();
            this.radioButtonOneMean = new System.Windows.Forms.RadioButton();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.numericUpDownPercentH = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.numericUpDownPercentL = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioButtonGray = new System.Windows.Forms.RadioButton();
            this.radioButtonMatch = new System.Windows.Forms.RadioButton();
            this.buttonGetDepthScale = new System.Windows.Forms.Button();
            this.label16 = new System.Windows.Forms.Label();
            this.numericUpDownDepthKen = new System.Windows.Forms.NumericUpDown();
            this.textBox_depthScale = new System.Windows.Forms.TextBox();
            this.numericUpDown_iterations = new System.Windows.Forms.NumericUpDown();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.numericUpDownTargetDepth = new System.Windows.Forms.NumericUpDown();
            this.label19 = new System.Windows.Forms.Label();
            this.groupBox均值 = new System.Windows.Forms.GroupBox();
            this.groupBox位值 = new System.Windows.Forms.GroupBox();
            this.numericUpDown_depthMax = new System.Windows.Forms.NumericUpDown();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.radioButton_depths = new System.Windows.Forms.RadioButton();
            this.radioButton_depth = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownErosion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_depthMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDilationIn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDilationOut)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPercentH)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPercentL)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDepthKen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_iterations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTargetDepth)).BeginInit();
            this.groupBox均值.SuspendLayout();
            this.groupBox位值.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_depthMax)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonRun
            // 
            this.buttonRun.Image = global::VisionLin.Properties.Resources.Start_32px1;
            this.buttonRun.Location = new System.Drawing.Point(791, 371);
            this.buttonRun.Name = "buttonRun";
            this.buttonRun.Size = new System.Drawing.Size(76, 43);
            this.buttonRun.TabIndex = 14;
            this.buttonRun.Text = " 运行";
            this.buttonRun.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonRun.UseVisualStyleBackColor = true;
            this.buttonRun.Click += new System.EventHandler(this.buttonRun_Click);
            // 
            // numericUpDownErosion
            // 
            this.numericUpDownErosion.DecimalPlaces = 1;
            this.numericUpDownErosion.Location = new System.Drawing.Point(451, 55);
            this.numericUpDownErosion.Name = "numericUpDownErosion";
            this.numericUpDownErosion.Size = new System.Drawing.Size(76, 21);
            this.numericUpDownErosion.TabIndex = 15;
            this.numericUpDownErosion.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(392, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 16;
            this.label1.Text = "腐蚀半径";
            // 
            // dataGridViewResult
            // 
            this.dataGridViewResult.AllowUserToAddRows = false;
            this.dataGridViewResult.AllowUserToDeleteRows = false;
            this.dataGridViewResult.AllowUserToResizeColumns = false;
            this.dataGridViewResult.AllowUserToResizeRows = false;
            this.dataGridViewResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResult.Location = new System.Drawing.Point(23, 232);
            this.dataGridViewResult.Name = "dataGridViewResult";
            this.dataGridViewResult.ReadOnly = true;
            this.dataGridViewResult.RowHeadersWidth = 65;
            this.dataGridViewResult.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridViewResult.RowTemplate.Height = 23;
            this.dataGridViewResult.Size = new System.Drawing.Size(828, 68);
            this.dataGridViewResult.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 217);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 19;
            this.label2.Text = "结果";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(40, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 21;
            this.label3.Text = "深度比例";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(195, 83);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 12);
            this.label4.TabIndex = 23;
            this.label4.Text = "mm/灰度";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(22, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 21;
            this.label5.Text = "深度(mm)";
            // 
            // numericUpDown_depthMin
            // 
            this.numericUpDown_depthMin.DecimalPlaces = 2;
            this.numericUpDown_depthMin.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDown_depthMin.Location = new System.Drawing.Point(24, 25);
            this.numericUpDown_depthMin.Name = "numericUpDown_depthMin";
            this.numericUpDown_depthMin.Size = new System.Drawing.Size(60, 21);
            this.numericUpDown_depthMin.TabIndex = 22;
            this.numericUpDown_depthMin.Value = new decimal(new int[] {
            2,
            0,
            0,
            65536});
            // 
            // numericUpDownDilationIn
            // 
            this.numericUpDownDilationIn.DecimalPlaces = 1;
            this.numericUpDownDilationIn.Location = new System.Drawing.Point(451, 94);
            this.numericUpDownDilationIn.Name = "numericUpDownDilationIn";
            this.numericUpDownDilationIn.Size = new System.Drawing.Size(76, 21);
            this.numericUpDownDilationIn.TabIndex = 15;
            this.numericUpDownDilationIn.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(392, 98);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 12);
            this.label7.TabIndex = 16;
            this.label7.Text = "膨胀内径";
            // 
            // numericUpDownDilationOut
            // 
            this.numericUpDownDilationOut.DecimalPlaces = 1;
            this.numericUpDownDilationOut.Location = new System.Drawing.Point(451, 133);
            this.numericUpDownDilationOut.Name = "numericUpDownDilationOut";
            this.numericUpDownDilationOut.Size = new System.Drawing.Size(76, 21);
            this.numericUpDownDilationOut.TabIndex = 15;
            this.numericUpDownDilationOut.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(392, 137);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 12);
            this.label8.TabIndex = 16;
            this.label8.Text = "膨胀外径";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButtonTwoPercent);
            this.groupBox1.Controls.Add(this.radioButtonTwoMean);
            this.groupBox1.Controls.Add(this.radioButtonOnePercent);
            this.groupBox1.Controls.Add(this.radioButtonOneMean);
            this.groupBox1.Location = new System.Drawing.Point(14, 104);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(167, 68);
            this.groupBox1.TabIndex = 24;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "算法选择";
            // 
            // radioButtonTwoPercent
            // 
            this.radioButtonTwoPercent.AutoSize = true;
            this.radioButtonTwoPercent.Location = new System.Drawing.Point(87, 41);
            this.radioButtonTwoPercent.Name = "radioButtonTwoPercent";
            this.radioButtonTwoPercent.Size = new System.Drawing.Size(71, 16);
            this.radioButtonTwoPercent.TabIndex = 0;
            this.radioButtonTwoPercent.TabStop = true;
            this.radioButtonTwoPercent.Text = "双向位值";
            this.radioButtonTwoPercent.UseVisualStyleBackColor = true;
            this.radioButtonTwoPercent.CheckedChanged += new System.EventHandler(this.radioButton算法选择_CheckedChanged);
            // 
            // radioButtonTwoMean
            // 
            this.radioButtonTwoMean.AutoSize = true;
            this.radioButtonTwoMean.Location = new System.Drawing.Point(10, 41);
            this.radioButtonTwoMean.Name = "radioButtonTwoMean";
            this.radioButtonTwoMean.Size = new System.Drawing.Size(71, 16);
            this.radioButtonTwoMean.TabIndex = 0;
            this.radioButtonTwoMean.TabStop = true;
            this.radioButtonTwoMean.Text = "双向均值";
            this.radioButtonTwoMean.UseVisualStyleBackColor = true;
            this.radioButtonTwoMean.CheckedChanged += new System.EventHandler(this.radioButton算法选择_CheckedChanged);
            // 
            // radioButtonOnePercent
            // 
            this.radioButtonOnePercent.AutoSize = true;
            this.radioButtonOnePercent.Location = new System.Drawing.Point(87, 19);
            this.radioButtonOnePercent.Name = "radioButtonOnePercent";
            this.radioButtonOnePercent.Size = new System.Drawing.Size(71, 16);
            this.radioButtonOnePercent.TabIndex = 0;
            this.radioButtonOnePercent.TabStop = true;
            this.radioButtonOnePercent.Text = "单向位值";
            this.radioButtonOnePercent.UseVisualStyleBackColor = true;
            this.radioButtonOnePercent.CheckedChanged += new System.EventHandler(this.radioButton算法选择_CheckedChanged);
            // 
            // radioButtonOneMean
            // 
            this.radioButtonOneMean.AutoSize = true;
            this.radioButtonOneMean.Checked = true;
            this.radioButtonOneMean.Location = new System.Drawing.Point(10, 19);
            this.radioButtonOneMean.Name = "radioButtonOneMean";
            this.radioButtonOneMean.Size = new System.Drawing.Size(71, 16);
            this.radioButtonOneMean.TabIndex = 0;
            this.radioButtonOneMean.TabStop = true;
            this.radioButtonOneMean.Text = "单向均值";
            this.radioButtonOneMean.UseVisualStyleBackColor = true;
            this.radioButtonOneMean.CheckedChanged += new System.EventHandler(this.radioButton算法选择_CheckedChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(533, 98);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(29, 12);
            this.label9.TabIndex = 25;
            this.label9.Text = "像素";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(533, 137);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(29, 12);
            this.label10.TabIndex = 25;
            this.label10.Text = "像素";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(533, 59);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(29, 12);
            this.label11.TabIndex = 25;
            this.label11.Text = "像素";
            // 
            // numericUpDownPercentH
            // 
            this.numericUpDownPercentH.DecimalPlaces = 1;
            this.numericUpDownPercentH.Location = new System.Drawing.Point(55, 17);
            this.numericUpDownPercentH.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numericUpDownPercentH.Name = "numericUpDownPercentH";
            this.numericUpDownPercentH.Size = new System.Drawing.Size(76, 21);
            this.numericUpDownPercentH.TabIndex = 15;
            this.numericUpDownPercentH.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(8, 21);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(41, 12);
            this.label12.TabIndex = 16;
            this.label12.Text = "上位值";
            // 
            // numericUpDownPercentL
            // 
            this.numericUpDownPercentL.DecimalPlaces = 1;
            this.numericUpDownPercentL.Location = new System.Drawing.Point(55, 39);
            this.numericUpDownPercentL.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numericUpDownPercentL.Name = "numericUpDownPercentL";
            this.numericUpDownPercentL.Size = new System.Drawing.Size(76, 21);
            this.numericUpDownPercentL.TabIndex = 15;
            this.numericUpDownPercentL.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(8, 43);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(41, 12);
            this.label13.TabIndex = 16;
            this.label13.Text = "下位值";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(137, 21);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(11, 12);
            this.label14.TabIndex = 25;
            this.label14.Text = "%";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(137, 43);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(11, 12);
            this.label15.TabIndex = 25;
            this.label15.Text = "%";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radioButtonGray);
            this.groupBox2.Controls.Add(this.radioButtonMatch);
            this.groupBox2.Location = new System.Drawing.Point(14, 53);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(167, 45);
            this.groupBox2.TabIndex = 26;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "区域选择";
            // 
            // radioButtonGray
            // 
            this.radioButtonGray.AutoSize = true;
            this.radioButtonGray.Checked = true;
            this.radioButtonGray.Location = new System.Drawing.Point(87, 19);
            this.radioButtonGray.Name = "radioButtonGray";
            this.radioButtonGray.Size = new System.Drawing.Size(47, 16);
            this.radioButtonGray.TabIndex = 0;
            this.radioButtonGray.TabStop = true;
            this.radioButtonGray.Text = "阈值";
            this.radioButtonGray.UseVisualStyleBackColor = true;
            // 
            // radioButtonMatch
            // 
            this.radioButtonMatch.AutoSize = true;
            this.radioButtonMatch.Location = new System.Drawing.Point(10, 19);
            this.radioButtonMatch.Name = "radioButtonMatch";
            this.radioButtonMatch.Size = new System.Drawing.Size(47, 16);
            this.radioButtonMatch.TabIndex = 0;
            this.radioButtonMatch.Text = "匹配";
            this.radioButtonMatch.UseVisualStyleBackColor = true;
            // 
            // buttonGetDepthScale
            // 
            this.buttonGetDepthScale.Location = new System.Drawing.Point(147, 41);
            this.buttonGetDepthScale.Name = "buttonGetDepthScale";
            this.buttonGetDepthScale.Size = new System.Drawing.Size(87, 23);
            this.buttonGetDepthScale.TabIndex = 27;
            this.buttonGetDepthScale.Text = "生成深度比例";
            this.buttonGetDepthScale.UseVisualStyleBackColor = true;
            this.buttonGetDepthScale.Click += new System.EventHandler(this.buttonGetDepthScale_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(40, 29);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(101, 12);
            this.label16.TabIndex = 28;
            this.label16.Text = "深度视野范围(mm)";
            // 
            // numericUpDownDepthKen
            // 
            this.numericUpDownDepthKen.Location = new System.Drawing.Point(42, 44);
            this.numericUpDownDepthKen.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericUpDownDepthKen.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownDepthKen.Name = "numericUpDownDepthKen";
            this.numericUpDownDepthKen.Size = new System.Drawing.Size(99, 21);
            this.numericUpDownDepthKen.TabIndex = 29;
            this.numericUpDownDepthKen.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // textBox_depthScale
            // 
            this.textBox_depthScale.Location = new System.Drawing.Point(105, 79);
            this.textBox_depthScale.Name = "textBox_depthScale";
            this.textBox_depthScale.Size = new System.Drawing.Size(78, 21);
            this.textBox_depthScale.TabIndex = 30;
            this.textBox_depthScale.Text = "0.0002";
            // 
            // numericUpDown_iterations
            // 
            this.numericUpDown_iterations.Location = new System.Drawing.Point(67, 17);
            this.numericUpDown_iterations.Name = "numericUpDown_iterations";
            this.numericUpDown_iterations.Size = new System.Drawing.Size(65, 21);
            this.numericUpDown_iterations.TabIndex = 15;
            this.numericUpDown_iterations.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(8, 21);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(53, 12);
            this.label17.TabIndex = 16;
            this.label17.Text = "迭代次数";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(8, 43);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(53, 12);
            this.label18.TabIndex = 16;
            this.label18.Text = "迭代目标";
            // 
            // numericUpDownTargetDepth
            // 
            this.numericUpDownTargetDepth.DecimalPlaces = 3;
            this.numericUpDownTargetDepth.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDownTargetDepth.Location = new System.Drawing.Point(67, 39);
            this.numericUpDownTargetDepth.Name = "numericUpDownTargetDepth";
            this.numericUpDownTargetDepth.Size = new System.Drawing.Size(65, 21);
            this.numericUpDownTargetDepth.TabIndex = 22;
            this.numericUpDownTargetDepth.Value = new decimal(new int[] {
            2,
            0,
            0,
            65536});
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(138, 43);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(17, 12);
            this.label19.TabIndex = 23;
            this.label19.Text = "mm";
            // 
            // groupBox均值
            // 
            this.groupBox均值.Controls.Add(this.label17);
            this.groupBox均值.Controls.Add(this.numericUpDown_iterations);
            this.groupBox均值.Controls.Add(this.label18);
            this.groupBox均值.Controls.Add(this.numericUpDownTargetDepth);
            this.groupBox均值.Controls.Add(this.label19);
            this.groupBox均值.Location = new System.Drawing.Point(204, 30);
            this.groupBox均值.Name = "groupBox均值";
            this.groupBox均值.Size = new System.Drawing.Size(159, 68);
            this.groupBox均值.TabIndex = 31;
            this.groupBox均值.TabStop = false;
            this.groupBox均值.Text = "均值";
            // 
            // groupBox位值
            // 
            this.groupBox位值.Controls.Add(this.numericUpDownPercentH);
            this.groupBox位值.Controls.Add(this.label12);
            this.groupBox位值.Controls.Add(this.numericUpDownPercentL);
            this.groupBox位值.Controls.Add(this.label13);
            this.groupBox位值.Controls.Add(this.label14);
            this.groupBox位值.Controls.Add(this.label15);
            this.groupBox位值.Location = new System.Drawing.Point(204, 104);
            this.groupBox位值.Name = "groupBox位值";
            this.groupBox位值.Size = new System.Drawing.Size(159, 68);
            this.groupBox位值.TabIndex = 32;
            this.groupBox位值.TabStop = false;
            this.groupBox位值.Text = "位值";
            // 
            // numericUpDown_depthMax
            // 
            this.numericUpDown_depthMax.DecimalPlaces = 2;
            this.numericUpDown_depthMax.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDown_depthMax.Location = new System.Drawing.Point(107, 25);
            this.numericUpDown_depthMax.Name = "numericUpDown_depthMax";
            this.numericUpDown_depthMax.Size = new System.Drawing.Size(60, 21);
            this.numericUpDown_depthMax.TabIndex = 22;
            this.numericUpDown_depthMax.Value = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.radioButton_depths);
            this.groupBox5.Controls.Add(this.radioButton_depth);
            this.groupBox5.Location = new System.Drawing.Point(42, 123);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(192, 55);
            this.groupBox5.TabIndex = 33;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "检测方式选择";
            // 
            // radioButton_depths
            // 
            this.radioButton_depths.AutoSize = true;
            this.radioButton_depths.Location = new System.Drawing.Point(105, 22);
            this.radioButton_depths.Name = "radioButton_depths";
            this.radioButton_depths.Size = new System.Drawing.Size(71, 16);
            this.radioButton_depths.TabIndex = 0;
            this.radioButton_depths.Text = "局部槽深";
            this.radioButton_depths.UseVisualStyleBackColor = true;
            this.radioButton_depths.CheckedChanged += new System.EventHandler(this.radioButton_depths_CheckedChanged);
            // 
            // radioButton_depth
            // 
            this.radioButton_depth.AutoSize = true;
            this.radioButton_depth.Checked = true;
            this.radioButton_depth.Location = new System.Drawing.Point(15, 22);
            this.radioButton_depth.Name = "radioButton_depth";
            this.radioButton_depth.Size = new System.Drawing.Size(71, 16);
            this.radioButton_depth.TabIndex = 0;
            this.radioButton_depth.TabStop = true;
            this.radioButton_depth.Text = "全部深度";
            this.radioButton_depth.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.numericUpDownErosion);
            this.panel1.Controls.Add(this.groupBox位值);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.groupBox均值);
            this.panel1.Controls.Add(this.numericUpDownDilationIn);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.numericUpDownDilationOut);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.numericUpDown_depthMin);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.numericUpDown_depthMax);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Location = new System.Drawing.Point(269, 19);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(582, 185);
            this.panel1.TabIndex = 34;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(90, 29);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(11, 12);
            this.label6.TabIndex = 21;
            this.label6.Text = "~";
            // 
            // _6UserControlDepth
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.textBox_depthScale);
            this.Controls.Add(this.numericUpDownDepthKen);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.buttonGetDepthScale);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dataGridViewResult);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonRun);
            this.Name = "_6UserControlDepth";
            this.Size = new System.Drawing.Size(870, 417);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownErosion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_depthMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDilationIn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDilationOut)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPercentH)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPercentL)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDepthKen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_iterations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTargetDepth)).EndInit();
            this.groupBox均值.ResumeLayout(false);
            this.groupBox均值.PerformLayout();
            this.groupBox位值.ResumeLayout(false);
            this.groupBox位值.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_depthMax)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonRun;
        private System.Windows.Forms.NumericUpDown numericUpDownErosion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewResult;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericUpDown_depthMin;
        private System.Windows.Forms.NumericUpDown numericUpDownDilationIn;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numericUpDownDilationOut;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButtonTwoPercent;
        private System.Windows.Forms.RadioButton radioButtonTwoMean;
        private System.Windows.Forms.RadioButton radioButtonOnePercent;
        private System.Windows.Forms.RadioButton radioButtonOneMean;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown numericUpDownPercentH;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown numericUpDownPercentL;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioButtonGray;
        private System.Windows.Forms.RadioButton radioButtonMatch;
        private System.Windows.Forms.Button buttonGetDepthScale;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.NumericUpDown numericUpDownDepthKen;
        private System.Windows.Forms.TextBox textBox_depthScale;
        private System.Windows.Forms.NumericUpDown numericUpDown_iterations;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.NumericUpDown numericUpDownTargetDepth;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.GroupBox groupBox均值;
        private System.Windows.Forms.GroupBox groupBox位值;
        private System.Windows.Forms.NumericUpDown numericUpDown_depthMax;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.RadioButton radioButton_depth;
        private System.Windows.Forms.RadioButton radioButton_depths;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
    }
}
