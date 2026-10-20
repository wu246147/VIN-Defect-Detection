using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ZipNamespace;

namespace Camera
{
    public class Int32Image
    {
        int _width, _height;
        int[] _data;
        double _depthKen, _intervalX, _intervalY;
        /// <summary>
        /// 图像宽度
        /// </summary>
        public int Width => _width;
        /// <summary>
        /// 图像高(长)度
        /// </summary>
        public int Height => _height;
        /// <summary>
        /// 图像深度范围（mm）
        /// </summary>
        public double DepthKen => _depthKen;
        /// <summary>
        /// X向分辨率(宽度)
        /// </summary>
        public double IntervalX => _intervalX;
        /// <summary>
        /// Y向分辨率(长度)
        /// </summary>
        public double IntervalY => _intervalY;
        /// <summary>
        /// Z向分辨率(mm/灰度)
        /// </summary>
        public double DepthScale => _depthKen / ushort.MaxValue;

        /// <summary>
        /// 图像数据高度（单位10nm）
        /// </summary>
        public int[] Data => _data;

        public Int32Image(int width, int height, double intervalX, double intervalY, double depthKen, int[] data)
        {
            _width = width;
            _height = height;
            _intervalX = intervalX;
            _intervalY = intervalY;
            _depthKen = depthKen;
            _data = data;
        }

        public static void save_tmp_data(int Width, int Height, double IntervalX, double IntervalY, double DepthKen,
            int Width2, int Height2, double IntervalX2, double IntervalY2, double DepthKen2, 
            int[] imageAData, int[] imageBData, byte[] Calibration)
        {
            try
            {
                //保存临时数据
                //创建临时文件夹
                // 1. 获取当前日期时间
                DateTime now = DateTime.Now;

                // 2. 将日期格式化为文件夹名称（例如：2023-10-05）
                string folderName = now.ToString("yyyy-MM-dd hh-mm-ss");

                // 3. 指定基础路径（可替换为任意有效路径）
                string basePath = AppDomain.CurrentDomain.BaseDirectory;

                // 4. 使用Path.Combine安全地组合完整路径
                string fullPath = Path.Combine(basePath, folderName);

                try
                {
                    // 5. 创建文件夹（若已存在，此方法不会抛出异常）
                    Directory.CreateDirectory(fullPath);
                    Console.WriteLine($"文件夹创建成功： {fullPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"创建失败： {ex.Message}");
                }

                //保存参数
                string pathA = Path.Combine(fullPath, "save_fileA.dat");

                string pathB = Path.Combine(fullPath, "save_fileB.dat");
                string imageAPath = Path.Combine(fullPath, "imageA.dat");
                string imageBPath = Path.Combine(fullPath, "imageB.dat");
                string calibPath = Path.Combine(fullPath, "calib.dat");

                //保存图片

                using (FileStream stream = new FileStream(pathA, FileMode.Create))
                using (BinaryWriter writer = new BinaryWriter(stream, Encoding.ASCII))
                {
                    writer.Write(Width);
                    writer.Write(Height);
                    writer.Write(IntervalX);
                    writer.Write(IntervalY);
                    writer.Write(DepthKen);


                }

                using (FileStream stream = new FileStream(pathB, FileMode.Create))
                using (BinaryWriter writer = new BinaryWriter(stream, Encoding.ASCII))
                {
                    writer.Write(Width2);
                    writer.Write(Height2);
                    writer.Write(IntervalX2);
                    writer.Write(IntervalY2);
                    writer.Write(DepthKen2);


                }

                using (FileStream stream = new FileStream(imageAPath, FileMode.Create))
                using (BinaryWriter writer = new BinaryWriter(stream, Encoding.ASCII))
                {
                    ////压缩后保存
                    //byte[] buffer = ZipClass.CompressBytes(Data);
                    //stream.Write(buffer, 0, buffer.Length);

                    // 保存原数据
                    writer.Write(imageAData.Length); // 写入长度
                    foreach (var item in imageAData) writer.Write(item); // 写入元素
                }
                using (FileStream stream = new FileStream(imageBPath, FileMode.Create))
                using (BinaryWriter writer = new BinaryWriter(stream, Encoding.ASCII))
                {
                    ////压缩后保存
                    //byte[] buffer = ZipClass.CompressBytes(Data);
                    //stream.Write(buffer, 0, buffer.Length);

                    // 保存原数据
                    writer.Write(imageBData.Length); // 写入长度
                    foreach (var item in imageBData) writer.Write(item); // 写入元素
                }

                using (FileStream stream = new FileStream(calibPath, FileMode.Create))
                using (BinaryWriter writer = new BinaryWriter(stream, Encoding.ASCII))
                {
                    // 保存原数据
                    stream.Write(Calibration, 0, Calibration.Length);
                }

            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public static void load_tmp_data(string fullPath, out int Width, out int Height, out double IntervalX, out double IntervalY, out double DepthKen,
             out int Width2, out int Height2, out double IntervalX2, out double IntervalY2, out double DepthKen2,
            out int[] imageAData, out int[] imageBData, out byte[] Calibration)
        {
            imageAData  = null;
            imageBData = null;
            //保存参数
            string pathA = Path.Combine(fullPath, "save_fileA.dat");
            string pathB = Path.Combine(fullPath, "save_fileB.dat");

            string imageAPath = Path.Combine(fullPath, "imageA.dat");
            string imageBPath = Path.Combine(fullPath, "imageB.dat");
            string calibPath = Path.Combine(fullPath, "calib.dat");


            using (FileStream stream = new FileStream(pathA, FileMode.Open))
            using (BinaryReader reader = new BinaryReader(stream, Encoding.ASCII))
            {
                Width = reader.ReadInt32();
                Height = reader.ReadInt32();
                IntervalX = reader.ReadDouble();
                IntervalY = reader.ReadDouble();
                DepthKen =  reader.ReadDouble();
            }

            using (FileStream stream = new FileStream(pathB, FileMode.Open))
            using (BinaryReader reader = new BinaryReader(stream, Encoding.ASCII))
            {
                Width2 = reader.ReadInt32();
                Height2 = reader.ReadInt32();
                IntervalX2 = reader.ReadDouble();
                IntervalY2 = reader.ReadDouble();
                DepthKen2 = reader.ReadDouble();
            }


            using (FileStream stream = new FileStream(imageAPath, FileMode.Open))
            using (BinaryReader reader = new BinaryReader(stream, Encoding.ASCII))
            {
                //读取原数据
                int length = reader.ReadInt32(); // 读取长度
                if (length == Width * Height)
                {
                    imageAData = new int[length];
                    for (int i = 0; i < length; i++)
                        imageAData[i] = reader.ReadInt32(); // 读取元素
                }
            }

            using (FileStream stream = new FileStream(imageBPath, FileMode.Open))
            using (BinaryReader reader = new BinaryReader(stream, Encoding.ASCII))
            {
                //读取原数据
                int length = reader.ReadInt32(); // 读取长度
                if (length == Width * Height)
                {
                    imageBData = new int[length];
                    for (int i = 0; i < length; i++)
                        imageBData[i] = reader.ReadInt32(); // 读取元素
                }
            }

            using (FileStream stream = new FileStream(calibPath, FileMode.Open))
            using (BinaryReader reader = new BinaryReader(stream, Encoding.ASCII))
            {
                Calibration = new byte[stream.Length];
                stream.Read(Calibration, 0, Calibration.Length);
            }
        }

        public void Save(string path)
        {
            using (FileStream stream = new FileStream(path, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(stream, Encoding.ASCII))
            {
                writer.Write("int32Zip".ToArray(), 0, 8);
                writer.Write(44);
                writer.Write(Width);
                writer.Write(Height);
                writer.Write(IntervalX);
                writer.Write(IntervalY);
                writer.Write(DepthKen);

                //压缩后保存
                byte[] buffer = ZipClass.CompressBytes(Data);
                stream.Write(buffer, 0, buffer.Length);

                //// 保存原数据
                //writer.Write(Data.Length); // 写入长度
                //foreach (var item in Data) writer.Write(item); // 写入元素

            }
        }
        public void SavePLY(string path)
        {
            using (FileStream stream = new FileStream(path, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(stream, Encoding.ASCII))
            {
                List<string> list = new List<string>();
                list.Add("ply");
                list.Add("format binary_little_endian 1.0");
                list.Add("comment made by Nan");
                list.Add("comment this file is a cube");
                list.Add($"element vertex {Data.Count(n => n != -1000000000)}");
                list.Add("property float32 x");
                list.Add("property float32 y");
                list.Add("property float32 z");
                list.Add("end_header");
                foreach (string item in list)
                {
                    writer.Write(item.ToArray());
                    writer.Write("\r\n".ToArray());
                }

                float intervalX = (float)IntervalX;
                float intervalY = (float)IntervalY;
                for (int h = 0; h < Height; h++)
                {
                    for (int w = 0; w < Width; w++)
                    {
                        int index = Width * h + w;
                        if (Data[index] != -1000000000)//不是无效数据
                        {
                            writer.Write(intervalX * w);//x
                            writer.Write(intervalY * h);//y
                            writer.Write(Data[index] / 100000f);//z
                        }
                    }
                }
            }

        }
        public void SavePLY_RGB(string path)
        {
            var array = Data.ToList();
            array.RemoveAll(n => n == -1000000000);
            if (array.Count > 0)
            {
                var min = array.Min();
                var max = array.Max();
                double 间距 = max - min;

                using (FileStream stream = new FileStream(path, FileMode.Create))
                using (BinaryWriter writer = new BinaryWriter(stream, Encoding.ASCII))
                {
                    List<string> list = new List<string>();
                    list.Add("ply");
                    list.Add("format binary_little_endian 1.0");
                    list.Add("comment made by Nan");
                    list.Add("comment this file is a cube");
                    list.Add($"element vertex {array.Count}");
                    list.Add("property float32 x");
                    list.Add("property float32 y");
                    list.Add("property float32 z");
                    list.Add("property uchar red");
                    list.Add("property uchar green");
                    list.Add("property uchar blue");
                    list.Add("end_header");
                    foreach (string item in list)
                    {
                        writer.Write(item.ToArray());
                        writer.Write("\r\n".ToArray());
                    }

                    float intervalX = (float)IntervalX;
                    float intervalY = (float)IntervalY;
                    for (int h = 0; h < Height; h++)
                    {
                        for (int w = 0; w < Width; w++)
                        {
                            int index = Width * h + w;
                            if (Data[index] != -1000000000)//不是无效数据
                            {
                                writer.Write(intervalX * w);//x
                                writer.Write(intervalY * h);//y
                                writer.Write(Data[index] / 100000f);//z
                                ComCamFun.GetRGB((Data[index] - min) / 间距, out byte r, out byte g, out byte b);
                                writer.Write(r);//red
                                writer.Write(g);//green
                                writer.Write(b);//blue
                            }
                        }
                    }
                }
            }
        }
        public void SavePCD(string path)
        {
            using (FileStream stream = new FileStream(path, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(stream, Encoding.ASCII))
            {
                List<string> list = new List<string>();
                list.Add("# .PCD v0.7");
                list.Add("VERSION 0.7");
                list.Add("FIELDS x y z");
                list.Add("SIZE 4 4 4");
                list.Add("TYPE F F F");
                list.Add("COUNT 1 1 1");
                list.Add("WIDTH " + Width);
                list.Add("HEIGHT " + Height);
                list.Add("VIEWPOINT 0 0 0 1 0 0 0");
                list.Add("POINTS " + (Width * Height));
                list.Add("DATA binary");
                foreach (string item in list)
                {
                    writer.Write(item.ToArray());
                    writer.Write("\r\n".ToArray());
                }

                float intervalX = (float)IntervalX;
                float intervalY = (float)IntervalY;
                for (int h = 0; h < Height; h++)
                {
                    for (int w = 0; w < Width; w++)
                    {
                        int index = Width * h + w;
                        if (Data[index] != -1000000000)//不是无效数据
                        {
                            writer.Write(intervalX * w);//x
                            writer.Write(intervalY * h);//y
                            writer.Write(Data[index] / 100000f);//x
                        }
                        else
                        {
                            writer.Write(intervalX * w);//x
                            writer.Write(intervalY * h);//y
                            //writer.Write(float.NaN);//x
                            //writer.Write(float.NaN);//y
                            writer.Write(float.NaN);//x
                        }
                    }
                }
            }
        }
        public void SavePCD_RGB(string path)
        {
            var array = Data.ToList();
            array.RemoveAll(n => n == -1000000000);
            if (array.Count > 0)
            {
                var min = array.Min();
                var max = array.Max();
                double 间距 = max - min;

                using (FileStream stream = new FileStream(path, FileMode.Create))
                using (BinaryWriter writer = new BinaryWriter(stream, Encoding.ASCII))
                {
                    List<string> list = new List<string>();
                    list.Add("# .PCD v0.7");
                    list.Add("VERSION 0.7");
                    list.Add("FIELDS x y z rgba");
                    list.Add("SIZE 4 4 4 4");
                    list.Add("TYPE F F F U");
                    list.Add("COUNT 1 1 1 1");
                    list.Add("WIDTH " + Width);
                    list.Add("HEIGHT " + Height);
                    list.Add("VIEWPOINT 0 0 0 1 0 0 0");
                    list.Add("POINTS " + (Width * Height));
                    list.Add("DATA binary");
                    foreach (string item in list)
                    {
                        writer.Write(item.ToArray());
                        writer.Write("\r\n".ToArray());
                    }
                    byte a = 255;
                    float intervalX = (float)IntervalX;
                    float intervalY = (float)IntervalY;
                    for (int h = 0; h < Height; h++)
                    {
                        for (int w = 0; w < Width; w++)
                        {
                            int index = Width * h + w;
                            if (Data[index] != -1000000000)//不是无效数据
                            {
                                writer.Write(intervalX * w);//x
                                writer.Write(intervalY * h);//y
                                writer.Write(Data[index] / 100000f);//z
                                ComCamFun.GetRGB((Data[index] - min) / 间距, out byte r, out byte g, out byte b);

                                writer.Write(b);
                                writer.Write(g);
                                writer.Write(r);
                                writer.Write(a);
                            }
                            else
                            {
                                writer.Write(intervalX * w);//x
                                writer.Write(intervalY * h);//y
                                //writer.Write(float.NaN);//x
                                //writer.Write(float.NaN);//y
                                writer.Write(float.NaN);//z
                                writer.Write(0);//rgba
                            }
                        }
                    }
                }
            }
        }

        static public Int32Image Load(string path)
        {
            using (FileStream stream = new FileStream(path, FileMode.Open))
            using (BinaryReader reader = new BinaryReader(stream, Encoding.ASCII))
            {
                if ("int32Zip" == new string(reader.ReadChars(8)))
                {
                    int index = reader.ReadInt32();
                    int width = reader.ReadInt32();
                    int height = reader.ReadInt32();
                    double intervalX = reader.ReadDouble();
                    double intervalY = reader.ReadDouble();
                    double depthKen = index > 36 ? reader.ReadDouble() : 0;

                    //读取压缩数据
                    byte[] zipBuffer = new byte[stream.Length - index];
                    stream.Position = index;
                    stream.Read(zipBuffer, 0, zipBuffer.Length);
                    byte[] buffer = ZipClass.Decompress(zipBuffer);
                    if (buffer.Length == width * height * sizeof(int))
                    {
                        int[] img = new int[width * height];
                        Buffer.BlockCopy(buffer, 0, img, 0, buffer.Length);
                        return new Int32Image(width, height, intervalX, intervalY, depthKen, img);
                    }

                    ////读取原数据
                    //int length = reader.ReadInt32(); // 读取长度
                    //if (length == width * height * sizeof(int))
                    //{
                    //    int[] img = new int[length];
                    //    for (int i = 0; i < length; i++)
                    //        img[i] = reader.ReadInt32(); // 读取元素
                    //    return new Int32Image(width, height, intervalX, intervalY, depthKen, img);
                    //}


                }
            }
            return null;
        }
        /// <summary>
        /// 擦拭高度（mm）之内的区域
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public Int32Image EraserInside(double min, double max)
        {
            return EraserInside((int)(min * 100000), (int)(max * 100000));
        }
        /// <summary>
        /// 擦拭高度（int）之内的区域
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        Int32Image EraserInside(int min, int max)
        {
            int[] data = new int[_data.Length];
            Parallel.For(0, data.Length, n =>
            {
                data[n] = _data[n] >= min && _data[n] <= max ? -1000000000 : _data[n];
            });
            return new Int32Image(_width, _height, _intervalX, _intervalY, _depthKen, data);
        }
        /// <summary>
        /// 擦拭高度（mm）之外的区域
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public Int32Image EraserOutside(double min, double max)
        {
            return EraserOutside((int)(min * 100000), (int)(max * 100000));
        }
        /// <summary>
        /// 擦拭高度（int）之外的区域
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        Int32Image EraserOutside(int min, int max)
        {
            int[] data = new int[_data.Length];
            Parallel.For(0, data.Length, n =>
            {
                data[n] = _data[n] < min || _data[n] > max ? -1000000000 : _data[n];
            });
            return new Int32Image(_width, _height, _intervalX, _intervalY, _depthKen, data);
        }

        /// <summary>
        /// 擦拭矩形之内的区域
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <returns></returns>
        public Int32Image EraserInside(int x1, int y1, int x2, int y2)
        {
            int[] data = new int[_data.Length];
            Parallel.For(0, data.Length, n =>
            {
                int y = n / _width;
                int x = n % _width;
                data[n] = x >= x1 && x <= x2 && y >= y1 && y <= y2 ? -1000000000 : _data[n];
            });
            return new Int32Image(_width, _height, _intervalX, _intervalY, _depthKen, data);
        }
        /// <summary>
        /// 擦拭矩形之外的区域
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <returns></returns>
        public Int32Image EraserOutside(int x1, int y1, int x2, int y2)
        {
            int[] data = new int[_data.Length];
            Parallel.For(0, data.Length, n =>
            {
                int y = n / _width;
                int x = n % _width;
                data[n] = x < x1 || x > x2 || y < y1 || y > y2 ? -1000000000 : _data[n];
            });
            return new Int32Image(_width, _height, _intervalX, _intervalY, _depthKen, data);
        }
    }
}
