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
    public partial class _4UserControlMatching : UserControlBase
    {
        /// <summary>初始化模板匹配设置页，加载字符模型、匹配公差、两组高度阈值和起始符独立角度，并根据框模式初始化左右字偏输入。</summary>
        /// <param name="param">非空的模板窗口共享上下文，提供视觉流程、当前车型和待保存标记，视觉缓存和模型由外层窗口管理。</param>
        /// <remarks>在界面线程创建并使用。控件修改会更新当前车型配置并标记待保存，构造时不写磁盘。</remarks>
        public _4UserControlMatching(Param param)
        {
            _param = param;
            InitializeComponent();
            dataGridViewSet.ContextMenuStrip = new ContextMenuStrip();
            dataGridViewSet.ContextMenuStrip.Opening += (sender, e) =>
            {
                if (dataGridViewSet.SelectedCells == null || dataGridViewSet.SelectedCells.Count == 0 || dataGridViewSet.SelectedCells[0].ColumnIndex != 0)
                {
                    e.Cancel = true;
                }
            };

            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                numericUpDown_scaleMin.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.scaleMin;
                numericUpDown_scaleMax.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.scaleMax;
                numericUpDown_xScale.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.xScale;
                numericUpDown_yScale.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.yScale;
                numericUpDown_xDeviation.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.xDeviation;
                numericUpDown_yDeviation.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.yDeviation;
                numericUpDown_yDeviation.Enabled = !_param.vision.sets[_param.NowCarName].gSet.independentRectangles;
                numericUpDown_angleDeviation.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.angleDeviation;
                checkBox_startAngleDeviation.Checked = _param.vision.sets[_param.NowCarName].gSet.enabledStartAngleDeviation;
                numericUpDown_startAngleDeviation.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.startAngleDeviation;
                numericUpDown_startAngleDeviation.Enabled = checkBox_startAngleDeviation.Checked;
                numericUpDown_xAllDeviation.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.xAllDeviation;
                numericUpDown_yAllDeviation.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.yAllDeviation;
                numericUpDown_angleAllDeviation.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.angleAllDeviation;
                numericUpDown_LengthMin.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.lengthMin;
                numericUpDown_LengthMax.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.lengthMax;
                numericUpDown_intervalYMin.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.intervalYMin;
                numericUpDown_intervalYMax.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.intervalYMax;
                numericUpDown_characterHeightMin.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.characterHeightMin;
                numericUpDown_characterHeightMax.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.characterHeightMax;
                numericUpDown_endCharacterHeightMin.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.endCharacterHeightMin;
                numericUpDown_endCharacterHeightMax.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.endCharacterHeightMax;
                numericUpDown_intervalX.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.intervalX;
                numericUpDown_levelness.Value = (decimal)_param.vision.sets[_param.NowCarName].gSet.levelness;
                checkBox_binaryzation.Checked = _param.vision.sets[_param.NowCarName].gSet.binaryzation;
                dataGridViewSet.Rows.Clear();
                foreach (var item in _param.vision.sets[_param.NowCarName].charModels.Values)
                {
                    int i = dataGridViewSet.Rows.Add();
                    dataGridViewSet.Rows[i].Cells[0].Value = item.Name;
                    dataGridViewSet.Rows[i].Cells[1].Value = item.ModelScore;
                    dataGridViewSet.Rows[i].Cells[2].Value = item.Xoffset * _param.vision.sets[_param.NowCarName].gSet.xScale;
                    dataGridViewSet.Rows[i].Cells[3].Value = item.Yoffset * _param.vision.sets[_param.NowCarName].gSet.yScale;
                }
                numericUpDown_scaleMin.ValueChanged += UpData;
                numericUpDown_scaleMax.ValueChanged += UpData;
                numericUpDown_xScale.ValueChanged += UpData;
                numericUpDown_yScale.ValueChanged += UpData;
                numericUpDown_xDeviation.ValueChanged += UpData;
                numericUpDown_yDeviation.ValueChanged += UpData;
                numericUpDown_angleDeviation.ValueChanged += UpData;
                checkBox_startAngleDeviation.CheckedChanged += UpData;
                numericUpDown_startAngleDeviation.ValueChanged += UpData;
                numericUpDown_xAllDeviation.ValueChanged += UpData;
                numericUpDown_yAllDeviation.ValueChanged += UpData;
                numericUpDown_angleAllDeviation.ValueChanged += UpData;
                numericUpDown_LengthMin.ValueChanged += UpData;
                numericUpDown_LengthMax.ValueChanged += UpData;
                numericUpDown_intervalYMin.ValueChanged += UpData;
                numericUpDown_intervalYMax.ValueChanged += UpData;
                numericUpDown_characterHeightMin.ValueChanged += UpData;
                numericUpDown_characterHeightMax.ValueChanged += UpData;
                numericUpDown_endCharacterHeightMin.ValueChanged += UpData;
                numericUpDown_endCharacterHeightMax.ValueChanged += UpData;
                numericUpDown_intervalX.ValueChanged += UpData;
                numericUpDown_levelness.ValueChanged += UpData;
                checkBox_binaryzation.CheckedChanged += UpData;
                dataGridViewSet.CellValueChanged += UpData;

                dataGridViewSet.ContextMenuStrip.Items.Add("删除选中字符").Click += (sender, e) =>
                {
                    if (dataGridViewSet.SelectedCells != null)
                    {
                        int rowIndex = dataGridViewSet.SelectedCells[0].RowIndex;
                        string key = (string)dataGridViewSet.Rows[rowIndex].Cells[0].Value;
                        dataGridViewSet.Rows.RemoveAt(rowIndex);
                        _param.vision.sets[_param.NowCarName].charModels.Remove(key);
                        _param.vision.sets[_param.NowCarName].Models.Remove(key);

                        _param.isAlter = true;
                    }
                };
            }
        }

        /// <summary>读取匹配页的全部编辑值，将匹配公差、字符高度和起始符独立角度同步到当前车型，按勾选状态切换角度输入，并标记待保存。</summary>
        /// <param name="sender">引发编辑事件的设置控件。</param>
        /// <param name="e">数值或勾选状态变更的事件参数，本方法无需使用其内容。</param>
        /// <remarks>在界面线程、车型设置加载完成后调用，只修改内存设置，后续由模板窗口负责保存。</remarks>
        void UpData(object sender, EventArgs e)
        {
            _param.isAlter = true;
            _param.vision.sets[_param.NowCarName].gSet.scaleMin = (double)numericUpDown_scaleMin.Value;
            _param.vision.sets[_param.NowCarName].gSet.scaleMax = (double)numericUpDown_scaleMax.Value;
            _param.vision.sets[_param.NowCarName].gSet.xScale = (double)numericUpDown_xScale.Value;
            _param.vision.sets[_param.NowCarName].gSet.yScale = (double)numericUpDown_yScale.Value;
            _param.vision.sets[_param.NowCarName].gSet.xDeviation = (double)numericUpDown_xDeviation.Value;
            _param.vision.sets[_param.NowCarName].gSet.yDeviation = (double)numericUpDown_yDeviation.Value;
            _param.vision.sets[_param.NowCarName].gSet.angleDeviation = (double)numericUpDown_angleDeviation.Value;
            _param.vision.sets[_param.NowCarName].gSet.enabledStartAngleDeviation = checkBox_startAngleDeviation.Checked;
            _param.vision.sets[_param.NowCarName].gSet.startAngleDeviation = (double)numericUpDown_startAngleDeviation.Value;
            numericUpDown_startAngleDeviation.Enabled = checkBox_startAngleDeviation.Checked;
            _param.vision.sets[_param.NowCarName].gSet.xAllDeviation = (double)numericUpDown_xAllDeviation.Value;
            _param.vision.sets[_param.NowCarName].gSet.yAllDeviation = (double)numericUpDown_yAllDeviation.Value;
            _param.vision.sets[_param.NowCarName].gSet.angleAllDeviation = (double)numericUpDown_angleAllDeviation.Value;
            _param.vision.sets[_param.NowCarName].gSet.lengthMin = (double)numericUpDown_LengthMin.Value;
            _param.vision.sets[_param.NowCarName].gSet.lengthMax = (double)numericUpDown_LengthMax.Value;
            _param.vision.sets[_param.NowCarName].gSet.intervalYMin = (double)numericUpDown_intervalYMin.Value;
            _param.vision.sets[_param.NowCarName].gSet.intervalYMax = (double)numericUpDown_intervalYMax.Value;
            _param.vision.sets[_param.NowCarName].gSet.characterHeightMin = (double)numericUpDown_characterHeightMin.Value;
            _param.vision.sets[_param.NowCarName].gSet.characterHeightMax = (double)numericUpDown_characterHeightMax.Value;
            _param.vision.sets[_param.NowCarName].gSet.endCharacterHeightMin = (double)numericUpDown_endCharacterHeightMin.Value;
            _param.vision.sets[_param.NowCarName].gSet.endCharacterHeightMax = (double)numericUpDown_endCharacterHeightMax.Value;
            _param.vision.sets[_param.NowCarName].gSet.intervalX = (double)numericUpDown_intervalX.Value;
            _param.vision.sets[_param.NowCarName].gSet.levelness = (double)numericUpDown_levelness.Value;
            _param.vision.sets[_param.NowCarName].gSet.binaryzation = checkBox_binaryzation.Checked;
        }

        private void UpData(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != 0)
            {
                string key = (string)dataGridViewSet.Rows[e.RowIndex].Cells[0].Value;
                double Value = Convert.ToDouble(dataGridViewSet.Rows[e.RowIndex].Cells[e.ColumnIndex].Value);
                switch (e.ColumnIndex)
                {
                    case 1:
                        _param.vision.sets[_param.NowCarName].charModels[key].ModelScore = Value;
                        break;
                    case 2:
                        _param.vision.sets[_param.NowCarName].charModels[key].Xoffset = Value / _param.vision.sets[_param.NowCarName].gSet.xScale;
                        break;
                    case 3:
                        _param.vision.sets[_param.NowCarName].charModels[key].Yoffset = Value / _param.vision.sets[_param.NowCarName].gSet.yScale;
                        break;
                    default:
                        break;
                }
                _param.isAlter = true;
            }
        }

        private void checkBoxAddModel_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBoxAddModel.Checked)
                {
                    string ocr = "";
                    for (int i = 0; i < _param.vision._ocrResults.Length; i++)
                    {
                        ocr += _param.vision._ocrResults[i];
                    }
                    textBoxAddModel.Text = ocr;
                    textBoxAddModel.Enabled = true;
                    textBoxLook.Text = ocr;
                    checkBoxAddModelOther.Enabled = true;
                }
                else
                {
                    textBoxAddModel.Clear();
                    textBoxAddModel.Enabled = false;
                    textBoxLook.Clear();
                    checkBoxAddModelOther.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void buttonShowXld_Click(object sender, EventArgs e)
        {
            try
            {
                if (_param.vision._regions == null)
                {
                    return;
                }

                _param.HalconWindow.ClearWindow();
                DispObj(_param.vision._imageAdjust);
                for (int i = 0; i < _param.vision._regions.Length; i++)
                {
                    HXLDCont xld = _param.vision._regions[i].GenContourRegionXld("border_holes");
                    int numRegrPionts = (int)numericUpDown1.Value;
                    if (numRegrPionts >= 3)
                    {
                        numRegrPionts = numRegrPionts + numRegrPionts % 2 - 1;
                        HXLDCont xldTemp = xld.SmoothContoursXld(numRegrPionts);
                        xld.Dispose();
                        xld = xldTemp;
                    }
                    _param.HalconWindow.SetColored(12);
                    DispObj(xld);
                    xld.Dispose();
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

        /// <summary>
        /// 使用当前字符区域创建或匹配字符模板，显示字偏、间距、高度及整体测量结果，并按当前位置的角度公差标红。
        /// 字符高度由提取区域的外接矩形计算，首尾使用起止阈值。
        /// 独立框模式将左右字偏显示为“未检测”，禁用左右公差输入。
        /// </summary>
        /// <remarks>须在界面线程调用，可能更新当前车型模型和视觉实例匹配缓存，模型和 HALCON 错误向调用方传播。</remarks>
        public override void Run()
        {
            if (_param.vision._regions == null)
            {
                return;
            }
            //DispObj(_param.vision._region);

            double scaleMin = (double)numericUpDown_scaleMin.Value;
            double scaleMax = (double)numericUpDown_scaleMax.Value;
            var set = _param.vision.sets[_param.NowCarName];
            numericUpDown_yDeviation.Enabled = !set.gSet.independentRectangles;
            if (checkBoxAddModel.Checked)
            {
                int numRegrPionts = (int)numericUpDown1.Value;
                _param.HalconWindow.ClearWindow();
                _param.HalconWindow.SetColored(12);
                string chars = textBoxAddModel.Text;
                for (int i = 0; i < chars.Count(); i++)
                {
                    if (chars[i] != ' ')
                    {
                        string key = chars[i].ToString();
                        HXLDCont xld = _param.vision._regions[i].GenContourRegionXld("border_holes");
                        if (numRegrPionts >= 3)
                        {
                            numRegrPionts = numRegrPionts + numRegrPionts % 2 - 1;
                            HXLDCont xldTemp = xld.SmoothContoursXld(numRegrPionts);
                            xld.Dispose();
                            xld = xldTemp;
                        }
                        DispObj(xld);

                        // 用回图片进行模板创建，这样可以添加极性
                        HImage image = _param.vision._imageAdjust.ReduceDomain(_param.vision._rectangles[i]);

                        //HTuple img_type = _param.vision._imageAdjust.GetImageType();


                        //HRegion region =  xld.GenRegionContourXld("filled");

                        //HRegion region_u = region.Union1();

                        //region_u.SmallestRectangle1(out HTuple row1, out HTuple column1, out HTuple row2, out HTuple column2);

                        //HRegion region_rect = new HRegion();
                        //region_rect.GenRectangle1(row1, column1, row2, column2);

                        //HImage hImage = image.ReduceDomain(region_rect);
                        //_param.vision._imageAdjust.GetImageSize(out HTuple imgW, out HTuple imgH);
                       //HImage hImage =  _param.vision._regions[i].RegionToBin(255, 0, imgW, imgH);



                        //_param.vision._imageAdjust.WriteImage("tiff", 0, "_imageAdjust");
                        //image.WriteImage("tiff", 0, "image");
                        //hImage.WriteImage("tiff", 0, "hImage");

                        //HShapeModel model = xld.CreateShapeModelXld("auto", -0.5, 1, "auto", "auto", "ignore_local_polarity", 5);
                        //HShapeModel model = xld.CreateScaledShapeModelXld("auto", -0.5, 1, "auto", scaleMin, scaleMax, "auto", "auto", "ignore_local_polarity", 5);

                        //HShapeModel model = xld.CreateScaledShapeModelXld("auto", -0.5, 1, 0.002, scaleMin, scaleMax, 0.005, "auto", "ignore_local_polarity", 5);
                        HShapeModel model = xld.CreateScaledShapeModelXld(5, -0.3, 0.6, 0.002, scaleMin, scaleMax, 0.005, "auto", "ignore_local_polarity", 5);


                        //HShapeModel model = hImage.CreateScaledShapeModel("auto", -0.5, 1, 0.002, scaleMin, scaleMax, "auto", "auto", "use_polarity", "auto", 5);


                        //HXLDCont xld = model.GetShapeModelContours(1);
                        //DispObj(xld);

                        //double angleStart, angleExtent, angleStep, scaleMin2, scaleMax2, scaleStep;
                        //string metric;
                        //int minContrast;
                        //model.GetShapeModelParams(out angleStart,
                        //    out angleExtent,
                        //    out angleStep,  
                        //    out scaleMin2,
                        //    out scaleMax2,
                        //    out scaleStep,
                        //    out metric,
                        //    out minContrast);


                        HTuple row, column, angle, score;
                        //model.FindShapeModel(image, -0.2, 0.4, 0.7, 1, 0.9, "least_squares_high", 0, 0.9, out row, out column, out angle, out score);
                        model.FindScaledShapeModel(image, -0.2, 0.4, scaleMin, scaleMax, 0.7, 1, 0.9, "least_squares_high", 0, 0.9, out row, out column, out angle, out HTuple scaled, out score);
                        //model.FindScaledShapeModel(hImage, -0.2, 0.4, scaleMin, scaleMax, 0.7, 1, 0.9, "least_squares_high", 0, 0.9, out row, out column, out angle, out HTuple scaled, out score);


                        xld.Dispose();
                        image.Dispose();

                        if (score.Length != 0 /*&& score.D > 0.8*/)
                        {
                            if (checkBoxAddModelOther.Checked)
                            {
                                if (!set.ModelOthers.ContainsKey(key))
                                {
                                    set.ModelOthers.Add(key, new Dictionary<string, HShapeModel>());
                                }
                                string fileName = $"{_param.vision.ImageName}_{i}";
                                if (set.ModelOthers[key].ContainsKey(fileName))
                                {
                                    set.ModelOthers[key][fileName]?.Dispose();
                                    set.ModelOthers[key][fileName] = model;
                                }
                                else
                                {
                                    set.ModelOthers[key].Add(fileName, model);
                                }
                            }
                            else
                            {
                                //double x0 = (_param.vision._rectangles[i].Row.D - row.D);
                                //double y0 = (_param.vision._rectangles[i].Column.D - column.D);
                                double x0 = 0;
                                double y0 = 0;
                                if (!set.charModels.ContainsKey(key))
                                {
                                    set.charModels.Add(key, new CharModel(key, 0.8, x0, y0));
                                }
                                else
                                {
                                    set.charModels[key].Xoffset = x0;
                                    set.charModels[key].Yoffset = y0;
                                }
                                if (set.Models.ContainsKey(key))
                                {
                                    if (set.Models[key] != null)
                                    {
                                        set.Models[key].Dispose();
                                    }
                                    set.Models[key] = model;
                                }
                                else
                                {
                                    set.Models.Add(key, model);
                                }
                            }

                            _param.isAlter = true;
                        }
                    }
                }

                //bool needRefresh = false;//是否需要更新
                ////将显示的字符保持与Model文件一致
                //foreach (var item in set.charModels.Keys)
                //{
                //    //删除不存在字符
                //    if (!set.Models.ContainsKey(item))
                //    {
                //        set.charModels.Remove(item);
                //        needRefresh = true;
                //    }
                //}
                //foreach (var item in set.Models.Keys)
                //{
                //    //添加新字符分数
                //    if (!set.charModels.ContainsKey(item))
                //    {
                //        set.charModels.Add(item, new CharModel(item));
                //        needRefresh = true;
                //    }
                //}
                //更新字符分数显示
                //if (needRefresh)
                {
                    dataGridViewSet.Rows.Clear();
                    foreach (var item in set.charModels.Values)
                    {
                        int i = dataGridViewSet.Rows.Add();
                        dataGridViewSet.Rows[i].Cells[0].Value = item.Name;
                        dataGridViewSet.Rows[i].Cells[1].Value = item.ModelScore;
                        dataGridViewSet.Rows[i].Cells[2].Value = (item.Xoffset * set.gSet.xScale).ToString("0.00");
                        dataGridViewSet.Rows[i].Cells[3].Value = (item.Yoffset * set.gSet.yScale).ToString("0.00");
                    }
                    _param.isAlter = true;
                }
                checkBoxAddModel.Checked = false;
                checkBoxAddModelOther.Checked = false;
            }

            if (_param.vision._ocrResults == null)
            {
                return;
            }
            //识别
            HImage widthImage = _param.vision.GetWidthImage(_param.vision._imageAdjust, _param.vision._regions);
            double[] rows, columns, angles, scaleds, scores;
            double[] x, y, intervalX, intervalY;
            double levelness;
            string[] modelResults;

            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Start();
            if (set.gSet.binaryzation)
            {
                //modelResults = _param.vision.DoModelMatchings(widthImage, _param.vision._rectangles, _param.vision._ocrResults, set.Models,
                //     set.charModels, _param.vision._basePoints, out rows, out columns, out angles, out scores, out x, out y, out interval);
                modelResults = _param.vision.DoModelMatchings(widthImage, _param.vision._rectangles, _param.vision._ocrResults, set.Models, set.ModelOthers, set.charModels,
                       _param.vision._basePoints, scaleMin, scaleMax, out rows, out columns, out angles, out scaleds, out scores, out x, out y, out intervalX, out intervalY, out levelness);

                DispObj(widthImage);
            }
            else
            {
                //modelResults = _param.vision.DoModelMatchings(_param.vision._imageAdjust, _param.vision._rectangles, _param.vision._ocrResults, set.Models,
                //     set.charModels, _param.vision._basePoints, out rows, out columns, out angles, out scores, out x, out y, out interval);
                modelResults = _param.vision.DoModelMatchings(_param.vision._imageAdjust, _param.vision._rectangles, _param.vision._ocrResults, set.Models, set.ModelOthers, set.charModels,
                       _param.vision._basePoints, scaleMin, scaleMax, out rows, out columns, out angles, out scaleds, out scores, out x, out y, out intervalX, out intervalY, out levelness);
                DispObj(_param.vision._imageAdjust);
            }

            sw.Stop();
            Console.WriteLine("match use time:" + sw.ElapsedMilliseconds.ToString() + " ms");

            //显示轮廓
            _param.HalconWindow.SetColored(12);
            for (int i = 0; i < modelResults.Length; i++)
            {
                if (modelResults[i] != null && scores[i] > 0)
                {
                    if (set.Models.ContainsKey(modelResults[i]))
                    {
                        HXLDCont xld = set.Models[modelResults[i]].GetShapeModelContours(1);
                        HTuple homMat2D;
                        HOperatorSet.VectorAngleToRigid(0, 0, 0, rows[i], columns[i], angles[i], out homMat2D);
                        HOperatorSet.HomMat2dScale(homMat2D, scaleds[i], scaleds[i], rows[i], columns[i], out HTuple homMat2DScale);
                        HHomMat2D hHomMat2D = new HHomMat2D(homMat2DScale);
                        HXLDCont xldAff = xld.AffineTransContourXld(hHomMat2D);
                        xld.Dispose();
                        DispObj(xldAff);
                        xldAff.Dispose();
                    }
                }
            }
            //计算整体偏移
            double[] oldXY, newXY;
            if (_param.vision.自动直线坐标 != null && _param.vision.自动直线坐标.Length == 4)
            {
                oldXY = new double[] { set.gSet.Row1, set.gSet.Column1, set.gSet.Row2, set.gSet.Column2 };//模板直线坐标
                newXY = new double[] { _param.vision.自动直线坐标[0], _param.vision.自动直线坐标[1], _param.vision.自动直线坐标[2], _param.vision.自动直线坐标[3] };//自动定位直线坐标
            }
            else
            {
                oldXY = new double[] { set.gSet.RowFirst, set.gSet.ColumnFirst, set.gSet.RowLast, set.gSet.ColumnLast };//模板矩形坐标
                newXY = new double[] { _param.vision._rows[0], _param.vision._columns[0], _param.vision._rows[_param.vision._rows.Length - 1], _param.vision._columns[_param.vision._columns.Length - 1] };//首尾字符坐标
            }
            double[] allOffset = _param.vision.GetOffset(oldXY, newXY);

            //计算总长
            int lengthAll = _param.vision.GetLengthAll(_param.vision._regions);
            double[] characterHeights = _param.vision.GetCharacterHeights(_param.vision._regions, set.gSet.xScale);

            //显示数据
            dataGridViewResult.Rows.Clear();
            for (int i = 0; i < modelResults.Length; i++)
            {
                int j = dataGridViewResult.Rows.Add();

                dataGridViewResult.Rows[j].HeaderCell.Value = (i + 1).ToString();
                //字符内容
                dataGridViewResult.Rows[j].Cells[0].Value = modelResults[i];
                if (modelResults[i] == null || modelResults[i] == "") dataGridViewResult.Rows[j].Cells[0].Style.BackColor = Color.Red;
                //分数
                dataGridViewResult.Rows[j].Cells[1].Value = scores[i].ToString("0.000");
                if (modelResults[i] != null && set.charModels.ContainsKey(modelResults[i])
                    && scores[i] < set.charModels[modelResults[i]].ModelScore) dataGridViewResult.Rows[j].Cells[1].Style.BackColor = Color.Red;
                //偏移上下
                dataGridViewResult.Rows[j].Cells[2].Value = Math.Round(x[i] * set.gSet.xScale, 2);
                if (Math.Abs(Math.Round(x[i] * set.gSet.xScale, 2)) > set.gSet.xDeviation) dataGridViewResult.Rows[j].Cells[2].Style.BackColor = Color.Red;
                //偏移左右
                dataGridViewResult.Rows[j].Cells[3].Value = set.gSet.independentRectangles
                    ? (object)"未检测" : Math.Round(y[i] * set.gSet.yScale, 2);
                if (!set.gSet.independentRectangles && Math.Abs(Math.Round(y[i] * set.gSet.yScale, 2)) > set.gSet.yDeviation) dataGridViewResult.Rows[j].Cells[3].Style.BackColor = Color.Red;
                //旋转
                double angleDegrees = Math.Round(angles[i] * 180 / Math.PI, 2);
                dataGridViewResult.Rows[j].Cells[4].Value = angleDegrees;
                if (Math.Abs(angleDegrees) > set.gSet.GetCharacterAngleDeviation(i)) dataGridViewResult.Rows[j].Cells[4].Style.BackColor = Color.Red;
                //间隔
                if (i >= 1)
                {
                    dataGridViewResult.Rows[j].Cells[5].Value = Math.Round(intervalX[i - 1] * set.gSet.xScale, 2);
                    if (Math.Abs(Math.Round(intervalX[i - 1] * set.gSet.xScale, 2)) > set.gSet.intervalX) dataGridViewResult.Rows[j].Cells[5].Style.BackColor = Color.Red;

                    dataGridViewResult.Rows[j].Cells[6].Value = Math.Round(intervalY[i - 1] * set.gSet.yScale, 2);
                    if (Math.Round(intervalY[i - 1] * set.gSet.yScale, 2) < set.gSet.intervalYMin
                        || Math.Round(intervalY[i - 1] * set.gSet.yScale, 2) > set.gSet.intervalYMax) dataGridViewResult.Rows[j].Cells[6].Style.BackColor = Color.Red;
                }

                double height = characterHeights[i];
                DataGridViewCell heightCell = dataGridViewResult.Rows[j].Cells[ColumnCharacterHeight.Index];
                heightCell.Value = double.IsNaN(height) ? "未提取" : height.ToString("0.00");
                heightCell.ToolTipText = i == 0 || i == modelResults.Length - 1
                    ? $"起止字符高度范围 {set.gSet.endCharacterHeightMin:0.00}～{set.gSet.endCharacterHeightMax:0.00} mm"
                    : $"单个字符高度范围 {set.gSet.characterHeightMin:0.00}～{set.gSet.characterHeightMax:0.00} mm";
                if (!set.gSet.IsCharacterHeightInRange(height, i, modelResults.Length))
                    heightCell.Style.BackColor = Color.Red;
            }
            //整体上下
            label_xAll.Text = Math.Round(allOffset[0] * set.gSet.xScale, 2).ToString();
            label_xAll.BackColor = (Math.Abs(Math.Round(allOffset[0] * set.gSet.xScale, 2)) > set.gSet.xAllDeviation) ? Color.Red : Color.Transparent;
            //整体左右
            label_yAll.Text = Math.Round(allOffset[1] * set.gSet.yScale, 2).ToString();
            label_yAll.BackColor = (Math.Abs(Math.Round(allOffset[1] * set.gSet.yScale, 2)) > set.gSet.yAllDeviation) ? Color.Red : Color.Transparent;
            //整体旋转
            label_angleAll.Text = Math.Round(allOffset[2] * 180 / Math.PI, 2).ToString();
            label_angleAll.BackColor = (Math.Abs(Math.Round(allOffset[2] * 180 / Math.PI, 2)) > set.gSet.angleAllDeviation) ? Color.Red : Color.Transparent;
            //整体长度
            label_lengthAll.Text = Math.Round(lengthAll * set.gSet.yScale, 2).ToString();
            label_lengthAll.BackColor = (Math.Round(lengthAll * set.gSet.yScale, 2) < set.gSet.lengthMin
                        || Math.Round(lengthAll * set.gSet.yScale, 2) > set.gSet.lengthMax) ? Color.Red : Color.Transparent;
            //整体水平度
            label_levelness.Text = Math.Round(levelness * set.gSet.xScale, 2).ToString();
            label_levelness.BackColor = (Math.Abs(Math.Round(levelness * set.gSet.xScale, 2)) > set.gSet.levelness) ? Color.Red : Color.Transparent;

            dataGridViewSet.CurrentCell = null;
            dataGridViewResult.CurrentCell = null;
        }
    }
}
