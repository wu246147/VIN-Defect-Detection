namespace sql
{
    partial class sqlForm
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
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sqlForm));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_server = new System.Windows.Forms.TextBox();
            this.textBox_database = new System.Windows.Forms.TextBox();
            this.textBox_user_id = new System.Windows.Forms.TextBox();
            this.textBox_password = new System.Windows.Forms.TextBox();
            this.buttonOpen = new System.Windows.Forms.Button();
            this.textBox_sqlQuery = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.buttonRun = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.buttonScattergram = new System.Windows.Forms.Button();
            this.buttonTrendline = new System.Windows.Forms.Button();
            this.checkBoxTiming = new System.Windows.Forms.CheckBox();
            this.checkBoxCarNum = new System.Windows.Forms.CheckBox();
            this.checkBoxVIN = new System.Windows.Forms.CheckBox();
            this.checkBoxCarKind = new System.Windows.Forms.CheckBox();
            this.checkBoxResult = new System.Windows.Forms.CheckBox();
            this.checkBoxPosition = new System.Windows.Forms.CheckBox();
            this.checkBoxVinChar = new System.Windows.Forms.CheckBox();
            this.checkBoxDefect = new System.Windows.Forms.CheckBox();
            this.textBoxTimingMin = new System.Windows.Forms.TextBox();
            this.textBoxTimingMax = new System.Windows.Forms.TextBox();
            this.textBoxCarNum = new System.Windows.Forms.TextBox();
            this.textBoxVIN = new System.Windows.Forms.TextBox();
            this.textBoxCarKind = new System.Windows.Forms.TextBox();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.textBoxPosition = new System.Windows.Forms.TextBox();
            this.textBoxVinChar = new System.Windows.Forms.TextBox();
            this.textBoxDefect = new System.Windows.Forms.TextBox();
            this.buttonGetvinSQL = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.buttonGetdataSQL = new System.Windows.Forms.Button();
            this.buttonCPK = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.textBoxLSL = new System.Windows.Forms.TextBox();
            this.textBoxC = new System.Windows.Forms.TextBox();
            this.textBoxUSL = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.labelCpk = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.labelCp = new System.Windows.Forms.Label();
            this.labelCa = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.labelDay = new System.Windows.Forms.Label();
            this.label7Day = new System.Windows.Forms.Label();
            this.label30Day = new System.Windows.Forms.Label();
            this.checkBox_sqlEnable = new System.Windows.Forms.CheckBox();
            this.checkBox_csvEnable = new System.Windows.Forms.CheckBox();
            this.numericUpDownCount = new System.Windows.Forms.NumericUpDown();
            this.label16 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCount)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(12, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "服务器地址";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(187, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "用户名";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(338, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 0;
            this.label3.Text = "密码";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(477, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 12);
            this.label4.TabIndex = 0;
            this.label4.Text = "数据库名称";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // textBox_server
            // 
            this.textBox_server.Location = new System.Drawing.Point(78, 13);
            this.textBox_server.Name = "textBox_server";
            this.textBox_server.Size = new System.Drawing.Size(100, 21);
            this.textBox_server.TabIndex = 1;
            // 
            // textBox_database
            // 
            this.textBox_database.Location = new System.Drawing.Point(543, 13);
            this.textBox_database.Name = "textBox_database";
            this.textBox_database.Size = new System.Drawing.Size(100, 21);
            this.textBox_database.TabIndex = 1;
            // 
            // textBox_user_id
            // 
            this.textBox_user_id.Location = new System.Drawing.Point(229, 13);
            this.textBox_user_id.Name = "textBox_user_id";
            this.textBox_user_id.Size = new System.Drawing.Size(100, 21);
            this.textBox_user_id.TabIndex = 1;
            // 
            // textBox_password
            // 
            this.textBox_password.Location = new System.Drawing.Point(368, 13);
            this.textBox_password.Name = "textBox_password";
            this.textBox_password.PasswordChar = '*';
            this.textBox_password.Size = new System.Drawing.Size(100, 21);
            this.textBox_password.TabIndex = 1;
            // 
            // buttonOpen
            // 
            this.buttonOpen.Location = new System.Drawing.Point(650, 11);
            this.buttonOpen.Name = "buttonOpen";
            this.buttonOpen.Size = new System.Drawing.Size(75, 23);
            this.buttonOpen.TabIndex = 2;
            this.buttonOpen.Text = "连接";
            this.buttonOpen.UseVisualStyleBackColor = true;
            this.buttonOpen.Click += new System.EventHandler(this.buttonOpen_Click);
            // 
            // textBox_sqlQuery
            // 
            this.textBox_sqlQuery.Location = new System.Drawing.Point(59, 62);
            this.textBox_sqlQuery.Multiline = true;
            this.textBox_sqlQuery.Name = "textBox_sqlQuery";
            this.textBox_sqlQuery.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox_sqlQuery.Size = new System.Drawing.Size(584, 78);
            this.textBox_sqlQuery.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(12, 65);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 12);
            this.label5.TabIndex = 0;
            this.label5.Text = "语句：";
            // 
            // buttonRun
            // 
            this.buttonRun.Location = new System.Drawing.Point(662, 84);
            this.buttonRun.Name = "buttonRun";
            this.buttonRun.Size = new System.Drawing.Size(75, 41);
            this.buttonRun.TabIndex = 2;
            this.buttonRun.Text = "执行";
            this.buttonRun.UseVisualStyleBackColor = true;
            this.buttonRun.Click += new System.EventHandler(this.buttonRun_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(15, 252);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.Size = new System.Drawing.Size(957, 397);
            this.dataGridView1.TabIndex = 5;
            // 
            // buttonScattergram
            // 
            this.buttonScattergram.Location = new System.Drawing.Point(757, 184);
            this.buttonScattergram.Name = "buttonScattergram";
            this.buttonScattergram.Size = new System.Drawing.Size(75, 41);
            this.buttonScattergram.TabIndex = 11;
            this.buttonScattergram.Text = "分布图";
            this.toolTip1.SetToolTip(this.buttonScattergram, "显示数据的分布情况\r\n（先选择数据所在列，再点击此按钮）");
            this.buttonScattergram.UseVisualStyleBackColor = true;
            this.buttonScattergram.Click += new System.EventHandler(this.buttonScattergram_Click);
            // 
            // buttonTrendline
            // 
            this.buttonTrendline.Location = new System.Drawing.Point(871, 184);
            this.buttonTrendline.Name = "buttonTrendline";
            this.buttonTrendline.Size = new System.Drawing.Size(75, 41);
            this.buttonTrendline.TabIndex = 10;
            this.buttonTrendline.Text = "趋势图";
            this.toolTip1.SetToolTip(this.buttonTrendline, "显示数据的变化趋势\r\n（先选择数据所在列，再点击此按钮）");
            this.buttonTrendline.UseVisualStyleBackColor = true;
            this.buttonTrendline.Click += new System.EventHandler(this.buttonTrendline_Click);
            // 
            // checkBoxTiming
            // 
            this.checkBoxTiming.AutoSize = true;
            this.checkBoxTiming.BackColor = System.Drawing.Color.Transparent;
            this.checkBoxTiming.Checked = true;
            this.checkBoxTiming.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxTiming.Location = new System.Drawing.Point(14, 166);
            this.checkBoxTiming.Name = "checkBoxTiming";
            this.checkBoxTiming.Size = new System.Drawing.Size(48, 16);
            this.checkBoxTiming.TabIndex = 12;
            this.checkBoxTiming.Text = "时间";
            this.checkBoxTiming.UseVisualStyleBackColor = false;
            // 
            // checkBoxCarNum
            // 
            this.checkBoxCarNum.AutoSize = true;
            this.checkBoxCarNum.Location = new System.Drawing.Point(6, 20);
            this.checkBoxCarNum.Name = "checkBoxCarNum";
            this.checkBoxCarNum.Size = new System.Drawing.Size(48, 16);
            this.checkBoxCarNum.TabIndex = 12;
            this.checkBoxCarNum.Text = "连番";
            this.checkBoxCarNum.UseVisualStyleBackColor = true;
            // 
            // checkBoxVIN
            // 
            this.checkBoxVIN.AutoSize = true;
            this.checkBoxVIN.Location = new System.Drawing.Point(64, 20);
            this.checkBoxVIN.Name = "checkBoxVIN";
            this.checkBoxVIN.Size = new System.Drawing.Size(60, 16);
            this.checkBoxVIN.TabIndex = 12;
            this.checkBoxVIN.Text = "车架号";
            this.checkBoxVIN.UseVisualStyleBackColor = true;
            // 
            // checkBoxCarKind
            // 
            this.checkBoxCarKind.AutoSize = true;
            this.checkBoxCarKind.Location = new System.Drawing.Point(198, 20);
            this.checkBoxCarKind.Name = "checkBoxCarKind";
            this.checkBoxCarKind.Size = new System.Drawing.Size(48, 16);
            this.checkBoxCarKind.TabIndex = 12;
            this.checkBoxCarKind.Text = "车种";
            this.checkBoxCarKind.UseVisualStyleBackColor = true;
            // 
            // checkBoxResult
            // 
            this.checkBoxResult.AutoSize = true;
            this.checkBoxResult.Location = new System.Drawing.Point(256, 20);
            this.checkBoxResult.Name = "checkBoxResult";
            this.checkBoxResult.Size = new System.Drawing.Size(48, 16);
            this.checkBoxResult.TabIndex = 12;
            this.checkBoxResult.Text = "结果";
            this.toolTip1.SetToolTip(this.checkBoxResult, "0表示NG，1表示OK");
            this.checkBoxResult.UseVisualStyleBackColor = true;
            // 
            // checkBoxPosition
            // 
            this.checkBoxPosition.AutoSize = true;
            this.checkBoxPosition.Location = new System.Drawing.Point(6, 20);
            this.checkBoxPosition.Name = "checkBoxPosition";
            this.checkBoxPosition.Size = new System.Drawing.Size(48, 16);
            this.checkBoxPosition.TabIndex = 12;
            this.checkBoxPosition.Text = "位置";
            this.toolTip1.SetToolTip(this.checkBoxPosition, "第几个字符，取值1~19");
            this.checkBoxPosition.UseVisualStyleBackColor = true;
            // 
            // checkBoxVinChar
            // 
            this.checkBoxVinChar.AutoSize = true;
            this.checkBoxVinChar.Location = new System.Drawing.Point(64, 20);
            this.checkBoxVinChar.Name = "checkBoxVinChar";
            this.checkBoxVinChar.Size = new System.Drawing.Size(48, 16);
            this.checkBoxVinChar.TabIndex = 12;
            this.checkBoxVinChar.Text = "字符";
            this.checkBoxVinChar.UseVisualStyleBackColor = true;
            // 
            // checkBoxDefect
            // 
            this.checkBoxDefect.AutoSize = true;
            this.checkBoxDefect.Location = new System.Drawing.Point(122, 20);
            this.checkBoxDefect.Name = "checkBoxDefect";
            this.checkBoxDefect.Size = new System.Drawing.Size(48, 16);
            this.checkBoxDefect.TabIndex = 12;
            this.checkBoxDefect.Text = "缺陷";
            this.toolTip1.SetToolTip(this.checkBoxDefect, "0表示NG，1表示OK");
            this.checkBoxDefect.UseVisualStyleBackColor = true;
            // 
            // textBoxTimingMin
            // 
            this.textBoxTimingMin.Location = new System.Drawing.Point(15, 188);
            this.textBoxTimingMin.Name = "textBoxTimingMin";
            this.textBoxTimingMin.Size = new System.Drawing.Size(124, 21);
            this.textBoxTimingMin.TabIndex = 1;
            this.textBoxTimingMin.Text = "2022-07-17 07:07:07";
            this.toolTip1.SetToolTip(this.textBoxTimingMin, "查询的起始时间，留空则视为不限制");
            // 
            // textBoxTimingMax
            // 
            this.textBoxTimingMax.Location = new System.Drawing.Point(14, 215);
            this.textBoxTimingMax.Name = "textBoxTimingMax";
            this.textBoxTimingMax.Size = new System.Drawing.Size(124, 21);
            this.textBoxTimingMax.TabIndex = 1;
            this.textBoxTimingMax.Text = "2022-08-18 18:18:18";
            this.toolTip1.SetToolTip(this.textBoxTimingMax, "查询的终止时间，留空则视为不限制");
            // 
            // textBoxCarNum
            // 
            this.textBoxCarNum.Location = new System.Drawing.Point(6, 42);
            this.textBoxCarNum.Name = "textBoxCarNum";
            this.textBoxCarNum.Size = new System.Drawing.Size(48, 21);
            this.textBoxCarNum.TabIndex = 1;
            this.textBoxCarNum.Text = "0";
            // 
            // textBoxVIN
            // 
            this.textBoxVIN.Location = new System.Drawing.Point(64, 42);
            this.textBoxVIN.MaxLength = 19;
            this.textBoxVIN.Name = "textBoxVIN";
            this.textBoxVIN.Size = new System.Drawing.Size(124, 21);
            this.textBoxVIN.TabIndex = 1;
            // 
            // textBoxCarKind
            // 
            this.textBoxCarKind.Location = new System.Drawing.Point(198, 42);
            this.textBoxCarKind.Name = "textBoxCarKind";
            this.textBoxCarKind.Size = new System.Drawing.Size(48, 21);
            this.textBoxCarKind.TabIndex = 1;
            // 
            // textBoxResult
            // 
            this.textBoxResult.Location = new System.Drawing.Point(256, 42);
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.Size = new System.Drawing.Size(48, 21);
            this.textBoxResult.TabIndex = 1;
            this.textBoxResult.Text = "1";
            this.toolTip1.SetToolTip(this.textBoxResult, "0表示NG，1表示OK");
            // 
            // textBoxPosition
            // 
            this.textBoxPosition.Location = new System.Drawing.Point(6, 42);
            this.textBoxPosition.Name = "textBoxPosition";
            this.textBoxPosition.Size = new System.Drawing.Size(48, 21);
            this.textBoxPosition.TabIndex = 1;
            this.textBoxPosition.Text = "1";
            this.toolTip1.SetToolTip(this.textBoxPosition, "第几个字符，取值1~19");
            // 
            // textBoxVinChar
            // 
            this.textBoxVinChar.Location = new System.Drawing.Point(64, 42);
            this.textBoxVinChar.Name = "textBoxVinChar";
            this.textBoxVinChar.Size = new System.Drawing.Size(48, 21);
            this.textBoxVinChar.TabIndex = 1;
            this.textBoxVinChar.Text = "0";
            // 
            // textBoxDefect
            // 
            this.textBoxDefect.Location = new System.Drawing.Point(122, 42);
            this.textBoxDefect.Name = "textBoxDefect";
            this.textBoxDefect.Size = new System.Drawing.Size(48, 21);
            this.textBoxDefect.TabIndex = 1;
            this.textBoxDefect.Text = "1";
            this.toolTip1.SetToolTip(this.textBoxDefect, "0表示NG，1表示OK");
            // 
            // buttonGetvinSQL
            // 
            this.buttonGetvinSQL.Location = new System.Drawing.Point(229, 71);
            this.buttonGetvinSQL.Name = "buttonGetvinSQL";
            this.buttonGetvinSQL.Size = new System.Drawing.Size(75, 23);
            this.buttonGetvinSQL.TabIndex = 13;
            this.buttonGetvinSQL.Text = "生成语句";
            this.toolTip1.SetToolTip(this.buttonGetvinSQL, "仅生成查询vin表的语句");
            this.buttonGetvinSQL.UseVisualStyleBackColor = true;
            this.buttonGetvinSQL.Click += new System.EventHandler(this.buttonGetvinSQL_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.checkBoxCarNum);
            this.groupBox1.Controls.Add(this.buttonGetvinSQL);
            this.groupBox1.Controls.Add(this.textBoxVIN);
            this.groupBox1.Controls.Add(this.textBoxCarNum);
            this.groupBox1.Controls.Add(this.textBoxCarKind);
            this.groupBox1.Controls.Add(this.textBoxResult);
            this.groupBox1.Controls.Add(this.checkBoxResult);
            this.groupBox1.Controls.Add(this.checkBoxVIN);
            this.groupBox1.Controls.Add(this.checkBoxCarKind);
            this.groupBox1.Location = new System.Drawing.Point(145, 146);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(312, 100);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "车辆筛选";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.checkBoxDefect);
            this.groupBox2.Controls.Add(this.buttonGetdataSQL);
            this.groupBox2.Controls.Add(this.textBoxPosition);
            this.groupBox2.Controls.Add(this.textBoxVinChar);
            this.groupBox2.Controls.Add(this.checkBoxVinChar);
            this.groupBox2.Controls.Add(this.textBoxDefect);
            this.groupBox2.Controls.Add(this.checkBoxPosition);
            this.groupBox2.Location = new System.Drawing.Point(463, 146);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(180, 100);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "字符筛选";
            // 
            // buttonGetdataSQL
            // 
            this.buttonGetdataSQL.Location = new System.Drawing.Point(95, 71);
            this.buttonGetdataSQL.Name = "buttonGetdataSQL";
            this.buttonGetdataSQL.Size = new System.Drawing.Size(75, 23);
            this.buttonGetdataSQL.TabIndex = 13;
            this.buttonGetdataSQL.Text = "生成语句";
            this.toolTip1.SetToolTip(this.buttonGetdataSQL, "仅生成查询cardata表的语句");
            this.buttonGetdataSQL.UseVisualStyleBackColor = true;
            this.buttonGetdataSQL.Click += new System.EventHandler(this.buttonGetdataSQL_Click);
            // 
            // buttonCPK
            // 
            this.buttonCPK.Location = new System.Drawing.Point(114, 90);
            this.buttonCPK.Name = "buttonCPK";
            this.buttonCPK.Size = new System.Drawing.Size(75, 23);
            this.buttonCPK.TabIndex = 54;
            this.buttonCPK.Text = "计算";
            this.toolTip1.SetToolTip(this.buttonCPK, "计算所选数据列的Ca、Cp、Cpk值\r\n（先选择数据所在列，并填写上(下)限值，标准值，再点击此按钮）");
            this.buttonCPK.UseVisualStyleBackColor = true;
            this.buttonCPK.Click += new System.EventHandler(this.buttonCPK_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 62);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 12);
            this.label6.TabIndex = 51;
            this.label6.Text = "标准值";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 96);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 12);
            this.label7.TabIndex = 52;
            this.label7.Text = "下限值";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 28);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(41, 12);
            this.label8.TabIndex = 53;
            this.label8.Text = "上限值";
            // 
            // textBoxLSL
            // 
            this.textBoxLSL.Location = new System.Drawing.Point(53, 92);
            this.textBoxLSL.Name = "textBoxLSL";
            this.textBoxLSL.Size = new System.Drawing.Size(49, 21);
            this.textBoxLSL.TabIndex = 50;
            // 
            // textBoxC
            // 
            this.textBoxC.Location = new System.Drawing.Point(53, 58);
            this.textBoxC.Name = "textBoxC";
            this.textBoxC.Size = new System.Drawing.Size(49, 21);
            this.textBoxC.TabIndex = 49;
            // 
            // textBoxUSL
            // 
            this.textBoxUSL.Location = new System.Drawing.Point(53, 24);
            this.textBoxUSL.Name = "textBoxUSL";
            this.textBoxUSL.Size = new System.Drawing.Size(49, 21);
            this.textBoxUSL.TabIndex = 48;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(112, 68);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(29, 12);
            this.label9.TabIndex = 42;
            this.label9.Text = "Cpk:";
            this.toolTip1.SetToolTip(this.label9, "制程能力指数：是一种表示制程水平高低的方便方法，\r\n其实质作用是反映制程合格率的高低。\r\n计算公式：Cpk=Cp*(1-|Ca|)");
            // 
            // labelCpk
            // 
            this.labelCpk.AutoSize = true;
            this.labelCpk.Location = new System.Drawing.Point(147, 68);
            this.labelCpk.Name = "labelCpk";
            this.labelCpk.Size = new System.Drawing.Size(17, 12);
            this.labelCpk.TabIndex = 43;
            this.labelCpk.Text = "--";
            this.toolTip1.SetToolTip(this.labelCpk, "等级    等级标准\r\n A+：   1.67≤Cpk\r\n  A：    1.33≤Cpk<1.67\r\n  B：    1.0≤Cpk<1.33\r\n  C：   " +
        " 0.67≤Cpk<1.0\r\n  D：    Cpk<0.67\r\n");
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(112, 47);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(23, 12);
            this.label10.TabIndex = 44;
            this.label10.Text = "Cp:";
            this.toolTip1.SetToolTip(this.label10, "制程精密度：衡量规格公差宽度和制程变异宽度的比例。\r\n计算公式：Cp=(上限值-下限值)/(6*标准差)\r\n没有上限值时：Cp=(平均值-下限值)/(3*标准差)" +
        "\r\n没有下限值时：Cp=(上限值-平均值)/(3*标准差)");
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(112, 26);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(23, 12);
            this.label11.TabIndex = 45;
            this.label11.Text = "Ca:";
            this.toolTip1.SetToolTip(this.label11, "制程准确度：衡量实际平均值和规格中心值的一致性。\r\n计算公式：Ca=(平均值-标准值)/((上限值-下限值)/2)");
            // 
            // labelCp
            // 
            this.labelCp.AutoSize = true;
            this.labelCp.Location = new System.Drawing.Point(141, 47);
            this.labelCp.Name = "labelCp";
            this.labelCp.Size = new System.Drawing.Size(17, 12);
            this.labelCp.TabIndex = 46;
            this.labelCp.Text = "--";
            this.toolTip1.SetToolTip(this.labelCp, "等级    等级标准\r\n A+：   1.67≤Cp\r\n  A：    1.33≤Cp<1.67\r\n  B：    1.0≤Cp<1.33\r\n  C：    0." +
        "67≤Cp<1.0\r\n  D：    Cp<0.67\r\n");
            // 
            // labelCa
            // 
            this.labelCa.AutoSize = true;
            this.labelCa.Location = new System.Drawing.Point(141, 29);
            this.labelCa.Name = "labelCa";
            this.labelCa.Size = new System.Drawing.Size(17, 12);
            this.labelCa.TabIndex = 47;
            this.labelCa.Text = "--";
            this.toolTip1.SetToolTip(this.labelCa, "等级    等级标准\r\n  A：    |Ca|<12.5%\r\n  B：    12.5%<|Ca|<25%\r\n  C：    25%<|Ca|<50%\r\n  D" +
        "：    50%<|Ca|");
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.buttonCPK);
            this.groupBox3.Controls.Add(this.labelCa);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.labelCp);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.textBoxLSL);
            this.groupBox3.Controls.Add(this.labelCpk);
            this.groupBox3.Controls.Add(this.textBoxC);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.textBoxUSL);
            this.groupBox3.Location = new System.Drawing.Point(757, 12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(215, 135);
            this.groupBox3.TabIndex = 55;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "计算";
            // 
            // toolTip1
            // 
            this.toolTip1.AutoPopDelay = 10000;
            this.toolTip1.InitialDelay = 500;
            this.toolTip1.ReshowDelay = 100;
            // 
            // labelDay
            // 
            this.labelDay.AutoSize = true;
            this.labelDay.BackColor = System.Drawing.Color.Transparent;
            this.labelDay.Location = new System.Drawing.Point(68, 168);
            this.labelDay.Name = "labelDay";
            this.labelDay.Size = new System.Drawing.Size(17, 12);
            this.labelDay.TabIndex = 56;
            this.labelDay.Text = "日";
            this.toolTip1.SetToolTip(this.labelDay, "将时间修改为近一天");
            this.labelDay.Click += new System.EventHandler(this.labelDay_Click);
            // 
            // label7Day
            // 
            this.label7Day.AutoSize = true;
            this.label7Day.BackColor = System.Drawing.Color.Transparent;
            this.label7Day.Location = new System.Drawing.Point(91, 168);
            this.label7Day.Name = "label7Day";
            this.label7Day.Size = new System.Drawing.Size(17, 12);
            this.label7Day.TabIndex = 56;
            this.label7Day.Text = "周";
            this.toolTip1.SetToolTip(this.label7Day, "将时间修改为近一周");
            this.label7Day.Click += new System.EventHandler(this.label7Day_Click);
            // 
            // label30Day
            // 
            this.label30Day.AutoSize = true;
            this.label30Day.BackColor = System.Drawing.Color.Transparent;
            this.label30Day.Location = new System.Drawing.Point(114, 168);
            this.label30Day.Name = "label30Day";
            this.label30Day.Size = new System.Drawing.Size(17, 12);
            this.label30Day.TabIndex = 56;
            this.label30Day.Text = "月";
            this.toolTip1.SetToolTip(this.label30Day, "将时间修改为近一月");
            this.label30Day.Click += new System.EventHandler(this.label30Day_Click);
            // 
            // checkBox_sqlEnable
            // 
            this.checkBox_sqlEnable.AutoSize = true;
            this.checkBox_sqlEnable.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_sqlEnable.Location = new System.Drawing.Point(14, 40);
            this.checkBox_sqlEnable.Name = "checkBox_sqlEnable";
            this.checkBox_sqlEnable.Size = new System.Drawing.Size(84, 16);
            this.checkBox_sqlEnable.TabIndex = 57;
            this.checkBox_sqlEnable.Text = "数据库存取";
            this.checkBox_sqlEnable.UseVisualStyleBackColor = false;
            // 
            // checkBox_csvEnable
            // 
            this.checkBox_csvEnable.AutoSize = true;
            this.checkBox_csvEnable.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_csvEnable.Location = new System.Drawing.Point(104, 40);
            this.checkBox_csvEnable.Name = "checkBox_csvEnable";
            this.checkBox_csvEnable.Size = new System.Drawing.Size(66, 16);
            this.checkBox_csvEnable.TabIndex = 57;
            this.checkBox_csvEnable.Text = "CSV存取";
            this.checkBox_csvEnable.UseVisualStyleBackColor = false;
            // 
            // numericUpDownCount
            // 
            this.numericUpDownCount.Location = new System.Drawing.Point(651, 161);
            this.numericUpDownCount.Maximum = new decimal(new int[] {
            -727379968,
            232,
            0,
            0});
            this.numericUpDownCount.Name = "numericUpDownCount";
            this.numericUpDownCount.Size = new System.Drawing.Size(63, 21);
            this.numericUpDownCount.TabIndex = 97;
            this.numericUpDownCount.Value = new decimal(new int[] {
            75000,
            0,
            0,
            0});
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Location = new System.Drawing.Point(649, 146);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(65, 12);
            this.label16.TabIndex = 96;
            this.label16.Text = "数量限制：";
            // 
            // sqlForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.numericUpDownCount);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.checkBox_csvEnable);
            this.Controls.Add(this.checkBox_sqlEnable);
            this.Controls.Add(this.label30Day);
            this.Controls.Add(this.label7Day);
            this.Controls.Add(this.labelDay);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.checkBoxTiming);
            this.Controls.Add(this.buttonScattergram);
            this.Controls.Add(this.buttonTrendline);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.buttonRun);
            this.Controls.Add(this.buttonOpen);
            this.Controls.Add(this.textBox_password);
            this.Controls.Add(this.textBox_user_id);
            this.Controls.Add(this.textBoxTimingMax);
            this.Controls.Add(this.textBoxTimingMin);
            this.Controls.Add(this.textBox_database);
            this.Controls.Add(this.textBox_sqlQuery);
            this.Controls.Add(this.textBox_server);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "sqlForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SqlForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.sqlForm_FormClosing);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.sqlForm_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_server;
        private System.Windows.Forms.TextBox textBox_database;
        private System.Windows.Forms.TextBox textBox_user_id;
        private System.Windows.Forms.TextBox textBox_password;
        private System.Windows.Forms.Button buttonOpen;
        private System.Windows.Forms.TextBox textBox_sqlQuery;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button buttonRun;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonScattergram;
        private System.Windows.Forms.Button buttonTrendline;
        private System.Windows.Forms.CheckBox checkBoxTiming;
        private System.Windows.Forms.CheckBox checkBoxCarNum;
        private System.Windows.Forms.CheckBox checkBoxVIN;
        private System.Windows.Forms.CheckBox checkBoxCarKind;
        private System.Windows.Forms.CheckBox checkBoxResult;
        private System.Windows.Forms.CheckBox checkBoxPosition;
        private System.Windows.Forms.CheckBox checkBoxVinChar;
        private System.Windows.Forms.CheckBox checkBoxDefect;
        private System.Windows.Forms.TextBox textBoxTimingMin;
        private System.Windows.Forms.TextBox textBoxTimingMax;
        private System.Windows.Forms.TextBox textBoxCarNum;
        private System.Windows.Forms.TextBox textBoxVIN;
        private System.Windows.Forms.TextBox textBoxCarKind;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.TextBox textBoxPosition;
        private System.Windows.Forms.TextBox textBoxVinChar;
        private System.Windows.Forms.TextBox textBoxDefect;
        private System.Windows.Forms.Button buttonGetvinSQL;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button buttonGetdataSQL;
        private System.Windows.Forms.Button buttonCPK;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBoxLSL;
        private System.Windows.Forms.TextBox textBoxC;
        private System.Windows.Forms.TextBox textBoxUSL;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label labelCpk;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label labelCp;
        private System.Windows.Forms.Label labelCa;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label labelDay;
        private System.Windows.Forms.Label label7Day;
        private System.Windows.Forms.Label label30Day;
        private System.Windows.Forms.CheckBox checkBox_sqlEnable;
        private System.Windows.Forms.CheckBox checkBox_csvEnable;
        private System.Windows.Forms.NumericUpDown numericUpDownCount;
        private System.Windows.Forms.Label label16;
    }
}

