namespace IOSignal
{
    partial class S7Form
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
            this.buttonOpen = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxIP = new System.Windows.Forms.TextBox();
            this.comboBoxCpuType = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.numericUpDownRack = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownSlot = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownInDB = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownOutDB = new System.Windows.Forms.NumericUpDown();
            this.labelInName = new System.Windows.Forms.Label();
            this.labelOutName = new System.Windows.Forms.Label();
            this.buttonRead = new System.Windows.Forms.Button();
            this.buttonWrite = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSlot)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownInDB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownOutDB)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonOpen
            // 
            this.buttonOpen.Location = new System.Drawing.Point(41, 212);
            this.buttonOpen.Name = "buttonOpen";
            this.buttonOpen.Size = new System.Drawing.Size(75, 23);
            this.buttonOpen.TabIndex = 0;
            this.buttonOpen.Text = "连接";
            this.buttonOpen.UseVisualStyleBackColor = true;
            this.buttonOpen.Click += new System.EventHandler(this.buttonOpen_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(39, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "cpu类型：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(39, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "IP：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(39, 84);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = "Rack：";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(39, 112);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 12);
            this.label5.TabIndex = 2;
            this.label5.Text = "Slot：";
            // 
            // textBoxIP
            // 
            this.textBoxIP.Location = new System.Drawing.Point(94, 52);
            this.textBoxIP.Name = "textBoxIP";
            this.textBoxIP.Size = new System.Drawing.Size(121, 21);
            this.textBoxIP.TabIndex = 3;
            this.textBoxIP.Text = "127.0.0.1";
            // 
            // comboBoxCpuType
            // 
            this.comboBoxCpuType.FormattingEnabled = true;
            this.comboBoxCpuType.Location = new System.Drawing.Point(94, 24);
            this.comboBoxCpuType.Name = "comboBoxCpuType";
            this.comboBoxCpuType.Size = new System.Drawing.Size(121, 20);
            this.comboBoxCpuType.TabIndex = 4;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(282, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(89, 12);
            this.label6.TabIndex = 2;
            this.label6.Text = "输入DB块编号：";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Location = new System.Drawing.Point(551, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 12);
            this.label7.TabIndex = 2;
            this.label7.Text = "输出DB块编号：";
            // 
            // numericUpDownRack
            // 
            this.numericUpDownRack.Location = new System.Drawing.Point(94, 79);
            this.numericUpDownRack.Name = "numericUpDownRack";
            this.numericUpDownRack.Size = new System.Drawing.Size(120, 21);
            this.numericUpDownRack.TabIndex = 5;
            // 
            // numericUpDownSlot
            // 
            this.numericUpDownSlot.Location = new System.Drawing.Point(94, 106);
            this.numericUpDownSlot.Name = "numericUpDownSlot";
            this.numericUpDownSlot.Size = new System.Drawing.Size(120, 21);
            this.numericUpDownSlot.TabIndex = 5;
            this.numericUpDownSlot.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericUpDownInDB
            // 
            this.numericUpDownInDB.Location = new System.Drawing.Point(377, 18);
            this.numericUpDownInDB.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericUpDownInDB.Name = "numericUpDownInDB";
            this.numericUpDownInDB.Size = new System.Drawing.Size(75, 21);
            this.numericUpDownInDB.TabIndex = 5;
            // 
            // numericUpDownOutDB
            // 
            this.numericUpDownOutDB.Location = new System.Drawing.Point(646, 20);
            this.numericUpDownOutDB.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericUpDownOutDB.Name = "numericUpDownOutDB";
            this.numericUpDownOutDB.Size = new System.Drawing.Size(75, 21);
            this.numericUpDownOutDB.TabIndex = 5;
            // 
            // labelInName
            // 
            this.labelInName.AutoSize = true;
            this.labelInName.BackColor = System.Drawing.Color.Transparent;
            this.labelInName.Location = new System.Drawing.Point(282, 56);
            this.labelInName.Name = "labelInName";
            this.labelInName.Size = new System.Drawing.Size(65, 12);
            this.labelInName.TabIndex = 2;
            this.labelInName.Text = "信号名称：";
            this.labelInName.Visible = false;
            // 
            // labelOutName
            // 
            this.labelOutName.AutoSize = true;
            this.labelOutName.BackColor = System.Drawing.Color.Transparent;
            this.labelOutName.Location = new System.Drawing.Point(551, 59);
            this.labelOutName.Name = "labelOutName";
            this.labelOutName.Size = new System.Drawing.Size(65, 12);
            this.labelOutName.TabIndex = 2;
            this.labelOutName.Text = "信号名称：";
            this.labelOutName.Visible = false;
            // 
            // buttonRead
            // 
            this.buttonRead.Location = new System.Drawing.Point(41, 276);
            this.buttonRead.Name = "buttonRead";
            this.buttonRead.Size = new System.Drawing.Size(75, 23);
            this.buttonRead.TabIndex = 6;
            this.buttonRead.Text = "读取";
            this.buttonRead.UseVisualStyleBackColor = true;
            this.buttonRead.Click += new System.EventHandler(this.buttonRead_Click);
            // 
            // buttonWrite
            // 
            this.buttonWrite.Location = new System.Drawing.Point(148, 276);
            this.buttonWrite.Name = "buttonWrite";
            this.buttonWrite.Size = new System.Drawing.Size(75, 23);
            this.buttonWrite.TabIndex = 6;
            this.buttonWrite.Text = "写入";
            this.buttonWrite.UseVisualStyleBackColor = true;
            this.buttonWrite.Click += new System.EventHandler(this.buttonWrite_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(148, 212);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(75, 23);
            this.buttonClose.TabIndex = 7;
            this.buttonClose.Text = "断开";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // S7Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 436);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonWrite);
            this.Controls.Add(this.buttonRead);
            this.Controls.Add(this.numericUpDownSlot);
            this.Controls.Add(this.numericUpDownOutDB);
            this.Controls.Add(this.numericUpDownInDB);
            this.Controls.Add(this.numericUpDownRack);
            this.Controls.Add(this.comboBoxCpuType);
            this.Controls.Add(this.textBoxIP);
            this.Controls.Add(this.labelOutName);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.labelInName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonOpen);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "S7Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "PLC设置";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PlcForm_FormClosing);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.S7Form_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSlot)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownInDB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownOutDB)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonOpen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxIP;
        private System.Windows.Forms.ComboBox comboBoxCpuType;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numericUpDownRack;
        private System.Windows.Forms.NumericUpDown numericUpDownSlot;
        private System.Windows.Forms.NumericUpDown numericUpDownInDB;
        private System.Windows.Forms.NumericUpDown numericUpDownOutDB;
        private System.Windows.Forms.Label labelInName;
        private System.Windows.Forms.Label labelOutName;
        private System.Windows.Forms.Button buttonRead;
        private System.Windows.Forms.Button buttonWrite;
        private System.Windows.Forms.Button buttonClose;
    }
}