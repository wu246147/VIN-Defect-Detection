namespace VisionLin
{
    partial class _1UserControlAdjust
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
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDown_mean = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.buttonShowRectangle = new System.Windows.Forms.Button();
            this.buttonDrawLine = new System.Windows.Forms.Button();
            this.buttonRun = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.numericUpDownColumn2 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownRow2 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownColumn1 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownRow1 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_Median = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.buttonSaveImage = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.trackBarMax = new System.Windows.Forms.TrackBar();
            this.trackBarMin = new System.Windows.Forms.TrackBar();
            this.numericUpDownMin = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownMax = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.checkBoxIsRow = new System.Windows.Forms.CheckBox();
            this.numericUpDownZeroPlane = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.numericUpDownMaxPlane = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.numericUpDown_定位矫正半宽 = new System.Windows.Forms.NumericUpDown();
            this.textBox_定位矫正标志符 = new System.Windows.Forms.TextBox();
            this.checkBox_自动定位矫正 = new System.Windows.Forms.CheckBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.numericUpDown_矫正半高 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_图像半高 = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_mean)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownColumn2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRow2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownColumn1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRow1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Median)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownZeroPlane)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxPlane)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_定位矫正半宽)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_矫正半高)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_图像半高)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(69, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 12);
            this.label1.TabIndex = 14;
            this.label1.Text = "均值滤波（仅用于取矫正数据）：";
            // 
            // numericUpDown_mean
            // 
            this.numericUpDown_mean.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericUpDown_mean.Location = new System.Drawing.Point(260, 64);
            this.numericUpDown_mean.Maximum = new decimal(new int[] {
            1111,
            0,
            0,
            0});
            this.numericUpDown_mean.Name = "numericUpDown_mean";
            this.numericUpDown_mean.Size = new System.Drawing.Size(59, 21);
            this.numericUpDown_mean.TabIndex = 15;
            this.numericUpDown_mean.Value = new decimal(new int[] {
            27,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 12);
            this.label2.TabIndex = 16;
            this.label2.Text = "横坐标1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(166, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 12);
            this.label3.TabIndex = 16;
            this.label3.Text = "横坐标2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 55);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 12);
            this.label4.TabIndex = 16;
            this.label4.Text = "纵坐标1";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(166, 55);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 12);
            this.label5.TabIndex = 16;
            this.label5.Text = "纵坐标2";
            // 
            // buttonShowRectangle
            // 
            this.buttonShowRectangle.Image = global::VisionLin.Properties.Resources.show;
            this.buttonShowRectangle.Location = new System.Drawing.Point(564, 181);
            this.buttonShowRectangle.Name = "buttonShowRectangle";
            this.buttonShowRectangle.Size = new System.Drawing.Size(100, 43);
            this.buttonShowRectangle.TabIndex = 19;
            this.buttonShowRectangle.Text = " 显示矩形";
            this.buttonShowRectangle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonShowRectangle.UseVisualStyleBackColor = true;
            this.buttonShowRectangle.Click += new System.EventHandler(this.buttonShowRectangle_Click);
            // 
            // buttonDrawLine
            // 
            this.buttonDrawLine.Image = global::VisionLin.Properties.Resources.AOI;
            this.buttonDrawLine.Location = new System.Drawing.Point(439, 181);
            this.buttonDrawLine.Name = "buttonDrawLine";
            this.buttonDrawLine.Size = new System.Drawing.Size(100, 43);
            this.buttonDrawLine.TabIndex = 18;
            this.buttonDrawLine.Text = " 绘制直线";
            this.buttonDrawLine.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonDrawLine.UseVisualStyleBackColor = true;
            this.buttonDrawLine.Click += new System.EventHandler(this.buttonDrawRectangle_Click);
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
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.numericUpDownColumn2);
            this.groupBox1.Controls.Add(this.numericUpDownRow2);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.numericUpDownColumn1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.numericUpDownRow1);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(32, 151);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(321, 89);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "直线坐标";
            // 
            // numericUpDownColumn2
            // 
            this.numericUpDownColumn2.Location = new System.Drawing.Point(215, 25);
            this.numericUpDownColumn2.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numericUpDownColumn2.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.numericUpDownColumn2.Name = "numericUpDownColumn2";
            this.numericUpDownColumn2.Size = new System.Drawing.Size(90, 21);
            this.numericUpDownColumn2.TabIndex = 21;
            // 
            // numericUpDownRow2
            // 
            this.numericUpDownRow2.Location = new System.Drawing.Point(215, 52);
            this.numericUpDownRow2.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numericUpDownRow2.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.numericUpDownRow2.Name = "numericUpDownRow2";
            this.numericUpDownRow2.Size = new System.Drawing.Size(90, 21);
            this.numericUpDownRow2.TabIndex = 21;
            // 
            // numericUpDownColumn1
            // 
            this.numericUpDownColumn1.Location = new System.Drawing.Point(61, 25);
            this.numericUpDownColumn1.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numericUpDownColumn1.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.numericUpDownColumn1.Name = "numericUpDownColumn1";
            this.numericUpDownColumn1.Size = new System.Drawing.Size(90, 21);
            this.numericUpDownColumn1.TabIndex = 21;
            // 
            // numericUpDownRow1
            // 
            this.numericUpDownRow1.Location = new System.Drawing.Point(61, 52);
            this.numericUpDownRow1.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numericUpDownRow1.Minimum = new decimal(new int[] {
            9999999,
            0,
            0,
            -2147483648});
            this.numericUpDownRow1.Name = "numericUpDownRow1";
            this.numericUpDownRow1.Size = new System.Drawing.Size(90, 21);
            this.numericUpDownRow1.TabIndex = 21;
            // 
            // numericUpDown_Median
            // 
            this.numericUpDown_Median.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numericUpDown_Median.Location = new System.Drawing.Point(260, 103);
            this.numericUpDown_Median.Name = "numericUpDown_Median";
            this.numericUpDown_Median.Size = new System.Drawing.Size(59, 21);
            this.numericUpDown_Median.TabIndex = 22;
            this.numericUpDown_Median.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(180, 107);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 12);
            this.label6.TabIndex = 21;
            this.label6.Text = "中值滤波：";
            // 
            // buttonSaveImage
            // 
            this.buttonSaveImage.Location = new System.Drawing.Point(689, 181);
            this.buttonSaveImage.Name = "buttonSaveImage";
            this.buttonSaveImage.Size = new System.Drawing.Size(100, 43);
            this.buttonSaveImage.TabIndex = 27;
            this.buttonSaveImage.Text = "保存矫正图片";
            this.buttonSaveImage.UseVisualStyleBackColor = true;
            this.buttonSaveImage.Click += new System.EventHandler(this.buttonSaveImage_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.trackBarMax);
            this.groupBox2.Controls.Add(this.trackBarMin);
            this.groupBox2.Controls.Add(this.numericUpDownMin);
            this.groupBox2.Controls.Add(this.numericUpDownMax);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Location = new System.Drawing.Point(391, 67);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(447, 97);
            this.groupBox2.TabIndex = 35;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "显示缩放";
            // 
            // trackBarMax
            // 
            this.trackBarMax.BackColor = System.Drawing.SystemColors.Control;
            this.trackBarMax.Location = new System.Drawing.Point(79, 45);
            this.trackBarMax.Maximum = 65535;
            this.trackBarMax.Name = "trackBarMax";
            this.trackBarMax.Size = new System.Drawing.Size(290, 45);
            this.trackBarMax.TabIndex = 33;
            this.trackBarMax.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
            this.trackBarMax.Value = 65535;
            this.trackBarMax.ValueChanged += new System.EventHandler(this.trackBarMax_ValueChanged);
            // 
            // trackBarMin
            // 
            this.trackBarMin.BackColor = System.Drawing.SystemColors.Control;
            this.trackBarMin.Location = new System.Drawing.Point(79, 24);
            this.trackBarMin.Maximum = 65535;
            this.trackBarMin.Name = "trackBarMin";
            this.trackBarMin.Size = new System.Drawing.Size(290, 45);
            this.trackBarMin.TabIndex = 32;
            this.trackBarMin.ValueChanged += new System.EventHandler(this.trackBarMin_ValueChanged);
            // 
            // numericUpDownMin
            // 
            this.numericUpDownMin.Location = new System.Drawing.Point(375, 26);
            this.numericUpDownMin.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDownMin.Name = "numericUpDownMin";
            this.numericUpDownMin.Size = new System.Drawing.Size(53, 21);
            this.numericUpDownMin.TabIndex = 28;
            this.numericUpDownMin.ValueChanged += new System.EventHandler(this.numericUpDownMin_ValueChanged);
            // 
            // numericUpDownMax
            // 
            this.numericUpDownMax.Location = new System.Drawing.Point(375, 55);
            this.numericUpDownMax.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDownMax.Name = "numericUpDownMax";
            this.numericUpDownMax.Size = new System.Drawing.Size(53, 21);
            this.numericUpDownMax.TabIndex = 29;
            this.numericUpDownMax.Value = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDownMax.ValueChanged += new System.EventHandler(this.numericUpDownMax_ValueChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 57);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 12);
            this.label8.TabIndex = 30;
            this.label8.Text = "阈值下限";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(20, 28);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 12);
            this.label9.TabIndex = 31;
            this.label9.Text = "阈值上限";
            // 
            // checkBoxIsRow
            // 
            this.checkBoxIsRow.AutoSize = true;
            this.checkBoxIsRow.Location = new System.Drawing.Point(68, 296);
            this.checkBoxIsRow.Name = "checkBoxIsRow";
            this.checkBoxIsRow.Size = new System.Drawing.Size(72, 16);
            this.checkBoxIsRow.TabIndex = 36;
            this.checkBoxIsRow.Text = "纵向矫平";
            this.checkBoxIsRow.UseVisualStyleBackColor = true;
            // 
            // numericUpDownZeroPlane
            // 
            this.numericUpDownZeroPlane.Location = new System.Drawing.Point(264, 281);
            this.numericUpDownZeroPlane.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDownZeroPlane.Name = "numericUpDownZeroPlane";
            this.numericUpDownZeroPlane.Size = new System.Drawing.Size(73, 21);
            this.numericUpDownZeroPlane.TabIndex = 23;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(157, 283);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 12);
            this.label10.TabIndex = 24;
            this.label10.Text = "基准零面灰度值：";
            // 
            // numericUpDownMaxPlane
            // 
            this.numericUpDownMaxPlane.Location = new System.Drawing.Point(264, 308);
            this.numericUpDownMaxPlane.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDownMaxPlane.Name = "numericUpDownMaxPlane";
            this.numericUpDownMaxPlane.Size = new System.Drawing.Size(73, 21);
            this.numericUpDownMaxPlane.TabIndex = 23;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(157, 310);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(101, 12);
            this.label11.TabIndex = 24;
            this.label11.Text = "最大限位灰度值：";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(580, 310);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(89, 12);
            this.label14.TabIndex = 61;
            this.label14.Text = "定位矫正半宽：";
            // 
            // numericUpDown_定位矫正半宽
            // 
            this.numericUpDown_定位矫正半宽.Location = new System.Drawing.Point(675, 306);
            this.numericUpDown_定位矫正半宽.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numericUpDown_定位矫正半宽.Name = "numericUpDown_定位矫正半宽";
            this.numericUpDown_定位矫正半宽.Size = new System.Drawing.Size(55, 21);
            this.numericUpDown_定位矫正半宽.TabIndex = 60;
            // 
            // textBox_定位矫正标志符
            // 
            this.textBox_定位矫正标志符.Location = new System.Drawing.Point(688, 279);
            this.textBox_定位矫正标志符.MaxLength = 1;
            this.textBox_定位矫正标志符.Name = "textBox_定位矫正标志符";
            this.textBox_定位矫正标志符.Size = new System.Drawing.Size(20, 21);
            this.textBox_定位矫正标志符.TabIndex = 59;
            this.textBox_定位矫正标志符.Text = "~";
            // 
            // checkBox_自动定位矫正
            // 
            this.checkBox_自动定位矫正.AutoSize = true;
            this.checkBox_自动定位矫正.Location = new System.Drawing.Point(582, 254);
            this.checkBox_自动定位矫正.Name = "checkBox_自动定位矫正";
            this.checkBox_自动定位矫正.Size = new System.Drawing.Size(96, 16);
            this.checkBox_自动定位矫正.TabIndex = 58;
            this.checkBox_自动定位矫正.Text = "自动定位矫正";
            this.checkBox_自动定位矫正.UseVisualStyleBackColor = true;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(399, 310);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(65, 12);
            this.label15.TabIndex = 56;
            this.label15.Text = "图像半高：";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(399, 283);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(65, 12);
            this.label12.TabIndex = 57;
            this.label12.Text = "矫正半高：";
            // 
            // numericUpDown_矫正半高
            // 
            this.numericUpDown_矫正半高.Location = new System.Drawing.Point(470, 279);
            this.numericUpDown_矫正半高.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numericUpDown_矫正半高.Name = "numericUpDown_矫正半高";
            this.numericUpDown_矫正半高.Size = new System.Drawing.Size(55, 21);
            this.numericUpDown_矫正半高.TabIndex = 54;
            // 
            // numericUpDown_图像半高
            // 
            this.numericUpDown_图像半高.Location = new System.Drawing.Point(470, 306);
            this.numericUpDown_图像半高.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numericUpDown_图像半高.Name = "numericUpDown_图像半高";
            this.numericUpDown_图像半高.Size = new System.Drawing.Size(55, 21);
            this.numericUpDown_图像半高.TabIndex = 55;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label13.Location = new System.Drawing.Point(580, 283);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(101, 12);
            this.label13.TabIndex = 53;
            this.label13.Text = "定位矫正标志符：";
            // 
            // UserControlAdjust
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label14);
            this.Controls.Add(this.numericUpDown_定位矫正半宽);
            this.Controls.Add(this.textBox_定位矫正标志符);
            this.Controls.Add(this.checkBox_自动定位矫正);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.numericUpDown_矫正半高);
            this.Controls.Add(this.numericUpDown_图像半高);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.checkBoxIsRow);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.buttonSaveImage);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.numericUpDownMaxPlane);
            this.Controls.Add(this.numericUpDownZeroPlane);
            this.Controls.Add(this.numericUpDown_Median);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttonShowRectangle);
            this.Controls.Add(this.buttonDrawLine);
            this.Controls.Add(this.numericUpDown_mean);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonRun);
            this.Name = "UserControlAdjust";
            this.Size = new System.Drawing.Size(870, 417);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_mean)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownColumn2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRow2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownColumn1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRow1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Median)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownZeroPlane)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxPlane)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_定位矫正半宽)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_矫正半高)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_图像半高)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonRun;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDown_mean;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button buttonDrawLine;
        private System.Windows.Forms.Button buttonShowRectangle;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.NumericUpDown numericUpDownColumn2;
        private System.Windows.Forms.NumericUpDown numericUpDownRow2;
        private System.Windows.Forms.NumericUpDown numericUpDownColumn1;
        private System.Windows.Forms.NumericUpDown numericUpDownRow1;
        private System.Windows.Forms.NumericUpDown numericUpDown_Median;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button buttonSaveImage;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TrackBar trackBarMax;
        private System.Windows.Forms.TrackBar trackBarMin;
        private System.Windows.Forms.NumericUpDown numericUpDownMin;
        private System.Windows.Forms.NumericUpDown numericUpDownMax;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox checkBoxIsRow;
        private System.Windows.Forms.NumericUpDown numericUpDownZeroPlane;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown numericUpDownMaxPlane;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown numericUpDown_定位矫正半宽;
        private System.Windows.Forms.TextBox textBox_定位矫正标志符;
        private System.Windows.Forms.CheckBox checkBox_自动定位矫正;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown numericUpDown_矫正半高;
        private System.Windows.Forms.NumericUpDown numericUpDown_图像半高;
        private System.Windows.Forms.Label label13;
    }
}
