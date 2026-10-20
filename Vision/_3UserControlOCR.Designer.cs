namespace VisionLin
{
    partial class _3UserControlOCR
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

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.buttonRun = new System.Windows.Forms.Button();
            this.checkBoxAddOCR = new System.Windows.Forms.CheckBox();
            this.textBoxAddOCR = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewResult = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridViewSet = new System.Windows.Forms.DataGridView();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.checkBoxDelete = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxLook = new System.Windows.Forms.TextBox();
            this.buttonAddOCR = new System.Windows.Forms.Button();
            this.buttonTrainfOCR = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.labelTip = new System.Windows.Forms.Label();
            this.checkBoxEnabledConfidenceOCR = new System.Windows.Forms.CheckBox();
            this.groupBox_Tradition_Alg = new System.Windows.Forms.GroupBox();
            this.groupBox_select_Alg = new System.Windows.Forms.GroupBox();
            this.radioButton_AI = new System.Windows.Forms.RadioButton();
            this.radioButton_tradition_alg = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSet)).BeginInit();
            this.groupBox_Tradition_Alg.SuspendLayout();
            this.groupBox_select_Alg.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonRun
            // 
            this.buttonRun.Image = global::VisionLin.Properties.Resources.Start_32px1;
            this.buttonRun.Location = new System.Drawing.Point(791, 371);
            this.buttonRun.Name = "buttonRun";
            this.buttonRun.Size = new System.Drawing.Size(76, 43);
            this.buttonRun.TabIndex = 13;
            this.buttonRun.Text = " 运行";
            this.buttonRun.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonRun.UseVisualStyleBackColor = true;
            this.buttonRun.Click += new System.EventHandler(this.buttonRun_Click);
            // 
            // checkBoxAddOCR
            // 
            this.checkBoxAddOCR.AutoSize = true;
            this.checkBoxAddOCR.Location = new System.Drawing.Point(28, 22);
            this.checkBoxAddOCR.Name = "checkBoxAddOCR";
            this.checkBoxAddOCR.Size = new System.Drawing.Size(90, 16);
            this.checkBoxAddOCR.TabIndex = 14;
            this.checkBoxAddOCR.Text = "添加进OCR库";
            this.checkBoxAddOCR.UseVisualStyleBackColor = true;
            this.checkBoxAddOCR.CheckedChanged += new System.EventHandler(this.checkBoxAddOCR_CheckedChanged);
            // 
            // textBoxAddOCR
            // 
            this.textBoxAddOCR.Enabled = false;
            this.textBoxAddOCR.Location = new System.Drawing.Point(72, 53);
            this.textBoxAddOCR.Name = "textBoxAddOCR";
            this.textBoxAddOCR.Size = new System.Drawing.Size(204, 21);
            this.textBoxAddOCR.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(269, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 16;
            this.label1.Text = "结果";
            // 
            // dataGridViewResult
            // 
            this.dataGridViewResult.AllowUserToAddRows = false;
            this.dataGridViewResult.AllowUserToDeleteRows = false;
            this.dataGridViewResult.AllowUserToResizeColumns = false;
            this.dataGridViewResult.AllowUserToResizeRows = false;
            this.dataGridViewResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResult.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewResult.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewResult.Location = new System.Drawing.Point(271, 25);
            this.dataGridViewResult.Name = "dataGridViewResult";
            this.dataGridViewResult.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewResult.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewResult.RowHeadersWidth = 60;
            this.dataGridViewResult.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridViewResult.RowTemplate.Height = 23;
            this.dataGridViewResult.Size = new System.Drawing.Size(262, 383);
            this.dataGridViewResult.TabIndex = 18;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "字符";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column1.Width = 60;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "分数";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column2.Width = 140;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 19;
            this.label2.Text = "设置";
            // 
            // dataGridViewSet
            // 
            this.dataGridViewSet.AllowUserToAddRows = false;
            this.dataGridViewSet.AllowUserToDeleteRows = false;
            this.dataGridViewSet.AllowUserToResizeColumns = false;
            this.dataGridViewSet.AllowUserToResizeRows = false;
            this.dataGridViewSet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column3,
            this.Column4});
            this.dataGridViewSet.Location = new System.Drawing.Point(30, 25);
            this.dataGridViewSet.Name = "dataGridViewSet";
            this.dataGridViewSet.RowHeadersVisible = false;
            this.dataGridViewSet.RowHeadersWidth = 60;
            this.dataGridViewSet.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridViewSet.RowTemplate.Height = 23;
            this.dataGridViewSet.Size = new System.Drawing.Size(208, 383);
            this.dataGridViewSet.TabIndex = 20;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "字符";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column3.Width = 60;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "分数";
            this.Column4.Name = "Column4";
            this.Column4.Width = 128;
            // 
            // checkBoxDelete
            // 
            this.checkBoxDelete.AutoSize = true;
            this.checkBoxDelete.Enabled = false;
            this.checkBoxDelete.Location = new System.Drawing.Point(168, 22);
            this.checkBoxDelete.Name = "checkBoxDelete";
            this.checkBoxDelete.Size = new System.Drawing.Size(108, 16);
            this.checkBoxDelete.TabIndex = 21;
            this.checkBoxDelete.Text = "添加前删除旧库";
            this.checkBoxDelete.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 96);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 33;
            this.label5.Text = "对位参考";
            // 
            // textBoxLook
            // 
            this.textBoxLook.Enabled = false;
            this.textBoxLook.Location = new System.Drawing.Point(72, 93);
            this.textBoxLook.Name = "textBoxLook";
            this.textBoxLook.ReadOnly = true;
            this.textBoxLook.Size = new System.Drawing.Size(204, 21);
            this.textBoxLook.TabIndex = 32;
            this.textBoxLook.Text = "1234567890123456789";
            // 
            // buttonAddOCR
            // 
            this.buttonAddOCR.Location = new System.Drawing.Point(72, 132);
            this.buttonAddOCR.Name = "buttonAddOCR";
            this.buttonAddOCR.Size = new System.Drawing.Size(76, 43);
            this.buttonAddOCR.TabIndex = 34;
            this.buttonAddOCR.Text = "添加";
            this.buttonAddOCR.UseVisualStyleBackColor = true;
            this.buttonAddOCR.Click += new System.EventHandler(this.buttonAddOCR_Click);
            // 
            // buttonTrainfOCR
            // 
            this.buttonTrainfOCR.Location = new System.Drawing.Point(200, 132);
            this.buttonTrainfOCR.Name = "buttonTrainfOCR";
            this.buttonTrainfOCR.Size = new System.Drawing.Size(76, 43);
            this.buttonTrainfOCR.TabIndex = 34;
            this.buttonTrainfOCR.Text = "训练";
            this.buttonTrainfOCR.UseVisualStyleBackColor = true;
            this.buttonTrainfOCR.Click += new System.EventHandler(this.buttonTrainfOCR_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(119, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 35;
            this.label3.Text = "状态：";
            // 
            // labelTip
            // 
            this.labelTip.AutoSize = true;
            this.labelTip.Location = new System.Drawing.Point(166, 197);
            this.labelTip.Name = "labelTip";
            this.labelTip.Size = new System.Drawing.Size(41, 12);
            this.labelTip.TabIndex = 36;
            this.labelTip.Text = "未更改";
            // 
            // checkBoxEnabledConfidenceOCR
            // 
            this.checkBoxEnabledConfidenceOCR.AutoSize = true;
            this.checkBoxEnabledConfidenceOCR.Location = new System.Drawing.Point(111, 224);
            this.checkBoxEnabledConfidenceOCR.Name = "checkBoxEnabledConfidenceOCR";
            this.checkBoxEnabledConfidenceOCR.Size = new System.Drawing.Size(96, 16);
            this.checkBoxEnabledConfidenceOCR.TabIndex = 37;
            this.checkBoxEnabledConfidenceOCR.Text = "启用分数过滤";
            this.checkBoxEnabledConfidenceOCR.UseVisualStyleBackColor = true;
            // 
            // groupBox_Tradition_Alg
            // 
            this.groupBox_Tradition_Alg.Controls.Add(this.checkBoxEnabledConfidenceOCR);
            this.groupBox_Tradition_Alg.Controls.Add(this.labelTip);
            this.groupBox_Tradition_Alg.Controls.Add(this.checkBoxDelete);
            this.groupBox_Tradition_Alg.Controls.Add(this.label3);
            this.groupBox_Tradition_Alg.Controls.Add(this.textBoxLook);
            this.groupBox_Tradition_Alg.Controls.Add(this.buttonTrainfOCR);
            this.groupBox_Tradition_Alg.Controls.Add(this.textBoxAddOCR);
            this.groupBox_Tradition_Alg.Controls.Add(this.label5);
            this.groupBox_Tradition_Alg.Controls.Add(this.checkBoxAddOCR);
            this.groupBox_Tradition_Alg.Controls.Add(this.buttonAddOCR);
            this.groupBox_Tradition_Alg.Location = new System.Drawing.Point(539, 109);
            this.groupBox_Tradition_Alg.Name = "groupBox_Tradition_Alg";
            this.groupBox_Tradition_Alg.Size = new System.Drawing.Size(317, 256);
            this.groupBox_Tradition_Alg.TabIndex = 38;
            this.groupBox_Tradition_Alg.TabStop = false;
            this.groupBox_Tradition_Alg.Text = "传统算法";
            // 
            // groupBox_select_Alg
            // 
            this.groupBox_select_Alg.Controls.Add(this.radioButton_AI);
            this.groupBox_select_Alg.Controls.Add(this.radioButton_tradition_alg);
            this.groupBox_select_Alg.Location = new System.Drawing.Point(539, 10);
            this.groupBox_select_Alg.Name = "groupBox_select_Alg";
            this.groupBox_select_Alg.Size = new System.Drawing.Size(317, 74);
            this.groupBox_select_Alg.TabIndex = 39;
            this.groupBox_select_Alg.TabStop = false;
            this.groupBox_select_Alg.Text = "算法选择";
            // 
            // radioButton_AI
            // 
            this.radioButton_AI.AutoSize = true;
            this.radioButton_AI.Location = new System.Drawing.Point(168, 30);
            this.radioButton_AI.Name = "radioButton_AI";
            this.radioButton_AI.Size = new System.Drawing.Size(35, 16);
            this.radioButton_AI.TabIndex = 0;
            this.radioButton_AI.Text = "AI";
            this.radioButton_AI.UseVisualStyleBackColor = true;
            // 
            // radioButton_tradition_alg
            // 
            this.radioButton_tradition_alg.AutoSize = true;
            this.radioButton_tradition_alg.Checked = true;
            this.radioButton_tradition_alg.Location = new System.Drawing.Point(28, 30);
            this.radioButton_tradition_alg.Name = "radioButton_tradition_alg";
            this.radioButton_tradition_alg.Size = new System.Drawing.Size(71, 16);
            this.radioButton_tradition_alg.TabIndex = 0;
            this.radioButton_tradition_alg.TabStop = true;
            this.radioButton_tradition_alg.Text = "传统算法";
            this.radioButton_tradition_alg.UseVisualStyleBackColor = true;
            // 
            // _3UserControlOCR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox_select_Alg);
            this.Controls.Add(this.groupBox_Tradition_Alg);
            this.Controls.Add(this.dataGridViewSet);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridViewResult);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonRun);
            this.Name = "_3UserControlOCR";
            this.Size = new System.Drawing.Size(870, 417);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSet)).EndInit();
            this.groupBox_Tradition_Alg.ResumeLayout(false);
            this.groupBox_Tradition_Alg.PerformLayout();
            this.groupBox_select_Alg.ResumeLayout(false);
            this.groupBox_select_Alg.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonRun;
        private System.Windows.Forms.CheckBox checkBoxAddOCR;
        private System.Windows.Forms.TextBox textBoxAddOCR;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewResult;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridViewSet;
        private System.Windows.Forms.CheckBox checkBoxDelete;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxLook;
        private System.Windows.Forms.Button buttonAddOCR;
        private System.Windows.Forms.Button buttonTrainfOCR;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelTip;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.CheckBox checkBoxEnabledConfidenceOCR;
        private System.Windows.Forms.GroupBox groupBox_Tradition_Alg;
        private System.Windows.Forms.GroupBox groupBox_select_Alg;
        private System.Windows.Forms.RadioButton radioButton_AI;
        private System.Windows.Forms.RadioButton radioButton_tradition_alg;
    }
}
