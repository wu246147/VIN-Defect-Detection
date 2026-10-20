namespace Camera
{
    partial class FormCalibration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCalibration));
            this.hWindowControl = new HalconDotNet.HWindowControl();
            this.button_LoadImageB = new System.Windows.Forms.Button();
            this.button_LoadImageA = new System.Windows.Forms.Button();
            this.hWindowControl_B = new HalconDotNet.HWindowControl();
            this.hWindowControl_A = new HalconDotNet.HWindowControl();
            this.button_CamA = new System.Windows.Forms.Button();
            this.button_CamB = new System.Windows.Forms.Button();
            this.button_Merge = new System.Windows.Forms.Button();
            this.button_Calibration = new System.Windows.Forms.Button();
            this.buttonSaveImage = new System.Windows.Forms.Button();
            this.buttonSaveImageA = new System.Windows.Forms.Button();
            this.buttonSaveImageB = new System.Windows.Forms.Button();
            this.button_3DshowA = new System.Windows.Forms.Button();
            this.button_3DshowB = new System.Windows.Forms.Button();
            this.button_3Dshow = new System.Windows.Forms.Button();
            this.button_EraserA = new System.Windows.Forms.Button();
            this.button_EraserB = new System.Windows.Forms.Button();
            this.button_Eraser = new System.Windows.Forms.Button();
            this.radioButton_bin = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton_lin = new System.Windows.Forms.RadioButton();
            this.numericUpDown_无效补间点数 = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.panel色带B = new System.Windows.Forms.Panel();
            this.panel刻度B = new System.Windows.Forms.Panel();
            this.label色带下限值B = new System.Windows.Forms.Label();
            this.label色带12B = new System.Windows.Forms.Label();
            this.label色带上限值B = new System.Windows.Forms.Label();
            this.label色带13B = new System.Windows.Forms.Label();
            this.label色带16B = new System.Windows.Forms.Label();
            this.label色带56B = new System.Windows.Forms.Label();
            this.label色带23B = new System.Windows.Forms.Label();
            this.panel色带A = new System.Windows.Forms.Panel();
            this.panel刻度A = new System.Windows.Forms.Panel();
            this.label色带下限值A = new System.Windows.Forms.Label();
            this.label色带13A = new System.Windows.Forms.Label();
            this.label色带16A = new System.Windows.Forms.Label();
            this.label色带56A = new System.Windows.Forms.Label();
            this.label色带23A = new System.Windows.Forms.Label();
            this.label色带12A = new System.Windows.Forms.Label();
            this.label色带上限值A = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.radioButton_自适应 = new System.Windows.Forms.RadioButton();
            this.radioButton_拉伸 = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.radioButton_HeightColor = new System.Windows.Forms.RadioButton();
            this.radioButton_HeightGray = new System.Windows.Forms.RadioButton();
            this.label30 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label色带23 = new System.Windows.Forms.Label();
            this.label色带56 = new System.Windows.Forms.Label();
            this.label色带16 = new System.Windows.Forms.Label();
            this.label色带13 = new System.Windows.Forms.Label();
            this.label色带上限值 = new System.Windows.Forms.Label();
            this.label色带12 = new System.Windows.Forms.Label();
            this.label色带下限值 = new System.Windows.Forms.Label();
            this.panel刻度 = new System.Windows.Forms.Panel();
            this.panel色带 = new System.Windows.Forms.Panel();
            this.comboBoxParamName = new System.Windows.Forms.ComboBox();
            this.label21 = new System.Windows.Forms.Label();
            this.button_save_tmp = new System.Windows.Forms.Button();
            this.button_open_tmp = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_无效补间点数)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // hWindowControl
            // 
            this.hWindowControl.BackColor = System.Drawing.Color.Black;
            this.hWindowControl.BorderColor = System.Drawing.Color.Black;
            this.hWindowControl.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindowControl.Location = new System.Drawing.Point(76, 396);
            this.hWindowControl.Name = "hWindowControl";
            this.hWindowControl.Size = new System.Drawing.Size(832, 123);
            this.hWindowControl.TabIndex = 13;
            this.hWindowControl.WindowSize = new System.Drawing.Size(832, 123);
            // 
            // button_LoadImageB
            // 
            this.button_LoadImageB.Location = new System.Drawing.Point(702, 347);
            this.button_LoadImageB.Name = "button_LoadImageB";
            this.button_LoadImageB.Size = new System.Drawing.Size(100, 43);
            this.button_LoadImageB.TabIndex = 26;
            this.button_LoadImageB.Text = "加载图片B";
            this.button_LoadImageB.UseVisualStyleBackColor = true;
            this.button_LoadImageB.Click += new System.EventHandler(this.button_LoadImageB_Click);
            // 
            // button_LoadImageA
            // 
            this.button_LoadImageA.Location = new System.Drawing.Point(702, 169);
            this.button_LoadImageA.Name = "button_LoadImageA";
            this.button_LoadImageA.Size = new System.Drawing.Size(100, 43);
            this.button_LoadImageA.TabIndex = 27;
            this.button_LoadImageA.Text = "加载图片A";
            this.button_LoadImageA.UseVisualStyleBackColor = true;
            this.button_LoadImageA.Click += new System.EventHandler(this.button_LoadImageA_Click);
            // 
            // hWindowControl_B
            // 
            this.hWindowControl_B.BackColor = System.Drawing.Color.Black;
            this.hWindowControl_B.BorderColor = System.Drawing.Color.Black;
            this.hWindowControl_B.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindowControl_B.Location = new System.Drawing.Point(76, 218);
            this.hWindowControl_B.Name = "hWindowControl_B";
            this.hWindowControl_B.Size = new System.Drawing.Size(832, 123);
            this.hWindowControl_B.TabIndex = 23;
            this.hWindowControl_B.WindowSize = new System.Drawing.Size(832, 123);
            // 
            // hWindowControl_A
            // 
            this.hWindowControl_A.BackColor = System.Drawing.Color.Black;
            this.hWindowControl_A.BorderColor = System.Drawing.Color.Black;
            this.hWindowControl_A.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindowControl_A.Location = new System.Drawing.Point(76, 40);
            this.hWindowControl_A.Name = "hWindowControl_A";
            this.hWindowControl_A.Size = new System.Drawing.Size(832, 123);
            this.hWindowControl_A.TabIndex = 24;
            this.hWindowControl_A.WindowSize = new System.Drawing.Size(832, 123);
            // 
            // button_CamA
            // 
            this.button_CamA.Location = new System.Drawing.Point(596, 169);
            this.button_CamA.Name = "button_CamA";
            this.button_CamA.Size = new System.Drawing.Size(100, 43);
            this.button_CamA.TabIndex = 27;
            this.button_CamA.Text = "采集相机A";
            this.button_CamA.UseVisualStyleBackColor = true;
            this.button_CamA.Click += new System.EventHandler(this.button_CamA_Click);
            // 
            // button_CamB
            // 
            this.button_CamB.Location = new System.Drawing.Point(596, 347);
            this.button_CamB.Name = "button_CamB";
            this.button_CamB.Size = new System.Drawing.Size(100, 43);
            this.button_CamB.TabIndex = 26;
            this.button_CamB.Text = "采集相机B";
            this.button_CamB.UseVisualStyleBackColor = true;
            this.button_CamB.Click += new System.EventHandler(this.button_CamB_Click);
            // 
            // button_Merge
            // 
            this.button_Merge.Location = new System.Drawing.Point(702, 525);
            this.button_Merge.Name = "button_Merge";
            this.button_Merge.Size = new System.Drawing.Size(100, 43);
            this.button_Merge.TabIndex = 26;
            this.button_Merge.Text = "合成";
            this.button_Merge.UseVisualStyleBackColor = true;
            this.button_Merge.Click += new System.EventHandler(this.button_Merge_Click);
            // 
            // button_Calibration
            // 
            this.button_Calibration.Location = new System.Drawing.Point(596, 525);
            this.button_Calibration.Name = "button_Calibration";
            this.button_Calibration.Size = new System.Drawing.Size(100, 43);
            this.button_Calibration.TabIndex = 26;
            this.button_Calibration.Text = "标定";
            this.button_Calibration.UseVisualStyleBackColor = true;
            this.button_Calibration.Click += new System.EventHandler(this.button_Calibration_Click);
            // 
            // buttonSaveImage
            // 
            this.buttonSaveImage.Location = new System.Drawing.Point(808, 525);
            this.buttonSaveImage.Name = "buttonSaveImage";
            this.buttonSaveImage.Size = new System.Drawing.Size(100, 43);
            this.buttonSaveImage.TabIndex = 26;
            this.buttonSaveImage.Text = "保存合成图片";
            this.buttonSaveImage.UseVisualStyleBackColor = true;
            this.buttonSaveImage.Click += new System.EventHandler(this.buttonSaveImage_Click);
            // 
            // buttonSaveImageA
            // 
            this.buttonSaveImageA.Location = new System.Drawing.Point(808, 169);
            this.buttonSaveImageA.Name = "buttonSaveImageA";
            this.buttonSaveImageA.Size = new System.Drawing.Size(100, 43);
            this.buttonSaveImageA.TabIndex = 26;
            this.buttonSaveImageA.Text = "保存图片A";
            this.buttonSaveImageA.UseVisualStyleBackColor = true;
            this.buttonSaveImageA.Click += new System.EventHandler(this.buttonSaveImageA_Click);
            // 
            // buttonSaveImageB
            // 
            this.buttonSaveImageB.Location = new System.Drawing.Point(808, 347);
            this.buttonSaveImageB.Name = "buttonSaveImageB";
            this.buttonSaveImageB.Size = new System.Drawing.Size(100, 43);
            this.buttonSaveImageB.TabIndex = 26;
            this.buttonSaveImageB.Text = "保存图片B";
            this.buttonSaveImageB.UseVisualStyleBackColor = true;
            this.buttonSaveImageB.Click += new System.EventHandler(this.buttonSaveImageB_Click);
            // 
            // button_3DshowA
            // 
            this.button_3DshowA.Location = new System.Drawing.Point(490, 169);
            this.button_3DshowA.Name = "button_3DshowA";
            this.button_3DshowA.Size = new System.Drawing.Size(100, 43);
            this.button_3DshowA.TabIndex = 29;
            this.button_3DshowA.Text = "3D显示A";
            this.button_3DshowA.UseVisualStyleBackColor = true;
            this.button_3DshowA.Click += new System.EventHandler(this.button_3DshowA_Click);
            // 
            // button_3DshowB
            // 
            this.button_3DshowB.Location = new System.Drawing.Point(490, 347);
            this.button_3DshowB.Name = "button_3DshowB";
            this.button_3DshowB.Size = new System.Drawing.Size(100, 43);
            this.button_3DshowB.TabIndex = 29;
            this.button_3DshowB.Text = "3D显示B";
            this.button_3DshowB.UseVisualStyleBackColor = true;
            this.button_3DshowB.Click += new System.EventHandler(this.button_3DshowB_Click);
            // 
            // button_3Dshow
            // 
            this.button_3Dshow.Location = new System.Drawing.Point(490, 525);
            this.button_3Dshow.Name = "button_3Dshow";
            this.button_3Dshow.Size = new System.Drawing.Size(100, 43);
            this.button_3Dshow.TabIndex = 29;
            this.button_3Dshow.Text = "3D显示";
            this.button_3Dshow.UseVisualStyleBackColor = true;
            this.button_3Dshow.Click += new System.EventHandler(this.button_3Dshow_Click);
            // 
            // button_EraserA
            // 
            this.button_EraserA.Location = new System.Drawing.Point(384, 169);
            this.button_EraserA.Name = "button_EraserA";
            this.button_EraserA.Size = new System.Drawing.Size(100, 43);
            this.button_EraserA.TabIndex = 29;
            this.button_EraserA.Text = "过滤A";
            this.button_EraserA.UseVisualStyleBackColor = true;
            this.button_EraserA.Click += new System.EventHandler(this.button_EraserA_Click);
            // 
            // button_EraserB
            // 
            this.button_EraserB.Location = new System.Drawing.Point(384, 347);
            this.button_EraserB.Name = "button_EraserB";
            this.button_EraserB.Size = new System.Drawing.Size(100, 43);
            this.button_EraserB.TabIndex = 29;
            this.button_EraserB.Text = "过滤B";
            this.button_EraserB.UseVisualStyleBackColor = true;
            this.button_EraserB.Click += new System.EventHandler(this.button_EraserB_Click);
            // 
            // button_Eraser
            // 
            this.button_Eraser.Location = new System.Drawing.Point(384, 525);
            this.button_Eraser.Name = "button_Eraser";
            this.button_Eraser.Size = new System.Drawing.Size(100, 43);
            this.button_Eraser.TabIndex = 29;
            this.button_Eraser.Text = "过滤";
            this.button_Eraser.UseVisualStyleBackColor = true;
            this.button_Eraser.Click += new System.EventHandler(this.button_Eraser_Click);
            // 
            // radioButton_bin
            // 
            this.radioButton_bin.AutoSize = true;
            this.radioButton_bin.Location = new System.Drawing.Point(16, 20);
            this.radioButton_bin.Name = "radioButton_bin";
            this.radioButton_bin.Size = new System.Drawing.Size(65, 16);
            this.radioButton_bin.TabIndex = 30;
            this.radioButton_bin.Text = "bin(旧)";
            this.radioButton_bin.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.radioButton_lin);
            this.groupBox1.Controls.Add(this.radioButton_bin);
            this.groupBox1.Location = new System.Drawing.Point(76, 525);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(165, 49);
            this.groupBox1.TabIndex = 31;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "算法";
            // 
            // radioButton_lin
            // 
            this.radioButton_lin.AutoSize = true;
            this.radioButton_lin.Checked = true;
            this.radioButton_lin.Location = new System.Drawing.Point(87, 20);
            this.radioButton_lin.Name = "radioButton_lin";
            this.radioButton_lin.Size = new System.Drawing.Size(65, 16);
            this.radioButton_lin.TabIndex = 30;
            this.radioButton_lin.TabStop = true;
            this.radioButton_lin.Text = "lin(新)";
            this.radioButton_lin.UseVisualStyleBackColor = true;
            // 
            // numericUpDown_无效补间点数
            // 
            this.numericUpDown_无效补间点数.Location = new System.Drawing.Point(259, 545);
            this.numericUpDown_无效补间点数.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numericUpDown_无效补间点数.Name = "numericUpDown_无效补间点数";
            this.numericUpDown_无效补间点数.Size = new System.Drawing.Size(99, 21);
            this.numericUpDown_无效补间点数.TabIndex = 31;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(257, 530);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 12);
            this.label2.TabIndex = 32;
            this.label2.Text = "无效数据补间点数";
            // 
            // panel色带B
            // 
            this.panel色带B.BackColor = System.Drawing.Color.Transparent;
            this.panel色带B.Location = new System.Drawing.Point(65, 218);
            this.panel色带B.Name = "panel色带B";
            this.panel色带B.Size = new System.Drawing.Size(10, 123);
            this.panel色带B.TabIndex = 84;
            // 
            // panel刻度B
            // 
            this.panel刻度B.BackColor = System.Drawing.Color.Transparent;
            this.panel刻度B.Location = new System.Drawing.Point(54, 218);
            this.panel刻度B.Name = "panel刻度B";
            this.panel刻度B.Size = new System.Drawing.Size(10, 123);
            this.panel刻度B.TabIndex = 85;
            // 
            // label色带下限值B
            // 
            this.label色带下限值B.AutoSize = true;
            this.label色带下限值B.BackColor = System.Drawing.Color.Transparent;
            this.label色带下限值B.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带下限值B.Location = new System.Drawing.Point(16, 333);
            this.label色带下限值B.Name = "label色带下限值B";
            this.label色带下限值B.Size = new System.Drawing.Size(25, 10);
            this.label色带下限值B.TabIndex = 77;
            this.label色带下限值B.Text = "----";
            // 
            // label色带12B
            // 
            this.label色带12B.AutoSize = true;
            this.label色带12B.BackColor = System.Drawing.Color.Transparent;
            this.label色带12B.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带12B.Location = new System.Drawing.Point(16, 276);
            this.label色带12B.Name = "label色带12B";
            this.label色带12B.Size = new System.Drawing.Size(25, 10);
            this.label色带12B.TabIndex = 78;
            this.label色带12B.Text = "----";
            // 
            // label色带上限值B
            // 
            this.label色带上限值B.AutoSize = true;
            this.label色带上限值B.BackColor = System.Drawing.Color.Transparent;
            this.label色带上限值B.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带上限值B.Location = new System.Drawing.Point(16, 219);
            this.label色带上限值B.Name = "label色带上限值B";
            this.label色带上限值B.Size = new System.Drawing.Size(25, 10);
            this.label色带上限值B.TabIndex = 79;
            this.label色带上限值B.Text = "----";
            // 
            // label色带13B
            // 
            this.label色带13B.AutoSize = true;
            this.label色带13B.BackColor = System.Drawing.Color.Transparent;
            this.label色带13B.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带13B.Location = new System.Drawing.Point(16, 295);
            this.label色带13B.Name = "label色带13B";
            this.label色带13B.Size = new System.Drawing.Size(25, 10);
            this.label色带13B.TabIndex = 80;
            this.label色带13B.Text = "----";
            // 
            // label色带16B
            // 
            this.label色带16B.AutoSize = true;
            this.label色带16B.BackColor = System.Drawing.Color.Transparent;
            this.label色带16B.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带16B.Location = new System.Drawing.Point(16, 314);
            this.label色带16B.Name = "label色带16B";
            this.label色带16B.Size = new System.Drawing.Size(25, 10);
            this.label色带16B.TabIndex = 81;
            this.label色带16B.Text = "----";
            // 
            // label色带56B
            // 
            this.label色带56B.AutoSize = true;
            this.label色带56B.BackColor = System.Drawing.Color.Transparent;
            this.label色带56B.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带56B.Location = new System.Drawing.Point(16, 238);
            this.label色带56B.Name = "label色带56B";
            this.label色带56B.Size = new System.Drawing.Size(25, 10);
            this.label色带56B.TabIndex = 82;
            this.label色带56B.Text = "----";
            // 
            // label色带23B
            // 
            this.label色带23B.AutoSize = true;
            this.label色带23B.BackColor = System.Drawing.Color.Transparent;
            this.label色带23B.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带23B.Location = new System.Drawing.Point(16, 257);
            this.label色带23B.Name = "label色带23B";
            this.label色带23B.Size = new System.Drawing.Size(25, 10);
            this.label色带23B.TabIndex = 83;
            this.label色带23B.Text = "----";
            // 
            // panel色带A
            // 
            this.panel色带A.BackColor = System.Drawing.Color.Transparent;
            this.panel色带A.Location = new System.Drawing.Point(65, 40);
            this.panel色带A.Name = "panel色带A";
            this.panel色带A.Size = new System.Drawing.Size(10, 123);
            this.panel色带A.TabIndex = 75;
            // 
            // panel刻度A
            // 
            this.panel刻度A.BackColor = System.Drawing.Color.Transparent;
            this.panel刻度A.Location = new System.Drawing.Point(54, 40);
            this.panel刻度A.Name = "panel刻度A";
            this.panel刻度A.Size = new System.Drawing.Size(10, 123);
            this.panel刻度A.TabIndex = 76;
            // 
            // label色带下限值A
            // 
            this.label色带下限值A.AutoSize = true;
            this.label色带下限值A.BackColor = System.Drawing.Color.Transparent;
            this.label色带下限值A.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带下限值A.Location = new System.Drawing.Point(16, 155);
            this.label色带下限值A.Name = "label色带下限值A";
            this.label色带下限值A.Size = new System.Drawing.Size(25, 10);
            this.label色带下限值A.TabIndex = 68;
            this.label色带下限值A.Text = "----";
            // 
            // label色带13A
            // 
            this.label色带13A.AutoSize = true;
            this.label色带13A.BackColor = System.Drawing.Color.Transparent;
            this.label色带13A.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带13A.Location = new System.Drawing.Point(16, 117);
            this.label色带13A.Name = "label色带13A";
            this.label色带13A.Size = new System.Drawing.Size(25, 10);
            this.label色带13A.TabIndex = 69;
            this.label色带13A.Text = "----";
            // 
            // label色带16A
            // 
            this.label色带16A.AutoSize = true;
            this.label色带16A.BackColor = System.Drawing.Color.Transparent;
            this.label色带16A.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带16A.Location = new System.Drawing.Point(16, 136);
            this.label色带16A.Name = "label色带16A";
            this.label色带16A.Size = new System.Drawing.Size(25, 10);
            this.label色带16A.TabIndex = 70;
            this.label色带16A.Text = "----";
            // 
            // label色带56A
            // 
            this.label色带56A.AutoSize = true;
            this.label色带56A.BackColor = System.Drawing.Color.Transparent;
            this.label色带56A.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带56A.Location = new System.Drawing.Point(16, 60);
            this.label色带56A.Name = "label色带56A";
            this.label色带56A.Size = new System.Drawing.Size(25, 10);
            this.label色带56A.TabIndex = 71;
            this.label色带56A.Text = "----";
            // 
            // label色带23A
            // 
            this.label色带23A.AutoSize = true;
            this.label色带23A.BackColor = System.Drawing.Color.Transparent;
            this.label色带23A.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带23A.Location = new System.Drawing.Point(16, 79);
            this.label色带23A.Name = "label色带23A";
            this.label色带23A.Size = new System.Drawing.Size(25, 10);
            this.label色带23A.TabIndex = 72;
            this.label色带23A.Text = "----";
            // 
            // label色带12A
            // 
            this.label色带12A.AutoSize = true;
            this.label色带12A.BackColor = System.Drawing.Color.Transparent;
            this.label色带12A.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带12A.Location = new System.Drawing.Point(16, 98);
            this.label色带12A.Name = "label色带12A";
            this.label色带12A.Size = new System.Drawing.Size(25, 10);
            this.label色带12A.TabIndex = 73;
            this.label色带12A.Text = "----";
            // 
            // label色带上限值A
            // 
            this.label色带上限值A.AutoSize = true;
            this.label色带上限值A.BackColor = System.Drawing.Color.Transparent;
            this.label色带上限值A.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带上限值A.Location = new System.Drawing.Point(16, 41);
            this.label色带上限值A.Name = "label色带上限值A";
            this.label色带上限值A.Size = new System.Drawing.Size(25, 10);
            this.label色带上限值A.TabIndex = 74;
            this.label色带上限值A.Text = "----";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(20, 203);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 12);
            this.label3.TabIndex = 67;
            this.label3.Text = "相机B";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Location = new System.Drawing.Point(20, 25);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(35, 12);
            this.label7.TabIndex = 66;
            this.label7.Text = "相机A";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.Controls.Add(this.radioButton_自适应);
            this.panel2.Controls.Add(this.radioButton_拉伸);
            this.panel2.Location = new System.Drawing.Point(401, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(121, 22);
            this.panel2.TabIndex = 88;
            // 
            // radioButton_自适应
            // 
            this.radioButton_自适应.AutoSize = true;
            this.radioButton_自适应.BackColor = System.Drawing.Color.Transparent;
            this.radioButton_自适应.Checked = true;
            this.radioButton_自适应.Location = new System.Drawing.Point(3, 3);
            this.radioButton_自适应.Name = "radioButton_自适应";
            this.radioButton_自适应.Size = new System.Drawing.Size(59, 16);
            this.radioButton_自适应.TabIndex = 41;
            this.radioButton_自适应.TabStop = true;
            this.radioButton_自适应.Text = "自适应";
            this.radioButton_自适应.UseVisualStyleBackColor = false;
            this.radioButton_自适应.CheckedChanged += new System.EventHandler(this.radioButton_自适应_CheckedChanged);
            // 
            // radioButton_拉伸
            // 
            this.radioButton_拉伸.AutoSize = true;
            this.radioButton_拉伸.BackColor = System.Drawing.Color.Transparent;
            this.radioButton_拉伸.Location = new System.Drawing.Point(68, 3);
            this.radioButton_拉伸.Name = "radioButton_拉伸";
            this.radioButton_拉伸.Size = new System.Drawing.Size(47, 16);
            this.radioButton_拉伸.TabIndex = 40;
            this.radioButton_拉伸.Text = "拉伸";
            this.radioButton_拉伸.UseVisualStyleBackColor = false;
            this.radioButton_拉伸.CheckedChanged += new System.EventHandler(this.radioButton_拉伸_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.radioButton_HeightColor);
            this.panel1.Controls.Add(this.radioButton_HeightGray);
            this.panel1.Location = new System.Drawing.Point(152, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(158, 22);
            this.panel1.TabIndex = 89;
            // 
            // radioButton_HeightColor
            // 
            this.radioButton_HeightColor.AutoSize = true;
            this.radioButton_HeightColor.Checked = true;
            this.radioButton_HeightColor.Location = new System.Drawing.Point(4, 4);
            this.radioButton_HeightColor.Name = "radioButton_HeightColor";
            this.radioButton_HeightColor.Size = new System.Drawing.Size(71, 16);
            this.radioButton_HeightColor.TabIndex = 42;
            this.radioButton_HeightColor.TabStop = true;
            this.radioButton_HeightColor.Text = "高度彩图";
            this.radioButton_HeightColor.UseVisualStyleBackColor = true;
            this.radioButton_HeightColor.CheckedChanged += new System.EventHandler(this.radioButton_HeightColor_CheckedChanged);
            // 
            // radioButton_HeightGray
            // 
            this.radioButton_HeightGray.AutoSize = true;
            this.radioButton_HeightGray.BackColor = System.Drawing.Color.Transparent;
            this.radioButton_HeightGray.Location = new System.Drawing.Point(81, 4);
            this.radioButton_HeightGray.Name = "radioButton_HeightGray";
            this.radioButton_HeightGray.Size = new System.Drawing.Size(71, 16);
            this.radioButton_HeightGray.TabIndex = 41;
            this.radioButton_HeightGray.Text = "高度灰图";
            this.radioButton_HeightGray.UseVisualStyleBackColor = false;
            this.radioButton_HeightGray.CheckedChanged += new System.EventHandler(this.radioButton_HeightGray_CheckedChanged);
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.BackColor = System.Drawing.Color.Transparent;
            this.label30.Location = new System.Drawing.Point(90, 17);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(59, 12);
            this.label30.TabIndex = 86;
            this.label30.Text = "显示内容:";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.BackColor = System.Drawing.Color.Transparent;
            this.label29.Location = new System.Drawing.Point(339, 17);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(59, 12);
            this.label29.TabIndex = 87;
            this.label29.Text = "显示方式:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(20, 381);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 12);
            this.label4.TabIndex = 67;
            this.label4.Text = "合成";
            // 
            // label色带23
            // 
            this.label色带23.AutoSize = true;
            this.label色带23.BackColor = System.Drawing.Color.Transparent;
            this.label色带23.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带23.Location = new System.Drawing.Point(16, 435);
            this.label色带23.Name = "label色带23";
            this.label色带23.Size = new System.Drawing.Size(25, 10);
            this.label色带23.TabIndex = 83;
            this.label色带23.Text = "----";
            // 
            // label色带56
            // 
            this.label色带56.AutoSize = true;
            this.label色带56.BackColor = System.Drawing.Color.Transparent;
            this.label色带56.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带56.Location = new System.Drawing.Point(16, 416);
            this.label色带56.Name = "label色带56";
            this.label色带56.Size = new System.Drawing.Size(25, 10);
            this.label色带56.TabIndex = 82;
            this.label色带56.Text = "----";
            // 
            // label色带16
            // 
            this.label色带16.AutoSize = true;
            this.label色带16.BackColor = System.Drawing.Color.Transparent;
            this.label色带16.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带16.Location = new System.Drawing.Point(16, 492);
            this.label色带16.Name = "label色带16";
            this.label色带16.Size = new System.Drawing.Size(25, 10);
            this.label色带16.TabIndex = 81;
            this.label色带16.Text = "----";
            // 
            // label色带13
            // 
            this.label色带13.AutoSize = true;
            this.label色带13.BackColor = System.Drawing.Color.Transparent;
            this.label色带13.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带13.Location = new System.Drawing.Point(16, 473);
            this.label色带13.Name = "label色带13";
            this.label色带13.Size = new System.Drawing.Size(25, 10);
            this.label色带13.TabIndex = 80;
            this.label色带13.Text = "----";
            // 
            // label色带上限值
            // 
            this.label色带上限值.AutoSize = true;
            this.label色带上限值.BackColor = System.Drawing.Color.Transparent;
            this.label色带上限值.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带上限值.Location = new System.Drawing.Point(16, 397);
            this.label色带上限值.Name = "label色带上限值";
            this.label色带上限值.Size = new System.Drawing.Size(25, 10);
            this.label色带上限值.TabIndex = 79;
            this.label色带上限值.Text = "----";
            // 
            // label色带12
            // 
            this.label色带12.AutoSize = true;
            this.label色带12.BackColor = System.Drawing.Color.Transparent;
            this.label色带12.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带12.Location = new System.Drawing.Point(16, 454);
            this.label色带12.Name = "label色带12";
            this.label色带12.Size = new System.Drawing.Size(25, 10);
            this.label色带12.TabIndex = 78;
            this.label色带12.Text = "----";
            // 
            // label色带下限值
            // 
            this.label色带下限值.AutoSize = true;
            this.label色带下限值.BackColor = System.Drawing.Color.Transparent;
            this.label色带下限值.Font = new System.Drawing.Font("宋体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label色带下限值.Location = new System.Drawing.Point(16, 511);
            this.label色带下限值.Name = "label色带下限值";
            this.label色带下限值.Size = new System.Drawing.Size(25, 10);
            this.label色带下限值.TabIndex = 77;
            this.label色带下限值.Text = "----";
            // 
            // panel刻度
            // 
            this.panel刻度.BackColor = System.Drawing.Color.Transparent;
            this.panel刻度.Location = new System.Drawing.Point(54, 396);
            this.panel刻度.Name = "panel刻度";
            this.panel刻度.Size = new System.Drawing.Size(10, 123);
            this.panel刻度.TabIndex = 85;
            // 
            // panel色带
            // 
            this.panel色带.BackColor = System.Drawing.Color.Transparent;
            this.panel色带.Location = new System.Drawing.Point(65, 396);
            this.panel色带.Name = "panel色带";
            this.panel色带.Size = new System.Drawing.Size(10, 123);
            this.panel色带.TabIndex = 84;
            // 
            // comboBoxParamName
            // 
            this.comboBoxParamName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxParamName.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.comboBoxParamName.FormattingEnabled = true;
            this.comboBoxParamName.ItemHeight = 14;
            this.comboBoxParamName.Location = new System.Drawing.Point(808, 12);
            this.comboBoxParamName.Name = "comboBoxParamName";
            this.comboBoxParamName.Size = new System.Drawing.Size(100, 22);
            this.comboBoxParamName.TabIndex = 90;
            this.comboBoxParamName.SelectedIndexChanged += new System.EventHandler(this.comboBoxParamName_SelectedIndexChanged);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.BackColor = System.Drawing.Color.Transparent;
            this.label21.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label21.Location = new System.Drawing.Point(761, 16);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(49, 14);
            this.label21.TabIndex = 91;
            this.label21.Text = "名称：";
            // 
            // button_save_tmp
            // 
            this.button_save_tmp.Location = new System.Drawing.Point(76, 347);
            this.button_save_tmp.Name = "button_save_tmp";
            this.button_save_tmp.Size = new System.Drawing.Size(100, 43);
            this.button_save_tmp.TabIndex = 29;
            this.button_save_tmp.Text = "保存";
            this.button_save_tmp.UseVisualStyleBackColor = true;
            this.button_save_tmp.Click += new System.EventHandler(this.button_save_tmp_Click);
            // 
            // button_open_tmp
            // 
            this.button_open_tmp.Location = new System.Drawing.Point(182, 347);
            this.button_open_tmp.Name = "button_open_tmp";
            this.button_open_tmp.Size = new System.Drawing.Size(100, 43);
            this.button_open_tmp.TabIndex = 29;
            this.button_open_tmp.Text = "打开";
            this.button_open_tmp.UseVisualStyleBackColor = true;
            this.button_open_tmp.Click += new System.EventHandler(this.button_open_tmp_Click);
            // 
            // FormCalibration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(920, 582);
            this.Controls.Add(this.comboBoxParamName);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.panel色带);
            this.Controls.Add(this.panel刻度);
            this.Controls.Add(this.panel色带B);
            this.Controls.Add(this.label色带下限值);
            this.Controls.Add(this.panel刻度B);
            this.Controls.Add(this.label色带12);
            this.Controls.Add(this.label色带下限值B);
            this.Controls.Add(this.label色带上限值);
            this.Controls.Add(this.label色带12B);
            this.Controls.Add(this.label色带13);
            this.Controls.Add(this.label色带上限值B);
            this.Controls.Add(this.label色带16);
            this.Controls.Add(this.label色带13B);
            this.Controls.Add(this.label色带56);
            this.Controls.Add(this.label色带16B);
            this.Controls.Add(this.label色带23);
            this.Controls.Add(this.label色带56B);
            this.Controls.Add(this.label色带23B);
            this.Controls.Add(this.panel色带A);
            this.Controls.Add(this.panel刻度A);
            this.Controls.Add(this.label色带下限值A);
            this.Controls.Add(this.label色带13A);
            this.Controls.Add(this.label色带16A);
            this.Controls.Add(this.label色带56A);
            this.Controls.Add(this.label色带23A);
            this.Controls.Add(this.label色带12A);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label色带上限值A);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numericUpDown_无效补间点数);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button_3Dshow);
            this.Controls.Add(this.button_3DshowB);
            this.Controls.Add(this.button_open_tmp);
            this.Controls.Add(this.button_save_tmp);
            this.Controls.Add(this.button_Eraser);
            this.Controls.Add(this.button_EraserB);
            this.Controls.Add(this.button_EraserA);
            this.Controls.Add(this.button_3DshowA);
            this.Controls.Add(this.button_Calibration);
            this.Controls.Add(this.buttonSaveImageB);
            this.Controls.Add(this.buttonSaveImageA);
            this.Controls.Add(this.buttonSaveImage);
            this.Controls.Add(this.button_Merge);
            this.Controls.Add(this.button_CamB);
            this.Controls.Add(this.button_LoadImageB);
            this.Controls.Add(this.button_CamA);
            this.Controls.Add(this.button_LoadImageA);
            this.Controls.Add(this.hWindowControl_B);
            this.Controls.Add(this.hWindowControl_A);
            this.Controls.Add(this.hWindowControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormCalibration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "标定合成";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormCalibration_FormClosing);
            this.Load += new System.EventHandler(this.FormCalibration_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormCalibration_Paint);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_无效补间点数)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private HalconDotNet.HWindowControl hWindowControl;
        private System.Windows.Forms.Button button_LoadImageB;
        private System.Windows.Forms.Button button_LoadImageA;
        private HalconDotNet.HWindowControl hWindowControl_B;
        private HalconDotNet.HWindowControl hWindowControl_A;
        private System.Windows.Forms.Button button_CamA;
        private System.Windows.Forms.Button button_CamB;
        private System.Windows.Forms.Button button_Merge;
        private System.Windows.Forms.Button button_Calibration;
        private System.Windows.Forms.Button buttonSaveImage;
        private System.Windows.Forms.Button buttonSaveImageA;
        private System.Windows.Forms.Button buttonSaveImageB;
        private System.Windows.Forms.Button button_3DshowA;
        private System.Windows.Forms.Button button_3DshowB;
        private System.Windows.Forms.Button button_3Dshow;
        private System.Windows.Forms.Button button_EraserA;
        private System.Windows.Forms.Button button_EraserB;
        private System.Windows.Forms.Button button_Eraser;
        private System.Windows.Forms.RadioButton radioButton_bin;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton_lin;
        private System.Windows.Forms.NumericUpDown numericUpDown_无效补间点数;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel色带B;
        private System.Windows.Forms.Panel panel刻度B;
        private System.Windows.Forms.Label label色带下限值B;
        private System.Windows.Forms.Label label色带12B;
        private System.Windows.Forms.Label label色带上限值B;
        private System.Windows.Forms.Label label色带13B;
        private System.Windows.Forms.Label label色带16B;
        private System.Windows.Forms.Label label色带56B;
        private System.Windows.Forms.Label label色带23B;
        private System.Windows.Forms.Panel panel色带A;
        private System.Windows.Forms.Panel panel刻度A;
        private System.Windows.Forms.Label label色带下限值A;
        private System.Windows.Forms.Label label色带13A;
        private System.Windows.Forms.Label label色带16A;
        private System.Windows.Forms.Label label色带56A;
        private System.Windows.Forms.Label label色带23A;
        private System.Windows.Forms.Label label色带12A;
        private System.Windows.Forms.Label label色带上限值A;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton radioButton_自适应;
        private System.Windows.Forms.RadioButton radioButton_拉伸;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton radioButton_HeightColor;
        private System.Windows.Forms.RadioButton radioButton_HeightGray;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label色带23;
        private System.Windows.Forms.Label label色带56;
        private System.Windows.Forms.Label label色带16;
        private System.Windows.Forms.Label label色带13;
        private System.Windows.Forms.Label label色带上限值;
        private System.Windows.Forms.Label label色带12;
        private System.Windows.Forms.Label label色带下限值;
        private System.Windows.Forms.Panel panel刻度;
        private System.Windows.Forms.Panel panel色带;
        private System.Windows.Forms.ComboBox comboBoxParamName;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Button button_save_tmp;
        private System.Windows.Forms.Button button_open_tmp;
    }
}