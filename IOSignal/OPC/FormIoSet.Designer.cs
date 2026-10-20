namespace IOSignal
{
    partial class FormIoSet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormIoSet));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.dataGridViewDI = new System.Windows.Forms.DataGridView();
            this.ColumnDI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDIaddress = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewDO = new System.Windows.Forms.DataGridView();
            this.ColumnDO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDOaddress = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDI)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDO)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(512, 464);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(82, 40);
            this.btnCancel.TabIndex = 112;
            this.btnCancel.Text = "取消";
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(424, 464);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(82, 40);
            this.btnSubmit.TabIndex = 111;
            this.btnSubmit.Text = "保存";
            this.btnSubmit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // dataGridViewDI
            // 
            this.dataGridViewDI.AllowUserToAddRows = false;
            this.dataGridViewDI.AllowUserToDeleteRows = false;
            this.dataGridViewDI.AllowUserToResizeRows = false;
            this.dataGridViewDI.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDI.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnDI,
            this.ColumnDIaddress});
            this.dataGridViewDI.Location = new System.Drawing.Point(26, 35);
            this.dataGridViewDI.Name = "dataGridViewDI";
            this.dataGridViewDI.RowHeadersVisible = false;
            this.dataGridViewDI.RowTemplate.Height = 23;
            this.dataGridViewDI.Size = new System.Drawing.Size(254, 420);
            this.dataGridViewDI.TabIndex = 113;
            this.dataGridViewDI.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewDI_CellEndEdit);
            // 
            // ColumnDI
            // 
            this.ColumnDI.HeaderText = "DI";
            this.ColumnDI.Name = "ColumnDI";
            this.ColumnDI.ReadOnly = true;
            // 
            // ColumnDIaddress
            // 
            this.ColumnDIaddress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ColumnDIaddress.HeaderText = "寄存器";
            this.ColumnDIaddress.Name = "ColumnDIaddress";
            this.ColumnDIaddress.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColumnDIaddress.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ColumnDIaddress.Width = 130;
            // 
            // dataGridViewDO
            // 
            this.dataGridViewDO.AllowUserToAddRows = false;
            this.dataGridViewDO.AllowUserToDeleteRows = false;
            this.dataGridViewDO.AllowUserToResizeRows = false;
            this.dataGridViewDO.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDO.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnDO,
            this.ColumnDOaddress});
            this.dataGridViewDO.Location = new System.Drawing.Point(307, 35);
            this.dataGridViewDO.Name = "dataGridViewDO";
            this.dataGridViewDO.RowHeadersVisible = false;
            this.dataGridViewDO.RowTemplate.Height = 23;
            this.dataGridViewDO.Size = new System.Drawing.Size(254, 420);
            this.dataGridViewDO.TabIndex = 114;
            this.dataGridViewDO.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewDO_CellEndEdit);
            // 
            // ColumnDO
            // 
            this.ColumnDO.HeaderText = "DO";
            this.ColumnDO.Name = "ColumnDO";
            this.ColumnDO.ReadOnly = true;
            // 
            // ColumnDOaddress
            // 
            this.ColumnDOaddress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ColumnDOaddress.HeaderText = "寄存器";
            this.ColumnDOaddress.Name = "ColumnDOaddress";
            this.ColumnDOaddress.Width = 130;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(24, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 12);
            this.label1.TabIndex = 115;
            this.label1.Text = "输入信号设置：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(305, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 12);
            this.label2.TabIndex = 115;
            this.label2.Text = "输出信号设置：";
            // 
            // FormIoSet
            // 
            this.AcceptButton = this.btnSubmit;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(606, 516);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewDO);
            this.Controls.Add(this.dataGridViewDI);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSubmit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormIoSet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "IO";
            this.Load += new System.EventHandler(this.FrmIO_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormIoSet_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDI)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDO)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.DataGridView dataGridViewDI;
        private System.Windows.Forms.DataGridView dataGridViewDO;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDI;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColumnDIaddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDO;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColumnDOaddress;
    }
}