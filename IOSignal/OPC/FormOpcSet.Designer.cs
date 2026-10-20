namespace IOSignal
{
    partial class FormOpcSet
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("客户端");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormOpcSet));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkIsActiveSerial = new System.Windows.Forms.CheckBox();
            this.cmbSvrName = new System.Windows.Forms.ComboBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.btnConnect = new System.Windows.Forms.Button();
            this.treeViewOpcItemInfo = new System.Windows.Forms.TreeView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolStripMenuItemAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemDel = new System.Windows.Forms.ToolStripMenuItem();
            this.btnWrite = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.btnMaxAge = new System.Windows.Forms.Button();
            this.dataGridViewItemInfo = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAdvise = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.buttonIOSet = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewItemInfo)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.chkIsActiveSerial);
            this.groupBox1.Controls.Add(this.cmbSvrName);
            this.groupBox1.Controls.Add(this.Label5);
            this.groupBox1.Controls.Add(this.btnConnect);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 113);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "服务器信息";
            // 
            // chkIsActiveSerial
            // 
            this.chkIsActiveSerial.AutoSize = true;
            this.chkIsActiveSerial.Location = new System.Drawing.Point(9, 48);
            this.chkIsActiveSerial.Name = "chkIsActiveSerial";
            this.chkIsActiveSerial.Size = new System.Drawing.Size(108, 16);
            this.chkIsActiveSerial.TabIndex = 116;
            this.chkIsActiveSerial.Text = "IsActiveSerial";
            this.chkIsActiveSerial.UseVisualStyleBackColor = true;
            // 
            // cmbSvrName
            // 
            this.cmbSvrName.FormattingEnabled = true;
            this.cmbSvrName.Location = new System.Drawing.Point(60, 20);
            this.cmbSvrName.Name = "cmbSvrName";
            this.cmbSvrName.Size = new System.Drawing.Size(124, 20);
            this.cmbSvrName.TabIndex = 114;
            this.cmbSvrName.Text = "Takebishi.Dxp.5";
            this.cmbSvrName.DropDown += new System.EventHandler(this.cmbSvrName_SelectedIndexChanged);
            // 
            // Label5
            // 
            this.Label5.BackColor = System.Drawing.Color.Transparent;
            this.Label5.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label5.Location = new System.Drawing.Point(6, 20);
            this.Label5.Name = "Label5";
            this.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label5.Size = new System.Drawing.Size(48, 19);
            this.Label5.TabIndex = 113;
            this.Label5.Text = "服务器";
            this.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.SystemColors.Control;
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnect.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnConnect.Location = new System.Drawing.Point(99, 69);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnConnect.Size = new System.Drawing.Size(85, 38);
            this.btnConnect.TabIndex = 100;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // treeViewOpcItemInfo
            // 
            this.treeViewOpcItemInfo.ContextMenuStrip = this.contextMenuStrip1;
            this.treeViewOpcItemInfo.Location = new System.Drawing.Point(9, 20);
            this.treeViewOpcItemInfo.Name = "treeViewOpcItemInfo";
            treeNode1.Name = "节点0";
            treeNode1.Text = "客户端";
            this.treeViewOpcItemInfo.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1});
            this.treeViewOpcItemInfo.Size = new System.Drawing.Size(200, 193);
            this.treeViewOpcItemInfo.TabIndex = 115;
            this.treeViewOpcItemInfo.DrawNode += new System.Windows.Forms.DrawTreeNodeEventHandler(this.treeViewOpcItemInfo_DrawNode);
            this.treeViewOpcItemInfo.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeViewOpcItemInfo_AfterSelect);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItemAdd,
            this.ToolStripMenuItemDel});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(101, 48);
            // 
            // ToolStripMenuItemAdd
            // 
            this.ToolStripMenuItemAdd.Name = "ToolStripMenuItemAdd";
            this.ToolStripMenuItemAdd.Size = new System.Drawing.Size(100, 22);
            this.ToolStripMenuItemAdd.Text = "添加";
            this.ToolStripMenuItemAdd.Click += new System.EventHandler(this.ToolStripMenuItemAdd_Click);
            // 
            // ToolStripMenuItemDel
            // 
            this.ToolStripMenuItemDel.Name = "ToolStripMenuItemDel";
            this.ToolStripMenuItemDel.Size = new System.Drawing.Size(100, 22);
            this.ToolStripMenuItemDel.Text = "删除";
            this.ToolStripMenuItemDel.Click += new System.EventHandler(this.ToolStripMenuItemDel_Click);
            // 
            // btnWrite
            // 
            this.btnWrite.BackColor = System.Drawing.SystemColors.Control;
            this.btnWrite.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnWrite.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWrite.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnWrite.Location = new System.Drawing.Point(152, 63);
            this.btnWrite.Name = "btnWrite";
            this.btnWrite.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnWrite.Size = new System.Drawing.Size(105, 37);
            this.btnWrite.TabIndex = 102;
            this.btnWrite.Text = "Write";
            this.btnWrite.UseVisualStyleBackColor = false;
            this.btnWrite.Click += new System.EventHandler(this.btnWrite_Click);
            // 
            // btnRead
            // 
            this.btnRead.BackColor = System.Drawing.SystemColors.Control;
            this.btnRead.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnRead.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRead.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnRead.Location = new System.Drawing.Point(152, 20);
            this.btnRead.Name = "btnRead";
            this.btnRead.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnRead.Size = new System.Drawing.Size(105, 37);
            this.btnRead.TabIndex = 101;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = false;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btnMaxAge
            // 
            this.btnMaxAge.BackColor = System.Drawing.SystemColors.Control;
            this.btnMaxAge.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnMaxAge.Enabled = false;
            this.btnMaxAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMaxAge.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnMaxAge.Location = new System.Drawing.Point(27, 20);
            this.btnMaxAge.Name = "btnMaxAge";
            this.btnMaxAge.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnMaxAge.Size = new System.Drawing.Size(105, 37);
            this.btnMaxAge.TabIndex = 116;
            this.btnMaxAge.Text = "MaxAge ON";
            this.btnMaxAge.UseVisualStyleBackColor = false;
            // 
            // dataGridViewItemInfo
            // 
            this.dataGridViewItemInfo.AllowUserToAddRows = false;
            this.dataGridViewItemInfo.AllowUserToDeleteRows = false;
            this.dataGridViewItemInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewItemInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dataGridViewItemInfo.Location = new System.Drawing.Point(225, 20);
            this.dataGridViewItemInfo.Name = "dataGridViewItemInfo";
            this.dataGridViewItemInfo.ReadOnly = true;
            this.dataGridViewItemInfo.RowHeadersVisible = false;
            this.dataGridViewItemInfo.RowTemplate.Height = 23;
            this.dataGridViewItemInfo.Size = new System.Drawing.Size(397, 193);
            this.dataGridViewItemInfo.TabIndex = 117;
            this.dataGridViewItemInfo.DoubleClick += new System.EventHandler(this.dataGridViewItemInfo_DoubleClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Item Name";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Value";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Time";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Quality";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // btnAdvise
            // 
            this.btnAdvise.BackColor = System.Drawing.SystemColors.Control;
            this.btnAdvise.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnAdvise.Enabled = false;
            this.btnAdvise.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdvise.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAdvise.Location = new System.Drawing.Point(27, 63);
            this.btnAdvise.Name = "btnAdvise";
            this.btnAdvise.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnAdvise.Size = new System.Drawing.Size(105, 37);
            this.btnAdvise.TabIndex = 118;
            this.btnAdvise.Text = "Advise";
            this.btnAdvise.UseVisualStyleBackColor = false;
            this.btnAdvise.Click += new System.EventHandler(this.btnAdvise_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.dataGridViewItemInfo);
            this.groupBox2.Controls.Add(this.treeViewOpcItemInfo);
            this.groupBox2.Location = new System.Drawing.Point(12, 131);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(634, 232);
            this.groupBox2.TabIndex = 121;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "组信息区";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.btnAdvise);
            this.groupBox3.Controls.Add(this.btnRead);
            this.groupBox3.Controls.Add(this.btnWrite);
            this.groupBox3.Controls.Add(this.btnMaxAge);
            this.groupBox3.Enabled = false;
            this.groupBox3.Location = new System.Drawing.Point(218, 12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(285, 113);
            this.groupBox3.TabIndex = 122;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "控制区";
            // 
            // buttonIOSet
            // 
            this.buttonIOSet.BackColor = System.Drawing.SystemColors.Control;
            this.buttonIOSet.Cursor = System.Windows.Forms.Cursors.Default;
            this.buttonIOSet.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonIOSet.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonIOSet.Location = new System.Drawing.Point(529, 75);
            this.buttonIOSet.Name = "buttonIOSet";
            this.buttonIOSet.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonIOSet.Size = new System.Drawing.Size(105, 37);
            this.buttonIOSet.TabIndex = 120;
            this.buttonIOSet.Text = "信号分配";
            this.buttonIOSet.UseVisualStyleBackColor = false;
            this.buttonIOSet.Click += new System.EventHandler(this.buttonIOSet_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.BackColor = System.Drawing.SystemColors.Control;
            this.buttonSave.Cursor = System.Windows.Forms.Cursors.Default;
            this.buttonSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSave.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonSave.Location = new System.Drawing.Point(529, 32);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonSave.Size = new System.Drawing.Size(105, 37);
            this.buttonSave.TabIndex = 102;
            this.buttonSave.Text = "保存参数";
            this.buttonSave.UseVisualStyleBackColor = false;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // FormOpcSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(656, 376);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonIOSet);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormOpcSet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "OPC通讯设置";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormOpcSet_FormClosing);
            this.Load += new System.EventHandler(this.FormOpcSet_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormOpcSet_Paint);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewItemInfo)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbSvrName;
        private System.Windows.Forms.Label Label5;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.TreeView treeViewOpcItemInfo;
        private System.Windows.Forms.Button btnWrite;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btnMaxAge;
        private System.Windows.Forms.DataGridView dataGridViewItemInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Button btnAdvise;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemAdd;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemDel;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox chkIsActiveSerial;
        private System.Windows.Forms.Button buttonIOSet;
        private System.Windows.Forms.Button buttonSave;
    }
}