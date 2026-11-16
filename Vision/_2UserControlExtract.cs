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
    /// <summary>
    /// 编辑当前车型的字符提取参数并预览提取结果。控件、布局及提示统一由 Designer 定义，
    /// 本类只负责参数加载、修改绑定、模式状态切换和视觉流程调用。
    /// </summary>
    /// <remarks>由模板窗口在 UI 线程创建和释放；控件不拥有外层传入的视觉对象或 HALCON 窗口。</remarks>
    public partial class _2UserControlExtract : UserControlBase
    {
        /// <summary>使用空上下文创建字符提取设置页，供 WinForms 设计器和独立界面预览加载全部控件。</summary>
        /// <remarks>仅初始化 Designer 布局，不加载车型或连接相机；实际检测应使用带 Param 参数的构造函数。</remarks>
        public _2UserControlExtract() : this(new Param())
        {
        }

        /// <summary>创建字符提取设置页，加载当前车型参数并绑定修改事件，新增参数由统一保存流程持久化。</summary>
        /// <param name="param">设置窗口共享上下文，不得为空；图像和 HALCON 窗口由外层窗口管理。</param>
        /// <remarks>必须在 UI 线程调用；本控件拥有新增输入控件和提示组件，不拥有共享视觉对象。</remarks>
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
                GeneralSet settings = _param.vision.sets[_param.NowCarName].gSet;
                comboBoxRectangleMode.SelectedIndex = settings.independentRectangles ? 1 : 0;
                numericUpDownOpening.Value = (decimal)settings.openingRadius;
                numericUpDownMaxArea.Value = (decimal)settings.independentMaxArea;
                numericUpDownExpandX.Value = settings.rectangleExpandX;
                numericUpDownExpandY.Value = settings.rectangleExpandY;
                UpdateExtractionModeControls();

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
                comboBoxRectangleMode.SelectedIndexChanged += UpData;
                numericUpDownOpening.ValueChanged += UpData;
                numericUpDownMaxArea.ValueChanged += UpData;
                numericUpDownExpandX.ValueChanged += UpData;
                numericUpDownExpandY.ValueChanged += UpData;
            }
        }

        /// <summary>根据当前框模式启用适用参数，统一模式禁用独立分割参数，独立模式禁用公共半宽半高。</summary>
        /// <remarks>保留禁用参数的数值以支持切换；首尾参考点始终可编辑，必须在 UI 线程调用。</remarks>
        private void UpdateExtractionModeControls()
        {
            bool independent = comboBoxRectangleMode.SelectedIndex == 1;
            numericUpDownOpening.Enabled = numericUpDownMaxArea.Enabled = independent;
            numericUpDownExpandX.Enabled = numericUpDownExpandY.Enabled = independent;
            numericUpDownHalfWidth.Enabled = numericUpDownHalfHeight.Enabled = !independent;

        }

        /// <summary>将界面参数写入当前车型内存配置并标记待保存，同时刷新当前框模式的控件可用状态。</summary>
        /// <param name="sender">触发修改的输入控件，允许为空，不参与参数计算。</param>
        /// <param name="e">控件变更事件参数，不参与参数计算。</param>
        /// <remarks>在 UI 线程调用；只更新内存，磁盘写入由模板窗口的保存流程负责。</remarks>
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
            GeneralSet settings = _param.vision.sets[_param.NowCarName].gSet;
            settings.independentRectangles = comboBoxRectangleMode.SelectedIndex == 1;
            settings.openingRadius = (double)numericUpDownOpening.Value;
            settings.independentMaxArea = (double)numericUpDownMaxArea.Value;
            settings.rectangleExpandX = (int)numericUpDownExpandX.Value;
            settings.rectangleExpandY = (int)numericUpDownExpandY.Value;
            UpdateExtractionModeControls();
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

        /// <summary>自动分割当前图像并学习首尾标准参考中心；独立模式保留配置数量，分割不符时显示错误。</summary>
        /// <param name="sender">自动分割按钮，允许为空。</param>
        /// <param name="e">点击事件参数，不参与计算。</param>
        /// <remarks>在 UI 线程执行并修改当前车型参考中心；普通运行不学习参考线，避免抵消真实上下字偏。</remarks>
        private void buttonDrawRectangle_Click(object sender, EventArgs e)
        {
            try
            {
                _param.HalconWindow.ClearWindow();
                if (_param.vision._imageAdjust == null)
                {
                    return;
                }

                if (_param.vision.sets[_param.NowCarName].gSet.independentRectangles)
                {
                    Run();
                    HRegion[] regions = _param.vision._regions;
                    regions[0].SmallestRectangle1(out int topFirst, out int leftFirst, out int bottomFirst, out int rightFirst);
                    regions[regions.Length - 1].SmallestRectangle1(out int topLast, out int leftLast, out int bottomLast, out int rightLast);
                    numericUpDownRowFirst.Value = (topFirst + bottomFirst) / 2m;
                    numericUpDownColumnFirst.Value = (leftFirst + rightFirst) / 2m;
                    numericUpDownRowLast.Value = (topLast + bottomLast) / 2m;
                    numericUpDownColumnLast.Value = (leftLast + rightLast) / 2m;
                    // 学习只在用户点击自动分割时发生，再运行一次以同步新的标准参考线与基准缓存。
                    Run();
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
                if (count == 0) throw new InvalidOperationException("未分割出字符，请检查阈值和闭运算半径。");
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

        /// <summary>按当前车型的统一或独立框模式预览提取结果，并更新后续 OCR、匹配所需的区域和基准缓存。</summary>
        /// <remarks>在 UI 线程执行；不会学习或改写标准参考中心。分割数量不符、参数错误及 HALCON 异常由调用方显示。</remarks>
        public override void Run()
        {
            _param.HalconWindow.ClearWindow();
            if (_param.vision._imageAdjust == null || !_param.vision.sets.ContainsKey(_param.NowCarName)) return;

            Setting set = _param.vision.sets[_param.NowCarName];
            GeneralSet settings = set.gSet;
            double rowFirst = settings.RowFirst;
            double columnFirst = settings.ColumnFirst;
            double rowLast = settings.RowLast;
            double columnLast = settings.ColumnLast;
            if (settings.bFindLocation && !string.IsNullOrEmpty(settings.FindString) && set.Models.ContainsKey(settings.FindString))
            {
                double[] location = _param.vision.FindLocation(_param.vision._imageAdjust, set.Models[settings.FindString]);
                if (location != null && location.Length == 4)
                {
                    rowFirst = location[0];
                    columnFirst = location[1];
                    rowLast = location[2];
                    columnLast = location[3];
                }
            }

            HRegion[] regions = _param.vision.ExtractConfiguredCharacters(_param.vision._imageAdjust, settings,
                rowFirst, columnFirst, rowLast, columnLast, out HRegion[] rectangles, out PointF[] basePoints);
            DispObj(_param.vision._imageAdjust);
            _param.HalconWindow.SetColored(12);
            _param.HalconWindow.SetDraw("margin");
            foreach (HRegion rectangle in rectangles) DispObj(rectangle);
            _param.HalconWindow.SetDraw("fill");
            foreach (HRegion region in regions) DispObj(region);
        }
    }
}
