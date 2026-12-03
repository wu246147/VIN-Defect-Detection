namespace VisionLin
{
    partial class _9UserControlResult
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

        /// <summary>在 UI 线程创建结果表、整体判定和图片保存控件，将逐字符高度列放在字符间隔后面。</summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.buttonRun = new System.Windows.Forms.Button();
            this.dataGridViewResult = new System.Windows.Forms.DataGridView();
            this.Column13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCharacterHeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button_folder = new System.Windows.Forms.Button();
            this.textBox_ImagePath = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.checkBox_SaveNGImage = new System.Windows.Forms.CheckBox();
            this.checkBox_SaveOKImage = new System.Windows.Forms.CheckBox();
            this.label_Result = new System.Windows.Forms.Label();
            this.label_lengthAll = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label_angleAll = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label_yAll = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label_xAll = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.checkBox_saveOKimageData = new System.Windows.Forms.CheckBox();
            this.checkBox_saveNGimageData = new System.Windows.Forms.CheckBox();
            this.label_levelness = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDown_saveLimitTime = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_saveLimitTime)).BeginInit();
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
            // dataGridViewResult
            // 
            this.dataGridViewResult.AllowUserToAddRows = false;
            this.dataGridViewResult.AllowUserToDeleteRows = false;
            this.dataGridViewResult.AllowUserToResizeColumns = false;
            this.dataGridViewResult.AllowUserToResizeRows = false;
            this.dataGridViewResult.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewResult.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewResult.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column13,
            this.Column1,
            this.Column7,
            this.Column8,
            this.Column9,
            this.Column10,
            this.Column4,
            this.ColumnCharacterHeight,
            this.Column3,
            this.Column11,
            this.Column12,
            this.Column5,
            this.Column6,
            this.Column2});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewResult.DefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridViewResult.Location = new System.Drawing.Point(6, 15);
            this.dataGridViewResult.Name = "dataGridViewResult";
            this.dataGridViewResult.ReadOnly = true;
            this.dataGridViewResult.RowHeadersVisible = false;
            this.dataGridViewResult.RowHeadersWidth = 35;
            this.dataGridViewResult.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridViewResult.RowTemplate.Height = 23;
            this.dataGridViewResult.Size = new System.Drawing.Size(659, 386);
            this.dataGridViewResult.TabIndex = 25;
            // 
            // Column13
            // 
            this.Column13.HeaderText = "序号";
            this.Column13.Name = "Column13";
            this.Column13.ReadOnly = true;
            this.Column13.Width = 38;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "内容";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column1.Width = 33;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "上下";
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            this.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column7.Width = 37;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "左右";
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            this.Column8.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column8.Width = 45;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "角度°";
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            this.Column9.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column9.Width = 46;
            // 
            // Column10
            // 
            this.Column10.HeaderText = "高低偏差";
            this.Column10.Name = "Column10";
            this.Column10.ReadOnly = true;
            this.Column10.Width = 55;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "字符间隔";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 55;
            //
            // 字符高度列
            //
            this.ColumnCharacterHeight.DefaultCellStyle.Format = "0.00";
            this.ColumnCharacterHeight.HeaderText = "字符高度";
            this.ColumnCharacterHeight.Name = "ColumnCharacterHeight";
            this.ColumnCharacterHeight.ReadOnly = true;
            this.ColumnCharacterHeight.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColumnCharacterHeight.ToolTipText = "字符高度（mm）";
            this.ColumnCharacterHeight.Width = 55;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "深度";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 36;
            // 
            // Column11
            // 
            this.Column11.HeaderText = "最小槽深";
            this.Column11.Name = "Column11";
            this.Column11.ReadOnly = true;
            this.Column11.Width = 55;
            // 
            // Column12
            // 
            this.Column12.HeaderText = "最大槽深";
            this.Column12.Name = "Column12";
            this.Column12.ReadOnly = true;
            this.Column12.Width = 55;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "最小槽宽";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 55;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "最大槽宽";
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            this.Column6.Width = 55;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "缺陷";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 33;
            // 
            // button_folder
            // 
            this.button_folder.Image = global::VisionLin.Properties.Resources.openProg_32px;
            this.button_folder.Location = new System.Drawing.Point(787, 135);
            this.button_folder.Name = "button_folder";
            this.button_folder.Size = new System.Drawing.Size(76, 43);
            this.button_folder.TabIndex = 28;
            this.button_folder.Text = " 浏览";
            this.button_folder.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_folder.UseVisualStyleBackColor = true;
            this.button_folder.Click += new System.EventHandler(this.button_folder_Click);
            // 
            // textBox_ImagePath
            // 
            this.textBox_ImagePath.Location = new System.Drawing.Point(669, 84);
            this.textBox_ImagePath.Multiline = true;
            this.textBox_ImagePath.Name = "textBox_ImagePath";
            this.textBox_ImagePath.Size = new System.Drawing.Size(194, 45);
            this.textBox_ImagePath.TabIndex = 27;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(667, 69);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 12);
            this.label3.TabIndex = 26;
            this.label3.Text = "图片保存路径：";
            // 
            // checkBox_SaveNGImage
            // 
            this.checkBox_SaveNGImage.AutoSize = true;
            this.checkBox_SaveNGImage.Location = new System.Drawing.Point(771, 42);
            this.checkBox_SaveNGImage.Name = "checkBox_SaveNGImage";
            this.checkBox_SaveNGImage.Size = new System.Drawing.Size(96, 16);
            this.checkBox_SaveNGImage.TabIndex = 30;
            this.checkBox_SaveNGImage.Text = "保存NG合成图";
            this.checkBox_SaveNGImage.UseVisualStyleBackColor = true;
            // 
            // checkBox_SaveOKImage
            // 
            this.checkBox_SaveOKImage.AutoSize = true;
            this.checkBox_SaveOKImage.Location = new System.Drawing.Point(669, 42);
            this.checkBox_SaveOKImage.Name = "checkBox_SaveOKImage";
            this.checkBox_SaveOKImage.Size = new System.Drawing.Size(96, 16);
            this.checkBox_SaveOKImage.TabIndex = 29;
            this.checkBox_SaveOKImage.Text = "保存OK合成图";
            this.checkBox_SaveOKImage.UseVisualStyleBackColor = true;
            // 
            // label_Result
            // 
            this.label_Result.AutoSize = true;
            this.label_Result.Font = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_Result.Location = new System.Drawing.Point(667, 373);
            this.label_Result.Name = "label_Result";
            this.label_Result.Size = new System.Drawing.Size(40, 27);
            this.label_Result.TabIndex = 31;
            this.label_Result.Text = "--";
            // 
            // label_lengthAll
            // 
            this.label_lengthAll.AutoSize = true;
            this.label_lengthAll.Location = new System.Drawing.Point(756, 320);
            this.label_lengthAll.Name = "label_lengthAll";
            this.label_lengthAll.Size = new System.Drawing.Size(35, 12);
            this.label_lengthAll.TabIndex = 42;
            this.label_lengthAll.Text = "-----";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(667, 320);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(83, 12);
            this.label30.TabIndex = 43;
            this.label30.Text = "整体长度(mm):";
            // 
            // label_angleAll
            // 
            this.label_angleAll.AutoSize = true;
            this.label_angleAll.Location = new System.Drawing.Point(756, 293);
            this.label_angleAll.Name = "label_angleAll";
            this.label_angleAll.Size = new System.Drawing.Size(35, 12);
            this.label_angleAll.TabIndex = 44;
            this.label_angleAll.Text = "-----";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(667, 293);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(83, 12);
            this.label29.TabIndex = 45;
            this.label29.Text = "整体旋转(°):";
            // 
            // label_yAll
            // 
            this.label_yAll.AutoSize = true;
            this.label_yAll.Location = new System.Drawing.Point(756, 266);
            this.label_yAll.Name = "label_yAll";
            this.label_yAll.Size = new System.Drawing.Size(35, 12);
            this.label_yAll.TabIndex = 46;
            this.label_yAll.Text = "-----";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(667, 266);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(83, 12);
            this.label28.TabIndex = 47;
            this.label28.Text = "整体左右(mm):";
            // 
            // label_xAll
            // 
            this.label_xAll.AutoSize = true;
            this.label_xAll.Location = new System.Drawing.Point(756, 239);
            this.label_xAll.Name = "label_xAll";
            this.label_xAll.Size = new System.Drawing.Size(35, 12);
            this.label_xAll.TabIndex = 48;
            this.label_xAll.Text = "-----";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(667, 239);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(83, 12);
            this.label27.TabIndex = 49;
            this.label27.Text = "整体上下(mm):";
            // 
            // checkBox_saveOKimageData
            // 
            this.checkBox_saveOKimageData.AutoSize = true;
            this.checkBox_saveOKimageData.Location = new System.Drawing.Point(669, 15);
            this.checkBox_saveOKimageData.Name = "checkBox_saveOKimageData";
            this.checkBox_saveOKimageData.Size = new System.Drawing.Size(96, 16);
            this.checkBox_saveOKimageData.TabIndex = 29;
            this.checkBox_saveOKimageData.Text = "保存OK扫描图";
            this.checkBox_saveOKimageData.UseVisualStyleBackColor = true;
            // 
            // checkBox_saveNGimageData
            // 
            this.checkBox_saveNGimageData.AutoSize = true;
            this.checkBox_saveNGimageData.Location = new System.Drawing.Point(771, 15);
            this.checkBox_saveNGimageData.Name = "checkBox_saveNGimageData";
            this.checkBox_saveNGimageData.Size = new System.Drawing.Size(96, 16);
            this.checkBox_saveNGimageData.TabIndex = 30;
            this.checkBox_saveNGimageData.Text = "保存NG扫描图";
            this.checkBox_saveNGimageData.UseVisualStyleBackColor = true;
            // 
            // label_levelness
            // 
            this.label_levelness.AutoSize = true;
            this.label_levelness.Location = new System.Drawing.Point(764, 347);
            this.label_levelness.Name = "label_levelness";
            this.label_levelness.Size = new System.Drawing.Size(35, 12);
            this.label_levelness.TabIndex = 50;
            this.label_levelness.Text = "-----";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(667, 347);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 12);
            this.label2.TabIndex = 51;
            this.label2.Text = "整体水平度(mm):";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(667, 190);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 12);
            this.label1.TabIndex = 52;
            this.label1.Text = "图片保存期限(天):";
            // 
            // numericUpDown_saveLimitTime
            // 
            this.numericUpDown_saveLimitTime.Location = new System.Drawing.Point(780, 187);
            this.numericUpDown_saveLimitTime.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.numericUpDown_saveLimitTime.Minimum = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.numericUpDown_saveLimitTime.Name = "numericUpDown_saveLimitTime";
            this.numericUpDown_saveLimitTime.Size = new System.Drawing.Size(83, 21);
            this.numericUpDown_saveLimitTime.TabIndex = 53;
            this.numericUpDown_saveLimitTime.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            // 
            // _9UserControlResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.numericUpDown_saveLimitTime);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label_levelness);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_lengthAll);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.label_angleAll);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.label_yAll);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.label_xAll);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.label_Result);
            this.Controls.Add(this.checkBox_saveNGimageData);
            this.Controls.Add(this.checkBox_saveOKimageData);
            this.Controls.Add(this.checkBox_SaveNGImage);
            this.Controls.Add(this.checkBox_SaveOKImage);
            this.Controls.Add(this.button_folder);
            this.Controls.Add(this.textBox_ImagePath);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dataGridViewResult);
            this.Controls.Add(this.buttonRun);
            this.Name = "_9UserControlResult";
            this.Size = new System.Drawing.Size(870, 417);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_saveLimitTime)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonRun;
        private System.Windows.Forms.DataGridView dataGridViewResult;
        private System.Windows.Forms.Button button_folder;
        private System.Windows.Forms.TextBox textBox_ImagePath;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox checkBox_SaveNGImage;
        private System.Windows.Forms.CheckBox checkBox_SaveOKImage;
        private System.Windows.Forms.Label label_Result;
        private System.Windows.Forms.Label label_lengthAll;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label_angleAll;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label_yAll;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label_xAll;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.CheckBox checkBox_saveOKimageData;
        private System.Windows.Forms.CheckBox checkBox_saveNGimageData;
        private System.Windows.Forms.Label label_levelness;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column13;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCharacterHeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDown_saveLimitTime;
    }
}
