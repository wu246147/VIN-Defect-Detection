namespace VisionLin
{
    partial class FormResults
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormResults));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.labelRunNum = new System.Windows.Forms.Label();
            this.labelOKNum = new System.Windows.Forms.Label();
            this.labelNGNum = new System.Windows.Forms.Label();
            this.labelRunTime = new System.Windows.Forms.Label();
            this.button_xuan = new System.Windows.Forms.Button();
            this.textBox_xuan = new System.Windows.Forms.TextBox();
            this.buttonWait = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.labelAllNum = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.labelFinishTime = new System.Windows.Forms.Label();
            this.buttonAllXuan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column7,
            this.Column5,
            this.Column6});
            this.dataGridView1.Location = new System.Drawing.Point(12, 33);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.Size = new System.Drawing.Size(615, 359);
            this.dataGridView1.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "路径";
            this.Column1.Name = "Column1";
            this.Column1.Width = 130;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "车架号";
            this.Column2.Name = "Column2";
            this.Column2.Width = 130;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "位置";
            this.Column3.Name = "Column3";
            this.Column3.Width = 52;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "深度";
            this.Column4.Name = "Column4";
            this.Column4.Width = 52;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "槽宽";
            this.Column7.Name = "Column7";
            this.Column7.Width = 52;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "缺陷";
            this.Column5.Name = "Column5";
            this.Column5.Width = 52;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "结果";
            this.Column6.Name = "Column6";
            this.Column6.Width = 52;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(663, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "总数：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(663, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "OK数：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(663, 117);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "NG数：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(663, 147);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = "耗时：";
            // 
            // labelRunNum
            // 
            this.labelRunNum.AutoSize = true;
            this.labelRunNum.BackColor = System.Drawing.Color.Transparent;
            this.labelRunNum.Location = new System.Drawing.Point(710, 57);
            this.labelRunNum.Name = "labelRunNum";
            this.labelRunNum.Size = new System.Drawing.Size(17, 12);
            this.labelRunNum.TabIndex = 3;
            this.labelRunNum.Text = "--";
            // 
            // labelOKNum
            // 
            this.labelOKNum.AutoSize = true;
            this.labelOKNum.BackColor = System.Drawing.Color.Transparent;
            this.labelOKNum.Location = new System.Drawing.Point(710, 87);
            this.labelOKNum.Name = "labelOKNum";
            this.labelOKNum.Size = new System.Drawing.Size(17, 12);
            this.labelOKNum.TabIndex = 3;
            this.labelOKNum.Text = "--";
            // 
            // labelNGNum
            // 
            this.labelNGNum.AutoSize = true;
            this.labelNGNum.BackColor = System.Drawing.Color.Transparent;
            this.labelNGNum.Location = new System.Drawing.Point(710, 117);
            this.labelNGNum.Name = "labelNGNum";
            this.labelNGNum.Size = new System.Drawing.Size(17, 12);
            this.labelNGNum.TabIndex = 3;
            this.labelNGNum.Text = "--";
            // 
            // labelRunTime
            // 
            this.labelRunTime.AutoSize = true;
            this.labelRunTime.BackColor = System.Drawing.Color.Transparent;
            this.labelRunTime.Location = new System.Drawing.Point(710, 147);
            this.labelRunTime.Name = "labelRunTime";
            this.labelRunTime.Size = new System.Drawing.Size(17, 12);
            this.labelRunTime.TabIndex = 3;
            this.labelRunTime.Text = "--";
            // 
            // button_xuan
            // 
            this.button_xuan.Location = new System.Drawing.Point(471, 5);
            this.button_xuan.Name = "button_xuan";
            this.button_xuan.Size = new System.Drawing.Size(75, 23);
            this.button_xuan.TabIndex = 4;
            this.button_xuan.Text = "筛选";
            this.button_xuan.UseVisualStyleBackColor = true;
            this.button_xuan.Click += new System.EventHandler(this.button_xuan_Click);
            // 
            // textBox_xuan
            // 
            this.textBox_xuan.Location = new System.Drawing.Point(23, 6);
            this.textBox_xuan.Name = "textBox_xuan";
            this.textBox_xuan.Size = new System.Drawing.Size(442, 21);
            this.textBox_xuan.TabIndex = 5;
            this.textBox_xuan.Text = "位置=\'OK\' AND (深度=\'NG\' OR 槽宽=\'NG\' OR 缺陷=\'NG\')";
            // 
            // buttonWait
            // 
            this.buttonWait.Location = new System.Drawing.Point(680, 290);
            this.buttonWait.Name = "buttonWait";
            this.buttonWait.Size = new System.Drawing.Size(75, 23);
            this.buttonWait.TabIndex = 6;
            this.buttonWait.Text = "开始";
            this.buttonWait.UseVisualStyleBackColor = true;
            this.buttonWait.Click += new System.EventHandler(this.buttonWait_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(651, 57);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 1;
            this.label5.Text = "运行数：";
            // 
            // labelAllNum
            // 
            this.labelAllNum.AutoSize = true;
            this.labelAllNum.BackColor = System.Drawing.Color.Transparent;
            this.labelAllNum.Location = new System.Drawing.Point(710, 28);
            this.labelAllNum.Name = "labelAllNum";
            this.labelAllNum.Size = new System.Drawing.Size(17, 12);
            this.labelAllNum.TabIndex = 3;
            this.labelAllNum.Text = "--";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(639, 175);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 12);
            this.label6.TabIndex = 2;
            this.label6.Text = "剩余时间：";
            // 
            // labelFinishTime
            // 
            this.labelFinishTime.AutoSize = true;
            this.labelFinishTime.BackColor = System.Drawing.Color.Transparent;
            this.labelFinishTime.Location = new System.Drawing.Point(710, 175);
            this.labelFinishTime.Name = "labelFinishTime";
            this.labelFinishTime.Size = new System.Drawing.Size(17, 12);
            this.labelFinishTime.TabIndex = 3;
            this.labelFinishTime.Text = "--";
            // 
            // buttonAllXuan
            // 
            this.buttonAllXuan.Location = new System.Drawing.Point(552, 5);
            this.buttonAllXuan.Name = "buttonAllXuan";
            this.buttonAllXuan.Size = new System.Drawing.Size(75, 23);
            this.buttonAllXuan.TabIndex = 4;
            this.buttonAllXuan.Text = "全选";
            this.buttonAllXuan.UseVisualStyleBackColor = true;
            this.buttonAllXuan.Click += new System.EventHandler(this.buttonAllXuan_Click);
            // 
            // FormResults
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(836, 404);
            this.Controls.Add(this.buttonWait);
            this.Controls.Add(this.textBox_xuan);
            this.Controls.Add(this.buttonAllXuan);
            this.Controls.Add(this.button_xuan);
            this.Controls.Add(this.labelAllNum);
            this.Controls.Add(this.labelFinishTime);
            this.Controls.Add(this.labelRunTime);
            this.Controls.Add(this.labelNGNum);
            this.Controls.Add(this.labelOKNum);
            this.Controls.Add(this.labelRunNum);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormResults";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "批量检测结果";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormResults_FormClosing);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormResults_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label labelRunNum;
        private System.Windows.Forms.Label labelOKNum;
        private System.Windows.Forms.Label labelNGNum;
        private System.Windows.Forms.Label labelRunTime;
        private System.Windows.Forms.Button button_xuan;
        private System.Windows.Forms.TextBox textBox_xuan;
        private System.Windows.Forms.Button buttonWait;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labelAllNum;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label labelFinishTime;
        private System.Windows.Forms.Button buttonAllXuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
    }
}