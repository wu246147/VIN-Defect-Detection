using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;
using System.IO;
using System.Threading.Tasks;

namespace VisionLin
{
    public partial class _3UserControlOCR : UserControlBase
    {
        public _3UserControlOCR(Param param)
        {
            _param = param;
            InitializeComponent();
            dataGridViewSet.ContextMenuStrip = new ContextMenuStrip();
            dataGridViewSet.ContextMenuStrip.Opening += (sender, e) =>
            {
                if (dataGridViewSet.SelectedCells == null || dataGridViewSet.SelectedCells.Count == 0 || dataGridViewSet.SelectedCells[0].ColumnIndex != 1)
                {
                    e.Cancel = true;
                }
            };
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                dataGridViewSet.Rows.Clear();
                foreach (var item in _param.vision.sets[_param.NowCarName].charOCRs.Values)
                {
                    int i = dataGridViewSet.Rows.Add();
                    dataGridViewSet.Rows[i].Cells[0].Value = item.Name;
                    dataGridViewSet.Rows[i].Cells[1].Value = item.OCRScore;
                }
                checkBoxEnabledConfidenceOCR.Checked = _param.vision.sets[_param.NowCarName].gSet.enabledConfidenceOCR;
                //排序
                //dataGridViewSet.Columns[0].SortMode = DataGridViewColumnSortMode.Automatic;
                dataGridViewSet.CellValueChanged += UpData;
                checkBoxEnabledConfidenceOCR.CheckedChanged += CheckBoxEnabledConfidenceOCR_CheckedChanged;

                dataGridViewSet.ContextMenuStrip.Items.Add("所有字符应用此分数").Click += (sender, e) =>
                {
                    if (dataGridViewSet.SelectedCells != null && dataGridViewSet.SelectedCells.Count > 0 && dataGridViewSet.SelectedCells[0].ColumnIndex == 1)
                    {
                        var value = dataGridViewSet.SelectedCells[0].Value;
                        for (int i = 0; i < dataGridViewSet.Rows.Count; i++)
                        {
                            dataGridViewSet.Rows[i].Cells[1].Value = value;
                        }
                        _param.isAlter = true;
                    }
                };

                if (_param.vision.sets[_param.NowCarName].gSet.OCRmodel == "traditionAlg")
                {
                    radioButton_tradition_alg.Checked = true;
            }
                else
                {
                    radioButton_AI.Checked = true;
        }
                radioButton_tradition_alg.CheckedChanged += radioButton_tradition_alg_CheckedChanged;


            }
        }

        private void CheckBoxEnabledConfidenceOCR_CheckedChanged(object sender, EventArgs e)
        {
            _param.vision.sets[_param.NowCarName].gSet.enabledConfidenceOCR = checkBoxEnabledConfidenceOCR.Checked;
            _param.isAlter = true;
        }

        void UpData(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1)
            {
                string key = (string)dataGridViewSet.Rows[e.RowIndex].Cells[0].Value;
                double OCRScore = Convert.ToDouble(dataGridViewSet.Rows[e.RowIndex].Cells[1].Value);
                _param.vision.sets[_param.NowCarName].charOCRs[key].OCRScore = OCRScore;
                _param.isAlter = true;
            }
        }

        private void checkBoxAddOCR_CheckedChanged(object sender, EventArgs e)
        {
            textBoxAddOCR.Enabled = checkBoxAddOCR.Checked;
            if (checkBoxAddOCR.Checked)
            {
                checkBoxDelete.Enabled = true;
            }
            else
            {
                checkBoxDelete.Checked = false;
                checkBoxDelete.Enabled = false;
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
        string trfTempPath = AppDomain.CurrentDomain.BaseDirectory + "temp\\train_ocr.trf";
        public override void Run()
        {
            if (_param.vision._regions == null || _param.vision._rectangles == null)
            {
                return;
            }

            if (radioButton_AI.Checked)
            {
                //图片处理
            HImage image = _param.vision._imageAdjust;
               // HImage himg8 = image
               //.ScaleImage(255.0 / 65535.0,0)   // 线性缩到 0-255
               //.ConvertImageType("byte");     // 转 unsigned 8-bit
                //HWindow window = new HWindow(0, 0, 512, 512, 0, "visible", "");
                //window.DispObj(image);
                //目标检测
                if (OcrOnnx.RunOCRInHRegion(image, _param.vision._rectangles, out string[] CharVal, out double[] Confidence, out HRegion[] hCharHRegion))
                {
                    //界面显示
                    dataGridViewResult.Rows.Add(CharVal.Length);
                    for (int i = 0; i < CharVal.Length; i++)
                    {
                        dataGridViewResult.Rows[i].HeaderCell.Value = (i + 1).ToString();
                        dataGridViewResult.Rows[i].Height = 18;
                        dataGridViewResult.Rows[i].Cells[0].Value = CharVal[i];
                        //dataGridViewResult.Rows[i].Cells[2].Value = CharVal[i];
                        if (CharVal[i] == null || CharVal[i] == "")
                        {
                            dataGridViewResult.Rows[i].Cells[1].Value = 0;
                            dataGridViewResult.Rows[i].Cells[0].Style.BackColor = Color.Red;
                        }
                        else
                        {
                            dataGridViewResult.Rows[i].Cells[1].Value = Math.Round(Confidence[i], 5);
                            if (_param.vision.sets[_param.NowCarName].charOCRs.ContainsKey(CharVal[i]) &&
                                Math.Round(Confidence[i], 3) < _param.vision.sets[_param.NowCarName].charOCRs[CharVal[i]].OCRScore)
                            {
                                dataGridViewResult.Rows[i].Cells[1].Style.BackColor = Color.Red;
                                _param.HalconWindow.SetColor("red");
                            }
                            else
                            {
                                _param.HalconWindow.SetColor("green");
                            }
                            DispObj(hCharHRegion[i]);
                            _param.HalconWindow.SetTposition((int)(hCharHRegion[i].Row.D + 100), (int)(hCharHRegion[i].Column.D + 0));
                            _param.HalconWindow.WriteString(CharVal[i]);
                        }
                    }
                }
                else
                {
                    MessageBox.Show(OcrOnnx.ErrMsg);
                }



            }
            else
            {
                HImage image = _param.vision._imageAdjust;
            HTuple OCRHandle = null;
            if (_param.vision.sets.ContainsKey(_param.NowCarName))
            {
                OCRHandle = _param.vision.sets[_param.NowCarName].OCRHandle;
            }
            if (checkBoxAddOCR.Checked)
            {
                if (checkBoxDelete.Checked)
                {
                    if (File.Exists(trfTempPath))
                    {
                        File.Delete(trfTempPath);
                    }
                    checkBoxDelete.Checked = false;
                }
                checkBoxAddOCR.Checked = false;
                char[] chars = textBoxAddOCR.Text.ToCharArray();
                for (int i = 0; i < chars.Length; i++)
                {
                    if (chars[i] != ' ')
                    {
                        HTuple hChar = new HTuple(chars[i].ToString());
                        HOperatorSet.AppendOcrTrainf(_param.vision._regions[i], image, hChar, trfTempPath);
                        bAdd = true;
                        _param.isAlter = true;
                    }
                }

                if (bAdd && File.Exists(trfTempPath))
                {
                    bAdd = false;
                    HTuple CharacterNames, CharacterCount;
                    HOperatorSet.ReadOcrTrainfNames(trfTempPath, out CharacterNames, out CharacterCount);
                    HTuple OCRHandleTemp;
                    HOperatorSet.CreateOcrClassMlp(400, 500, "constant", "default", CharacterNames, 80, "none", 10, 42, out OCRHandleTemp);
                    HTuple Error, ErrorLog;
                    HOperatorSet.TrainfOcrClassMlp(OCRHandleTemp, trfTempPath, 200, 1, 0.01, out Error, out ErrorLog);
                    if (OCRHandle != null && OCRHandle.Length > 0)
                    {
                        HOperatorSet.ClearOcrClassMlp(OCRHandle);
                    }
                    OCRHandle = OCRHandleTemp;
                    if (_param.vision.sets.ContainsKey(_param.NowCarName))
                    {
                        _param.vision.sets[_param.NowCarName].OCRHandle = OCRHandle;

                        bool needRefresh = false;//是否需要更新
                        //将显示的字符保持与OCR文件一致
                        string[] keys = _param.vision.sets[_param.NowCarName].charOCRs.Keys.ToArray();
                        foreach (var item in keys)
                        {
                            bool exists = false;
                            for (int i = 0; i < CharacterNames.Length; i++)
                            {
                                if (item == CharacterNames[i].S)
                                {
                                    exists = true;
                                    break;
                                }
                            }
                            //删除不存在字符
                            if (!exists)
                            {
                                _param.vision.sets[_param.NowCarName].charOCRs.Remove(item);
                                needRefresh = true;
                            }
                        }
                        for (int i = 0; i < CharacterNames.Length; i++)
                        {
                            //添加新字符分数
                            if (!_param.vision.sets[_param.NowCarName].charOCRs.ContainsKey(CharacterNames[i].S))
                            {
                                _param.vision.sets[_param.NowCarName].charOCRs.Add(CharacterNames[i].S, new CharOCR(CharacterNames[i].S));
                                needRefresh = true;
                            }
                        }
                        //更新字符分数显示
                        if (needRefresh)
                        {
                            dataGridViewSet.Rows.Clear();
                            foreach (var item in _param.vision.sets[_param.NowCarName].charOCRs.Values)
                            {
                                int i = dataGridViewSet.Rows.Add();
                                dataGridViewSet.Rows[i].Cells[0].Value = item.Name;
                                dataGridViewSet.Rows[i].Cells[1].Value = item.OCRScore;
                            }
                            _param.isAlter = true;
                        }
                    }
                }
                textBoxAddOCR.Clear();

            }

            //识别
            dataGridViewResult.Rows.Clear();
            if (OCRHandle != null && OCRHandle.Length > 0)
            {
                double[] Confidence;
                string[] CharVal = _param.vision.DoOcrMlps(_param.vision._regions, image, OCRHandle, _param.vision.sets[_param.NowCarName].charOCRs, _param.vision.sets[_param.NowCarName].gSet.enabledConfidenceOCR, out Confidence);
                    //结果展示
                if (CharVal.Length > 0)
                {
                    dataGridViewResult.Rows.Add(CharVal.Length);
                    for (int i = 0; i < CharVal.Length; i++)
                    {
                        dataGridViewResult.Rows[i].HeaderCell.Value = (i + 1).ToString();
                        dataGridViewResult.Rows[i].Height = 19;
                        dataGridViewResult.Rows[i].Cells[0].Value = CharVal[i];
                        if (CharVal[i] == null || CharVal[i] == "" || CharVal[i] == " ") dataGridViewResult.Rows[i].Cells[0].Style.BackColor = Color.Red;
                        dataGridViewResult.Rows[i].Cells[1].Value = Confidence[i];
                        if (_param.vision.sets[_param.NowCarName].charOCRs.ContainsKey(CharVal[i]) && Confidence[i] < _param.vision.sets[_param.NowCarName].charOCRs[CharVal[i]].OCRScore) dataGridViewResult.Rows[i].Cells[1].Style.BackColor = Color.Red;

                    }
                }
            }
            }


            dataGridViewSet.CurrentCell = null;
            dataGridViewResult.CurrentCell = null;
        }

        bool bAdd = false;
        private void buttonAddOCR_Click(object sender, EventArgs e)
        {
            try
            {
                if (_param.vision._regions == null || _param.vision._rectangles == null)
                {
                    return;
                }
                HImage image = _param.vision._imageAdjust;
                if (checkBoxAddOCR.Checked)
                {
                    if (checkBoxDelete.Checked)
                    {
                        if (File.Exists(trfTempPath))
                        {
                            File.Delete(trfTempPath);
                        }
                        checkBoxDelete.Checked = false;
                    }
                    checkBoxAddOCR.Checked = false;
                    char[] chars = textBoxAddOCR.Text.ToCharArray();

                    for (int i = 0; i < chars.Length; i++)
                    {
                        if (chars[i] != ' ')
                        {
                            HTuple hChar = new HTuple(chars[i].ToString());
                            HOperatorSet.AppendOcrTrainf(_param.vision._regions[i], image, hChar, trfTempPath);
                            bAdd = true;
                            labelTip.Text = "未训练";
                            _param.isAlter = true;
                        }
                    }
                    textBoxAddOCR.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void buttonTrainfOCR_Click(object sender, EventArgs e)
        {
            try
            {
                if (bAdd && File.Exists(trfTempPath))
                {
                    bAdd = false;
                    labelTip.Text = "训练中";

                    Task task = Task.Run(() =>
                    {
                        HTuple OCRHandle = null;
                        if (_param.vision.sets.ContainsKey(_param.NowCarName))
                        {
                            OCRHandle = _param.vision.sets[_param.NowCarName].OCRHandle;
                        }
                        HTuple CharacterNames, CharacterCount;
                        HOperatorSet.ReadOcrTrainfNames(trfTempPath, out CharacterNames, out CharacterCount);
                        HTuple OCRHandleTemp;
                        HOperatorSet.CreateOcrClassMlp(400, 500, "constant", "default", CharacterNames, 80, "none", 10, 42, out OCRHandleTemp);
                        HTuple Error, ErrorLog;
                        HOperatorSet.TrainfOcrClassMlp(OCRHandleTemp, trfTempPath, 200, 1, 0.01, out Error, out ErrorLog);
                        if (OCRHandle != null && OCRHandle.Length > 0)
                        {
                            HOperatorSet.ClearOcrClassMlp(OCRHandle);
                        }
                        OCRHandle = OCRHandleTemp;

                        Invoke(new Action(() =>
                        {
                            if (_param.vision.sets.ContainsKey(_param.NowCarName))
                            {
                                _param.vision.sets[_param.NowCarName].OCRHandle = OCRHandle;

                                bool needRefresh = false;//是否需要更新
                                                         //将显示的字符保持与OCR文件一致
                                string[] keys = _param.vision.sets[_param.NowCarName].charOCRs.Keys.ToArray();
                                foreach (var item in keys)
                                {
                                    bool exists = false;
                                    for (int i = 0; i < CharacterNames.Length; i++)
                                    {
                                        if (item == CharacterNames[i].S)
                                        {
                                            exists = true;
                                            break;
                                        }
                                    }
                                    //删除不存在字符
                                    if (!exists)
                                    {
                                        _param.vision.sets[_param.NowCarName].charOCRs.Remove(item);
                                        needRefresh = true;
                                    }
                                }
                                for (int i = 0; i < CharacterNames.Length; i++)
                                {
                                    //添加新字符分数
                                    if (!_param.vision.sets[_param.NowCarName].charOCRs.ContainsKey(CharacterNames[i].S))
                                    {
                                        _param.vision.sets[_param.NowCarName].charOCRs.Add(CharacterNames[i].S, new CharOCR(CharacterNames[i].S));
                                        needRefresh = true;
                                    }
                                }
                                //更新字符分数显示
                                if (needRefresh)
                                {
                                    dataGridViewSet.Rows.Clear();
                                    foreach (var item in _param.vision.sets[_param.NowCarName].charOCRs.Values)
                                    {
                                        int i = dataGridViewSet.Rows.Add();
                                        dataGridViewSet.Rows[i].Cells[0].Value = item.Name;
                                        dataGridViewSet.Rows[i].Cells[1].Value = item.OCRScore;
                                    }
                                    _param.isAlter = true;
                                }
                            }
                            labelTip.Text = "训练完成";
                        }));
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void radioButton_tradition_alg_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_tradition_alg.Checked)
            {
                _param.vision.sets[_param.NowCarName].gSet.OCRmodel = "traditionAlg";
                groupBox_Tradition_Alg.Enabled = true;
            }
            else
            {
                _param.vision.sets[_param.NowCarName].gSet.OCRmodel = "AI";
                groupBox_Tradition_Alg.Enabled = false;
            }
        }
    }
}
