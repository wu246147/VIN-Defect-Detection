namespace VIN_Defect_Detection
{
    partial class FormSet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSet));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton_HIK = new System.Windows.Forms.RadioButton();
            this.radioButton_LMI = new System.Windows.Forms.RadioButton();
            this.radioButton_SICK = new System.Windows.Forms.RadioButton();
            this.radioButton_KEYENCE = new System.Windows.Forms.RadioButton();
            this.radioButton_RAIVAS = new System.Windows.Forms.RadioButton();
            this.checkBox_AllowMultiple = new System.Windows.Forms.CheckBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioButton_SharedMemory = new System.Windows.Forms.RadioButton();
            this.radioButton_TCP = new System.Windows.Forms.RadioButton();
            this.radioButton_S7 = new System.Windows.Forms.RadioButton();
            this.radioButton_MelsecPlc = new System.Windows.Forms.RadioButton();
            this.radioButton_ToyotaPlc = new System.Windows.Forms.RadioButton();
            this.radioButton_OmronPlc = new System.Windows.Forms.RadioButton();
            this.radioButton_OPC = new System.Windows.Forms.RadioButton();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.checkBox_LDP = new System.Windows.Forms.CheckBox();
            this.checkBox_Enabled2DCam = new System.Windows.Forms.CheckBox();
            this.checkBox_EnabledWidthCheck = new System.Windows.Forms.CheckBox();
            this.checkBox_StartUp = new System.Windows.Forms.CheckBox();
            this.checkBox_AutoRun = new System.Windows.Forms.CheckBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.numericUpDownVIN长度 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.checkBoxVIN后缀 = new System.Windows.Forms.CheckBox();
            this.checkBoxVIN前缀 = new System.Windows.Forms.CheckBox();
            this.textBoxVIN后缀 = new System.Windows.Forms.TextBox();
            this.textBoxVIN前缀 = new System.Windows.Forms.TextBox();
            this.checkBox_EnabledDepthCheck = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownVIN长度)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.radioButton_HIK);
            this.groupBox1.Controls.Add(this.radioButton_LMI);
            this.groupBox1.Controls.Add(this.radioButton_SICK);
            this.groupBox1.Controls.Add(this.radioButton_KEYENCE);
            this.groupBox1.Controls.Add(this.radioButton_RAIVAS);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(426, 70);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "3D相机选择";
            // 
            // radioButton_HIK
            // 
            this.radioButton_HIK.AutoSize = true;
            this.radioButton_HIK.Location = new System.Drawing.Point(334, 30);
            this.radioButton_HIK.Name = "radioButton_HIK";
            this.radioButton_HIK.Size = new System.Drawing.Size(77, 16);
            this.radioButton_HIK.TabIndex = 0;
            this.radioButton_HIK.TabStop = true;
            this.radioButton_HIK.Text = "HIK(海康)";
            this.radioButton_HIK.UseVisualStyleBackColor = true;
            //
            // radioButton_LMI
            //
            this.radioButton_LMI.AutoSize = true;
            this.radioButton_LMI.Location = new System.Drawing.Point(13, 49);
            this.radioButton_LMI.Name = "radioButton_LMI";
            this.radioButton_LMI.Size = new System.Drawing.Size(125, 16);
            this.radioButton_LMI.TabIndex = 1;
            this.radioButton_LMI.TabStop = true;
            this.radioButton_LMI.Text = "LMI (Gocator)";
            this.radioButton_LMI.UseVisualStyleBackColor = true;
            // 
            // radioButton_SICK
            // 
            this.radioButton_SICK.AutoSize = true;
            this.radioButton_SICK.Location = new System.Drawing.Point(245, 30);
            this.radioButton_SICK.Name = "radioButton_SICK";
            this.radioButton_SICK.Size = new System.Drawing.Size(83, 16);
            this.radioButton_SICK.TabIndex = 0;
            this.radioButton_SICK.TabStop = true;
            this.radioButton_SICK.Text = "SICK(西克)";
            this.radioButton_SICK.UseVisualStyleBackColor = true;
            // 
            // radioButton_KEYENCE
            // 
            this.radioButton_KEYENCE.AutoSize = true;
            this.radioButton_KEYENCE.Location = new System.Drawing.Point(126, 30);
            this.radioButton_KEYENCE.Name = "radioButton_KEYENCE";
            this.radioButton_KEYENCE.Size = new System.Drawing.Size(113, 16);
            this.radioButton_KEYENCE.TabIndex = 0;
            this.radioButton_KEYENCE.TabStop = true;
            this.radioButton_KEYENCE.Text = "KEYENCE(基恩士)";
            this.radioButton_KEYENCE.UseVisualStyleBackColor = true;
            // 
            // radioButton_RAIVAS
            // 
            this.radioButton_RAIVAS.AutoSize = true;
            this.radioButton_RAIVAS.Location = new System.Drawing.Point(13, 30);
            this.radioButton_RAIVAS.Name = "radioButton_RAIVAS";
            this.radioButton_RAIVAS.Size = new System.Drawing.Size(107, 16);
            this.radioButton_RAIVAS.TabIndex = 0;
            this.radioButton_RAIVAS.TabStop = true;
            this.radioButton_RAIVAS.Text = "RAIVAS(瑞沃斯)";
            this.radioButton_RAIVAS.UseVisualStyleBackColor = true;
            // 
            // checkBox_AllowMultiple
            // 
            this.checkBox_AllowMultiple.AutoSize = true;
            this.checkBox_AllowMultiple.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_AllowMultiple.Location = new System.Drawing.Point(30, 30);
            this.checkBox_AllowMultiple.Name = "checkBox_AllowMultiple";
            this.checkBox_AllowMultiple.Size = new System.Drawing.Size(96, 16);
            this.checkBox_AllowMultiple.TabIndex = 1;
            this.checkBox_AllowMultiple.Text = "允许软件多开";
            this.checkBox_AllowMultiple.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(356, 441);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(82, 40);
            this.btnCancel.TabIndex = 114;
            this.btnCancel.Text = "取消";
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmit.Location = new System.Drawing.Point(268, 441);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(82, 40);
            this.btnSubmit.TabIndex = 113;
            this.btnSubmit.Text = "写入";
            this.btnSubmit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.radioButton_SharedMemory);
            this.groupBox2.Controls.Add(this.radioButton_TCP);
            this.groupBox2.Controls.Add(this.radioButton_S7);
            this.groupBox2.Controls.Add(this.radioButton_MelsecPlc);
            this.groupBox2.Controls.Add(this.radioButton_ToyotaPlc);
            this.groupBox2.Controls.Add(this.radioButton_OmronPlc);
            this.groupBox2.Controls.Add(this.radioButton_OPC);
            this.groupBox2.Location = new System.Drawing.Point(12, 88);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(426, 109);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "通信接口选择";
            // 
            // radioButton_SharedMemory
            // 
            this.radioButton_SharedMemory.AutoSize = true;
            this.radioButton_SharedMemory.Location = new System.Drawing.Point(327, 30);
            this.radioButton_SharedMemory.Name = "radioButton_SharedMemory";
            this.radioButton_SharedMemory.Size = new System.Drawing.Size(71, 16);
            this.radioButton_SharedMemory.TabIndex = 0;
            this.radioButton_SharedMemory.TabStop = true;
            this.radioButton_SharedMemory.Text = "共享内存";
            this.radioButton_SharedMemory.UseVisualStyleBackColor = true;
            // 
            // radioButton_TCP
            // 
            this.radioButton_TCP.AutoSize = true;
            this.radioButton_TCP.Location = new System.Drawing.Point(222, 30);
            this.radioButton_TCP.Name = "radioButton_TCP";
            this.radioButton_TCP.Size = new System.Drawing.Size(89, 16);
            this.radioButton_TCP.TabIndex = 0;
            this.radioButton_TCP.TabStop = true;
            this.radioButton_TCP.Text = "套接字(TCP)";
            this.radioButton_TCP.UseVisualStyleBackColor = true;
            // 
            // radioButton_S7
            // 
            this.radioButton_S7.AutoSize = true;
            this.radioButton_S7.Location = new System.Drawing.Point(111, 30);
            this.radioButton_S7.Name = "radioButton_S7";
            this.radioButton_S7.Size = new System.Drawing.Size(95, 16);
            this.radioButton_S7.TabIndex = 0;
            this.radioButton_S7.TabStop = true;
            this.radioButton_S7.Text = "西门子S7协议";
            this.radioButton_S7.UseVisualStyleBackColor = true;
            // 
            // radioButton_MelsecPlc
            // 
            this.radioButton_MelsecPlc.AutoSize = true;
            this.radioButton_MelsecPlc.Location = new System.Drawing.Point(222, 67);
            this.radioButton_MelsecPlc.Name = "radioButton_MelsecPlc";
            this.radioButton_MelsecPlc.Size = new System.Drawing.Size(65, 16);
            this.radioButton_MelsecPlc.TabIndex = 0;
            this.radioButton_MelsecPlc.TabStop = true;
            this.radioButton_MelsecPlc.Text = "三菱plc";
            this.radioButton_MelsecPlc.UseVisualStyleBackColor = true;
            // 
            // radioButton_ToyotaPlc
            // 
            this.radioButton_ToyotaPlc.AutoSize = true;
            this.radioButton_ToyotaPlc.Location = new System.Drawing.Point(135, 67);
            this.radioButton_ToyotaPlc.Name = "radioButton_ToyotaPlc";
            this.radioButton_ToyotaPlc.Size = new System.Drawing.Size(65, 16);
            this.radioButton_ToyotaPlc.TabIndex = 0;
            this.radioButton_ToyotaPlc.TabStop = true;
            this.radioButton_ToyotaPlc.Text = "丰田plc";
            this.radioButton_ToyotaPlc.UseVisualStyleBackColor = true;
            // 
            // radioButton_OmronPlc
            // 
            this.radioButton_OmronPlc.AutoSize = true;
            this.radioButton_OmronPlc.Location = new System.Drawing.Point(30, 67);
            this.radioButton_OmronPlc.Name = "radioButton_OmronPlc";
            this.radioButton_OmronPlc.Size = new System.Drawing.Size(77, 16);
            this.radioButton_OmronPlc.TabIndex = 0;
            this.radioButton_OmronPlc.TabStop = true;
            this.radioButton_OmronPlc.Text = "欧姆龙plc";
            this.radioButton_OmronPlc.UseVisualStyleBackColor = true;
            // 
            // radioButton_OPC
            // 
            this.radioButton_OPC.AutoSize = true;
            this.radioButton_OPC.Location = new System.Drawing.Point(30, 30);
            this.radioButton_OPC.Name = "radioButton_OPC";
            this.radioButton_OPC.Size = new System.Drawing.Size(65, 16);
            this.radioButton_OPC.TabIndex = 0;
            this.radioButton_OPC.TabStop = true;
            this.radioButton_OPC.Text = "竹菱OPC";
            this.radioButton_OPC.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.BackColor = System.Drawing.Color.Transparent;
            this.groupBox4.Controls.Add(this.checkBox_LDP);
            this.groupBox4.Controls.Add(this.checkBox_Enabled2DCam);
            this.groupBox4.Controls.Add(this.checkBox_EnabledDepthCheck);
            this.groupBox4.Controls.Add(this.checkBox_EnabledWidthCheck);
            this.groupBox4.Controls.Add(this.checkBox_StartUp);
            this.groupBox4.Controls.Add(this.checkBox_AutoRun);
            this.groupBox4.Controls.Add(this.checkBox_AllowMultiple);
            this.groupBox4.Location = new System.Drawing.Point(12, 295);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(426, 133);
            this.groupBox4.TabIndex = 115;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "其他配置";
            // 
            // checkBox_LDP
            // 
            this.checkBox_LDP.AutoSize = true;
            this.checkBox_LDP.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_LDP.Location = new System.Drawing.Point(30, 98);
            this.checkBox_LDP.Name = "checkBox_LDP";
            this.checkBox_LDP.Size = new System.Drawing.Size(132, 16);
            this.checkBox_LDP.TabIndex = 1;
            this.checkBox_LDP.Text = "开始信号上升沿限制";
            this.checkBox_LDP.UseVisualStyleBackColor = false;
            // 
            // checkBox_Enabled2DCam
            // 
            this.checkBox_Enabled2DCam.AutoSize = true;
            this.checkBox_Enabled2DCam.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_Enabled2DCam.Location = new System.Drawing.Point(30, 64);
            this.checkBox_Enabled2DCam.Name = "checkBox_Enabled2DCam";
            this.checkBox_Enabled2DCam.Size = new System.Drawing.Size(84, 16);
            this.checkBox_Enabled2DCam.TabIndex = 1;
            this.checkBox_Enabled2DCam.Text = "启用2D相机";
            this.checkBox_Enabled2DCam.UseVisualStyleBackColor = false;
            // 
            // checkBox_EnabledWidthCheck
            // 
            this.checkBox_EnabledWidthCheck.AutoSize = true;
            this.checkBox_EnabledWidthCheck.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_EnabledWidthCheck.Location = new System.Drawing.Point(155, 64);
            this.checkBox_EnabledWidthCheck.Name = "checkBox_EnabledWidthCheck";
            this.checkBox_EnabledWidthCheck.Size = new System.Drawing.Size(96, 16);
            this.checkBox_EnabledWidthCheck.TabIndex = 1;
            this.checkBox_EnabledWidthCheck.Text = "显示槽宽数据";
            this.checkBox_EnabledWidthCheck.UseVisualStyleBackColor = false;
            // 
            // checkBox_StartUp
            // 
            this.checkBox_StartUp.AutoSize = true;
            this.checkBox_StartUp.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_StartUp.Location = new System.Drawing.Point(155, 30);
            this.checkBox_StartUp.Name = "checkBox_StartUp";
            this.checkBox_StartUp.Size = new System.Drawing.Size(96, 16);
            this.checkBox_StartUp.TabIndex = 1;
            this.checkBox_StartUp.Text = "软件开机自启";
            this.checkBox_StartUp.UseVisualStyleBackColor = false;
            // 
            // checkBox_AutoRun
            // 
            this.checkBox_AutoRun.AutoSize = true;
            this.checkBox_AutoRun.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_AutoRun.Location = new System.Drawing.Point(280, 30);
            this.checkBox_AutoRun.Name = "checkBox_AutoRun";
            this.checkBox_AutoRun.Size = new System.Drawing.Size(120, 16);
            this.checkBox_AutoRun.TabIndex = 1;
            this.checkBox_AutoRun.Text = "打开软件自动运行";
            this.checkBox_AutoRun.UseVisualStyleBackColor = false;
            // 
            // groupBox5
            // 
            this.groupBox5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox5.BackColor = System.Drawing.Color.Transparent;
            this.groupBox5.Controls.Add(this.numericUpDownVIN长度);
            this.groupBox5.Controls.Add(this.label1);
            this.groupBox5.Controls.Add(this.checkBoxVIN后缀);
            this.groupBox5.Controls.Add(this.checkBoxVIN前缀);
            this.groupBox5.Controls.Add(this.textBoxVIN后缀);
            this.groupBox5.Controls.Add(this.textBoxVIN前缀);
            this.groupBox5.Location = new System.Drawing.Point(12, 203);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(426, 86);
            this.groupBox5.TabIndex = 116;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "VIN补全";
            // 
            // numericUpDownVIN长度
            // 
            this.numericUpDownVIN长度.Location = new System.Drawing.Point(135, 51);
            this.numericUpDownVIN长度.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDownVIN长度.Name = "numericUpDownVIN长度";
            this.numericUpDownVIN长度.Size = new System.Drawing.Size(60, 21);
            this.numericUpDownVIN长度.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "补全条件：长度≥";
            // 
            // checkBoxVIN后缀
            // 
            this.checkBoxVIN后缀.AutoSize = true;
            this.checkBoxVIN后缀.Location = new System.Drawing.Point(222, 20);
            this.checkBoxVIN后缀.Name = "checkBoxVIN后缀";
            this.checkBoxVIN后缀.Size = new System.Drawing.Size(48, 16);
            this.checkBoxVIN后缀.TabIndex = 1;
            this.checkBoxVIN后缀.Text = "后缀";
            this.checkBoxVIN后缀.UseVisualStyleBackColor = true;
            // 
            // checkBoxVIN前缀
            // 
            this.checkBoxVIN前缀.AutoSize = true;
            this.checkBoxVIN前缀.Location = new System.Drawing.Point(30, 20);
            this.checkBoxVIN前缀.Name = "checkBoxVIN前缀";
            this.checkBoxVIN前缀.Size = new System.Drawing.Size(48, 16);
            this.checkBoxVIN前缀.TabIndex = 1;
            this.checkBoxVIN前缀.Text = "前缀";
            this.checkBoxVIN前缀.UseVisualStyleBackColor = true;
            // 
            // textBoxVIN后缀
            // 
            this.textBoxVIN后缀.Location = new System.Drawing.Point(276, 18);
            this.textBoxVIN后缀.Name = "textBoxVIN后缀";
            this.textBoxVIN后缀.Size = new System.Drawing.Size(100, 21);
            this.textBoxVIN后缀.TabIndex = 0;
            // 
            // textBoxVIN前缀
            // 
            this.textBoxVIN前缀.Location = new System.Drawing.Point(84, 18);
            this.textBoxVIN前缀.Name = "textBoxVIN前缀";
            this.textBoxVIN前缀.Size = new System.Drawing.Size(100, 21);
            this.textBoxVIN前缀.TabIndex = 0;
            // 
            // checkBox_EnabledDepthCheck
            // 
            this.checkBox_EnabledDepthCheck.AutoSize = true;
            this.checkBox_EnabledDepthCheck.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_EnabledDepthCheck.Location = new System.Drawing.Point(280, 64);
            this.checkBox_EnabledDepthCheck.Name = "checkBox_EnabledDepthCheck";
            this.checkBox_EnabledDepthCheck.Size = new System.Drawing.Size(96, 16);
            this.checkBox_EnabledDepthCheck.TabIndex = 1;
            this.checkBox_EnabledDepthCheck.Text = "显示槽深数据";
            this.checkBox_EnabledDepthCheck.UseVisualStyleBackColor = false;
            // 
            // FormSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 493);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormSet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "功能配置";
            this.Load += new System.EventHandler(this.FormSet_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormSet_Paint);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownVIN长度)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton_SICK;
        private System.Windows.Forms.RadioButton radioButton_KEYENCE;
        private System.Windows.Forms.RadioButton radioButton_RAIVAS;
        private System.Windows.Forms.CheckBox checkBox_AllowMultiple;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioButton_SharedMemory;
        private System.Windows.Forms.RadioButton radioButton_TCP;
        private System.Windows.Forms.RadioButton radioButton_S7;
        private System.Windows.Forms.RadioButton radioButton_OPC;
        private System.Windows.Forms.RadioButton radioButton_OmronPlc;
        private System.Windows.Forms.RadioButton radioButton_ToyotaPlc;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox checkBox_Enabled2DCam;
        private System.Windows.Forms.CheckBox checkBox_EnabledWidthCheck;
        private System.Windows.Forms.CheckBox checkBox_StartUp;
        private System.Windows.Forms.CheckBox checkBox_AutoRun;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.CheckBox checkBoxVIN后缀;
        private System.Windows.Forms.CheckBox checkBoxVIN前缀;
        private System.Windows.Forms.TextBox textBoxVIN后缀;
        private System.Windows.Forms.TextBox textBoxVIN前缀;
        private System.Windows.Forms.CheckBox checkBox_LDP;
        private System.Windows.Forms.RadioButton radioButton_HIK;
        private System.Windows.Forms.RadioButton radioButton_LMI;
        private System.Windows.Forms.RadioButton radioButton_MelsecPlc;
        private System.Windows.Forms.NumericUpDown numericUpDownVIN长度;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkBox_EnabledDepthCheck;
    }
}
