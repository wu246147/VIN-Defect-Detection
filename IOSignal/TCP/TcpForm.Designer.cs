namespace IOSignal
{
    partial class TcpForm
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
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.labelOutName = new System.Windows.Forms.Label();
            this.labelInName = new System.Windows.Forms.Label();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonSend = new System.Windows.Forms.Button();
            this.textBoxSend = new System.Windows.Forms.TextBox();
            this.textBoxLog = new System.Windows.Forms.TextBox();
            this.numericUpDownCom = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxIP = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button_TcpOpen = new System.Windows.Forms.Button();
            this.button_TcpClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCom)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(86, 30);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(59, 16);
            this.radioButton2.TabIndex = 0;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "客户端";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(21, 30);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(59, 16);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "服务器";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // labelOutName
            // 
            this.labelOutName.AutoSize = true;
            this.labelOutName.BackColor = System.Drawing.Color.Transparent;
            this.labelOutName.Location = new System.Drawing.Point(192, 113);
            this.labelOutName.Name = "labelOutName";
            this.labelOutName.Size = new System.Drawing.Size(65, 12);
            this.labelOutName.TabIndex = 18;
            this.labelOutName.Text = "信号名称：";
            this.labelOutName.Visible = false;
            // 
            // labelInName
            // 
            this.labelInName.AutoSize = true;
            this.labelInName.BackColor = System.Drawing.Color.Transparent;
            this.labelInName.Location = new System.Drawing.Point(27, 113);
            this.labelInName.Name = "labelInName";
            this.labelInName.Size = new System.Drawing.Size(65, 12);
            this.labelInName.TabIndex = 19;
            this.labelInName.Text = "信号名称：";
            this.labelInName.Visible = false;
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(589, 417);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(75, 23);
            this.buttonClear.TabIndex = 16;
            this.buttonClear.Text = "清空";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // buttonSend
            // 
            this.buttonSend.Location = new System.Drawing.Point(677, 417);
            this.buttonSend.Name = "buttonSend";
            this.buttonSend.Size = new System.Drawing.Size(75, 23);
            this.buttonSend.TabIndex = 17;
            this.buttonSend.Text = "发送";
            this.buttonSend.UseVisualStyleBackColor = true;
            // 
            // textBoxSend
            // 
            this.textBoxSend.Location = new System.Drawing.Point(385, 248);
            this.textBoxSend.Multiline = true;
            this.textBoxSend.Name = "textBoxSend";
            this.textBoxSend.Size = new System.Drawing.Size(367, 163);
            this.textBoxSend.TabIndex = 14;
            // 
            // textBoxLog
            // 
            this.textBoxLog.Location = new System.Drawing.Point(385, 79);
            this.textBoxLog.Multiline = true;
            this.textBoxLog.Name = "textBoxLog";
            this.textBoxLog.Size = new System.Drawing.Size(367, 163);
            this.textBoxLog.TabIndex = 15;
            // 
            // numericUpDownCom
            // 
            this.numericUpDownCom.Location = new System.Drawing.Point(453, 43);
            this.numericUpDownCom.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.numericUpDownCom.Name = "numericUpDownCom";
            this.numericUpDownCom.Size = new System.Drawing.Size(77, 21);
            this.numericUpDownCom.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(412, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 11;
            this.label2.Text = "com：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(244, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 12;
            this.label1.Text = "ip：";
            // 
            // comboBoxIP
            // 
            this.comboBoxIP.FormattingEnabled = true;
            this.comboBoxIP.Location = new System.Drawing.Point(279, 42);
            this.comboBoxIP.Name = "comboBoxIP";
            this.comboBoxIP.Size = new System.Drawing.Size(121, 20);
            this.comboBoxIP.TabIndex = 10;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(168, 70);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "模式";
            // 
            // button_TcpOpen
            // 
            this.button_TcpOpen.Location = new System.Drawing.Point(546, 43);
            this.button_TcpOpen.Name = "button_TcpOpen";
            this.button_TcpOpen.Size = new System.Drawing.Size(75, 23);
            this.button_TcpOpen.TabIndex = 20;
            this.button_TcpOpen.Text = "连接";
            this.button_TcpOpen.UseVisualStyleBackColor = true;
            this.button_TcpOpen.Click += new System.EventHandler(this.button_TcpOpen_Click);
            // 
            // button_TcpClose
            // 
            this.button_TcpClose.Location = new System.Drawing.Point(627, 43);
            this.button_TcpClose.Name = "button_TcpClose";
            this.button_TcpClose.Size = new System.Drawing.Size(75, 23);
            this.button_TcpClose.TabIndex = 20;
            this.button_TcpClose.Text = "断开";
            this.button_TcpClose.UseVisualStyleBackColor = true;
            this.button_TcpClose.Click += new System.EventHandler(this.button_TcpClose_Click);
            // 
            // TcpForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(763, 450);
            this.Controls.Add(this.button_TcpClose);
            this.Controls.Add(this.button_TcpOpen);
            this.Controls.Add(this.labelOutName);
            this.Controls.Add(this.labelInName);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonSend);
            this.Controls.Add(this.textBoxSend);
            this.Controls.Add(this.textBoxLog);
            this.Controls.Add(this.numericUpDownCom);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxIP);
            this.Controls.Add(this.groupBox1);
            this.Name = "TcpForm";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TcpForm_FormClosing);
            this.Load += new System.EventHandler(this.TcpForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCom)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label labelOutName;
        private System.Windows.Forms.Label labelInName;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonSend;
        private System.Windows.Forms.TextBox textBoxSend;
        private System.Windows.Forms.TextBox textBoxLog;
        private System.Windows.Forms.NumericUpDown numericUpDownCom;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxIP;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button_TcpOpen;
        private System.Windows.Forms.Button button_TcpClose;
    }
}

