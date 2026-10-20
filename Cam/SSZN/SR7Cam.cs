using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.IO;
using System.Xml.Serialization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Runtime.Serialization.Formatters.Binary;

namespace Camera
{
    public class SR7Cam : ICam
    {
        public SR7Param Param = new SR7Param();

        public SR7SubParam SubParam
        {
            set => subParams[ParamName] = value;
            get => subParams[ParamName];
        }
        public byte[] Calibration
        {
            set => calibrations[ParamName] = value;
            get => calibrations[ParamName];
        }
        public Calib Calib
        {
            set => calibs[ParamName] = value;
            get => calibs[ParamName];
        }

        Dictionary<string, SR7SubParam> subParams = new Dictionary<string, SR7SubParam>();
        Dictionary<string, byte[]> calibrations = new Dictionary<string, byte[]>();
        Dictionary<string, Calib> calibs = new Dictionary<string, Calib>();

        private string _ParamName = string.Empty;
        public string ParamName
        {
            set
            {
                if (_ParamName != value)
                {
                    ClearData();
                }
                if (!subParams.ContainsKey(value))
                {
                    subParams.Add(value, new SR7SubParam());
                }
                if (!calibrations.ContainsKey(value))
                {
                    calibrations.Add(value, null);
                }
                if (!calibs.ContainsKey(value))
                {
                    calibs.Add(value, null);
                }
                _ParamName = value;
            }
            get => _ParamName;
        }

        public string[] GetParamNames()
        {
            List<string> names = new List<string>();
            string camSetPath = AppDomain.CurrentDomain.BaseDirectory + "Data\\CamSet";
            if (Directory.Exists(camSetPath))
            {
                string[] paths = Directory.GetDirectories(camSetPath);
                foreach (var path in paths)
                {
                    names.Add(Path.GetFileName(path));
                }
            }
            return names.ToArray();
        }

        public bool IsExistParamName(string name)
        {
            return subParams.ContainsKey(name);
        }

        public void CopyParam(string source, string target)
        {
            if (subParams.ContainsKey(source) && subParams[source] != null)
            {
                if (subParams.ContainsKey(target))
                {
                    subParams[target] = subParams[source].Clone();
                }
                else
                {
                    subParams.Add(target, subParams[source].Clone());
                }
            }
            if (calibrations.ContainsKey(source) && calibrations[source] != null)
            {
                if (calibrations.ContainsKey(target))
                {
                    calibrations[target] = (byte[])calibrations[source].Clone();
                }
                else
                {
                    calibrations.Add(target, (byte[])calibrations[source].Clone());
                }
            }
            if (calibs.ContainsKey(source) && calibs[source] != null)
            {
                if (calibs.ContainsKey(target))
                {
                    calibs[target] = calibs[source].Clone();
                }
                else
                {
                    calibs.Add(target, calibs[source].Clone());
                }
            }
        }

        //HImage Image;
        public event Action<string> ErrStr;//回调方式返回错误信息
        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;
        string Rc2String(int rc)
        {
            try
            {
                return "失败信息：" + ((SR7IF_ERROR)rc).ToString();
            }
            catch (Exception)
            {
                return "失败代码：" + rc;
            }
        }

        public bool Load()
        {
            _errMsg = string.Empty;
            bool result = true;
            string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data";
            try
            {
                string camParamPath = basePath + "\\SR7Param.xml";
                if (File.Exists(camParamPath))
                {
                    XmlSerializer xml = new XmlSerializer(Param.GetType());
                    using (FileStream stream = new FileStream(camParamPath, FileMode.OpenOrCreate))
                    {
                        Param = (SR7Param)xml.Deserialize(stream);
                        //stream.Close();
                    }
                    if (Param == null)
                    {
                        Param = new SR7Param();
                        result = false;
                        _errMsg = camParamPath + "文件格式异常";
                    }
                }
                else
                {
                    _errMsg = camParamPath + "文件不存在";
                    result = false;
                }
            }
            catch (Exception ex)
            {
                result = false;
                _errMsg = ex.ToString();
            }
            if (!result)
            {
                result = true;
                try
                {
                    string camParamPath = basePath + "\\SR7Param_bak.xml";
                    if (File.Exists(camParamPath))
                    {
                        XmlSerializer xml = new XmlSerializer(Param.GetType());
                        using (FileStream stream = new FileStream(camParamPath, FileMode.OpenOrCreate))
                        {
                            Param = (SR7Param)xml.Deserialize(stream);
                            //stream.Close();
                        }
                        if (Param == null)
                        {
                            Param = new SR7Param();
                            result = false;
                        }
                        else
                        {
                            File.Copy(camParamPath, basePath + "\\SR7Param.xml", true);
                        }
                    }
                    else
                    {
                        result = false;
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                }
            }

            bool results = true;
            subParams.Clear();
            calibrations.Clear();
            calibs.Clear();
            string camSetPath = basePath + "\\CamSet";
            if (Directory.Exists(camSetPath))
            {
                string[] paths = Directory.GetDirectories(camSetPath);
                foreach (var path in paths)
                {
                    string name = Path.GetFileName(path);
                    subParams.Add(name, new SR7SubParam());
                    calibrations.Add(name, null);
                    calibs.Add(name, null);
                    bool result1 = true;
                    try
                    {
                        string camParamPath = path + "\\SR7SubParam.xml";
                        if (File.Exists(camParamPath))
                        {
                            XmlSerializer xml = new XmlSerializer(typeof(SR7SubParam));
                            using (FileStream stream = new FileStream(camParamPath, FileMode.OpenOrCreate))
                            {
                                subParams[name] = (SR7SubParam)xml.Deserialize(stream);
                            }
                            if (subParams[name] == null)
                            {
                                subParams[name] = new SR7SubParam();
                                result1 = false;
                                _errMsg = camParamPath + "文件格式异常";
                            }
                        }
                        else
                        {
                            _errMsg = camParamPath + "文件不存在";
                            result1 = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        result1 = false;
                        _errMsg = ex.ToString();
                    }
                    if (!result1)
                    {
                        result1 = true;
                        try
                        {
                            string camParamPath = path + "\\SR7SubParam_bak.xml";
                            if (File.Exists(camParamPath))
                            {
                                XmlSerializer xml = new XmlSerializer(typeof(SR7SubParam));
                                using (FileStream stream = new FileStream(camParamPath, FileMode.OpenOrCreate))
                                {
                                    subParams[name] = (SR7SubParam)xml.Deserialize(stream);
                                }
                                if (subParams[name] == null)
                                {
                                    subParams[name] = new SR7SubParam();
                                    result1 = false;
                                    _errMsg = camParamPath + "文件格式异常";
                                }
                                else
                                {
                                    File.Copy(camParamPath, path + "\\SR7SubParam.xml", true);
                                }
                            }
                            else
                            {
                                result1 = false;
                            }
                        }
                        catch (Exception ex)
                        {
                            result1 = false;
                        }
                    }

                    string errMsg = string.Empty;
                    bool result2 = true;
                    try
                    {
                        string calibrationPath = path + "\\Calibration.bin";
                        if (File.Exists(calibrationPath))
                        {
                            using (FileStream stream = new FileStream(calibrationPath, FileMode.Open))
                            {
                                byte[] buffer = new byte[stream.Length];
                                stream.Read(buffer, 0, buffer.Length);

                                byte[] data = new byte[buffer.Length - 4];
                                Buffer.BlockCopy(buffer, 0, data, 0, data.Length);
                                byte[] enddata = buffer.Skip(buffer.Length - 4).ToArray();
                                byte[] md5 = System.Security.Cryptography.MD5.Create().ComputeHash(data);

                                if (enddata[0] == md5[md5.Length - 4] && enddata[1] == md5[md5.Length - 3] && enddata[2] == md5[md5.Length - 2] && enddata[3] == md5[md5.Length - 1])
                                {
                                    //Calibration = buffer;
                                    calibrations[name] = data;
                                }
                                else
                                {
                                    errMsg += calibrationPath + "文件格式异常\r\n";
                                    result2 = false;
                                }
                            }
                        }
                        else
                        {
                            errMsg += calibrationPath + "文件不存在\r\n";
                            result2 = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        result2 = false;
                        errMsg += ex.ToString() + "\r\n";
                    }
                    if (!result2)
                    {
                        result2 = true;
                        try
                        {
                            string calibrationPath = path + "\\Calibration_bak.bin";
                            if (File.Exists(calibrationPath))
                            {
                                using (FileStream stream = new FileStream(calibrationPath, FileMode.Open))
                                {
                                    byte[] buffer = new byte[stream.Length];
                                    stream.Read(buffer, 0, buffer.Length);

                                    byte[] data = new byte[buffer.Length - 4];
                                    Buffer.BlockCopy(buffer, 0, data, 0, data.Length);
                                    byte[] enddata = buffer.Skip(buffer.Length - 4).ToArray();
                                    byte[] md5 = System.Security.Cryptography.MD5.Create().ComputeHash(data);

                                    if (enddata[0] == md5[md5.Length - 4] && enddata[1] == md5[md5.Length - 3] && enddata[2] == md5[md5.Length - 2] && enddata[3] == md5[md5.Length - 1])
                                    {
                                        calibrations[name] = data;
                                        File.Copy(calibrationPath, path + "\\Calibration.bin", true);
                                    }
                                    else
                                    {
                                        result2 = false;
                                    }
                                }
                            }
                            else
                            {
                                result2 = false;
                            }
                        }
                        catch (Exception ex)
                        {
                            result2 = false;
                        }
                    }
                    if (!subParams[name].isTwo)
                    {
                        result2 = true;
                    }

                    bool result3 = true;
                    try
                    {
                        string calibPath = path + "\\Calib.lin";
                        if (File.Exists(calibPath))
                        {
                            using (FileStream stream = new FileStream(calibPath, FileMode.Open))
                            {
                                BinaryFormatter bf = new BinaryFormatter();
                                calibs[name] = (Calib)bf.Deserialize(stream);
                                if (calibs[name] == null)
                                {
                                    result3 = false;
                                    errMsg += calibPath + "文件格式异常\r\n";
                                }
                            }
                        }
                        else
                        {
                            errMsg += calibPath + "文件不存在\r\n";
                            result3 = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        result3 = false;
                        _errMsg += ex.ToString() + "\r\n";
                    }
                    if (!result3)
                    {
                        result3 = true;
                        try
                        {
                            string calibPath = path + "\\Calib_bak.lin";
                            if (File.Exists(calibPath))
                            {
                                using (FileStream stream = new FileStream(calibPath, FileMode.Open))
                                {
                                    BinaryFormatter bf = new BinaryFormatter();
                                    calibs[name] = (Calib)bf.Deserialize(stream);
                                    if (calibs[name] == null)
                                    {
                                        result3 = false;
                                    }
                                    else
                                    {
                                        File.Copy(calibPath, path + "\\Calib.bin", true);
                                    }
                                }
                            }
                            else
                            {
                                result3 = false;
                            }
                        }
                        catch (Exception ex)
                        {
                            result3 = false;
                        }
                    }
                    if (!subParams[name].isTwo)
                    {
                        result3 = true;
                    }
                    if (!result2 && !result3)
                    {
                        _errMsg += "\r\n" + errMsg;
                    }

                    if (!(result1 && (result2 || result3)))
                    {
                        results = false;
                    }
                }
            }
            else
            {
                _errMsg = camSetPath + "文件夹不存在";
                results = false;
            }

            return result && results;
        }
        public bool Save()
        {
            bool result = true;
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data";
                if (!Directory.Exists(basePath))
                {
                    Directory.CreateDirectory(basePath);
                }

                {
                    string camParamPath = basePath + "\\SR7Param.xml";
                    XmlSerializer xml = new XmlSerializer(Param.GetType());
                    using (FileStream stream = new FileStream(camParamPath, FileMode.Create))
                    {
                        xml.Serialize(stream, Param);
                        //stream.Close();
                    }
                    File.Copy(camParamPath, basePath + "\\SR7Param_bak.xml", true);
                }

                foreach (var name in subParams.Keys)
                {
                    string path = basePath + "\\CamSet\\" + name;
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    string camParamPath = path + "\\SR7SubParam.xml";
                    XmlSerializer xml = new XmlSerializer(subParams[name].GetType());
                    using (FileStream stream = new FileStream(camParamPath, FileMode.Create))
                    {
                        xml.Serialize(stream, subParams[name]);
                        //stream.Close();
                    }
                    File.Copy(camParamPath, path + "\\SR7SubParam_bak.xml", true);
                }

                foreach (var name in calibrations.Keys)
                {
                    string path = basePath + "\\CamSet\\" + name;
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    string calibrationPath = path + "\\Calibration.bin";
                    if (calibrations[name] != null)
                    {
                        using (FileStream stream = new FileStream(calibrationPath, FileMode.Create))
                        {
                            byte[] md5 = System.Security.Cryptography.MD5.Create().ComputeHash(calibrations[name]);
                            var data = calibrations[name].Concat(md5.Skip(md5.Length - 4)).ToArray();
                            stream.Write(data, 0, calibrations[name].Length + 4);
                            //stream.Close();
                        }
                        File.Copy(calibrationPath, path + "\\Calibration_bak.bin", true);
                    }
                }

                foreach (var name in calibs.Keys)
                {
                    string path = basePath + "\\CamSet\\" + name;
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    string calibPath = path + "\\Calib.lin";
                    if (calibs[name] != null)
                    {
                        using (FileStream stream = new FileStream(calibPath, FileMode.Create))
                        {
                            BinaryFormatter bf = new BinaryFormatter();
                            bf.Serialize(stream, calibs[name]);
                        }
                        File.Copy(calibPath, path + "\\Calib_bak.lin", true);
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                _errMsg = ex.ToString();
            }
            return result;
        }
        public bool Open()
        {
            return connect(Param.ip);
        }

        public bool Close()
        {
            return disconnect();
        }

        public void ShowCamSetForm()
        {
            new SR7FormCamSet(this).ShowDialog();
        }
        public void ShowCalibrationForm()
        {
            new FormCalibration(this).ShowDialog();
        }
        public void ShowHeightForm()
        {
            new SR7FormHeight(this).ShowDialog();
        }

        #region 变量

        //Cam Id : 0 1 2 3 多个控制器时的标识号，从0开始
        int _id = 0;

        public bool IsConnect => _isConnect;
        bool _isConnect = false;

        // 0 un finish 1 finish callback
        public bool Refresh = false;

        int _imageLine = 0;
        int _copyNum = 0;

        /// <summary>
        /// 已采集数量
        /// </summary>
        public int FinishNum => _finishNum;
        int _finishNum = 0;

        /// <summary>
        /// 相机采集完成标志, 0:未完成，1：成功，-1：采集位置范围不对，-2：采集数据不够，-3：编码器值获取失败，-4：软件开始批处理失败
        /// </summary>
        public int CamFinish => _camFinish;
        int _camFinish = 0;

        /// <summary>
        /// 图像合成完成标志， 0:未完成，-1：失败，1：成功
        /// </summary>
        public int ImageFinish => _imageFinish;
        int _imageFinish = 0;

        /// <summary>
        /// 采集长度
        /// </summary>
        public int CamLength => subParams[ParamName].camLength;

        /// <summary>
        /// 采集宽度
        /// </summary>
        public int CamWidth => subParams[ParamName].camWidth;

        public bool IsTwo => subParams[ParamName].isTwo;

        public bool IsOutPutGray => subParams[ParamName].isOutPutGray;

        public int ImageWidth => subParams[ParamName].imageWidth;

        public int ImageHeight => subParams[ParamName].imageHeight;

        public double XInterval => subParams[ParamName].xInterval;

        public double YInterval => subParams[ParamName].yInterval;

        public double DepthKen => subParams[ParamName].depthKen;

        uint _originEncoder = 2147483648;//原点编码器值
        uint sEncoder;//截取开始编码器值
        uint eEncoder;//截取结束编码器值

        public int[][] CamHeightData = new int[2][] { null, null };       //相机高度数据缓存
        public byte[][] CamGrayData = new byte[2][] { null, null };       //相机灰度数据缓存
        public uint[][] EncoderData = new uint[2][] { null, null };      //编码器数据缓存

        public int[][] ImageHeightData = new int[2][] { null, null };       //图像高度数据缓存
        public byte[][] ImageGrayData = new byte[2][] { null, null };       //图像灰度数据缓存

        int[] MergeHeightData32;
        ushort[] MergeHeightData16;

        #endregion


        #region 相机方法

        public bool IsOnlineCameraB()
        {
            return SR7LinkFunc.SR7IF_GetOnlineCameraB(_id) == 0;
        }
        public int GetCamWidth()
        {
            //if (camParam.isTwo)//人为设置单双头
            if (SR7LinkFunc.SR7IF_GetOnlineCameraB(_id) == 0)//但实际装双头就会返回双头数据，所以要实际判断
            {
                return SR7LinkFunc.SR7IF_ProfileDataWidth(_id, new IntPtr()) / 2;//获取到的宽度居然是两个相机加起来的宽度
            }
            else
            {
                return SR7LinkFunc.SR7IF_ProfileDataWidth(_id, new IntPtr());
            }
        }
        public bool InitSet()
        {
            if (!ChangeProgram(subParams[ParamName].ProgramNum))
            {
                _errMsg = "相机切换参数号失败：" + ErrMsg;
                return false;
            }
            Thread.Sleep(20);
            int w = GetCamWidth();
            if (w != CamWidth)
            {
                _errMsg = $"设置相机宽度{CamWidth}与获取宽度{w}不一致";
                ErrStr?.Invoke(_errMsg);
            }
            if (!setParam(_id, SR7IF_SETTING_ITEM.BATCH_ON_OFF, (int)SR7IF_BATCH_ON_OFF.ON))
            {
                _errMsg = "批处理开关设置失败：" + _errMsg;
                return false;
            }
            if (!setParam(_id, SR7IF_SETTING_ITEM.TRIG_MODE, (int)Enum.Parse(typeof(SR7IF_TRIG_MODE), subParams[ParamName].TRIG_MODE)))
            {
                _errMsg = "触发模式设置失败：" + _errMsg;
                return false;
            }
            if (!setParam(_id, SR7IF_SETTING_ITEM.ENCODER_TYPE, (int)SR7IF_ENCODER_TYPE.E_2_4))
            {
                _errMsg = "编码器类型设置失败：" + _errMsg;
                return false;
            }
            if (!setParam(_id, SR7IF_SETTING_ITEM.BATCH_POINT, subParams[ParamName].camLength))
            {
                _errMsg = "采集长度设置失败：" + _errMsg;
                return false;
            }
            if (!setParam(_id, SR7IF_SETTING_ITEM.REFINING_POINTS, Math.Abs(subParams[ParamName].encoderScale)))
            {
                _errMsg = "细化点数设置失败：" + _errMsg;
                return false;
            }
            if (!setParam(_id, SR7IF_SETTING_ITEM.SAMPLED_CYCLE, subParams[ParamName].hz))
            {
                _errMsg = "采集频率设置失败：" + _errMsg;
                return false;
            }

            return true;
        }
        /// <summary>
        /// 切换参数组
        /// </summary>
        /// <param name="No"></param>
        /// <returns></returns>
        public bool ChangeProgram(int No)
        {
            int rc = SR7LinkFunc.SR7IF_SwitchProgram(_id, No - 1);
            if (rc != 0)
            {
                _errMsg = "SR7IF_SwitchProgram Err:" + Rc2String(rc);
                return false;
            }
            return true;
        }
        /// <summary>
        /// 获取一条轮廓数据
        /// </summary>
        /// <param name="CamHeightData"></param>
        /// <returns></returns>
        public bool GetSingleProfile(out int[] CamHeightData)
        {
            int count = SR7LinkFunc.SR7IF_ProfileDataWidth(0, new IntPtr());
            CamHeightData = new int[count];
            uint[] EncoderData = new uint[2];
            for (int i = 0; i < CamHeightData.Length; i++)
            {
                CamHeightData[i] = -1000000000;
            }
            using (PinnedObject pCamHeightData = new PinnedObject(CamHeightData))
            {
                using (PinnedObject pEncoderData = new PinnedObject(EncoderData))
                {
                    int rc = SR7LinkFunc.SR7IF_GetSingleProfile(0, pCamHeightData.Pointer, pEncoderData.Pointer);
                    if (0 == rc)
                    {
                        return true;
                    }
                    _errMsg = "SR7IF_GetSingleProfile Err:" + Rc2String(rc);
                    return false;
                }
            }
        }
        bool InitData()
        {
            try
            {
                for (int index = 0; index < 2; index++)
                {
                    CamHeightData[index] = new int[subParams[ParamName].camWidth * subParams[ParamName].camLength];
                    CamGrayData[index] = new byte[subParams[ParamName].camWidth * subParams[ParamName].camLength];
                    EncoderData[index] = new uint[subParams[ParamName].camLength];
                    Parallel.For(0, subParams[ParamName].camWidth, j =>
                    {
                        CamHeightData[index][j] = -1000000000;
                        CamGrayData[index][j] = byte.MinValue;
                    });
                    Parallel.For(0, subParams[ParamName].camLength, i =>
                    {
                        Buffer.BlockCopy(CamHeightData[index], 0, CamHeightData[index], subParams[ParamName].camWidth * sizeof(int) * i, subParams[ParamName].camWidth * sizeof(int));
                        Buffer.BlockCopy(CamGrayData[index], 0, CamGrayData[index], subParams[ParamName].camWidth * i, subParams[ParamName].camWidth);
                        EncoderData[index][i] = 2147483648;
                    });
                }

                ImageGrayData[0] = new byte[subParams[ParamName].imageWidth * subParams[ParamName].imageHeight];
                ImageGrayData[1] = new byte[subParams[ParamName].imageWidth * subParams[ParamName].imageHeight];
                ImageHeightData[0] = new int[subParams[ParamName].imageWidth * subParams[ParamName].imageHeight];
                ImageHeightData[1] = new int[subParams[ParamName].imageWidth * subParams[ParamName].imageHeight];
                Parallel.For(0, subParams[ParamName].imageWidth, j =>
                {
                    ImageGrayData[0][j] = byte.MinValue;
                    ImageHeightData[0][j] = -1000000000;
                });
                Parallel.For(0, subParams[ParamName].imageHeight, i =>
                {
                    Buffer.BlockCopy(ImageGrayData[0], 0, ImageGrayData[0], subParams[ParamName].imageWidth * i, subParams[ParamName].imageWidth);
                    Buffer.BlockCopy(ImageGrayData[0], 0, ImageGrayData[1], subParams[ParamName].imageWidth * i, subParams[ParamName].imageWidth);
                    Buffer.BlockCopy(ImageHeightData[0], 0, ImageHeightData[0], subParams[ParamName].imageWidth * sizeof(int) * i, subParams[ParamName].imageWidth * sizeof(int));
                    Buffer.BlockCopy(ImageHeightData[0], 0, ImageHeightData[1], subParams[ParamName].imageWidth * sizeof(int) * i, subParams[ParamName].imageWidth * sizeof(int));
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
            CamHeightData = new int[2][] { null, null };       //相机高度数据缓存
            CamGrayData = new byte[2][] { null, null };       //相机灰度数据缓存
            EncoderData = new uint[2][] { null, null };      //编码器数据缓存
            ImageHeightData = new int[2][] { null, null };       //图像高度数据缓存
            ImageGrayData = new byte[2][] { null, null };       //图像灰度数据缓存
            MergeHeightData32 = null;
            MergeHeightData16 = null;
        }

        //ip: sample 192.168.0.10
        bool connect(string ip)
        {
            try
            {
                if (_isConnect)
                {
                    disconnect();
                }

                SR7IF_ETHERNET_CONFIG _ethernetConfig;

                string[] ipTmp = ip.Split('.');
                if (ipTmp.Length != 4)
                {
                    //Ip Num Is Err.
                    _errMsg = "Ip Num Is Err.";
                    return false;
                }

                _ethernetConfig.abyIpAddress = new Byte[]
                {
                    Convert.ToByte(ipTmp[0]),
                    Convert.ToByte(ipTmp[1]),
                    Convert.ToByte(ipTmp[2]),
                    Convert.ToByte(ipTmp[3])
                };

                int rc = SR7LinkFunc.SR7IF_EthernetOpen((int)_id, ref _ethernetConfig);
                if (rc != 0)
                {
                    _errMsg = "SR7IF_EthernetOpen Err:" + Rc2String(rc);
                    return false;
                }

                //弃用
                //batchOneTimeCallBack = new SR7IF_BatchOneTimeCallBack(BatchOneTimeCallBack);
                //int reT = SR7LinkFunc.SR7IF_SetBatchOneTimeDataHandler((int)_id, batchOneTimeCallBack);

                _isConnect = true;
            }
            catch (Exception e)
            {
                _errMsg = "connect Err." + e.ToString();
                return false;
            }

            return true;
        }

        bool disconnect()
        {
            try
            {
                //建立连接 SR7IF_CommClose 断开连接
                int rc = SR7LinkFunc.SR7IF_CommClose(_id);
                if (0 != rc)
                {
                    _errMsg = "SR7IF_CommClose Err:" + Rc2String(rc);
                    return false;
                }
                _isConnect = false;
            }
            catch (Exception ex)
            {
                _errMsg = "SR7IF_HighSpeedDataEthernetCommunicationInitalize Err." + ex.Message;
                return false;
            }

            return true;
        }

        Thread threadCamRun;
        Thread threadImageRun;
        Thread threadGetEncoder;

        /// <summary>
        /// 开始批处理
        /// </summary>
        /// <returns></returns>
        public bool Start()
        {
            return Start(subParams[ParamName].isIOstart, subParams[ParamName].startOffset, subParams[ParamName].imageOffset);
        }

        /// <summary>
        /// 开始批处理
        /// </summary>
        /// <param name="trigger">true:硬件，false：软件</param>
        /// <param name="startOffset">软件开始前的移动量（行数）</param>
        /// <param name="imageOffset">图像截取的起点移动量（行数）</param>
        /// <returns></returns>
        public bool Start(bool trigger, int startOffset, int imageOffset)
        {
            try
            {
                if (threadGetEncoder != null && threadGetEncoder.IsAlive || threadCamRun != null && threadCamRun.IsAlive || threadImageRun != null && threadImageRun.IsAlive)
                {
                    _errMsg = $"上一个采集流程未结束(threadGetEncoder:{threadGetEncoder != null && threadGetEncoder.IsAlive},threadCamRun:{threadCamRun != null && threadCamRun.IsAlive},threadImageRun:{threadImageRun != null && threadImageRun.IsAlive})";
                    return false;
                }

                if (!InitSet())
                {
                    _errMsg = "初始化设置失败：" + ErrMsg;
                    return false;
                }
                Thread.Sleep(10);

                //获取编码器值，上电初始值为2147483648，在此基础上加减
                int rc = SR7LinkFunc.SR7IF_GetCurrentEncoder(_id, out _originEncoder);
                if (rc < 0)
                {
                    _errMsg = "原点编码器值获取失败:" + Rc2String(rc); ;
                    return false;
                }
                sEncoder = (uint)(_originEncoder + (imageOffset + 1) * subParams[ParamName].encoderScale);//截取开始编码器值
                eEncoder = (uint)(sEncoder + subParams[ParamName].imageHeight * subParams[ParamName].encoderScale);//截取结束编码器值

                if (!InitData())
                {
                    _errMsg = "初始化数据失败：" + ErrMsg;
                    return false;
                }

                moveHalf = false;

                Refresh = false;
                _camFinish = 0;
                _imageFinish = 0;
                _finishNum = 0;
                _listEncoder.Clear();
                _listImagIndex.Clear();

                //循环
                _copyNum = 0;
                _imageLine = 0;
                bStop = false;

                if (trigger)
                {
                    int reT = SR7LinkFunc.SR7IF_StartIOTriggerMeasure(0, -1, 0);
                    if (reT < 0)
                    {
                        _errMsg = "硬件开始批处理失败:" + Rc2String(reT);
                        return false;
                    }
                    threadCamRun = null;
                    threadCamRun = new Thread(CamLoopRun);
                    threadCamRun.Start();
                }
                else
                {//软开始
                    if (subParams[ParamName].TRIG_MODE == Enum.GetName(typeof(SR7IF_TRIG_MODE), SR7IF_TRIG_MODE.ENCODER))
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
                _errMsg = "start Err." + ex.Message;
                return false;
            }

            return true;
        }

        bool bStop = true;

        void StartWithEncoder(object offset)
        {
            uint nowEncoder = _originEncoder;
            uint startEncoder = (uint)(_originEncoder + (subParams[ParamName].encoderScale * (int)offset));
            threadCamRun = null;
            threadCamRun = new Thread(CamLoopRun);

            try
            {
                while (!bStop)
                {
                    if ((subParams[ParamName].encoderScale > 0 && nowEncoder >= startEncoder) || (subParams[ParamName].encoderScale <= 0 && nowEncoder <= startEncoder))
                    {
                        int reT = SR7LinkFunc.SR7IF_StartMeasure(0, -1);
                        if (reT < 0)
                        {
                            _errMsg = "软件开始批处理失败:" + Rc2String(reT);
                            ErrStr?.Invoke(_errMsg);
                            _camFinish = -4;
                            return;
                        }
                        threadCamRun.Start();
                        break;
                    }
                    //获取编码器值
                    int rc = SR7LinkFunc.SR7IF_GetCurrentEncoder(_id, out nowEncoder);
                    if (rc < 0)
                    {
                        _errMsg = "编码器值获取失败:" + Rc2String(rc);
                        ErrStr?.Invoke(_errMsg);
                        _camFinish = -3;
                        return;
                    }
                    Thread.Sleep(5);
                }
            }
            catch (Exception ex)
            {
                _errMsg = "函数StartWithEncoder异常:" + ex.ToString();
                ErrStr?.Invoke(_errMsg);
                _camFinish = -5;
            }
        }
        void CamLoopRun()
        {
            if (subParams[ParamName].isTwo)
            {
                threadImageRun = null;
                threadImageRun = new Thread(ImageRun);//拼接
                threadImageRun.Start();
            }
            while (_camFinish == 0 && !bStop)
            {
                //int rc = GetRollData();
                int rc = GetSomeData();
                if (rc < 0)
                {
                    ErrStr?.Invoke(Rc2String(rc));
                }
                Thread.Sleep(5);
            }
            if (_camFinish != 0)
            {
                //try
                //{
                //    //原点，开始，结束
                //    string str = ",原点：," + _originEncoder + ",相机开始：," + EncoderData[0][0] + ",图像开始：," + sEncoder + ",图像结束：," + eEncoder + ",相机结束：," + EncoderData[0][_finishNum - 1] + ",间隔：," + (int)(EncoderData[0][0] - _originEncoder) + "," + (int)(sEncoder - EncoderData[0][0]) + "," + (int)(eEncoder - sEncoder) + "," + (int)(EncoderData[0][_finishNum - 1] - eEncoder);

                //    DateTime now = DateTime.Now;
                //    string day = now.ToString("yyyy-MM-dd");
                //    string time = now.ToString("HH:mm:ss");
                //    string path = "Data\\Encoder\\";
                //    if (!Directory.Exists(path))
                //    {
                //        Directory.CreateDirectory(path);
                //    }
                //    File.AppendAllText(path + day + ".csv", time + str + "\r\n");
                //}
                //catch
                //{ }
            }
        }
        /// <summary>
        /// 图像拼接
        /// </summary>
        void ImageRun()
        {
            try
            {
                if (Calib != null && Calib.Enable)
                {
                    while (!bStop)
                    {
                        if (CamFinish == 1/*|| CamFinish == -1*/)//
                        {
                            int rc = PointAndPointMerge(ImageHeightData[0], ImageHeightData[1], subParams[ParamName].imageWidth, subParams[ParamName].imageHeight, subParams[ParamName].depthScale, Calib, out MergeHeightData16);
                            if (rc == 0)
                            {
                                _imageFinish = 1;
                            }
                            else
                            {
                                _imageFinish = -1;
                                ErrStr?.Invoke("拼接失败：" + ComCamFun.GetMergeErr(rc));
                            }
                            return;
                        }
                        else if (CamFinish < 0)
                        {
                            return;
                        }
                        else
                        {
                            Thread.Sleep(100);
                        }
                    }
                }
                else
                {
                    MergeHeightData32 = new int[ImageWidth * ImageHeight];
                    Parallel.For(0, ImageWidth, j =>
                    {
                        MergeHeightData32[j] = -1000000000;
                    });
                    Parallel.For(0, ImageHeight, i =>
                    {
                        Buffer.BlockCopy(MergeHeightData32, 0, MergeHeightData32, ImageWidth * sizeof(int) * i, ImageWidth * sizeof(int));
                    });
                    while (!bStop)
                    {
                        if (CamFinish == 1)//
                        {
                            //判断一下
                            if (ImageHeightData[0] == null || ImageHeightData[1] == null)
                            {
                                ErrStr?.Invoke("拼接失败：" + ComCamFun.GetMergeErr(-5));
                                return ;
                            }
                            if (Calibration == null)
                            {
                                ErrStr?.Invoke("拼接失败：" + ComCamFun.GetMergeErr(-6));

                                return;
                            }
                            if (subParams[ParamName].imageWidth < 1 || subParams[ParamName].imageHeight < 1)
                            {
                                ErrStr?.Invoke("拼接失败：" + ComCamFun.GetMergeErr(-2));

                                return;
                            }
                            if (Calibration[0] != (byte)subParams[ParamName].imageWidth || Calibration[1] != (byte)(subParams[ParamName].imageWidth >> 8))
                            {
                                ErrStr?.Invoke("拼接失败：" + ComCamFun.GetMergeErr(-3));

                                return;
                            }
                            int numA = 0, numB = 0;
                            for (int k = 0; k < ImageHeightData[0].Length; k++)
                            {
                                if (ImageHeightData[0][k] > -1000000000)
                                {
                                    numA++;
                                    if (numA > 100000)
                                    {
                                        break;
                                    }
                                }
                            }
                            for (int k = 0; k < ImageHeightData[1].Length; k++)
                            {
                                if (ImageHeightData[1][k] > -1000000000)
                                {
                                    numB++;
                                    if (numB > 100000)
                                    {
                                        break;
                                    }
                                }
                            }

                            if (numA <= 100000 || numB<= 100000)
                            {
                                ErrStr?.Invoke("拼接失败：" + ComCamFun.GetMergeErr(-4));

                                return;
                            }



                            using (PinnedObject pin1 = new PinnedObject(ImageHeightData[0]))
                            {
                                using (PinnedObject pin2 = new PinnedObject(ImageHeightData[1]))
                                {
                                    using (PinnedObject pin = new PinnedObject(MergeHeightData32))
                                    {
                                        

                                        int rc = PointAndPointMerge(pin1.Pointer, pin2.Pointer, subParams[ParamName].imageWidth, subParams[ParamName].imageHeight, subParams[ParamName].xInterval, subParams[ParamName].yInterval, Calibration, pin.Pointer);
                                        if (rc == 0)
                                        {
                                            _imageFinish = 1;
                                        }
                                        else
                                        {
                                            //临时修改
                                            //保存数据
                                            try
                                            {
                                                Int32Image.save_tmp_data(subParams[ParamName].imageWidth, subParams[ParamName].imageHeight, subParams[ParamName].xInterval, subParams[ParamName].yInterval, subParams[ParamName].depthKen,
                                                    subParams[ParamName].imageWidth, subParams[ParamName].imageHeight, subParams[ParamName].xInterval, subParams[ParamName].yInterval, subParams[ParamName].depthKen,
                                                    ImageHeightData[0], ImageHeightData[1], Calibration);
                                            }
                                            catch (Exception ex)
                                            {
                                                _imageFinish = -1;
                                                ErrStr?.Invoke("参数保存失败：" + ex.Message);
                                                return;
                                            }

                                            _imageFinish = -1;
                                            ErrStr?.Invoke("拼接失败：" + ComCamFun.GetMergeErr(rc));
                                        }
                                        return;
                                    }
                                }
                            }
                        }
                        else if (CamFinish < 0)
                        {
                            return;
                        }
                        else
                        {
                            Thread.Sleep(100);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _imageFinish = -1;
                ErrStr?.Invoke("拼接异常：" + ex.ToString());
            }
        }

        public bool Stop()
        {
            try
            {
                bStop = true;
                int rc = SR7LinkFunc.SR7IF_StopMeasure(_id);
                if (rc != 0)
                {
                    _errMsg = "SR7IF_StopMeasure Err:" + Rc2String(rc);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _errMsg = "stop Err:" + ex.Message;
                return false;
            }
            return true;
        }
        public bool _Stop()
        {
            try
            {
                int rc = SR7LinkFunc.SR7IF_StopMeasure(_id);
                if (rc != 0)
                {
                    _errMsg = "SR7IF_StopMeasure Err:" + Rc2String(rc);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _errMsg = "stop Err:" + ex.Message;
                return false;
            }
            return true;
        }

        public bool softTrigOne()
        {
            int errT = SR7LinkFunc.SR7IF_TriggerOneBatch(_id);
            if (errT != 0)
            {
                _errMsg = "软件触发失败:" + Rc2String(errT);
                return false;
            }
            return true;
        }

        #region 一般方法
        public bool setParam(int iAB, SR7IF_SETTING_ITEM SupportItem, int num)
        {
            try
            {
                int depth = 0x02;//1 掉电不保存;2 掉电保存
                int configNum = subParams[ParamName].ProgramNum;//配置序号

                int Category = 0x00;//不同页面 0 1 2 
                int Item = 0x01;
                int[] tar = new int[4] { iAB, 0, 0, 0 };

                int DataSize = 0;
                if (!TransCategory((int)SupportItem, out Category, out Item, out DataSize))
                {
                    return false;
                }

                byte[] pData = null;
                if (!TransNum(num, DataSize, ref pData))
                {
                    return false;
                }

                using (PinnedObject pin = new PinnedObject(pData))
                {
                    int err = SR7LinkFunc.SR7IF_SetSetting((uint)_id, depth, 15 + configNum,
                        Category, Item, tar, pin.Pointer, DataSize);
                    if (err != 0)
                    {
                        _errMsg = "SR7IF_SetSetting Err:" + Rc2String(err);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _errMsg = "setParam Err. " + ex.Message;
                return false;
            }
            return true;
        }

        public bool getParam(int iAB, int SupportItem, out int num)
        {
            num = 0;
            try
            {
                if (SupportItem <= 0x3000)
                {
                    int configNum = subParams[ParamName].ProgramNum;//配置序号

                    int Category = 0x00;//不同页面 0 1 2 
                    int Item = 0x01;
                    int[] tar = new int[4] { iAB, 0, 0, 0 };

                    int DataSize = 1;

                    if (!TransCategory(SupportItem, out Category, out Item, out DataSize))
                    {
                        return false;
                    }

                    byte[] pData = new byte[DataSize];

                    using (PinnedObject pin = new PinnedObject(pData))
                    {
                        int err = SR7LinkFunc.SR7IF_GetSetting((uint)_id, 15 + configNum,
                             Category, Item, tar, pin.Pointer, DataSize);

                        if (err != 0)
                        {
                            _errMsg = "SR7IF_SetSetting Err:" + Rc2String(err);
                            return false;
                        }

                        //Get Data
                        for (int i = 0; i < pData.Length; i++)
                        {
                            num += pData[i] * (int)Math.Pow(256, i);
                        }
                    }
                }
                else if (SupportItem <= 0x4000 && SupportItem >= 0x3000)
                {
                    switch (SupportItem)
                    {
                        //X数据宽度(单位像素)
                        case (int)SR7IF_SETTING_ITEM.X_PIXEL:
                            num = SR7LinkFunc.SR7IF_ProfileDataWidth(_id, new IntPtr());
                            break;
                        default:
                            _errMsg = "参数SupportItem输入错误";
                            return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _errMsg = "getParam Err." + ex.Message;
                return false;
            }
            return true;
        }

        public bool getParam(int iAB, int SupportItem, out double num)
        {
            num = 0.0;
            try
            {
                switch (SupportItem)
                {
                    //X Resolution  
                    case (int)SR7IF_SETTING_ITEM.X_RESOLUTION:
                        num = SR7LinkFunc.SR7IF_ProfileData_XPitch(_id, new IntPtr());
                        break;
                    default:
                        _errMsg = "参数SupportItem输入错误";
                        return false;
                }
            }
            catch (Exception ex)
            {
                _errMsg = "getParam Err. " + ex.Message;
                return false;
            }
            return true;
        }

        //返回指定端口0 - 7 输入电平，0/False 低 1/True 高
        public int GetIo(uint port, out bool level)
        {
            level = false;
            try
            {
                using (PinnedObject pin = new PinnedObject(level))
                {
                    int err = SR7LinkFunc.SR7IF_GetInputPortLevel((uint)_id, port, pin.Pointer);

                    if (err != 0)
                    {
                        return -2;
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine("GetIo:" + ex.Message);
                return -1;
            }
            return 0;
        }

        public int SetIo(uint port, bool level)
        {
            try
            {
                int err = SR7LinkFunc.SR7IF_SetOutputPortLevel((uint)_id, port, level);

                if (err != 0)
                {
                    return -2;
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine("SetIo:" + ex.Message);
                return -1;
            }
            return 0;
        }

        private bool TransNum(int num, int DataSize, ref byte[] byteNum)
        {
            try
            {
                byteNum = new byte[DataSize];

                for (int i = 0; i < DataSize; i++)
                {
                    byteNum[i] = (byte)((num >> (i * 8)) & 0xFF);
                }
            }
            catch (Exception ex)
            {
                _errMsg = "TransNum Err. " + ex.Message;
                return false;
            }
            return true;
        }

        private bool TransCategory(int SupportItem, out int Category, out int Item, out int DataSize)
        {
            Category = SupportItem / 256;
            Item = SupportItem % 256;
            DataSize = 1;
            try
            {
                switch (SupportItem)
                {
                    //触发模式
                    case (int)SR7IF_SETTING_ITEM.TRIG_MODE:
                        DataSize = 1;
                        break;
                    //采样周期
                    case (int)SR7IF_SETTING_ITEM.SAMPLED_CYCLE:
                        DataSize = 4;
                        break;
                    //批处理开关
                    case (int)SR7IF_SETTING_ITEM.BATCH_ON_OFF:
                        DataSize = 1;
                        break;
                    //编码器类型
                    case (int)SR7IF_SETTING_ITEM.ENCODER_TYPE:
                        DataSize = 1;
                        break;
                    //细化点数
                    case (int)SR7IF_SETTING_ITEM.REFINING_POINTS:
                        DataSize = 2;
                        break;
                    //批处理点数
                    case (int)SR7IF_SETTING_ITEM.BATCH_POINT:
                        DataSize = 2;
                        break;
                    //感光灵敏度
                    case (int)SR7IF_SETTING_ITEM.SENSITIVITY:
                        DataSize = 1;
                        break;
                    //曝光时间
                    case (int)SR7IF_SETTING_ITEM.EXP_TIME:
                        DataSize = 1;
                        break;
                    //光亮控制
                    case (int)SR7IF_SETTING_ITEM.LIGHT_CONTROL:
                        DataSize = 1;
                        break;
                    //激光亮度上限
                    case (int)SR7IF_SETTING_ITEM.LIGHT_MAX:
                        DataSize = 1;
                        break;
                    //激光亮度下限
                    case (int)SR7IF_SETTING_ITEM.LIGHT_MIN:
                        DataSize = 1;
                        break;
                    //峰值灵敏度
                    case (int)SR7IF_SETTING_ITEM.PEAK_SENSITIVITY:
                        DataSize = 1;
                        break;
                    //峰值选择
                    case (int)SR7IF_SETTING_ITEM.PEAK_SELECT:
                        DataSize = 1;
                        break;
                    //X轴中位数滤波
                    case (int)SR7IF_SETTING_ITEM.FILTER_X_MEDIAN:
                        DataSize = 1;
                        break;
                    //Y轴中位数滤波
                    case (int)SR7IF_SETTING_ITEM.FILTER_Y_MEDIAN:
                        DataSize = 1;
                        break;
                    //X轴平滑滤波
                    case (int)SR7IF_SETTING_ITEM.FILTER_X_SMOOTH:
                        DataSize = 1;
                        break;
                    //Y轴平滑滤波
                    case (int)SR7IF_SETTING_ITEM.FILTER_Y_SMOOTH:
                        DataSize = 2;
                        break;
                    default:
                        Item = 0;
                        DataSize = 1;
                        _errMsg = "输入SupportItem参数不存在";
                        return false;
                }
            }
            catch (Exception ex)
            {
                _errMsg = "TransCategory Err. " + ex.Message;
                return false;
            }
            return true;
        }

        public int getCamBOnline(out int num)
        {
            num = (SR7LinkFunc.SR7IF_GetOnlineCameraB(_id) == 0) ? 2 : 1;
            return 0;
        }

        //返回的高度height 是FS的一半
        public int getCamHeight(out double height)
        {
            height = 0.0;
            try
            {
                //获取型号判断高度范围
                IntPtr str_Model = SR7LinkFunc.SR7IF_GetModels(_id);
                String s_model = Marshal.PtrToStringAnsi(str_Model);

                switch (s_model)
                {
                    case "SR7050": height = 2.5; break;
                    case "SR7080": height = 6.0; break;
                    case "SR7140": height = 12.0; break;
                    case "SR7240": height = 20.0; break;
                    case "SR7400": height = 100.0; break;
                    case "SR7300": height = 144.0; break;
                    case "SR7900": height = 250.0; break;
                    case "SR71600": height = 750.0; break;

                    case "SR7060D": height = 3.0; break;//????

                    case "SR8020": height = 2.6; break;
                    case "SR8060": height = 9.0; break;

                    case "SR6030": height = 5.0; break;
                    case "SR6070": height = 13.5; break;
                    case "SR6071": height = 35.5; break;
                    case "SR6130": height = 70.0; break;
                    case "SR6260": height = 145.0; break;

                    default:
                        return -2;
                }
            }
            catch
            {
                return -1;
            }
            return 0;
        }

        #endregion
        bool moveHalf = false;
        List<int> _listImagIndex = new List<int>();
        List<uint> _listEncoder = new List<uint>();
        /// <summary>
        /// 有限模式循环获取数据
        /// </summary>
        /// <returns></returns>
        private int GetSomeData()
        {
            try
            {
                int camNum = SR7LinkFunc.SR7IF_GetOnlineCameraB(_id) == 0 ? 2 : 1;
                if (IsTwo && camNum == 1)
                {
                    ErrStr?.Invoke("相机B不在线！");
                }

                int lenght = subParams[ParamName].camLength < 1000 ? subParams[ParamName].camLength : 1000;

                uint[] encoderData = new uint[camNum * lenght];      //编码器数据缓存
                GCHandle hEncoderData = GCHandle.Alloc(encoderData, GCHandleType.Pinned);//固定内存地址           
                IntPtr pEncoderData = Marshal.UnsafeAddrOfPinnedArrayElement(encoderData, 0);
                int countEncoder = SR7LinkFunc.SR7IF_GetEncoderContiune(_id, new IntPtr(), pEncoderData, lenght);
                hEncoderData.Free();

                if (countEncoder > 0)
                {
                    Console.WriteLine("返回行数" + countEncoder);

                    int[] heightData = new int[subParams[ParamName].camWidth * camNum * countEncoder];       //高度数据缓存
                    GCHandle hHeightData = GCHandle.Alloc(heightData, GCHandleType.Pinned);//固定内存地址
                    IntPtr pHeightData = Marshal.UnsafeAddrOfPinnedArrayElement(heightData, 0);
                    int countHeight = SR7LinkFunc.SR7IF_GetProfileContiuneData(_id, new IntPtr(), pHeightData, countEncoder);
                    hHeightData.Free();

                    byte[] grayData = new byte[subParams[ParamName].camWidth * camNum * countEncoder];       //灰度数据缓存
                    if (subParams[ParamName].isOutPutGray)
                    {
                        GCHandle hGrayData = GCHandle.Alloc(grayData, GCHandleType.Pinned);//固定内存地址
                        IntPtr pGrayData = Marshal.UnsafeAddrOfPinnedArrayElement(grayData, 0);
                        int countGray = SR7LinkFunc.SR7IF_GetIntensityContiuneData(_id, new IntPtr(), pGrayData, countEncoder);
                        hGrayData.Free();
                        if (countGray <= 0)
                        {
                            ErrStr?.Invoke("获取不到灰度数据，请在EdgeImaging软件中开启灰度图输出！");
                        }
                    }

                    if (countHeight != countEncoder)
                    {
                        ErrStr?.Invoke("轮廓数据数量与编码器数据数量不一致");
                    }

                    //初始偏移值
                    int[] off = new int[] { subParams[ParamName].aOffX, subParams[ParamName].bOffX };
                    //判断修改越界偏移值
                    for (int camIndex = 0; camIndex < off.Length; camIndex++)
                    {
                        off[camIndex] = off[camIndex] < 0 ? 0 : off[camIndex] > subParams[ParamName].camWidth - subParams[ParamName].imageWidth ? subParams[ParamName].camWidth - subParams[ParamName].imageWidth : off[camIndex];
                    }
                    bool b编码器触发 = subParams[ParamName].TRIG_MODE == Enum.GetName(typeof(SR7IF_TRIG_MODE), SR7IF_TRIG_MODE.ENCODER);
                    //按顺序复制
                    for (int i = 0; i < countEncoder; i++)
                    {
                        {//原始数据复制
                            for (int camIndex = 0; camIndex < camNum; camIndex++)
                            {
                                Buffer.BlockCopy(heightData, (subParams[ParamName].camWidth * camNum * i + subParams[ParamName].camWidth * camIndex) * sizeof(int), CamHeightData[camIndex], subParams[ParamName].camWidth * _finishNum * sizeof(int), subParams[ParamName].camWidth * sizeof(int));
                                if (subParams[ParamName].isOutPutGray)
                                {
                                    Buffer.BlockCopy(grayData, (subParams[ParamName].camWidth * camNum * i + subParams[ParamName].camWidth * camIndex) * sizeof(byte), CamGrayData[camIndex], subParams[ParamName].camWidth * _finishNum * sizeof(byte), subParams[ParamName].camWidth * sizeof(byte));
                                }
                                EncoderData[camIndex][_finishNum] = encoderData[i * camNum + camIndex];
                            }
                        }

                        if (b编码器触发)
                        {//按编码器值复制
                            uint indexEncoder = encoderData[i * camNum];//复制行编码器值
                            int line = ((int)(indexEncoder - sEncoder)) / subParams[ParamName].encoderScale;//对应图像行数
                            bool m = subParams[ParamName].encoderScale > 0 ? indexEncoder >= sEncoder && indexEncoder < eEncoder : indexEncoder <= sEncoder && indexEncoder > eEncoder;//判断编码器值是否处于开始与结束之间
                            if (m /*&& line >= _imageLine*/)
                            {
                                ////////20240105
                                if (line > _imageLine)
                                {
                                    ErrStr?.Invoke($"图像跳帧起点{_imageLine}，跳帧数量{line - _imageLine}");
                                }
                                ////////
                                for (int camIndex = 0; camIndex < camNum; camIndex++)
                                {
                                    Buffer.BlockCopy(heightData, (subParams[ParamName].camWidth * camNum * i + subParams[ParamName].camWidth * camIndex + off[camIndex]) * sizeof(int), ImageHeightData[camIndex], subParams[ParamName].imageWidth * line * sizeof(int), subParams[ParamName].imageWidth * sizeof(int));
                                    if (subParams[ParamName].isOutPutGray)
                                    {
                                        Buffer.BlockCopy(grayData, (subParams[ParamName].camWidth * camNum * i + subParams[ParamName].camWidth * camIndex + off[camIndex]) * sizeof(byte), ImageGrayData[camIndex], subParams[ParamName].imageWidth * line * sizeof(byte), subParams[ParamName].imageWidth * sizeof(byte));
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
                            int line = _finishNum - subParams[ParamName].imageOffset;//对应图像行数
                            if (0 <= line && line < subParams[ParamName].imageHeight)//判断是否处于开始与结束之间
                            {
                                for (int camIndex = 0; camIndex < camNum; camIndex++)
                                {
                                    Buffer.BlockCopy(heightData, (subParams[ParamName].camWidth * camNum * i + subParams[ParamName].camWidth * camIndex + off[camIndex]) * sizeof(int), ImageHeightData[camIndex], subParams[ParamName].imageWidth * line * sizeof(int), subParams[ParamName].imageWidth * sizeof(int));
                                    if (subParams[ParamName].isOutPutGray)
                                    {
                                        Buffer.BlockCopy(grayData, (subParams[ParamName].camWidth * camNum * i + subParams[ParamName].camWidth * camIndex + off[camIndex]) * sizeof(byte), ImageGrayData[camIndex], subParams[ParamName].imageWidth * line * sizeof(byte), subParams[ParamName].imageWidth * sizeof(byte));
                                    }
                                }

                                _copyNum++;
                            }
                        }

                        _finishNum++;//采集到的行数累加
                    }

                    //判断完成
                    if (_finishNum >= subParams[ParamName].camLength || _imageLine >= subParams[ParamName].imageHeight)
                    {
                        Console.WriteLine("停止");
                        if (_copyNum >= subParams[ParamName].imageHeight)
                        {
                            _camFinish = 1;
                        }
                        else
                        {
                            if (b编码器触发)
                            {
                                uint s = subParams[ParamName].encoderScale > 0 ? _listEncoder.Min() : _listEncoder.Max(), e = subParams[ParamName].encoderScale > 0 ? _listEncoder.Max() : _listEncoder.Min();
                                _errMsg = $"采集数量未达设置量,相机采集位置{s / subParams[ParamName].encoderScale}({(s - sEncoder) / subParams[ParamName].encoderScale})~{e / subParams[ParamName].encoderScale}({(e - eEncoder) / subParams[ParamName].encoderScale}),相机采集数量为{_finishNum}," +
                                    $"图像拷贝范围{_listImagIndex.Min()}~{_listImagIndex.Max()},图像拷贝数量为{_copyNum},图片目标数量为{subParams[ParamName].imageHeight}";
                            }
                            else
                            {
                                _errMsg = $"采集数量未达设置量,图像拷贝数量为{_copyNum},图片目标数量为{subParams[ParamName].imageHeight}";
                            }
                            ErrStr?.Invoke(_errMsg);
                            if (_copyNum / (float)subParams[ParamName].imageHeight > 0.9)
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
                        if (!_Stop())
                        {
                            ErrStr?.Invoke(_errMsg = "自动停止失败：" + ErrMsg);
                        }
                    }
                    Refresh = true;
                }
                else
                {
                    uint nowEncoder;
                    int rc = SR7LinkFunc.SR7IF_GetCurrentEncoder(_id, out nowEncoder);
                    if (rc == 0)
                    {
                        int line = ((int)(nowEncoder - _originEncoder)) / subParams[ParamName].encoderScale;//对应行数
                        if (!moveHalf && line > subParams[ParamName].imageHeight / 10)//移出过
                        {
                            moveHalf = true;
                        }
                        if (moveHalf)
                        {
                            if (line < subParams[ParamName].imageHeight / 10)//移回
                            {
                                Console.WriteLine("采集失败，停止");
                                _errMsg = "采集失败:相机已移回，仅采集到的相机数据量" + _finishNum;
                                ErrStr?.Invoke(_errMsg);
                                _camFinish = -2;//采集失败
                                if (!_Stop())
                                {
                                    ErrStr?.Invoke("自动停止失败：" + ErrMsg);
                                }
                            }
                        }
                    }
                    else
                    {
                        _errMsg = "编码器值获取失败";
                        ErrStr?.Invoke(_errMsg);
                        _camFinish = -3;
                    }
                }
                return countEncoder;
            }
            catch (Exception ex)
            {
                _errMsg = "采集异常：" + ex.ToString();
                ErrStr?.Invoke(_errMsg);
                _camFinish = -5;
                return 0;
            }
        }

#if false

        #region 弃用方法
        /// <summary>
        /// 无限循环模式获取数据
        /// </summary>
        /// <returns></returns>
        private int GetRollData()
        {
            int lenght = camParam.camLength < 1000 ? camParam.camLength : 1000;
            int[] heightData = new int[camParam.camWidth * 2 * lenght];       //高度数据缓存
            byte[] grayData = new byte[camParam.camWidth * 2 * lenght];       //灰度数据缓存
            uint[] encoderData = new uint[2 * lenght];      //编码器数据缓存
            long[] frameId = new long[lenght];            //帧编号
            int[] frameLoss = new int[2 * lenght];        //掉帧数量

            int count;
            using (PinnedObject pHeightData = new PinnedObject(heightData))
            {
                using (PinnedObject pGrayData = new PinnedObject(grayData))
                {
                    using (PinnedObject pEncoderData = new PinnedObject(encoderData))
                    {
                        using (PinnedObject pFrameId = new PinnedObject(frameId))
                        {
                            using (PinnedObject pFrameLoss = new PinnedObject(frameLoss))
                            {
                                count = SR7LinkFunc.SR7IF_GetBatchRollData(0, new IntPtr(), pHeightData.Pointer, pGrayData.Pointer, pEncoderData.Pointer, pFrameId.Pointer, pFrameLoss.Pointer, lenght);
                            }
                        }
                    }
                }
            }
            Console.WriteLine("返回行数" + count);
            if (count > 0)
            {
                //判断是否衔接上
                if (frameId[0] > _finishNum)
                {
                    //数据衔接不上
                    Console.WriteLine("行数断开" + (frameId[0] - _finishNum));
                }
                else if (frameId[0] < _finishNum)
                {
                    //数据重复
                    Console.WriteLine("行数重复" + (_finishNum - frameId[0]));
                }

                //按帧编号复制
                for (int i = 0; i < count; i++)
                {
                    //frameId[i]指示到哪一行了
                    if (frameId[i] < camParam.camLength)//判断是否超限
                    {
                        Buffer.BlockCopy(heightData, camParam.camWidth * 2 * i * sizeof(int), CamHeightData[0], (int)(camParam.camWidth * frameId[i] * sizeof(int)), camParam.camWidth * sizeof(int));//相机0
                        Buffer.BlockCopy(heightData, (camParam.camWidth * 2 * i + camParam.camWidth) * sizeof(int), CamHeightData[1], (int)(camParam.camWidth * frameId[i] * sizeof(int)), camParam.camWidth * sizeof(int));//相机1

                        Buffer.BlockCopy(grayData, camParam.camWidth * 2 * i, CamGrayData[0], (int)(camParam.camWidth * frameId[i]), camParam.camWidth);//相机0
                        Buffer.BlockCopy(grayData, camParam.camWidth * 2 * i + camParam.camWidth, CamGrayData[1], (int)(camParam.camWidth * frameId[i]), camParam.camWidth);//相机1

                        EncoderData[0][frameId[i]] = encoderData[i * 2];
                        EncoderData[1][frameId[i]] = encoderData[i * 2 + 1];


                        uint indexEncoder = encoderData[i * 2];//复制行编码器值
                        int line = (int)((indexEncoder - sEncoder) / camParam.encoderScale);//对应图像行数
                        bool m = camParam.encoderScale > 0 ? indexEncoder >= sEncoder && indexEncoder < eEncoder : indexEncoder <= sEncoder && indexEncoder > eEncoder;//判断编码器值是否处于开始与结束之间
                        if (m && line >= _imageLine)
                        {
                            int Aoff = (camParam.camWidth - camParam.imageWidth) / 2;
                            int ABoff = 360;
                            Aoff = Aoff < 0 ? 0 : Aoff > camParam.camWidth - camParam.imageWidth ? camParam.camWidth - camParam.imageWidth : Aoff;
                            int Boff = Aoff + ABoff < 0 ? 0 : Aoff + ABoff > camParam.camWidth - camParam.imageWidth ? camParam.camWidth - camParam.imageWidth : Aoff + ABoff;

                            Buffer.BlockCopy(heightData, (camParam.camWidth * 2 * i + Aoff) * 4, ImageHeightData[0], (int)(camParam.imageWidth * line * 4), camParam.imageWidth * 4);
                            Buffer.BlockCopy(heightData, (camParam.camWidth * 2 * i + camParam.camWidth + Boff) * 4, ImageHeightData[1], (int)(camParam.imageWidth * line * 4), camParam.imageWidth * 4);
                            _copyNum++;
                            _imageLine = line + 1;
                        }

                    }
                    else
                    {
                        break;//如果帧编号单调递增
                    }
                }

                _finishNum += count;//采集到的行数累加

                //判断完成
                if (frameId[count - 1] >= camParam.camLength - 1)
                {
                    Console.WriteLine("停止");
                    _camFinish = 1;
                    if (!Stop())
                    {
                        str_Err = "自动停止失败：" + GetErrStr();
                        ErrStr?.Invoke(str_Err);
                    }

                    //判断掉帧
                    if (_copyNum < camParam.camLength)
                    {
                        Console.WriteLine("掉帧" + (camParam.camLength - _copyNum));
                    }
                }

                //判断掉帧(不清楚数据格式，正常是都是0)
                if (frameLoss[0] > 0 || frameLoss[1] > 0)
                {

                }

                Refresh = true;
            }
            return count;

        }

        // Once Callback
        SR7IF_BatchOneTimeCallBack batchOneTimeCallBack;
        private void BatchOneTimeCallBack(IntPtr info, IntPtr data)
        {

            Trace.WriteLine("BatchOneTimeCallBack!");

            SR7IF_STR_CALLBACK_INFO coninfo = new SR7IF_STR_CALLBACK_INFO();
            coninfo = (SR7IF_STR_CALLBACK_INFO)Marshal.PtrToStructure(info, typeof(SR7IF_STR_CALLBACK_INFO));

            if (coninfo.returnStatus == -100)
                return;

            int mBatchPoint = coninfo.BatchPoints;
            int mBatchWidth = coninfo.xPoints;

            IntPtr[] mTmpData = new IntPtr[2];
            IntPtr[] mTmpGraydata = new IntPtr[2];
            IntPtr[] mTmpEncoderdata = new IntPtr[2];

            for (int index = 0; index < coninfo.HeadNumber; index++)
            {
                mTmpData[index] = SR7LinkFunc.SR7IF_GetBatchProfilePoint(data, index);
                mTmpGraydata[index] = SR7LinkFunc.SR7IF_GetBatchIntensityPoint(data, index);
                mTmpEncoderdata[index] = SR7LinkFunc.SR7IF_GetBatchEncoderPoint(data, index);

                if (mTmpData[index] != IntPtr.Zero)
                {
                    Marshal.Copy(mTmpData[index], CamHeightData[index], 0, mBatchPoint * mBatchWidth);
                }
                else
                {
                    Trace.WriteLine("内存不足,相机头A高度数据获取失败");
                }

                if (mTmpGraydata[index] != IntPtr.Zero)
                {
                    Marshal.Copy(mTmpGraydata[index], CamGrayData[index], 0, mBatchPoint * mBatchWidth);
                }
                else
                {
                    Trace.WriteLine("内存不足,相机头A灰度数据获取失败");
                }

                if (mTmpEncoderdata[index] != IntPtr.Zero)
                {
                    int[] encoderData = new int[camParam.camLength];
                    Marshal.Copy(mTmpEncoderdata[index], encoderData, 0, mBatchPoint);
                    Buffer.BlockCopy(encoderData, 0, EncoderData[index], 0, camParam.camLength * 4);
                }
                else
                {
                    Trace.WriteLine("内存不足,相机头A编码器获取失败");
                }

            }

            GC.Collect();
            Refresh = true;
            _finishNum = mBatchPoint;
            if (mBatchPoint >= camParam.camLength)
            {
                _camFinish = 1;
            }
            if (EncoderData[0][mBatchPoint - 1] >= (_originEncoder + (camParam.imageOffset + camParam.imageHeight) * camParam.encoderScale))
            {
                //批处理结束编码器值>=截取结束编码器值
                _camFinish = 1;
            }
        }
        #endregion

#endif


        #endregion  相机方法


        #region 图像方法


        public bool GetHeight(int[] CamHeightData, double pos1, double pos2, out double Height)
        {
            Height = 0;
            double[] doubles = new double[CamHeightData.Length];
            for (int i = 0; i < doubles.Length; i++)
            {
                doubles[i] = CamHeightData[i] > -1000000000 ? CamHeightData[i] / 100000.0 : -1000;//转成mm
            }
            //if (doubles.Average() > -1000)
            {
                int s = (int)(pos1 * (doubles.Length - 1));
                int e = (int)(pos2 * (doubles.Length - 1));
                int l = Math.Abs(e - s);
                var v = doubles.Skip(Math.Min(s, e)).Take(l).SkipWhile(m => { return m == -1000; });//跳过不在计算范围和无效的值
                if (v.Count() > l / 2)
                {
                    Height = v.Average();
                    return true;
                }
                else
                {
                    _errMsg = "轮廓有效数据未超一半";
                    return false;
                }
            }
        }

        /// <summary>
        /// 获取int图片(经编码器值排列)
        /// </summary>
        /// <param name="iAB">0，1相机</param>
        /// <returns></returns>
        public int[] GetHeightImage(int iAB)
        {
            return _camFinish == 1 ? ImageHeightData[iAB] : null;
        }
        public HImage GetHeightHImage(int index)
        {
            return Int32ToHImage(GetHeightImage(index));
        }

        public HImage GetMergeHeightHImage()
        {
            if (MergeHeightData16 != null)
            {
                return ComCamFun.UInt16ToHImage(MergeHeightData16, subParams[ParamName].imageWidth, subParams[ParamName].imageHeight);
            }
            else
            {
                return Int32ToHImage(MergeHeightData32);
            }
        }
        public byte[] GetGrayImage(int index)
        {
            return ImageGrayData[index];
        }
        public HImage GetGrayHImage(int index)
        {
            return ComCamFun.ByteToHImage(GetGrayImage(index), subParams[ParamName].imageWidth, subParams[ParamName].imageHeight);
        }


        /// <summary>
        /// int[]转16位HImage
        /// </summary>
        /// <param name="image32Data"></param>
        /// <returns></returns>
        public HImage Int32ToHImage(int[] image32Data)
        {
            return ComCamFun.Int32ToHImage(image32Data, subParams[ParamName].imageWidth, subParams[ParamName].imageHeight, subParams[ParamName].depthScale);
        }
        public HImage Int32ToHImage(int[] image32Data, int width, int height, double depthScale)
        {
            return ComCamFun.Int32ToHImage(image32Data, width, height, depthScale);
        }

        public int PointAndPointCalibration(int[] image1, int[] image2, int width, int height, double xInterval, double yInterval, out byte[] Calibration)
        {
            return ComCamFun.PointAndPointCalibration(image1, image2, width, height, xInterval, yInterval, out Calibration);
        }
        public int PointAndPointMerge(int[] image1, int[] image2, int width, int height, double xInterval, double yInterval, byte[] calibration, out int[] mergeData)
        {
            return ComCamFun.PointAndPointMerge(image1, image2, width, height, xInterval, yInterval, calibration, out mergeData);
        }
        public int PointAndPointMerge(IntPtr imagePtr1, IntPtr imagePtr2, int width, int height, double xInterval, double yInterval, byte[] calibration, IntPtr mergeDataPtr)
        {
            return ComCamFun.PointAndPointMerge(imagePtr1, imagePtr2, width, height, xInterval, yInterval, calibration, mergeDataPtr);
        }

        public int PointAndPointCalibration(int[] image1, int[] image2, int width, int height, double xInterval, double yInterval, double depthScale, out Calib calib)
        {
            return ComCamFun.PointAndPointCalibration(image1, image2, width, height, xInterval, yInterval, depthScale, out calib);
        }

        public int PointAndPointMerge(int[] image1, int[] image2, int width, int height, double depthScale, Calib calib, out ushort[] mergeData)
        {
            return ComCamFun.PointAndPointMerge(image1, image2, width, height, depthScale, calib, out mergeData);
        }

        public int PointAndPointMerge(int[] image1, int[] image2, int width, int height, double depthScale, Calib calib, out int[] mergeData)
        {
            return ComCamFun.PointAndPointMerge(image1, image2, width, height, depthScale, calib, out mergeData);
        }

        public int PointAndPointMerge(int[] image1, int[] image2, int width, int height, double depthScale, Calib calib, out HImage mergeHImage)
        {
            return ComCamFun.PointAndPointMerge(image1, image2, width, height, depthScale, calib, out mergeHImage);
        }
        #endregion

    }
}
