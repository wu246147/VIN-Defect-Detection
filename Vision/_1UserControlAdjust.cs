using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace VisionLin
{
    public partial class _1UserControlAdjust : UserControlBase
    {
        public _1UserControlAdjust(Param param)
        {
            _param = param;
            InitializeComponent();
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                numericUpDown_mean.Value = _param.vision.sets[_param.NowCarName].gSet.mean;
                numericUpDown_Median.Value = _param.vision.sets[_param.NowCarName].gSet.median;
                numericUpDownRow1.Value = _param.vision.sets[_param.NowCarName].gSet.Row1;
                numericUpDownRow2.Value = _param.vision.sets[_param.NowCarName].gSet.Row2;
                numericUpDownColumn1.Value = _param.vision.sets[_param.NowCarName].gSet.Column1;
                numericUpDownColumn2.Value = _param.vision.sets[_param.NowCarName].gSet.Column2;
                checkBoxIsRow.Checked = _param.vision.sets[_param.NowCarName].gSet.isRow;
                numericUpDownZeroPlane.Value = _param.vision.sets[_param.NowCarName].gSet.zeroPlane;
                numericUpDownMaxPlane.Value = _param.vision.sets[_param.NowCarName].gSet.maxPlane;
                numericUpDown_图像半高.Value = _param.vision.sets[_param.NowCarName].gSet.图像半高;
                numericUpDown_矫正半高.Value = _param.vision.sets[_param.NowCarName].gSet.矫正半高;
                checkBox_自动定位矫正.Checked = _param.vision.sets[_param.NowCarName].gSet.自动定位矫正;
                textBox_定位矫正标志符.Text = _param.vision.sets[_param.NowCarName].gSet.定位矫正标志符;
                numericUpDown_定位矫正半宽.Value = _param.vision.sets[_param.NowCarName].gSet.定位矫正半宽;

                numericUpDown_mean.ValueChanged += UpData;
                numericUpDown_Median.ValueChanged += UpData;
                numericUpDownRow1.ValueChanged += UpData;
                numericUpDownRow2.ValueChanged += UpData;
                numericUpDownColumn1.ValueChanged += UpData;
                numericUpDownColumn2.ValueChanged += UpData;
                checkBoxIsRow.CheckedChanged += UpData;
                numericUpDownZeroPlane.ValueChanged += UpData;
                numericUpDownMaxPlane.ValueChanged += UpData;
                numericUpDown_矫正半高.ValueChanged += UpData;
                numericUpDown_图像半高.ValueChanged += UpData;
                checkBox_自动定位矫正.CheckedChanged += UpData;
                textBox_定位矫正标志符.TextChanged += UpData;
                numericUpDown_定位矫正半宽.ValueChanged += UpData;
            }
        }
        void UpData(object sender, EventArgs e)
        {
            _param.isAlter = true;
            _param.vision.sets[_param.NowCarName].gSet.mean = (int)numericUpDown_mean.Value;
            _param.vision.sets[_param.NowCarName].gSet.median = (int)numericUpDown_Median.Value;
            _param.vision.sets[_param.NowCarName].gSet.Row1 = (int)numericUpDownRow1.Value;
            _param.vision.sets[_param.NowCarName].gSet.Row2 = (int)numericUpDownRow2.Value;
            _param.vision.sets[_param.NowCarName].gSet.Column1 = (int)numericUpDownColumn1.Value;
            _param.vision.sets[_param.NowCarName].gSet.Column2 = (int)numericUpDownColumn2.Value;
            _param.vision.sets[_param.NowCarName].gSet.isRow = checkBoxIsRow.Checked;
            _param.vision.sets[_param.NowCarName].gSet.zeroPlane = (int)numericUpDownZeroPlane.Value;
            _param.vision.sets[_param.NowCarName].gSet.maxPlane = (int)numericUpDownMaxPlane.Value;
            _param.vision.sets[_param.NowCarName].gSet.矫正半高 = (int)numericUpDown_矫正半高.Value;
            _param.vision.sets[_param.NowCarName].gSet.图像半高 = (int)numericUpDown_图像半高.Value;
            _param.vision.sets[_param.NowCarName].gSet.自动定位矫正 = checkBox_自动定位矫正.Checked;
            _param.vision.sets[_param.NowCarName].gSet.定位矫正标志符 = textBox_定位矫正标志符.Text;
            _param.vision.sets[_param.NowCarName].gSet.定位矫正半宽 = (int)numericUpDown_定位矫正半宽.Value;
        }

        public bool IsDrawing { get { return drawing; } }
        bool drawing = false;
        private void buttonDrawRectangle_Click(object sender, EventArgs e)
        {
            try
            {
                if (drawing)
                {
                    return;
                }
                ShowGrayScaleImage(_param.vision._imageRun, trackBarMin.Value, trackBarMax.Value);
                //提示
                _param.HalconWindow.GetPart(out int row1, out int column1, out int row2, out int column2);
                _param.HalconWindow.SetColor("red");
                _param.HalconWindow.SetTposition(row1 + 1, column1 + 10);
                _param.HalconWindow.WriteString("左键:编辑直线 右键:完成绘制");

                double hv_Row1, hv_Column1, hv_Row2, hv_Column2;
                _param.hv_WindowControl.Select();
                _param.HalconWindow.SetColor("red");
                drawing = true;
                if (numericUpDownRow1.Value != 0 || numericUpDownRow2.Value != 0 || numericUpDownColumn1.Value != 0 || numericUpDownColumn2.Value != 0)
                {
                    _param.HalconWindow.DrawLineMod((int)numericUpDownRow1.Value, (int)numericUpDownColumn1.Value, (int)numericUpDownRow2.Value, (int)numericUpDownColumn2.Value, out hv_Row1, out hv_Column1, out hv_Row2, out hv_Column2);
                }
                else
                {
                    _param.HalconWindow.DrawLine(out hv_Row1, out hv_Column1, out hv_Row2, out hv_Column2);
                }
                drawing = false;
                numericUpDownRow1.Value = (int)hv_Row1;
                numericUpDownColumn1.Value = (int)hv_Column1;
                numericUpDownRow2.Value = (int)hv_Row2;
                numericUpDownColumn2.Value = (int)hv_Column2;
                ShowGrayScaleImage(_param.vision._imageRun, trackBarMin.Value, trackBarMax.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonShowRectangle_Click(object sender, EventArgs e)
        {
            try
            {
                int mean = (int)numericUpDown_mean.Value;
                int Row1 = (int)numericUpDownRow1.Value;
                int Row2 = (int)numericUpDownRow2.Value;
                int Column1 = (int)numericUpDownColumn1.Value;
                int Column2 = (int)numericUpDownColumn2.Value;
                int 矫正半高 = (int)numericUpDown_矫正半高.Value;
                int 图像半高 = (int)numericUpDown_图像半高.Value;
                ShowGrayScaleImage(_param.vision._imageRun, trackBarMin.Value, trackBarMax.Value);

                if (!checkBoxIsRow.Checked)
                {
                    _param.HalconWindow.SetColor("blue");
                    _param.HalconWindow.SetDraw("margin");
                    _param.HalconWindow.DispLine((double)Row1 - 图像半高, Column1, Row2 - 图像半高, Column2);
                    _param.HalconWindow.DispLine((double)Row1 + 图像半高, Column1, Row2 + 图像半高, Column2);
                    _param.HalconWindow.DispLine((double)Row1 - 图像半高, Column1, Row1 + 图像半高, Column1);
                    _param.HalconWindow.DispLine((double)Row2 - 图像半高, Column2, Row2 + 图像半高, Column2);

                    _param.HalconWindow.SetColor("red");
                    _param.HalconWindow.SetDraw("margin");
                    _param.HalconWindow.DispLine((double)Row1 - 矫正半高, Column1, Row2 - 矫正半高, Column2);
                    _param.HalconWindow.DispLine((double)Row1 + 矫正半高, Column1, Row2 + 矫正半高, Column2);
                    _param.HalconWindow.DispLine((double)Row1 - 矫正半高, Column1, Row1 + 矫正半高, Column1);
                    _param.HalconWindow.DispLine((double)Row2 - 矫正半高, Column2, Row2 + 矫正半高, Column2);

                    _param.HalconWindow.SetColor("green");
                    _param.HalconWindow.SetDraw("fill");
                    _param.HalconWindow.DispCircle((double)Row1 - 矫正半高, Column1, mean / 2);
                    _param.HalconWindow.DispCircle((double)Row2 - 矫正半高, Column2, mean / 2);
                    _param.HalconWindow.DispCircle((double)Row1 + 矫正半高, Column1, mean / 2);
                    _param.HalconWindow.DispCircle((double)Row2 + 矫正半高, Column2, mean / 2);
                }
                else
                {
                    {
                        int height = Math.Abs(Row2 - Row1) + 1 + 图像半高 * 2;
                        int RowUp = (Row2 + Row1) / 2 - (height - 1) / 2;
                        int RowDown = RowUp + height - 1;

                        _param.HalconWindow.SetColor("blue");
                        _param.HalconWindow.SetDraw("margin");
                        _param.HalconWindow.DispRectangle1((double)RowUp, Column1, RowDown, Column2);
                    }
                    {
                        int height = Math.Abs(Row2 - Row1) + 1 + 矫正半高 * 2;
                        int RowUp = (Row2 + Row1) / 2 - (height - 1) / 2;
                        int RowDown = RowUp + height - 1;

                        _param.HalconWindow.SetColor("red");
                        _param.HalconWindow.SetDraw("margin");
                        _param.HalconWindow.DispRectangle1((double)RowUp, Column1, RowDown, Column2);

                        _param.HalconWindow.SetColor("green");
                        _param.HalconWindow.SetDraw("fill");
                        _param.HalconWindow.DispCircle((double)RowUp, Column1, mean / 2);
                        _param.HalconWindow.DispCircle((double)RowUp, Column2, mean / 2);
                        _param.HalconWindow.DispCircle((double)RowDown, Column1, mean / 2);
                        _param.HalconWindow.DispCircle((double)RowDown, Column2, mean / 2);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            try
            {
                Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        HImage ho_ImageAdjust = null;
        public override void Run()
        {
            if (_param.vision._imageRun == null)
            {
                return;
            }
            try
            {
                var set = _param.vision.sets[_param.NowCarName];
                DispObj(null);
                int[] 自动直线坐标 = null;
                if (set.gSet.自动定位矫正 && set.charModels.ContainsKey(set.gSet.定位矫正标志符))
                {
                    自动直线坐标 = _param.vision.自动定位矫正(_param.vision._imageRun, set.Models[set.gSet.定位矫正标志符], set.gSet.定位矫正半宽);
                }
                if (自动直线坐标 != null && 自动直线坐标.Length == 4)
                {
                    ho_ImageAdjust = _param.vision.ImageAdjust(_param.vision._imageRun, set.gSet.mean, set.gSet.median, 自动直线坐标[0], 自动直线坐标[1], 自动直线坐标[2], 自动直线坐标[3], set.gSet.矫正半高, set.gSet.图像半高, set.gSet.zeroPlane, set.gSet.maxPlane, set.gSet.isRow);
                }
                else
                {
                    ho_ImageAdjust = _param.vision.ImageAdjust(_param.vision._imageRun, set.gSet.mean, set.gSet.median, set.gSet.Row1, set.gSet.Column1, set.gSet.Row2, set.gSet.Column2, set.gSet.矫正半高, set.gSet.图像半高, set.gSet.zeroPlane, set.gSet.maxPlane, set.gSet.isRow);
                }

                DispObj(ho_ImageAdjust);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void buttonSaveImage_Click(object sender, EventArgs e)
        {
            if (ho_ImageAdjust != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "PNG|*.png";
                if (DialogResult.OK == sfd.ShowDialog())
                {
                    ho_ImageAdjust.WriteImage("png 1", 0, sfd.FileName);
                    MessageBox.Show("保存成功！");
                }
            }
        }

        private void trackBarMin_ValueChanged(object sender, EventArgs e)
        {
            numericUpDownMin.Value = trackBarMin.Value;
        }

        private void trackBarMax_ValueChanged(object sender, EventArgs e)
        {
            numericUpDownMax.Value = trackBarMax.Value;
        }

        private void numericUpDownMin_ValueChanged(object sender, EventArgs e)
        {
            trackBarMin.Value = (int)numericUpDownMin.Value;
            if (numericUpDownMin.Value > numericUpDownMax.Value)
            {
                numericUpDownMax.Value = numericUpDownMin.Value;
            }
            else
            {
                ShowGrayScaleImage(_param.vision._imageRun, trackBarMin.Value, trackBarMax.Value);
            }
        }

        private void numericUpDownMax_ValueChanged(object sender, EventArgs e)
        {
            trackBarMax.Value = (int)numericUpDownMax.Value;
            if (numericUpDownMin.Value > numericUpDownMax.Value)
            {
                numericUpDownMin.Value = numericUpDownMax.Value;
            }
            else
            {
                ShowGrayScaleImage(_param.vision._imageRun, trackBarMin.Value, trackBarMax.Value);
            }
        }

        void ShowGrayScaleImage(HImage hImage, double gMin, double gMax)
        {
            try
            {
                //显示
                DispObj(null);
                double mult = 65535 / (gMax - gMin);
                double add = -mult * gMin;
                HImage grayHImage = hImage.ScaleImage(mult, add);
                DispObj(grayHImage);
                grayHImage.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
