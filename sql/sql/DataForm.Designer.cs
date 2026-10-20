namespace sql
{
    partial class DataForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DataForm));
            this.label30Day = new System.Windows.Forms.Label();
            this.label7Day = new System.Windows.Forms.Label();
            this.labelDay = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkBoxCarNum = new System.Windows.Forms.CheckBox();
            this.textBoxVIN = new System.Windows.Forms.TextBox();
            this.textBoxCarNum = new System.Windows.Forms.TextBox();
            this.textBoxCarKind = new System.Windows.Forms.TextBox();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.checkBoxResult = new System.Windows.Forms.CheckBox();
            this.checkBoxVIN = new System.Windows.Forms.CheckBox();
            this.checkBoxCarKind = new System.Windows.Forms.CheckBox();
            this.buttonGetvinSQL = new System.Windows.Forms.Button();
            this.checkBoxTiming = new System.Windows.Forms.CheckBox();
            this.textBoxTimingMax = new System.Windows.Forms.TextBox();
            this.textBoxTimingMin = new System.Windows.Forms.TextBox();
            this.dataGridViewList = new System.Windows.Forms.DataGridView();
            this.dataGridViewResult = new System.Windows.Forms.DataGridView();
            this.label_levelness = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label_lengthAll = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label_angleAll = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label_yAll = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label_xAll = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label_time = new System.Windows.Forms.Label();
            this.label_carNum = new System.Windows.Forms.Label();
            this.label_VIN = new System.Windows.Forms.Label();
            this.label_carKind = new System.Windows.Forms.Label();
            this.label_result = new System.Windows.Forms.Label();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonOpen = new System.Windows.Forms.Button();
            this.textBox_password = new System.Windows.Forms.TextBox();
            this.textBox_user_id = new System.Windows.Forms.TextBox();
            this.textBox_database = new System.Windows.Forms.TextBox();
            this.textBox_server = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.labelTip = new System.Windows.Forms.Label();
            this.label时间 = new System.Windows.Forms.Label();
            this.numericUpDownCount = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.label_levelnessRange = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label_lengthAllRange = new System.Windows.Forms.Label();
            this.label_angleAllRange = new System.Windows.Forms.Label();
            this.label_yAllRange = new System.Windows.Forms.Label();
            this.label_xAllRange = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label_name = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCount)).BeginInit();
            this.SuspendLayout();
            // 
            // label30Day
            // 
            this.label30Day.AutoSize = true;
            this.label30Day.BackColor = System.Drawing.Color.Transparent;
            this.label30Day.Location = new System.Drawing.Point(612, 54);
            this.label30Day.Name = "label30Day";
            this.label30Day.Size = new System.Drawing.Size(17, 12);
            this.label30Day.TabIndex = 61;
            this.label30Day.Text = "月";
            this.label30Day.Click += new System.EventHandler(this.label30Day_Click);
            // 
            // label7Day
            // 
            this.label7Day.AutoSize = true;
            this.label7Day.BackColor = System.Drawing.Color.Transparent;
            this.label7Day.Location = new System.Drawing.Point(589, 54);
            this.label7Day.Name = "label7Day";
            this.label7Day.Size = new System.Drawing.Size(17, 12);
            this.label7Day.TabIndex = 62;
            this.label7Day.Text = "周";
            this.label7Day.Click += new System.EventHandler(this.label7Day_Click);
            // 
            // labelDay
            // 
            this.labelDay.AutoSize = true;
            this.labelDay.BackColor = System.Drawing.Color.Transparent;
            this.labelDay.Location = new System.Drawing.Point(566, 54);
            this.labelDay.Name = "labelDay";
            this.labelDay.Size = new System.Drawing.Size(17, 12);
            this.labelDay.TabIndex = 63;
            this.labelDay.Text = "日";
            this.labelDay.Click += new System.EventHandler(this.labelDay_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.checkBoxCarNum);
            this.groupBox1.Controls.Add(this.textBoxVIN);
            this.groupBox1.Controls.Add(this.textBoxCarNum);
            this.groupBox1.Controls.Add(this.textBoxCarKind);
            this.groupBox1.Controls.Add(this.textBoxResult);
            this.groupBox1.Controls.Add(this.checkBoxResult);
            this.groupBox1.Controls.Add(this.checkBoxVIN);
            this.groupBox1.Controls.Add(this.checkBoxCarKind);
            this.groupBox1.Location = new System.Drawing.Point(642, 54);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(334, 74);
            this.groupBox1.TabIndex = 60;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "车辆筛选";
            // 
            // checkBoxCarNum
            // 
            this.checkBoxCarNum.AutoSize = true;
            this.checkBoxCarNum.Location = new System.Drawing.Point(13, 20);
            this.checkBoxCarNum.Name = "checkBoxCarNum";
            this.checkBoxCarNum.Size = new System.Drawing.Size(48, 16);
            this.checkBoxCarNum.TabIndex = 12;
            this.checkBoxCarNum.Text = "连番";
            this.checkBoxCarNum.UseVisualStyleBackColor = true;
            // 
            // textBoxVIN
            // 
            this.textBoxVIN.Location = new System.Drawing.Point(73, 42);
            this.textBoxVIN.MaxLength = 19;
            this.textBoxVIN.Name = "textBoxVIN";
            this.textBoxVIN.Size = new System.Drawing.Size(124, 21);
            this.textBoxVIN.TabIndex = 1;
            // 
            // textBoxCarNum
            // 
            this.textBoxCarNum.Location = new System.Drawing.Point(13, 42);
            this.textBoxCarNum.Name = "textBoxCarNum";
            this.textBoxCarNum.Size = new System.Drawing.Size(48, 21);
            this.textBoxCarNum.TabIndex = 1;
            this.textBoxCarNum.Text = "0";
            // 
            // textBoxCarKind
            // 
            this.textBoxCarKind.Location = new System.Drawing.Point(209, 42);
            this.textBoxCarKind.Name = "textBoxCarKind";
            this.textBoxCarKind.Size = new System.Drawing.Size(48, 21);
            this.textBoxCarKind.TabIndex = 1;
            // 
            // textBoxResult
            // 
            this.textBoxResult.Location = new System.Drawing.Point(269, 42);
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.Size = new System.Drawing.Size(48, 21);
            this.textBoxResult.TabIndex = 1;
            this.textBoxResult.Text = "1";
            // 
            // checkBoxResult
            // 
            this.checkBoxResult.AutoSize = true;
            this.checkBoxResult.Location = new System.Drawing.Point(269, 20);
            this.checkBoxResult.Name = "checkBoxResult";
            this.checkBoxResult.Size = new System.Drawing.Size(48, 16);
            this.checkBoxResult.TabIndex = 12;
            this.checkBoxResult.Text = "结果";
            this.checkBoxResult.UseVisualStyleBackColor = true;
            // 
            // checkBoxVIN
            // 
            this.checkBoxVIN.AutoSize = true;
            this.checkBoxVIN.Location = new System.Drawing.Point(73, 20);
            this.checkBoxVIN.Name = "checkBoxVIN";
            this.checkBoxVIN.Size = new System.Drawing.Size(60, 16);
            this.checkBoxVIN.TabIndex = 12;
            this.checkBoxVIN.Text = "车架号";
            this.checkBoxVIN.UseVisualStyleBackColor = true;
            // 
            // checkBoxCarKind
            // 
            this.checkBoxCarKind.AutoSize = true;
            this.checkBoxCarKind.Location = new System.Drawing.Point(209, 20);
            this.checkBoxCarKind.Name = "checkBoxCarKind";
            this.checkBoxCarKind.Size = new System.Drawing.Size(48, 16);
            this.checkBoxCarKind.TabIndex = 12;
            this.checkBoxCarKind.Text = "车种";
            this.checkBoxCarKind.UseVisualStyleBackColor = true;
            // 
            // buttonGetvinSQL
            // 
            this.buttonGetvinSQL.Location = new System.Drawing.Point(803, 144);
            this.buttonGetvinSQL.Name = "buttonGetvinSQL";
            this.buttonGetvinSQL.Size = new System.Drawing.Size(75, 39);
            this.buttonGetvinSQL.TabIndex = 13;
            this.buttonGetvinSQL.Text = "查询";
            this.buttonGetvinSQL.UseVisualStyleBackColor = true;
            this.buttonGetvinSQL.Click += new System.EventHandler(this.buttonGetvinSQL_Click);
            // 
            // checkBoxTiming
            // 
            this.checkBoxTiming.AutoSize = true;
            this.checkBoxTiming.BackColor = System.Drawing.Color.Transparent;
            this.checkBoxTiming.Checked = true;
            this.checkBoxTiming.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxTiming.Location = new System.Drawing.Point(512, 52);
            this.checkBoxTiming.Name = "checkBoxTiming";
            this.checkBoxTiming.Size = new System.Drawing.Size(48, 16);
            this.checkBoxTiming.TabIndex = 59;
            this.checkBoxTiming.Text = "时间";
            this.checkBoxTiming.UseVisualStyleBackColor = false;
            // 
            // textBoxTimingMax
            // 
            this.textBoxTimingMax.Location = new System.Drawing.Point(512, 101);
            this.textBoxTimingMax.Name = "textBoxTimingMax";
            this.textBoxTimingMax.Size = new System.Drawing.Size(124, 21);
            this.textBoxTimingMax.TabIndex = 57;
            this.textBoxTimingMax.Text = "2022-08-18 18:18:18";
            // 
            // textBoxTimingMin
            // 
            this.textBoxTimingMin.Location = new System.Drawing.Point(512, 74);
            this.textBoxTimingMin.Name = "textBoxTimingMin";
            this.textBoxTimingMin.Size = new System.Drawing.Size(124, 21);
            this.textBoxTimingMin.TabIndex = 58;
            this.textBoxTimingMin.Text = "2022-07-17 07:07:07";
            // 
            // dataGridViewList
            // 
            this.dataGridViewList.AllowUserToAddRows = false;
            this.dataGridViewList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridViewList.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            this.dataGridViewList.Location = new System.Drawing.Point(12, 45);
            this.dataGridViewList.MultiSelect = false;
            this.dataGridViewList.Name = "dataGridViewList";
            this.dataGridViewList.ReadOnly = true;
            this.dataGridViewList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
            this.dataGridViewList.RowTemplate.Height = 23;
            this.dataGridViewList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewList.Size = new System.Drawing.Size(481, 311);
            this.dataGridViewList.TabIndex = 64;
            this.dataGridViewList.SelectionChanged += new System.EventHandler(this.dataGridViewList_SelectionChanged);
            // 
            // dataGridViewResult
            // 
            this.dataGridViewResult.AllowUserToAddRows = false;
            this.dataGridViewResult.AllowUserToDeleteRows = false;
            this.dataGridViewResult.AllowUserToResizeColumns = false;
            this.dataGridViewResult.AllowUserToResizeRows = false;
            this.dataGridViewResult.BackgroundColor = System.Drawing.Color.DarkGray;
            this.dataGridViewResult.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            this.dataGridViewResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewResult.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewResult.Location = new System.Drawing.Point(12, 375);
            this.dataGridViewResult.Name = "dataGridViewResult";
            this.dataGridViewResult.ReadOnly = true;
            this.dataGridViewResult.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dataGridViewResult.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewResult.RowTemplate.Height = 23;
            this.dataGridViewResult.Size = new System.Drawing.Size(964, 216);
            this.dataGridViewResult.TabIndex = 65;
            // 
            // label_levelness
            // 
            this.label_levelness.AutoSize = true;
            this.label_levelness.BackColor = System.Drawing.Color.Transparent;
            this.label_levelness.Location = new System.Drawing.Point(820, 344);
            this.label_levelness.Name = "label_levelness";
            this.label_levelness.Size = new System.Drawing.Size(35, 12);
            this.label_levelness.TabIndex = 82;
            this.label_levelness.Text = "-----";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Location = new System.Drawing.Point(743, 344);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(71, 12);
            this.label13.TabIndex = 83;
            this.label13.Text = "整体水平度:";
            // 
            // label_lengthAll
            // 
            this.label_lengthAll.AutoSize = true;
            this.label_lengthAll.BackColor = System.Drawing.Color.Transparent;
            this.label_lengthAll.Location = new System.Drawing.Point(820, 317);
            this.label_lengthAll.Name = "label_lengthAll";
            this.label_lengthAll.Size = new System.Drawing.Size(35, 12);
            this.label_lengthAll.TabIndex = 74;
            this.label_lengthAll.Text = "-----";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.BackColor = System.Drawing.Color.Transparent;
            this.label30.Location = new System.Drawing.Point(743, 317);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(59, 12);
            this.label30.TabIndex = 75;
            this.label30.Text = "整体长度:";
            // 
            // label_angleAll
            // 
            this.label_angleAll.AutoSize = true;
            this.label_angleAll.BackColor = System.Drawing.Color.Transparent;
            this.label_angleAll.Location = new System.Drawing.Point(820, 290);
            this.label_angleAll.Name = "label_angleAll";
            this.label_angleAll.Size = new System.Drawing.Size(35, 12);
            this.label_angleAll.TabIndex = 76;
            this.label_angleAll.Text = "-----";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.BackColor = System.Drawing.Color.Transparent;
            this.label29.Location = new System.Drawing.Point(743, 290);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(71, 12);
            this.label29.TabIndex = 77;
            this.label29.Text = "整体(旋转):";
            // 
            // label_yAll
            // 
            this.label_yAll.AutoSize = true;
            this.label_yAll.BackColor = System.Drawing.Color.Transparent;
            this.label_yAll.Location = new System.Drawing.Point(820, 263);
            this.label_yAll.Name = "label_yAll";
            this.label_yAll.Size = new System.Drawing.Size(35, 12);
            this.label_yAll.TabIndex = 78;
            this.label_yAll.Text = "-----";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.BackColor = System.Drawing.Color.Transparent;
            this.label28.Location = new System.Drawing.Point(743, 263);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(71, 12);
            this.label28.TabIndex = 79;
            this.label28.Text = "整体(左右):";
            // 
            // label_xAll
            // 
            this.label_xAll.AutoSize = true;
            this.label_xAll.BackColor = System.Drawing.Color.Transparent;
            this.label_xAll.Location = new System.Drawing.Point(820, 236);
            this.label_xAll.Name = "label_xAll";
            this.label_xAll.Size = new System.Drawing.Size(35, 12);
            this.label_xAll.TabIndex = 80;
            this.label_xAll.Text = "-----";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.BackColor = System.Drawing.Color.Transparent;
            this.label27.Location = new System.Drawing.Point(743, 236);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(71, 12);
            this.label27.TabIndex = 81;
            this.label27.Text = "整体(上下):";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(526, 209);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 12);
            this.label1.TabIndex = 81;
            this.label1.Text = "时间:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(526, 263);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 81;
            this.label2.Text = "VIN:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(526, 290);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 12);
            this.label3.TabIndex = 81;
            this.label3.Text = "车种:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(526, 344);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 12);
            this.label4.TabIndex = 81;
            this.label4.Text = "总结果:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(526, 235);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(35, 12);
            this.label5.TabIndex = 81;
            this.label5.Text = "连番:";
            // 
            // label_time
            // 
            this.label_time.AutoSize = true;
            this.label_time.BackColor = System.Drawing.Color.Transparent;
            this.label_time.Location = new System.Drawing.Point(579, 209);
            this.label_time.Name = "label_time";
            this.label_time.Size = new System.Drawing.Size(35, 12);
            this.label_time.TabIndex = 80;
            this.label_time.Text = "-----";
            // 
            // label_carNum
            // 
            this.label_carNum.AutoSize = true;
            this.label_carNum.BackColor = System.Drawing.Color.Transparent;
            this.label_carNum.Location = new System.Drawing.Point(579, 236);
            this.label_carNum.Name = "label_carNum";
            this.label_carNum.Size = new System.Drawing.Size(35, 12);
            this.label_carNum.TabIndex = 78;
            this.label_carNum.Text = "-----";
            // 
            // label_VIN
            // 
            this.label_VIN.AutoSize = true;
            this.label_VIN.BackColor = System.Drawing.Color.Transparent;
            this.label_VIN.Location = new System.Drawing.Point(579, 263);
            this.label_VIN.Name = "label_VIN";
            this.label_VIN.Size = new System.Drawing.Size(35, 12);
            this.label_VIN.TabIndex = 76;
            this.label_VIN.Text = "-----";
            // 
            // label_carKind
            // 
            this.label_carKind.AutoSize = true;
            this.label_carKind.BackColor = System.Drawing.Color.Transparent;
            this.label_carKind.Location = new System.Drawing.Point(579, 290);
            this.label_carKind.Name = "label_carKind";
            this.label_carKind.Size = new System.Drawing.Size(35, 12);
            this.label_carKind.TabIndex = 74;
            this.label_carKind.Text = "-----";
            // 
            // label_result
            // 
            this.label_result.AutoSize = true;
            this.label_result.BackColor = System.Drawing.Color.Transparent;
            this.label_result.Location = new System.Drawing.Point(579, 344);
            this.label_result.Name = "label_result";
            this.label_result.Size = new System.Drawing.Size(35, 12);
            this.label_result.TabIndex = 82;
            this.label_result.Text = "-----";
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(884, 144);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(75, 39);
            this.buttonSave.TabIndex = 84;
            this.buttonSave.Text = "导出";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonOpen
            // 
            this.buttonOpen.Location = new System.Drawing.Point(869, 7);
            this.buttonOpen.Name = "buttonOpen";
            this.buttonOpen.Size = new System.Drawing.Size(75, 34);
            this.buttonOpen.TabIndex = 93;
            this.buttonOpen.Text = "连接";
            this.buttonOpen.UseVisualStyleBackColor = true;
            this.buttonOpen.Click += new System.EventHandler(this.buttonOpen_Click);
            // 
            // textBox_password
            // 
            this.textBox_password.Location = new System.Drawing.Point(469, 14);
            this.textBox_password.Name = "textBox_password";
            this.textBox_password.PasswordChar = '*';
            this.textBox_password.Size = new System.Drawing.Size(136, 21);
            this.textBox_password.TabIndex = 89;
            // 
            // textBox_user_id
            // 
            this.textBox_user_id.Location = new System.Drawing.Point(284, 14);
            this.textBox_user_id.Name = "textBox_user_id";
            this.textBox_user_id.Size = new System.Drawing.Size(136, 21);
            this.textBox_user_id.TabIndex = 90;
            // 
            // textBox_database
            // 
            this.textBox_database.Location = new System.Drawing.Point(690, 14);
            this.textBox_database.Name = "textBox_database";
            this.textBox_database.Size = new System.Drawing.Size(136, 21);
            this.textBox_database.TabIndex = 91;
            // 
            // textBox_server
            // 
            this.textBox_server.Location = new System.Drawing.Point(87, 14);
            this.textBox_server.Name = "textBox_server";
            this.textBox_server.Size = new System.Drawing.Size(136, 21);
            this.textBox_server.TabIndex = 92;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(619, 18);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 12);
            this.label6.TabIndex = 85;
            this.label6.Text = "数据库名称";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Location = new System.Drawing.Point(434, 18);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 12);
            this.label7.TabIndex = 86;
            this.label7.Text = "密码";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Location = new System.Drawing.Point(237, 18);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(41, 12);
            this.label8.TabIndex = 87;
            this.label8.Text = "用户名";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Location = new System.Drawing.Point(16, 18);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 12);
            this.label9.TabIndex = 88;
            this.label9.Text = "服务器地址";
            // 
            // labelTip
            // 
            this.labelTip.AutoSize = true;
            this.labelTip.BackColor = System.Drawing.Color.Transparent;
            this.labelTip.Location = new System.Drawing.Point(510, 144);
            this.labelTip.Name = "labelTip";
            this.labelTip.Size = new System.Drawing.Size(41, 12);
            this.labelTip.TabIndex = 94;
            this.labelTip.Text = "进度：";
            // 
            // label时间
            // 
            this.label时间.AutoSize = true;
            this.label时间.BackColor = System.Drawing.Color.Transparent;
            this.label时间.Location = new System.Drawing.Point(510, 171);
            this.label时间.Name = "label时间";
            this.label时间.Size = new System.Drawing.Size(29, 12);
            this.label时间.TabIndex = 94;
            this.label时间.Text = "时间";
            // 
            // numericUpDownCount
            // 
            this.numericUpDownCount.Location = new System.Drawing.Point(728, 162);
            this.numericUpDownCount.Maximum = new decimal(new int[] {
            -727379968,
            232,
            0,
            0});
            this.numericUpDownCount.Name = "numericUpDownCount";
            this.numericUpDownCount.Size = new System.Drawing.Size(63, 21);
            this.numericUpDownCount.TabIndex = 95;
            this.numericUpDownCount.Value = new decimal(new int[] {
            75000,
            0,
            0,
            0});
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Location = new System.Drawing.Point(726, 147);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 12);
            this.label10.TabIndex = 94;
            this.label10.Text = "数量限制：";
            // 
            // label_levelnessRange
            // 
            this.label_levelnessRange.AutoSize = true;
            this.label_levelnessRange.BackColor = System.Drawing.Color.Transparent;
            this.label_levelnessRange.Location = new System.Drawing.Point(886, 344);
            this.label_levelnessRange.Name = "label_levelnessRange";
            this.label_levelnessRange.Size = new System.Drawing.Size(35, 12);
            this.label_levelnessRange.TabIndex = 101;
            this.label_levelnessRange.Text = "-----";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Location = new System.Drawing.Point(886, 209);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(35, 12);
            this.label11.TabIndex = 100;
            this.label11.Text = "公差:";
            // 
            // label_lengthAllRange
            // 
            this.label_lengthAllRange.AutoSize = true;
            this.label_lengthAllRange.BackColor = System.Drawing.Color.Transparent;
            this.label_lengthAllRange.Location = new System.Drawing.Point(886, 317);
            this.label_lengthAllRange.Name = "label_lengthAllRange";
            this.label_lengthAllRange.Size = new System.Drawing.Size(35, 12);
            this.label_lengthAllRange.TabIndex = 96;
            this.label_lengthAllRange.Text = "-----";
            // 
            // label_angleAllRange
            // 
            this.label_angleAllRange.AutoSize = true;
            this.label_angleAllRange.BackColor = System.Drawing.Color.Transparent;
            this.label_angleAllRange.Location = new System.Drawing.Point(886, 290);
            this.label_angleAllRange.Name = "label_angleAllRange";
            this.label_angleAllRange.Size = new System.Drawing.Size(35, 12);
            this.label_angleAllRange.TabIndex = 97;
            this.label_angleAllRange.Text = "-----";
            // 
            // label_yAllRange
            // 
            this.label_yAllRange.AutoSize = true;
            this.label_yAllRange.BackColor = System.Drawing.Color.Transparent;
            this.label_yAllRange.Location = new System.Drawing.Point(886, 263);
            this.label_yAllRange.Name = "label_yAllRange";
            this.label_yAllRange.Size = new System.Drawing.Size(35, 12);
            this.label_yAllRange.TabIndex = 98;
            this.label_yAllRange.Text = "-----";
            // 
            // label_xAllRange
            // 
            this.label_xAllRange.AutoSize = true;
            this.label_xAllRange.BackColor = System.Drawing.Color.Transparent;
            this.label_xAllRange.Location = new System.Drawing.Point(886, 236);
            this.label_xAllRange.Name = "label_xAllRange";
            this.label_xAllRange.Size = new System.Drawing.Size(35, 12);
            this.label_xAllRange.TabIndex = 99;
            this.label_xAllRange.Text = "-----";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Location = new System.Drawing.Point(526, 317);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(35, 12);
            this.label12.TabIndex = 81;
            this.label12.Text = "名称:";
            // 
            // label_name
            // 
            this.label_name.AutoSize = true;
            this.label_name.BackColor = System.Drawing.Color.Transparent;
            this.label_name.Location = new System.Drawing.Point(579, 317);
            this.label_name.Name = "label_name";
            this.label_name.Size = new System.Drawing.Size(35, 12);
            this.label_name.TabIndex = 74;
            this.label_name.Text = "-----";
            // 
            // DataForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(988, 603);
            this.Controls.Add(this.label_levelnessRange);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label_lengthAllRange);
            this.Controls.Add(this.label_angleAllRange);
            this.Controls.Add(this.label_yAllRange);
            this.Controls.Add(this.label_xAllRange);
            this.Controls.Add(this.numericUpDownCount);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label时间);
            this.Controls.Add(this.labelTip);
            this.Controls.Add(this.buttonOpen);
            this.Controls.Add(this.textBox_password);
            this.Controls.Add(this.textBox_user_id);
            this.Controls.Add(this.textBox_database);
            this.Controls.Add(this.textBox_server);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.label_result);
            this.Controls.Add(this.label_levelness);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label_name);
            this.Controls.Add(this.label_carKind);
            this.Controls.Add(this.label_lengthAll);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.label_VIN);
            this.Controls.Add(this.label_angleAll);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.label_carNum);
            this.Controls.Add(this.label_yAll);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.label_time);
            this.Controls.Add(this.label_xAll);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.dataGridViewResult);
            this.Controls.Add(this.dataGridViewList);
            this.Controls.Add(this.label30Day);
            this.Controls.Add(this.buttonGetvinSQL);
            this.Controls.Add(this.label7Day);
            this.Controls.Add(this.labelDay);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.checkBoxTiming);
            this.Controls.Add(this.textBoxTimingMax);
            this.Controls.Add(this.textBoxTimingMin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "DataForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DataForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DataForm_FormClosing);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.DataForm_Paint);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label30Day;
        private System.Windows.Forms.Label label7Day;
        private System.Windows.Forms.Label labelDay;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkBoxCarNum;
        private System.Windows.Forms.Button buttonGetvinSQL;
        private System.Windows.Forms.TextBox textBoxVIN;
        private System.Windows.Forms.TextBox textBoxCarNum;
        private System.Windows.Forms.TextBox textBoxCarKind;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.CheckBox checkBoxResult;
        private System.Windows.Forms.CheckBox checkBoxVIN;
        private System.Windows.Forms.CheckBox checkBoxCarKind;
        private System.Windows.Forms.CheckBox checkBoxTiming;
        private System.Windows.Forms.TextBox textBoxTimingMax;
        private System.Windows.Forms.TextBox textBoxTimingMin;
        private System.Windows.Forms.DataGridView dataGridViewList;
        private System.Windows.Forms.DataGridView dataGridViewResult;
        private System.Windows.Forms.Label label_levelness;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label_lengthAll;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label_angleAll;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label_yAll;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label_xAll;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label_time;
        private System.Windows.Forms.Label label_carNum;
        private System.Windows.Forms.Label label_VIN;
        private System.Windows.Forms.Label label_carKind;
        private System.Windows.Forms.Label label_result;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonOpen;
        private System.Windows.Forms.TextBox textBox_password;
        private System.Windows.Forms.TextBox textBox_user_id;
        private System.Windows.Forms.TextBox textBox_database;
        private System.Windows.Forms.TextBox textBox_server;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label labelTip;
        private System.Windows.Forms.Label label时间;
        private System.Windows.Forms.NumericUpDown numericUpDownCount;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label_levelnessRange;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label_lengthAllRange;
        private System.Windows.Forms.Label label_angleAllRange;
        private System.Windows.Forms.Label label_yAllRange;
        private System.Windows.Forms.Label label_xAllRange;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label_name;
    }
}