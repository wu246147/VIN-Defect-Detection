//单选
#define 默认
//#define 丰田一厂

using BaslerCamera;
using Camera;
using CommonClass;
using HalconDotNet;
using IOSignal;
using Licenses;
using sql;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using VisionLin;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace VIN_Defect_Detection
{
    public partial class mainForm : Form
    {
        readonly bool ON = true;
        readonly bool OFF = false;
        readonly HWindow HalconWindow = null;

        //Tcp2 tcp = new Tcp2();

        ISignal io = null;
        ICam cam => vis.cam;
        readonly Vision vis = new Vision();

        BaslerCam baslerCam = null;

        readonly SqlParam sqlParam = new SqlParam();
        Dictionary<string, Count> counts = new Dictionary<string, Count>();

        Thread mainThread = null;
        bool stop = true;
        System.Timers.Timer alive = new System.Timers.Timer();
        System.Threading.Tasks.Task task = null;

        FormLogo formLogo = new FormLogo();
        public mainForm()
        {
            new Thread(() => { formLogo.ShowDialog(); }).Start();
            功能配置();
            cam.ErrStr += cam_ErrStr;

            InitializeComponent();
            CreateDataGridViewTextBox();
#if 丰田一厂
            this.Text += "(广丰版)";
#endif
            oldText = this.Text;
            timer1min_Tick(null, null);
            alive.Interval = 500;
            alive.AutoReset = true;
            alive.Elapsed += alive_Tick;
            //HOperatorSet.SetWindowAttr("background_color", "black");
            HalconWindow = hWindowControl1.HalconWindow;
            HalconWindow.SetWindowParam("background_color", "black");

            注册控件自适应分辨率事件();
        }

        #region 自适应分辨率
        void 注册控件自适应分辨率事件()
        {
            menuStripsMain.SizeChanged += MenuStripsMain_SizeChanged;
            hWindowControl1.SizeChanged += HWindowControl1_SizeChanged;
            dataGridViewResult.SizeChanged += DataGridViewResult_SizeChanged;
            dataGridViewResultLog.SizeChanged += DataGridViewResultLog_SizeChanged;

            //按钮控制区
            btnSysStart.SizeChanged += (sender, e) => { 调整控件字体大小(sender, 0.6f, 0.6f, FontStyle.Bold, 14.25f); btnSysStop.Font = btnSysExit.Font = btnSysStart.Font; };
            //btnSysStop.SizeChanged += (sender, e) => { 调整控件字体大小(sender, 0.6f, 0.6f, FontStyle.Bold); };
            //btnSysExit.SizeChanged += (sender, e) => { 调整控件字体大小(sender, 0.6f, 0.6f, FontStyle.Bold); };

            //运行状态区
            label1.SizeChanged += (sender, e) => { 调整控件字体大小(sender, 0.6f, 0.9f, FontStyle.Regular, 9f); label4.Font = label1.Font; };//状态
            //label4.SizeChanged += (sender, e) => { 调整控件字体大小(sender, 0.6f, 0.9f, FontStyle.Regular); };//结果
            lblSysStatus.SizeChanged += (sender, e) => { 调整控件字体大小(sender, 0.75f, 0.675f, FontStyle.Bold, 18f); };//等待
            lblSysResult.SizeChanged += (sender, e) => { 调整控件字体大小(sender, 0.75f, 0.675f, FontStyle.Bold, 21.75f); };//NG

            //产品信息区
            label9.SizeChanged += (sender, e) => { 调整控件字体大小(sender, 0.825f, 0.75f, FontStyle.Regular, 10.5f); label2.Font = label10.Font = label9.Font; };//车种
            //label2.SizeChanged += (sender, e) => { 调整控件字体大小(sender, 0.825f, 0.75f, FontStyle.Regular); };//连番
            //label10.SizeChanged += (sender, e) => { 调整控件字体大小(sender, 0.45f, 0.75f, FontStyle.Regular); };//名称

            EventHandler 名称变化委托 = (sender, e) => { 调整控件字体大小(sender, 0.9f, 1, FontStyle.Bold, 9f); };
            lblSysCurrProductName.SizeChanged += 名称变化委托;//名称
            lblSysCurrProductName.TextChanged += 名称变化委托;//名称

            EventHandler 车种连番字号一致委托 = (sender, e) =>
            {
                float sizeFont车种 = 计算控件字体大小(lblSysCurrProductID, 0.875f, 1, 9f);
                float sizeFont连番 = 计算控件字体大小(labelVINID, 0.875f, 1, 9f);
                float sizeFont = Math.Min(sizeFont车种, sizeFont连番);
                lblSysCurrProductID.Font = new Font("宋体", sizeFont, FontStyle.Bold, GraphicsUnit.Point, 134);
                labelVINID.Font = new Font("宋体", sizeFont, FontStyle.Bold, GraphicsUnit.Point, 134);
            };
            lblSysCurrProductID.SizeChanged += 车种连番字号一致委托; ;//车种
            labelVINID.SizeChanged += 车种连番字号一致委托;//连番
            lblSysCurrProductID.TextChanged += 车种连番字号一致委托;//车种
            labelVINID.TextChanged += 车种连番字号一致委托;//连番

            //数据统计区
            label11.SizeChanged += (sender, e) =>
            {
                调整控件字体大小(sender, 0.9f, 0.5f, FontStyle.Regular, 10.5f);
                txtSysNg.Font = txtSysOkPercent.Font = txtSysOk.Font = txtSysTotal.Font = label6.Font = label7.Font = label5.Font = label11.Font;
            };

            //（整体）检测数据
            label27.SizeChanged += (sender, e) =>
            {
                调整控件字体大小(sender, 0.9f, 0.7f, FontStyle.Regular, 10.5f);
                label_levelnessRange.Font = label_levelness.Font = label_lengthAllRange.Font = label_lengthAll.Font = label_angleAllRange.Font = label_angleAll.Font
                = label_yAllRange.Font = label_yAll.Font = label_xAllRange.Font = label_xAll.Font = label3.Font = label13.Font = label30.Font = label29.Font = label28.Font = label27.Font;
            };
        }
        private void 调整控件字体大小(object sender, float 宽度占比, float 高度占比, FontStyle fontStyle, float 最小字体)
        {
            Control control = (Control)sender;
            float sizeFont = 计算控件字体大小(control, 宽度占比, 高度占比, 最小字体);
            control.Font = new Font("宋体", sizeFont, fontStyle, GraphicsUnit.Point, 134);
        }
        private float 计算控件字体大小(Control control, float 宽度占比, float 高度占比, float 最小字体)
        {
            int count = System.Text.Encoding.Default.GetByteCount(control.Text);
            float sizeFontW = (int)((control.Width * 宽度占比 - 1) / (count / 2f / 0.75f + 0.55) / 0.75f) * 0.75f;
            float sizeFontH = (control.Height * 高度占比) * 0.75f;
            float sizeFont = Math.Min(sizeFontW, sizeFontH);
            return Math.Max(sizeFont, 最小字体);//Math.Max最小字体保障
        }
        //菜单栏
        private void MenuStripsMain_SizeChanged(object sender, EventArgs e)
        {
            float sizeFont = 9;// 9.75  10.5 11.25 12 14.25
            if (menuStripsMain.Width >= 584 && menuStripsMain.Height >= 32 + 2)
            {
                sizeFont = 15.75f;
            }
            else if (menuStripsMain.Width >= 498 && menuStripsMain.Height >= 29 + 2)
            {
                sizeFont = 14.25f;
            }
            else if (menuStripsMain.Width >= 438 && menuStripsMain.Height >= 27 + 2)
            {
                sizeFont = 12;
            }
            else if (menuStripsMain.Width >= 412 && menuStripsMain.Height >= 11)
            {
                sizeFont = 11.25f;
            }
            else if (menuStripsMain.Width >= 398 && menuStripsMain.Height >= 10)
            {
                sizeFont = 10.5f;
            }
            else if (menuStripsMain.Width >= 384 && menuStripsMain.Height >= 9)
            {
                sizeFont = 9.75f;
            }

            menuStripsMain.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);
            buttonSkipStart.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);
            checkBoxSimulation.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);
            checkBox_KeepOK.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);
            label_runTime.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);
            label8.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtSysTimeNow.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);

            buttonSkipStart.Width = (int)(sizeFont * (5 / 0.75 + 0.5) + 1) + 16;
            buttonSkipStart.Height = (int)(sizeFont / 0.75 + 8);
        }
        //图像显示
        private void HWindowControl1_SizeChanged(object sender, EventArgs e)
        {
            //for (int i = 0; i < hWindowObjects.Count; i++)
            //{
            //    ShowImage(hWindowObjects[i], false);
            //}
            if (dataGridViewResultLog.SelectedCells.Count > 0 && dataGridViewResultLog.SelectedCells[0].RowIndex != -1)
            {
                ShowImage(null);
                ShowImage(listHObjects[dataGridViewResultLog.SelectedCells[0].RowIndex]);
            }
            else if (listHObjects.Count > 0)
            {
                ShowImage(null);
                ShowImage(listHObjects[0]);
            }
        }
        //数据结果
        private void DataGridViewResult_SizeChanged(object sender, EventArgs e)
        {
            float sizeFont = 9;// 9.75  10.5 11.25 12 14.25
            if (dataGridViewResult.Width >= 1783 && dataGridViewResult.Height >= 266)
            {
                sizeFont = 14.25f;
            }
            else if (dataGridViewResult.Width >= 1363 && dataGridViewResult.Height >= 255)
            {
                sizeFont = 12;
            }
            else if (dataGridViewResult.Width >= 1363 && dataGridViewResult.Height >= 244)
            {
                sizeFont = 11.25f;
            }
            else if (dataGridViewResult.Width >= 1174 && dataGridViewResult.Height >= 233)
            {
                sizeFont = 10.5f;
            }
            else if (dataGridViewResult.Width >= 1174 && dataGridViewResult.Height >= 222)
            {
                sizeFont = 9.75f;
            }

            int w增 = dataGridViewResult.Width - 964;
            dataGridViewResult.RowHeadersWidth = 122 + w增 / 21 + w增 % 21;
            for (int i = 0; i < 19; i++)
            {
                dataGridViewResult.Columns[i].Width = 41 + w增 / 21;
                dataGridViewResult.Columns[i].HeaderCell.Style.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//列头字体
            }
            dataGridViewResult.Columns[dataGridViewResult.Columns.Count - 1].Width = 61 + w增 / 21;
            dataGridViewResult.Columns[dataGridViewResult.Columns.Count - 1].HeaderCell.Style.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//列头字体

            dataGridViewResult.ColumnHeadersHeight = (dataGridViewResult.Height - 2) / (dataGridViewResult.Rows.Count + 1) + (dataGridViewResult.Height - 2) % (dataGridViewResult.Rows.Count + 1);
            for (int i = 0; i < dataGridViewResult.Rows.Count; i++)
            {
                dataGridViewResult.Rows[i].HeaderCell.Style.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//行头字体
                dataGridViewResult.Rows[i].Height = (dataGridViewResult.Height - 2) / (dataGridViewResult.Rows.Count + 1);
            }

            dataGridViewResult.RowsDefaultCellStyle.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//单位格字体
        }

        int dataGridViewResultLogWidth初始值;
        int[] dataGridViewResultLogColumnsWidth初始值;
        double[] dataGridViewResultLogColumnsWidth初始值占比;
        int[] dataGridViewResultLogColumnsWidth初始值排序下标;
        void 记录初始值()
        {
            dataGridViewResultLogWidth初始值 = dataGridViewResultLog.Width;
            dataGridViewResultLogColumnsWidth初始值 = new int[dataGridViewResultLog.Columns.Count];
            for (int i = 0; i < dataGridViewResultLog.Columns.Count; i++)
            {
                dataGridViewResultLogColumnsWidth初始值[i] = dataGridViewResultLog.Columns[i].Width;
            }
            int sum = dataGridViewResultLogColumnsWidth初始值.Sum();
            dataGridViewResultLogColumnsWidth初始值占比 = new double[dataGridViewResultLog.Columns.Count];
            for (int i = 0; i < dataGridViewResultLog.Columns.Count; i++)
            {
                dataGridViewResultLogColumnsWidth初始值占比[i] = dataGridViewResultLog.Columns[i].Width / (double)sum;
            }
            dataGridViewResultLogColumnsWidth初始值排序下标 = BubbleSortIndex(dataGridViewResultLogColumnsWidth初始值占比);
        }
        /// <summary>
        /// 返回原数组降序排列后的下标（冒泡排序原理）
        /// </summary>
        /// <param name="arr"></param>
        /// <returns></returns>
        int[] BubbleSortIndex(double[] arr)
        {
            int[] indexs = new int[arr.Length];
            for (int i = 0; i < indexs.Length; i++)
            {
                indexs[i] = i;
            }
            for (int i = 0; i < indexs.Length - 1; i++)
            {
                for (int j = 0; j < indexs.Length - 1 - i; j++)
                {
                    if (arr[indexs[j]] < arr[indexs[j + 1]])
                    {
                        int temp = indexs[j];
                        indexs[j] = indexs[j + 1];
                        indexs[j + 1] = temp;
                    }
                }
            }
            return indexs;
        }
        private void DataGridViewResultLog_SizeChanged(object sender, EventArgs e)
        {
            int w增 = dataGridViewResultLog.Width - dataGridViewResultLogWidth初始值;
            int[] dataGridViewResultLogColumnsWidth理论增值 = new int[dataGridViewResultLog.Columns.Count];
            for (int i = 0; i < dataGridViewResultLogColumnsWidth理论增值.Length; i++)
            {
                dataGridViewResultLogColumnsWidth理论增值[i] = (int)(w增 * dataGridViewResultLogColumnsWidth初始值占比[i]);
            }
            for (int i = 0; i < w增 - dataGridViewResultLogColumnsWidth理论增值.Sum(); i++)
            {
                dataGridViewResultLogColumnsWidth理论增值[dataGridViewResultLogColumnsWidth初始值排序下标[i]]++;
            }
            for (int i = 0; i < dataGridViewResultLogColumnsWidth理论增值.Length; i++)
            {
                dataGridViewResultLog.Columns[i].Width = dataGridViewResultLogColumnsWidth初始值[i] + dataGridViewResultLogColumnsWidth理论增值[i];
            }

            float sizeFont = 10.5f;// 9.75  10.5 11.25 12 14.25 15.75
            if (dataGridViewResultLog.Width >= 655 + 2 && dataGridViewResultLog.Height >= 176)
            {
                sizeFont = 15.75f;
            }
            else if (dataGridViewResultLog.Width >= 598 + 2 && dataGridViewResultLog.Height >= 164)
            {
                sizeFont = 14.25f;
            }
            else if (dataGridViewResultLog.Width >= 537 + 2 && dataGridViewResultLog.Height >= 158)
            {
                sizeFont = 13.5f;//cu
            }
            else if (dataGridViewResultLog.Width >= 537 + 2 && dataGridViewResultLog.Height >= 152)
            {
                sizeFont = 12.75f;
            }
            else if (dataGridViewResultLog.Width >= 482 + 2 && dataGridViewResultLog.Height >= 146)
            {
                sizeFont = 12;
            }
            else if (dataGridViewResultLog.Width >= 482 + 2 && dataGridViewResultLog.Height >= 140)
            {
                sizeFont = 11.25f;
            }

            dataGridViewResultLog.ColumnHeadersHeight = (int)(sizeFont / 0.75 + 8);//有效
            dataGridViewResultLog.ColumnHeadersDefaultCellStyle.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//列头字体(有效)

            for (int i = 0; i < dataGridViewResultLog.Rows.Count; i++)
            {
                dataGridViewResultLog.Rows[i].Height = (int)(sizeFont / 0.75 + 8);
            }
            dataGridViewResultLog.RowsDefaultCellStyle.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//单位格字体(有效)

            SetDataGridViewLogFont(sizeFont);
        }
        private void SetDataGridViewLogFont(float sizeFont)
        {
            dataGridViewLog.ColumnHeadersHeight = (int)(sizeFont / 0.75 + 8);//有效
            dataGridViewLog.ColumnHeadersDefaultCellStyle.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//列头字体(有效)

            for (int i = 0; i < dataGridViewLog.Rows.Count; i++)
            {
                dataGridViewLog.Rows[i].Height = (int)(sizeFont / 0.75 + 8);
            }
            dataGridViewLog.RowsDefaultCellStyle.Font = new Font("宋体", sizeFont, FontStyle.Regular, GraphicsUnit.Point, 134);//单位格字体(有效)

            dataGridViewLog.Columns[0].Width = (int)(sizeFont * (12 / 0.75 + 0.5) + 1) + 8;
            dataGridViewLog.Columns[1].Width = dataGridViewLog.Width - dataGridViewLog.Columns[0].Width - 21;
        }
        #endregion

        #region 功能配置变量
        bool bAutoRun = true;
        bool bEnabled2DCam = false;
        bool bEnabledDepthsCheck = false;
        bool bEnabledWidthCheck = false;
        int iVIN长度 = 0;
        bool bVIN前缀 = false;
        string VIN前缀 = string.Empty;
        bool bVIN后缀 = false;
        string VIN后缀 = string.Empty;
        bool bLDP = false;
        #endregion
        private void 功能配置()
        {
            #region 3D相机选择
            if (Reg.IsRegeditExit("CamName"))
            {
                string camName = Reg.GetRegistData("CamName");
                if (camName == "RAIVAS")
                {
                    vis.cam = new SR7Cam();
                }
                else if (camName == "KEYENCE")
                {
                    vis.cam = new LJX8Cam();
                }
                else if (camName == "SICK")
                {
                    vis.cam = new SickCam();
                }
                else if (camName == "HIK")
                {
                    vis.cam = new HikCam();
                }
                else if (camName == "LMI")
                {
                    vis.cam = new LmiCam();
                }
                else
                {
                    vis.cam = new SR7Cam();
                }
            }
            else
            {
                vis.cam = new SR7Cam();
            }
            #endregion

            #region 通信接口选择

#if 默认
            if (Reg.IsRegeditExit("IOName"))
            {
                string IOName = Reg.GetRegistData("IOName");

                if (IOName == IONameEnum.OPC.ToString())
                {
                    MessageBox.Show("默认版本不支持OPC通讯，请重新选择通信接口！", "警告", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (IOName == IONameEnum.S7.ToString())
                {
                    io = new S7plc();
                }
                else if (IOName == IONameEnum.TCP.ToString())
                {
                    io = new Tcp();
                }
                else if (IOName == IONameEnum.SharedMemory.ToString())
                {
                    io = new Mmf();
                }
                else if (IOName == IONameEnum.OmronPlc.ToString())
                {
                    io = new OmronPlc();
                }
                else if (IOName == IONameEnum.ToyotaPlc.ToString())
                {
                    io = new ToyotaPlc();
                }
                else if (IOName == IONameEnum.MelsecPlc.ToString())
                {
                    io = new MelsecPlc();
                }
                else
                {
                    io = new Mmf();
                }
            }
            else
            {
                io = new Mmf();
            }
#elif 丰田一厂
            try
            {
                io = new Opc();
            }
            catch (Exception ex)
            {
                io = null;
                MessageBox.Show("OPC软件未安装或版本不兼容！\r\n" + ex.ToString(), "警告", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
#endif

            #endregion

            #region VIN补全
            if (Reg.IsRegeditExit("Enabled_VIN_Prdfix"))
            {
                bVIN前缀 = Reg.GetRegistData("Enabled_VIN_Prdfix") == "1";
            }
            if (Reg.IsRegeditExit("VIN_Prdfix"))
            {
                VIN前缀 = Reg.GetRegistData("VIN_Prdfix");
            }
            if (Reg.IsRegeditExit("Enabled_VIN_postfix"))
            {
                bVIN后缀 = Reg.GetRegistData("Enabled_VIN_postfix") == "1";
            }
            if (Reg.IsRegeditExit("VIN_postfix"))
            {
                VIN后缀 = Reg.GetRegistData("VIN_postfix");
            }
            if (Reg.IsRegeditExit("VIN_length"))
            {
                if (int.TryParse(Reg.GetRegistData("VIN_length"), out int length))
                {
                    iVIN长度 = length;
                }
            }
            #endregion

            #region 其他配置
            if (Reg.IsRegeditExit("AutoRun"))
            {
                bAutoRun = Reg.GetRegistData("AutoRun") == "1";
            }
            else
            {
                bAutoRun = true;
            }
            if (Reg.IsRegeditExit("Enabled2DCam"))
            {
                bEnabled2DCam = Reg.GetRegistData("Enabled2DCam") == "1";
                if (bEnabled2DCam)
                {
                    try
                    {
                        if (baslerCam == null)
                        {
                            baslerCam = new BaslerCam();
                        }
                    }
                    catch (Exception ex)
                    {
                        baslerCam = null;
                        MessageBox.Show("Basler软件未安装或版本不兼容！\r\n" + ex.ToString(), "警告", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            if (Reg.IsRegeditExit("EnabledWidthCheck"))
            {
                bEnabledWidthCheck = Reg.GetRegistData("EnabledWidthCheck") == "1";
            }
            if (Reg.IsRegeditExit("EnabledDepthCheck"))
            {
                bEnabledDepthsCheck = Reg.GetRegistData("EnabledDepthCheck") == "1";
            }
            if (Reg.IsRegeditExit("LDP"))
            {
                bLDP = Reg.GetRegistData("LDP") == "1";
            }
            #endregion
        }

        void cam_ErrStr(string obj)
        {
            ShowMessage(obj, Color.Red);
        }

        private void mainForm_Load(object sender, EventArgs e)
        {
            记录初始值();
            counts = CountData.LoadCountData();
            ClearResult();
            LoadList();
            while ((DateTime.Now - formLogo.time).TotalSeconds < 0.5)
            {
                Thread.Sleep(50);
            }
            formLogo.CloseForm();
            this.Activate();
            //WindowState = FormWindowState.Maximized;
            if (bAutoRun)
            {
                btnSysStart_Click(null, null);
            }
        }

        /// <summary>在 UI 线程重建主界面结果表，按检测配置添加逐字符测量行及公差列，字符高度行紧随字符间隔。</summary>
        /// <remarks>清除表格原有列和行，并将界面状态标签恢复为待检测状态。</remarks>
        private void CreateDataGridViewTextBox()
        {
            dataGridViewResult.Columns.Clear();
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
            titles.Add("字符高度:");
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

            lblSysStatus.Text = "停止";
            lblSysStatus.BackColor = Color.Red;
            lblSysResult.Text = "--";
            lblSysResult.BackColor = Color.White;
            lblSysCurrProductID.Text = "--";
            labelVINID.Text = "--";
            lblSysCurrProductName.Text = "---";
        }
        void ClearResult()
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
            label_xAll.Text = "-----";
            label_yAll.Text = "-----";
            label_angleAll.Text = "-----";
            label_lengthAll.Text = "-----";
            label_levelness.Text = "-----";
            label_xAllRange.Text = "-----";
            label_yAllRange.Text = "-----";
            label_angleAllRange.Text = "-----";
            label_lengthAllRange.Text = "-----";
            label_levelnessRange.Text = "-----";
            label_xAll.BackColor = Color.Transparent;
            label_yAll.BackColor = Color.Transparent;
            label_angleAll.BackColor = Color.Transparent;
            label_lengthAll.BackColor = Color.Transparent;
            label_levelness.BackColor = Color.Transparent;
            ShowImage(null);
        }
        /// <summary>将逐字符测量值、判定颜色及整体结果异步显示到主界面，并在字符高度行标红超限值。</summary>
        /// <param name="data">本次检测测量值；result 不为空时必须有效，各字符数组须与判定结果长度一致。</param>
        /// <param name="result">本次判定结果，允许为空；为空时跳过测量值，仅更新公差显示。</param>
        /// <param name="gSet">本次检测所用的车型配置，不得为空，包含像素比例、公差及检测框模式。</param>
        /// <remarks>
        /// 可由检测线程调用，通过 BeginInvoke 排队更新 UI；调用方需保持输入在 UI 回调完成前有效且不被修改。
        /// 旧记录缺少高度时显示空值；独立框模式的左右字偏及其公差显示为“未检测”。
        /// </remarks>
        private void ShowResult(Data data, bResult result, GeneralSet gSet)
        {
            dataGridViewResult.BeginInvoke(new Action(() =>
            {
                try
                {
                    if (result != null)
                    {
                        for (int i = 0; i < result.Value.Length; i++)
                        {
                            int index = 0;
                            dataGridViewResult.Rows[index].Cells[i].Value = data.Value[i];
                            if (!result.Value[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;

                            index++;
                            dataGridViewResult.Rows[index].Cells[i].Value = Math.Round(data.X[i] * gSet.xScale, 2);
                            if (!result.X[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;

                            index++;
                            dataGridViewResult.Rows[index].Cells[i].Value = gSet.independentRectangles
                                ? (object)"未检测" : Math.Round(data.Y[i] * gSet.yScale, 2);
                            dataGridViewResult.Rows[index].Cells[i].Style.BackColor =
                                !gSet.independentRectangles && !result.Y[i] ? Color.Red : Color.Empty;

                            index++;
                            dataGridViewResult.Rows[index].Cells[i].Value = Math.Round(data.Angle[i] * 180 / Math.PI, 2);
                            if (!result.Angle[i]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;

                            if (i >= 1)
                            {
                                index++;
                                dataGridViewResult.Rows[index].Cells[i].Value = Math.Round(data.IntervalX[i - 1] * gSet.xScale, 2);
                                if (!result.IntervalX[i - 1]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;

                                index++;
                                dataGridViewResult.Rows[index].Cells[i].Value = Math.Round(data.IntervalY[i - 1] * gSet.yScale, 2);
                                if (!result.IntervalY[i - 1]) dataGridViewResult.Rows[index].Cells[i].Style.BackColor = Color.Red;
                            }
                            else { index++; index++; }

                            index++;
                            DataGridViewCell heightCell = dataGridViewResult.Rows[index].Cells[i];
                            double[] heights = data.CharacterHeights;
                            heightCell.Value = heights == null || i >= heights.Length ? null
                                : double.IsNaN(heights[i]) ? "未提取" : heights[i].ToString("0.00");
                            heightCell.Style.BackColor = result.CharacterHeight != null && i < result.CharacterHeight.Length
                                && !result.CharacterHeight[i] ? Color.Red : Color.Empty;

                            if (!bEnabledDepthsCheck)
                            {
                                index++;
                                dataGridViewResult.Rows[index].Cells[i].Value = Math.Round(data.Depth[i] * gSet.depthScale, 2);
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
                        label_xAll.Text = Math.Round(data.xAll * gSet.xScale, 2).ToString();
                        label_xAll.BackColor = result.xAll ? Color.Transparent : Color.Red;
                        //整体左右
                        label_yAll.Text = Math.Round(data.yAll * gSet.yScale, 2).ToString();
                        label_yAll.BackColor = result.yAll ? Color.Transparent : Color.Red;
                        //整体旋转
                        label_angleAll.Text = Math.Round(data.angleAll * 180 / Math.PI, 2).ToString();
                        label_angleAll.BackColor = result.angleAll ? Color.Transparent : Color.Red;
                        //整体长度
                        label_lengthAll.Text = Math.Round(data.lengthAll * gSet.yScale, 2).ToString();
                        label_lengthAll.BackColor = result.lengthAll ? Color.Transparent : Color.Red;
                        //整体水平度
                        label_levelness.Text = Math.Round(data.levelness * gSet.xScale, 2).ToString();
                        label_levelness.BackColor = result.levelness ? Color.Transparent : Color.Red;
                    }
                    int indexRows = 0;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = null;
                    indexRows++;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = "±" + gSet.xDeviation.ToString("0.00");
                    indexRows++;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = gSet.independentRectangles
                        ? "未检测" : "±" + gSet.yDeviation.ToString("0.00");
                    indexRows++;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = "±" + gSet.angleDeviation.ToString("0.00");
                    indexRows++;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = "±" + gSet.intervalX.ToString("0.00");
                    indexRows++;
                    dataGridViewResult.Rows[indexRows].Cells[19].Value = gSet.intervalYMin.ToString("0.0") + "~" + gSet.intervalYMax.ToString("0.0");
                    indexRows++;
                    DataGridViewCell heightRangeCell = dataGridViewResult.Rows[indexRows].Cells[19];
                    heightRangeCell.Value = "单个/起止";
                    heightRangeCell.ToolTipText = $"单个：{gSet.characterHeightMin:0.00}～{gSet.characterHeightMax:0.00} mm\r\n"
                        + $"起止：{gSet.endCharacterHeightMin:0.00}～{gSet.endCharacterHeightMax:0.00} mm";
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

        private void timer1s_Tick(object sender, EventArgs e)
        {
            txtSysTimeNow.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
        string oldText = string.Empty;
        private void timer1min_Tick(object sender, EventArgs e)
        {
            DogClass.GetInfo(777, out string dogMsg);
            this.Text = oldText + "(" + dogMsg + ")";
            if (dogMsg == "产品激活成功")
            {
                timer1min.Enabled = false;
            }
        }

        bool b = true;
        void alive_Tick(object sender, EventArgs e)
        {
            //非UI线程执行,且会并行执行
            if (b)//防止触发间隔小于执行时间造成信号紊乱与线程积累
            {
                b = false;
                if (mainThread != null && mainThread.IsAlive && io.IsOpen)
                {
                    if (Read(DO.Alive, out bool val))
                    {
                        if (val == ON)
                        {
                            Write(DO.Alive, OFF);
                        }
                        else if (val == OFF)
                        {
                            Write(DO.Alive, ON);
                        }
                    }
                }
                b = true;
            }
        }

        int nImage = 0;
        string[] strings;
        public HImage GetImages()//仿真用
        {
            if (strings == null)
            {
                strings = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory + "\\仿真图", "*.png");
            }
            int i = nImage % strings.Length;
            HImage hImage = new HImage(strings[i]);
            nImage++;
            return hImage;
        }
        private void btnSysStart_Click(object sender, EventArgs e)
        {
            RunState();
            //开启主流程
            if (mainThread == null || mainThread.ThreadState == ThreadState.Stopped)
            {
                mainThread = new Thread(MainThread);
                mainThread.Start();
                b = true;
            }
        }

        void MainThread()
        {
            wSql sql = null;
            try
            {
                #region 加载参数
                bool ready = true;

                //加载参数
                if (sqlParam.Load())
                    ShowMessage("数据库参数加载成功！");
                else
                {
                    ShowMessage("数据库参数加载失败！", Color.Red);
                    ready = false;
                }
                if (stop) return;
                //if (tcp.Load())
                //    ShowMessage("打刻机通信接口参数加载成功！");
                //else
                //{
                //    ShowMessage("打刻机通信接口参数加载失败:" + io.ErrMsg, Color.Red);
                //    ready = false;
                //}

                if (stop) return;
                if (io != null)
                {
                    if (io.Load())
                        ShowMessage("通信接口参数加载成功！");
                    else
                    {
                        ShowMessage("通信接口参数加载失败:" + io.ErrMsg, Color.Red);
                        ready = false;
                    }
                }
                else
                {
                    ShowMessage("请安装对应通信软件或重新选择通信接口！", Color.Red);
                    ready = false;
                }
                if (stop) return;
                if (cam.Load())
                    ShowMessage("3D相机参数加载成功！");
                else
                {
                    ShowMessage("3D相机参数加载失败:" + cam.ErrMsg, Color.Red);
                    ready = false;
                }
                if (stop) return;

                if (bEnabled2DCam)
                {
                    if (baslerCam != null)
                    {
                        if (baslerCam.Param.Load())
                            ShowMessage("2D相机参数加载成功！");
                        else
                        {
                            ShowMessage("2D相机参数加载失败:" + baslerCam.Param.ErrMsg, Color.Red);
                            ready = false;
                        }
                    }
                    else
                    {
                        ShowMessage("Basler软件未安装或版本不兼容！", Color.Red);
                        return;
                    }
                }

                if (stop) return;
                if (vis.Load())
                    ShowMessage("模板参数加载成功！");
                else
                {
                    ShowMessage("模板参数加载失败:" + vis.ErrMsg, Color.Red);
                    ready = false;
                }

                if (!ready)
                {
                    return;
                }
                #endregion
                if (stop) return;
                #region 连接设备
                //连接打开设备
                if (sqlParam.sqlEnable)
                {
                    try
                    {
                        sql = new wSql(sqlParam.server, sqlParam.user_id, sqlParam.password, sqlParam.database);
                        sql.Open();
                        ShowMessage("数据库连接测试成功！");
                        sql.Close();
                    }
                    catch (Exception ex)
                    {
                        ShowMessage("数据库连接测试失败！" + ex.Message, Color.Red);
                        ready = false;
                    }
                }
                if (stop) return;
                //if (tcp.Open())
                //{
                //    ShowMessage("打刻机通信接口连接成功！");
                //    if (stop) return;
                //}
                //else
                //{
                //    ShowMessage("打刻机通信接口连接失败:" + tcp.ErrMsg, Color.Red);
                //    ready = false;
                //}
                if (io.Open())
                {
                    ShowMessage("通信接口连接成功！");
                    if (stop) return;
                    //if (opc.ReadSync())
                    //{
                    //    ShowMessage("OPC信号通讯成功！");
                    //}
                    //else
                    //{
                    //    ShowMessage("OPC信号通讯失败！", Color.Red);
                    //    ready = false;
                    //}
                }
                else
                {
                    ShowMessage("通信接口连接失败:" + io.ErrMsg, Color.Red);
                    ready = false;
                }
                if (stop) return;
                if (!bSimulation)
                {
                    if (cam.Open())
                    {
                        ShowMessage("3D相机打开成功！");
                        Thread.Sleep(100);
                        if (stop) return;
                        //if (cam.InitSet())
                        //    ShowMessage("3D相机初始化设置成功！");
                        //else
                        //{
                        //    ShowMessage("3D相机初始化设置失败：" + cam.ErrMsg, Color.Red);
                        //    ready = false;
                        //}
                    }
                    else
                    {
                        ShowMessage("3D相机打开失败：" + cam.ErrMsg, Color.Red);
                        ready = false;
                    }
                }

                //ShowMessage("111！");

                if (stop) return;
                //ShowMessage("222！");

                if (bEnabled2DCam && baslerCam != null)
                {
                    if (baslerCam.Param.Enable)
                    {
                        if (baslerCam.Open())
                        {
                            ShowMessage("2D相机打开成功！");
                            if (stop) return;
                            if (baslerCam.InitSet())
                                ShowMessage("2D相机初始化设置成功！");
                            else
                            {
                                ShowMessage("2D相机初始化设置失败:" + baslerCam.ErrMsg, Color.Red);
                                ready = false;
                            }
                        }
                        else
                        {
                            ShowMessage("2D相机打开失败:" + baslerCam.ErrMsg, Color.Red);
                            ready = false;
                        }
                    }
                    else
                    {
                        ShowMessage("2D相机缘切！", Color.Yellow);
                    }
                }
                //ShowMessage("333！");

                if (!ready)
                {
                    return;
                }
                //ShowMessage("444！");

                #endregion
                if (stop) return;

                if (io is Tcp)
                {

                }
                else
                {
                    alive.Enabled = true;
                }
                //ShowMessage("555！");

                threadSaveImage = new Thread(SaveImage);
                threadSaveImage.Start();


                ShowMessage("开始循环");

                System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
                while (!stop)
                {
                    dataGridViewResultLog.Invoke(new Action(() =>
                    {
                        dataGridViewResultLog.Enabled = true;
                    }));

                    ShowMessage("运行信号复位");

                    //中断后的操作
                    if (!Write(DO.Running, OFF)) return;
                    ShowMessage("运行信号复位成功");

                    if (bEnabled2DCam && baslerCam != null)
                    {
                        if (baslerCam.Param.Enable)
                        {
                            if (task != null)
                            {
                                if (!task.IsCompleted)
                                {
                                    ShowMessage("等待上次2D相机拍照任务结束");
                                    while (!task.IsCompleted)
                                    {
                                        if (stop) return;
                                        Thread.Sleep(7);
                                    }
                                    ShowMessage("上次2D相机拍照任务已结束");
                                }
                            }
                        }
                    }

                    bool lastStartVal = false;
                    if (io is Tcp)
                    {

                    }
                    else
                    {
                        if (bLDP)
                        {
                            if (!Read(DI.Start, out lastStartVal)) return;
                        }
                    }
                    ShowMessage("输出Ready信号");

                    if (!Write(DO.Ready, ON)) return;
                    ShowMessage("输出Ready信号成功");

                    lblSysStatus.BeginInvoke(new Action(() =>
                    {
                        lblSysStatus.Text = "等待";
                        lblSysStatus.BackColor = Color.Yellow;
                    }));


                    ShowMessage("等待打刻机连接");
                    while (true)
                    {
                        if (stop) return;
                        bool val;
                        if (io.IsOpen)
                        {
                            ShowMessage("打刻机连接成功");
                            break;
                        }
                        Thread.Sleep(60);
                    }


                    ShowMessage("等待开始信号");
                    while (true)
                    {
                        if (stop) return;
                        bool val;
                        if (Read(DI.Start, out val))
                        {
                            if (val == ON && lastStartVal == OFF || bSkipStart)
                            {
                                bSkipStart = false;
                                dataGridViewResultLog.Invoke(new Action(() =>
                                {
                                    dataGridViewResultLog.Enabled = false;
                                }));
                                sw.Restart();
                                ShowMessage("收到开始信号");
                                break;
                            }
                            lastStartVal = val;
                        }
                        else
                        {
                            return;
                        }
                        Thread.Sleep(60);
                    }

                    ShowMessage("PLC 信号初始化");

                    foreach (DO item in Enum.GetValues(typeof(DO)))
                    {
#if 默认
                        if (item == DO.outVIN)
                        {
                            continue;
                        }
#endif
                        if (!bEnabled2DCam)
                        {
                            if (item == DO.Light)
                            {
                                continue;
                            }
                        }
                        if (item == DO.Alive)
                        {
                            continue;
                        }
                        if (item == DO.Ready)
                        {
                            continue;
                        }
                        if (io is Tcp)
                        {
                        }
                        else 
                        {
                            if (!Write(item, OFF)) return;
                        }
                           
                    }
                    ShowMessage("PLC 信号初始化完成");

                    dataGridViewResult.BeginInvoke(new Action(ClearResult));


                    HImage image2D = null;
                    if (bEnabled2DCam && baslerCam != null)
                    {
                        if (baslerCam.Param.Enable)
                        {
                            ShowMessage("启用2D相机异步拍照");
                            //2D拍照
                            task = System.Threading.Tasks.Task.Run(new Action(() =>
                            {
                                if (stop) return;
                                if (!Write(DO.Light, ON)) return;
                                Thread.Sleep(50);
                                if (stop) return;
                                ShowMessage("2D相机开始异步拍照");
                                System.Diagnostics.Stopwatch time = System.Diagnostics.Stopwatch.StartNew();
                                image2D = baslerCam.OneShotByGray(baslerCam.Param.LeftX, baslerCam.Param.TopY, baslerCam.Param.RightX, baslerCam.Param.DownY, baslerCam.Param.GrayMin, baslerCam.Param.GrayMax, out double outGray);
                                time.Stop();
                                if (!Write(DO.Light, OFF)) return;
                                ShowMessage("自动曝光采集时间：" + time.ElapsedMilliseconds + "ms, 区域灰度均值：" + outGray);
                            }));
                        }
                    }

                    //获取车型号
                    ushort ID = 0;
                    Car car = new Car();
                    ShowMessage("读取PLC车型");

                    if (Read(DI.CarNumber, out ID))
                    {
                        ShowMessage("收到车型号为" + ID);
#if 丰田一厂
                        string strID = Convert.ToString(ID, 16);
                        if (ushort.TryParse(strID, out ushort usID))
                        {
                            ID = usID;
                            ShowMessage("转换车型号（BCD码）为" + ID);
                        }
                        else
                        {
                            ShowMessage("转换车型号（BCD码）失败!", Color.Yellow);
                        }
#endif
                        bool isExist = false;
                        foreach (var item in vis.car.Cars.Values)
                        {
                            if (item.IDs.Contains(ID))
                            {
                                car = item;
                                isExist = true;
                                break;
                            }
                        }
                        if (!isExist)
                        {
                            ShowMessage("不存在车型" + ID, Color.Red);
                            cam.Stop();
                            continue;
                        }
                    }
                    else
                    {
                        ShowMessage("读取车型号失败!", Color.Red);
                        return;
                    }

                    //获取连番号
                    string VINID = "000";

                    ShowMessage("开启自动清理数据线程。");

                    carGlobal = car;
                    threadDelImage = new Thread(DeleteOldFilesTimer_Elapsed);
                    threadDelImage.Start();


#if 默认

#elif 丰田一厂
                    if (Read(DI.VINID, out VINID))
                    {
                        ShowMessage("收到连番号为" + VINID);
                        if (int.TryParse(VINID, out int vinid))
                        {
                            VINID = Convert.ToString(vinid, 16);
                            while (VINID.Length < 3)
                            {
                                VINID = "0" + VINID;//补零
                            }
                            ShowMessage("转换连番号（BCD码）为" + VINID);
                        }
                        else
                        {
                            ShowMessage("转换连番号（BCD码）失败!", Color.Yellow);
                        }
                    }
                    else
                    {
                        return;
                    }
#endif



                    //获取车架号
                    string inVIN = "";
#if 默认
                    if (Read(DI.inVIN, out string in_VIN))
                    {
                        inVIN = in_VIN.ToString();
                    }
                    else
                    {
                        ShowMessage("读取车架号失败!", Color.Red);
                        return;
                    }

                    //获取连番号
                    if (Read(DI.VINID, out string VIN_ID))
                    {
                        VINID = VIN_ID.ToString();
                    }
                    else
                    {
                        ShowMessage("读取连番号失败!", Color.Red);
                        return;
                    }


#elif 丰田一厂
                    int VIN0 = (int)DI.VIN0;
                    for (int i = 0; i < 19; i++)
                    {
                        string val;
                        if (Read((DI)(VIN0 + i), out val))
                        {
                            if (val == "0")
                            {
                                inVIN += " ";
                            }
                            else
                            {
                                inVIN += Convert.ToChar(Convert.ToUInt16(val));
                            }
                        }
                        else
                        {
                            return;
                        }
                    }
#endif
                    ShowMessage("收到车架号为" + inVIN);
                    int endIndex = inVIN.IndexOf('\0');
                    if (endIndex > 0) inVIN = inVIN.Substring(0, endIndex);
                    if (inVIN.Length >= iVIN长度)
                    {
                        if (bVIN前缀) inVIN = VIN前缀 + inVIN;
                        if (bVIN后缀) inVIN = inVIN + VIN后缀;
                    }
                    ShowMessage("车架号转换为" + inVIN);

                    if (!bSimulation)
                    {
                        if (!cam.IsExistParamName(car.CamParamName))
                        {
                            ShowMessage($"相机参数{car.CamParamName}不存在：", Color.Red);
                            return;
                        }
                        cam.ParamName = car.CamParamName;
                        if (!cam.Start())
                        {
                            ShowMessage("3D相机开始失败:" + cam.ErrMsg, Color.Red);
                            return;
                        }
                    }

                    if (stop) return;

                    //显示
                    lblSysStatus.BeginInvoke(new Action(() =>
                    {
                        lblSysStatus.Text = "运行";
                        lblSysStatus.BackColor = Color.Green;
                        lblSysResult.Text = "--";
                        lblSysResult.BackColor = Color.White;
                        lblSysCurrProductID.Text = ID.ToString();
                        lblSysCurrProductName.Text = car.Name;
                        labelVINID.Text = VINID;
                    }));
                    if (!counts.ContainsKey(car.Name)) counts.Add(car.Name, new Count(car.Name));
                    ShowCount(car.Name);
                    if (stop) return;

                    if (bEnabled2DCam && baslerCam != null)
                    {
                        if (baslerCam.Param.Enable)
                        {
                            if (!task.IsCompleted)
                            {
                                ShowMessage("等待2D相机采集完成");
                                while (!task.IsCompleted)
                                {
                                    if (stop) return;

                                    Thread.Sleep(7);
                                }
                                if (task.IsFaulted)
                                {
                                    string msg = "";
                                    msg = task.Exception?.ToString();
                                    ShowMessage("2D相机采集异常：" + msg);
                                }
                                else if (task.IsCanceled)
                                {
                                    ShowMessage("2D相机采集任务被取消");
                                }
                                else
                                {
                                    ShowMessage("2D相机采集完成");
                                }
                            }
                        }
                    }

                    if (!Write(DO.Running, ON)) return;
                    if (!Write(DO.Ready, OFF)) return;

                    bool bAbort = false;

                    if (!bSimulation)
                    {
                        long a = sw.ElapsedMilliseconds;
                        ShowMessage("等待3D相机采集完成");
                        while (true)
                        {
                            if (stop) return;
                            bool val;
                            if (Read(DI.Abort, out val))
                            {
                                if (val == ON)
                                {
                                    ShowMessage("收到Abort信号,循环重新开始", Color.Yellow);
                                    bAbort = true;
                                    cam.Stop();
                                    break;
                                }
                            }
                            else
                            {
                                return;
                            }
                            if (cam.CamFinish == 1)
                            {
                                ShowMessage($"3D相机采集完成，采集耗时：{sw.ElapsedMilliseconds - a}ms");
                                break;
                            }
                            else if (cam.CamFinish < 0)
                            {
                                ShowMessage("3D相机采集失败！(错误代码：" + cam.CamFinish + ")", Color.Red);
                                ///////////////////////////////////////////
                                break;
                            }
                            Thread.Sleep(7);
                        }
                        if (stop) return;
                        if (bAbort) continue;
                    }

                    HImage ho_ImageGray = null;
                    bool bImageGray = false;
                    if (!bSimulation && cam.IsOutPutGray && cam.CamFinish == 1)
                    {
                        ho_ImageGray = cam.GetGrayHImage(0);
                    }

                    if (!bSimulation && cam.CamFinish == 1 && cam.IsTwo)
                    {
                        ShowMessage("等待拼接完成");
                        while (true)
                        {
                            if (stop) return;
                            bool val;
                            if (Read(DI.Abort, out val))
                            {
                                if (val == ON)
                                {
                                    ShowMessage("收到Abort信号,循环重新开始", Color.Yellow);
                                    bAbort = true;
                                    break;
                                }
                            }
                            else
                            {
                                return;
                            }
                            if (cam.ImageFinish == 1)
                            {
                                ShowMessage("拼接完成，开始处理");
                                break;
                            }
                            else if (cam.ImageFinish == -1)
                            {
                                ShowMessage("拼接失败！", Color.Red);
                                ///////////////////////////////////////////
                                break;
                            }
                            Thread.Sleep(7);
                        }
                        if (stop) return;
                        if (bAbort) continue;
                    }

                    bool succeed = false;
                    HImage ho_Image = null;
                    Data data = null;
                    bResult boolResult = null;
                    HImage imageAdjust = null;
                    Dictionary<string, HRegion[]> regionDefects = null;
                    DepthInform[] depthInforms = null;
                    WidthInform[] widthInforms = null;
                    if (bSimulation || cam.ImageFinish == 1 || !cam.IsTwo)
                    {
                        try
                        {
                            ho_Image = bSimulation ? GetImages() : cam.IsTwo ? cam.GetMergeHeightHImage() : cam.GetHeightHImage(0);
                            data = vis.RunAll(ho_Image, vis.sets[car.Name], out imageAdjust, out regionDefects, out depthInforms, out widthInforms);
                            boolResult = vis.GetResult(data, vis.sets[car.Name].gSet, inVIN);

                            succeed = true;
                        }
                        catch (Exception ex)
                        {
                            succeed = false;
                            ShowMessage(ex.ToString(), Color.Red);
                        }
                    }

                    if (stop) return;
                    bool appResult = boolResult == null ? false : boolResult.Result;//软件检测结果
                    if (succeed)
                    {
                        ShowMessage("处理完成,正在写入结果");
#if 默认
                        string writeString = "";
                        for (int i = 0; i < data.Value.Length; i++)
                        {
                            if (data.Value[i] != null && data.Value[i] != "")
                            {
                                writeString += data.Value[i];
                            }
                            else
                            {
                                writeString += " ";
                            }
                        }
                        Write(DO.outVIN, writeString);
                        ShowMessage("写入字符为" + writeString);
#elif 丰田一厂
                        int char0 = (int)DO.Char0;
                        for (int i = 0; i < boolResult.Value.Length; i++)
                        {
                            if (data.Value[i] != null && data.Value[i] != "")
                            {
                                string sendNum = Convert.ToInt16(Convert.ToChar(data.Value[i])).ToString();
                                //if (data.Value[i] == "~")
                                //{
                                //    sendNum = Convert.ToInt16(Convert.ToChar("-")).ToString();
                                //}
                                if ((boolResult.iResult >> i) % 2 == 0)
                                {
                                    sendNum = "0";
                                }
                                if (!Write((DO)(char0 + i), sendNum)) return;
                            }
                            else
                            {
                                if (!Write((DO)(char0 + i), "0")) return;
                            }
                        }
                        if (!Write(DO.OcrSListL, ((short)boolResult.iResult).ToString())) return;
                        if (!Write(DO.OcrSListH, ((short)(boolResult.iResult >> 16)).ToString())) return;
#endif
                    }
                    else
                    {
                        ShowMessage("跳过处理,正在写入结果");
#if 默认
                        Write(DO.outVIN, "");//""or"                 "
#elif 丰田一厂
                        int char0 = (int)DO.Char0;
                        for (int i = 0; i < 19; i++)
                        {
                            string sendNum = "0";
                            if (!Write((DO)(char0 + i), sendNum)) return;
                        }
                        if (!Write(DO.OcrSListL, "0")) return;
                        if (!Write(DO.OcrSListH, "0")) return;
#endif
                    }
#if 默认
                    if (bKeepOK)
                    {
                        if (io is Tcp)
                        {
                            Dictionary<string, object> result_data = new Dictionary<string, object>();
                            result_data["code"] = 0;
                            result_data["msg"] = "OK";
                            result_data["vin"] = inVIN;
                            result_data["result"] = "OK";

                            string json = JsonConvert.SerializeObject(result_data);
                            Write(DO.Result, json);

                        }
                        else
                        {
                            Write(DO.Result, ON);

                        }
                        ShowMessage("屏蔽报警，写入结果为True");
                    }
                    else
                    {
                        if (io is Tcp)
                        {
                            Dictionary<string, object> result_data = new Dictionary<string, object>();
                            result_data["code"] = 0;
                            result_data["msg"] = "OK";
                            result_data["vin"] = inVIN;
                            result_data["result"] = appResult ? "OK" : "NG";
                            string json = JsonConvert.SerializeObject(result_data);
                            Write(DO.Result, json);

                        }
                        else
                        {
                            Write(DO.Result, appResult ? ON : OFF);

                        }
                       
                        ShowMessage("写入结果为" + appResult);
                    }
#elif 丰田一厂
                    //无法屏蔽
#endif

                    ShowMessage("软件检测结果为" + appResult);
                    if (!Write(DO.IsRead, ON)) return;
                    ShowMessage($"结果写入完成，输出可读信号,检测总耗时：{sw.ElapsedMilliseconds}ms");

#if 默认

#elif 丰田一厂
                    //反向解析写入字符
                    char[] readChar = new char[19];
                    string readString = "";
                    for (int i = 0; i < readChar.Length; i++)
                    {
                        string val;
                        if (Read((DO)((int)DO.Char0 + i), out val))
                        {
                            readChar[i] = Convert.ToChar(Convert.ToUInt16(val));
                        }
                        else
                        {
                            return;
                        }
                        readString += readChar[i];
                    }
                    ShowMessage("写入字符为" + readString);
#endif

                    if (succeed)
                    {
                        try
                        {
                            //显示结果
                            ShowResult(data, boolResult, vis.sets[car.Name].gSet);
                            ShowImage(imageAdjust);
                            if (data != null)//显示缺陷
                            {
                                foreach (var item in data.DefectResults.Keys)
                                {
                                    HalconWindow.SetColor(vis.sets[car.Name].Defects[item].generalDefect.color);
                                    for (int i = 0; i < data.DefectResults[item].Length; i++)
                                    {
                                        if (!data.DefectResults[item][i] && regionDefects[item][i] != null)
                                        {
                                            HalconWindow.SetDraw("fill");
                                            ShowImage(regionDefects[item][i]);
                                        }
                                    }
                                }
                            }
                            if (boolResult != null)//显示槽深结果
                            {
                                for (int i = 0; i < boolResult.DepthMin.Length; i++)
                                {
                                    if (!boolResult.DepthMin[i] || !boolResult.DepthMax[i])
                                    {
                                        vis.ShowDepthInforms(HalconWindow, depthInforms[i], vis.sets[car.Name].gSet.depthsMin, vis.sets[car.Name].gSet.depthsMax);
                                    }
                                }
                            }
                            if (boolResult != null)//显示槽宽结果
                            {
                                for (int i = 0; i < boolResult.WidthMin.Length; i++)
                                {
                                    if (!boolResult.WidthMin[i] || !boolResult.WidthMax[i])
                                    {
                                        vis.ShowWidthInforms(HalconWindow, widthInforms[i], vis.sets[car.Name].gSet.widthMin, vis.sets[car.Name].gSet.widthMax);
                                    }
                                }
                            }
                            //显示基准方框
                            if (vis._rectangles != null)
                            {
                                HalconWindow.SetColor("cadet blue");
                                HalconWindow.SetDraw("margin");
                                for (int i = 0; i < vis._rectangles.Length; i++)
                                {
                                    ShowImage(vis._rectangles[i]);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ShowMessage(ex.ToString(), Color.Red);
                        }
                    }
                    else
                    {
                        HImage imageColor = ComCamFun.GrayHImageToColorHImage(vis._imageRun);
                        ShowImage(imageColor);
                        imageColor?.Dispose();
                    }

                    bool plcResult = true;//plc字符比对结果
#if 默认

#elif 丰田一厂
                    //if (appResult)
                    {
                        ShowMessage("等待plc字符比对完成信号");
                        while (true)
                        {
                            if (stop) return;
                            if (Read(DI.GetResult, out bool val))
                            {
                                if (val == ON)
                                {
                                    ShowMessage("收到plc字符比对完成信号");
                                    if (!io.Read(DI.OcrJudgeResult, out val)) return;
                                    plcResult = val == ON;
                                    ShowMessage("plc字符比对结果为" + plcResult);
                                    break;
                                }
                            }
                            else
                            {
                                return;
                            }
                            if (Read(DI.Abort, out val))
                            {
                                if (val == ON)
                                {
                                    ShowMessage("收到Abort信号,循环重新开始", Color.Yellow);
                                    bAbort = true;
                                    break;
                                }
                            }
                            else
                            {
                                return;
                            }
                            Thread.Sleep(7);
                        }
                    }
                    if (bAbort) continue;
#endif
                    DateTime now = DateTime.Now;

                    bool Result = appResult && plcResult;
                    lblSysStatus.BeginInvoke(new Action(() =>
                    {
                        lblSysResult.Text = Result ? "OK" : "NG";
                        lblSysResult.BackColor = Result ? Color.Green : Color.Red;
                        lblSysStatus.Text = "完成";
                        lblSysStatus.BackColor = Color.White;
                    }));
                    needSave = false;//关闭让存数据函数先跳出，优先更新数据
                    lock (lockSaveList)
                    {
                        if (Result) counts[car.Name].OKCount++; else counts[car.Name].NGCount++;
                        counts[car.Name].TotalCount++;
                    }
                    ShowCount(car.Name);
                    ShowResultLog(now, ID.ToString(), VINID, inVIN, Result, data, boolResult, vis.sets[car.Name].gSet);
                    needSave = true;

                    if (!Write(DO.Running, OFF)) return;
                    sw.Stop();
                    label_runTime.BeginInvoke(new Action(() => { label_runTime.Text = sw.ElapsedMilliseconds.ToString() + "ms"; }));
                    ShowMessage("运行完成");

                    //将文件名中不能出发的字符替换掉
                    string nameInVIN = inVIN;
                    var chars = Path.GetInvalidFileNameChars();
                    foreach (var item in chars)
                    {
                        nameInVIN = nameInVIN.Replace(item, '_');
                    }

                    if (bEnabled2DCam && baslerCam != null)
                    {
                        if (baslerCam.Param.Enable)
                        {
                            //保存2D图片
                            try
                            {
                                string path = vis.sets[car.Name].gSet.imagePath + "\\" + car.Name + "\\2D\\";
                                Directory.CreateDirectory(path);
                                string time = now.ToString("yyyy-MM-dd HH_mm_ss ");
                                string filePath = path + time + VINID + " " + nameInVIN + baslerCam.Param.ImageFormat;

                                lock (lockSaveImage)
                                {
                                    if (ListImageKeys.Count < 30)
                                    {
                                        ListImageKeys.Add(filePath);
                                        DicImages.Add(filePath, image2D);
                                    }
                                    else
                                    {
                                        ShowMessage($"内存中有{ListImageKeys.Count}张png图未存进硬盘，跳过本次存图", Color.Yellow);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                ShowMessage(ex.ToString(), Color.Red);
                            }
                        }
                    }

                    //保存数据
                    if (succeed)
                    {
                        try
                        {
                            if (sqlParam.sqlEnable || sqlParam.csvEnable)
                            {
                                string day = now.ToString("yyyy-MM-dd");
                                string time = now.ToString("HH:mm:ss");
                                GeneralSet gSet = vis.sets[car.Name].gSet;

                                if (sqlParam.sqlEnable)
                                {
                                    sql.Open();
                                    sql.BeginTransaction();
                                    try
                                    {
                                        Dictionary<string, string> values = new Dictionary<string, string>();
                                        string timing = day + " " + time;
                                        values.Add("时间", timing);
                                        values.Add("连番", VINID);
                                        values.Add("车架号", inVIN);
                                        values.Add("车种", ID.ToString());
                                        values.Add("车种名称", car.Name.Length <= 16 ? car.Name : car.Name.Substring(0, 16));
                                        values.Add("整体上下", Math.Round(data.xAll * gSet.xScale, 2).ToString("0.00"));
                                        values.Add("整体左右", Math.Round(data.yAll * gSet.yScale, 2).ToString("0.00"));
                                        values.Add("整体旋转", Math.Round(data.angleAll * 180 / Math.PI, 2).ToString("0.00"));
                                        values.Add("整体长度", Math.Round(data.lengthAll * gSet.yScale, 2).ToString("0.00"));
                                        values.Add("整体水平度", Math.Round(data.levelness * gSet.xScale, 2).ToString("0.00"));
                                        values.Add("整体结果", appResult && plcResult ? "1" : "0");
                                        for (int i = 0; i < data.Value.Length; i++)
                                        {
                                            values.Add($"字符{i + 1}", data.Value[i]);
                                            values.Add($"字偏上下{i + 1}", Math.Round(data.X[i] * gSet.xScale, 2).ToString("0.00"));
                                            values.Add($"字偏左右{i + 1}", Math.Round(data.Y[i] * gSet.yScale, 2).ToString("0.00"));
                                            values.Add($"字偏旋转{i + 1}", Math.Round(data.Angle[i] * 180 / Math.PI, 2).ToString("0.00"));
                                            if (i != 0)
                                            {
                                                values.Add($"高低偏差{i + 1}", Math.Round(data.IntervalX[i - 1] * gSet.xScale, 2).ToString("0.00"));
                                                values.Add($"字符间隔{i + 1}", Math.Round(data.IntervalY[i - 1] * gSet.yScale, 2).ToString("0.00"));
                                            }
                                            values.Add($"深度{i + 1}", Math.Round(data.Depth[i] * gSet.depthScale, 2).ToString("0.00"));
                                            values.Add($"槽深最小{i + 1}", Math.Round(data.DepthMin[i], 2).ToString("0.00"));
                                            values.Add($"槽深最大{i + 1}", Math.Round(data.DepthMax[i], 2).ToString("0.00"));
                                            values.Add($"槽宽最小{i + 1}", Math.Round(data.WidthMin[i], 2).ToString("0.00"));
                                            values.Add($"槽宽最大{i + 1}", Math.Round(data.WidthMax[i], 2).ToString("0.00"));
                                            values.Add($"缺陷{i + 1}", boolResult.DefectResult[i] ? "1" : "0");
                                        }
                                        //公差
                                        values.Add("整体上下公差", gSet.xAllDeviation.ToString("0.00"));
                                        values.Add("整体左右公差", gSet.yAllDeviation.ToString("0.00"));
                                        values.Add("整体旋转公差", gSet.angleAllDeviation.ToString("0.00"));
                                        values.Add("整体长度下限", gSet.lengthMin.ToString("0.00"));
                                        values.Add("整体长度上限", gSet.lengthMax.ToString("0.00"));
                                        values.Add("整体水平度公差", gSet.levelness.ToString("0.00"));
                                        values.Add("字偏上下公差", gSet.xDeviation.ToString("0.00"));
                                        values.Add("字偏左右公差", gSet.yDeviation.ToString("0.00"));
                                        values.Add("字偏旋转公差", gSet.angleDeviation.ToString("0.00"));
                                        values.Add("高低偏差公差", gSet.intervalX.ToString("0.00"));
                                        values.Add("字符间隔下限", gSet.intervalYMin.ToString("0.00"));
                                        values.Add("字符间隔上限", gSet.intervalYMax.ToString("0.00"));
                                        values.Add("深度下限", gSet.depthMin.ToString("0.00"));
                                        values.Add("深度上限", gSet.depthMax.ToString("0.00"));
                                        values.Add("槽深下限", gSet.depthsMin.ToString("0.00"));
                                        values.Add("槽深上限", gSet.depthsMax.ToString("0.00"));
                                        values.Add("槽宽下限", gSet.widthMin.ToString("0.00"));
                                        values.Add("槽宽上限", gSet.widthMax.ToString("0.00"));

                                        int r = sql.InsertRow(sqlParam.database + ".cardata", values);
                                        sql.Commit();
                                    }
                                    catch (Exception ex)
                                    {
                                        sql.Rollback();
                                        ShowMessage(ex.ToString(), Color.Red);
                                    }
                                    sql.Close();
                                }

                                if (sqlParam.csvEnable)
                                {
                                    string str = $"{time},{car.Name},{VINID},{inVIN},{data.xAll * gSet.xScale:0.00},{data.yAll * gSet.yScale:0.00},{data.angleAll * 180 / Math.PI:0.00},{data.lengthAll * gSet.yScale:0.00},{data.levelness * gSet.xScale:0.00},{appResult && plcResult}";
                                    for (int i = 0; i < data.Value.Length; i++)
                                    {
                                        if (i > 0)
                                        {
                                            str += $",{data.Value[i]},{data.X[i] * gSet.xScale:0.00},{data.Y[i] * gSet.yScale:0.00},{data.Angle[i] * 180 / Math.PI:0.00},{data.IntervalX[i - 1] * gSet.yScale:0.00},{data.IntervalY[i - 1] * gSet.yScale:0.00},{data.Depth[i] * gSet.depthScale:0.00},{boolResult.DefectResult[i]}";
                                        }
                                        else
                                        {
                                            str += $",{data.Value[i]},{data.X[i] * gSet.xScale:0.00},{data.Y[i] * gSet.yScale:0.00},{data.Angle[i] * 180 / Math.PI:0.00},,,{data.Depth[i] * gSet.depthScale:0.00},{boolResult.DefectResult[i]}";
                                        }
                                    }
                                    str += "," + (data.xAll * gSet.xScale).ToString("0.00") + "," + (data.yAll * gSet.yScale).ToString("0.00") + "," + (data.angleAll * 180 / Math.PI).ToString("0.00") + "," + (data.lengthAll * gSet.yScale).ToString("0.00");

                                    lock (lockSaveImage)
                                    {
                                        if (ListCSVpaths.Count < 30)
                                        {
                                            string path = "Data\\Result\\" + day + ".csv";
                                            ListCSVpaths.Add(path);
                                            ListCSVstrings.Add(str);
                                        }
                                        else
                                        {
                                            ShowMessage($"内存中有{ListCSVpaths.Count}条CSV信息未写入硬盘，跳过本次写入", Color.Yellow);
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ShowMessage(ex.ToString(), Color.Red);
                        }
                    }

                    if (!bSimulation)
                    {
                        //保存3D图片
                        try
                        {
                            if (appResult && plcResult)
                            {
                                string path = vis.sets[car.Name].gSet.imagePath + "\\" + car.Name + "\\3D\\OK\\";
                                //Directory.CreateDirectory(path);
                                string time = now.ToString("yyyy-MM-dd HH_mm_ss ");
                                if (vis.sets[car.Name].gSet.saveOKimage)
                                {
                                    string filePath = path + time + VINID + " " + nameInVIN + ".png";
                                    if ((!cam.IsTwo && cam.CamFinish == 1) || cam.ImageFinish == 1)
                                    {
                                        lock (lockSaveImage)
                                        {
                                            if (ListImageKeys.Count < 30)
                                            {
                                                ListImageKeys.Add(filePath);
                                                DicImages.Add(filePath, ho_Image);
                                            }
                                            else
                                            {
                                                ShowMessage($"内存中有{ListImageKeys.Count}张png图未存进硬盘，跳过本次存图", Color.Yellow);
                                            }
                                        }
                                    }
                                }
                                if (vis.sets[car.Name].gSet.saveOKimageData && cam.CamFinish == 1)
                                {
                                    lock (lockSaveImage)
                                    {
                                        if (ListInt32ImageKeys.Count < 30)
                                        {
                                            ListInt32ImageKeys.Add(path + time + nameInVIN + ".intZipA");
                                            DicInt32Images.Add(path + time + nameInVIN + ".intZipA", new Int32Image(cam.ImageWidth, cam.ImageHeight, cam.XInterval, cam.YInterval, cam.DepthKen, cam.GetHeightImage(0)));
                                            if (cam.IsTwo)
                                            {
                                                ListInt32ImageKeys.Add(path + time + nameInVIN + ".intZipB");
                                                DicInt32Images.Add(path + time + nameInVIN + ".intZipB", new Int32Image(cam.ImageWidth, cam.ImageHeight, cam.XInterval, cam.YInterval, cam.DepthKen, cam.GetHeightImage(1)));
                                            }
                                        }
                                        else
                                        {
                                            ShowMessage($"内存中有{ListInt32ImageKeys.Count}张int图未存进硬盘，跳过本次存图", Color.Yellow);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                string path = vis.sets[car.Name].gSet.imagePath + "\\" + car.Name + "\\3D\\NG\\";
                                //Directory.CreateDirectory(path);
                                string time = now.ToString("yyyy-MM-dd HH_mm_ss ");
                                if (vis.sets[car.Name].gSet.saveNGimage)
                                {
                                    string filePath = path + time + VINID + " " + nameInVIN + ".png";
                                    if ((!cam.IsTwo && cam.CamFinish == 1) || cam.ImageFinish == 1)
                                    {
                                        lock (lockSaveImage)
                                        {
                                            if (ListImageKeys.Count < 30)
                                            {
                                                ListImageKeys.Add(filePath);
                                                DicImages.Add(filePath, ho_Image);
                                            }
                                            else
                                            {
                                                ShowMessage($"内存中有{ListImageKeys.Count}张png图未存进硬盘，跳过本次存图", Color.Yellow);
                                            }
                                        }
                                    }
                                }
                                if (vis.sets[car.Name].gSet.saveNGimageData && cam.CamFinish == 1)
                                {
                                    lock (lockSaveImage)
                                    {
                                        if (ListInt32ImageKeys.Count < 30)
                                        {
                                            ListInt32ImageKeys.Add(path + time + nameInVIN + ".intZipA");
                                            DicInt32Images.Add(path + time + nameInVIN + ".intZipA", new Int32Image(cam.ImageWidth, cam.ImageHeight, cam.XInterval, cam.YInterval, cam.DepthKen, cam.GetHeightImage(0)));
                                            if (cam.IsTwo)
                                            {
                                                ListInt32ImageKeys.Add(path + time + nameInVIN + ".intZipB");
                                                DicInt32Images.Add(path + time + nameInVIN + ".intZipB", new Int32Image(cam.ImageWidth, cam.ImageHeight, cam.XInterval, cam.YInterval, cam.DepthKen, cam.GetHeightImage(1)));
                                            }
                                        }
                                        else
                                        {
                                            ShowMessage($"内存中有{ListInt32ImageKeys.Count}张int图未存进硬盘，跳过本次存图", Color.Yellow);
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ShowMessage(ex.ToString(), Color.Red);
                        }

                        //保存Gray图片
                        try
                        {
                            if (cam.IsOutPutGray)
                            {
                                if (bImageGray)
                                {
                                    string path = vis.sets[car.Name].gSet.imagePath + "\\" + car.Name + "\\3D\\Gray_OK\\";
                                    //Directory.CreateDirectory(path);
                                    string time = now.ToString("yyyy-MM-dd HH_mm_ss ");
                                    if (vis.sets[car.Name].gSet.saveOKimageGray)
                                    {
                                        string filePath = path + time + VINID + " " + nameInVIN + ".png";
                                        if (cam.IsOutPutGray && cam.CamFinish == 1)
                                        {
                                            //ho_ImageGray?.WriteImage("png 1", 0, filePath);
                                            lock (lockSaveImage)
                                            {
                                                if (ListImageKeys.Count < 30)
                                                {
                                                    ListImageKeys.Add(filePath);
                                                    DicImages.Add(filePath, ho_ImageGray);
                                                }
                                                else
                                                {
                                                    ShowMessage($"内存中有{ListImageKeys.Count}张png图未存进硬盘，跳过本次存图", Color.Yellow);
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    string path = vis.sets[car.Name].gSet.imagePath + "\\" + car.Name + "\\3D\\Gray_NG\\";
                                    //Directory.CreateDirectory(path);
                                    string time = now.ToString("yyyy-MM-dd HH_mm_ss ");
                                    if (vis.sets[car.Name].gSet.saveNGimageGray)
                                    {
                                        string filePath = path + time + VINID + " " + nameInVIN + ".png";
                                        if (cam.IsOutPutGray && cam.CamFinish == 1)
                                        {
                                            //ho_ImageGray?.WriteImage("png 1", 0, filePath);
                                            lock (lockSaveImage)
                                            {
                                                if (ListImageKeys.Count < 30)
                                                {
                                                    ListImageKeys.Add(filePath);
                                                    DicImages.Add(filePath, ho_ImageGray);
                                                }
                                                else
                                                {
                                                    ShowMessage($"内存中有{ListImageKeys.Count}张png图未存进硬盘，跳过本次存图", Color.Yellow);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ShowMessage(ex.ToString(), Color.Red);
                        }
                    }

                    vis.ClearHImageMemory();
                    //image2D?.Dispose();//存图逻辑修改，不能释放
                    //ho_Image?.Dispose();
                    //ho_ImageGray?.Dispose();
                    GC.Collect();
                }
            }
            catch (Exception ex)
            {
                ShowMessage(ex.ToString(), Color.Red);
            }
            finally
            {
                stop = true;
                alive.Enabled = false;
                ShowMessage("等待自动保存数据线程结束。");

                threadSaveImage?.Join();

                ShowMessage("等待自动清理数据线程结束。");

                threadDelImage?.Join();

                //try
                //{
                //    //清除结果输出
                //    if (tcp != null && tcp.IsOpen)
                //    {

                //    }
                //    tcp?.Close();
                //}
                //catch { }

                try
                {
                    //清除结果输出
                    if (io != null && io.IsOpen)
                    {
                        foreach (DO item in Enum.GetValues(typeof(DO)))
                        {
                           

                            if (item == DO.Alive)
                            {
                                continue;
                            }

                            if (io is Tcp)
                            {
                            }
                            else
                            {
                                if (!Write(item, OFF))
                                {
                                    break;
                                }
                            }
                        }
                    }
                    io?.Close();
                }
                catch { }

                if (sqlParam.sqlEnable)
                {
                    sql?.Close();
                }

                if (bEnabled2DCam && baslerCam != null)
                {
                    if (baslerCam.Param.Enable)
                    {
                        task?.Wait();
                        baslerCam.Close();
                    }
                }

                if (!bSimulation)
                {
                    cam.Stop();
                    cam.Close();
                }
                vis.ClearHalconAllMemory();
                try
                {
                    lblSysStatus.BeginInvoke(new Action(() =>
                    {
                        lblSysStatus.Text = "停止";
                        lblSysStatus.BackColor = Color.Red;
                        dataGridViewResultLog.Enabled = true;
                    }));
                    StopState();
                }
                catch { }
                GC.Collect();
            }
        }

        #region 存储
        object lockSaveImage = new object();
        List<string> ListImageKeys = new List<string>();
        Dictionary<string, HImage> DicImages = new Dictionary<string, HImage>();
        List<string> ListInt32ImageKeys = new List<string>();
        Dictionary<string, Int32Image> DicInt32Images = new Dictionary<string, Int32Image>();
        List<string> ListCSVpaths = new List<string>();
        List<string> ListCSVstrings = new List<string>();
        Thread threadSaveImage = null;
        bool needSave = false;
        object lockSaveList = new object();

        private object lockDelObj = new object();
        Thread threadDelImage = null;


        private string DelFilePath = "";
        private int saveTime = 30;
        private Car carGlobal;

        private void DeleteOldFiles()
        {
            while (!stop)
            {
                DateTime now = DateTime.Now;
                bool isExactHour = now.Minute == 0 && now.Second == 0;
                //bool isExactHour = true;

                //判断是否整点
                if (isExactHour)
                {
                    lock (lockDelObj) // 防止并发执行
                    {
                        try
                        {
                            string targetPath = DelFilePath;

                            if (!Directory.Exists(targetPath) || targetPath == "")
                            {
                                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 路径不存在: {targetPath}");
                                return;
                            }

                            string[] files = Directory.GetFiles(targetPath, "*.*", SearchOption.AllDirectories);
                            DateTime threshold = DateTime.Now.AddDays(-saveTime);
                            int deletedCount = 0;
                            int errorCount = 0;

                            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 开始扫描文件，共 {files.Length} 个文件...");

                            foreach (string file in files)
                            {
                                try
                                {
                                    DateTime createTime = File.GetCreationTime(file);

                                    if (createTime < threshold)
                                    {
                                        File.Delete(file);
                                        deletedCount++;
                                        Console.WriteLine($"  删除: {Path.GetFileName(file)} (创建时间: {createTime:yyyy-MM-dd})");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    errorCount++;
                                    Console.WriteLine($"  错误: {Path.GetFileName(file)} - {ex.Message}");
                                }
                            }

                            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 完成! 删除: {deletedCount} 个文件, 错误: {errorCount} 个");
                            Console.WriteLine();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 执行失败: {ex.Message}");
                        }
                    }

                }

                Thread.Sleep(100);
            }
        }

        private void DeleteOldFilesTimer_Elapsed()
        {
            DelFilePath = vis.sets[carGlobal.Name].gSet.imagePath;
            saveTime = vis.sets[carGlobal.Name].gSet.saveLimitTime;


            //DelFilePath = "test";
            //saveTime = 1;

            // 直接使用成员变量
            DeleteOldFiles();
        }

        void SaveImage()
        {
            System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
            while (!stop)
            {
                if (ListImageKeys.Count > 0)
                {
                    var path = ListImageKeys[0];

                    stopwatch.Restart();
                    bool bCreate = true;
                    try
                    {
                        string dir = Path.GetDirectoryName(path);
                        if (!Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                            ShowMessage("创建文件夹" + dir);
                        }
                    }
                    catch (Exception ex)
                    {
                        bCreate = false;
                        ShowMessage(ex.ToString(), Color.Red);
                    }
                    stopwatch.Stop();
                    long aTime = stopwatch.ElapsedMilliseconds;

                    stopwatch.Restart();
                    try
                    {
                        if (bCreate)
                        {
                            string imageFormat = Path.GetExtension(path);
                            if (imageFormat == ".png")
                            {
                                DicImages[path]?.WriteImage("png 1", 0, path);
                            }
                            else if (imageFormat == ".jpg")
                            {
                                DicImages[path]?.WriteImage("jpeg 80", 0, path);
                            }
                            else if (imageFormat == ".bmp")
                            {
                                DicImages[path]?.WriteImage("bmp", 0, path);
                            }
                            else if (imageFormat == ".tif")
                            {
                                DicImages[path]?.WriteImage("tiff", 0, path);
                            }
                            else
                            {
                                ShowMessage($"存图格式{imageFormat}不支持", Color.Red);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowMessage("存图异常" + ex.ToString(), Color.Red);
                    }
                    stopwatch.Stop();
                    long bTime = stopwatch.ElapsedMilliseconds;
                    lock (lockSaveImage)
                    {
                        ListImageKeys.RemoveAt(0);
                        DicImages[path]?.Dispose();
                        DicImages.Remove(path);
                        ShowMessage($"{path} 存图进硬盘完成，其中创建目录耗时{aTime}ms，存图耗时{bTime}ms，剩余{ListImageKeys.Count}张");
                    }
                }
                if (ListInt32ImageKeys.Count > 0)
                {
                    var path = ListInt32ImageKeys[0];

                    stopwatch.Restart();
                    bool bCreate = true;
                    try
                    {
                        string dir = Path.GetDirectoryName(path);
                        if (!Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                            ShowMessage("创建文件夹" + dir);
                        }
                    }
                    catch (Exception ex)
                    {
                        bCreate = false;
                        ShowMessage(ex.ToString(), Color.Red);
                    }
                    stopwatch.Stop();
                    long aTime = stopwatch.ElapsedMilliseconds;

                    stopwatch.Restart();
                    try
                    {
                        if (bCreate)
                        {
                            DicInt32Images[path].Save(path);
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowMessage("存图异常" + ex.ToString(), Color.Red);
                    }
                    stopwatch.Stop();
                    long bTime = stopwatch.ElapsedMilliseconds;
                    lock (lockSaveImage)
                    {
                        ListInt32ImageKeys.RemoveAt(0);
                        DicInt32Images.Remove(path);
                        ShowMessage($"{path} 存图进硬盘完成，其中创建目录耗时{aTime}ms，存图耗时{bTime}ms，剩余{ListInt32ImageKeys.Count}张");
                    }
                }
                if (ListCSVpaths.Count > 0)
                {
                    var path = ListCSVpaths[0];

                    stopwatch.Restart();
                    bool bCreate = true;
                    try
                    {
                        string dir = Path.GetDirectoryName(path);
                        if (!Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                            ShowMessage("创建文件夹" + dir);
                        }
                    }
                    catch (Exception ex)
                    {
                        bCreate = false;
                        ShowMessage(ex.ToString(), Color.Red);
                    }
                    stopwatch.Stop();
                    long aTime = stopwatch.ElapsedMilliseconds;

                    stopwatch.Restart();
                    try
                    {
                        if (bCreate)
                        {
                            using (StreamWriter writer = new StreamWriter(path, true))
                            {
                                writer.WriteLine(ListCSVstrings[0]);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowMessage("CSV写入异常" + ex.ToString(), Color.Red);
                    }
                    stopwatch.Stop();
                    long bTime = stopwatch.ElapsedMilliseconds;
                    lock (lockSaveImage)
                    {
                        ListCSVpaths.RemoveAt(0);
                        ListCSVstrings.RemoveAt(0);
                        ShowMessage($"{path} 写入进硬盘完成，其中创建目录耗时{aTime}ms，写入耗时{bTime}ms，剩余{ListCSVpaths.Count}张");
                    }
                }

                if (needSave)
                {
                    lock (lockSaveList)
                    {
                        CountData.SaveCountData(counts);
                        SaveList();
                    }
                }

                Thread.Sleep(100);
            }
        }
        #endregion

        #region 信号读写
        bool Read(DI di, out string val)
        {
            bool b失败过 = false;
            while (!stop)
            {
                if (io.Read(di, out val))
                {
                    if (b失败过)
                    {
                        ShowMessage($"{di}信号重读成功");
                    }
                    return true;
                }
                else
                {
                    if (!b失败过)
                    {
                        ShowMessage($"{di}信号读取失败，重读中:" + io.ErrMsg, Color.Yellow);
                        b失败过 = true;
                    }
                    if (!io.IsOpen)
                    {
                        io.Open();
                    }
                }
                Thread.Sleep(1000);
            }
            val = null;
            return false;
        }
        bool Read(DO dO, out string val)
        {
            bool b失败过 = false;
            while (!stop)
            {
                if (io.Read(dO, out val))
                {
                    if (b失败过)
                    {
                        ShowMessage($"{dO}信号重读成功");
                    }
                    return true;
                }
                else
                {
                    if (!b失败过)
                    {
                        ShowMessage($"{dO}信号读取失败，重读中:" + io.ErrMsg, Color.Yellow);
                        b失败过 = true;
                    }
                    if (!io.IsOpen)
                    {
                        io.Open();
                    }
                }
                Thread.Sleep(1000);
            }
            val = null;
            return false;
        }
        bool Read(DI di, out bool val)
        {
            bool b失败过 = false;
            while (!stop)
            {
                if (io.Read(di, out val))
                {
                    if (b失败过)
                    {
                        ShowMessage($"{di}信号重读成功");
                    }
                    return true;
                }
                else
                {
                    if (!b失败过)
                    {
                        ShowMessage($"{di}信号读取失败，重读中:" + io.ErrMsg, Color.Yellow);
                        b失败过 = true;
                    }
                    if (!io.IsOpen)
                    {
                        io.Open();
                    }
                }
                Thread.Sleep(1000);
            }
            val = false;
            return false;
        }
        bool Read(DO dO, out bool val)
        {
            bool b失败过 = false;
            while (!stop)
            {
                if (io.Read(dO, out val))
                {
                    if (b失败过)
                    {
                        ShowMessage($"{dO}信号重读成功");
                    }
                    return true;
                }
                else
                {
                    if (!b失败过)
                    {
                        ShowMessage($"{dO}信号读取失败，重读中:" + io.ErrMsg, Color.Yellow);
                        b失败过 = true;
                    }
                    if (!io.IsOpen)
                    {
                        io.Open();
                    }
                }
                Thread.Sleep(1000);
            }
            val = false;
            return false;
        }
        bool Read(DI di, out ushort val)
        {
            bool b失败过 = false;
            while (!stop)
            {
                if (io.Read(di, out val))
                {
                    if (b失败过)
                    {
                        ShowMessage($"{di}信号重读成功");
                    }
                    return true;
                }
                else
                {
                    if (!b失败过)
                    {
                        ShowMessage($"{di}信号读取失败，重读中:" + io.ErrMsg, Color.Yellow);
                        b失败过 = true;
                    }
                    if (!io.IsOpen)
                    {
                        io.Open();
                    }
                }
                Thread.Sleep(1000);
            }
            val = 0;
            return false;
        }
        bool Read(DO dO, out ushort val)
        {
            bool b失败过 = false;
            while (!stop)
            {
                if (io.Read(dO, out val))
                {
                    if (b失败过)
                    {
                        ShowMessage($"{dO}信号重读成功");
                    }
                    return true;
                }
                else
                {
                    if (!b失败过)
                    {
                        ShowMessage($"{dO}信号读取失败，重读中:" + io.ErrMsg, Color.Yellow);
                        b失败过 = true;
                    }
                    if (!io.IsOpen)
                    {
                        io.Open();
                    }
                }
                Thread.Sleep(1000);
            }
            val = 0;
            return false;
        }
        bool Write(DO dO, object val)
        {
            bool b失败过 = false;
            while (!stop)
            {
                if (io.Write(dO, val))
                {
                    if (b失败过)
                    {
                        ShowMessage($"{dO}信号重写成功");
                    }
                    ////检验
                    //if (val is bool)
                    //{
                    //    if (Read(dO, out bool rVal))
                    //    {
                    //        if ((bool)val != rVal)
                    //        {
                    //            ShowMessage($"{dO}信号写入值{val}与读取校验值{rVal}不一致", Color.Red);
                    //        }
                    //        else
                    //        {
                    //            return true;
                    //        }
                    //    }
                    //}
                    //else if (val is ushort)
                    //{
                    //    if (Read(dO, out ushort rVal))
                    //    {
                    //        if ((ushort)val != rVal)
                    //        {
                    //            ShowMessage($"{dO}信号写入值{val}与读取校验值{rVal}不一致", Color.Red);
                    //        }
                    //        else
                    //        {
                    //            return true;
                    //        }
                    //    }
                    //}
                    //else if (val is string)
                    //{
                    //    if (Read(dO, out string rVal))
                    //    {
                    //        if ((string)val != rVal)
                    //        {
                    //            ShowMessage($"{dO}信号写入值{val}与读取校验值{rVal}不一致", Color.Red);
                    //        }
                    //        else
                    //        {
                    //            return true;
                    //        }
                    //    }
                    //}
                    //else//未知格式不校验
                    //{
                    //    return true;
                    //}
                    return true;
                }
                else
                {
                    if (!b失败过)
                    {
                        ShowMessage($"{dO}信号写入失败，重写中:" + io.ErrMsg, Color.Yellow);
                        b失败过 = true;
                    }
                    if (!io.IsOpen)
                    {
                        io.Open();
                    }
                }
                Thread.Sleep(1000);
            }
            return false;
        }
        #endregion

        private void btnSysStop_Click(object sender, EventArgs e)
        {
            stop = true;
            ShowMessage("用户执行了停止", Color.Red);
        }

        private void btnSysExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// 运行时控件启用状态
        /// </summary>
        void RunState()
        {
            stop = false;
            btnSysStart.Enabled = false;
            btnSysStop.Enabled = true;
            btnSysExit.Enabled = false;
            menuStripsMain.Enabled = false;
            checkBoxSimulation.Enabled = false;
        }
        /// <summary>
        /// 停止时控件启用状态
        /// </summary>
        void StopState()
        {
            stop = true;
            btnSysStart.BeginInvoke(new Action(() =>
            {
                btnSysStart.Enabled = true;
                btnSysStop.Enabled = false;
                btnSysExit.Enabled = true;
                menuStripsMain.Enabled = true;
                checkBoxSimulation.Enabled = true;
            }));
        }

        #region 菜单点击事件
        private void 修改密码ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormNewPassword().ShowDialog();
        }
        private void OpcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPassword formPassword = new FormPassword();
            DialogResult password = formPassword.ShowDialog();
            if (password == DialogResult.OK)
            {
                if (io != null)
                {
                    io.ShowForm();
                }
                else
                {
                    MessageBox.Show("请安装对应通信软件或重新选择通信接口！", "警告", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Cam3DToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPassword formPassword = new FormPassword();
            DialogResult password = formPassword.ShowDialog();
            if (password == DialogResult.OK)
            {
                cam.ShowCamSetForm();
            }
        }
        private void CalibrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPassword formPassword = new FormPassword();
            DialogResult password = formPassword.ShowDialog();
            if (password == DialogResult.OK)
            {
                cam.ShowCalibrationForm();
            }
        }

        private void CarSetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPassword formPassword = new FormPassword();
            DialogResult password = formPassword.ShowDialog();
            if (password == DialogResult.OK)
            {
                vis.ShowCarSetForm();
            }
        }

        private void VisionModelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPassword formPassword = new FormPassword();
            DialogResult password = formPassword.ShowDialog();
            if (password == DialogResult.OK)
            {
                vis.ShowVisionSetForm();
            }
        }

        private void Cam2DToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!bEnabled2DCam)
            {
                MessageBox.Show("该功能未启用！");
            }
            else if (baslerCam == null)
            {
                MessageBox.Show("Basler软件未安装或版本不兼容！");
            }
            else
            {
                FormPassword formPassword = new FormPassword();
                DialogResult password = formPassword.ShowDialog();
                if (password == DialogResult.OK)
                {
                    new FormBaslerCam().ShowDialog();
                }
            }
        }
        private void sqlSetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPassword formPassword = new FormPassword();
            DialogResult password = formPassword.ShowDialog();
            if (password == DialogResult.OK)
            {
                new sqlForm(true).ShowDialog();
            }
        }

        private void LicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormDog().ShowDialog();
        }

        private void 功能配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPassword formPassword = new FormPassword();
            DialogResult password = formPassword.ShowDialog();
            if (password == DialogResult.OK)
            {
                FormSet formSet = new FormSet();
                if (DialogResult.OK == formSet.ShowDialog())
                {
                    功能配置();
                    CreateDataGridViewTextBox();
                }
            }
        }
        #endregion

        #region 统计
        private void ClearNowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string name = lblSysCurrProductName.Text;
            if (counts.ContainsKey(name))
            {
                counts[name].TotalCount = 0;
                counts[name].OKCount = 0;
                counts[name].NGCount = 0;
                counts[name].OKPercent = 0;
                ShowCount(name);
                CountData.SaveCountData(counts);
            }
        }
        private void ClearAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            counts.Clear();
            CountData.SaveCountData(counts);
            string name = lblSysCurrProductName.Text;
            ShowCount(name);
        }
        private void CountShowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string strData = "";
            foreach (var item in counts.Values)
            {
                strData += "名称：" + item.Name + "\r\n  总数：" + item.TotalCount + "  OK数：" + item.OKCount + "  NG数：" + item.NGCount + "  合格率：" + item.OKPercent.ToString("0.00%") + "\r\n";
            }
            MessageBox.Show(strData, "产品统计");
        }
        void ShowCount(string key)
        {
            txtSysTotal.Invoke(new Action(() =>
            {
                if (counts.ContainsKey(key))
                {
                    txtSysTotal.Text = counts[key].TotalCount.ToString();
                    txtSysOk.Text = counts[key].OKCount.ToString();
                    txtSysNg.Text = counts[key].NGCount.ToString();
                    counts[key].OKPercent = ((double)counts[key].OKCount) / ((double)counts[key].TotalCount);
                    txtSysOkPercent.Text = string.Format("{0:0.0%}", counts[key].OKPercent);
                }
                else
                {
                    txtSysTotal.Text = "";
                    txtSysOk.Text = "";
                    txtSysNg.Text = "";
                    txtSysOkPercent.Text = "";
                }
            }));
        }
        #endregion

        object olock = new object();
        List<string> listLogs = new List<string>();
        void ShowMessage(string message)
        {
            ShowMessage(message, Color.White);
        }
        void ShowMessage(string message, Color backColor)
        {
            DateTime now = DateTime.Now;
            string day = now.ToString("yyyy-MM-dd");
            string time = now.ToString("HH:mm:ss.fff");
            try
            {
                dataGridViewLog.BeginInvoke(new Action(() =>
                {
                    if (dataGridViewLog.Rows.Count >= 200)
                    {
                        dataGridViewLog.Rows.RemoveAt(199);
                    }
                    dataGridViewLog.Rows.Insert(0);
                    dataGridViewLog.Rows[0].Cells[0].Value = day + " " + time;
                    dataGridViewLog.Rows[0].Cells[1].Value = message;
                    dataGridViewLog.Rows[0].DefaultCellStyle.BackColor = backColor;
                }));
            }
            catch { }
            lock (olock)
            {
                try
                {
                    if (!Directory.Exists("Data\\RunLog"))
                    {
                        Directory.CreateDirectory("Data\\RunLog");
                    }
                    while (listLogs.Count > 0)
                    {
                        using (StreamWriter writer = new StreamWriter("Data\\RunLog\\" + day + ".log", true))
                        {
                            writer.WriteLine(listLogs[0]);
                            listLogs.RemoveAt(0);
                        }
                    }
                    using (StreamWriter writer = new StreamWriter("Data\\RunLog\\" + day + ".log", true))
                    {
                        writer.WriteLine(time + " " + message);
                    }
                }
                catch (Exception)//写入日志到文件失败，记录信息
                {
                    listLogs.Add(time + " " + message);
                }

                if (backColor == Color.Red)
                {
                    try
                    {
                        File.AppendAllText("Error.log", now.ToString("yyyy-MM-dd HH:mm:ss  ") + message + "\r\n\r\n");
                    }
                    catch { }
                }
            }
        }

        //List<HObject> hWindowObjects = new List<HObject>();
        void ShowImage(HObject hObject, bool bAdd = true)
        {
            if (hObject == null)
            {
                HalconWindow.ClearWindow();
                //hWindowObjects.ForEach(h => { h.Dispose(); });
                //hWindowObjects.Clear();
                return;
            }
            if (hObject is HImage)
            {
                HImage img = (HImage)hObject;
                int w, h;
                img.GetImageSize(out w, out h);
                int row, column, width, height;
                HalconWindow.GetWindowExtents(out row, out column, out width, out height);

                double wndRatio = (double)width / (double)height;
                double imgRatio = (double)w / (double)h;
                int beginRow, beginCol, endRow, endCol;
                if (wndRatio > imgRatio)
                {
                    beginRow = 0;
                    endRow = h - 1;
                    double 差距 = Math.Floor((h * wndRatio - w) + 0.5);
                    beginCol = -(int)Math.Ceiling(差距 / 2);
                    endCol = w - 1 + (int)Math.Ceiling(差距 / 2);
                }
                else
                {
                    //double 占比 = 1 - (h / (w / wndRatio));
                    //double 间距 = height * 占比;
                    //double 上间距 = (int)Math.Ceiling(间距 / 2);
                    //double 下间距 = (int)Math.Ceiling(间距 / 2);
                    //beginRow = -(int)Math.Floor(h * 上间距 / height);
                    //endRow = h - 1 + (int)Math.Floor(h * 下间距 / height);

                    double 差距 = ((w / wndRatio - h));
                    beginRow = -(int)Math.Ceiling(差距 / 2);
                    endRow = h - 1 + (int)Math.Floor(差距 / 2);
                    beginCol = 0;
                    endCol = w - 1;
                }

                HalconWindow.SetPart(beginRow, beginCol, endRow, endCol);

                if (bAdd)
                {
                    //hWindowObjects.Add(img.Clone());
                }
            }
            else
            {
                if (bAdd)
                {
                    //hWindowObjects.Add(hObject.Clone());
                }
            }
            HalconWindow.DispObj(hObject);
        }

        #region 历史缓存区
        List<Data> listDatas = new List<Data>();
        List<bResult> listbResults = new List<bResult>();
        List<GeneralSet> listGeneralSets = new List<GeneralSet>();
        List<HObject> listHObjects = new List<HObject>();
        List<string[]> listStrings = new List<string[]>();
        int showResultCountMin = 10;
        int showResultCountMax = 1000;
        double showResultMemory = 0.3;//剩余内存占比
        void ShowResultLog(DateTime dateTime, string carKind, string VINID, string chars, bool bResult, Data data, bResult result, GeneralSet gSet)
        {
            string time = dateTime.ToString("yyyy-MM-dd HH:mm:ss");
            try
            {
                if (listStrings.Count >= showResultCountMin && listStrings.Count > 0)
                {
                    double capacity = GetTotalPhysicalMemory();
                    lock (lockSaveList)
                    {
                        while (listStrings.Count >= showResultCountMax || GetAvailablePhysicalMemory() / capacity < showResultMemory)
                        {
                            int count = listStrings.Count - 1;//移除下标
                                                              //移除
                            while (listDatas.Count >= count)
                            {
                                listDatas.RemoveAt(listDatas.Count - 1);
                            }
                            while (listbResults.Count >= count)
                            {
                                listbResults.RemoveAt(listbResults.Count - 1);
                            }
                            while (listGeneralSets.Count >= count)
                            {
                                listGeneralSets.RemoveAt(listGeneralSets.Count - 1);
                            }
                            while (listHObjects.Count >= count)
                            {
                                listHObjects[listHObjects.Count - 1]?.Dispose();
                                listHObjects.RemoveAt(listHObjects.Count - 1);
                            }
                            while (listStrings.Count >= count)
                            {
                                listStrings.RemoveAt(listStrings.Count - 1);
                                dataGridViewResultLog.Invoke(new Action(() =>
                                {
                                    dataGridViewResultLog.Rows.RemoveAt(dataGridViewResultLog.Rows.Count - 1);//
                                }));
                            }

                            if (listStrings.Count < showResultCountMin)
                            {
                                break;
                            }
                        }
                    }
                }

                HImage windowImage = HalconWindow.DumpWindowImage();////////////////////
                HRegion hRegion = windowImage.Threshold(1, 255d);
                for (int i = 1; i < windowImage.CountChannels(); i++)
                {
                    HImage cHImage = windowImage.AccessChannel(i + 1);
                    HRegion cHRegion = cHImage.Threshold(1, 255d);
                    cHImage.Dispose();
                    HRegion unionHRegion = hRegion.Union2(cHRegion);
                    cHRegion.Dispose();
                    hRegion.Dispose();
                    hRegion = unionHRegion;
                }
                hRegion.SmallestRectangle1(out int row1, out int column1, out int row2, out int column2);
                hRegion.Dispose();
                HImage rectangle1DomainImage = windowImage.Rectangle1Domain(row1 > 0 ? row1 - 1 : row1, column1 > 0 ? column1 - 1 : column1, row2, column2);
                windowImage.Dispose();
                HImage domainImage = rectangle1DomainImage.CropDomain();
                rectangle1DomainImage.Dispose();

                //插入
                lock (lockSaveList)
                {
                    listDatas.Insert(0, data);
                    listbResults.Insert(0, result);
                    listGeneralSets.Insert(0, gSet);
                    listHObjects.Insert(0, domainImage);
                    listStrings.Insert(0, new string[] { time, carKind, VINID, chars, bResult ? "OK" : "NG" });
                }
                dataGridViewResultLog.Invoke(new Action(() =>
                {
                    dataGridViewResultLog.Rows.Insert(0, listStrings[0]);//
                    dataGridViewResultLog.Rows[0].DefaultCellStyle.BackColor = bResult ? Color.White : Color.Red;//
                    dataGridViewResultLog.CurrentCell = null;//
                }));
            }
            catch (Exception ex)
            {
                ShowMessage(ex.ToString(), Color.Red);
            }
        }
        /// <summary>
        /// 获取内存可用大小
        /// </summary>
        /// <param name="available"></param>
        /// <returns></returns>
        private static double GetAvailablePhysicalMemory()
        {
            double available = 0;
            ManagementClass cimobject2 = new ManagementClass("Win32_PerfFormattedData_PerfOS_Memory");
            ManagementObjectCollection moc2 = cimobject2.GetInstances();
            foreach (ManagementObject mo2 in moc2)
            {
                available += ((/*Math.Round*/(Int64.Parse(mo2.Properties["AvailableMBytes"].Value.ToString()) / 1024.0/*, 1*/)));

            }
            moc2.Dispose();
            cimobject2.Dispose();
            return available;
        }
        /// <summary>
        /// 获取总物理内存大小
        /// </summary>
        /// <param name="capacity"></param>
        /// <returns></returns>
        private static double GetTotalPhysicalMemory()
        {
            double capacity = 0;
            ManagementClass cimobject1 = new ManagementClass("Win32_PhysicalMemory");
            ManagementObjectCollection moc1 = cimobject1.GetInstances();
            foreach (ManagementObject mo1 in moc1)
            {
                capacity += ((/*Math.Round*/(Int64.Parse(mo1.Properties["Capacity"].Value.ToString()) / 1024 / 1024 / 1024.0/*, 1*/)));
            }
            moc1.Dispose();
            cimobject1.Dispose();
            return capacity;
        }

        void SaveList()
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory + "temp\\";
                if (!Directory.Exists(basePath))
                {
                    Directory.CreateDirectory(basePath);
                }
                if (!needSave) return;//有新数据来临，先不存，新数据更新完会再存
                using (FileStream stream = new FileStream(basePath + "listDatas", FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(stream, listDatas);
                }
                if (!needSave) return;//有新数据来临，先不存，新数据更新完会再存
                using (FileStream stream = new FileStream(basePath + "listbResults", FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(stream, listbResults);
                }
                if (!needSave) return;//有新数据来临，先不存，新数据更新完会再存
                using (FileStream stream = new FileStream(basePath + "listGeneralSets", FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(stream, listGeneralSets);
                }
                if (!needSave) return;//有新数据来临，先不存，新数据更新完会再存
                using (FileStream stream = new FileStream(basePath + "listHObjects", FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(stream, listHObjects);
                }
                if (!needSave) return;//有新数据来临，先不存，新数据更新完会再存
                using (FileStream stream = new FileStream(basePath + "listStrings", FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(stream, listStrings);
                }
                needSave = false;
            }
            catch (Exception ex)
            {
                ShowMessage("保存历史数据失败：" + ex.ToString(), Color.Red);
            }
        }
        void LoadList()
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory + "temp\\";
                if (Directory.Exists(basePath))
                {
                    using (FileStream stream = new FileStream(basePath + "listDatas", FileMode.Open))
                    {
                        BinaryFormatter bf = new BinaryFormatter();
                        var list = (List<Data>)bf.Deserialize(stream);
                        if (list != null) listDatas = list;
                    }
                    using (FileStream stream = new FileStream(basePath + "listbResults", FileMode.Open))
                    {
                        BinaryFormatter bf = new BinaryFormatter();
                        var list = (List<bResult>)bf.Deserialize(stream);
                        if (list != null) listbResults = list;
                    }
                    using (FileStream stream = new FileStream(basePath + "listGeneralSets", FileMode.Open))
                    {
                        BinaryFormatter bf = new BinaryFormatter();
                        var list = (List<GeneralSet>)bf.Deserialize(stream);
                        if (list != null) listGeneralSets = list;
                    }
                    using (FileStream stream = new FileStream(basePath + "listHObjects", FileMode.Open))
                    {
                        BinaryFormatter bf = new BinaryFormatter();
                        var list = (List<HObject>)bf.Deserialize(stream);
                        if (list != null) listHObjects = list;
                    }
                    using (FileStream stream = new FileStream(basePath + "listStrings", FileMode.Open))
                    {
                        BinaryFormatter bf = new BinaryFormatter();
                        var list = (List<string[]>)bf.Deserialize(stream);
                        if (list != null)
                        {
                            listStrings = list;
                            dataGridViewResultLog.Invoke(new Action(() =>
                            {
                                for (int i = 0; i < listStrings.Count; i++)
                                {
                                    int j = dataGridViewResultLog.Rows.Add(listStrings[i].Length != 4 ? listStrings[i] : new string[] { listStrings[i][0], "", listStrings[i][1], listStrings[i][2], listStrings[i][3] });
                                    dataGridViewResultLog.Rows[j].DefaultCellStyle.BackColor = listStrings[i][listStrings[i].Length - 1] == "OK" ? Color.White : Color.Red;
                                }
                                dataGridViewResultLog.FirstDisplayedScrollingRowIndex = 0;
                                dataGridViewResultLog_CellDoubleClick(dataGridViewResultLog, new DataGridViewCellEventArgs(0, 0));
                            }));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("加载历史数据失败：" + ex.ToString(), Color.Yellow);
            }
        }

        private void dataGridViewResultLog_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                dataGridViewResult.Invoke(new Action(ClearResult));
                ShowResult(listDatas[e.RowIndex], listbResults[e.RowIndex], listGeneralSets[e.RowIndex]);

                ShowImage(null);
                ShowImage(listHObjects[e.RowIndex]);
            }
        }

        private void 查询数据ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var th = new Thread(() => { new DataForm(bEnabledWidthCheck, bEnabledDepthsCheck).ShowDialog(); });
            th.SetApartmentState(ApartmentState.STA);
            th.Start();
        }
        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var th = new Thread(() => { new sqlForm().ShowDialog(); });
            th.SetApartmentState(ApartmentState.STA);
            th.Start();
        }
        #endregion

        private void mainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!stop)
            {
                if (DialogResult.OK != MessageBox.Show("软件正在运行中，确定退出？", "提示", MessageBoxButtons.OKCancel))
                {
                    e.Cancel = true;
                    return;
                }
            }
            stop = true;
        }
        private void mainForm_Paint(object sender, PaintEventArgs e)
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

        /// <summary>
        /// 相机仿真
        /// </summary>
        bool bSimulation = false;
        private void checkBoxSimulation_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxSimulation.Checked)
            {
                FormPassword formPassword = new FormPassword();
                DialogResult password = formPassword.ShowDialog();
                if (password == DialogResult.OK)
                {
                    bSimulation = true;
                }
                else
                {
                    checkBoxSimulation.Checked = false;
                }
            }
            else
            {
                bSimulation = false;
            }
        }

        bool bSkipStart = false;
        private void buttonSkipStart_Click(object sender, EventArgs e)
        {
            if (!bSkipStart)
            {
                if (DialogResult.OK == MessageBox.Show("是否确定跳过开始信号？", "提示", MessageBoxButtons.OKCancel))
                {
                    bSkipStart = true;
                }
            }
            //stop = false;

            ////测试删除文件：
            //threadDelImage = new Thread(DeleteOldFilesTimer_Elapsed);
            //threadDelImage.Start();


            //Thread.Sleep(2000);

            //stop = true;

            //threadDelImage.Join();

        }

        /// <summary>
        /// 屏蔽报警
        /// </summary>
        bool bKeepOK = false;
        private void checkBox_KeepOK_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_KeepOK.Checked)
            {
                if (DialogResult.OK == MessageBox.Show("是否确定屏蔽报警？", "提示", MessageBoxButtons.OKCancel))
                {
                    FormPassword formPassword = new FormPassword();
                    DialogResult password = formPassword.ShowDialog();
                    if (password == DialogResult.OK)
                    {
                        bKeepOK = true;
                        return;
                    }
                }
                checkBox_KeepOK.Checked = false;
            }
            else
            {
                bKeepOK = false;
            }
        }

        //private void EngravingMachineToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    FormPassword formPassword = new FormPassword();
        //    DialogResult password = formPassword.ShowDialog();
        //    if (password == DialogResult.OK)
        //    {
        //        if (tcp != null)
        //        {
        //            tcp.ShowForm();
        //        }
        //        else
        //        {
        //            MessageBox.Show("请安装对应通信软件或重新选择通信接口！", "警告", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //}
    }
}
