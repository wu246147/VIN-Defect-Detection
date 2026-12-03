namespace VisionLin
{
    partial class FormVisionSet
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
        /// 在 UI 线程创建视觉设置窗体及各步骤的公共显示区域，预留匹配页两组字符高度阈值所需的空间。
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("1.图像");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("2.矫正");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("3.提取");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("4.OCR");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("5.匹配");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("6.缺陷");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("7.深度");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("8.槽深");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("9.槽宽");
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("10.结果");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVisionSet));
            this.comboBoxCar = new System.Windows.Forms.ComboBox();
            this.hWindowControl1 = new HalconDotNet.HWindowControl();
            this.treeViewFlow = new System.Windows.Forms.TreeView();
            this.panel = new System.Windows.Forms.Panel();
            this.label_index = new System.Windows.Forms.Label();
            this.label_down = new System.Windows.Forms.Label();
            this.label_up = new System.Windows.Forms.Label();
            this.comboBox_source = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label_runTime = new System.Windows.Forms.Label();
            this.label_RunAll = new System.Windows.Forms.Label();
            this.label_Load = new System.Windows.Forms.Label();
            this.button_save_process_img = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // comboBoxCar
            // 
            this.comboBoxCar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCar.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBoxCar.FormattingEnabled = true;
            this.comboBoxCar.ItemHeight = 14;
            this.comboBoxCar.Location = new System.Drawing.Point(894, 18);
            this.comboBoxCar.Name = "comboBoxCar";
            this.comboBoxCar.Size = new System.Drawing.Size(102, 22);
            this.comboBoxCar.TabIndex = 0;
            this.comboBoxCar.SelectedIndexChanged += new System.EventHandler(this.comboBoxCar_SelectedIndexChanged);
            // 
            // hWindowControl1
            // 
            this.hWindowControl1.BackColor = System.Drawing.Color.Black;
            this.hWindowControl1.BorderColor = System.Drawing.Color.Black;
            this.hWindowControl1.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindowControl1.Location = new System.Drawing.Point(9, 55);
            this.hWindowControl1.Name = "hWindowControl1";
            this.hWindowControl1.Size = new System.Drawing.Size(987, 170);
            this.hWindowControl1.TabIndex = 1;
            this.hWindowControl1.WindowSize = new System.Drawing.Size(987, 170);
            // 
            // treeViewFlow
            // 
            this.treeViewFlow.BackColor = System.Drawing.SystemColors.Control;
            this.treeViewFlow.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.treeViewFlow.ItemHeight = 41;
            this.treeViewFlow.Location = new System.Drawing.Point(9, 231);
            this.treeViewFlow.Name = "treeViewFlow";
            treeNode1.Name = "节点1";
            treeNode1.Text = "1.图像";
            treeNode2.Name = "节点2";
            treeNode2.Text = "2.矫正";
            treeNode3.Name = "节点3";
            treeNode3.Text = "3.提取";
            treeNode4.Name = "节点4";
            treeNode4.Text = "4.OCR";
            treeNode5.Name = "节点5";
            treeNode5.Text = "5.匹配";
            treeNode6.Name = "节点6";
            treeNode6.Text = "6.缺陷";
            treeNode7.Name = "节点7";
            treeNode7.Text = "7.深度";
            treeNode8.Name = "节点8";
            treeNode8.Text = "8.槽深";
            treeNode9.Name = "节点9";
            treeNode9.Text = "9.槽宽";
            treeNode10.Name = "节点10";
            treeNode10.Text = "10.结果";
            this.treeViewFlow.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4,
            treeNode5,
            treeNode6,
            treeNode7,
            treeNode8,
            treeNode9,
            treeNode10});
            this.treeViewFlow.Size = new System.Drawing.Size(108, 467);
            this.treeViewFlow.TabIndex = 4;
            this.treeViewFlow.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeViewFlow_NodeMouseClick);
            // 
            // panel
            // 
            this.panel.BackColor = System.Drawing.SystemColors.Control;
            this.panel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel.Location = new System.Drawing.Point(123, 231);
            this.panel.Name = "panel";
            this.panel.Size = new System.Drawing.Size(873, 467);
            this.panel.TabIndex = 5;
            // 
            // label_index
            // 
            this.label_index.AutoSize = true;
            this.label_index.BackColor = System.Drawing.Color.Transparent;
            this.label_index.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label_index.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_index.Image = global::VisionLin.Properties.Resources.Start_32px1;
            this.label_index.Location = new System.Drawing.Point(597, 17);
            this.label_index.Name = "label_index";
            this.label_index.Size = new System.Drawing.Size(29, 20);
            this.label_index.TabIndex = 25;
            this.label_index.Text = "--";
            this.label_index.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label_index.Click += new System.EventHandler(this.label_index_Click);
            // 
            // label_down
            // 
            this.label_down.AutoSize = true;
            this.label_down.BackColor = System.Drawing.Color.Transparent;
            this.label_down.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label_down.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_down.Image = global::VisionLin.Properties.Resources.right_24px;
            this.label_down.Location = new System.Drawing.Point(634, 17);
            this.label_down.Name = "label_down";
            this.label_down.Size = new System.Drawing.Size(29, 20);
            this.label_down.TabIndex = 24;
            this.label_down.Text = "  ";
            this.label_down.Click += new System.EventHandler(this.label_down_Click);
            // 
            // label_up
            // 
            this.label_up.AutoSize = true;
            this.label_up.BackColor = System.Drawing.Color.Transparent;
            this.label_up.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label_up.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_up.Image = global::VisionLin.Properties.Resources.left_24px;
            this.label_up.Location = new System.Drawing.Point(558, 17);
            this.label_up.Name = "label_up";
            this.label_up.Size = new System.Drawing.Size(29, 20);
            this.label_up.TabIndex = 23;
            this.label_up.Text = "  ";
            this.label_up.Click += new System.EventHandler(this.label_up_Click);
            // 
            // comboBox_source
            // 
            this.comboBox_source.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_source.FormattingEnabled = true;
            this.comboBox_source.Location = new System.Drawing.Point(51, 17);
            this.comboBox_source.Name = "comboBox_source";
            this.comboBox_source.Size = new System.Drawing.Size(450, 20);
            this.comboBox_source.TabIndex = 21;
            this.comboBox_source.SelectedIndexChanged += new System.EventHandler(this.comboBox_source_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(10, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 14);
            this.label1.TabIndex = 20;
            this.label1.Text = "来源:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(847, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 14);
            this.label2.TabIndex = 26;
            this.label2.Text = "车型：";
            // 
            // label_runTime
            // 
            this.label_runTime.AutoSize = true;
            this.label_runTime.BackColor = System.Drawing.Color.Transparent;
            this.label_runTime.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_runTime.Location = new System.Drawing.Point(736, 20);
            this.label_runTime.Name = "label_runTime";
            this.label_runTime.Size = new System.Drawing.Size(42, 14);
            this.label_runTime.TabIndex = 27;
            this.label_runTime.Text = "-- ms";
            // 
            // label_RunAll
            // 
            this.label_RunAll.AutoSize = true;
            this.label_RunAll.BackColor = System.Drawing.Color.Transparent;
            this.label_RunAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label_RunAll.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_RunAll.Location = new System.Drawing.Point(668, 20);
            this.label_RunAll.Name = "label_RunAll";
            this.label_RunAll.Size = new System.Drawing.Size(63, 14);
            this.label_RunAll.TabIndex = 28;
            this.label_RunAll.Text = "分析窗口";
            this.label_RunAll.Click += new System.EventHandler(this.label_RunAll_Click);
            // 
            // label_Load
            // 
            this.label_Load.AutoSize = true;
            this.label_Load.BackColor = System.Drawing.Color.Transparent;
            this.label_Load.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label_Load.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_Load.ForeColor = System.Drawing.Color.Transparent;
            this.label_Load.Image = global::VisionLin.Properties.Resources.openProg_32px;
            this.label_Load.Location = new System.Drawing.Point(509, 13);
            this.label_Load.Name = "label_Load";
            this.label_Load.Size = new System.Drawing.Size(43, 29);
            this.label_Load.TabIndex = 29;
            this.label_Load.Text = "  ";
            this.label_Load.Click += new System.EventHandler(this.label_Load_Click);
            // 
            // button_save_process_img
            // 
            this.button_save_process_img.Enabled = false;
            this.button_save_process_img.Location = new System.Drawing.Point(782, 17);
            this.button_save_process_img.Name = "button_save_process_img";
            this.button_save_process_img.Size = new System.Drawing.Size(63, 23);
            this.button_save_process_img.TabIndex = 30;
            this.button_save_process_img.Text = "遍历保存";
            this.button_save_process_img.UseVisualStyleBackColor = true;
            this.button_save_process_img.Click += new System.EventHandler(this.button_save_process_img_Click);
            // 
            // FormVisionSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(192)))), ((int)(((byte)(233)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1008, 709);
            this.Controls.Add(this.button_save_process_img);
            this.Controls.Add(this.label_Load);
            this.Controls.Add(this.label_RunAll);
            this.Controls.Add(this.label_runTime);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_index);
            this.Controls.Add(this.panel);
            this.Controls.Add(this.comboBox_source);
            this.Controls.Add(this.label_down);
            this.Controls.Add(this.treeViewFlow);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.hWindowControl1);
            this.Controls.Add(this.label_up);
            this.Controls.Add(this.comboBoxCar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FormVisionSet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "模板设置";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormVisionSet_FormClosing);
            this.Load += new System.EventHandler(this.FormVisionSet_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormVisionSet_Paint);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxCar;
        private HalconDotNet.HWindowControl hWindowControl1;
        private System.Windows.Forms.TreeView treeViewFlow;
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.Label label_index;
        private System.Windows.Forms.Label label_down;
        private System.Windows.Forms.Label label_up;
        private System.Windows.Forms.ComboBox comboBox_source;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label_runTime;
        private System.Windows.Forms.Label label_RunAll;
        private System.Windows.Forms.Label label_Load;
        private System.Windows.Forms.Button button_save_process_img;
    }
}

