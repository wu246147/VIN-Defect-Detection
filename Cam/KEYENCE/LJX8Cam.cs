using HalconDotNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Camera
{
    public class LJX8Cam : ICam
    {
        public LJX8Param Param = new LJX8Param();
        public LJX8SubParam SubParam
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

        Dictionary<string, LJX8SubParam> subParams = new Dictionary<string, LJX8SubParam>();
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
                    subParams.Add(value, new LJX8SubParam());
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

        public bool IsConnect { get { return _isConnect; } }
        bool _isConnect = false;

        LJX8[] lJX8 = new LJX8[] { new LJX8(0), new LJX8(1) };

        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;
        public event Action<string> ErrStr;

        public LJX8Cam()
        {
            for (int i = 0; i < lJX8.Length; i++)
            {
                lJX8[i].ErrStr += LJX8_ErrStr;
            }
        }

        private void LJX8_ErrStr(string errStr)
        {
            ErrStr?.Invoke(errStr);
        }

        public bool Load()
        {
            bool result = true;
            string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data";
            try
            {
                string camParamPath = basePath + "\\LJX8Param.xml";
                if (File.Exists(camParamPath))
                {
                    XmlSerializer xml = new XmlSerializer(Param.GetType());
                    using (FileStream stream = new FileStream(camParamPath, FileMode.OpenOrCreate))
                    {
                        Param = (LJX8Param)xml.Deserialize(stream);
                        //stream.Close();
                    }
                    if (Param == null)
                    {
                        Param = new LJX8Param();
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
                    string camParamPath = basePath + "\\LJX8Param_bak.xml";
                    if (File.Exists(camParamPath))
                    {
                        XmlSerializer xml = new XmlSerializer(Param.GetType());
                        using (FileStream stream = new FileStream(camParamPath, FileMode.OpenOrCreate))
                        {
                            Param = (LJX8Param)xml.Deserialize(stream);
                            //stream.Close();
                        }
                        if (Param == null)
                        {
                            Param = new LJX8Param();
                            result = false;
                        }
                        else
                        {
                            File.Copy(camParamPath, basePath + "\\LJX8Param.xml", true);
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
                    subParams.Add(name, new LJX8SubParam());
                    calibrations.Add(name, null);
                    calibs.Add(name, null);
                    bool result1 = true;
                    try
                    {
                        string camParamPath = path + "\\LJX8SubParam.xml";
                        if (File.Exists(camParamPath))
                        {
                            XmlSerializer xml = new XmlSerializer(typeof(LJX8SubParam));
                            using (FileStream stream = new FileStream(camParamPath, FileMode.OpenOrCreate))
                            {
                                subParams[name] = (LJX8SubParam)xml.Deserialize(stream);
                            }
                            if (subParams[name] == null)
                            {
                                subParams[name] = new LJX8SubParam();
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
                            string camParamPath = path + "\\LJX8SubParam_bak.xml";
                            if (File.Exists(camParamPath))
                            {
                                XmlSerializer xml = new XmlSerializer(typeof(LJX8SubParam));
                                using (FileStream stream = new FileStream(camParamPath, FileMode.OpenOrCreate))
                                {
                                    subParams[name] = (LJX8SubParam)xml.Deserialize(stream);
                                }
                                if (subParams[name] == null)
                                {
                                    subParams[name] = new LJX8SubParam();
                                    result1 = false;
                                    _errMsg = camParamPath + "文件格式异常";
                                }
                                else
                                {
                                    File.Copy(camParamPath, path + "\\LJX8SubParam.xml", true);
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
                                    _errMsg = calibrationPath + "文件格式异常";
                                    result2 = false;
                                }
                            }
                        }
                        else
                        {
                            _errMsg = calibrationPath + "文件不存在";
                            result2 = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        result2 = false;
                        _errMsg = ex.ToString();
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
                                    _errMsg = calibPath + "文件格式异常";
                                }
                            }
                        }
                        else
                        {
                            _errMsg = calibPath + "文件不存在";
                            result3 = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        result3 = false;
                        _errMsg = ex.ToString();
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
                    string camParamPath = basePath + "\\LJX8Param.xml";
                    XmlSerializer xml = new XmlSerializer(Param.GetType());
                    using (FileStream stream = new FileStream(camParamPath, FileMode.Create))
                    {
                        xml.Serialize(stream, Param);
                        //stream.Close();
                    }
                    File.Copy(camParamPath, basePath + "\\LJX8Param_bak.xml", true);
                }

                foreach (var name in subParams.Keys)
                {
                    string path = basePath + "\\CamSet\\" + name;
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    string camParamPath = path + "\\LJX8SubParam.xml";
                    XmlSerializer xml = new XmlSerializer(subParams[name].GetType());
                    using (FileStream stream = new FileStream(camParamPath, FileMode.Create))
                    {
                        xml.Serialize(stream, subParams[name]);
                        //stream.Close();
                    }
                    File.Copy(camParamPath, path + "\\LJX8SubParam_bak.xml", true);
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

        bool isOpenTwo = false;
        public bool Open()
        {
            if (_isConnect)
            {
                Close();
            }
            Thread.Sleep(50);
            if (0 != NativeMethods.LJX8IF_Initialize())
            {
                _errMsg = "dll初始化失败（LJX8IF_Initialize）";
                ErrStr?.Invoke(_errMsg);
            }
            Thread.Sleep(50);
            //连接0
            if (!lJX8[0].Open(Param.ip0, Param.port0))
            {
                _errMsg = "0号控制器打开失败,稍后重试：" + lJX8[0].ErrMsg;
                ErrStr?.Invoke(_errMsg);
                Thread.Sleep(50);
                //再次连接0
                if (!lJX8[0].Open(Param.ip0, Param.port0))
                {
                    _errMsg = "0号控制器再次打开失败：" + lJX8[0].ErrMsg;
                    return false;
                }
            }
            if (subParams[ParamName].isTwo)
            {
                Thread.Sleep(50);
                //连接1
                if (!lJX8[1].Open(Param.ip1, Param.port1))
                {
                    _errMsg = "1号控制器打开失败,稍后重试：" + lJX8[1].ErrMsg;
                    ErrStr?.Invoke(_errMsg);
                    Thread.Sleep(50);
                    //再次连接1
                    if (!lJX8[1].Open(Param.ip1, Param.port1))
                    {
                        _errMsg = "1号控制器再次打开失败：" + lJX8[1].ErrMsg;

                        //断开0
                        if (!lJX8[0].Close())
                        {
                            ErrStr?.Invoke("0号控制器关闭失败：" + lJX8[0].ErrMsg);
                        }
                        return false;
                    }
                }
                isOpenTwo = true;
            }
            _isConnect = true;
            return true;
        }

        public bool Close()
        {
            if (!lJX8[0].Close())
            {
                ErrStr?.Invoke("0号控制器关闭失败：" + lJX8[0].ErrMsg);
            }
            if (isOpenTwo)
            {
                if (!lJX8[1].Close())
                {
                    ErrStr?.Invoke("1号控制器关闭失败：" + lJX8[1].ErrMsg);
                }
                isOpenTwo = false;
            }
            NativeMethods.LJX8IF_Finalize();
            _isConnect = false;
            return true;
        }

        int[] MergeHeightData32;
        ushort[] MergeHeightData16;

        public void ClearData()
        {
            foreach (var item in lJX8)
            {
                item.ClearData();
            }
            MergeHeightData32 = null;
            MergeHeightData16 = null;
        }

        public bool Refresh
        {
            get => lJX8[0].Refresh || lJX8[1].Refresh;
            set => lJX8[0].Refresh = lJX8[1].Refresh = value;
        }

        public int CamFinish
        {
            get
            {
                if (subParams[ParamName].isTwo)
                {
                    if (lJX8[0].CamFinish < 0)
                    {
                        return lJX8[0].CamFinish;
                    }
                    if (lJX8[1].CamFinish < 0)
                    {
                        return lJX8[1].CamFinish - 1000;
                    }
                    if (lJX8[0].CamFinish == 1 && lJX8[1].CamFinish == 1)
                    {
                        return 1;
                    }
                    return 0;
                }
                return lJX8[0].CamFinish;
            }
        }

        public int FinishNum
        {
            get
            {
                if (subParams[ParamName].isTwo)
                {
                    return (lJX8[0].FinishNum + lJX8[0].FinishNum) / 2;
                }
                return lJX8[0].FinishNum;
            }
        }

        public int ImageFinish => _imageFinish;
        int _imageFinish = 0;

        public bool IsTwo => subParams[ParamName].isTwo;

        public bool IsOutPutGray => subParams[ParamName].isOutPutGray;

        /// <summary>
        /// 采集长度
        /// </summary>
        public int CamLength => subParams[ParamName].camLength;

        /// <summary>
        /// 采集宽度
        /// </summary>
        public int CamWidth => subParams[ParamName].camWidth;

        public int ImageWidth => subParams[ParamName].imageWidth;

        public int ImageHeight => subParams[ParamName].imageHeight;

        public double XInterval => subParams[ParamName].xInterval;

        public double YInterval => subParams[ParamName].yInterval;

        public double DepthKen => subParams[ParamName].depthKen;

        public bool InitSet()
        {
            if (!lJX8[0].InitSet(SubParam))
            {
                _errMsg = "0号控制器初始化设置失败：" + lJX8[0].ErrMsg;
                return false;
            }
            if (subParams[ParamName].isTwo)
            {
                Thread.Sleep(50);
                if (!lJX8[1].InitSet(SubParam))
                {
                    _errMsg = "1号控制器初始化设置失败：" + lJX8[1].ErrMsg;
                    return false;
                }
            }
            return true;
        }

        Thread threadImageRun;
        bool _stop = false;

        public bool Start()
        {
            return Start(subParams[ParamName].isIOstart, subParams[ParamName].startOffset, subParams[ParamName].imageOffset);
        }
        public bool Start(bool trigger, int startOffset, int imageOffset)
        {
            if (!InitSet())
            {
                return false;
            }

            //按顺序开始(偶报3D相机开始失败:1号控制器开始失败，将两控制器设置不同网段后解决）
            if (!lJX8[0].Start(trigger, startOffset, imageOffset))
            {
                _errMsg = "0号控制器开始失败：" + lJX8[0].ErrMsg;
                return false;
            }
            if (subParams[ParamName].isTwo)
            {
                //Thread.Sleep(50);
                if (!lJX8[1].Start(trigger, startOffset, imageOffset))
                {
                    _errMsg = "1号控制器开始失败：" + lJX8[1].ErrMsg;
                    lJX8[0].Stop();
                    return false;
                }
            }

            //同时开始(经常报3D相机开始失败:0号控制器开始失败：开始高速通道失败,失败信息：32931)将两控制器设置不同网段后或许可以解决
            //if (camParam.isTwo)
            //{
            //    Task<bool> task0 = Task.Run(() => { return lJX8[0].Start(trigger, startOffset, imageOffset); });
            //    Task<bool> task1 = Task.Run(() => { return lJX8[1].Start(trigger, startOffset, imageOffset); });
            //    task0.Wait();
            //    task1.Wait();
            //    if (!task0.Result && !task1.Result)
            //    {
            //        str_Err = "0、1号控制器开始失败：" + lJX8[0].GetErrStr() + "、" + lJX8[1].GetErrStr();
            //        return false;
            //    }
            //    else if (!task0.Result && task1.Result)
            //    {
            //        str_Err = "0号控制器开始失败：" + lJX8[0].GetErrStr();
            //        lJX8[1].Stop();
            //        return false;
            //    }
            //    else if (task0.Result && !task1.Result)
            //    {
            //        str_Err = "1号控制器开始失败：" + lJX8[1].GetErrStr();
            //        lJX8[0].Stop();
            //        return false;
            //    }
            //}
            //else
            //{
            //    Task<bool> task0 = Task.Run(() => { return lJX8[0].Start(trigger, startOffset, imageOffset); });
            //    task0.Wait();
            //    if (task0.Result)
            //    {
            //        str_Err = "0号控制器开始失败：" + lJX8[0].GetErrStr();
            //        return false;
            //    }
            //}

            _stop = false;
            _imageFinish = 0;

            if (subParams[ParamName].isTwo)
            {
                threadImageRun = null;
                threadImageRun = new Thread(ImageRun);
                threadImageRun.Start();
            }
            //Thread.Sleep(100);
            return true;
        }


        /// <summary>
        /// 图像拼接
        /// </summary>
        void ImageRun()
        {
            if (Calib != null && Calib.Enable)
            {
                while (!_stop)
                {
                    if (CamFinish == 1)//
                    {
                        int rc = PointAndPointMerge(lJX8[0]._imageHeightData, lJX8[1]._imageHeightData, subParams[ParamName].imageWidth, subParams[ParamName].imageHeight, subParams[ParamName].depthScale, Calib, out MergeHeightData16);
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
                while (!_stop)
                {
                    if (CamFinish == 1)//
                    {
                        using (PinnedObject pin1 = new PinnedObject(lJX8[0]._imageHeightData))
                        {
                            using (PinnedObject pin2 = new PinnedObject(lJX8[1]._imageHeightData))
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


        public bool Stop()
        {
            _stop = true;

            if (!lJX8[0].Stop())
            {
                _errMsg = "0号控制器停止失败:" + lJX8[0].ErrMsg;
                return false;
            }
            if (isOpenTwo)
            {
                if (!lJX8[1].Stop())
                {
                    _errMsg = "1号控制器停止失败:" + lJX8[1].ErrMsg;
                    return false;
                }
            }
            return true;
        }

        public int[] GetCamHeightData(int index)
        {
            return lJX8[index]._camHeightData32;
        }
        public byte[] GetCamGrayData(int index)
        {
            return lJX8[index]._camGrayData;
        }
        public int[] GetHeightImage(int index)
        {
            return lJX8[index]._imageHeightData;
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
            return lJX8[index]._imageGrayData;
        }
        public int[] GetGrayImage32(int index)
        {
            return lJX8[index]._imageGrayData32;
        }
        public HImage GetGrayHImage(int index)
        {
            return ComCamFun.ByteToHImage(GetGrayImage(index), subParams[ParamName].imageWidth, subParams[ParamName].imageHeight);
        }

        public void ShowCalibrationForm()
        {
            new FormCalibration(this).ShowDialog();
        }

        public void ShowCamSetForm()
        {
            new LJX8FormCamSet(this).ShowDialog();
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
    }
}
