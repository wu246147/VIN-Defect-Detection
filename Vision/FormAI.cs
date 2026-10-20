using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionLin
{
    public partial class FormAI : Form
    {
        HTuple hv_WindowHandle1 = null;
        HTuple hv_WindowHandle2 = null;
        public FormAI()
        {
            InitializeComponent();
            HOperatorSet.SetWindowAttr("background_color", "black");
            HOperatorSet.OpenWindow(-1, -1, hWindowControl1.Width - 4, hWindowControl1.Height - 4, hWindowControl1.HalconWindow, "", "", out hv_WindowHandle1);
            HOperatorSet.OpenWindow(-1, -1, hWindowControl2.Width - 4, hWindowControl2.Height - 4, hWindowControl2.HalconWindow, "", "", out hv_WindowHandle2);
        }

        private void FormVisionSet_Load(object sender, EventArgs e)
        {
            //comboBoxCar.Items.AddRange(_param.vision.LoadName());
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
                //_param.vision.LoadFileImage(comboBox_source.Text);
            }
        }
        private void comboBox_source_SelectedIndexChanged(object sender, EventArgs e)
        {
            label_index.Text = comboBox_source.SelectedIndex.ToString();
        }
        private void label_index_Click(object sender, EventArgs e)
        {
            if (File.Exists(comboBox_source.Text))
            {
                //_param.vision.LoadFileImage(comboBox_source.Text);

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




        private void comboBoxCar_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (_param.vision.sets.ContainsKey(_param.NowCarName) && _param.isAlter)
            //{
            //    DialogResult dialogResult = MessageBox.Show("是否保存" + _param.NowCarName + "参数？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            //    if (dialogResult == DialogResult.Yes)
            //    {
            //        if (!_param.vision.sets[_param.NowCarName].Save())
            //        {
            //            MessageBox.Show("保存失败！！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        }
            //    }
            //    _param.isAlter = false;
            //}


        }

        private void FormVisionSet_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if (_param.vision.sets.ContainsKey(_param.NowCarName) && _param.isAlter)
            //{
            //    DialogResult dialogResult = MessageBox.Show("是否保存" + _param.NowCarName + "参数？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            //    if (dialogResult == DialogResult.Yes)
            //    {
            //        if (!_param.vision.sets[_param.NowCarName].Save())
            //        {
            //            MessageBox.Show("保存失败！！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //            e.Cancel = true;
            //            return;
            //        }
            //        else
            //        {
            //            _param.isAlter = false;
            //        }
            //    }
            //    else if (dialogResult == DialogResult.Cancel)
            //    {
            //        e.Cancel = true;
            //        return;
            //    }
            //}

        }

        bool block = true;
        FormResults fr = null;
        private void label_RunAll_Click(object sender, EventArgs e)
        {
            //if (block)
            //{
            //    block = false;
            //    if (label_RunAll.Text == "分析窗口")
            //    {
            //        if (filePaths != null)
            //        {
            //            if (fr != null && !fr.IsClosing)
            //            {
            //                fr.Invoke(new Action(() =>
            //                {
            //                    fr.WindowState = FormWindowState.Normal;
            //                    fr.TopMost = true;
            //                    fr.TopMost = false;
            //                }));
            //                return;
            //            }
            //            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            //            {
            //                fr = new FormResults(filePaths, _param.vision.sets[_param.NowCarName]);
            //                new Thread(() =>
            //                {
            //                    try
            //                    {
            //                        fr.ShowDialog();
            //                        label_RunAll.Invoke(new Action(() => { label_RunAll.Text = "分析窗口"; }));
            //                    }
            //                    catch (Exception ex)
            //                    {
            //                        MessageBox.Show(ex.ToString());
            //                    }
            //                }).Start();
            //                label_RunAll.Text = "获取筛选";
            //            }
            //        }
            //    }
            //    else if (label_RunAll.Text == "获取筛选")
            //    {
            //        if (fr != null && !fr.IsClosing && fr.outFilePaths != null)
            //        {
            //            filePaths = fr.outFilePaths;
            //            comboBox_source.Items.Clear();
            //            comboBox_source.Items.AddRange(filePaths);
            //            label_index.Text = comboBox_source.SelectedIndex.ToString();
            //        }
            //    }
            //    block = true;
            //}
        }

        private void FormVisionSet_Paint(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;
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
        public void DispObj1(HObject hObject)
        {
            DispObj(hObject, hv_WindowHandle1);
        }
        public void DispObj2(HObject hObject)
        {
            DispObj(hObject, hv_WindowHandle2);
        }
        public void DispObj(HObject hObject, HTuple hv_WindowHandle)
        {
            if (hObject == null)
            {
                HOperatorSet.ClearWindow(hv_WindowHandle1);
                return;
            }
            if (hObject is HImage)
            {
                HImage img = (HImage)hObject;
                int w, h;
                img.GetImageSize(out w, out h);
                HTuple row, column, width, height;
                HOperatorSet.GetWindowExtents(hv_WindowHandle, out row, out column, out width, out height);

                double wndRatio = (double)width / (double)height;
                double imgRatio = (double)w / (double)h;
                int beginRow, beginCol, endRow, endCol;
                if (wndRatio > imgRatio)
                {
                    beginRow = 0;
                    endRow = h;
                    beginCol = (int)((w - h * wndRatio) / 2d);
                    endCol = (int)(w - (w - h * wndRatio) / 2d);
                }
                else
                {
                    beginRow = (int)(-(w / wndRatio - h) / 2d);
                    endRow = (int)(h + (w / wndRatio - h) / 2d);
                    beginCol = 0;
                    endCol = w;
                }

                HOperatorSet.SetPart(hv_WindowHandle, beginRow, beginCol, endRow, endCol);
            }
            HOperatorSet.DispObj(hObject, hv_WindowHandle);
        }
    }
}
