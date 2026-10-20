//#define 预存dataTableShow

using Spire.Xls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sql
{
    public partial class DataForm : Form
    {
        SqlParam sqlParam = new SqlParam();
        wSql sql = null;
        bool _isAlter = false;
        bool bEnabledWidthCheck;
        bool bEnabledDepthsCheck;
        List<DataGridViewTextBoxColumn> dataGridViewTextBoxColumnList = new List<DataGridViewTextBoxColumn>();

        public DataForm(bool bEnabledWidthCheck = true, bool bEnabledDepthsCheck = true)
        {
            this.bEnabledWidthCheck = bEnabledWidthCheck;
            this.bEnabledDepthsCheck = bEnabledDepthsCheck;
            InitializeComponent();
            CreateDataGridViewTextBox();
            ClearResult();
#if 预存dataTableShow
            string[] columnNames = new string[] { "序号", "时间", "连番", "车架号", "车种", "整体结果" };
            for (int i = 0; i < columnNames.Length; i++)
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.HeaderText = columnNames[i];
                column.Name = columnNames[i];
                column.ReadOnly = true;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                column.DataPropertyName = columnNames[i];
                //column.Width = 45;
                dataGridViewTextBoxColumnList.Add(column);
            }
            this.dataGridViewList.Columns.AddRange(dataGridViewTextBoxColumnList.ToArray());
            dataGridViewList.AutoGenerateColumns = false;
#endif
            var now = DateTime.Now;
            textBoxTimingMax.Text = now.ToString("yyyy-MM-dd HH:mm:ss");
            textBoxTimingMin.Text = now.AddHours(-1).ToString("yyyy-MM-dd HH:mm:ss");
            sqlParam.Load();
            textBox_server.Text = sqlParam.server;
            textBox_user_id.Text = sqlParam.user_id;
            textBox_password.Text = sqlParam.password;
            textBox_database.Text = sqlParam.database;
            textBox_server.TextChanged += Updata;
            textBox_user_id.TextChanged += Updata;
            textBox_password.TextChanged += Updata;
            textBox_database.TextChanged += Updata;

            buttonOpen.TextChanged += ButtonOpen_TextChanged;
        }

        private void ButtonOpen_TextChanged(object sender, EventArgs e)
        {
            if (buttonOpen.Text == "连接")
            {
                textBox_server.Enabled = true;
                textBox_user_id.Enabled = true;
                textBox_password.Enabled = true;
                textBox_database.Enabled = true;
            }
            else
            {
                textBox_server.Enabled = false;
                textBox_user_id.Enabled = false;
                textBox_password.Enabled = false;
                textBox_database.Enabled = false;
            }
        }

        private void Updata(object sender, EventArgs e)
        {
            _isAlter = true;
            sqlParam.server = textBox_server.Text;
            sqlParam.user_id = textBox_user_id.Text;
            sqlParam.password = textBox_password.Text;
            sqlParam.database = textBox_database.Text;
        }
        private void CreateDataGridViewTextBox()
        {
            float sizeFont = 9;
            for (int i = 1; i <= 19; i++)
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.HeaderText = i.ToString();
                column.Width = 41;
                column.HeaderCell.Style.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//列头字体
                column.CellTemplate.Style.ForeColor = Color.Black;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridViewResult.Columns.Add(column);
            }
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.HeaderText = "公差";
                column.Width = 61;
                column.HeaderCell.Style.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//列头字体
                column.CellTemplate.Style.ForeColor = Color.Black;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridViewResult.Columns.Add(column);
            }
            List<string> titles = new List<string>();
            titles.Add("字符内容:");
            titles.Add("字偏(上下):");
            titles.Add("字偏(左右):");
            titles.Add("字偏(旋转):");
            titles.Add("高低偏差:");
            titles.Add("字符间隔:");
            if (!bEnabledDepthsCheck)
            {
                titles.Add("字符深度:");
            }
            else
            {
                titles.Add("槽深(最小):");
                titles.Add("槽深(最大):");
            }
            if (bEnabledWidthCheck)
            {
                titles.Add("槽宽(最小):");
                titles.Add("槽宽(最大):");
            }
            titles.Add("字符缺陷:");
            dataGridViewResult.ColumnHeadersHeight = (dataGridViewResult.Height - 2) / (titles.Count + 1) + (dataGridViewResult.Height - 2) % (titles.Count + 1);
            for (int i = 0; i < titles.Count; i++)
            {
                int j = dataGridViewResult.Rows.Add();
                dataGridViewResult.Rows[j].HeaderCell.Value = titles[i];
                dataGridViewResult.Rows[j].HeaderCell.Style.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//行头字体
                dataGridViewResult.Rows[i].Height = (dataGridViewResult.Height - 2) / (titles.Count + 1);
            }

            dataGridViewResult.RowsDefaultCellStyle.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//单位格字体
        }
        void ClearResult()
        {
            ClearLabelResult();
            ClearDataGridViewResult();
        }
        void ClearLabelResult()
        {
            label_xAll.Text = "-----";
            label_yAll.Text = "-----";
            label_angleAll.Text = "-----";
            label_lengthAll.Text = "-----";
            label_xAllRange.Text = "-----";
            label_yAllRange.Text = "-----";
            label_angleAllRange.Text = "-----";
            label_lengthAllRange.Text = "-----";
            label_lengthAllRange.Text = "-----";
            label_levelnessRange.Text = "-----";
            label_result.Text = "-----";

            label_xAll.BackColor = Color.Transparent;
            label_yAll.BackColor = Color.Transparent;
            label_angleAll.BackColor = Color.Transparent;
            label_lengthAll.BackColor = Color.Transparent;
            label_levelness.BackColor = Color.Transparent;
            label_result.BackColor = Color.Transparent;
        }
        void ClearDataGridViewResult()
        {
            for (int i = 0; i < dataGridViewResult.Columns.Count; i++)
            {
                for (int j = 0; j < dataGridViewResult.Rows.Count; j++)
                {
                    dataGridViewResult.Rows[j].Cells[i].Value = null;
                    dataGridViewResult.Rows[j].Cells[i].Style.BackColor = Color.White;
                }
            }
            dataGridViewResult.CurrentCell = null;
        }

        private void ShowResult(DataValue data, Set gSet)
        {
            dataGridViewResult.BeginInvoke(new Action(() =>
            {
                try
                {
                    ClearDataGridViewResult();
                    boolResult result = GetResult(data, gSet);
                    if (result != null)
                    {
                        for (int i = 0; i < result.Value.Length; i++)
                        {
                            int index = 0;
                            dataGridViewResult.Rows[index].Cells[i].Value = data.Value[i];
                            if (!result.Value[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;

                            index++;
                            dataGridViewResult.Rows[index].Cells[i].Value = data.X[i];
                            if (!result.X[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;

                            index++;
                            dataGridViewResult.Rows[index].Cells[i].Value = data.Y[i];
                            if (!result.Y[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;

                            index++;
                            dataGridViewResult.Rows[index].Cells[i].Value = data.Angle[i];
                            if (!result.Angle[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;

                            if (i >= 1)
                            {
                                index++;
                                dataGridViewResult.Rows[index].Cells[i].Value = data.IntervalX[i - 1];
                                if (!result.IntervalX[i - 1]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;

                                index++;
                                dataGridViewResult.Rows[index].Cells[i].Value = data.IntervalY[i - 1];
                                if (!result.IntervalY[i - 1]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;
                            }
                            else { index++; index++; }

                            if (!bEnabledDepthsCheck)
                            {
                                index++;
                                dataGridViewResult.Rows[index].Cells[i].Value = data.Depth[i];
                                if (!result.Depth[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;
                            }
                            else
                            {
                                index++;
                                dataGridViewResult.Rows[index].Cells[i].Value = Math.Round(data.DepthMin[i], 2);
                                if (!result.DepthMin[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;

                                index++;
                                dataGridViewResult.Rows[index].Cells[i].Value = Math.Round(data.DepthMax[i], 2);
                                if (!result.DepthMax[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;
                            }

                            if (bEnabledWidthCheck)
                            {
                                index++;
                                dataGridViewResult.Rows[index].Cells[i].Value = Math.Round(data.WidthMin[i], 2);
                                if (!result.WidthMin[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;

                                index++;
                                dataGridViewResult.Rows[index].Cells[i].Value = Math.Round(data.WidthMax[i], 2);
                                if (!result.WidthMax[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;
                            }

                            index++;
                            dataGridViewResult.Rows[index].Cells[i].Value = result.DefectResult[i] ? "无" : "有";
                            if (!result.DefectResult[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;
                        }

                        //整体上下
                        label_xAll.Text = data.xAll.ToString();
                        label_xAll.BackColor = result.xAll ? Color.Transparent : Color.Red;
                        //整体左右
                        label_yAll.Text = data.yAll.ToString();
                        label_yAll.BackColor = result.yAll ? Color.Transparent : Color.Red;
                        //整体旋转
                        label_angleAll.Text = data.angleAll.ToString();
                        label_angleAll.BackColor = result.angleAll ? Color.Transparent : Color.Red;
                        //整体长度
                        label_lengthAll.Text = data.lengthAll.ToString();
                        label_lengthAll.BackColor = result.lengthAll ? Color.Transparent : Color.Red;
                        //整体水平度
                        label_levelness.Text = data.levelness.ToString();
                        label_levelness.BackColor = result.levelness ? Color.Transparent : Color.Red;
                        //总结果
                        label_result.Text = data.Result ? "OK" : "NG";
                        label_result.BackColor = result.Result ? Color.Transparent : Color.Red;
                    }
                    int indexRows = 0;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = null;
                    indexRows++;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = "±" + gSet.xDeviation.ToString("0.00");
                    indexRows++;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = "±" + gSet.yDeviation.ToString("0.00");
                    indexRows++;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = "±" + gSet.angleDeviation.ToString("0.00");
                    indexRows++;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = "±" + gSet.intervalX.ToString("0.00");
                    indexRows++;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = gSet.intervalYMin.ToString("0.0") + "~" + gSet.intervalYMax.ToString("0.0");
                    if (!bEnabledDepthsCheck)
                    {
                        indexRows++;
                        dataGridViewResult.Rows[indexRows].Cells[19].Value = gSet.depthMin.ToString("0.00") + "~" + gSet.depthMax.ToString("0.00");
                    }
                    else
                    {
                        indexRows++;
                        dataGridViewResult.Rows[indexRows].Cells[19].Value = "≥" + gSet.depthsMin.ToString("0.00");
                        indexRows++;
                        dataGridViewResult.Rows[indexRows].Cells[19].Value = "≤" + gSet.depthsMax.ToString("0.00");
                    }
                    if (bEnabledWidthCheck)
                    {
                        indexRows++;
                        dataGridViewResult.Rows[indexRows].Cells[19].Value = "≥" + gSet.widthMin.ToString("0.00");
                        indexRows++;
                        dataGridViewResult.Rows[indexRows].Cells[19].Value = "≤" + gSet.widthMax.ToString("0.00");
                    }
                    indexRows++;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = "无";
                    dataGridViewResult.CurrentCell = null;

                    label_xAllRange.Text = "±" + gSet.xAllDeviation.ToString("0.00");
                    label_yAllRange.Text = "±" + gSet.yAllDeviation.ToString("0.00");
                    label_angleAllRange.Text = "±" + gSet.angleAllDeviation.ToString("0.00");
                    label_lengthAllRange.Text = gSet.lengthMin.ToString("0.00") + "~" + gSet.lengthMax.ToString("0.00");
                    label_levelnessRange.Text = "±" + gSet.levelness.ToString("0.00");
                }
                catch { }
            }));
        }
        boolResult GetResult(DataValue data, Set gSet)
        {
            int length = data.Value.Length;
            boolResult result = new boolResult();
            result.Value = new bool[length];
            result.X = new bool[length];
            result.Y = new bool[length];
            result.Angle = new bool[length];
            result.IntervalX = new bool[length - 1];
            result.IntervalY = new bool[length - 1];
            result.levelness = false;
            result.Depth = new bool[length];
            result.DefectResult = new bool[length];
            result.DepthMin = new bool[length];
            result.DepthMax = new bool[length];
            result.WidthMin = new bool[length];
            result.WidthMax = new bool[length];
            result.xAll = false;
            result.yAll = false;
            result.angleAll = false;
            result.lengthAll = false;
            result.Result = false;

            for (int i = 0; i < length; i++)
            {
                if (data.Value[i] != null && data.Value[i] != "")
                {
                    if (i < data.VIN.Length)
                    {
                        result.Value[i] = data.Value[i][0] == data.VIN[i];
                    }
                    else
                    {
                        result.Value[i] = true;
                    }
                }

                if (Math.Abs(data.X[i]) <= gSet.xDeviation) result.X[i] = true;

                if (Math.Abs(data.Y[i]) <= gSet.yDeviation) result.Y[i] = true;

                if (Math.Abs(data.Angle[i]) <= gSet.angleDeviation) result.Angle[i] = true;

                if (i >= 1 && Math.Abs(data.IntervalX[i - 1]) <= gSet.intervalX) result.IntervalX[i - 1] = true;

                if (i >= 1 && data.IntervalY[i - 1] >= gSet.intervalYMin && data.IntervalY[i - 1] <= gSet.intervalYMax) result.IntervalY[i - 1] = true;

                if (!bEnabledDepthsCheck)
                {
                    if (data.Depth[i] >= gSet.depthMin && data.Depth[i] <= gSet.depthMax) result.Depth[i] = true;
                    result.DepthMin[i] = true;
                    result.DepthMax[i] = true;
                }
                else
                {
                    result.Depth[i] = true;
                    if (data.DepthMin[i] >= gSet.depthsMin) result.DepthMin[i] = true;
                    if (data.DepthMax[i] <= gSet.depthsMax) result.DepthMax[i] = true;
                }

                result.DefectResult[i] = data.DefectResult[i];

                if (bEnabledWidthCheck)
                {
                    if (data.WidthMin[i] >= gSet.widthMin) result.WidthMin[i] = true;
                    if (data.WidthMax[i] <= gSet.widthMax) result.WidthMax[i] = true;
                }
                else
                {
                    result.WidthMin[i] = true;
                    result.WidthMax[i] = true;
                }

                if (i == 0)
                {
                    if (Math.Abs(data.levelness) <= gSet.levelness) result.levelness = true;

                    if (Math.Abs(data.xAll) <= gSet.xAllDeviation) result.xAll = true;

                    if (Math.Abs(data.yAll) <= gSet.yAllDeviation) result.yAll = true;

                    if (Math.Abs(data.angleAll) <= gSet.angleAllDeviation) result.angleAll = true;

                    if (data.lengthAll >= gSet.lengthMin && data.lengthAll <= gSet.lengthMax) result.lengthAll = true;
                }
            }

            result.Result = data.Result;

            return result;
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            try
            {
                if (buttonOpen.Text == "连接")
                {
                    sql?.Dispose();
                    sql = new wSql(sqlParam.server, sqlParam.user_id, sqlParam.password, sqlParam.database);
                    sql.Open();
                    buttonOpen.Text = "断开";
                }
                else
                {
                    sql.Close();

                    buttonOpen.Text = "连接";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        string t1条件 = string.Empty;
        private string 构造查询语句()
        {
            List<string> list = new List<string>();
            if (checkBoxTiming.Checked)
            {
                if (textBoxTimingMin.Text != "")
                {
                    list.Add($"时间>='{textBoxTimingMin.Text}'");
                }
                if (textBoxTimingMax.Text != "")
                {
                    list.Add($"时间<='{textBoxTimingMax.Text}'");
                }
            }
            if (checkBoxCarNum.Checked)
            {
                if (textBoxCarNum.Text != "")
                {
                    list.Add($"连番='{textBoxCarNum.Text}'");
                }
            }
            if (checkBoxVIN.Checked)
            {
                if (textBoxVIN.Text != "")
                {
                    list.Add($"车架号='{textBoxVIN.Text}'");
                }
            }
            if (checkBoxCarKind.Checked)
            {
                if (textBoxCarKind.Text != "")
                {
                    list.Add($"车种='{textBoxCarKind.Text}'");
                }
            }
            if (checkBoxResult.Checked)
            {
                if (textBoxResult.Text != "")
                {
                    list.Add($"整体结果='{textBoxResult.Text}'");
                }
            }

            StringBuilder sb = new StringBuilder();
#if 预存dataTableShow
            sb.Append("(@i:=@i+1) as '序号',时间,连番,车架号,车种,整体结果,整体上下,整体左右,整体旋转,整体长度,整体水平度");
            for (int index = 0; index < 19; index++)
            {
                sb.Append($",字符{index + 1}");
                sb.Append($",字偏上下{index + 1}");
                sb.Append($",字偏左右{index + 1}");
                sb.Append($",字偏旋转{index + 1}");
                sb.Append($",高低偏差{index + 1}");
                sb.Append($",字符间隔{index + 1}");
                if (!bEnabledDepthsCheck)
                {
                    sb.Append($",深度{index + 1}");
                }
                else
                {
                    sb.Append($",槽深最小{index + 1}");
                    sb.Append($",槽深最大{index + 1}");
                }
                if (bEnabledWidthCheck)
                {
                    sb.Append($",槽宽最小{index + 1}");
                    sb.Append($",槽宽最大{index + 1}");
                }
                sb.Append($",缺陷{index + 1}");
            }
#else
            sb.Append("(@i:=@i+1) as '序号',时间,连番,车架号,车种,整体结果,id");
#endif
            string textBox_sqlQuery;
            if (list.Count > 0)
            {
                string sqlQuery = list[0];
                for (int i = 1; i < list.Count; i++)
                {
                    sqlQuery += $" and {list[i]}";
                }
                t1条件 = sqlQuery;
                textBox_sqlQuery = $"set @i:=0; select {sb} from {sqlParam.database}.cardata where {sqlQuery} limit {numericUpDownCount.Value}";
            }
            else
            {
                t1条件 = string.Empty;
                textBox_sqlQuery = $"set @i:=0; select {sb} from {sqlParam.database}.cardata limit {numericUpDownCount.Value}";
            }

            return textBox_sqlQuery;
        }

#if 预存dataTableShow
        DataTable dataTableShow = null;
#endif  
        private void buttonGetvinSQL_Click(object sender, EventArgs e)
        {
            string textBox_sqlQuery = 构造查询语句();

            try
            {
                SelectedRowIndex = -1;
                DateTime dt = DateTime.Now;
                labelTip.Text = "进度：查询中...";
                if (buttonOpen.Text == "连接")
                {
                    sql?.Dispose();
                    sql = new wSql(sqlParam.server, sqlParam.user_id, sqlParam.password, sqlParam.database);
                    sql.Open();
                    buttonOpen.Text = "断开";
                }
                Task.Run(() =>
                {
#if 预存dataTableShow
                    sql.RunSql(textBox_sqlQuery, out dataTableShow);
#else
                    sql.RunSql(textBox_sqlQuery, out DataTable dataTableShow);
#endif
                    var time1 = DateTime.Now - dt;
                    labelTip.Invoke(new Action(() =>
                    {
                        labelTip.Text = $"进度：查询完成{time1:g}";
                        label时间.Text = "列举数据中...";
                    }));
                    System.Threading.Thread.Sleep(20);
                    labelTip.BeginInvoke(new Action(() =>
                    {
                        DateTime dt2 = DateTime.Now;
                        dataGridViewList.DataSource = dataTableShow;
#if 预存dataTableShow
#else
                        foreach (DataGridViewColumn item in dataGridViewList.Columns)
                        {
                            item.SortMode = DataGridViewColumnSortMode.NotSortable;
                        }
#endif
                        var time2 = DateTime.Now - dt2;
                        label时间.Text = $"列举耗时{time2:g}";
                    }));
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        int SelectedRowIndex = -1;
        private void dataGridViewList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
#if 预存dataTableShow
                if (dataTableShow != null && dataGridViewList.SelectedRows != null && dataGridViewList.SelectedRows.Count > 0 && dataGridViewList.SelectedRows[0].Index != SelectedRowIndex)
                {
                    SelectedRowIndex = dataGridViewList.SelectedRows[0].Index;
                    try
                    {
                        label_time.Text = dataTableShow.Rows[SelectedRowIndex]["时间"].ToString();
                        label_carNum.Text = dataTableShow.Rows[SelectedRowIndex]["连番"].ToString();
                        label_VIN.Text = dataTableShow.Rows[SelectedRowIndex]["车架号"].ToString();
                        label_carKind.Text = dataTableShow.Rows[SelectedRowIndex]["车种"].ToString();
                        label_result.Text = dataTableShow.Rows[SelectedRowIndex]["整体结果"].ToString() == "1" ? "OK" : "NG";
                        label_xAll.Text = dataTableShow.Rows[SelectedRowIndex]["整体上下"].ToString();
                        label_yAll.Text = dataTableShow.Rows[SelectedRowIndex]["整体左右"].ToString();
                        label_angleAll.Text = dataTableShow.Rows[SelectedRowIndex]["整体旋转"].ToString();
                        label_lengthAll.Text = dataTableShow.Rows[SelectedRowIndex]["整体长度"].ToString();
                        label_levelness.Text = dataTableShow.Rows[SelectedRowIndex]["整体水平度"].ToString();

                        ClearDataGridViewResult();
                        for (int index = 0; index < 19; index++)
                        {
                            dataGridViewResult.Rows[0].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"字符{index + 1}"];
                            dataGridViewResult.Rows[1].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"字偏上下{index + 1}"];
                            dataGridViewResult.Rows[2].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"字偏左右{index + 1}"];
                            dataGridViewResult.Rows[3].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"字偏旋转{index + 1}"];
                            dataGridViewResult.Rows[4].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"高低偏差{index + 1}"];
                            dataGridViewResult.Rows[5].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"字符间隔{index + 1}"];
                            int indexRows = 5;
                            if (!bEnabledDepthsCheck)
                            {
                                indexRows++;
                                dataGridViewResult.Rows[indexRows].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"深度{index + 1}"];
                            }
                            else
                            {
                                indexRows++;
                                dataGridViewResult.Rows[indexRows].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"槽深最小{index + 1}"];
                                indexRows++;
                                dataGridViewResult.Rows[indexRows].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"槽深最大{index + 1}"];
                            }
                            if (bEnabledWidthCheck)
                            {
                                indexRows++;
                                dataGridViewResult.Rows[indexRows].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"槽宽最小{index + 1}"];
                                indexRows++;
                                dataGridViewResult.Rows[indexRows].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"槽宽最大{index + 1}"];
                            }
                            indexRows++;
                            dataGridViewResult.Rows[indexRows].Cells[index].Value = dataTableShow.Rows[SelectedRowIndex][$"缺陷{index + 1}"].ToString() == "1" ? "无" : "有";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                else
                {
                    ClearResult();
                }
#else
                if (dataGridViewList.SelectedRows != null && dataGridViewList.SelectedRows.Count > 0 && dataGridViewList.SelectedRows[0].Index != SelectedRowIndex)
                {
                    SelectedRowIndex = dataGridViewList.SelectedRows[0].Index;
                    try
                    {
                        if (buttonOpen.Text == "连接")
                        {
                            sql?.Dispose();
                            sql = new wSql(sqlParam.server, sqlParam.user_id, sqlParam.password, sqlParam.database);
                            sql.Open();
                            buttonOpen.Text = "断开";
                        }
                        string id = dataGridViewList.SelectedRows[0].Cells["id"].Value.ToString();
                        string t2_sqlQuery = $"select * from {sqlParam.database}.cardata where id={id}";
                        sql.RunSql(t2_sqlQuery, out DataTable dataTableShow);
                        if (dataTableShow.Rows.Count > 0)
                        {
                            DataRow dataRow = dataTableShow.Rows[0];

                            提取数据(dataRow, out DataValue data, out Set gSet);

                            label_time.Text = dataRow["时间"].ToString();
                            label_carNum.Text = dataRow["连番"].ToString();
                            label_VIN.Text = dataRow["车架号"].ToString();
                            label_carKind.Text = dataRow["车种"].ToString();
                            label_name.Text = dataRow["车种名称"].ToString();
                            ShowResult(data, gSet);
                        }
                        else
                        {
                            ClearResult();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                else
                {
                    ClearResult();
                }
#endif
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void 提取数据(DataRow dataRow, out DataValue data, out Set gSet)
        {
            data = new DataValue();
            data.VIN = dataRow["车架号"].ToString();
            data.Result = dataRow["整体结果"].ToString() == "1";
            data.xAll = (float)dataRow["整体上下"];
            data.yAll = (float)dataRow["整体左右"];
            data.angleAll = (float)dataRow["整体旋转"];
            data.lengthAll = (float)dataRow["整体长度"];
            data.levelness = (float)dataRow["整体水平度"];
            for (int index = 0; index < 19; index++)
            {
                data.Value[index] = dataRow[$"字符{index + 1}"].ToString();
                data.X[index] = (float)dataRow[$"字偏上下{index + 1}"];
                data.Y[index] = (float)dataRow[$"字偏左右{index + 1}"];
                data.Angle[index] = (float)dataRow[$"字偏旋转{index + 1}"];
                if (index >= 1)
                {
                    data.IntervalX[index - 1] = (float)dataRow[$"高低偏差{index + 1}"];
                    data.IntervalY[index - 1] = (float)dataRow[$"字符间隔{index + 1}"];
                }
                if (!bEnabledDepthsCheck)
                {
                    data.Depth[index] = (float)dataRow[$"深度{index + 1}"];
                }
                else
                {
                    data.DepthMin[index] = (float)dataRow[$"槽深最小{index + 1}"];
                    data.DepthMax[index] = (float)dataRow[$"槽深最大{index + 1}"];
                }
                if (bEnabledWidthCheck)
                {
                    data.WidthMin[index] = (float)dataRow[$"槽宽最小{index + 1}"];
                    data.WidthMax[index] = (float)dataRow[$"槽宽最大{index + 1}"];
                }
                data.DefectResult[index] = dataRow[$"缺陷{index + 1}"].ToString() == "1";
            }

            gSet = new Set();
            gSet.xAllDeviation = (float)dataRow["整体上下公差"];
            gSet.yAllDeviation = (float)dataRow["整体左右公差"];
            gSet.angleAllDeviation = (float)dataRow["整体旋转公差"];
            gSet.lengthMin = (float)dataRow["整体长度下限"];
            gSet.lengthMax = (float)dataRow["整体长度上限"];
            gSet.levelness = (float)dataRow["整体水平度公差"];
            gSet.xDeviation = (float)dataRow["字偏上下公差"];
            gSet.yDeviation = (float)dataRow["字偏左右公差"];
            gSet.angleDeviation = (float)dataRow["字偏旋转公差"];
            gSet.intervalX = (float)dataRow["高低偏差公差"];
            gSet.intervalYMin = (float)dataRow["字符间隔下限"];
            gSet.intervalYMax = (float)dataRow["字符间隔上限"];
            if (!bEnabledDepthsCheck)
            {
                gSet.depthMin = (float)dataRow["深度下限"];
                gSet.depthMax = (float)dataRow["深度上限"];
            }
            else
            {
                gSet.depthsMin = (float)dataRow["槽深下限"];
                gSet.depthsMax = (float)dataRow["槽深上限"];
            }
            if (bEnabledWidthCheck)
            {
                gSet.widthMin = (float)dataRow["槽宽下限"];
                gSet.widthMax = (float)dataRow["槽宽上限"];
            }
        }

        private void labelDay_Click(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            textBoxTimingMax.Text = now.ToString("yyyy-MM-dd HH:mm:ss");
            textBoxTimingMin.Text = now.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss");
            checkBoxTiming.Checked = true;
        }

        private void label7Day_Click(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            textBoxTimingMax.Text = now.ToString("yyyy-MM-dd HH:mm:ss");
            textBoxTimingMin.Text = now.AddDays(-7).ToString("yyyy-MM-dd HH:mm:ss");
            checkBoxTiming.Checked = true;
        }

        private void label30Day_Click(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            textBoxTimingMax.Text = now.ToString("yyyy-MM-dd HH:mm:ss");
            textBoxTimingMin.Text = now.AddMonths(-1).ToString("yyyy-MM-dd HH:mm:ss");
            checkBoxTiming.Checked = true;
        }

        private void DataForm_Paint(object sender, PaintEventArgs e)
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

        private void DataForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isAlter)
            {
                DialogResult dialogResult = MessageBox.Show("是否保存连接参数？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (!sqlParam.Save())
                    {
                        MessageBox.Show("保存失败！！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        e.Cancel = true;
                        return;
                    }
                    else
                    {
                        _isAlter = false;
                    }
                }
                else if (dialogResult == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
            }

            sql?.Close();
            buttonOpen.Text = "连接";
        }

        bool b导出 = false;
        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (buttonSave.Text == "导出")
                {
                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.Title = "选择要保存的位置";
                    sfd.Filter = "Excel|*.xlsx";
                    if (DialogResult.OK == sfd.ShowDialog())
                    {
                        Task.Run(() =>
                        {
                            try
                            {
                                b导出 = true;
                                labelTip.Invoke(new Action(() =>
                                {
                                    buttonSave.Text = "取消导出";
                                    labelTip.Text = "进度(1/4)：查表中...";
                                    label时间.Text = "";
                                }));

                                DateTime dt查表 = DateTime.Now;

                                if (buttonOpen.Text == "连接")
                                {
                                    sql?.Dispose();
                                    sql = new wSql(sqlParam.server, sqlParam.user_id, sqlParam.password, sqlParam.database);
                                    sql.Open();
                                    labelTip.Invoke(new Action(() =>
                                    {
                                        buttonOpen.Text = "断开";
                                    }));
                                }

#if 预存dataTableShow
                                string textBox_sqlQuery = 构造查询语句();
#else
                                构造查询语句();
                                string textBox_sqlQuery = $"select * from {sqlParam.database}.cardata where {t1条件} limit {numericUpDownCount.Value}";
#endif
                                sql.RunSql(textBox_sqlQuery, out DataTable dataTable);

                                if (!b导出) return;

                                labelTip.Invoke(new Action(() =>
                                {
                                    labelTip.Text = "进度(2/4)：建表中...";
                                }));
                                DateTime dt写表 = DateTime.Now;
                                DateTime showTime = dt写表;
                                int 每台行数 = 13;
                                int 每表台数 = 50000;
                                int 表数 = dataTable.Rows.Count / 每表台数 + 1;
                                Workbook workbook = new Workbook();
                                for (int j = 0; j < 表数; j++)
                                {
                                    if (workbook.Worksheets.Count <= j)
                                    {
                                        workbook.Worksheets.Add("sheet" + (j + 1));
                                    }
                                    Worksheet sheet = workbook.Worksheets[j];

                                    sheet.SetColumnWidth(1, 12);
                                    CellStyle cellStyle1 = sheet.GetDefaultColumnStyle(1);
                                    cellStyle1.HorizontalAlignment = HorizontalAlignType.Left;
                                    cellStyle1.VerticalAlignment = VerticalAlignType.Center;
                                    sheet.SetDefaultColumnStyle(1, cellStyle1);

                                    sheet.SetColumnWidth(2, 24);
                                    CellStyle cellStyle2 = sheet.GetDefaultColumnStyle(2);
                                    cellStyle2.HorizontalAlignment = HorizontalAlignType.Left;
                                    cellStyle2.VerticalAlignment = VerticalAlignType.Center;
                                    sheet.SetDefaultColumnStyle(2, cellStyle2);

                                    sheet.SetColumnWidth(3, 12);
                                    sheet.SetColumnWidth(4, 12);
                                    for (int i = 3; i <= 24; i++)
                                    {
                                        CellStyle cellStyle = sheet.GetDefaultColumnStyle(i);
                                        cellStyle.HorizontalAlignment = HorizontalAlignType.Center;
                                        cellStyle.VerticalAlignment = VerticalAlignType.Center;
                                        sheet.SetDefaultColumnStyle(i, cellStyle);
                                    }

                                    if (!b导出) return;
                                }
                                for (int i = 0; i < dataTable.Rows.Count; i++)
                                {
                                    DataRow dataRow = dataTable.Rows[i];
                                    提取数据(dataRow, out DataValue data, out Set gSet);
                                    boolResult result = GetResult(data, gSet);

                                    Worksheet sheet = workbook.Worksheets[i / 每表台数];
                                    int 起始行数 = (i % 每表台数) * 每台行数;
                                    sheet.SetCellValue(起始行数 + 1, 1, "时间：");
                                    sheet.SetCellValue(起始行数 + 2, 1, "连番：");
                                    sheet.SetCellValue(起始行数 + 3, 1, "车架号：");
                                    sheet.SetCellValue(起始行数 + 4, 1, "车种：");
                                    sheet.SetCellValue(起始行数 + 5, 1, "车种名称：");
                                    sheet.SetCellValue(起始行数 + 6, 1, "整体结果：");
                                    sheet.SetCellValue(起始行数 + 7, 1, "整体上下：");
                                    sheet.SetCellValue(起始行数 + 8, 1, "整体左右：");
                                    sheet.SetCellValue(起始行数 + 9, 1, "整体旋转：");
                                    sheet.SetCellValue(起始行数 + 10, 1, "整体长度：");
                                    sheet.SetCellValue(起始行数 + 11, 1, "整体水平度：");

                                    sheet.SetCellValue(起始行数 + 1, 2, dataRow["时间"].ToString());
                                    sheet.SetCellValue(起始行数 + 2, 2, dataRow["连番"].ToString());
                                    sheet.SetCellValue(起始行数 + 3, 2, dataRow["车架号"].ToString());
                                    sheet.SetCellValue(起始行数 + 4, 2, dataRow["车种"].ToString());
                                    sheet.SetCellValue(起始行数 + 5, 2, dataRow["车种名称"].ToString());
                                    sheet.SetCellValue(起始行数 + 6, 2, dataRow["整体结果"].ToString() == "1" ? "OK" : "NG");
                                    sheet.SetCellValue(起始行数 + 7, 2, dataRow["整体上下"].ToString());
                                    sheet.SetCellValue(起始行数 + 8, 2, dataRow["整体左右"].ToString());
                                    sheet.SetCellValue(起始行数 + 9, 2, dataRow["整体旋转"].ToString());
                                    sheet.SetCellValue(起始行数 + 10, 2, dataRow["整体长度"].ToString());
                                    sheet.SetCellValue(起始行数 + 11, 2, dataRow["整体水平度"].ToString());

                                    sheet.SetCellValue(起始行数 + 6, 3, "公差");
                                    sheet.SetCellValue(起始行数 + 7, 3, "±" + gSet.xAllDeviation.ToString("0.00"));
                                    sheet.SetCellValue(起始行数 + 8, 3, "±" + gSet.yAllDeviation.ToString("0.00"));
                                    sheet.SetCellValue(起始行数 + 9, 3, "±" + gSet.angleAllDeviation.ToString("0.00"));
                                    sheet.SetCellValue(起始行数 + 10, 3, gSet.lengthMin.ToString("0.00") + "~" + gSet.lengthMax.ToString("0.00"));
                                    sheet.SetCellValue(起始行数 + 11, 3, "±" + gSet.levelness.ToString("0.00"));

                                    //改颜色
                                    if (result.Result) sheet.Rows[起始行数 + 5].CellList[1].Style.Color = Color.Green;
                                    if (!result.Result) sheet.Rows[起始行数 + 5].CellList[1].Style.Color = Color.Red;
                                    if (!result.xAll) sheet.Rows[起始行数 + 6].CellList[1].Style.Color = Color.Red;
                                    if (!result.yAll) sheet.Rows[起始行数 + 7].CellList[1].Style.Color = Color.Red;
                                    if (!result.angleAll) sheet.Rows[起始行数 + 8].CellList[1].Style.Color = Color.Red;
                                    if (!result.lengthAll) sheet.Rows[起始行数 + 9].CellList[1].Style.Color = Color.Red;
                                    if (!result.levelness) sheet.Rows[起始行数 + 10].CellList[1].Style.Color = Color.Red;

                                    sheet.SetCellValue(起始行数 + 1, 4, "字符位置：");
                                    sheet.SetCellValue(起始行数 + 2, 4, "字符内容：");
                                    sheet.SetCellValue(起始行数 + 3, 4, "字偏上下：");
                                    sheet.SetCellValue(起始行数 + 4, 4, "字偏左右：");
                                    sheet.SetCellValue(起始行数 + 5, 4, "字偏旋转：");
                                    sheet.SetCellValue(起始行数 + 6, 4, "高低偏差：");
                                    sheet.SetCellValue(起始行数 + 7, 4, "字符间隔：");
                                    int indexRow = 7;
                                    if (!bEnabledDepthsCheck)
                                    {
                                        indexRow++;
                                        sheet.SetCellValue(起始行数 + indexRow, 4, "字符深度：");
                                    }
                                    else
                                    {
                                        indexRow++;
                                        sheet.SetCellValue(起始行数 + indexRow, 4, "槽深最小：");
                                        indexRow++;
                                        sheet.SetCellValue(起始行数 + indexRow, 4, "槽深最大：");
                                    }
                                    if (bEnabledWidthCheck)
                                    {
                                        indexRow++;
                                        sheet.SetCellValue(起始行数 + indexRow, 4, "槽宽最小：");
                                        indexRow++;
                                        sheet.SetCellValue(起始行数 + indexRow, 4, "槽宽最大：");
                                    }
                                    indexRow++;
                                    sheet.SetCellValue(起始行数 + indexRow, 4, "字符缺陷：");

                                    for (int indexChar = 1; indexChar <= 19; indexChar++)
                                    {
                                        sheet.SetCellValue(起始行数 + 1, 4 + indexChar, indexChar.ToString());
                                        sheet.SetCellValue(起始行数 + 2, 4 + indexChar, dataRow[$"字符{indexChar}"].ToString());
                                        sheet.SetCellValue(起始行数 + 3, 4 + indexChar, dataRow[$"字偏上下{indexChar}"].ToString());
                                        sheet.SetCellValue(起始行数 + 4, 4 + indexChar, dataRow[$"字偏左右{indexChar}"].ToString());
                                        sheet.SetCellValue(起始行数 + 5, 4 + indexChar, dataRow[$"字偏旋转{indexChar}"].ToString());
                                        sheet.SetCellValue(起始行数 + 6, 4 + indexChar, dataRow[$"高低偏差{indexChar}"].ToString());
                                        sheet.SetCellValue(起始行数 + 7, 4 + indexChar, dataRow[$"字符间隔{indexChar}"].ToString());
                                        int indexsRow = 7;
                                        if (!bEnabledDepthsCheck)
                                        {
                                            indexsRow++;
                                            sheet.SetCellValue(起始行数 + indexsRow, 4 + indexChar, dataRow[$"深度{indexChar}"].ToString());
                                        }
                                        else
                                        {
                                            indexsRow++;
                                            sheet.SetCellValue(起始行数 + indexsRow, 4 + indexChar, dataRow[$"槽深最小{indexChar}"].ToString());
                                            indexsRow++;
                                            sheet.SetCellValue(起始行数 + indexsRow, 4 + indexChar, dataRow[$"槽深最大{indexChar}"].ToString());
                                        }
                                        if (bEnabledWidthCheck)
                                        {
                                            indexsRow++;
                                            sheet.SetCellValue(起始行数 + indexsRow, 4 + indexChar, dataRow[$"槽宽最小{indexChar}"].ToString());
                                            indexsRow++;
                                            sheet.SetCellValue(起始行数 + indexsRow, 4 + indexChar, dataRow[$"槽宽最大{indexChar}"].ToString());
                                        }
                                        indexsRow++;
                                        sheet.SetCellValue(起始行数 + indexsRow, 4 + indexChar, dataRow[$"缺陷{indexChar}"].ToString() == "1" ? "无" : "有");

                                        //改颜色
                                        if (!result.Value[indexChar - 1]) sheet.Rows[起始行数 + 1].CellList[3 + indexChar].Style.Color = Color.Red;
                                        if (!result.X[indexChar - 1]) sheet.Rows[起始行数 + 2].CellList[3 + indexChar].Style.Color = Color.Red;
                                        if (!result.Y[indexChar - 1]) sheet.Rows[起始行数 + 3].CellList[3 + indexChar].Style.Color = Color.Red;
                                        if (!result.Angle[indexChar - 1]) sheet.Rows[起始行数 + 4].CellList[3 + indexChar].Style.Color = Color.Red;
                                        if (indexChar >= 2)
                                        {
                                            if (!result.IntervalX[indexChar - 2]) sheet.Rows[起始行数 + 5].CellList[3 + indexChar].Style.Color = Color.Red;
                                            if (!result.IntervalY[indexChar - 2]) sheet.Rows[起始行数 + 6].CellList[3 + indexChar].Style.Color = Color.Red;
                                        }
                                        indexsRow = 6;
                                        if (!bEnabledDepthsCheck)
                                        {
                                            indexsRow++;
                                            if (!result.Depth[indexChar - 1]) sheet.Rows[起始行数 + indexsRow].CellList[3 + indexChar].Style.Color = Color.Red;
                                        }
                                        else
                                        {
                                            indexsRow++;
                                            if (!result.DepthMin[indexChar - 1]) sheet.Rows[起始行数 + indexsRow].CellList[3 + indexChar].Style.Color = Color.Red;
                                            indexsRow++;
                                            if (!result.DepthMax[indexChar - 1]) sheet.Rows[起始行数 + indexsRow].CellList[3 + indexChar].Style.Color = Color.Red;
                                        }
                                        if (bEnabledWidthCheck)
                                        {
                                            indexsRow++;
                                            if (!result.WidthMin[indexChar - 1]) sheet.Rows[起始行数 + indexsRow].CellList[3 + indexChar].Style.Color = Color.Red;
                                            indexsRow++;
                                            if (!result.WidthMax[indexChar - 1]) sheet.Rows[起始行数 + indexsRow].CellList[3 + indexChar].Style.Color = Color.Red;
                                        }
                                        indexsRow++;
                                        if (!result.DefectResult[indexChar - 1]) sheet.Rows[起始行数 + indexsRow].CellList[3 + indexChar].Style.Color = Color.Red;
                                    }

                                    sheet.SetCellValue(起始行数 + 1, 24, "公差");
                                    sheet.SetCellValue(起始行数 + 3, 24, "±" + gSet.xDeviation.ToString("0.00"));
                                    sheet.SetCellValue(起始行数 + 4, 24, "±" + gSet.yDeviation.ToString("0.00"));
                                    sheet.SetCellValue(起始行数 + 5, 24, "±" + gSet.angleDeviation.ToString("0.00"));
                                    sheet.SetCellValue(起始行数 + 6, 24, "±" + gSet.intervalX.ToString("0.00"));
                                    sheet.SetCellValue(起始行数 + 7, 24, gSet.intervalYMin.ToString("0.00") + "~" + gSet.intervalYMax.ToString("0.00"));         
                                    indexRow = 7;
                                    if (!bEnabledDepthsCheck)
                                    {
                                        indexRow++;
                                        sheet.SetCellValue(起始行数 + indexRow, 24, gSet.depthMin.ToString("0.00") + "~" + gSet.depthMax.ToString("0.00"));
                                    }
                                    else
                                    {
                                        indexRow++;
                                        sheet.SetCellValue(起始行数 + indexRow, 24, "≥" + gSet.depthsMin.ToString("0.00"));
                                        indexRow++;
                                        sheet.SetCellValue(起始行数 + indexRow, 24, "≤" + gSet.depthsMax.ToString("0.00"));
                                    }
                                    if (bEnabledWidthCheck)
                                    {
                                        indexRow++;
                                        sheet.SetCellValue(起始行数 + indexRow, 24, "≥" + gSet.widthMin.ToString("0.00"));
                                        indexRow++;
                                        sheet.SetCellValue(起始行数 + indexRow, 24, "≤" + gSet.widthMax.ToString("0.00"));
                                    }
                                    indexRow++;
                                    sheet.SetCellValue(起始行数 + indexRow, 24, "无");

                                    DateTime now = DateTime.Now;
                                    int count = i + 1;
                                    if ((now - showTime).TotalSeconds > 0.5)
                                    {
                                        labelTip.BeginInvoke(new Action(() =>
                                        {
                                            showTime = now;
                                            labelTip.Text = $"进度(3/4)：写表中({count}/{dataTable.Rows.Count})...{count * 100.0 / dataTable.Rows.Count:0.0}%";
                                            label时间.Text = $"剩余时间{new TimeSpan((now - dt写表).Ticks / count * (dataTable.Rows.Count - count)):g}";
                                        }));
                                    }

                                    if (!b导出) return;
                                }
                                dataTable.Clear();
                                dataTable.Dispose();

                                labelTip.Invoke(new Action(() =>
                                {
                                    labelTip.Text = "进度(4/4)：存表中...";
                                    label时间.Text = "";
                                }));

                                DateTime dt存表 = DateTime.Now;
                                workbook.SaveToFile(sfd.FileName);//将更改保存到新文件，另存
                                workbook.Worksheets.Clear();
                                workbook.Dispose();
                                DateTime dt完成 = DateTime.Now;

                                MessageBox.Show($"导出成功！\r\n查表用时：{dt写表 - dt查表:g}\r\n写表用时：{dt存表 - dt写表:g}\r\n存表用时：{dt完成 - dt存表:g}\r\n总用时：{dt完成 - dt查表:g}");
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.ToString());
                            }
                            finally
                            {
                                b导出 = false;
                                labelTip.Invoke(new Action(() =>
                                {
                                    labelTip.Text = "进度：导出完成";
                                    buttonSave.Text = "导出";
                                }));
                                GC.Collect();
                            }
                        });
                    }
                }
                else
                {
                    b导出 = false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

    }

    public class DataValue
    {
        public string VIN;

        public string[] Value = new string[19];
        public float[] X = new float[19];
        public float[] Y = new float[19];
        public float[] Angle = new float[19];
        public float[] IntervalX = new float[19];
        public float[] IntervalY = new float[19];
        public float[] Depth = new float[19];
        public float[] DepthMin = new float[19];
        public float[] DepthMax = new float[19];
        public float[] WidthMin = new float[19];
        public float[] WidthMax = new float[19];
        public float xAll;
        public float yAll;
        public float angleAll;
        public float lengthAll;
        public float levelness;

        public bool[] DefectResult = new bool[19];
        public bool Result;
    }
    public class boolResult
    {
        public bool[] Value = new bool[0];
        public bool[] X = new bool[0];
        public bool[] Y = new bool[0];
        public bool[] Angle = new bool[0];
        public bool[] IntervalX = new bool[0];
        public bool[] IntervalY = new bool[0];
        public bool[] Depth = new bool[0];
        public bool[] DepthMin = new bool[0];
        public bool[] DepthMax = new bool[0];
        public bool[] WidthMin = new bool[0];
        public bool[] WidthMax = new bool[0];
        public bool xAll;
        public bool yAll;
        public bool angleAll;
        public bool lengthAll;
        public bool levelness;

        public bool[] DefectResult = new bool[0];
        public bool Result;
    }
    public class Set
    {
        public float xDeviation, yDeviation, angleDeviation, xAllDeviation, yAllDeviation;
        public float angleAllDeviation, lengthMin, lengthMax, intervalX, intervalYMin, intervalYMax, levelness;

        public float depthMin, depthMax;
        public float depthsMin, depthsMax;

        public float widthMin, widthMax;
    }
}
