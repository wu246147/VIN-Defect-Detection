using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using System.IO;
using System.Threading;
using CommonClass;
using System.Drawing.Drawing2D;
using System.Windows.Controls;
using OpenCvSharp;

namespace VisionLin
{
    public partial class FormVisionSet : Form
    {
        Param _param = new Param();
        Dictionary<int, UserControlBase> uc = new Dictionary<int, UserControlBase>();

        public FormVisionSet(Vision vision)
        {
            InitializeComponent();
            //HOperatorSet.SetWindowAttr("background_color", "black");
            _param.HalconWindow = hWindowControl1.HalconWindow;
            _param.hv_WindowControl = hWindowControl1;
            _param.HalconWindow.SetWindowParam("background_color", "black");
            _param.vision = vision;
        }

        private void FormVisionSet_Load(object sender, EventArgs e)
        {
            comboBoxCar.Items.AddRange(_param.vision.LoadCarName());
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.P:
                    button_save_process_img.Enabled = !button_save_process_img.Enabled;
                    return true;   // 已处理，不再传递
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        string[] filePaths = null;

        private void label_Load_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.Title = "请选择文件";
            ofd.Filter = "Image|*.png;*.tif";
            if (DialogResult.OK == ofd.ShowDialog())
            {
                filePaths = ofd.FileNames;
                comboBox_source.Items.Clear();
                comboBox_source.Items.AddRange(filePaths);
                comboBox_source.SelectedIndex = 0;
                label_index.Text = comboBox_source.SelectedIndex.ToString();
                _param.vision.LoadFileImage(comboBox_source.Text);
            }
        }
        private void comboBox_source_SelectedIndexChanged(object sender, EventArgs e)
        {
            label_index.Text = comboBox_source.SelectedIndex.ToString();
        }
        private void label_index_Click(object sender, EventArgs e)
        {
            if (treeViewFlow.SelectedNode != null && comboBox_source.SelectedIndex != -1)
            {
                if (File.Exists(comboBox_source.Text))
                {
                    _param.vision.LoadFileImage(comboBox_source.Text);
                    Run(treeViewFlow.SelectedNode.Index);
                }
            }
        }
        private void label_up_Click(object sender, EventArgs e)
        {
            if (comboBox_source.Items.Count < 1)
            {
                return;
            }
            if (comboBox_source.SelectedIndex <= 0)
            {
                comboBox_source.SelectedIndex = comboBox_source.Items.Count - 1;
            }
            else
            {
                comboBox_source.SelectedIndex -= 1;
            }
            label_index.Text = comboBox_source.SelectedIndex.ToString();
            label_index_Click(null, null);
        }

        private void label_down_Click(object sender, EventArgs e)
        {
            if (comboBox_source.Items.Count < 1)
            {
                return;
            }
            if (comboBox_source.SelectedIndex >= comboBox_source.Items.Count - 1)
            {
                comboBox_source.SelectedIndex = 0;
            }
            else
            {
                comboBox_source.SelectedIndex += 1;
            }
            label_index.Text = comboBox_source.SelectedIndex.ToString();
            label_index_Click(null, null);
        }
        void Run(int index)
        {
            if (comboBoxCar.Text == "")
            {
                MessageBox.Show("请先选择车型！");
                return;
            }
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Start();
            try
            {
                if (index <= 8)
                {
                    for (int i = 0; i <= index; i++)
                    {
                        if (!uc.ContainsKey(i))
                        {
                            CreateUserControl(i);
                        }
                        uc[i].Run();
                    }
                }
                else
                {
                    if (uc.ContainsKey(index)) uc[index].Run();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            sw.Stop();
            label_runTime.Text = sw.ElapsedMilliseconds.ToString() + " ms";
        }

        private void treeViewFlow_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node != null)
            {
                if (comboBoxCar.Text == "")
                {
                    MessageBox.Show("请先选择车型！");
                    treeViewFlow.SelectedNode = null;
                    return;
                }
                foreach (TreeNode item in treeViewFlow.Nodes)
                {
                    item.BackColor = Color.WhiteSmoke;//FromArgb(107, 192, 233);
                }
                treeViewFlow.SelectedNode = e.Node;
                treeViewFlow.SelectedNode.BackColor = Color.FromArgb(51, 153, 255);
                ShowUserControl(e.Node.Index);
            }
        }

        void ShowUserControl(int index)
        {
            foreach (var item in uc.Values)
            {
                item.Visible = false;
            }
            if (!uc.ContainsKey(index))
            {
                CreateUserControl(index);
            }
            uc[index].Visible = true;
        }

        private void CreateUserControl(int index)
        {
            switch (index)
            {
                case 0:
                    uc.Add(index, new _0UserControlImage(_param));
                    break;
                case 1:
                    uc.Add(index, new _1UserControlAdjust(_param));
                    break;
                case 2:
                    uc.Add(index, new _2UserControlExtract(_param));
                    break;
                case 3:
                    uc.Add(index, new _3UserControlOCR(_param));
                    break;
                case 4:
                    uc.Add(index, new _4UserControlMatching(_param));
                    break;
                case 5:
                    uc.Add(index, new _5UserControlDefect(_param));
                    break;
                case 6:
                    uc.Add(index, new _6UserControlDepth(_param));
                    break;
                case 7:
                    uc.Add(index, new _7UserControlDepths(_param));
                    break;
                case 8:
                    uc.Add(index, new _8UserControlWidth(_param));
                    break;
                case 9:
                    uc.Add(index, new _9UserControlResult(_param));
                    break;
                default:
                    break;
            }
            panel.Controls.Add(uc[index]);
        }


        private void comboBoxCar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_param.vision.sets.ContainsKey(_param.NowCarName) && _param.isAlter)
            {
                DialogResult dialogResult = MessageBox.Show("是否保存" + _param.NowCarName + "参数？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (!_param.vision.sets[_param.NowCarName].Save())
                    {
                        MessageBox.Show("保存失败：" + _param.vision.sets[_param.NowCarName].ErrMsg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.comboBoxCar.SelectedIndexChanged -= new System.EventHandler(this.comboBoxCar_SelectedIndexChanged);
                        comboBoxCar.Text = _param.NowCarName;
                        this.comboBoxCar.SelectedIndexChanged += new System.EventHandler(this.comboBoxCar_SelectedIndexChanged);
                        return;
                    }
                }
                _param.isAlter = false;
            }

            uc.Clear();
            panel.Controls.Clear();
            treeViewFlow.SelectedNode = null;
            _param.NowCarName = comboBoxCar.Text;

            _param.vision.ClearHalconAllMemory();
            //刷新参数
            if (!_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                _param.vision.sets.Add(_param.NowCarName, new Setting(_param.NowCarName));
            }
            _param.vision.sets[_param.NowCarName].Load();

            //清除更新临时OCR训练文件
            string tempPath = AppDomain.CurrentDomain.BaseDirectory + "temp\\";
            if (!Directory.Exists(tempPath))
            {
                Directory.CreateDirectory(tempPath);
            }
            string trfTempPath = tempPath + "train_ocr.trf";
            string trfPath = AppDomain.CurrentDomain.BaseDirectory + "Data\\Project\\" + _param.NowCarName + "\\train_ocr.trf";
            if (File.Exists(trfTempPath))
            {
                File.Delete(trfTempPath);
            }
            if (File.Exists(trfPath))
            {
                File.Copy(trfPath, trfTempPath);
            }
        }

        private void FormVisionSet_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_param.vision.sets.ContainsKey(_param.NowCarName) && _param.isAlter)
            {
                DialogResult dialogResult = MessageBox.Show("是否保存" + _param.NowCarName + "参数？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (!_param.vision.sets[_param.NowCarName].Save())
                    {
                        MessageBox.Show("保存失败：" + _param.vision.sets[_param.NowCarName].ErrMsg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        e.Cancel = true;
                        return;
                    }
                    else
                    {
                        _param.isAlter = false;
                    }
                }
                else if (dialogResult == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
            }
            _param.vision.ClearHalconAllMemory();
            //清除更新临时OCR训练文件
            string trfTempPath = AppDomain.CurrentDomain.BaseDirectory + "temp\\train_ocr.trf";
            if (File.Exists(trfTempPath))
            {
                File.Delete(trfTempPath);
            }
        }

        bool block = true;
        FormResults fr = null;
        private void label_RunAll_Click(object sender, EventArgs e)
        {
            if (block)
            {
                block = false;
                if (label_RunAll.Text == "分析窗口")
                {
                    if (filePaths != null)
                    {
                        if (fr != null && !fr.IsClosing)
                        {
                            fr.Invoke(new Action(() =>
                            {
                                fr.WindowState = FormWindowState.Normal;
                                fr.TopMost = true;
                                fr.TopMost = false;
                            }));
                            return;
                        }
                        if (_param.vision.sets.ContainsKey(_param.NowCarName))
                        {
                            fr = new FormResults(filePaths, _param.vision.sets[_param.NowCarName]);
                            new Thread(() =>
                            {
                                try
                                {
                                    fr.ShowDialog();
                                    label_RunAll.Invoke(new Action(() => { label_RunAll.Text = "分析窗口"; }));
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.ToString());
                                }
                            }).Start();
                            label_RunAll.Text = "获取筛选";
                        }
                    }
                }
                else if (label_RunAll.Text == "获取筛选")
                {
                    if (fr != null && !fr.IsClosing && fr.outFilePaths != null)
                    {
                        filePaths = fr.outFilePaths;
                        comboBox_source.Items.Clear();
                        comboBox_source.Items.AddRange(filePaths);
                        label_index.Text = comboBox_source.SelectedIndex.ToString();
                    }
                }
                block = true;
            }
        }

        private void FormVisionSet_Paint(object sender, PaintEventArgs e)
        {
            System.Windows.Forms.Control control = (System.Windows.Forms.Control)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;//抗锯齿

            GraphicsPath graphicsPath = new GraphicsPath();
            if (control.ClientRectangle.Width > 0 && control.ClientRectangle.Height > 0)
            {
                graphicsPath.AddRectangle(control.ClientRectangle);
                LinearGradientBrush brush = new LinearGradientBrush(control.ClientRectangle, Color.FromArgb(100, 212, 225), Color.FromArgb(100, 162, 225), LinearGradientMode.BackwardDiagonal);
                g.FillPath(brush, graphicsPath);
            }
        }

        private void button_save_process_img_Click(object sender, EventArgs e)
        {
            //保存路径
            string save_dir = "D://data//processImg//";
            Directory.CreateDirectory(save_dir);

            if (comboBox_source.Items.Count < 1)
            {
                return;
            }
            //初始化
            comboBox_source.SelectedIndex = 0;

            //遍历全部图片

            for (int i = 0; i < comboBox_source.Items.Count - 1; i++)
            {
                label_index.Text = comboBox_source.SelectedIndex.ToString();

                if (File.Exists(comboBox_source.Text))
                {
                    _param.vision.LoadFileImage(comboBox_source.Text);
                    Run(1);
                }

                //图片处理保存
                HImage image = _param.vision._imageAdjust;
                //HImage himg8 = image
                //    .ScaleImage(255.0 / 65535.0, 0)   // 线性缩到 0-255
                //    .ConvertImageType("byte");     // 转 unsigned 8-bit

                string save_path = save_dir + Path.GetFileNameWithoutExtension(comboBox_source.Text)+".png";

                Onnx.HImageToMat(image, out Mat processImg);

                Onnx.ProcessImage(processImg, out Mat gray_clahe);

                Cv2.ImWrite(save_path, gray_clahe);

                //himg8.WriteImage("png", 0, save_path);

                //下一张
                if (comboBox_source.SelectedIndex >= comboBox_source.Items.Count - 1)
                {
                    comboBox_source.SelectedIndex = 0;
                }
                else
                {
                    comboBox_source.SelectedIndex += 1;
                }
            }
        }

    }
    public class Param
    {
        public string NowCarName = "";
        public bool isAlter = false;
        public Vision vision = new Vision();
        public HWindow HalconWindow = null;
        public HWindowControl hv_WindowControl;
    }

}
