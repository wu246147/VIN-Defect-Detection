using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;

namespace VisionLin
{
    public partial class _2UserControlExtract : UserControlBase
    {
        public _2UserControlExtract(Param param)
        {
            _param = param;
            InitializeComponent();
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                radioButton固定阈值.Checked = !_param.vision.sets[_param.NowCarName].gSet.动态阈值;
                radioButton动态阈值.Checked = _param.vision.sets[_param.NowCarName].gSet.动态阈值;
                numericUpDownMin.Value = _param.vision.sets[_param.NowCarName].gSet.min;
                numericUpDownMax.Value = _param.vision.sets[_param.NowCarName].gSet.max;
                numericUpDown均值大小.Value = _param.vision.sets[_param.NowCarName].gSet.均值大小;
                numericUpDown差异阈值.Value = _param.vision.sets[_param.NowCarName].gSet.差异阈值;
                numericUpDown填充面积.Value = _param.vision.sets[_param.NowCarName].gSet.填充面积;
                numericUpDown剔除面积.Value = _param.vision.sets[_param.NowCarName].gSet.剔除面积;
                numericUpDownClosing.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.colsing;
                numericUpDownCount.Value = _param.vision.sets[_param.NowCarName].gSet.count;
                numericUpDownRowFirst.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.RowFirst;
                numericUpDownColumnFirst.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.ColumnFirst;
                numericUpDownRowLast.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.RowLast;
                numericUpDownColumnLast.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.ColumnLast;
                numericUpDownHalfWidth.Value = _param.vision.sets[_param.NowCarName].gSet.halfWidth;
                numericUpDownHalfHeight.Value = _param.vision.sets[_param.NowCarName].gSet.halfHeight;
                checkBox_FindLocation.Checked = _param.vision.sets[_param.NowCarName].gSet.bFindLocation;
                textBox_FindString.Text = _param.vision.sets[_param.NowCarName].gSet.FindString;

                radioButton固定阈值.CheckedChanged += UpData;
                radioButton动态阈值.CheckedChanged += UpData;
                numericUpDownMin.ValueChanged += UpData;
                numericUpDownMax.ValueChanged += UpData;
                numericUpDown均值大小.ValueChanged += UpData;
                numericUpDown差异阈值.ValueChanged += UpData;
                numericUpDown填充面积.ValueChanged += UpData;
                numericUpDown剔除面积.ValueChanged += UpData;
                numericUpDownClosing.ValueChanged += UpData;
                numericUpDownCount.ValueChanged += UpData;
                numericUpDownRowFirst.ValueChanged += UpData;
                numericUpDownColumnFirst.ValueChanged += UpData;
                numericUpDownRowLast.ValueChanged += UpData;
                numericUpDownColumnLast.ValueChanged += UpData;
                numericUpDownHalfWidth.ValueChanged += UpData;
                numericUpDownHalfHeight.ValueChanged += UpData;
                checkBox_FindLocation.CheckedChanged += UpData;
                textBox_FindString.TextChanged += UpData;
            }
        }
        void UpData(object sender, EventArgs e)
        {
            _param.isAlter = true;
            _param.vision.sets[_param.NowCarName].gSet.动态阈值 = radioButton动态阈值.Checked;
            _param.vision.sets[_param.NowCarName].gSet.min = (int)numericUpDownMin.Value;
            _param.vision.sets[_param.NowCarName].gSet.max = (int)numericUpDownMax.Value;
            _param.vision.sets[_param.NowCarName].gSet.均值大小 = (int)numericUpDown均值大小.Value;
            _param.vision.sets[_param.NowCarName].gSet.差异阈值 = (int)numericUpDown差异阈值.Value;
            _param.vision.sets[_param.NowCarName].gSet.填充面积 = (int)numericUpDown填充面积.Value;
            _param.vision.sets[_param.NowCarName].gSet.剔除面积 = (int)numericUpDown剔除面积.Value;
            _param.vision.sets[_param.NowCarName].gSet.colsing = (double)numericUpDownClosing.Value;
            _param.vision.sets[_param.NowCarName].gSet.count = (int)numericUpDownCount.Value;
            _param.vision.sets[_param.NowCarName].gSet.RowFirst = (double)numericUpDownRowFirst.Value;
            _param.vision.sets[_param.NowCarName].gSet.ColumnFirst = (double)numericUpDownColumnFirst.Value;
            _param.vision.sets[_param.NowCarName].gSet.RowLast = (double)numericUpDownRowLast.Value;
            _param.vision.sets[_param.NowCarName].gSet.ColumnLast = (double)numericUpDownColumnLast.Value;
            _param.vision.sets[_param.NowCarName].gSet.halfWidth = (int)numericUpDownHalfWidth.Value;
            _param.vision.sets[_param.NowCarName].gSet.halfHeight = (int)numericUpDownHalfHeight.Value;
            _param.vision.sets[_param.NowCarName].gSet.bFindLocation = checkBox_FindLocation.Checked;
            _param.vision.sets[_param.NowCarName].gSet.FindString = textBox_FindString.Text;
        }

        private void radioButton固定阈值_CheckedChanged(object sender, EventArgs e)
        {
            groupBox固定阈值.Enabled = radioButton固定阈值.Checked;
            groupBox动态阈值.Enabled = radioButton动态阈值.Checked;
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
            ShowThresholdRegion(trackBarMin.Value, trackBarMax.Value);
        }

        private void numericUpDownMax_ValueChanged(object sender, EventArgs e)
        {
            trackBarMax.Value = (int)numericUpDownMax.Value;
            ShowThresholdRegion(trackBarMin.Value, trackBarMax.Value);
        }

        public void ShowThresholdRegion(double min, double max)
        {
            if (_param.vision._imageAdjust == null)
            {
                return;
            }
            DispObj(_param.vision._imageAdjust);
            _param.HalconWindow.SetColor("red");
            _param.HalconWindow.SetDraw("fill");
            if (min <= max)
            {
                HRegion thresholdRegion = _param.vision._imageAdjust.Threshold(min, max);
                DispObj(thresholdRegion);
                thresholdRegion.Dispose();
            }
            else
            {
                DispObj(_param.vision._imageAdjust.Threshold(min, 65535));
                _param.HalconWindow.SetColor("green");
                DispObj(_param.vision._imageAdjust.Threshold(0, max));
            }
        }

        private void buttonDrawRectangle_Click(object sender, EventArgs e)
        {
            try
            {
                _param.HalconWindow.ClearWindow();
                if (_param.vision._imageAdjust == null)
                {
                    return;
                }

                int num = (int)numericUpDownCount.Value;
                double closing = (double)numericUpDownClosing.Value;
                HRegion[] hRegion;
                if (radioButton固定阈值.Checked)
                {
                    int min = (int)numericUpDownMin.Value;
                    int max = (int)numericUpDownMax.Value;
                    hRegion = _param.vision.ImageAutoExtract(_param.vision._imageAdjust, min, max, closing, num);
                }
                else
                {
                    int 均值大小 = (int)numericUpDown均值大小.Value;
                    double 差异阈值 = (double)numericUpDown差异阈值.Value;
                    hRegion = _param.vision.ImageAutoExtractDyn(_param.vision._imageAdjust, 均值大小, 差异阈值, closing, num);
                }

                _param.HalconWindow.SetColored(12);
                _param.HalconWindow.SetDraw("fill");
                for (int i = 0; i < hRegion.Length; i++)
                {
                    DispObj(hRegion[i]);
                }

                int count = hRegion.Length;
                hRegion[0].SmallestRectangle1(out int row1f, out int column1f, out int row2f, out int column2f);
                hRegion[count - 1].SmallestRectangle1(out int row1l, out int column1l, out int row2l, out int column2l);
                numericUpDownCount.Value = count;
                numericUpDownRowFirst.Value = (row1f + row2f) / 2;
                numericUpDownColumnFirst.Value = (column1f + column2f) / 2;
                numericUpDownRowLast.Value = (row1l + row2l) / 2;
                numericUpDownColumnLast.Value = (column1l + column2l) / 2;

                double RowFirst = (double)numericUpDownRowFirst.Value;
                double ColumnFirst = (double)numericUpDownColumnFirst.Value;
                double RowLast = (double)numericUpDownRowLast.Value;
                double ColumnLast = (double)numericUpDownColumnLast.Value;
                int halfWidth = (int)numericUpDownHalfWidth.Value;
                int halfHeight = (int)numericUpDownHalfHeight.Value;
                HRegion[] rectangle = _param.vision.ExtractRectangle(RowFirst, ColumnFirst, RowLast, ColumnLast, count, halfWidth, halfHeight);
                PointF[] basePoints = _param.vision.ExtractPoints(RowFirst, ColumnFirst, RowLast, ColumnLast, count);
                _param.HalconWindow.SetDraw("margin");
                for (int i = 0; i < rectangle.Length; i++)
                {
                    DispObj(rectangle[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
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

        public override void Run()
        {
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                numericUpDownHalfHeight.Value = _param.vision.sets[_param.NowCarName].gSet.halfHeight;
            }
            _param.HalconWindow.ClearWindow();
            if (_param.vision._imageAdjust == null)
            {
                return;
            }
            int count = (int)numericUpDownCount.Value;
            double RowFirst = (double)numericUpDownRowFirst.Value;
            double ColumnFirst = (double)numericUpDownColumnFirst.Value;
            double RowLast = (double)numericUpDownRowLast.Value;
            double ColumnLast = (double)numericUpDownColumnLast.Value;
            int halfWidth = (int)numericUpDownHalfWidth.Value;
            int halfHeight = (int)numericUpDownHalfHeight.Value;

            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                if (_param.vision.sets[_param.NowCarName].gSet.bFindLocation && _param.vision.sets[_param.NowCarName].charModels.ContainsKey(_param.vision.sets[_param.NowCarName].gSet.FindString))
                {
                    double[] doubles = _param.vision.FindLocation(_param.vision._imageAdjust, _param.vision.sets[_param.NowCarName].Models[_param.vision.sets[_param.NowCarName].gSet.FindString]);
                    if (doubles != null && doubles.Length == 4)
                    {
                        RowFirst = doubles[0];
                        ColumnFirst = doubles[1];
                        RowLast = doubles[2];
                        ColumnLast = doubles[3];
                    }
                }
            }

            HRegion[] rectangle = _param.vision.ExtractRectangle(RowFirst, ColumnFirst, RowLast, ColumnLast, count, halfWidth, halfHeight);
            PointF[] basePoints = _param.vision.ExtractPoints(RowFirst, ColumnFirst, RowLast, ColumnLast, count);
            _param.HalconWindow.SetColored(12);
            _param.HalconWindow.SetDraw("margin");
            for (int i = 0; i < rectangle.Length; i++)
            {
                DispObj(rectangle[i]);
            }

            double closing = (double)numericUpDownClosing.Value;
            double 填充面积 = (double)numericUpDown填充面积.Value; 
            double 剔除面积 = (double)numericUpDown剔除面积.Value;
            HRegion[] hRegion;
            if (radioButton固定阈值.Checked)
            {
                int min = (int)numericUpDownMin.Value;
                int max = (int)numericUpDownMax.Value;
                hRegion = _param.vision.ImageExtract(_param.vision._imageAdjust, rectangle, min, max, closing, 填充面积, 剔除面积);
            }
            else
            {
                int 均值大小 = (int)numericUpDown均值大小.Value;
                double 差异阈值 = (double)numericUpDown差异阈值.Value;
                hRegion = _param.vision.ImageExtractDyn(_param.vision._imageAdjust, rectangle, 均值大小, 差异阈值, closing, 填充面积, 剔除面积);
            }
            _param.HalconWindow.SetDraw("fill");
            for (int i = 0; i < hRegion.Length; i++)
            {
                DispObj(hRegion[i]);
            }
        }
    }
}
