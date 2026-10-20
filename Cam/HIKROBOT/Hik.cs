using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Camera
{
    internal class Hik
    {
        HikSubParam SubParam = new HikSubParam();
        int _id;
        string _ip;
        IntPtr m_DevHandle = IntPtr.Zero;

        public event Action<string> ErrStr;
        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;
        string Rc2String(int rc)
        {
            try
            {
                return "失败信息：" + ((Hik_Rc)rc).ToString();
            }
            catch (Exception)
            {
                return "失败代码：" + rc;
            }
        }
        /// <summary>
        /// 0为A相机，1为B相机
        /// </summary>
        /// <param name="DeviceId"></param>
        public Hik(int DeviceId)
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

                int rc = Mv3dLpSDK.MV3D_LP_OpenDeviceByIP(ref m_DevHandle, ip);
                if (0 != rc)
                {
                    _errMsg = Rc2String(rc);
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
                int rc = Mv3dLpSDK.MV3D_LP_CloseDevice(ref m_DevHandle);
                if (0 != rc)
                {
                    _errMsg = Rc2String(rc);
                    return false;
                }
            }
            _isConnect = false;
            return true;
        }

        #endregion


        public bool InitSet(HikSubParam subParam)
        {
            SubParam = subParam;
            if (m_DevHandle == IntPtr.Zero || !_isConnect)
            {
                _errMsg = "尚未连接设备";
                return false;
            }

            //图像设置
            if (!setParameterValue("LaserEnable", true)) return false;//开启或关闭激光器控制
            if (!setParameterValue("ImageMode", (int)ImageMode.Origin)) return false;//选择要查看的图像类型(原始、点云、深度)
            if (!setParameterValue("ImageROISelector", (int)ImageROISelector.Custom)) return false;//选择图像的ROI区域
            if (!getParameterValue("WidthMax", out long WidthMax)) return false;//2048
            if (!getParameterValue("HeightMax", out long HeightMax)) return false;//976
            long Width = SubParam.WidthX;
            long HeightZ = SubParam.HeightZ;
            long OffsetX = _id == 0 ? SubParam.aOffX : SubParam.bOffX;
            long OffsetZ = _id == 0 ? SubParam.aOffZ : SubParam.bOffZ;
            if (OffsetX + Width > WidthMax)
            {
                _errMsg = $"X偏移{OffsetX}加图像宽度{Width}超过最大宽度{WidthMax}";
                return false;
            }
            if (OffsetZ + HeightZ > HeightMax)
            {
                _errMsg = $"X偏移{OffsetZ}加图像宽度{HeightZ}超过最大宽度{HeightMax}";
                return false;
            }

            if (!setParameterValue("OffsetX", 0L)) return false;//ROI
            if (!setParameterValue("OffsetY", 0L)) return false;//ROI
            if (!setParameterValue("Width", Width)) return false;//256的倍数
            if (!setParameterValue("Height", HeightZ)) return false;//Min：32，递增8
            if (!setParameterValue("OffsetX", OffsetX)) return false;//ROI
            if (!setParameterValue("OffsetY", OffsetZ)) return false;//ROI

            if (!setParameterValue("ImageMode", (int)ImageMode.Range3DImage)) return false;//选择要查看的图像类型(原始、点云、深度)
            if (!setParameterValue("Photosensitivity", (int)Photosensitivity.CustomMode)) return false;//设置设备光敏度
            if (!setParameterValue("ExposureModeSelector", (int)ExposureModeSelector.SingleMode)) return false;//曝光模式
            if (!setParameterValue("ExposureTime", 60f)) return false;//曝光时间us（14-10000）
            //if (!setParameterValue("PreampGain", (int)PreampGain.gain_2x)) return false;//设置增益档位（1x、2x、4x）
            if (!setParameterValue("LSLRangeImgHeight", (long)SubParam.camLength)) return false;//Y长

            if (!setParameterValue("LSLRIXScale", (float)(SubParam.xInterval * 1000))) return false;//X轴采样间距（um/pixel）(0.01-1000)
            if (!setParameterValue("LSLRIYScale", (float)(SubParam.yInterval * 1000))) return false;//Y轴采样间距（um/pixel）(0.01-1000)
            if (!setParameterValue("LSLRIZScale", (float)(SubParam.depthScale * 1000))) return false;//Z方向采样间距（um/pixel）(0.01-1000)

            //根据当前ROI和坐标系类型自动更新深度图参数
            int rc = Mv3dLpSDK.MV3D_LP_Execute(m_DevHandle, "LSLRIGetMeasureRangeCmd");
            if (0 != rc)
            {
                _errMsg = $"根据当前ROI和坐标系类型自动更新深度图参数失败:{Rc2String(rc)}";
                return false;
            }

            if (!getParameterValue("LSLRIXRange", out long XRange)) return false;//X轴测量范围（um）
            if (!getParameterValue("LSLRIXScale", out float XScale)) return false;//X轴采样间距（um/pixel）
            SubParam.imageWidth = (int)Math.Round(XRange / XScale);

            //采集设置
            if (SubParam.isIOstart)
            {
                //帧硬触发开
                if (!setParameterValue("AcquisitionBurstFrameCount", (long)SubParam.camLength)) return false;//每个帧突发开始触发信号采集的帧数
                if (!setParameterValue("TriggerSelector", (int)TriggerSelector.FrameBurstStart)) return false;//选择要配置的触发器类型
                if (!setParameterValue("TriggerMode", (int)TriggerMode.On)) return false;//控制所选触发器是否处于活动状态
                if (!setParameterValue("TriggerSource", (int)TriggerSource.Line0)) return false;//software、line0、line3、line6（对应枚举值:7、0、3、15）
                if (!setParameterValue("TriggerActivation", (int)TriggerActivation.LevelHigh)) return false;//指定触发器的激活模式
                //if (!setParameterValue("TriggerDelay", 0f)) return false;//触发延时(0-3.2e+07)//TriggerActivation.LevelHigh与TriggerActivation.LevelLow无法设置
                if (!setParameterValue("TriggerDuration", 0f)) return false;//触发器响应激活前的持续时间(0-1e+07)
                if (!setParameterValue("LineDebouncerSelector", (int)LineDebouncerSelector.Line0)) return false;//选择消抖动时间的线路
                if (!setParameterValue("LineDebouncerTime", 10L)) return false;//设置所选行去缓冲时间的值us（0-1000000）
            }
            else
            {
                //帧硬触发关
                if (!setParameterValue("TriggerSelector", (int)TriggerSelector.FrameBurstStart)) return false;//选择要配置的触发器类型
                if (!setParameterValue("TriggerMode", (int)TriggerMode.Off)) return false;//控制所选触发器是否处于活动状态
                //if (!setParameterValue("TriggerSource", (int)TriggerSource.Software)) return false;//software、line0、line3、line6（对应枚举值:7、0、3、15）
                //if (!setParameterValue("TriggerDelay", 0f)) return false;//触发延时(0-3.2e+07)
                //if (!setParameterValue("TriggerDuration", 0f)) return false;//触发器响应激活前的持续时间(0-1e+07)
            }
            if (SubParam.TRIG_MODE == "编码器触发")
            {
                //编码器触发//线硬触发开
                if (!setParameterValue("AcquisitionFrameRateEnable", false)) return false;//使能手动控制相机的帧率
                if (!setParameterValue("TriggerSelector", (int)TriggerSelector.LineStart)) return false;//选择要配置的触发器类型
                if (!setParameterValue("TriggerMode", (int)TriggerMode.On)) return false;//控制所选触发器是否处于活动状态
                if (!setParameterValue("TriggerSource", (int)TriggerSource.FrequencyConverter)) return false;//line0、line3、line6、变频器(0、3、15、8)枚举
                if (!setParameterValue("InputSource", (int)InputSource.EncoderModuleOut)) return false;//选择输入源line0、line3、line6、编码器(0、3、6、7)枚举
                if (!setParameterValue("PreDivider", (long)SubParam.PreDivider)) return false;//设置预分频器子模块的预分频器值（1-128）
                if (!setParameterValue("Multiplier", (long)SubParam.Multiplier)) return false;//设置乘法器子模块的乘法器值（1-32）
                if (!setParameterValue("PostDivider", (long)SubParam.PostDivider)) return false;//设置后分频器子模块的后分频器值（1-128）
                if (!setParameterValue("EncoderSourceA", (int)EncoderSource.Line3)) return false;//选择输入线作为轴编码器模块的信号源
                if (!setParameterValue("EncoderSourceB", (int)EncoderSource.Line6)) return false;//选择输入线作为轴编码器模块的信号源
                if (!setParameterValue("EncoderOutputMode", (int)EncoderOutputMode.AnyDirection)) return false;//此枚举值选择轴编码器模块输出触发信号的情况（Any Direction、Forward Only、Backward Only）任何方向、只能向前、只能向后
                if (!setParameterValue("EncoderCounterMode", (int)EncoderCounterMode.IgnoreDirection)) return false;//编码器计数模式（IgnoreDirection、FollowDirection、BackwardDirection）忽略方向、遵循方向、反向
                if (!setParameterValue("TriggerDelay", 0f)) return false;//触发延时
                if (!setParameterValue("LineDebouncerSelector", (int)LineDebouncerSelector.Line3)) return false;//选择消抖动时间的线路
                if (!setParameterValue("LineDebouncerTime", 10L)) return false;//设置所选行去缓冲时间的值us（0-1000000）
                if (!setParameterValue("LineDebouncerSelector", (int)LineDebouncerSelector.Line6)) return false;//选择消抖动时间的线路
                if (!setParameterValue("LineDebouncerTime", 10L)) return false;//设置所选行去缓冲时间的值us（0-1000000）
            }
            else
            {
                //连续触发//线硬触发关
                if (!setParameterValue("AcquisitionFrameRateEnable", true)) return false;//使能手动控制相机的帧率
                if (!setParameterValue("AcquisitionFrameRate", (float)SubParam.hz)) return false;//控制抓取帧的采集频率(1-30000)
                if (!getParameterValue("ResultingFrameRate", out float hz)) return false;//实时展示当前相机的采集帧率
                if (hz < SubParam.hz)
                {
                    _errMsg = $"相机实际采集帧率{hz}低于设定值{SubParam.hz}";
                    return false;
                }
                if (!setParameterValue("TriggerSelector", (int)TriggerSelector.LineStart)) return false;//选择要配置的触发器类型
                if (!setParameterValue("TriggerMode", (int)TriggerMode.Off)) return false;//控制所选触发器是否处于活动状态
            }

            return true;
        }

        bool setParameterValue(string ParamterName, bool value)
        {
            MV3D_LP_PARAM pstValue = new MV3D_LP_PARAM();
            pstValue.enParamType = Mv3dLpSDK.ParamType_Bool;
            pstValue.set_boolparam(value ? Mv3dLpSDK.TRUE : Mv3dLpSDK.FALSE);
            int rc = Mv3dLpSDK.MV3D_LP_SetParam(m_DevHandle, ParamterName, pstValue);
            if (0 != rc)
            {
                _errMsg = $"{ParamterName}设置为{value}失败:{Rc2String(rc)}";
                return false;
            }
            return true;
        }
        bool setParameterValue(string ParamterName, long value)
        {
            MV3D_LP_PARAM pstValue = new MV3D_LP_PARAM();
            pstValue.enParamType = Mv3dLpSDK.ParamType_Int;
            MV3D_LP_INTPARAM param = new MV3D_LP_INTPARAM();
            param.nCurValue = value;
            pstValue.set_intparam(param);
            int rc = Mv3dLpSDK.MV3D_LP_SetParam(m_DevHandle, ParamterName, pstValue);
            if (0 != rc)
            {
                _errMsg = $"{ParamterName}设置为{value}失败:{Rc2String(rc)}";
                return false;
            }
            return true;
        }
        bool setParameterValue(string ParamterName, float value)
        {
            MV3D_LP_PARAM pstValue = new MV3D_LP_PARAM();
            pstValue.enParamType = Mv3dLpSDK.ParamType_Float;
            MV3D_LP_FLOATPARAM param = new MV3D_LP_FLOATPARAM();
            param.fCurValue = value;
            pstValue.set_floatparam(param);
            int rc = Mv3dLpSDK.MV3D_LP_SetParam(m_DevHandle, ParamterName, pstValue);
            if (0 != rc)
            {
                _errMsg = $"{ParamterName}设置为{value}失败:{Rc2String(rc)}";
                return false;
            }
            return true;
        }
        bool setParameterValue(string ParamterName, int value)
        {
            MV3D_LP_PARAM pstValue = new MV3D_LP_PARAM();
            pstValue.enParamType = Mv3dLpSDK.ParamType_Enum;
            MV3D_LP_ENUMPARAM param = new MV3D_LP_ENUMPARAM();
            param.nCurValue = (uint)value;
            pstValue.set_enumparam(param);
            int rc = Mv3dLpSDK.MV3D_LP_SetParam(m_DevHandle, ParamterName, pstValue);
            if (0 != rc)
            {
                _errMsg = $"{ParamterName}设置为{value}失败:{Rc2String(rc)}";
                return false;
            }
            return true;
        }
        bool setParameterValue(string ParamterName, string value)
        {
            MV3D_LP_PARAM pstValue = new MV3D_LP_PARAM();
            pstValue.enParamType = Mv3dLpSDK.ParamType_String;
            MV3D_LP_STRINGPARAM param = new MV3D_LP_STRINGPARAM();
            param.chCurValue = value;
            pstValue.set_stringparam(param);
            int rc = Mv3dLpSDK.MV3D_LP_SetParam(m_DevHandle, ParamterName, pstValue);
            if (0 != rc)
            {
                _errMsg = $"{ParamterName}设置为{value}失败:{Rc2String(rc)}";
                return false;
            }
            return true;
        }

        bool getParameterValue(string ParamterName, out bool value)
        {
            value = false;
            MV3D_LP_PARAM pstValue = new MV3D_LP_PARAM();
            int rc = Mv3dLpSDK.MV3D_LP_GetParam(m_DevHandle, ParamterName, pstValue);
            if (0 != rc)
            {
                _errMsg = $"{ParamterName}值获取失败:{Rc2String(rc)}";
                return false;
            }
            if (pstValue.enParamType == Mv3dLpSDK.ParamType_Bool)
            {
                var v = pstValue.get_boolparam();
                value = v == 1;
            }
            else
            {
                _errMsg = $"{ParamterName}值转换类型选取错误";
                return false;
            }
            return true;
        }
        bool getParameterValue(string ParamterName, out long value)
        {
            value = 0;
            MV3D_LP_PARAM pstValue = new MV3D_LP_PARAM();
            int rc = Mv3dLpSDK.MV3D_LP_GetParam(m_DevHandle, ParamterName, pstValue);
            if (0 != rc)
            {
                _errMsg = $"{ParamterName}值获取失败:{Rc2String(rc)}";
                return false;
            }
            if (pstValue.enParamType == Mv3dLpSDK.ParamType_Int)
            {
                var v = pstValue.get_intparam();
                value = v.nCurValue;
            }
            else
            {
                _errMsg = $"{ParamterName}值转换类型选取错误";
                return false;
            }
            return true;
        }
        bool getParameterValue(string ParamterName, out float value)
        {
            value = 0;
            MV3D_LP_PARAM pstValue = new MV3D_LP_PARAM();
            int rc = Mv3dLpSDK.MV3D_LP_GetParam(m_DevHandle, ParamterName, pstValue);
            if (0 != rc)
            {
                _errMsg = $"{ParamterName}值获取失败:{Rc2String(rc)}";
                return false;
            }
            if (pstValue.enParamType == Mv3dLpSDK.ParamType_Float)
            {
                var v = pstValue.get_floatparam();
                value = v.fCurValue;
            }
            else
            {
                _errMsg = $"{ParamterName}值转换类型选取错误";
                return false;
            }
            return true;
        }
        bool getParameterValue(string ParamterName, out int value)
        {
            value = 0;
            MV3D_LP_PARAM pstValue = new MV3D_LP_PARAM();
            int rc = Mv3dLpSDK.MV3D_LP_GetParam(m_DevHandle, ParamterName, pstValue);
            if (0 != rc)
            {
                _errMsg = $"{ParamterName}值获取失败:{Rc2String(rc)}";
                return false;
            }
            if (pstValue.enParamType == Mv3dLpSDK.ParamType_Enum)
            {
                var v = pstValue.get_enumparam();
                value = (int)v.nCurValue;
            }
            else
            {
                _errMsg = $"{ParamterName}值转换类型选取错误";
                return false;
            }
            return true;
        }
        bool getParameterValue(string ParamterName, out string value)
        {
            MV3D_LP_PARAM pstValue = new MV3D_LP_PARAM();
            int rc = Mv3dLpSDK.MV3D_LP_GetParam(m_DevHandle, ParamterName, pstValue);
            if (0 != rc)
            {
                value = string.Empty;
                return false;
            }
            if (pstValue.enParamType == Mv3dLpSDK.ParamType_Bool)
            {
                var v = pstValue.get_boolparam();
                value = v.ToString();
            }
            else if (pstValue.enParamType == Mv3dLpSDK.ParamType_Int)
            {
                var v = pstValue.get_intparam();
                value = v.nCurValue.ToString();
            }
            else if (pstValue.enParamType == Mv3dLpSDK.ParamType_Float)
            {
                var v = pstValue.get_floatparam();
                value = v.fCurValue.ToString();
            }
            else if (pstValue.enParamType == Mv3dLpSDK.ParamType_Enum)
            {
                var v = pstValue.get_enumparam();
                value = v.nCurValue.ToString();
            }
            else if (pstValue.enParamType == Mv3dLpSDK.ParamType_String)
            {
                var v = pstValue.get_stringparam();
                value = v.chCurValue.ToString();
            }
            else
            {
                value = string.Empty;
                return false;
            }
            return true;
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
                if (m_DevHandle == IntPtr.Zero || !_isConnect)
                {
                    _errMsg = "尚未连接设备";
                    return false;
                }

                if (!_stop || threadGetEncoder != null && threadGetEncoder.IsAlive)
                {
                    _errMsg = "上一个采集流程未结束";
                    return false;
                }
                //清除编码器计数
                int rc = Mv3dLpSDK.MV3D_LP_Execute(m_DevHandle, "EncoderCounterReset");
                if (0 != rc)
                {
                    _errMsg = $"清除编码器计数失败:{Rc2String(rc)}";
                    return false;
                }
                if (SubParam.TRIG_MODE == "编码器触发")
                {
                    if (getParameterValue("EncoderCounter", out long value))
                    {
                        _originEncoder = (int)value;
                    }
                    else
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
                if (trigger)
                {//IO开始
                    rc = Mv3dLpSDK.MV3D_LP_StartMeasure(m_DevHandle);
                    if (0 != rc)
                    {
                        _errMsg = "IO开始采集失败:" + Rc2String(rc);
                        return false;
                    }
                }

                _camFinish = 0;
                _stop = false;

                if (trigger)
                {//IO开始
                    threadCamRun = null;
                    threadCamRun = new Thread(CamLoopRun);
                    threadCamRun.Start();
                }
                else
                {//软开始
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
                    int rc = Mv3dLpSDK.MV3D_LP_StartMeasure(m_DevHandle);
                    if (0 != rc)
                    {
                        _errMsg = "开始采集失败:" + Rc2String(rc);
                        ErrStr?.Invoke("控制器" + _id + _errMsg);
                        _camFinish = -4;
                        return;
                    }
                    threadCamRun.Start();
                    break;
                }
                //获取编码器值
                if (getParameterValue("EncoderCounter", out long value))
                {
                    nowEncoder = (int)value;
                }
                else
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
                MV3D_LP_IMAGE_DATA stImageData = new MV3D_LP_IMAGE_DATA();
                while (!_stop && _camFinish == 0)
                {
                    int rc = Mv3dLpSDK.MV3D_LP_GetImage(m_DevHandle, stImageData, 10);
                    Console.WriteLine(rc.ToString());

                    if (0 == rc)
                    {
                        if (stImageData.nWidth != SubParam.imageWidth)
                        {
                            _errMsg = $"实际图像宽度{stImageData.nWidth}与计算宽度{SubParam.imageWidth}不一致";
                            ErrStr?.Invoke("控制器" + _id + _errMsg);
                        }

                        short[] imageWord = null;
                        if (stImageData.enImageType == Mv3dLpSDK.ImageType_Depth)
                        {
                            //高度图象。
                            imageWord = new short[stImageData.nDataLen / 2];
                            Marshal.Copy(stImageData.pData, imageWord, 0, imageWord.Length);
                        }

                        //激光亮度图像。
                        byte[] imageGray = new byte[stImageData.nIntensityDataLen];
                        Marshal.Copy(stImageData.pIntensityData, imageGray, 0, imageGray.Length);

                        //编码器数据。
                        int[] Encoders = new int[stImageData.nHeight];
                        Marshal.Copy(stImageData.pEncoder, Encoders, 0, Encoders.Length);

#if true
                        #region 单线程复制
                        if (SubParam.TRIG_MODE == "编码器触发")
                        {
                            //单线程顺序复制，可防止倒退覆盖数据,可判断图像是否采集完整
                            int _copyNum = 0;
                            int _imageLine = 0;
                            List<int> _listImagIndex = new List<int>();
                            List<int> _listEncoder = new List<int>();
                            for (int i = 0; i < stImageData.nHeight; i++)
                            {
                                int indexEncoder = Encoders[i];//复制行编码器值
                                int line = ((int)(indexEncoder - sEncoder)) / SubParam.encoderScale;//对应图像行数
                                bool m = SubParam.encoderScale > 0 ? indexEncoder >= sEncoder && indexEncoder < eEncoder : indexEncoder <= sEncoder && indexEncoder > eEncoder;//判断编码器值是否处于开始与结束之间
                                if (m && line >= _imageLine)
                                {
                                    //高度数据
                                    int width = (int)stImageData.nWidth;
                                    if (imageWord != null)
                                    {
                                        for (int j = 0; j < width; j++)
                                        {
                                            int indexCam = width * i + j;
                                            if (imageWord[indexCam] != short.MinValue)
                                            {
                                                //_imageHeightData[width * line + j] = (int)((imageWord[indexCam]) * _SubParam.depthScale * 100000);
                                                _imageHeightData[width * line + j] = (int)((imageWord[indexCam]) * stImageData.fZScale * 100);
                                            }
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
                                    if (_copyNum >= SubParam.imageHeight)
                                    {
                                        break;
                                    }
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
                        }
                        else//连续触发
                        {
                            int _copyNum = 0;
                            for (int i = 0; i < stImageData.nHeight; i++)
                            {
                                int line = i - SubParam.imageOffset;//对应图像行数
                                if (0 <= line && line < SubParam.imageHeight)//判断是否处于开始与结束之间
                                {
                                    //高度数据
                                    int width = (int)stImageData.nWidth;
                                    if (imageWord != null)
                                    {
                                        for (int j = 0; j < width; j++)
                                        {
                                            int indexCam = width * i + j;
                                            if (imageWord[indexCam] != short.MinValue)
                                            {
                                                //_imageHeightData[width * line + j] = (int)((imageWord[indexCam]) * _SubParam.depthScale * 100000);
                                                _imageHeightData[width * line + j] = (int)((imageWord[indexCam]) * stImageData.fZScale * 100);
                                            }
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
                        #endregion
#else
                        #region 多线程复制
                        //多线程顺序复制，不可防止倒退覆盖数据,不可判断图像是否采集完整
                        Parallel.For(0, stImageData.nHeight, i =>
                        {
                            //uint indexEncoder = encodervalue[i];//复制行编码器值
                            //int line = ((int)(indexEncoder - sEncoder)) / _SubParam.encoderScale;//对应图像行数
                            //bool m = _SubParam.encoderScale > 0 ? indexEncoder >= sEncoder && indexEncoder < eEncoder : indexEncoder <= sEncoder && indexEncoder > eEncoder;//判断编码器值是否处于开始与结束之间
                            //if (m)
                            {
                                //高度数据
                                int width = (int)stImageData.nWidth;
                                for (int j = 0; j < width; j++)
                                {
                                    int indexCam = width * i + j;
                                    if (!float.IsNaN(imageFloat[indexCam]) && imageFloat[indexCam] != -1.0e6f)
                                    {
                                        _imageHeightData[width * i + j] = (int)(imageFloat[indexCam] * 100000);
                                    }
                                }
                                        //灰度数据
                                Buffer.BlockCopy(imageGrayCal, width * i, _imageGrayData, width * i, width);
                            }
                        });
                        _camFinish = 1;
                        #endregion
#endif

                        _stop = true;
                        if (!Stop())
                        {
                            _errMsg = "自动停止失败：" + ErrMsg;
                            ErrStr?.Invoke("控制器" + _id + _errMsg);
                        }
                    }
                    else
                    {
                        //ErrStr?.Invoke("控制器" + _id + Rc2String(rc));
                    }
                }
                Thread.Sleep(90);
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
                int rc = Mv3dLpSDK.MV3D_LP_StopMeasure(m_DevHandle);
                if (0 != rc)
                {
                    _errMsg = Rc2String(rc);
                    return false;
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
