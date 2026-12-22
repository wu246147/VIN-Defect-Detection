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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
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
        // 检测线程、保存线程及清理线程共享停止状态。
        volatile bool stop = true;
        System.Timers.Timer alive = new System.Timers.Timer();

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
        /// <summary>
        /// HALCON 窗口尺寸变化后重新显示选中的历史截图，未选中时显示最新记录。
        /// </summary>
        /// <param name="sender">发生尺寸变化的窗口控件。</param>
        /// <param name="e">尺寸变化事件参数。</param>
        /// <remarks>由界面线程调用。截图按需从磁盘读取，显示完成后立即释放图像对象。</remarks>
        private void HWindowControl1_SizeChanged(object sender, EventArgs e)
        {
            if (dataGridViewResultLog.SelectedCells.Count > 0 && dataGridViewResultLog.SelectedCells[0].RowIndex >= 0)
            {
                ShowHistoryImage(dataGridViewResultLog.SelectedCells[0].RowIndex);
            }
            else if (historyRecords.Count > 0)
            {
                ShowHistoryImage(0);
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
        /// <summary>
        /// 将逐字符及整体检测结果异步更新到界面，标红超差测量值，并显示字符高度与起始符独立旋转公差。
        /// </summary>
        /// <param name="data">本次检测测量值；result 不为空时必须有效，各字符数组须与判定结果长度一致。</param>
        /// <param name="result">本次判定结果，允许为空；为空时跳过测量值，仅更新公差显示。</param>
        /// <param name="gSet">非空的本次车型配置，提供换算比例、公差和检测框模式。</param>
        /// <remarks>
        /// 可由检测线程调用，通过 BeginInvoke 排队更新界面，输入在回调完成前须保持有效且不被修改。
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
                    DataGridViewCell angleRangeCell = dataGridViewResult.Rows[indexRows].Cells[19];
                    angleRangeCell.Value = "±" + gSet.angleDeviation.ToString("0.00");
                    angleRangeCell.ToolTipText = gSet.enabledStartAngleDeviation
                        ? $"起始符 ±{gSet.GetCharacterAngleDeviation(0):0.00}°，其余字符 ±{gSet.angleDeviation:0.00}°"
                        : string.Empty;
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
        /// <summary>
        /// 在上一轮检测线程已退出时启动新的检测运行，避免停止清理过程中重复启动后台线程。
        /// </summary>
        /// <param name="sender">触发启动操作的控件，自动运行时可以为空。</param>
        /// <param name="e">启动事件参数，自动运行时可以为空。</param>
        /// <remarks>由界面线程调用，检测线程负责结束其创建的保存线程和清理线程。</remarks>
        private void btnSysStart_Click(object sender, EventArgs e)
        {
            //开启主流程
            if (mainThread == null || !mainThread.IsAlive)
            {
                RunState();
                mainThread = new Thread(MainThread);
                mainThread.Start();
                b = true;
            }
        }

        /// <summary>
        /// 初始化设备及保存线程，循环执行检测和 PLC 或 TCP 打刻机交互，读取车型、车架号及连番。每轮结束或中断时释放未交给保存线程的图像。
        /// </summary>
        /// <remarks>
        /// 由检测线程执行。启动时测试数据库连接，运行中的数据库写入交由独立线程。
        /// 清理线程在首次获得有效车型时创建，之后仅更新清理参数。停止时等待保存线程处理完已入队的图片及结果，再关闭设备和数据库。
        /// </remarks>
        void MainThread()
        {
            wSql sql = null;
            BlockingCollection<SqlSaveItem> sqlResults = null;
            Thread threadSaveSql = null;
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
                if (stop) return;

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

                if (!ready)
                {
                    return;
                }
                #endregion
                if (stop) return;

                if (io is Tcp)
                {

                }
                else
                {
                    alive.Enabled = true;
                }

                if (sqlParam.sqlEnable)
                {
                    sqlResults = new BlockingCollection<SqlSaveItem>();
                    string tableName = sqlParam.database + ".cardata";
                    var saveSqlThread = new Thread(() => SaveSqlResults(sqlResults, sql, tableName))
                    {
                        IsBackground = true
                    };
                    saveSqlThread.Start();
                    threadSaveSql = saveSqlThread;
                }

                imageSaveInputCompleted = false;
                Thread saveThread = new Thread(SaveImage);
                saveThread.Start();
                threadSaveImage = saveThread;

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
                    while (!io.IsOpen)
                    {
                        if (stop) return;
                        Thread.Sleep(60);
                    }
                    ShowMessage("打刻机连接成功");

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
                        // TCP 打刻机使用消息交互，无需逐个复位 PLC 输出信号。
                        if (!(io is Tcp) && !Write(item, OFF)) return;
                    }
                    ShowMessage("PLC 信号初始化完成");

                    dataGridViewResult.BeginInvoke(new Action(ClearResult));


                    HImage image2D = null;
                    HImage ho_ImageGray = null;
                    HImage ho_Image = null;
                    System.Threading.Tasks.Task captureTask = null;
                    try
                    {
                        if (bEnabled2DCam && baslerCam != null)
                        {
                            if (baslerCam.Param.Enable)
                            {
                                ShowMessage("启用2D相机异步拍照");
                                //2D拍照
                                captureTask = System.Threading.Tasks.Task.Run(new Action(() =>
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

                        // 每次更新当前车型的清理参数，整个运行周期仅创建一个清理线程。
                        lock (lockDelObj)
                        {
                            DelFilePath = vis.sets[car.Name].gSet.imagePath;
                            saveTime = vis.sets[car.Name].gSet.saveLimitTime;
                        }
                        if (threadDelImage == null)
                        {
                            ShowMessage("开启自动清理数据线程。");
                            Thread cleanupThread = new Thread(DeleteOldFiles);
                            cleanupThread.Start();
                            threadDelImage = cleanupThread;
                        }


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
                        lock (lockSaveList)
                        {
                            if (!counts.ContainsKey(car.Name)) counts.Add(car.Name, new Count(car.Name));
                        }
                        ShowCount(car.Name);
                        if (stop) return;

                        if (captureTask != null && !captureTask.IsCompleted)
                        {
                            ShowMessage("等待2D相机采集完成");
                            while (!captureTask.IsCompleted)
                            {
                                if (stop) return;
                                Thread.Sleep(7);
                            }
                            if (captureTask.Status == System.Threading.Tasks.TaskStatus.RanToCompletion)
                            {
                                ShowMessage("2D相机采集完成");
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
                            using (HImage imageColor = ComCamFun.GrayHImageToColorHImage(vis._imageRun))
                            {
                                ShowImage(imageColor);
                            }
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

                                    QueueImageForSave(filePath, ref image2D);
                                }
                                catch (Exception ex)
                                {
                                    ShowMessage(ex.ToString(), Color.Red);
                                }
                            }
                        }
                        ShowMessage("开始保存结果");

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

                                    if (sqlResults != null)
                                    {
                                        sqlResults.Add(new SqlSaveItem(now, VINID, inVIN, ID, car.Name, Result,
                                            data, boolResult.DefectResult, gSet));
                                    }

                                    if (sqlParam.csvEnable)
                                    {
                                        ShowMessage("保存csv结果");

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
                                            if (csvToSave.Count < 30)
                                            {
                                                string path = "Data\\Result\\" + day + ".csv";
                                                csvToSave.Enqueue(new KeyValuePair<string, string>(path, str));
                                            }
                                            else
                                            {
                                                ShowMessage($"内存中有{csvToSave.Count}条CSV信息未写入硬盘，跳过本次写入", Color.Yellow);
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

                        ShowMessage("开始保存图片");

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
                                            QueueImageForSave(filePath, ref ho_Image);
                                        }
                                    }
                                    if (vis.sets[car.Name].gSet.saveOKimageData && cam.CamFinish == 1)
                                    {
                                        lock (lockSaveImage)
                                        {
                                            QueueHeightImagesForSave(path + time + nameInVIN);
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
                                            QueueImageForSave(filePath, ref ho_Image);
                                        }
                                    }
                                    if (vis.sets[car.Name].gSet.saveNGimageData && cam.CamFinish == 1)
                                    {
                                        lock (lockSaveImage)
                                        {
                                            QueueHeightImagesForSave(path + time + nameInVIN);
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
                                                QueueImageForSave(filePath, ref ho_ImageGray);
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
                                                QueueImageForSave(filePath, ref ho_ImageGray);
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

                        ShowMessage("保存结束");

                    }
                    finally
                    {
                        // 先等待异步拍照写入结果，防止停止或中断时图像在释放后才被任务赋值。
                        if (captureTask != null)
                        {
                            try
                            {
                                captureTask.Wait();
                            }
                            catch (AggregateException ex)
                            {
                                ShowMessage("2D相机采集异常：" + ex.Flatten(), Color.Red);
                            }
                        }
                        try
                        {
                            vis.ClearHImageMemory();
                        }
                        finally
                        {
                            // 入队成功后引用已置空，剩余图像仍由当前检测线程负责释放。
                            DisposeDetectionImage(image2D);
                            DisposeDetectionImage(ho_Image);
                            DisposeDetectionImage(ho_ImageGray);
                        }
                        GC.Collect();
                    }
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
                sqlResults?.CompleteAdding();
                ShowMessage("等待自动保存数据线程结束。");

                imageSaveInputCompleted = true;
                threadSaveImage?.Join();
                threadSaveImage = null;
                ReleasePendingImages();

                ShowMessage("等待自动清理数据线程结束。");

                threadDelImage?.Join();
                threadDelImage = null;

                try
                {
                    // TCP 无需复位 PLC 输出；停止标志已置位，其他通信接口直接执行最后一次信号复位。
                    if (io != null && io.IsOpen && !(io is Tcp))
                    {
                        foreach (DO item in Enum.GetValues(typeof(DO)))
                        {
                            if (item == DO.Alive)
                            {
                                continue;
                            }
                            if (!io.Write(item, OFF))
                            {
                                break;
                            }
                        }
                    }
                    io?.Close();
                }
                catch { }

                try
                {
                    if (bEnabled2DCam && baslerCam != null)
                    {
                        if (baslerCam.Param.Enable)
                        {
                            baslerCam.Close();
                        }
                    }

                    if (!bSimulation)
                    {
                        cam.Stop();
                        cam.Close();
                    }
                    vis.ClearHalconAllMemory();
                }
                finally
                {
                    if (threadSaveSql != null)
                    {
                        ShowMessage("等待SQL保存线程处理剩余结果。");
                        threadSaveSql.Join();
                    }
                    sqlResults?.Dispose();
                    sql?.Dispose();
                }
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
        /// <summary>
        /// 一辆车的 SQL 保存快照，持有标识、总判定、测量和公差。
        /// 由检测线程在入队前复制所需数据，保存线程只读取副本。快照不持有图像或数据库资源。
        /// </summary>
        private sealed class SqlSaveItem
        {
            /// <summary>本轮检测的本地完成时间。</summary>
            public readonly DateTime Time;
            /// <summary>本轮检测的生产连番。</summary>
            public readonly string VinId;
            /// <summary>本轮接收并转换后的车架号。</summary>
            public readonly string Vin;
            /// <summary>PLC 提供的车型编号。</summary>
            public readonly ushort CarId;
            /// <summary>本轮车型名称，写入时最多保留 16 个字符。</summary>
            public readonly string CarName;
            /// <summary>软件检测与 PLC 比对共同决定的结果。</summary>
            public readonly bool Result;
            /// <summary>整体及逐字符的测量值副本，单位沿用检测输出。</summary>
            public readonly Data Measurements;
            /// <summary>逐字符缺陷判定的副本，与测量数组使用相同的字符索引。</summary>
            public readonly bool[] DefectResults;
            /// <summary>写入时使用的车型比例系数和公差副本。</summary>
            public readonly GeneralSet Settings;

            /// <summary>
            /// 提取并复制 SQL 所需字段，避免下一轮检测或配置变更影响已经排队的记录。
            /// </summary>
            /// <param name="time">本轮检测结束的本地时间。</param>
            /// <param name="vinId">本轮生产连番，沿用检测流程提供的字符串。</param>
            /// <param name="vin">本轮检测对象的车架号。</param>
            /// <param name="carId">本轮由 PLC 提供的车型编号。</param>
            /// <param name="carName">本轮所用检测配置的车型名称。</param>
            /// <param name="result">软件检测与 PLC 比对同时通过时为真。</param>
            /// <param name="data">成功检测返回的测量数据，在检测线程复制其所需标量和数组。</param>
            /// <param name="defectResults">按字符索引排列的缺陷判定数组。</param>
            /// <param name="settings">本轮车型配置，仅读取 SQL 写入需要的比例系数和公差。</param>
            public SqlSaveItem(DateTime time, string vinId, string vin, ushort carId, string carName, bool result,
                Data data, bool[] defectResults, GeneralSet settings)
            {
                Time = time;
                VinId = vinId;
                Vin = vin;
                CarId = carId;
                CarName = carName;
                Result = result;
                Measurements = new Data
                {
                    Value = (string[])data.Value?.Clone(),
                    X = (double[])data.X?.Clone(),
                    Y = (double[])data.Y?.Clone(),
                    Angle = (double[])data.Angle?.Clone(),
                    IntervalX = (double[])data.IntervalX?.Clone(),
                    IntervalY = (double[])data.IntervalY?.Clone(),
                    Depth = (double[])data.Depth?.Clone(),
                    DepthMin = (double[])data.DepthMin?.Clone(),
                    DepthMax = (double[])data.DepthMax?.Clone(),
                    WidthMin = (double[])data.WidthMin?.Clone(),
                    WidthMax = (double[])data.WidthMax?.Clone(),
                    xAll = data.xAll,
                    yAll = data.yAll,
                    angleAll = data.angleAll,
                    lengthAll = data.lengthAll,
                    levelness = data.levelness
                };
                DefectResults = (bool[])defectResults?.Clone();
                Settings = new GeneralSet
                {
                    xScale = settings.xScale,
                    yScale = settings.yScale,
                    depthScale = settings.depthScale,
                    xAllDeviation = settings.xAllDeviation,
                    yAllDeviation = settings.yAllDeviation,
                    angleAllDeviation = settings.angleAllDeviation,
                    lengthMin = settings.lengthMin,
                    lengthMax = settings.lengthMax,
                    levelness = settings.levelness,
                    xDeviation = settings.xDeviation,
                    yDeviation = settings.yDeviation,
                    angleDeviation = settings.angleDeviation,
                    intervalX = settings.intervalX,
                    intervalYMin = settings.intervalYMin,
                    intervalYMax = settings.intervalYMax,
                    depthMin = settings.depthMin,
                    depthMax = settings.depthMax,
                    depthsMin = settings.depthsMin,
                    depthsMax = settings.depthsMax,
                    widthMin = settings.widthMin,
                    widthMax = settings.widthMax
                };
            }
        }

        /// <summary>
        /// 按入队顺序保存 SQL 结果。收到停止接收的通知后继续处理队列中的剩余记录。
        /// </summary>
        /// <param name="results">检测线程写入的结果队列，由检测线程通知完成并在线程退出后释放。</param>
        /// <param name="sql">已通过启动连接测试的数据库封装，在保存线程退出前由该线程独占使用。</param>
        /// <param name="tableName">由数据库配置决定的带库名前缀的结果表名。</param>
        void SaveSqlResults(BlockingCollection<SqlSaveItem> results, wSql sql, string tableName)
        {
            foreach (SqlSaveItem item in results.GetConsumingEnumerable())
            {
                SaveSqlResult(item, sql, tableName);
            }
        }

        /// <summary>
        /// 组装整车和逐字符字段并在事务中写入一行。提交后记录车架号和本条保存耗时。
        /// </summary>
        /// <param name="item">待保存的检测快照，字符索引与测量及缺陷判定索引对应。</param>
        /// <param name="sql">保存线程独占的数据库封装，每次写入后尝试关闭连接。</param>
        /// <param name="tableName">由数据库配置决定的带库名前缀的结果表名。</param>
        /// <remarks>
        /// 保存失败时记录异常，已开启事务时尝试回滚。回滚或关闭失败另外记录，由保存线程继续处理后续记录。
        /// </remarks>
        void SaveSqlResult(SqlSaveItem item, wSql sql, string tableName)
        {
            ShowMessage("保存sql结果");
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            bool committed = false;
            try
            {
                Data data = item.Measurements;
                GeneralSet gSet = item.Settings;
                Dictionary<string, string> values = new Dictionary<string, string>();
                string timing = item.Time.ToString("yyyy-MM-dd HH:mm:ss");
                values.Add("时间", timing);
                values.Add("连番", item.VinId);
                values.Add("车架号", item.Vin);
                values.Add("车种", item.CarId.ToString());
                values.Add("车种名称", item.CarName.Length <= 16 ? item.CarName : item.CarName.Substring(0, 16));
                values.Add("整体上下", Math.Round(data.xAll * gSet.xScale, 2).ToString("0.00"));
                values.Add("整体左右", Math.Round(data.yAll * gSet.yScale, 2).ToString("0.00"));
                values.Add("整体旋转", Math.Round(data.angleAll * 180 / Math.PI, 2).ToString("0.00"));
                values.Add("整体长度", Math.Round(data.lengthAll * gSet.yScale, 2).ToString("0.00"));
                values.Add("整体水平度", Math.Round(data.levelness * gSet.xScale, 2).ToString("0.00"));
                values.Add("整体结果", item.Result ? "1" : "0");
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
                    values.Add($"缺陷{i + 1}", item.DefectResults[i] ? "1" : "0");
                }
                // 保存检测时使用的公差，供历史记录复核。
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

                sql.Open();
                sql.BeginTransaction();
                try
                {
                    int affectedRows = sql.InsertRow(tableName, values);
                    if (affectedRows != 1)
                    {
                        throw new InvalidOperationException($"保存检测结果应写入一行，实际写入{affectedRows}行。");
                    }
                    sql.Commit();
                    committed = true;
                }
                catch
                {
                    try
                    {
                        sql.Rollback();
                    }
                    catch (Exception ex)
                    {
                        ShowMessage($"回滚SQL失败，连番{item.VinId}，车架号{item.Vin}：{ex}", Color.Red);
                    }
                    throw;
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"保存SQL失败，连番{item.VinId}，车架号{item.Vin}，耗时{stopwatch.ElapsedMilliseconds}ms：{ex}", Color.Red);
            }
            finally
            {
                try
                {
                    sql.Close();
                }
                catch (Exception ex)
                {
                    ShowMessage($"关闭SQL连接失败，连番{item.VinId}，车架号{item.Vin}：{ex}", Color.Red);
                }
            }

            if (committed)
            {
                ShowMessage($"保存sql完成，连番{item.VinId}，车架号{item.Vin}，耗时{stopwatch.ElapsedMilliseconds}ms");
            }
        }

        readonly object lockSaveImage = new object();
        // 队列由 lockSaveImage 保护，图像入队后由保存线程独占并负责释放。
        readonly Queue<KeyValuePair<string, HImage>> imagesToSave = new Queue<KeyValuePair<string, HImage>>();
        readonly Queue<KeyValuePair<string, Int32Image>> heightImagesToSave = new Queue<KeyValuePair<string, Int32Image>>();
        readonly Queue<KeyValuePair<string, string>> csvToSave = new Queue<KeyValuePair<string, string>>();
        Thread threadSaveImage = null;
        volatile bool imageSaveInputCompleted = true;
        volatile bool needSave = false;
        readonly object lockSaveList = new object();

        readonly object lockDelObj = new object();
        Thread threadDelImage = null;
        private string DelFilePath = "";
        private int saveTime = 30;
        // 在同一进程内保留已扫描的整点，停止并重新启动检测也不会重复扫描该整点。
        private DateTime lastCleanupHour = DateTime.MinValue;

        /// <summary>
        /// 每个整点清理一次当前车型图像目录中超过保留天数的文件。
        /// 逐项枚举文件路径，避免目录较大时一次性分配整个文件列表。
        /// </summary>
        /// <remarks>由单独的清理线程执行。扫描前加锁获取当前车型的目录和保留天数，扫描过程中不占用参数锁；收到停止信号后退出。</remarks>
        private void DeleteOldFiles()
        {
            while (!stop)
            {
                DateTime now = DateTime.Now;
                DateTime currentHour = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
                if (now.Minute == 0 && currentHour > lastCleanupHour)
                {
                    lastCleanupHour = currentHour;
                    string targetPath;
                    int retentionDays;
                    lock (lockDelObj)
                    {
                        targetPath = DelFilePath;
                        retentionDays = saveTime;
                    }

                    try
                    {
                        if (string.IsNullOrWhiteSpace(targetPath) || !Directory.Exists(targetPath))
                        {
                            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 路径不存在: {targetPath}");
                        }
                        else
                        {
                            DateTime threshold = now.AddDays(-retentionDays);
                            int scannedCount = 0;
                            int deletedCount = 0;
                            int errorCount = 0;
                            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 开始扫描文件: {targetPath}");
                            foreach (string file in Directory.EnumerateFiles(targetPath, "*.*", SearchOption.AllDirectories))
                            {
                                if (stop) break;
                                scannedCount++;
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
                            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 扫描 {scannedCount} 个文件，删除 {deletedCount} 个，错误 {errorCount} 个");
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowMessage("自动清理数据失败：" + ex.ToString(), Color.Red);
                    }
                }
                Thread.Sleep(500);
            }
        }

        /// <summary>
        /// 将原始图像交给异步保存线程，队列满时保留调用方对图像的所有权。
        /// </summary>
        /// <param name="path">目标图像文件路径，包含保存格式的扩展名。</param>
        /// <param name="image">待保存图像引用，可以为空。成功入队后置空，调用方不得继续使用该图像；失败时保持原引用。</param>
        /// <remarks>由检测线程调用，锁保护入队和所有权转移。</remarks>
        private void QueueImageForSave(string path, ref HImage image)
        {
            if (image == null) return;
            lock (lockSaveImage)
            {
                if (imagesToSave.Count >= 30)
                {
                    ShowMessage($"内存中有{imagesToSave.Count}张png图未存进硬盘，跳过本次存图", Color.Yellow);
                    return;
                }
                imagesToSave.Enqueue(new KeyValuePair<string, HImage>(path, image));
                image = null;
            }
        }

        /// <summary>
        /// 将当前轮原始高度数据加入保存队列，双头采集时保证 A、B 成对入队。
        /// </summary>
        /// <param name="pathPrefix">包含目录、时间和 VIN 的文件路径前缀，方法追加 .intZipA 或 .intZipB。</param>
        /// <remarks>检测线程在持有 lockSaveImage 时调用。容量不足时跳过本轮，入队后保存线程持有高度数组引用。</remarks>
        private void QueueHeightImagesForSave(string pathPrefix)
        {
            int imageCount = cam.IsTwo ? 2 : 1;
            if (heightImagesToSave.Count + imageCount > 30)
            {
                ShowMessage($"内存中有{heightImagesToSave.Count}张int图未存进硬盘，跳过本次存图", Color.Yellow);
                return;
            }
            Int32Image imageA = new Int32Image(cam.ImageWidth, cam.ImageHeight, cam.XInterval, cam.YInterval, cam.DepthKen, cam.GetHeightImage(0));
            Int32Image imageB = cam.IsTwo ? new Int32Image(cam.ImageWidth, cam.ImageHeight, cam.XInterval, cam.YInterval, cam.DepthKen, cam.GetHeightImage(1)) : null;
            heightImagesToSave.Enqueue(new KeyValuePair<string, Int32Image>(pathPrefix + ".intZipA", imageA));
            if (imageB != null)
            {
                heightImagesToSave.Enqueue(new KeyValuePair<string, Int32Image>(pathPrefix + ".intZipB", imageB));
            }
        }

        /// <summary>
        /// 释放独占的 HALCON 图像，记录释放失败的异常，避免一幅图像的释放异常阻断其他资源的清理。
        /// </summary>
        /// <param name="image">需释放的图像，可以为空。调用结束后调用方不得再使用该图像。</param>
        private void DisposeDetectionImage(HObject image)
        {
            try
            {
                image?.Dispose();
            }
            catch (Exception ex)
            {
                ShowMessage("释放图像失败：" + ex.ToString(), Color.Red);
            }
        }

        /// <summary>
        /// 保存线程退出后释放因异常未保存的图像，并清空剩余数据引用。
        /// </summary>
        /// <remarks>由检测线程在等待保存线程结束后调用，不与图像写入操作并发。</remarks>
        private void ReleasePendingImages()
        {
            lock (lockSaveImage)
            {
                while (imagesToSave.Count > 0)
                {
                    DisposeDetectionImage(imagesToSave.Dequeue().Value);
                }
                heightImagesToSave.Clear();
                csvToSave.Clear();
            }
        }

        /// <summary>
        /// 独立保存图像、原始高度、CSV 和历史检测数据。当检测线程完成生产且队列全部处理后退出。
        /// </summary>
        /// <remarks>任务在队列锁内出队、锁外写入磁盘。每幅 HALCON 图像无论写入成功与否都由本线程释放。</remarks>
        void SaveImage()
        {
            try
            {
                while (true)
                {
                    KeyValuePair<string, HImage> image = default(KeyValuePair<string, HImage>);
                    KeyValuePair<string, Int32Image> heightImage = default(KeyValuePair<string, Int32Image>);
                    KeyValuePair<string, string> csv = default(KeyValuePair<string, string>);
                    lock (lockSaveImage)
                    {
                        if (imagesToSave.Count > 0) image = imagesToSave.Dequeue();
                        if (heightImagesToSave.Count > 0) heightImage = heightImagesToSave.Dequeue();
                        if (csvToSave.Count > 0) csv = csvToSave.Dequeue();
                    }

                    if (image.Key != null)
                    {
                        try
                        {
                            SaveQueuedFile(image.Key, () =>
                            {
                                switch (Path.GetExtension(image.Key))
                                {
                                    case ".png": image.Value.WriteImage("png 1", 0, image.Key); break;
                                    case ".jpg": image.Value.WriteImage("jpeg 80", 0, image.Key); break;
                                    case ".bmp": image.Value.WriteImage("bmp", 0, image.Key); break;
                                    case ".tif": image.Value.WriteImage("tiff", 0, image.Key); break;
                                    default: throw new NotSupportedException($"存图格式{Path.GetExtension(image.Key)}不支持");
                                }
                            }, "存图", () => imagesToSave.Count);
                        }
                        finally
                        {
                            DisposeDetectionImage(image.Value);
                        }
                    }
                    if (heightImage.Key != null)
                    {
                        SaveQueuedFile(heightImage.Key, () => heightImage.Value.Save(heightImage.Key), "存图", () => heightImagesToSave.Count);
                    }
                    if (csv.Key != null)
                    {
                        SaveQueuedFile(csv.Key, () =>
                        {
                            using (StreamWriter writer = new StreamWriter(csv.Key, true))
                            {
                                writer.WriteLine(csv.Value);
                            }
                        }, "写入", () => csvToSave.Count);
                    }

                    bool savingCompleted;
                    lock (lockSaveImage)
                    {
                        savingCompleted = imageSaveInputCompleted && imagesToSave.Count == 0 && heightImagesToSave.Count == 0 && csvToSave.Count == 0;
                    }

                    // 先确认生产者已结束，再保存历史索引，避免最后一条记录在退出时尚未持久化。
                    lock (lockSaveList)
                    {
                        if (needSave)
                        {
                            bool countSaved = false;
                            try
                            {
                                CountData.SaveCountData(counts);
                                countSaved = true;
                            }
                            catch (Exception ex)
                            {
                                ShowMessage("保存检测计数失败：" + ex.ToString(), Color.Red);
                            }
                            SaveList();
                            if (!countSaved) needSave = true;
                        }
                    }
                    if (savingCompleted) break;
                    Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("自动保存数据线程异常：" + ex.ToString(), Color.Red);
                stop = true;
            }
        }

        /// <summary>
        /// 创建目标文件目录，执行一次同步写入，并记录耗时和剩余任务数。写入失败时记录异常后继续保存其他任务。
        /// </summary>
        /// <param name="path">完整的目标文件路径。</param>
        /// <param name="save">实际文件写入操作，由保存线程在队列锁外执行。</param>
        /// <param name="operation">日志中的操作名称，例如存图或写入。</param>
        /// <param name="remainingCount">读取对应队列中待保存任务数的委托，由方法在队列锁内调用。</param>
        private void SaveQueuedFile(string path, Action save, string operation, Func<int> remainingCount)
        {
            try
            {
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                string directory = Path.GetDirectoryName(path);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                    ShowMessage("创建文件夹" + directory);
                }
                long createTime = stopwatch.ElapsedMilliseconds;
                stopwatch.Restart();
                save();
                long writeTime = stopwatch.ElapsedMilliseconds;
                int remaining;
                lock (lockSaveImage)
                {
                    remaining = remainingCount();
                }
                ShowMessage($"{path} {operation}进硬盘完成，其中创建目录耗时{createTime}ms，{operation}耗时{writeTime}ms，剩余{remaining}张");
            }
            catch (Exception ex)
            {
                ShowMessage(operation + "异常：" + ex.ToString(), Color.Red);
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
        /// <summary>
        /// 一条检测历史记录，包含显示用的测量值、判定结果、配置和表格内容。
        /// 截图独立存放在磁盘，仅保存相对文件名，不持有 HALCON 图像对象。
        /// </summary>
        /// <remarks>由界面线程添加或删除，保存线程在 lockSaveList 保护下序列化记录集合。</remarks>
        [Serializable]
        private sealed class HistoryRecord
        {
            /// <summary>本轮检测的测量数据，采集失败时可以为空。</summary>
            public Data Data;
            /// <summary>本轮逐字符及整体判定，检测失败时可以为空。</summary>
            public bResult Result;
            /// <summary>用于显示测量公差和换算比例的车型配置，旧记录缺失时可以为空。</summary>
            public GeneralSet GeneralSet;
            /// <summary>历史表格的时间、车型、生产连番、车架号和判定文本。</summary>
            public string[] Columns;
            /// <summary>历史截图的 PNG 文件名，截图保存失败或缺失时为空。</summary>
            public string ImageFile;
        }

        readonly List<HistoryRecord> historyRecords = new List<HistoryRecord>();
        readonly List<string> historyImagesToDelete = new List<string>();
        readonly string historyDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "temp");
        /// <summary>历史截图目录，仅存放本模块生成的独立 PNG 截图。</summary>
        string HistoryImageDirectory => Path.Combine(historyDirectory, "history-images");
        const int showResultCountMax = 1000;
        // 旧版图片以完整列表序列化，启动迁移前限制记录数和文件大小，避免为了少量截图加载整个大文件。
        const int legacyImageMigrationLimit = 50;
        const long legacyImageFileSizeLimit = 32L * 1024 * 1024;
        // 为随后相机、视觉模板加载预留至少 1 GiB，另外按旧文件大小的 8 倍保守估算解码和临时对象开销。
        const long legacyMigrationReservedBytes = 1024L * 1024 * 1024;
        const int legacyMigrationMemoryFactor = 8;

        /// <summary>
        /// Windows MEMORYSTATUSEX 内存状态结构，对应 GlobalMemoryStatusEx 接口的原生数据布局。
        /// 除长度和占用比例外，容量字段均以字节为单位；调用前必须初始化 Length，其他字段由系统填充。
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct MemoryStatusEx
        {
            /// <summary>结构体的字节长度，调用前必须设置。</summary>
            public uint Length;
            /// <summary>当前物理内存使用百分比，取值为 0 至 100。</summary>
            public uint MemoryLoad;
            /// <summary>系统物理内存总量。</summary>
            public ulong TotalPhysical;
            /// <summary>当前可用物理内存量。</summary>
            public ulong AvailablePhysical;
            /// <summary>系统或当前进程允许的提交上限。</summary>
            public ulong TotalPageFile;
            /// <summary>当前进程可继续提交的内存量。</summary>
            public ulong AvailablePageFile;
            /// <summary>当前进程的用户态虚拟地址空间总量。</summary>
            public ulong TotalVirtual;
            /// <summary>当前进程尚未保留或提交的虚拟地址空间。</summary>
            public ulong AvailableVirtual;
            /// <summary>Windows 保留字段，接口返回零。</summary>
            public ulong AvailableExtendedVirtual;
        }

        /// <summary>
        /// 通过 Windows 系统接口获取当前内存容量和可用量，用于判断是否可以迁移旧版图片。
        /// </summary>
        /// <param name="buffer">用于接收内存状态的结构体引用，调用前将 Length 设置为结构字节大小，成功时由系统填写其余字段。</param>
        /// <returns>系统查询成功时返回 true，失败时返回 false，可通过 Marshal.GetLastWin32Error 获取错误代码。</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);

        /// <summary>
        /// 生成当前检测结果窗口的截图并保存到磁盘，随后在界面线程将检测记录加入历史表格。
        /// 历史数据最多保留最近 1000 条，淘汰的图片在索引成功保存后删除。
        /// </summary>
        /// <param name="dateTime">本轮检测完成的本地时间。</param>
        /// <param name="carKind">本轮车型编号的显示文本。</param>
        /// <param name="VINID">生产连番。</param>
        /// <param name="chars">本轮接收到的车架号。</param>
        /// <param name="bResult">整车检测是否合格。</param>
        /// <param name="data">测量结果，检测失败时允许为空。</param>
        /// <param name="result">各项检测判定，检测失败时允许为空。</param>
        /// <param name="gSet">本轮车型的显示和公差配置。</param>
        /// <remarks>检测线程调用。截图写入失败时仍保留检测数据；历史索引由保存线程写入。</remarks>
        void ShowResultLog(DateTime dateTime, string carKind, string VINID, string chars, bool bResult, Data data, bResult result, GeneralSet gSet)
        {
            string imageFile = null;
            try
            {
                imageFile = CaptureHistoryImage();
            }
            catch (Exception ex)
            {
                ShowMessage("保存历史截图失败：" + ex.ToString(), Color.Red);
            }

            bool inserted = false;
            try
            {
                var record = new HistoryRecord
                {
                    Data = data,
                    Result = result,
                    GeneralSet = gSet,
                    ImageFile = imageFile,
                    Columns = new[] { dateTime.ToString("yyyy-MM-dd HH:mm:ss"), carKind, VINID, chars, bResult ? "OK" : "NG" }
                };
                dataGridViewResultLog.Invoke(new Action(() =>
                {
                    lock (lockSaveList)
                    {
                        dataGridViewResultLog.Rows.Insert(0, record.Columns);
                        historyRecords.Insert(0, record);
                        inserted = true;
                        dataGridViewResultLog.Rows[0].DefaultCellStyle.BackColor = bResult ? Color.White : Color.Red;
                        dataGridViewResultLog.CurrentCell = null;
                        while (historyRecords.Count > showResultCountMax)
                        {
                            int index = historyRecords.Count - 1;
                            string oldImage = historyRecords[index].ImageFile;
                            if (!string.IsNullOrEmpty(oldImage)) historyImagesToDelete.Add(oldImage);
                            historyRecords.RemoveAt(index);
                            dataGridViewResultLog.Rows.RemoveAt(index);
                        }
                    }
                }));
            }
            catch (Exception ex)
            {
                ShowMessage("更新历史检测记录失败：" + ex.ToString(), Color.Red);
            }
            finally
            {
                if (!inserted && !string.IsNullOrEmpty(imageFile))
                {
                    DeleteHistoryImage(imageFile);
                }
            }
        }

        /// <summary>
        /// 获取当前 HALCON 窗口内容，裁剪包含有效像素的矩形，生成一张独立的历史截图。
        /// </summary>
        /// <returns>成功保存的 PNG 文件名，位于历史截图目录内。</returns>
        /// <remarks>所有临时图像及区域均在方法返回或发生异常时释放；窗口内容全黑时保存完整截图。</remarks>
        private string CaptureHistoryImage()
        {
            using (HImage windowImage = HalconWindow.DumpWindowImage())
            {
                HRegion region = null;
                try
                {
                    for (int i = 1; i <= windowImage.CountChannels(); i++)
                    {
                        using (HImage channel = windowImage.AccessChannel(i))
                        using (HRegion channelRegion = channel.Threshold(1, 255d))
                        {
                            HRegion union = region == null ? channelRegion.Clone() : region.Union2(channelRegion);
                            region?.Dispose();
                            region = union;
                        }
                    }

                    if (region == null || region.Area.D <= 0)
                    {
                        return SaveHistoryImage(windowImage);
                    }
                    region.SmallestRectangle1(out int row1, out int column1, out int row2, out int column2);
                    using (HImage domain = windowImage.Rectangle1Domain(Math.Max(0, row1 - 1), Math.Max(0, column1 - 1), row2, column2))
                    using (HImage cropped = domain.CropDomain())
                    {
                        return SaveHistoryImage(cropped);
                    }
                }
                finally
                {
                    region?.Dispose();
                }
            }
        }

        /// <summary>
        /// 将给定历史截图以唯一文件名保存为无损 PNG，避免历史记录持有非托管图像内存。
        /// </summary>
        /// <param name="image">有效的 HALCON 图像对象，由调用方持有和释放，方法不取得图像所有权。</param>
        /// <returns>生成的相对文件名。</returns>
        /// <remarks>磁盘写入失败时抛出异常供调用方记录，并尝试清除未写完整的文件。</remarks>
        private string SaveHistoryImage(HObject image)
        {
            Directory.CreateDirectory(HistoryImageDirectory);
            string fileName = Guid.NewGuid().ToString("N") + ".png";
            string path = Path.Combine(HistoryImageDirectory, fileName);
            try
            {
                HOperatorSet.WriteImage(image, "png 1", 0, path);
                return fileName;
            }
            catch
            {
                DeleteHistoryImage(fileName);
                throw;
            }
        }

        /// <summary>
        /// 读取对应历史记录的截图并显示到 HALCON 窗口，显示完成后及时释放图像。
        /// </summary>
        /// <param name="index">历史表格的行索引，超出记录范围时直接返回。</param>
        /// <remarks>由界面线程调用，截图缺失或读取失败时清空图像窗口并记录异常。</remarks>
        private void ShowHistoryImage(int index)
        {
            if (index < 0 || index >= historyRecords.Count) return;
            ShowImage(null);
            string imageFile = historyRecords[index].ImageFile;
            if (string.IsNullOrEmpty(imageFile)) return;
            try
            {
                using (HImage image = new HImage(Path.Combine(HistoryImageDirectory, imageFile)))
                {
                    ShowImage(image);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("读取历史截图失败：" + ex.ToString(), Color.Yellow);
            }
        }

        /// <summary>
        /// 删除由本模块生成且已不再被历史索引引用的截图文件。
        /// </summary>
        /// <param name="fileName">截图的相对文件名，必须为本模块生成的 GUID PNG 文件名。</param>
        /// <returns>删除成功或文件已不存在时返回 true；文件名无效或删除失败时返回 false。</returns>
        /// <remarks>只允许删除历史截图目录中的指定文件；删除失败时记录异常，后续保存或启动时可再次清理。</remarks>
        private bool DeleteHistoryImage(string fileName)
        {
            if (string.IsNullOrEmpty(fileName) || Path.GetFileName(fileName) != fileName ||
                !string.Equals(Path.GetExtension(fileName), ".png", StringComparison.OrdinalIgnoreCase) ||
                !Guid.TryParseExact(Path.GetFileNameWithoutExtension(fileName), "N", out Guid unused))
            {
                return false;
            }
            try
            {
                File.Delete(Path.Combine(HistoryImageDirectory, fileName));
                return true;
            }
            catch (Exception ex)
            {
                ShowMessage("清理历史截图失败：" + ex.ToString(), Color.Yellow);
                return false;
            }
        }

        /// <summary>
        /// 以单一索引文件完整保存检测历史，使截图和对应的测量数据保持一致。
        /// 索引写入临时文件成功后，将原索引改名为备份，再提交新索引。异常中断时可通过备份恢复上一份有效记录。
        /// </summary>
        /// <remarks>保存线程持有 lockSaveList 时调用，或在启动加载过程中由界面线程调用。
        /// 成功提交索引后才删除被淘汰的截图，写入失败时保留待保存状态供后续重试。</remarks>
        void SaveList()
        {
            string indexPath = Path.Combine(historyDirectory, "history.dat");
            string tempPath = indexPath + ".tmp";
            string backupPath = indexPath + ".bak";
            try
            {
                Directory.CreateDirectory(historyDirectory);
                using (FileStream stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    new BinaryFormatter().Serialize(stream, historyRecords);
                    stream.Flush(true);
                }
                if (File.Exists(indexPath))
                {
                    // 保留上一份索引，避免替换文件所需的额外 ACL 权限以及进程中断导致索引丢失。
                    if (File.Exists(backupPath)) File.Delete(backupPath);
                    File.Move(indexPath, backupPath);
                }
                File.Move(tempPath, indexPath);
                needSave = false;
                if (File.Exists(backupPath)) File.Delete(backupPath);
                historyImagesToDelete.RemoveAll(DeleteHistoryImage);
            }
            catch (Exception ex)
            {
                ShowMessage("保存历史数据失败：" + ex.ToString(), Color.Red);
            }
        }

        /// <summary>
        /// 从旧版历史文件中读取指定类型的列表，用于首次迁移历史记录。
        /// </summary>
        /// <typeparam name="T">原列表中元素的序列化类型，与旧文件保存时的类型一致。</typeparam>
        /// <param name="fileName">旧版 temp 目录中的历史数据文件名。</param>
        /// <returns>反序列化后的列表；文件不存在或内容为空时返回空列表。</returns>
        /// <remarks>文件格式损坏或反序列化失败时抛出异常，避免覆盖无法读取的旧版历史文件。</remarks>
        private List<T> ReadLegacyHistory<T>(string fileName)
        {
            string path = Path.Combine(historyDirectory, fileName);
            if (!File.Exists(path)) return new List<T>();
            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                return (List<T>)new BinaryFormatter().Deserialize(stream) ?? new List<T>();
            }
        }

        /// <summary>
        /// 在首次启动迁移旧版图片时，先检查对应记录数量、文件大小以及可用系统内存，再决定是否反序列化图片列表。
        /// 旧版 BinaryFormatter 文件无法按列表索引单独读取图片，因此超出预算时跳过整个图片文件，防止大量 HALCON 对象同时创建。
        /// </summary>
        /// <param name="historyRecordCount">旧版历史表格中的记录数量，用于估计对应图片数。必须大于零且不超过迁移数量上限才尝试读取。</param>
        /// <returns>允许迁移且加载成功时返回旧版图片列表，文件不存在、超限或加载失败时返回空列表。</returns>
        /// <remarks>
        /// 在界面线程启动阶段调用，不修改旧版图片文件。返回列表中的 HALCON 对象由调用方逐一释放。
        /// 文件大小和内存检查属于保守估算，不能确定非托管解码的实际峰值；如无法获取系统内存信息则跳过迁移。
        /// </remarks>
        private List<HObject> ReadLegacyHistoryImages(int historyRecordCount)
        {
            string path = Path.Combine(historyDirectory, "listHObjects");
            if (!File.Exists(path) || historyRecordCount <= 0) return new List<HObject>();

            if (historyRecordCount > legacyImageMigrationLimit)
            {
                ShowMessage($"旧版历史记录共{historyRecordCount}条，超过启动时的{legacyImageMigrationLimit}张图片迁移限制，跳过旧图片文件，保留历史检测数据及原文件。", Color.Yellow);
                return new List<HObject>();
            }

            try
            {
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (stream.Length > legacyImageFileSizeLimit)
                    {
                        ShowMessage($"旧版历史图片文件为{stream.Length / 1048576.0:F1} MiB，超过{legacyImageFileSizeLimit / 1048576} MiB限制，跳过图片迁移。", Color.Yellow);
                        return new List<HObject>();
                    }

                    // 同时检查可用物理内存、可提交内存和进程虚拟地址空间，以其中最小值作为当前预算。
                    ulong requiredBytes = (ulong)(legacyMigrationReservedBytes + stream.Length * legacyMigrationMemoryFactor);
                    var memory = new MemoryStatusEx { Length = (uint)Marshal.SizeOf(typeof(MemoryStatusEx)) };
                    if (!GlobalMemoryStatusEx(ref memory))
                    {
                        throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                    }
                    ulong availableBytes = Math.Min(memory.AvailablePhysical, Math.Min(memory.AvailablePageFile, memory.AvailableVirtual));
                    if (availableBytes < requiredBytes)
                    {
                        ShowMessage($"当前可用内存{availableBytes / 1048576.0:F0} MiB，旧图片迁移需至少{requiredBytes / 1048576.0:F0} MiB，跳过旧图片文件。", Color.Yellow);
                        return new List<HObject>();
                    }

                    return (List<HObject>)new BinaryFormatter().Deserialize(stream) ?? new List<HObject>();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("读取旧版历史图片失败，保留旧文件并继续加载检测记录：" + ex.ToString(), Color.Yellow);
                return new List<HObject>();
            }
        }

        /// <summary>
        /// 首次使用新历史格式时读取旧版检测记录，并在符合数量、文件大小和内存预算时迁移最近的 HALCON 截图。
        /// 图片加载被跳过时仍将历史测量数据、判定及表格内容完整存入新索引。
        /// </summary>
        /// <remarks>软件启动时由界面线程调用。迁移期间仍保留旧版文件作为恢复依据，所有反序列化出来的 HALCON 对象在迁移后释放。</remarks>
        private void LoadLegacyHistory()
        {
            List<string[]> columns = ReadLegacyHistory<string[]>("listStrings");
            List<Data> datas = ReadLegacyHistory<Data>("listDatas");
            List<bResult> results = ReadLegacyHistory<bResult>("listbResults");
            List<GeneralSet> sets = ReadLegacyHistory<GeneralSet>("listGeneralSets");
            List<HObject> images = ReadLegacyHistoryImages(columns.Count);
            try
            {
                for (int i = 0; i < Math.Min(columns.Count, showResultCountMax); i++)
                {
                    string[] cells = columns[i];
                    if (cells == null || (cells.Length != 4 && cells.Length != 5)) continue;
                    string imageFile = null;
                    // 即使旧版表格和图片数量不一致，也最多将限定数量的图片转换到新目录。
                    if (i < legacyImageMigrationLimit && i < images.Count && images[i] != null)
                    {
                        try
                        {
                            imageFile = SaveHistoryImage(images[i]);
                        }
                        catch (Exception ex)
                        {
                            ShowMessage("迁移历史截图失败：" + ex.ToString(), Color.Yellow);
                        }
                        finally
                        {
                            DisposeDetectionImage(images[i]);
                            images[i] = null;
                        }
                    }
                    historyRecords.Add(new HistoryRecord
                    {
                        Columns = cells.Length == 4 ? new[] { cells[0], "", cells[1], cells[2], cells[3] } : cells,
                        Data = i < datas.Count ? datas[i] : null,
                        Result = i < results.Count ? results[i] : null,
                        GeneralSet = i < sets.Count ? sets[i] : null,
                        ImageFile = imageFile
                    });
                }
            }
            finally
            {
                foreach (HObject image in images)
                {
                    DisposeDetectionImage(image);
                }
            }
            needSave = true;
            SaveList();
        }

        /// <summary>
        /// 加载历史检测索引，兼容旧版列表文件，并在窗口显示最近的历史记录。
        /// </summary>
        /// <remarks>启动时由界面线程调用。独立截图只在实际查看时加载，不在启动阶段恢复到内存。</remarks>
        void LoadList()
        {
            try
            {
                string indexPath = Path.Combine(historyDirectory, "history.dat");
                string backupPath = indexPath + ".bak";
                string loadPath = File.Exists(indexPath) ? indexPath : backupPath;
                if (File.Exists(loadPath))
                {
                    using (FileStream stream = new FileStream(loadPath, FileMode.Open, FileAccess.Read))
                    {
                        var records = (List<HistoryRecord>)new BinaryFormatter().Deserialize(stream);
                        historyRecords.AddRange(records.Take(showResultCountMax));
                    }
                    if (loadPath == backupPath)
                    {
                        needSave = true;
                        SaveList();
                    }
                }
                else if (File.Exists(Path.Combine(historyDirectory, "listStrings")))
                {
                    LoadLegacyHistory();
                }

                foreach (HistoryRecord record in historyRecords)
                {
                    int index = dataGridViewResultLog.Rows.Add(record.Columns);
                    dataGridViewResultLog.Rows[index].DefaultCellStyle.BackColor = record.Columns[record.Columns.Length - 1] == "OK" ? Color.White : Color.Red;
                }
                if (historyRecords.Count > 0)
                {
                    dataGridViewResultLog.FirstDisplayedScrollingRowIndex = 0;
                    dataGridViewResultLog_CellDoubleClick(dataGridViewResultLog, new DataGridViewCellEventArgs(0, 0));
                }

                // 上次异常退出可能遗留尚未进入有效索引的截图，仅在成功加载或保存索引后清理。
                if (File.Exists(indexPath) && !needSave && Directory.Exists(HistoryImageDirectory))
                {
                    var referencedImages = new HashSet<string>(historyRecords.Select(record => record.ImageFile), StringComparer.OrdinalIgnoreCase);
                    foreach (string path in Directory.EnumerateFiles(HistoryImageDirectory, "*.png", SearchOption.TopDirectoryOnly))
                    {
                        string fileName = Path.GetFileName(path);
                        if (!referencedImages.Contains(fileName))
                        {
                            DeleteHistoryImage(fileName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("加载历史数据失败：" + ex.ToString(), Color.Yellow);
            }
        }

        /// <summary>
        /// 双击历史表格时显示对应的检测测量值、判定结果及截图。
        /// </summary>
        /// <param name="sender">触发事件的历史检测表格。</param>
        /// <param name="e">表格事件参数，包含被双击的行索引。</param>
        /// <remarks>界面线程调用。忽略表头和无效行，截图仅在查看期间占用内存。</remarks>
        private void dataGridViewResultLog_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= historyRecords.Count) return;

            HistoryRecord record = historyRecords[e.RowIndex];
            ClearResult();
            if (record.GeneralSet != null)
            {
                ShowResult(record.Data, record.Result, record.GeneralSet);
            }
            ShowHistoryImage(e.RowIndex);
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
        /// <summary>
        /// 经操作员确认后设置跳过开始信号的标志，由检测线程在下一次等待信号时消费该标志。
        /// </summary>
        /// <param name="sender">触发操作的按钮控件。</param>
        /// <param name="e">按钮点击事件参数。</param>
        /// <remarks>由界面线程调用，本方法不创建检测或清理线程。</remarks>
        private void buttonSkipStart_Click(object sender, EventArgs e)
        {
            if (!bSkipStart)
            {
                if (DialogResult.OK == MessageBox.Show("是否确定跳过开始信号？", "提示", MessageBoxButtons.OKCancel))
                {
                    bSkipStart = true;
                }
            }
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
