namespace Camera
{
    partial class Form3DShowParam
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3DShowParam));
            this.numericUpDown_zScale = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonIn = new System.Windows.Forms.Button();
            this.checkBox_inversion = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_zScale)).BeginInit();
            this.SuspendLayout();
            // 
            // numericUpDown_zScale
            // 
            this.numericUpDown_zScale.DecimalPlaces = 2;
            this.numericUpDown_zScale.Location = new System.Drawing.Point(88, 64);
            this.numericUpDown_zScale.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDown_zScale.Name = "numericUpDown_zScale";
            this.numericUpDown_zScale.Size = new System.Drawing.Size(77, 21);
            this.numericUpDown_zScale.TabIndex = 0;
            this.numericUpDown_zScale.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(88, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "高度缩放比例";
            // 
            // buttonIn
            // 
            this.buttonIn.Location = new System.Drawing.Point(294, 110);
            this.buttonIn.Name = "buttonIn";
            this.buttonIn.Size = new System.Drawing.Size(75, 23);
            this.buttonIn.TabIndex = 4;
            this.buttonIn.Text = "确定";
            this.buttonIn.UseVisualStyleBackColor = true;
            this.buttonIn.Click += new System.EventHandler(this.buttonIn_Click);
            // 
            // checkBox_inversion
            // 
            this.checkBox_inversion.AutoSize = true;
            this.checkBox_inversion.BackColor = System.Drawing.Color.Transparent;
            this.checkBox_inversion.Location = new System.Drawing.Point(226, 65);
            this.checkBox_inversion.Name = "checkBox_inversion";
            this.checkBox_inversion.Size = new System.Drawing.Size(48, 16);
            this.checkBox_inversion.TabIndex = 5;
            this.checkBox_inversion.Text = "反转";
            this.checkBox_inversion.UseVisualStyleBackColor = false;
            // 
            // Form3DShowParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(408, 155);
            this.Controls.Add(this.checkBox_inversion);
            this.Controls.Add(this.buttonIn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numericUpDown_zScale);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form3DShowParam";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "显示参数";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form3DShowParam_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_zScale)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown numericUpDown_zScale;
        private System.Windows.Forms.CheckBox checkBox_inversion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonIn;
    }
}