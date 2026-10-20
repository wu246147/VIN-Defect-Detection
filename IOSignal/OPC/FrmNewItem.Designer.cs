namespace IOSignal
{
    partial class FrmNewItem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmNewItem));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbDeviceName = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbRegisterType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.numNewItemNumber = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.radioButton8 = new System.Windows.Forms.RadioButton();
            this.radioButton10 = new System.Windows.Forms.RadioButton();
            this.radioButton16 = new System.Windows.Forms.RadioButton();
            this.cmbGroupName = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbRegisterStartNumber = new System.Windows.Forms.ComboBox();
            this.cmbRegisterEndNumber = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.numNewItemNumber)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(231, 236);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(82, 40);
            this.btnCancel.TabIndex = 31;
            this.btnCancel.Text = "取消";
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(74, 236);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(82, 40);
            this.btnSubmit.TabIndex = 30;
            this.btnSubmit.Text = "确定";
            this.btnSubmit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(15, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 28;
            this.label2.Text = "器件种类";
            // 
            // cmbDeviceName
            // 
            this.cmbDeviceName.FormattingEnabled = true;
            this.cmbDeviceName.Items.AddRange(new object[] {
            "Device1"});
            this.cmbDeviceName.Location = new System.Drawing.Point(74, 27);
            this.cmbDeviceName.Name = "cmbDeviceName";
            this.cmbDeviceName.Size = new System.Drawing.Size(105, 20);
            this.cmbDeviceName.TabIndex = 27;
            this.cmbDeviceName.DropDown += new System.EventHandler(this.cmbDeviceName_DropDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(28, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 26;
            this.label1.Text = "设备";
            // 
            // cmbRegisterType
            // 
            this.cmbRegisterType.FormattingEnabled = true;
            this.cmbRegisterType.Location = new System.Drawing.Point(74, 122);
            this.cmbRegisterType.Name = "cmbRegisterType";
            this.cmbRegisterType.Size = new System.Drawing.Size(105, 20);
            this.cmbRegisterType.TabIndex = 32;
            this.cmbRegisterType.DropDown += new System.EventHandler(this.cmbRegisterType_DropDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(202, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 33;
            this.label3.Text = "起始编号";
            // 
            // numNewItemNumber
            // 
            this.numNewItemNumber.Location = new System.Drawing.Point(74, 171);
            this.numNewItemNumber.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numNewItemNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numNewItemNumber.Name = "numNewItemNumber";
            this.numNewItemNumber.Size = new System.Drawing.Size(105, 21);
            this.numNewItemNumber.TabIndex = 48;
            this.numNewItemNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numNewItemNumber.ValueChanged += new System.EventHandler(this.numNewItemNumber_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.Location = new System.Drawing.Point(28, 173);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 12);
            this.label6.TabIndex = 47;
            this.label6.Text = "项数";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(206, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 33;
            this.label4.Text = "组名称";
            // 
            // radioButton8
            // 
            this.radioButton8.AutoSize = true;
            this.radioButton8.BackColor = System.Drawing.Color.Transparent;
            this.radioButton8.Location = new System.Drawing.Point(58, 75);
            this.radioButton8.Name = "radioButton8";
            this.radioButton8.Size = new System.Drawing.Size(59, 16);
            this.radioButton8.TabIndex = 49;
            this.radioButton8.Text = "八进制";
            this.radioButton8.UseVisualStyleBackColor = false;
            // 
            // radioButton10
            // 
            this.radioButton10.AutoSize = true;
            this.radioButton10.BackColor = System.Drawing.Color.Transparent;
            this.radioButton10.Checked = true;
            this.radioButton10.Location = new System.Drawing.Point(164, 75);
            this.radioButton10.Name = "radioButton10";
            this.radioButton10.Size = new System.Drawing.Size(59, 16);
            this.radioButton10.TabIndex = 49;
            this.radioButton10.TabStop = true;
            this.radioButton10.Text = "十进制";
            this.radioButton10.UseVisualStyleBackColor = false;
            // 
            // radioButton16
            // 
            this.radioButton16.AutoSize = true;
            this.radioButton16.BackColor = System.Drawing.Color.Transparent;
            this.radioButton16.Location = new System.Drawing.Point(259, 75);
            this.radioButton16.Name = "radioButton16";
            this.radioButton16.Size = new System.Drawing.Size(71, 16);
            this.radioButton16.TabIndex = 49;
            this.radioButton16.Text = "十六进制";
            this.radioButton16.UseVisualStyleBackColor = false;
            // 
            // cmbGroupName
            // 
            this.cmbGroupName.FormattingEnabled = true;
            this.cmbGroupName.Location = new System.Drawing.Point(261, 27);
            this.cmbGroupName.Name = "cmbGroupName";
            this.cmbGroupName.Size = new System.Drawing.Size(105, 20);
            this.cmbGroupName.TabIndex = 50;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(202, 173);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 33;
            this.label5.Text = "终止编号";
            // 
            // cmbRegisterStartNumber
            // 
            this.cmbRegisterStartNumber.AllowDrop = true;
            this.cmbRegisterStartNumber.FormattingEnabled = true;
            this.cmbRegisterStartNumber.Location = new System.Drawing.Point(261, 122);
            this.cmbRegisterStartNumber.Name = "cmbRegisterStartNumber";
            this.cmbRegisterStartNumber.Size = new System.Drawing.Size(105, 20);
            this.cmbRegisterStartNumber.TabIndex = 34;
            this.cmbRegisterStartNumber.Leave += new System.EventHandler(this.cmbRegisterStartNumber_Leave);
            // 
            // cmbRegisterEndNumber
            // 
            this.cmbRegisterEndNumber.AllowDrop = true;
            this.cmbRegisterEndNumber.FormattingEnabled = true;
            this.cmbRegisterEndNumber.Location = new System.Drawing.Point(261, 170);
            this.cmbRegisterEndNumber.Name = "cmbRegisterEndNumber";
            this.cmbRegisterEndNumber.Size = new System.Drawing.Size(105, 20);
            this.cmbRegisterEndNumber.TabIndex = 34;
            this.cmbRegisterEndNumber.Leave += new System.EventHandler(this.cmbRegisterEndNumber_Leave);
            // 
            // FrmNewItem
            // 
            this.AcceptButton = this.btnSubmit;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(386, 319);
            this.Controls.Add(this.cmbGroupName);
            this.Controls.Add(this.radioButton16);
            this.Controls.Add(this.radioButton10);
            this.Controls.Add(this.radioButton8);
            this.Controls.Add(this.numNewItemNumber);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbRegisterEndNumber);
            this.Controls.Add(this.cmbRegisterStartNumber);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbRegisterType);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbDeviceName);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmNewItem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "项信息";
            this.Load += new System.EventHandler(this.FrmNewItem_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FrmNewItem_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.numNewItemNumber)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbDeviceName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbRegisterType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numNewItemNumber;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton radioButton8;
        private System.Windows.Forms.RadioButton radioButton10;
        private System.Windows.Forms.RadioButton radioButton16;
        private System.Windows.Forms.ComboBox cmbGroupName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbRegisterStartNumber;
        private System.Windows.Forms.ComboBox cmbRegisterEndNumber;
    }
}