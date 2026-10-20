using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Camera
{
    internal class LJX8
    {
        LJX8SubParam SubParam = new LJX8SubParam();
        int _id;
        string _ip;
        ushort _port;

        public event Action<string> ErrStr;
        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;
        string Rc2String(int rc)
        {
            try
            {
                return "失败信息：" + ((LJX8_Rc)rc).ToString();
            }
            catch (Exception)
            {
                return "失败代码：" + rc;
            }
        }
        public LJX8(int DeviceId)
        {
            _id = DeviceId;
        }

        #region 连接断开
        public bool IsConnect { get { return _isConnect; } }
        bool _isConnect = false;
        public bool Open(string ip, ushort port)
        {
            _ip = ip;
            _port = port;

            if (_isConnect)
            {
                Close();
            }
            Thread.Sleep(50);
            int rc = connect(ip, port);
            if (0 != rc)
            {
                _errMsg = Rc2String(rc);
                return false;
            }
            _isConnect = true;
            return true;
        }
        int connect(string ip, ushort port)
        {
            LJX8IF_ETHERNET_CONFIG ip_port = new LJX8IF_ETHERNET_CONFIG();
            string[] ips = ip.Split(new char[] { '.' });
            ip_port.abyIpAddress = new byte[] { Convert.ToByte(ips[0]), Convert.ToByte(ips[1]), Convert.ToByte(ips[2]), Convert.ToByte(ips[3]) };
            ip_port.wPortNo = port;
            return NativeMethods.LJX8IF_EthernetOpen(_id, ref ip_port);
        }

        public bool Close()
        {
            int rc = disconnect();
            if (0 != rc)
            {
                _errMsg = Rc2String(rc);
                return false;
            }
            _isConnect = false;
            return true;
        }
        int disconnect()
        {
            return NativeMethods.LJX8IF_CommunicationClose(_id);
        }

        #endregion

        #region 采集变量
        int _originEncoder = 0;//原点编码器值
        int sEncoder = 0;//截取开始编码器值
        int eEncoder = 0;//截取结束编码器值

        //相机数据
        public int[] _camHeightData32;
        public int[] _camGrayData32;
        public byte[] _camGrayData;

        //图片数据
        public int[] _imageHeightData;
        public int[] _imageGrayData32;
        public byte[] _imageGrayData;

        public bool Refresh = false;

        public int CamFinish { get { return _camFinish; } }
        int _camFinish = 0;

        bool _stop = true;

        Thread threadGetEncoder;

        #endregion

        #region 采集过程

        public bool InitSet(LJX8SubParam subParam)
        {
            SubParam = subParam;
            _callback = ReceiveHighSpeed;
            int rc = 0;
            rc = NativeMethods.LJX8IF_ChangeActiveProgram(_id, 0);
            if (0 != rc)
            {
                _errMsg = "切换活动程序失败," + Rc2String(rc);
                return false;
            }
            rc = NativeMethods.LJX8IF_SetXpitch(_id, (int)(SubParam.xInterval * 10000));
            if (0 != rc)
            {
                _errMsg = "变更轮廓的 X 间隔失败," + Rc2String(rc);
                return false;
            }
            if (!SetSetting(Setting.Common.灰度输出.Get(SubParam.isOutPutGray)))
            {
                _errMsg = "灰度输出设置失败";
                return false;
            }
            if (!SetSetting(Setting.Program.触发模式.Get(ProgramNumber.Program00, (E触发模式)Enum.Parse(typeof(E触发模式), SubParam.TRIG_MODE))))
            {
                _errMsg = "触发模式设置失败";
                return false;
            }

            if (!SetSetting(Setting.Program.测量范围X方向.Get(ProgramNumber.Program00, (E测量范围X方向)Enum.Parse(typeof(E测量范围X方向), SubParam.xProportion), SubParam.xCentre)))
            {
                _errMsg = "测量范围X方向设置失败";
                return false;
            }
            if (!SetSetting(Setting.Program.测量范围Z方向.Get(ProgramNumber.Program00, (E测量范围Z方向)Enum.Parse(typeof(E测量范围Z方向), SubParam.zProportion), SubParam.zCentre)))
            {
                _errMsg = "测量范围Z方向设置失败";
                return false;
            }
            if (!SetSetting(Setting.Program.采样周期.Get(ProgramNumber.Program00, (Hz)Enum.Parse(typeof(Hz), SubParam.hz))))
            {
                _errMsg = "采样周期设置失败";
                return false;
            }
            if (!SetSetting(Setting.Program.间隔.Get(ProgramNumber.Program00, true)))
            {
                _errMsg = "间隔设置失败";
                return false;
            }
            if (!SetSetting(Setting.Program.间隔点数.Get(ProgramNumber.Program00, (ushort)Math.Abs(SubParam.encoderScale))))
            {
                _errMsg = "间隔点数设置失败";
                return false;
            }
            if (!SetSetting(Setting.Program.批处理测量.Get(ProgramNumber.Program00, true)))
            {
                _errMsg = "批处理测量设置失败";
                return false;
            }
            if (!SetSetting(Setting.Program.批处理点数.Get(ProgramNumber.Program00, (ushort)SubParam.camLength)))
            {
                _errMsg = "批处理点数设置失败";
                return false;
            }

            //更新设置
            uint error = 0;
            rc = NativeMethods.LJX8IF_ReflectSetting(_id, (byte)LJX8IF_SETTING_DEPTH.LJX8IF_SETTING_DEPTH_RUNNING, ref error);
            if ((int)LJX8_Rc.Ok != rc || error != 0)
            {
                _errMsg = "更新设置失败";

                //还原设置
                rc = NativeMethods.LJX8IF_RewriteTemporarySetting(_id, (byte)LJX8IF_SETTING_DEPTH.LJX8IF_SETTING_DEPTH_RUNNING);
                _errMsg = rc == 0 ? "更新设置失败，还原设置成功" : "更新设置失败，还原设置失败";
                return false;
            }

            rc = FinalizeHighSpeedDataCommunication();
            if (0 != rc)
            {
                _errMsg = "InitSet结束高速通道失败," + Rc2String(rc);
                return false;
            }
            rc = InitializeHighSpeedDataCommunication(_ip, _port, (ushort)(_port + 1), 1000);
            if (0 != rc)
            {
                _errMsg = "InitSet初始化高速通道失败," + Rc2String(rc);
                return false;
            }
            return true;
        }
        public bool InitData()
        {
            try
            {
                _camHeightData32 = new int[SubParam.camWidth * SubParam.camLength];
                _camGrayData32 = new int[SubParam.camWidth * SubParam.camLength];
                _camGrayData = new byte[SubParam.camWidth * SubParam.camLength];
                Parallel.For(0, SubParam.camWidth, j =>
                {
                    _camHeightData32[j] = -1000000000;
                    _camGrayData32[j] = 0;
                    _camGrayData[j] = 0;
                });
                Parallel.For(0, SubParam.camLength, i =>
                {
                    Buffer.BlockCopy(_camHeightData32, 0, _camHeightData32, SubParam.camWidth * sizeof(int) * i, SubParam.camWidth * sizeof(int));
                    Buffer.BlockCopy(_camGrayData32, 0, _camGrayData32, SubParam.camWidth * sizeof(int) * i, SubParam.camWidth * sizeof(int));
                    Buffer.BlockCopy(_camGrayData, 0, _camGrayData, SubParam.camWidth * i, SubParam.camWidth);
                });

                _imageHeightData = new int[SubParam.imageWidth * SubParam.imageHeight];
                _imageGrayData32 = new int[SubParam.imageWidth * SubParam.imageHeight];
                _imageGrayData = new byte[SubParam.imageWidth * SubParam.imageHeight];
                Parallel.For(0, SubParam.imageWidth, j =>
                {
                    _imageHeightData[j] = -1000000000;
                    _imageGrayData32[j] = 0;
                    _imageGrayData[j] = 0;
                });
                Parallel.For(0, SubParam.imageHeight, i =>
                {
                    Buffer.BlockCopy(_imageHeightData, 0, _imageHeightData, SubParam.imageWidth * sizeof(int) * i, SubParam.imageWidth * sizeof(int));
                    Buffer.BlockCopy(_imageGrayData32, 0, _imageGrayData32, SubParam.imageWidth * sizeof(int) * i, SubParam.imageWidth * sizeof(int));
                    Buffer.BlockCopy(_imageGrayData, 0, _imageGrayData, SubParam.imageWidth * i, SubParam.imageWidth);
                });
            }
            catch (Exception ex)
            {
                _errMsg = "初始化数据失败：" + ex.Message;
                return false;
            }
            return true;
        }
        public void ClearData()
        {
            //相机数据
            _camHeightData32 = null;
            _camGrayData32 = null;
            _camGrayData = null;

            //图片数据
            _imageHeightData = null;
            _imageGrayData32 = null;
            _imageGrayData = null;
        }

        public bool Start(bool trigger, int startOffset, int imageOffset)
        {
            try
            {
                if (!_stop || threadGetEncoder != null && threadGetEncoder.IsAlive)
                {
                    _errMsg = "上一个采集流程未结束";
                    return false;
                }
                int rc = 0;
                //运行后触发和脉冲计数会清零
                rc = NativeMethods.LJX8IF_ClearMemory(_id);
                if (0 != rc)
                {
                    _errMsg = "清除内存失败," + Rc2String(rc);
                    return false;
                }
                Thread.Sleep(50);
                uint triggerCount = uint.MaxValue;
                rc = NativeMethods.LJX8IF_GetTriggerAndPulseCount(_id, ref triggerCount, ref _originEncoder);
                if (0 != rc)
                {
                    _errMsg = "获取触发和脉冲计数失败," + Rc2String(rc);
                    return false;
                }
                sEncoder = _originEncoder + (imageOffset + 1) * SubParam.encoderScale;//截取开始编码器值
                eEncoder = sEncoder + SubParam.imageHeight * SubParam.encoderScale;//截取结束编码器值

                if (!InitData())
                {
                    //str_Err = "初始化数据失败";
                    return false;
                }

                //高速通道
                //if (!InitializeHighSpeedDataCommunication(_ip, _port, (ushort)(_port + 1), 1000))
                //{
                //    str_Err = "初始化高速通道失败";
                //    return -6;
                //}
                rc = PreStartHighSpeedDataCommunication();
                if (0 != rc)
                {
                    _errMsg = "准备高速通道失败," + Rc2String(rc);
                    return false;
                }
                rc = StartHighSpeedDataCommunication();
                if (0 != rc)
                {
                    _errMsg = "开始高速通道失败," + Rc2String(rc);
                    return false;
                }
                rc = ControlLaser(true);
                if (0 != rc)
                {
                    _errMsg = "打开激光失败," + Rc2String(rc);
                    ErrStr?.Invoke("控制器" + _id + _errMsg);
                    return false;
                }

                _listEncoder.Clear();
                _listImagIndex.Clear();
                _camFinish = 0;
                _imageLine = 0;
                _copyNum = 0;
                _finishNum = 0;
                _stop = false;

                if (!trigger)
                {//软
                    if (SubParam.TRIG_MODE == Enum.GetName(typeof(E触发模式), E触发模式.编码器触发))
                    {
                        threadGetEncoder = null;
                        threadGetEncoder = new Thread(StartWithEncoder);
                        threadGetEncoder.Start(startOffset);
                    }
                    else//连续触发不可带偏移量
                    {
                        threadGetEncoder = null;
                        threadGetEncoder = new Thread(StartWithEncoder);
                        threadGetEncoder.Start(0);
                    }
                }
            }
            catch (Exception ex)
            {
                _errMsg = ex.Message;
                return false;
            }

            return true;
        }
        void StartWithEncoder(object offset)
        {
            int startEncoder = _originEncoder + (int)offset * SubParam.encoderScale;
            uint triggerCount = uint.MaxValue;
            int nowEncoder = _originEncoder;
            while (!_stop)
            {
                if ((SubParam.encoderScale > 0 && nowEncoder >= startEncoder) || (SubParam.encoderScale <= 0 && nowEncoder <= startEncoder))
                {
                    int rc1 = NativeMethods.LJX8IF_StartMeasure(_id);
                    if (0 != rc1)
                    {
                        _errMsg = "开始批处理失败," + Rc2String(rc1);
                        ErrStr?.Invoke("控制器" + _id + _errMsg);
                        return;
                    }
                    break;
                }
                //获取编码器值
                int rc = NativeMethods.LJX8IF_GetTriggerAndPulseCount(_id, ref triggerCount, ref nowEncoder);
                if (0 != rc)
                {
                    _errMsg = "获取触发和脉冲计数失败," + Rc2String(rc);
                    ErrStr?.Invoke("控制器" + _id + _errMsg);
                    _camFinish = -3;
                    return;
                }
                Thread.Sleep(5);
            }
        }


        public bool Stop()
        {
            if (!_stop)
            {
                _stop = true;
                int rc = NativeMethods.LJX8IF_StopMeasure(_id);
                int rc2 = StopHighSpeedDataCommunication();
                int rc3 = ControlLaser(false);
                _errMsg = string.Empty;
                if (0 != rc)
                {
                    _errMsg += $"停止批处理失败,{Rc2String(rc)}。";
                    //ErrStr?.Invoke(str_Err);
                }
                if (0 != rc2)
                {
                    _errMsg += $"停止高速通道失败,{Rc2String(rc)}。";
                    //ErrStr?.Invoke(str_Err);
                }
                if (0 != rc3)
                {
                    _errMsg += $"关闭激光失败,{Rc2String(rc)}。";
                }
                //if (!FinalizeHighSpeedDataCommunication())
                //{
                //    str_Err = "结束高速通道失败";
                //    ErrStr?.Invoke(str_Err);
                //}
                return rc == 0;
            }
            return true;
        }


        #endregion

        #region 高速通道

        object _lock = new object();

        #region int数组

        private HighSpeedDataCallBack _callback;

        public int InitializeHighSpeedDataCommunication(string ip, ushort port, ushort highSpeedPort, uint callBackCount)
        {
            LJX8IF_ETHERNET_CONFIG ip_port = new LJX8IF_ETHERNET_CONFIG();
            string[] ips = ip.Split(new char[] { '.' });
            ip_port.abyIpAddress = new byte[] { Convert.ToByte(ips[0]), Convert.ToByte(ips[1]), Convert.ToByte(ips[2]), Convert.ToByte(ips[3]) };
            ip_port.wPortNo = port;
            int rc = NativeMethods.LJX8IF_InitializeHighSpeedDataCommunication(_id, ref ip_port, highSpeedPort, _callback, callBackCount, (uint)_id);
            return rc;
        }

        /// <summary>
        /// 已采集数量
        /// </summary>
        public int FinishNum { get { return _finishNum; } }
        int _finishNum = 0;
        int _imageLine = 0;
        int _copyNum = 0;
        List<int> _listImagIndex = new List<int>();
        List<int> _listEncoder = new List<int>();

        private void ReceiveHighSpeed(IntPtr pBuffer, uint dwSize, uint dwCount, uint dwNotify, uint dwUser)
        {
            lock (_lock)
            {
                if (dwCount > 0 && !_stop)
                {
                    uint profileSize = (uint)(dwSize / Marshal.SizeOf(typeof(int)));
                    int[] bufferArray = new int[(int)(profileSize * dwCount)];
                    Marshal.Copy(pBuffer, bufferArray, 0, (int)(profileSize * dwCount));

                    //初始偏移值
                    int off = _id == 0 ? SubParam.aOffX : SubParam.bOffX;
                    //判断修改越界偏移值
                    off = off < 0 ? 0 : off > SubParam.camWidth - SubParam.imageWidth ? SubParam.camWidth - SubParam.imageWidth : off;
                    bool b编码器触发 = SubParam.TRIG_MODE == Enum.GetName(typeof(E触发模式), E触发模式.编码器触发);
                    for (int i = 0; i < dwCount; i++)
                    {
                        //行标头信息提取 0： 1：脉冲计数 2：编码器计数 3：...
                        int[] intHeader = new int[6];
                        Array.Copy(bufferArray, i * profileSize, intHeader, 0, 6);

                        {//原始数据复制
                            //相机高度数据复制
                            Array.Copy(bufferArray, i * profileSize + 6, _camHeightData32, _finishNum * SubParam.camWidth, SubParam.camWidth);

                            if (SubParam.isOutPutGray)
                            {
                                //相机灰度数据复制
                                Array.Copy(bufferArray, i * profileSize + 6 + SubParam.camWidth, _camGrayData32, _finishNum * SubParam.camWidth, SubParam.camWidth);
                                int endIndex = _finishNum * SubParam.camWidth + SubParam.camWidth;
                                for (int index = _finishNum * SubParam.camWidth; index < endIndex; index++)
                                {
                                    if (_camGrayData32[index] > 1023)
                                    {
                                        _camGrayData[index] = 255;
                                    }
                                    else if (_camGrayData32[index] < 0)
                                    {
                                        _camGrayData[index] = 0;
                                    }
                                    else
                                    {
                                        _camGrayData[index] = (byte)(_camGrayData32[index] / 4);
                                    }
                                }
                            }
                        }

                        if (b编码器触发)
                        {//按编码器值复制图像数据                          
                            int indexEncoder = intHeader[2];//复制行编码器值
                            int line = (indexEncoder - sEncoder) / SubParam.encoderScale;//对应图像行数
                            bool m = SubParam.encoderScale > 0 ? indexEncoder >= sEncoder && indexEncoder < eEncoder : indexEncoder <= sEncoder && indexEncoder > eEncoder;//判断编码器值是否处于开始与结束之间
                            if (m && line >= _imageLine)
                            {
                                //相机高度数据复制
                                Array.Copy(bufferArray, i * profileSize + 6 + off, _imageHeightData, line * SubParam.imageWidth, SubParam.imageWidth);

                                if (SubParam.isOutPutGray)
                                {
                                    //相机灰度数据复制
                                    Array.Copy(bufferArray, i * profileSize + 6 + SubParam.camWidth + off, _imageGrayData32, line * SubParam.imageWidth, SubParam.imageWidth);
                                    int endIndex = line * SubParam.imageWidth + SubParam.imageWidth;
                                    for (int index = line * SubParam.imageWidth; index < endIndex; index++)
                                    {
                                        if (_imageGrayData32[index] > 1023)
                                        {
                                            _imageGrayData[index] = 255;
                                        }
                                        else if (_imageGrayData32[index] < 0)
                                        {
                                            _imageGrayData[index] = 0;
                                        }
                                        else
                                        {
                                            _imageGrayData[index] = (byte)(_imageGrayData32[index] / 4);
                                        }
                                    }
                                }

                                _copyNum++;
                                _imageLine = line + 1;
                                _listImagIndex.Add(_imageLine);
                            }
                            _listEncoder.Add(indexEncoder);
                        }
                        else //连续触发
                        {
                            int line = _finishNum - SubParam.imageOffset;//对应图像行数
                            if (0 <= line && line < SubParam.imageHeight)//判断是否处于开始与结束之间
                            {
                                //相机高度数据复制
                                Array.Copy(bufferArray, i * profileSize + 6 + off, _imageHeightData, line * SubParam.imageWidth, SubParam.imageWidth);

                                if (SubParam.isOutPutGray)
                                {
                                    //相机灰度数据复制
                                    Array.Copy(bufferArray, i * profileSize + 6 + SubParam.camWidth + off, _imageGrayData32, line * SubParam.imageWidth, SubParam.imageWidth);
                                    int endIndex = line * SubParam.imageWidth + SubParam.imageWidth;
                                    for (int index = line * SubParam.imageWidth; index < endIndex; index++)
                                    {
                                        if (_imageGrayData32[index] > 1023)
                                        {
                                            _imageGrayData[index] = 255;
                                        }
                                        else if (_imageGrayData32[index] < 0)
                                        {
                                            _imageGrayData[index] = 0;
                                        }
                                        else
                                        {
                                            _imageGrayData[index] = (byte)(_imageGrayData32[index] / 4);
                                        }
                                    }
                                }

                                _copyNum++;
                            }
                        }

                        _finishNum++;//采集到的行数累加
                    }

                    //判断完成
                    if (_finishNum >= SubParam.camLength || _copyNum >= SubParam.imageHeight)
                    {
                        Console.WriteLine("停止");
                        if (_copyNum >= SubParam.imageHeight)
                        {
                            _camFinish = 1;
                        }
                        else
                        {
                            if (b编码器触发)
                            {
                                int s = SubParam.encoderScale > 0 ? _listEncoder.Min() : _listEncoder.Max(), e = SubParam.encoderScale > 0 ? _listEncoder.Max() : _listEncoder.Min();
                                _errMsg = $"采集失败,相机采集位置{s / SubParam.encoderScale}({(s - sEncoder) / SubParam.encoderScale})~{e / SubParam.encoderScale}({(e - eEncoder) / SubParam.encoderScale}),相机采集数量为{_finishNum}," +
                                    $"图像拷贝范围{_listImagIndex.Min()}~{_listImagIndex.Max()},图像拷贝数量为{_copyNum},图片目标数量为{SubParam.imageHeight}";
                            }
                            else
                            {
                                _errMsg = $"采集失败,图像拷贝数量为{_copyNum},图片目标数量为{SubParam.imageHeight}";
                            }
                            ErrStr?.Invoke("控制器" + _id + _errMsg);
                            if (_copyNum / (float)SubParam.imageHeight > 0.9)
                            {
                                //采集不够也处理
                                _camFinish = 1;
                            }
                            else
                            {
                                //采集不够不处理
                                _camFinish = -1;
                            }
                        }
                        //采集完成
                        _stop = true;
                        new Task(() =>
                        {
                            int rc = NativeMethods.LJX8IF_StopMeasure(_id);
                            if ((int)LJX8_Rc.Ok != rc)
                            {
                                _errMsg = "自动停止批处理失败," + Rc2String(rc);
                                ErrStr?.Invoke("控制器" + _id + _errMsg);
                            }
                            rc = StopHighSpeedDataCommunication();
                            if (0 != rc)
                            {
                                _errMsg = "自动停止高速通道失败," + Rc2String(rc);
                                ErrStr?.Invoke("控制器" + _id + _errMsg);
                            }
                            rc = ControlLaser(false);
                            if (0 != rc)
                            {
                                _errMsg = "自动关闭激光失败," + Rc2String(rc);
                                ErrStr?.Invoke("控制器" + _id + _errMsg);
                            }
                            //if (!FinalizeHighSpeedDataCommunication())
                            //{
                            //    str_Err = "结束高速通道失败";
                            //    System.Windows.Forms.MessageBox.Show(str_Err);
                            //}
                        }).Start();
                    }

                    Refresh = true;
                }
            }
        }
        #endregion

        /// <summary>
        /// 高速数据通信开始前准备请求
        /// 发送起始位置:
        /// 0：从上次发送完毕的位置开始 （首次执行就从最早的数据开始）
        /// 1：从最早的数据开始 （重新操作）
        /// 2：从下一数据开始
        /// </summary>
        /// <param name="bySendPosition"></param>
        /// <returns></returns>
        public int PreStartHighSpeedDataCommunication(byte bySendPosition = 2)
        {
            LJX8IF_HIGH_SPEED_PRE_START_REQUEST request = new LJX8IF_HIGH_SPEED_PRE_START_REQUEST();
            request.bySendPosition = bySendPosition;
            LJX8IF_PROFILE_INFO profileInfo = new LJX8IF_PROFILE_INFO();
            int rc = NativeMethods.LJX8IF_PreStartHighSpeedDataCommunication(_id, ref request, ref profileInfo);
            return rc;
        }

        public int StartHighSpeedDataCommunication()
        {
            int rc = NativeMethods.LJX8IF_StartHighSpeedDataCommunication(_id);
            return rc;
        }

        public int StopHighSpeedDataCommunication()
        {
            int rc = NativeMethods.LJX8IF_StopHighSpeedDataCommunication(_id);
            return rc;
        }

        public int FinalizeHighSpeedDataCommunication()
        {
            return NativeMethods.LJX8IF_FinalizeHighSpeedDataCommunication(_id);
        }

        #endregion

        /// <summary>
        /// 控制激光
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int ControlLaser(bool value)
        {
            int rc = NativeMethods.LJX8IF_ControlLaser(_id, Convert.ToByte(value));
            return rc;
        }
        /// <summary>
        /// 设置参数
        /// </summary>
        /// <param name="sd"></param>
        /// <param name="depth"></param>
        /// <returns></returns>
        public bool SetSetting(SettingData sd, LJX8IF_SETTING_DEPTH depth = LJX8IF_SETTING_DEPTH.LJX8IF_SETTING_DEPTH_WRITE)
        {
            PinnedObject pin = new PinnedObject(sd.data);
            uint error = 0;
            int rc = NativeMethods.LJX8IF_SetSetting(_id, (byte)depth, sd.targetSetting, pin.Pointer, (uint)sd.data.Length, ref error);
            if ((int)LJX8_Rc.Ok != rc || error != 0) return false;
            return true;
        }
    }
}
