namespace VisionLin
{
    partial class FormAI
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
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.comboBoxCar = new System.Windows.Forms.ComboBox();
            this.hWindowControl1 = new HalconDotNet.HWindowControl();
            this.comboBox_source = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label_runTime = new System.Windows.Forms.Label();
            this.label_RunAll = new System.Windows.Forms.Label();
            this.label_Load = new System.Windows.Forms.Label();
            this.label_index = new System.Windows.Forms.Label();
            this.label_down = new System.Windows.Forms.Label();
            this.label_up = new System.Windows.Forms.Label();
            this.hWindowControl2 = new HalconDotNet.HWindowControl();
            this.SuspendLayout();
            // 
            // comboBoxCar
            // 
            this.comboBoxCar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCar.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBoxCar.FormattingEnabled = true;
            this.comboBoxCar.ItemHeight = 14;
            this.comboBoxCar.Location = new System.Drawing.Point(872, 16);
            this.comboBoxCar.Name = "comboBoxCar";
            this.comboBoxCar.Size = new System.Drawing.Size(121, 22);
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
            this.hWindowControl1.Size = new System.Drawing.Size(984, 191);
            this.hWindowControl1.TabIndex = 1;
            this.hWindowControl1.WindowSize = new System.Drawing.Size(984, 191);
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
            this.label2.Location = new System.Drawing.Point(817, 20);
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
            this.label_runTime.Location = new System.Drawing.Point(750, 20);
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
            this.label_RunAll.Location = new System.Drawing.Point(681, 20);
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
            // label_index
            // 
            this.label_index.AutoSize = true;
            this.label_index.BackColor = System.Drawing.Color.Transparent;
            this.label_index.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label_index.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_index.Image = global::VisionLin.Properties.Resources.Start_32px1;
            this.label_index.Location = new System.Drawing.Point(602, 17);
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
            this.label_down.Location = new System.Drawing.Point(646, 17);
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
            // hWindowControl2
            // 
            this.hWindowControl2.BackColor = System.Drawing.Color.Black;
            this.hWindowControl2.BorderColor = System.Drawing.Color.Black;
            this.hWindowControl2.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindowControl2.Location = new System.Drawing.Point(9, 263);
            this.hWindowControl2.Name = "hWindowControl2";
            this.hWindowControl2.Size = new System.Drawing.Size(984, 191);
            this.hWindowControl2.TabIndex = 1;
            this.hWindowControl2.WindowSize = new System.Drawing.Size(984, 191);
            // 
            // FormAI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(192)))), ((int)(((byte)(233)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1001, 659);
            this.Controls.Add(this.label_Load);
            this.Controls.Add(this.label_RunAll);
            this.Controls.Add(this.label_runTime);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_index);
            this.Controls.Add(this.comboBox_source);
            this.Controls.Add(this.label_down);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.hWindowControl2);
            this.Controls.Add(this.hWindowControl1);
            this.Controls.Add(this.label_up);
            this.Controls.Add(this.comboBoxCar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormAI";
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
        private System.Windows.Forms.Label label_index;
        private System.Windows.Forms.Label label_down;
        private System.Windows.Forms.Label label_up;
        private System.Windows.Forms.ComboBox comboBox_source;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label_runTime;
        private System.Windows.Forms.Label label_RunAll;
        private System.Windows.Forms.Label label_Load;
        private HalconDotNet.HWindowControl hWindowControl2;
    }
}