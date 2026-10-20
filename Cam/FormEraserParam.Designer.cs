namespace Camera
{
    partial class FormEraserParam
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEraserParam));
            this.numericUpDown_X1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button_EraserInsideXY = new System.Windows.Forms.Button();
            this.button_EraserOutsideXY = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDown_Y2 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_X2 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_Y1 = new System.Windows.Forms.NumericUpDown();
            this.button_EraserOutsideZ = new System.Windows.Forms.Button();
            this.button_EraserInsideZ = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDown_Zmax = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_Zmin = new System.Windows.Forms.NumericUpDown();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button_Back = new System.Windows.Forms.Button();
            this.button_Go = new System.Windows.Forms.Button();
            this.label_index = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_X1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Y2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_X2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Y1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Zmax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Zmin)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // numericUpDown_X1
            // 
            this.numericUpDown_X1.Location = new System.Drawing.Point(38, 32);
            this.numericUpDown_X1.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.numericUpDown_X1.Name = "numericUpDown_X1";
            this.numericUpDown_X1.Size = new System.Drawing.Size(77, 21);
            this.numericUpDown_X1.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(137, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(17, 12);
            this.label1.TabIndex = 9;
            this.label1.Text = "X2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(15, 34);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(17, 12);
            this.label4.TabIndex = 8;
            this.label4.Text = "X1";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.button_EraserInsideXY);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.button_EraserOutsideXY);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.numericUpDown_Y2);
            this.groupBox1.Controls.Add(this.numericUpDown_X2);
            this.groupBox1.Controls.Add(this.numericUpDown_Y1);
            this.groupBox1.Controls.Add(this.numericUpDown_X1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(262, 166);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "平面过滤";
            // 
            // button_EraserInsideXY
            // 
            this.button_EraserInsideXY.Location = new System.Drawing.Point(160, 119);
            this.button_EraserInsideXY.Name = "button_EraserInsideXY";
            this.button_EraserInsideXY.Size = new System.Drawing.Size(75, 23);
            this.button_EraserInsideXY.TabIndex = 10;
            this.button_EraserInsideXY.Text = "擦除";
            this.button_EraserInsideXY.UseVisualStyleBackColor = true;
            this.button_EraserInsideXY.Click += new System.EventHandler(this.button_EraserInsideXY_Click);
            // 
            // button_EraserOutsideXY
            // 
            this.button_EraserOutsideXY.Location = new System.Drawing.Point(38, 119);
            this.button_EraserOutsideXY.Name = "button_EraserOutsideXY";
            this.button_EraserOutsideXY.Size = new System.Drawing.Size(75, 23);
            this.button_EraserOutsideXY.TabIndex = 10;
            this.button_EraserOutsideXY.Text = "取反擦除";
            this.button_EraserOutsideXY.UseVisualStyleBackColor = true;
            this.button_EraserOutsideXY.Click += new System.EventHandler(this.button_EraserOutsideXY_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(15, 76);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(17, 12);
            this.label6.TabIndex = 8;
            this.label6.Text = "Y1";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(137, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(17, 12);
            this.label5.TabIndex = 9;
            this.label5.Text = "Y2";
            // 
            // numericUpDown_Y2
            // 
            this.numericUpDown_Y2.Location = new System.Drawing.Point(160, 74);
            this.numericUpDown_Y2.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.numericUpDown_Y2.Name = "numericUpDown_Y2";
            this.numericUpDown_Y2.Size = new System.Drawing.Size(77, 21);
            this.numericUpDown_Y2.TabIndex = 5;
            // 
            // numericUpDown_X2
            // 
            this.numericUpDown_X2.Location = new System.Drawing.Point(160, 32);
            this.numericUpDown_X2.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.numericUpDown_X2.Name = "numericUpDown_X2";
            this.numericUpDown_X2.Size = new System.Drawing.Size(77, 21);
            this.numericUpDown_X2.TabIndex = 5;
            // 
            // numericUpDown_Y1
            // 
            this.numericUpDown_Y1.Location = new System.Drawing.Point(38, 74);
            this.numericUpDown_Y1.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.numericUpDown_Y1.Name = "numericUpDown_Y1";
            this.numericUpDown_Y1.Size = new System.Drawing.Size(77, 21);
            this.numericUpDown_Y1.TabIndex = 5;
            // 
            // button_EraserOutsideZ
            // 
            this.button_EraserOutsideZ.Location = new System.Drawing.Point(17, 119);
            this.button_EraserOutsideZ.Name = "button_EraserOutsideZ";
            this.button_EraserOutsideZ.Size = new System.Drawing.Size(75, 23);
            this.button_EraserOutsideZ.TabIndex = 10;
            this.button_EraserOutsideZ.Text = "取反擦除";
            this.button_EraserOutsideZ.UseVisualStyleBackColor = true;
            this.button_EraserOutsideZ.Click += new System.EventHandler(this.button_EraserOutsideZ_Click);
            // 
            // button_EraserInsideZ
            // 
            this.button_EraserInsideZ.Location = new System.Drawing.Point(122, 119);
            this.button_EraserInsideZ.Name = "button_EraserInsideZ";
            this.button_EraserInsideZ.Size = new System.Drawing.Size(75, 23);
            this.button_EraserInsideZ.TabIndex = 10;
            this.button_EraserInsideZ.Text = "擦除";
            this.button_EraserInsideZ.UseVisualStyleBackColor = true;
            this.button_EraserInsideZ.Click += new System.EventHandler(this.button_EraserInsideZ_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(15, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 12);
            this.label3.TabIndex = 8;
            this.label3.Text = "高度下限(mm)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(120, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 12);
            this.label2.TabIndex = 9;
            this.label2.Text = "高度上限(mm)";
            // 
            // numericUpDown_Zmax
            // 
            this.numericUpDown_Zmax.DecimalPlaces = 2;
            this.numericUpDown_Zmax.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numericUpDown_Zmax.Location = new System.Drawing.Point(122, 67);
            this.numericUpDown_Zmax.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.numericUpDown_Zmax.Minimum = new decimal(new int[] {
            999,
            0,
            0,
            -2147483648});
            this.numericUpDown_Zmax.Name = "numericUpDown_Zmax";
            this.numericUpDown_Zmax.Size = new System.Drawing.Size(77, 21);
            this.numericUpDown_Zmax.TabIndex = 6;
            this.numericUpDown_Zmax.Value = new decimal(new int[] {
            15,
            0,
            0,
            65536});
            // 
            // numericUpDown_Zmin
            // 
            this.numericUpDown_Zmin.DecimalPlaces = 2;
            this.numericUpDown_Zmin.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numericUpDown_Zmin.Location = new System.Drawing.Point(17, 67);
            this.numericUpDown_Zmin.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.numericUpDown_Zmin.Minimum = new decimal(new int[] {
            999,
            0,
            0,
            -2147483648});
            this.numericUpDown_Zmin.Name = "numericUpDown_Zmin";
            this.numericUpDown_Zmin.Size = new System.Drawing.Size(77, 21);
            this.numericUpDown_Zmin.TabIndex = 5;
            this.numericUpDown_Zmin.Value = new decimal(new int[] {
            15,
            0,
            0,
            -2147418112});
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.button_EraserInsideZ);
            this.groupBox2.Controls.Add(this.numericUpDown_Zmin);
            this.groupBox2.Controls.Add(this.button_EraserOutsideZ);
            this.groupBox2.Controls.Add(this.numericUpDown_Zmax);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(289, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(223, 166);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "高度过滤";
            // 
            // button_Back
            // 
            this.button_Back.Location = new System.Drawing.Point(289, 207);
            this.button_Back.Name = "button_Back";
            this.button_Back.Size = new System.Drawing.Size(75, 23);
            this.button_Back.TabIndex = 13;
            this.button_Back.Text = "撤销";
            this.button_Back.UseVisualStyleBackColor = true;
            this.button_Back.Click += new System.EventHandler(this.button_Back_Click);
            // 
            // button_Go
            // 
            this.button_Go.Location = new System.Drawing.Point(383, 207);
            this.button_Go.Name = "button_Go";
            this.button_Go.Size = new System.Drawing.Size(75, 23);
            this.button_Go.TabIndex = 13;
            this.button_Go.Text = "重做";
            this.button_Go.UseVisualStyleBackColor = true;
            this.button_Go.Click += new System.EventHandler(this.button_Go_Click);
            // 
            // label_index
            // 
            this.label_index.AutoSize = true;
            this.label_index.BackColor = System.Drawing.Color.Transparent;
            this.label_index.Location = new System.Drawing.Point(233, 212);
            this.label_index.Name = "label_index";
            this.label_index.Size = new System.Drawing.Size(11, 12);
            this.label_index.TabIndex = 14;
            this.label_index.Text = "0";
            // 
            // FormEraserParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(524, 261);
            this.Controls.Add(this.label_index);
            this.Controls.Add(this.button_Go);
            this.Controls.Add(this.button_Back);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormEraserParam";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FormEraserParam";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormEraserParam_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_X1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Y2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_X2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Y1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Zmax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Zmin)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.NumericUpDown numericUpDown_X1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button_EraserInsideXY;
        private System.Windows.Forms.Button button_EraserOutsideXY;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.NumericUpDown numericUpDown_Y2;
        public System.Windows.Forms.NumericUpDown numericUpDown_X2;
        public System.Windows.Forms.NumericUpDown numericUpDown_Y1;
        private System.Windows.Forms.Button button_EraserOutsideZ;
        private System.Windows.Forms.Button button_EraserInsideZ;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.NumericUpDown numericUpDown_Zmax;
        public System.Windows.Forms.NumericUpDown numericUpDown_Zmin;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button_Back;
        private System.Windows.Forms.Button button_Go;
        private System.Windows.Forms.Label label_index;
    }
}