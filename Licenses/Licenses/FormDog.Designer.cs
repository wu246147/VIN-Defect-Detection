namespace Licenses
{
    partial class FormDog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDog));
            this.textLog = new System.Windows.Forms.TextBox();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.buttonV2C = new System.Windows.Forms.Button();
            this.buttonC2V = new System.Windows.Forms.Button();
            this.buttonGetInfo = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // textLog
            // 
            this.textLog.BackColor = System.Drawing.SystemColors.Info;
            this.textLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.textLog.ForeColor = System.Drawing.SystemColors.InfoText;
            this.textLog.Location = new System.Drawing.Point(13, 20);
            this.textLog.Multiline = true;
            this.textLog.Name = "textLog";
            this.textLog.ReadOnly = true;
            this.textLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textLog.Size = new System.Drawing.Size(571, 298);
            this.textLog.TabIndex = 7;
            this.textLog.WordWrap = false;
            // 
            // buttonClear
            // 
            this.buttonClear.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonClear.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.buttonClear.Location = new System.Drawing.Point(212, 327);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(172, 26);
            this.buttonClear.TabIndex = 0;
            this.buttonClear.Text = "清除日志";
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonClose.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.buttonClose.Location = new System.Drawing.Point(51, 344);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(172, 26);
            this.buttonClose.TabIndex = 9;
            this.buttonClose.Text = "关闭";
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // buttonV2C
            // 
            this.buttonV2C.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonV2C.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.buttonV2C.Location = new System.Drawing.Point(34, 105);
            this.buttonV2C.Name = "buttonV2C";
            this.buttonV2C.Size = new System.Drawing.Size(172, 26);
            this.buttonV2C.TabIndex = 1;
            this.buttonV2C.Text = "加载升级文件 (V2C) ...";
            this.buttonV2C.Click += new System.EventHandler(this.buttonV2C_Click);
            // 
            // buttonC2V
            // 
            this.buttonC2V.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonC2V.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.buttonC2V.Location = new System.Drawing.Point(34, 39);
            this.buttonC2V.Name = "buttonC2V";
            this.buttonC2V.Size = new System.Drawing.Size(172, 26);
            this.buttonC2V.TabIndex = 0;
            this.buttonC2V.Text = "生成请求文件 (C2V) ...";
            this.buttonC2V.Click += new System.EventHandler(this.buttonC2V_Click);
            // 
            // buttonGetInfo
            // 
            this.buttonGetInfo.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonGetInfo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.buttonGetInfo.Location = new System.Drawing.Point(34, 51);
            this.buttonGetInfo.Name = "buttonGetInfo";
            this.buttonGetInfo.Size = new System.Drawing.Size(172, 26);
            this.buttonGetInfo.TabIndex = 1;
            this.buttonGetInfo.Text = "获取许可信息";
            this.buttonGetInfo.Click += new System.EventHandler(this.buttonGetInfo_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.buttonGetInfo);
            this.groupBox1.Location = new System.Drawing.Point(17, 17);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(239, 126);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "许可状态";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.buttonV2C);
            this.groupBox2.Controls.Add(this.buttonC2V);
            this.groupBox2.Location = new System.Drawing.Point(17, 159);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(239, 163);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "许可升级";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.textLog);
            this.groupBox3.Controls.Add(this.buttonClear);
            this.groupBox3.Location = new System.Drawing.Point(276, 17);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(597, 364);
            this.groupBox3.TabIndex = 10;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "日志";
            // 
            // FormDog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(890, 404);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttonClose);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormDog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "许可";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormDog_Paint);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox textLog;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Button buttonV2C;
        private System.Windows.Forms.Button buttonC2V;
        private System.Windows.Forms.Button buttonGetInfo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
    }
}

