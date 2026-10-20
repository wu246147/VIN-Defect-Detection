using SICK3D;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Camera
{
    internal class Sick
    {
        SickSubParam SubParam = new SickSubParam();
        int _id;
        string _ip;
        Ranger3 ranger3 = null;
        public event Action<string> ErrStr;
        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;

        public Sick(int DeviceId)
        {
            _id = DeviceId;
        }

        #region 连接断开
        public bool IsConnect => _isConnect;
        bool _isConnect = false;
        public bool Open(string ip)
        {
            if (!_isConnect)
            {
                _ip = ip;
                ranger3 = new Ranger3(ip, true);

                CAM_STATUS status = ranger3.connectCamera(true);
                if (status != CAM_STATUS.All_OK)
                {
                    _errMsg = status.ToString();
                    return false;
                }
            }
            _isConnect = true;
            return true;
        }

        public bool Close()
        {
            if (_isConnect)
            {
                CAM_STATUS status = ranger3.disconnectCamera();
                if (status != CAM_STATUS.All_OK)
                {
                    _errMsg = status.ToString();
                    return false;
                }
            }
            _isConnect = false;
            return true;
        }

        #endregion


        public bool InitSet(SickSubParam subParam)
        {
            SubParam = subParam;
            if (ranger3 == null || !_isConnect)
            {
                _errMsg = "尚未连接设备";
                return false;
            }
            CAM_STATUS status = ranger3.setCalibration_inDevice(2560);
            if (CAM_STATUS.All_OK != status)
            {
                return false;
            }
            //图像设置
            if (!setParameterValue("ComponentEnable_ComponentSelector_Range_RegionSelector_Scan3dExtraction1", "1")) return false;//3D图启用
            if (!setParameterValue("ComponentEnable_ComponentSelector_Reflectance_RegionSelector_Scan3dExtraction1", SubParam.isOutPutGray ? "1" : "0")) return false;//2D图启用
            if (!setParameterValue("ExposureTime_RegionSelector_Region1", "100")) return false;//曝光
            if (!setParameterValue("Width_RegionSelector_Region1", SubParam.imageWidth.ToString())) return false;//X宽
            if (!setParameterValue("Height_RegionSelector_Region1", (_id == 0 ? SubParam.aHeightZ : SubParam.bHeightZ / 4 * 4).ToString())) return false;//Z高
            if (!setParameterValue("Height_RegionSelector_Scan3dExtraction1", SubParam.camLength.ToString())) return false;//Y长
            if (!setParameterValue("OffsetX_RegionSelector_Region1", (_id == 0 ? SubParam.aOffX : SubParam.bOffX / 8 * 8).ToString())) return false;//X宽偏移
            if (!setParameterValue("OffsetY_RegionSelector_Region1", (_id == 0 ? SubParam.aOffZ : SubParam.bOffZ / 4 * 4).ToString())) return false;//Z高偏移
            if (!setParameterValue("ReverseY", SubParam.isReverseZ ? "1" : "0")) return false;//Z高反转
            if (!setParameterValue("PixelFormat_ComponentSelector_Range_RegionSelector_Scan3dExtraction1", "Coord3D_C16")) return false;//数据格式
            if (!setParameterValue("PixelFormat_ComponentSelector_Scatter_RegionSelector_Scan3dExtraction1", "Mono16")) return false;//数据格式

            //激光常亮
            //if (setParameterValue("LineInverter_LineSelector_LaserStrobe1Output", "1")) return false;
            //if (setParameterValue("LineSource_LineSelector_LaserStrobe1Output", "Off")) return false;
            //激光频闪
            if (!setParameterValue("LineInverter_LineSelector_LaserStrobe1Output", "0")) return false;
            if (!setParameterValue("LineSource_LineSelector_LaserStrobe1Output", "Region1Exposure")) return false;

            //编码器设置
            if (!setParameterValue("EncoderMode", "HighResolution")) return false;//高分辨率
            if (!setParameterValue("EncoderDivider", Math.Abs(SubParam.encoderScale).ToString())) return false;//细化点数
            if (!setParameterValue("EncoderOutputMode", SubParam.encoderScale < 0 ? "DirectionDown" : "DirectionUp")) return false;//方向

            if (!setParameterValue("EncoderResolution", "0.001")) return false;//编码器分辨率

            //采集设置
            if (!setParameterValue("AcquisitionMode", "SingleFrame")) return false;//单张
            if (!setParameterValue("AcquisitionStopMode", "Complete")) return false;//采完整张图才停止
            if (!setParameterValue("AcquisitionLineRate", SubParam.hz.ToString())) return false;//采集频率
            if (!setParameterValue("DeviceScanType", "Linescan3D")) return false;//线扫模式

            if (SubParam.isIOstart)
            {
                if (!setParameterValue("TriggerMode_TriggerSelector_FrameStart", "On")) return false;//帧硬触发开
            }
            else
            {
                if (!setParameterValue("TriggerMode_TriggerSelector_FrameStart", "Off")) return false;//帧硬触发关
            }
            if (SubParam.TRIG_MODE == "编码器触发")
            {
                //编码器触发
                if (!setParameterValue("TriggerMode_TriggerSelector_LineStart", "On")) return false;//线硬触发开
                if (!setParameterValue("TriggerSource_TriggerSelector_LineStart", "Encoder")) return false;//编码器触发模式
            }
            else
            {
                //连续触发
                if (!setParameterValue("TriggerMode_TriggerSelector_LineStart", "Off")) return false;//线硬触发关
            }

            return true;
        }
        bool setParameterValue(string ParamterName, string value)
        {
            if (CAM_STATUS.All_OK == ranger3.setParameterValue(ParamterName, value))
            {
                return true;
            }
            else
            {
                _errMsg = $"{ParamterName}设置为{value}失败";
                return false;
            }
        }
        public bool InitData()
        {
            try
            {
                _imageHeightData = new int[SubParam.imageWidth * SubParam.imageHeight];
                _imageGrayData = new byte[SubParam.imageWidth * SubParam.imageHeight];
                Parallel.For(0, SubParam.imageWidth, j =>
                {
                    _imageHeightData[j] = -1000000000;
                    _imageGrayData[j] = 0;
                });
                Parallel.For(0, SubParam.imageHeight, i =>
                {
                    Buffer.BlockCopy(_imageHeightData, 0, _imageHeightData, SubParam.imageWidth * sizeof(int) * i, SubParam.imageWidth * sizeof(int));
                    Buffer.BlockCopy(_imageGrayData, 0, _imageGrayData, SubParam.imageWidth * i, SubParam.imageWidth);
                });
            }
            catch (Exception ex)
            {
                _errMsg = "内存申请失败 " + ex.ToString();
                return false;
            }
            return true;
        }
        public void ClearData()
        {
            _imageHeightData = null;
            _imageGrayData = null;
        }

        int _originEncoder = 0;//原点编码器值
        int sEncoder = 0;//截取开始编码器值
        int eEncoder = 0;//截取结束编码器值

        //图片数据
        public int[] _imageHeightData;
        public byte[] _imageGrayData;

        public int CamFinish => _camFinish;
        int _camFinish = 0;

        bool _stop = true;

        Thread threadCamRun;
        Thread threadGetEncoder;

        public bool Start(bool trigger, int startOffset, int imageOffset)
        {
            try
            {
                if (ranger3 == null)
                {
                    _errMsg = "尚未连接设备";
                    return false;
                }

                if (!_stop || threadGetEncoder != null && threadGetEncoder.IsAlive)
                {
                    _errMsg = "上一个采集流程未结束";
                    return false;
                }

                ////清触发和脉冲计数
                //if (0 != NativeMethods.LJX8IF_ClearMemory(_id))
                //{
                //    str_Err = "清除内存失败";
                //    return false;
                //}

                if (SubParam.TRIG_MODE == "编码器触发")
                {
                    string EncoderValueString = ranger3.getParameter("EncoderValue");
                    if (EncoderValueString == "" || !int.TryParse(EncoderValueString, out _originEncoder))
                    {
                        _errMsg = "获取编码器值失败";
                        return false;
                    }
                    sEncoder = _originEncoder + (imageOffset + 1) * SubParam.encoderScale;//截取开始编码器值
                    eEncoder = sEncoder + SubParam.imageHeight * SubParam.encoderScale;//截取结束编码器值
                }
                else//连续触发
                {
                    _originEncoder = 0;
                    sEncoder = 0;//截取开始编码器值
                    eEncoder = 0;//截取结束编码器值
                }


                if (!InitData())
                {
                    _errMsg = "初始化数据失败：" + ErrMsg;
                    return false;
                }

                _camFinish = 0;
                _stop = false;

                if (trigger)
                {
                    threadCamRun = null;
                    threadCamRun = new Thread(CamLoopRun);
                    threadCamRun.Start();
                }
                else
                {//软
                    if (SubParam.TRIG_MODE == "编码器触发")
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
            int nowEncoder = _originEncoder;
            int startEncoder = _originEncoder + (SubParam.encoderScale * (int)offset);
            threadCamRun = null;
            threadCamRun = new Thread(CamLoopRun);

            while (!_stop)
            {
                if ((SubParam.encoderScale > 0 && nowEncoder >= startEncoder) || (SubParam.encoderScale <= 0 && nowEncoder <= startEncoder))
                {
                    CAM_STATUS status = ranger3.startCamera();
                    if (status != CAM_STATUS.All_OK)
                    {
                        _errMsg = "开始采集失败:" + status.ToString();
                        ErrStr?.Invoke("控制器" + _id + _errMsg);
                        _camFinish = -4;
                        return;
                    }
                    threadCamRun.Start();
                    break;
                }
                //获取编码器值
                string EncoderValueString = ranger3.getParameter("EncoderValue");
                if (EncoderValueString == "" || !int.TryParse(EncoderValueString, out nowEncoder))
                {
                    _errMsg = "获取编码器值失败";
                    ErrStr?.Invoke("控制器" + _id + _errMsg);
                    _camFinish = -3;
                    return;
                }
                Thread.Sleep(5);
            }
        }
        void CamLoopRun()
        {
            try
            {
                while (!_stop && _camFinish == 0)
                {
                    CAM_STATUS status = ranger3.getStatus();
                    Console.WriteLine(status.ToString());

                    if (status == CAM_STATUS.CAM_IS_STARTED)
                    {
                        CSImgT imgTable = new CSImgT();
                        status = ranger3.getImageData(imgTable);
                        if (status == CAM_STATUS.All_OK)//一次性返回所有数据
                        {
                            ushort[] imageWord = null;
                            if (imgTable.has(DataNames.RAN))
                            {
                                //高度图象。
                                imageWord = imgTable.getDataWord(DataNames.RAN);
                            }
                            float[] imageFloat = null;
                            if (imgTable.has(DataNames.RAN_CAL))
                            {
                                //标定后的高度图像。
                                imageFloat = imgTable.getDataFloat(DataNames.RAN_CAL);
                            }

                            byte[] imageGray = null;
                            if (imgTable.has(DataNames.REF_CAL))
                            {
                                //标定后的激光强度图像。
                                imageGray = imgTable.getDataByte(DataNames.REF_CAL);
                            }
                            else if (imgTable.has(DataNames.REF))
                            {
                                //激光强度图像。
                                imageGray = imgTable.getDataByte(DataNames.REF);
                            }

                            if (SubParam.TRIG_MODE == "编码器触发")
                            {
                                //判断是否存在指定的数据
                                if (imgTable.has(DataNames.MAR))
                                {
                                    uint[] mark = imgTable.getDataMark();

                                    uint num = imgTable.get_rows();
                                    int[] encodervalue = new int[num];
                                    uint[] overtriggerCounts = new uint[num];

                                    bool[] frameTriggerActive = new bool[num];
                                    bool[] lineTriggerActive = new bool[num];
                                    bool[] encoderResetActive = new bool[num];
                                    bool[] encoderA = new bool[num];
                                    bool[] encoderB = new bool[num];

                                    ulong[] timestamp = new ulong[num];

                                    for (int i = 0; i < imgTable.get_rows(); ++i)
                                    {
                                        encodervalue[i] = (int)mark[0 + i * 5];//4byte
                                        overtriggerCounts[i] = mark[1 + i * 5] >> 16 & 0xff;//2byte

                                        frameTriggerActive[i] = (mark[1 + i * 5] >> SickEnum.STATUS_BIT_ENABLE & 1) == 1;//1bit
                                        lineTriggerActive[i] = (mark[1 + i * 5] >> SickEnum.STATUS_BIT_LINE_TRIGGER & 1) == 1;//1bit
                                        encoderResetActive[i] = (mark[1 + i * 5] >> SickEnum.STATUS_BIT_ENCODER_RESET & 1) == 1;//1bit
                                        encoderA[i] = (mark[1 + i * 5] >> SickEnum.STATUS_BIT_ENCODER_A & 1) == 1;//1bit
                                        encoderB[i] = (mark[1 + i * 5] >> SickEnum.STATUS_BIT_ENCODER_B & 1) == 1;//1bit

                                        timestamp[i] = ((ulong)mark[3 + i * 5] << 32) + (ulong)mark[2 + i * 5];//8byte
                                    }

                                    #region 单线程复制
                                    //单线程顺序复制，可防止倒退覆盖数据,可判断图像是否采集完整
                                    int _copyNum = 0;
                                    int _imageLine = 0;
                                    List<int> _listImagIndex = new List<int>();
                                    List<int> _listEncoder = new List<int>();
                                    for (int i = 0; i < encodervalue.Length; i++)
                                    {
                                        int indexEncoder = (int)encodervalue[i];//复制行编码器值
                                        int line = ((int)(indexEncoder - sEncoder)) / SubParam.encoderScale;//对应图像行数
                                        bool m = SubParam.encoderScale > 0 ? indexEncoder >= sEncoder && indexEncoder < eEncoder : indexEncoder <= sEncoder && indexEncoder > eEncoder;//判断编码器值是否处于开始与结束之间
                                        if (m && line >= _imageLine)
                                        {
                                            //高度数据
                                            int width = (int)imgTable.get_cols();
                                            if (imageFloat != null)
                                            {
                                                for (int j = 0; j < width; j++)
                                                {
                                                    int indexCam = width * i + j;
                                                    if (!float.IsNaN(imageFloat[indexCam]) && imageFloat[indexCam] != -1.0e6f)
                                                    {
                                                        _imageHeightData[width * line + j] = (int)(imageFloat[indexCam] * 100000);
                                                    }
                                                }
                                            }
                                            else if (imageWord != null)
                                            {
                                                for (int j = 0; j < width; j++)
                                                {
                                                    _imageHeightData[width * line + j] = (int)((imageWord[width * i + j] + short.MinValue) * SubParam.depthScale * 100000);
                                                }
                                            }

                                            if (imageGray != null)
                                            {
                                                //灰度数据
                                                Buffer.BlockCopy(imageGray, width * i, _imageGrayData, width * line, width);
                                            }

                                            _copyNum++;
                                            _imageLine = line + 1;
                                            _listImagIndex.Add(_imageLine);
                                        }
                                        _listEncoder.Add(indexEncoder);
                                    }
                                    if (_copyNum >= SubParam.imageHeight)
                                    {
                                        _camFinish = 1;
                                    }
                                    else
                                    {
                                        int s = SubParam.encoderScale > 0 ? _listEncoder.Min() : _listEncoder.Max(), e = SubParam.encoderScale > 0 ? _listEncoder.Max() : _listEncoder.Min();
                                        _errMsg = $"采集失败,相机采集位置{s / SubParam.encoderScale}({(s - sEncoder) / SubParam.encoderScale})~{e / SubParam.encoderScale}({(e - eEncoder) / SubParam.encoderScale})," +
                                            $"图像拷贝范围{_listImagIndex.Min()}~{_listImagIndex.Max()},图像拷贝数量为{_copyNum},图片目标数量为{SubParam.imageHeight}";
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
                                    #endregion
                                }
                                else
                                {
                                    _errMsg = "无编码器数据";
                                    ErrStr?.Invoke("控制器" + _id + _errMsg);
                                    _camFinish = -1;
                                }
                            }
                            else//连续触发
                            {
                                int _copyNum = 0;
                                for (int i = 0; i < imgTable.get_rows(); i++)
                                {
                                    int line = i - SubParam.imageOffset;//对应图像行数
                                    if (0 <= line && line < SubParam.imageHeight)//判断是否处于开始与结束之间
                                    {
                                        //高度数据
                                        int width = (int)imgTable.get_cols();
                                        if (imageFloat != null)
                                        {
                                            for (int j = 0; j < width; j++)
                                            {
                                                int indexCam = width * i + j;
                                                if (!float.IsNaN(imageFloat[indexCam]) && imageFloat[indexCam] != -1.0e6f)
                                                {
                                                    _imageHeightData[width * line + j] = (int)(imageFloat[indexCam] * 100000);
                                                }
                                            }
                                        }
                                        else if (imageWord != null)
                                        {
                                            for (int j = 0; j < width; j++)
                                            {
                                                _imageHeightData[width * line + j] = (int)((imageWord[width * i + j] + short.MinValue) * SubParam.depthScale * 100000);
                                            }
                                        }

                                        if (imageGray != null)
                                        {
                                            //灰度数据
                                            Buffer.BlockCopy(imageGray, width * i, _imageGrayData, width * line, width);
                                        }

                                        _copyNum++;
                                        if (_copyNum >= SubParam.imageHeight)
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (_copyNum >= SubParam.imageHeight)
                                {
                                    _camFinish = 1;
                                }
                                else
                                {
                                    _errMsg = $"采集失败,图像拷贝数量为{_copyNum},图片目标数量为{SubParam.imageHeight}";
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
                            }

                            _stop = true;
                            if (!Stop())
                            {
                                _errMsg = "自动停止失败：" + ErrMsg;
                                ErrStr?.Invoke("控制器" + _id + _errMsg);
                            }
                        }
                        else
                        {
                            //_stop = true;
                            //str_Err = "线程未采集到图像：" + status.ToString();
                            //ErrStr?.Invoke("控制器" + _id + str_Err);
                            //_camFinish = -1;
                        }
                        imgTable.Dispose();
                    }
                    Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                _stop = true;
                _errMsg = "采集线程报错：" + ex.Message;
                ErrStr?.Invoke("控制器" + _id + _errMsg);
                if (!Stop())
                {
                    _errMsg = "自动停止失败：" + ErrMsg;
                    ErrStr?.Invoke("控制器" + _id + _errMsg);
                }
                _camFinish = -1;
            }
        }

        public bool Stop()
        {
            try
            {
                _stop = true;
                if (ranger3 != null)
                {
                    CAM_STATUS status = ranger3.stopCamera();
                    if (status != CAM_STATUS.All_OK)
                    {
                        _errMsg = status.ToString();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _errMsg = "stop Err：" + ex.Message;
                return false;
            }
            return true;
        }
    }
}
