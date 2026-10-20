namespace VisionLin
{
    partial class FormCarSet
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCarSet));
            this.dgvProductItemIfo = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnModifyProductItem = new System.Windows.Forms.Button();
            this.btnAddProductItem = new System.Windows.Forms.Button();
            this.btnDeleteProductItem = new System.Windows.Forms.Button();
            this.txtProductId = new System.Windows.Forms.TextBox();
            this.labelID = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.labelCarName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.comboBoxCamParamName = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductItemIfo)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvProductItemIfo
            // 
            this.dgvProductItemIfo.AllowUserToAddRows = false;
            this.dgvProductItemIfo.AllowUserToDeleteRows = false;
            this.dgvProductItemIfo.AllowUserToResizeColumns = false;
            this.dgvProductItemIfo.AllowUserToResizeRows = false;
            this.dgvProductItemIfo.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(192)))), ((int)(((byte)(233)))));
            this.dgvProductItemIfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductItemIfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column4,
            this.Column1,
            this.Column8,
            this.Column2});
            this.dgvProductItemIfo.Location = new System.Drawing.Point(12, 12);
            this.dgvProductItemIfo.MultiSelect = false;
            this.dgvProductItemIfo.Name = "dgvProductItemIfo";
            this.dgvProductItemIfo.ReadOnly = true;
            this.dgvProductItemIfo.RowHeadersVisible = false;
            this.dgvProductItemIfo.RowTemplate.Height = 23;
            this.dgvProductItemIfo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductItemIfo.Size = new System.Drawing.Size(402, 246);
            this.dgvProductItemIfo.TabIndex = 2;
            this.dgvProductItemIfo.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductItemIfo_CellContentClick);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.comboBoxCamParamName);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnModifyProductItem);
            this.groupBox1.Controls.Add(this.btnAddProductItem);
            this.groupBox1.Controls.Add(this.btnDeleteProductItem);
            this.groupBox1.Controls.Add(this.txtProductId);
            this.groupBox1.Controls.Add(this.labelID);
            this.groupBox1.Controls.Add(this.txtProductName);
            this.groupBox1.Controls.Add(this.labelCarName);
            this.groupBox1.Location = new System.Drawing.Point(12, 264);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(402, 134);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "参数信息";
            // 
            // btnModifyProductItem
            // 
            this.btnModifyProductItem.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnModifyProductItem.Image = ((System.Drawing.Image)(resources.GetObject("btnModifyProductItem.Image")));
            this.btnModifyProductItem.Location = new System.Drawing.Point(163, 80);
            this.btnModifyProductItem.Name = "btnModifyProductItem";
            this.btnModifyProductItem.Size = new System.Drawing.Size(82, 39);
            this.btnModifyProductItem.TabIndex = 132;
            this.btnModifyProductItem.Text = "修改";
            this.btnModifyProductItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnModifyProductItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnModifyProductItem.UseVisualStyleBackColor = true;
            this.btnModifyProductItem.Click += new System.EventHandler(this.btnModifyProductItem_Click);
            // 
            // btnAddProductItem
            // 
            this.btnAddProductItem.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAddProductItem.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddProductItem.Image = ((System.Drawing.Image)(resources.GetObject("btnAddProductItem.Image")));
            this.btnAddProductItem.Location = new System.Drawing.Point(28, 80);
            this.btnAddProductItem.Name = "btnAddProductItem";
            this.btnAddProductItem.Size = new System.Drawing.Size(82, 39);
            this.btnAddProductItem.TabIndex = 131;
            this.btnAddProductItem.Text = "增加";
            this.btnAddProductItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAddProductItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAddProductItem.UseVisualStyleBackColor = true;
            this.btnAddProductItem.Click += new System.EventHandler(this.btnAddProductItem_Click);
            // 
            // btnDeleteProductItem
            // 
            this.btnDeleteProductItem.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDeleteProductItem.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnDeleteProductItem.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleteProductItem.Image")));
            this.btnDeleteProductItem.Location = new System.Drawing.Point(297, 80);
            this.btnDeleteProductItem.Name = "btnDeleteProductItem";
            this.btnDeleteProductItem.Size = new System.Drawing.Size(82, 39);
            this.btnDeleteProductItem.TabIndex = 130;
            this.btnDeleteProductItem.Text = "删除";
            this.btnDeleteProductItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDeleteProductItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDeleteProductItem.UseVisualStyleBackColor = true;
            this.btnDeleteProductItem.Click += new System.EventHandler(this.btnDeleteProductItem_Click);
            // 
            // txtProductId
            // 
            this.txtProductId.Location = new System.Drawing.Point(152, 42);
            this.txtProductId.Name = "txtProductId";
            this.txtProductId.Size = new System.Drawing.Size(100, 21);
            this.txtProductId.TabIndex = 3;
            // 
            // labelID
            // 
            this.labelID.AutoSize = true;
            this.labelID.Location = new System.Drawing.Point(150, 27);
            this.labelID.Name = "labelID";
            this.labelID.Size = new System.Drawing.Size(41, 12);
            this.labelID.TabIndex = 2;
            this.labelID.Text = "产品ID";
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(19, 42);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(100, 21);
            this.txtProductName.TabIndex = 1;
            // 
            // labelCarName
            // 
            this.labelCarName.AutoSize = true;
            this.labelCarName.Location = new System.Drawing.Point(17, 27);
            this.labelCarName.Name = "labelCarName";
            this.labelCarName.Size = new System.Drawing.Size(53, 12);
            this.labelCarName.TabIndex = 0;
            this.labelCarName.Text = "产品名称";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(277, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 133;
            this.label1.Text = "相机参数名";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "序号";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 80;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "名称";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "产品ID";
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "相机参数名";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // comboBoxCamParamName
            // 
            this.comboBoxCamParamName.FormattingEnabled = true;
            this.comboBoxCamParamName.Location = new System.Drawing.Point(279, 42);
            this.comboBoxCamParamName.Name = "comboBoxCamParamName";
            this.comboBoxCamParamName.Size = new System.Drawing.Size(100, 20);
            this.comboBoxCamParamName.TabIndex = 134;
            // 
            // FormCarSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(192)))), ((int)(((byte)(233)))));
            this.ClientSize = new System.Drawing.Size(427, 410);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvProductItemIfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCarSet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "产品列表";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormCarSet_FormClosing);
            this.Load += new System.EventHandler(this.FormCarSet_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductItemIfo)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvProductItemIfo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnModifyProductItem;
        private System.Windows.Forms.Button btnAddProductItem;
        private System.Windows.Forms.Button btnDeleteProductItem;
        private System.Windows.Forms.TextBox txtProductId;
        private System.Windows.Forms.Label labelID;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label labelCarName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.ComboBox comboBoxCamParamName;
    }
}

