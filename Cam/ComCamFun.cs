using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Camera
{
    public static class ComCamFun
    {
        private static double 最小线 = 0.0;

        private static double 中小线 = 1.0 / 3.0;

        private static double 中间线 = 0.5;

        private static double 中大线 = 2.0 / 3.0;

        private static double 最大线 = 1.0;

        private static double 小小间距 = 中小线 - 最小线;

        private static double 小间间距 = 中间线 - 中小线;

        private static double 大间间距 = 中大线 - 中间线;

        private static double 大大间距 = 最大线 - 中大线;

        private static string errorInfo = string.Empty;


        //public static void changeErrorInfo()
        //{
        //    errorInfo = "123";
        //}

        public static HImage ByteToHImage(byte[] imageData, int width, int height)
        {
            if (imageData == null)
            {
                return null;
            }
            using (PinnedObject pinnedObject = new PinnedObject(imageData))
            {
                return new HImage("byte", width, height, pinnedObject.Pointer);
            }
        }

        public static HImage Int32ToHImage(int[] image32Data, int width, int height, double depthScale)
        {
            return UInt16ToHImage(Int32ToUInt16(image32Data, depthScale), width, height);
        }

        public static int[] HImageToInt32(HImage hImage, double depthScale, out int width, out int height)
        {
            return UInt16ToInt32(HImageToUInt16(hImage, out width, out height), depthScale);
        }

        public static HImage UInt16ToHImage(ushort[] image16Data, int width, int height)
        {
            if (image16Data == null)
            {
                return null;
            }
            using (PinnedObject pinnedObject = new PinnedObject(image16Data))
            {
                return new HImage("uint2", width, height, pinnedObject.Pointer);
            }
        }

        public static ushort[] HImageToUInt16(HImage hImage, out int width, out int height)
        {
            if (hImage == null)
            {
                width = 0;
                height = 0;
                return null;
            }
            IntPtr imagePointer = hImage.GetImagePointer1(out string type, out width, out height);
            if (type != "uint2")
            {
                throw new Exception("输入图片格式不正确！");
            }
            short[] array = new short[width * height];
            Marshal.Copy(imagePointer, array, 0, array.Length);
            ushort[] array2 = new ushort[width * height];
            Buffer.BlockCopy(array, 0, array2, 0, width * height * 2);
            return array2;
        }
        public static byte[] HImageToByte(HImage hImage, out int width, out int height)
        {
            if (hImage == null)
            {
                width = 0;
                height = 0;
                return null;
            }
            IntPtr imagePointer = hImage.GetImagePointer1(out string type, out width, out height);
            if (type != "byte")
            {
                throw new Exception("输入图片格式不正确！");
            }
            byte[] array = new byte[width * height];
            Marshal.Copy(imagePointer, array, 0, array.Length);
            return array;
        }

        public static ushort[] Int32ToUInt16(int[] image32Data, double depthScale)
        {
            if (image32Data == null)
            {
                return null;
            }
            ushort[] image = new ushort[image32Data.Length];
            Parallel.For(0, image32Data.Length, delegate (int i)
            {
                int num = (int)(image32Data[i] / 100000.0 / depthScale);
                if (num < short.MinValue + 1 || num > short.MaxValue)
                {
                    image[i] = 0;
                }
                else
                {
                    image[i] = (ushort)(num - short.MinValue);
                }
            });
            return image;
        }

        public static int[] UInt16ToInt32(ushort[] image16Data, double depthScale)
        {
            if (image16Data == null)
            {
                return null;
            }
            int[] image = new int[image16Data.Length];
            Parallel.For(0, image16Data.Length, delegate (int i)
            {
                if (image16Data[i] == 0)
                {
                    image[i] = -1000000000;
                }
                else
                {
                    image[i] = (int)((image16Data[i] + short.MinValue) * depthScale * 100000.0);
                }
            });
            return image;
        }

        public static int[] 左右镜像(int[] image2, int width, int height)
        {
            int[] imageB = new int[width * height];
            Parallel.For(0, height, delegate (int i)
            {
                for (int j = 0; j < width / 2; j++)
                {
                    imageB[width * i + j] = image2[width * (i + 1) - 1 - j];
                    imageB[width * (i + 1) - 1 - j] = image2[width * i + j];
                }
            });
            return imageB;
        }

        public static void GetRGB(double c, out byte r, out byte g, out byte b)
        {
            if (c < 最小线)
            {
                b = 0;
                g = 0;
                r = 0;
            }
            else if (c < 中小线)
            {
                b = byte.MaxValue;
                g = (byte)(c / 小小间距 * 255.0);
                r = 0;
            }
            else if (c < 中间线)
            {
                b = (byte)((中间线 - c) / 小间间距 * 255.0);
                g = byte.MaxValue;
                r = 0;
            }
            else if (c < 中大线)
            {
                b = 0;
                g = byte.MaxValue;
                r = (byte)((c - 中间线) / 大间间距 * 255.0);
            }
            else if (c <= 最大线)
            {
                b = 0;
                g = (byte)((最大线 - c) / 大大间距 * 255.0);
                r = byte.MaxValue;
            }
            else
            {
                b = 0;
                g = 0;
                r = 0;
            }
        }

        public static Bitmap GetColorBitmapHorizontal(int width, int height)
        {
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bitmap.PixelFormat);
            double 间距 = width;
            byte[] array = new byte[bitmapData.Stride];
            for (int i = 0; i < width; i++)
            {
                GetRGB(i / 间距, out array[i * 3 + 2], out array[i * 3 + 1], out array[i * 3]);
            }
            for (int j = 0; j < height; j++)
            {
                Marshal.Copy(array, 0, bitmapData.Scan0 + bitmapData.Stride * j, array.Length);
            }
            bitmap.UnlockBits(bitmapData);
            return bitmap;
        }

        public static Bitmap GetColorBitmapVertical(int width, int height)
        {
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bitmap.PixelFormat);
            double 间距 = height;
            for (int i = 0; i < bitmap.Height; i++)
            {
                byte[] array = new byte[bitmapData.Stride];
                GetRGB(1.0 - i / 间距, out byte r, out byte g, out byte b);
                for (int j = 0; j < bitmap.Width; j++)
                {
                    array[j * 3] = b;
                    array[j * 3 + 1] = g;
                    array[j * 3 + 2] = r;
                }
                Marshal.Copy(array, 0, bitmapData.Scan0 + bitmapData.Stride * i, array.Length);
            }
            bitmap.UnlockBits(bitmapData);
            return bitmap;
        }

        public static Bitmap GetGrayBitmapHorizontal(int width, int height)
        {
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bitmap.PixelFormat);
            double 间距 = width;
            byte[] array = new byte[bitmapData.Stride];
            for (int i = 0; i < width; i++)
            {
                array[i * 3 + 2] = (array[i * 3 + 1] = (array[i * 3] = (byte)(i / 间距 * 255.0)));
            }
            for (int j = 0; j < height; j++)
            {
                Marshal.Copy(array, 0, bitmapData.Scan0 + bitmapData.Stride * j, array.Length);
            }
            bitmap.UnlockBits(bitmapData);
            return bitmap;
        }

        public static Bitmap GetGrayBitmapVertical(int width, int height)
        {
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bitmap.PixelFormat);
            double 间距 = height;
            for (int i = 0; i < bitmap.Height; i++)
            {
                byte[] array = new byte[bitmapData.Stride];
                byte b = (byte)(1.0 - i / 间距 * 255.0);
                for (int j = 0; j < bitmap.Width; j++)
                {
                    array[j * 3] = b;
                    array[j * 3 + 1] = b;
                    array[j * 3 + 2] = b;
                }
                Marshal.Copy(array, 0, bitmapData.Scan0 + bitmapData.Stride * i, array.Length);
            }
            bitmap.UnlockBits(bitmapData);
            return bitmap;
        }

        public static HImage Int32ToColorHImage(int[] image32Data, int width, int height, double depthScale)
        {
            if (image32Data == null)
            {
                return null;
            }
            ushort[] imageData = Int32ToUInt16(image32Data, depthScale);
            return UInt16ToColorHImage(imageData, width, height, 0);
        }

        public static HImage Int32ToColorHImageAutoScale(int[] image32Data, int width, int height, double depthScale, out double max, out double min)
        {
            max = 0.0;
            min = 0.0;
            if (image32Data == null)
            {
                return null;
            }
            ushort[] array = Int32ToUInt16(image32Data, depthScale);
            ushort _max = array.Max();
            List<ushort> list = array.ToList();
            list.RemoveAll((ushort n) => n == 0);
            if (list.Count > 0)
            {
                ushort _min = list.Min();
                max = (_max + short.MinValue) * depthScale;
                min = (_min + short.MinValue) * depthScale;
                return UInt16ToColorHImage(array, width, height, _min, _max);
            }
            return null;
        }

        public static HImage Int32ToGrayHImageAutoScale(int[] image32Data, int width, int height, double depthScale, out double max, out double min)
        {
            max = 0.0;
            min = 0.0;
            if (image32Data == null)
            {
                return null;
            }
            ushort[] array = Int32ToUInt16(image32Data, depthScale);
            ushort _max = array.Max();
            List<ushort> list = array.ToList();
            list.RemoveAll((ushort n) => n == 0);
            if (list.Count > 0)
            {
                ushort _min = list.Min();
                max = (_max + short.MinValue) * depthScale;
                min = (_min + short.MinValue) * depthScale;
                double mult = 65535.0 / (_max - _min);
                double add = (0.0 - mult) * _min;
                using (PinnedObject pinnedObject = new PinnedObject(array))
                {
                    HImage val = new HImage("uint2", width, height, pinnedObject.Pointer);
                    HImage result = val.ScaleImage(mult, add);
                    val.Dispose();
                    return result;
                }
            }
            return null;
        }

        public static HImage UInt16ToColorHImage(ushort[] imageData, int width, int height, ushort showMin = 0, ushort showMax = ushort.MaxValue)
        {
            if (imageData == null)
            {
                return null;
            }
            byte[] rs = new byte[imageData.Length];
            byte[] gs = new byte[imageData.Length];
            byte[] bs = new byte[imageData.Length];
            double 间距 = showMax - showMin;
            Parallel.For(0, imageData.Length, delegate (int i)
            {
                GetRGB((imageData[i] - showMin) / 间距, out rs[i], out gs[i], out bs[i]);
            });
            HImage val = new HImage();
            using (PinnedObject pinnedObject = new PinnedObject(rs))
            {
                using (PinnedObject pinnedObject2 = new PinnedObject(gs))
                {
                    using (PinnedObject pinnedObject3 = new PinnedObject(bs))
                    {
                        val.GenImage3("byte", width, height, pinnedObject.Pointer, pinnedObject2.Pointer, pinnedObject3.Pointer);
                    }
                }
            }
            return val;
        }
        public static HImage GrayHImageToColorHImage(HImage hImage)
        {
            if (hImage == null)
            {
                return null;
            }
            if (hImage.CountChannels() != 1)
            {
                return hImage.Clone();
            }
            IntPtr imagePointer = hImage.GetImagePointer1(out string type, out int width, out int height);
            byte[] rs = new byte[width * height];
            byte[] gs = new byte[width * height];
            byte[] bs = new byte[width * height];
            if (type == "uint2")
            {
                short[] array = new short[width * height];
                Marshal.Copy(imagePointer, array, 0, array.Length);
                ushort[] imageData = new ushort[width * height];
                Buffer.BlockCopy(array, 0, imageData, 0, width * height * 2);
                ushort showMax = imageData.Max();
                List<ushort> list = imageData.ToList();
                list.RemoveAll((ushort n) => n == 0);
                ushort showMin = list.Count > 0 ? list.Min() : (ushort)0;

                double 间距 = showMax - showMin;
                Parallel.For(0, imageData.Length, delegate (int i)
                {
                    GetRGB((imageData[i] - showMin) / 间距, out rs[i], out gs[i], out bs[i]);
                });
            }
            else if (type == "byte")
            {
                byte[] imageData = new byte[width * height];
                Marshal.Copy(imagePointer, imageData, 0, imageData.Length);
                byte showMax = imageData.Max();
                List<byte> list = imageData.ToList();
                list.RemoveAll((byte n) => n == 0);
                byte showMin = list.Count > 0 ? list.Min() : (byte)0;

                double 间距 = showMax - showMin;
                Parallel.For(0, imageData.Length, delegate (int i)
                {
                    GetRGB((imageData[i] - showMin) / 间距, out rs[i], out gs[i], out bs[i]);
                });
            }
            else
            {
                return hImage.Clone();
            }
            HImage val = new HImage();
            using (PinnedObject pinnedObject = new PinnedObject(rs))
            {
                using (PinnedObject pinnedObject2 = new PinnedObject(gs))
                {
                    using (PinnedObject pinnedObject3 = new PinnedObject(bs))
                    {
                        val.GenImage3("byte", width, height, pinnedObject.Pointer, pinnedObject2.Pointer, pinnedObject3.Pointer);
                    }
                }
            }
            return val;
        }

        public static int PointAndPointCalibration(int[] image1, int[] image2, int width, int height, double xInterval, double yInterval, out byte[] Calibration)
        {
            int[] imageB = 左右镜像(image2, width, height);
            using (PinnedObject pinnedObject = new PinnedObject(image1))
            {
                using (PinnedObject pinnedObject2 = new PinnedObject(imageB))
                {
                    byte[] target2 = new byte[1024];
                    using (PinnedObject pinnedObject3 = new PinnedObject(target2))
                    {
                        uint pLen;
                        int result = pointAndPointCalibration(pinnedObject.Pointer, pinnedObject2.Pointer, width, height, xInterval, yInterval, pinnedObject3.Pointer, out pLen);
                        Calibration = new byte[pLen + 2];
                        Calibration[0] = (byte)width;
                        Calibration[1] = (byte)(width >> 8);
                        Marshal.Copy(pinnedObject3.Pointer, Calibration, 2, (int)pLen);
                        return result;
                    }
                }
            }
        }

        public static int PointAndPointMerge(int[] image1, int[] image2, int width, int height, double xInterval, double yInterval, byte[] Calibration, out int[] mergeData)
        {
            mergeData = new int[width * height];
            if (image1 == null || image2 == null)
            {
                return -5;
            }
            if (Calibration == null)
            {
                return -6;
            }
            if (width < 1 || height < 1)
            {
                return -2;
            }
            if (Calibration[0] != (byte)width || Calibration[1] != (byte)(width >> 8))
            {
                return -3;
            }
            int num = 0;
            for (int k = 0; k < image1.Length; k++)
            {
                if (image1[k] > -1000000000)
                {
                    num++;
                    if (num > 100000)
                    {
                        break;
                    }
                }
            }
            if (num <= 100000)
            {
                return -4;
            }
            int[] target = 左右镜像(image2, width, height);
            using (PinnedObject pinnedObject = new PinnedObject(image1))
            {
                using (PinnedObject pinnedObject2 = new PinnedObject(target))
                {
                    using (PinnedObject pinnedObject3 = new PinnedObject(Calibration))
                    {
                        int[] mergeDatatemp = new int[width * height];
                        Parallel.For(0, width, delegate (int j)
                        {
                            mergeDatatemp[j] = -1000000000;
                        });
                        Parallel.For(0, height, delegate (int i)
                        {
                            Buffer.BlockCopy(mergeDatatemp, 0, mergeDatatemp, width * 4 * i, width * 4);
                        });
                        using (PinnedObject pinnedObject4 = new PinnedObject(mergeDatatemp))
                        {
                            int result = pointAndPointMerge(pinnedObject.Pointer, pinnedObject2.Pointer, width, height, xInterval, yInterval, pinnedObject3.Pointer + 2, (uint)(Calibration.Length - 2), pinnedObject4.Pointer);
                            mergeData = mergeDatatemp;
                            return result;
                        }
                    }
                }
            }
        }

        public static int PointAndPointMerge(IntPtr imagePtr1, IntPtr imagePtr2, int width, int height, double xInterval, double yInterval, byte[] Calibration, IntPtr mergeDataPtr)
        {
            if (Calibration == null)
            {
                return -6;
            }
            if (width < 1 || height < 1)
            {
                return -2;
            }
            if (Calibration[0] != (byte)width || Calibration[1] != (byte)(width >> 8))
            {
                return -3;
            }
            int[] array = new int[width * height];
            Marshal.Copy(imagePtr1, array, 0, array.Length);
            int num = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > -1000000000)
                {
                    num++;
                    if (num > 100000)
                    {
                        break;
                    }
                }
            }
            if (num <= 100000)
            {
                return -4;
            }
            int[] array2 = new int[width * height];
            Marshal.Copy(imagePtr2, array2, 0, width * height);
            int[] target = 左右镜像(array2, width, height);
            using (PinnedObject pinnedObject = new PinnedObject(target))
            {
                using (PinnedObject pinnedObject2 = new PinnedObject(Calibration))
                {
                    IntPtr pointer = pinnedObject.Pointer;
                    IntPtr pointer2 = pinnedObject2.Pointer;
                    try
                    {
                        IntPtr pointer22 = pointer2 + 2;
                        uint length = (uint)Calibration.Length;

                        return pointAndPointMerge(imagePtr1, pointer, width, height, xInterval, yInterval, pointer22, length, mergeDataPtr);
                    }
                    catch (Exception e)
                    {

                        errorInfo = e.Message; 
                        //Console.WriteLine(e.Message);   
                        //throw e;
                        return -255;
                    }
                }
            }
        }

        public static string GetMergeErr(int rc)
        {
            switch (rc)
            {
                case -2:
                    return "图片尺寸小于1";
                case -3:
                    return "标定宽度与图片宽度不一致";
                case -4:
                    return "图片有效数据不足100000，几乎空白";
                case -5:
                    return "图像数据为null";
                case -6:
                    return "标定数据为null";
                case -255:
                    return errorInfo;
                default:
                    return rc.ToString();
            }
        }

        [DllImport("HsydLib.dll")]
        internal static extern int pointAndPointCalibration(IntPtr points1, IntPtr points2, int width, int height, double xInterval, double yInterval, IntPtr paramCalib, out uint pLen);

        [DllImport("HsydLib.dll")]
        internal static extern int pointAndPointMerge(IntPtr points1, IntPtr points2, int width, int height, double xInterval, double yInterval, IntPtr paramCalib, uint pLen, IntPtr mergeData);

        public static int PointAndPointCalibration(int[] image1, int[] image2, int width, int height, double xInterval, double yInterval, double depthScale, out Calib calib)
        {
            int result = -1;
            calib = new Calib();
            int[] image32Data = 左右镜像(image2, width, height);
            HImage hImageB = Int32ToHImage(image32Data, width, height, depthScale);
            if (GetCircle4XYZ(image1, width, height, 2.5, xInterval, yInterval, depthScale, out double[] rs, out double[] cs, out double[] gs)
                && GetCircle4XYZ(hImageB, width, height, 2.5, xInterval, yInterval, out double[] rs2, out double[] cs2, out double[] gs2))
            {
                calib.hHomMat2D = new HHomMat2D();
                calib.hHomMat2D.HomVectorToProjHomMat2d(new HTuple(rs2), new HTuple(cs2), new HTuple(1, 1, 1, 1), new HTuple(rs), new HTuple(cs), new HTuple(1, 1, 1, 1), "normalized_dlt");
                HImage hImageTransB = calib.hHomMat2D.ProjectiveTransImage(hImageB, "nearest_neighbor", "false", "false");
                if (GetCircle4XYZ(hImageTransB, width, height, 2.5, xInterval, yInterval, out double[] rs3, out double[] cs3, out double[] gs3)
                    && 高度关系式系数排除kr(rs, cs, gs, gs3, out calib.kr, out calib.kc, out calib.b, out calib.avgZErr, out calib.maxZErr))
                {
                    List<double> list = new List<double>();
                    for (int i = 0; i < gs2.Length; i++)
                    {
                        list.Add(Math.Sqrt(Math.Pow(rs3[i] - rs[i], 2.0) + Math.Pow(cs3[i] - cs[i], 2.0)));
                    }
                    calib.avgXYErr = list.Average();
                    calib.maxXYErr = list.Max();
                    result = 0;
                }
                if (hImageTransB != null)
                {
                    hImageTransB.Dispose();
                }
            }
            if (hImageB != null)
            {
                hImageB.Dispose();
            }
            return result;
        }

        public static int PointAndPointMerge(int[] image1, int[] image2, int width, int height, double depthScale, Calib calib, out ushort[] mergeData)
        {
            mergeData = null;
            if (width < 1 || height < 1)
            {
                return -2;
            }
            ushort[] imageA = Int32ToUInt16(image1, depthScale);
            ushort[] image16Data = Int32ToUInt16(左右镜像(image2, width, height), depthScale);
            HImage hImageB = UInt16ToHImage(image16Data, width, height);
            HImage hImage = calib.hHomMat2D.ProjectiveTransImage(hImageB, "nearest_neighbor", "false", "false");
            hImageB?.Dispose();
            ushort[] imageBTrans = HImageToUInt16(hImage, out _, out _);
            hImage?.Dispose();
            ushort[] imageAB = new ushort[width * height];
            Parallel.For(0, imageAB.Length, delegate (int i)
            {
                ushort a = imageA[i];
                double b2a = (imageBTrans[i] == 0) ? 0.0 : GetgAByB(calib.kr, calib.kc, calib.b, i / width, i % width, imageBTrans[i]);
                if (b2a < 0.0 || b2a > 65535.0)
                {
                    b2a = 0.0;
                }
                if (a == 0)
                {
                    if (b2a != 0.0)
                    {
                        imageAB[i] = (ushort)b2a;
                    }
                    else
                    {
                        imageAB[i] = 0;
                    }
                }
                else if (b2a != 0.0)
                {
                    double 差值 = b2a - a;
                    if (差值 < -250.0)
                    {
                        imageAB[i] = (ushort)b2a;
                    }
                    else if (差值 < 250.0)
                    {
                        imageAB[i] = (ushort)((b2a + a) / 2.0);
                    }
                    else
                    {
                        imageAB[i] = a;
                    }
                }
                else
                {
                    imageAB[i] = a;
                }
            });
            //mergeData = imageAB;
            mergeData = 无效数据按行补间(imageAB, width, height, calib.nullFillCount);
            return 0;
        }
        public static ushort[] 无效数据按行补间(ushort[] image, int width, int height, int 补间点数)
        {
            ushort[] imageNew = (ushort[])image.Clone();
            Parallel.For(0, height, delegate (int h)
            {
                int indexS = -1, indexE = -1;
                for (int w = 0; w < width; w++)
                {
                    if (image[width * h + w] == 0)
                    {
                        if (indexS == -1)
                        {
                            indexS = width * h + w;
                        }
                    }
                    else
                    {
                        if (indexS != -1)
                        {
                            indexE = width * h + w;
                            if (indexS - 1 >= 0)
                            {
                                if (indexE - indexS <= 补间点数)
                                {
                                    double k = (image[indexE] - image[indexS - 1]) / (double)(indexE - indexS + 1);
                                    for (int i = indexS; i < indexE; i++)
                                    {
                                        imageNew[i] = (ushort)(k * (i - indexS + 1) + image[indexS - 1]);
                                    }
                                }
                            }
                            indexS = -1; indexE = -1;
                        }
                    }
                }
            });
            return imageNew;
        }
        public static int PointAndPointMerge(int[] image1, int[] image2, int width, int height, double depthScale, Calib calib, out int[] mergeData)
        {
            int result = PointAndPointMerge(image1, image2, width, height, depthScale, calib, out ushort[] mergeData16);
            mergeData = UInt16ToInt32(mergeData16, depthScale);
            return result;
        }

        public static int PointAndPointMerge(int[] image1, int[] image2, int width, int height, double depthScale, Calib calib, out HImage mergeHImage)
        {
            int result = PointAndPointMerge(image1, image2, width, height, depthScale, calib, out ushort[] mergeData);
            mergeHImage = UInt16ToHImage(mergeData, width, height);
            return result;
        }

        private static bool GetCircle4XYZ(int[] image32Data, int width, int height, double rCircle, double xInterval, double yInterval, double depthScale, out double[] rs, out double[] cs, out double[] gs)
        {
            HImage hImage = Int32ToHImage(image32Data, width, height, depthScale);
            bool circle4XYZ = GetCircle4XYZ(hImage, width, height, rCircle, xInterval, yInterval, out rs, out cs, out gs);
            if (hImage != null)
            {
                hImage.Dispose();
            }
            return circle4XYZ;
        }

        private static bool GetCircle4XYZ(HImage hImage, int width, int height, double rCircle, double xInterval, double yInterval, out double[] rs, out double[] cs, out double[] gs)
        {
            rs = null;
            cs = null;
            gs = null;
            if (hImage == null)
            {
                return false;
            }
            HRegion hRegion = hImage.Threshold(1.0, 65535.0);
            double r = rCircle / ((xInterval + yInterval) / 2.0);
            double area = Math.PI * r * r;
            HRegion hRegionFill = hRegion.FillUpShape("area", area * 0.7, area * 1.3);
            HRegion hRegionDiff = hRegionFill.Difference(hRegion);
            hRegion?.Dispose();
            hRegionFill?.Dispose();
            HRegion hRegionDiffCon = hRegionDiff.Connection();
            hRegionDiff?.Dispose();
            if (hRegionDiffCon.CountObj() < 4)
            {
                return false;
            }
            hRegionDiffCon.AreaCenter(out HTuple rows, out HTuple colunms);
            hRegionDiffCon?.Dispose();
            int num3 = -1;
            int num4 = -1;
            int num5 = -1;
            int num6 = -1;
            double num7 = double.MaxValue;
            double num8 = double.MaxValue;
            double num9 = double.MaxValue;
            double num10 = double.MaxValue;
            for (int i = 0; i < rows.Length; i++)
            {
                double num11 = Math.Pow(rows[i] - 0, 2.0) + Math.Pow((colunms[i] - 0), 2.0);
                if (num11 < num7)
                {
                    num3 = i;
                    num7 = num11;
                }
                double num12 = Math.Pow(rows[i] - 0, 2.0) + Math.Pow((colunms[i] - width), 2.0);
                if (num12 < num8)
                {
                    num4 = i;
                    num8 = num12;
                }
                double num13 = Math.Pow((rows[i] - height), 2.0) + Math.Pow((colunms[i] - 0), 2.0);
                if (num13 < num9)
                {
                    num5 = i;
                    num9 = num13;
                }
                double num14 = Math.Pow((rows[i] - height), 2.0) + Math.Pow((colunms[i] - width), 2.0);
                if (num14 < num10)
                {
                    num6 = i;
                    num10 = num14;
                }
            }
            if (num3 == num4 || num3 == num5 || num3 == num6 || num4 == num5 || num4 == num6 || num5 == num6)
            {
                return false;
            }
            rs = new double[4]
            {
                rows[num3],
                rows[num4],
                rows[num5],
                rows[num6]
            };
            cs = new double[4]
            {
                colunms[num3],
                colunms[num4],
                colunms[num5],
                colunms[num6]
            };
            gs = new double[rs.Length];
            for (int j = 0; j < rs.Length; j++)
            {
                HRegion inCircle = new HRegion(rs[j], cs[j], r * 1.2);
                HRegion outCircle = new HRegion(rs[j], cs[j], r * 1.3);
                HRegion diffCircle = outCircle.Difference(inCircle);
                inCircle?.Dispose();
                outCircle?.Dispose();
                gs[j] = diffCircle.Intensity(hImage, out double deviation);
                diffCircle?.Dispose();
            }
            return true;
        }

        private static bool 高度关系式系数(double[] rs, double[] cs, double[] gsA, double[] gsB, out double kr, out double kc, out double b)
        {
            kc = 0.0;
            kr = 0.0;
            b = 0.0;
            try
            {
                double num = cs[0];
                double num2 = cs[1];
                double num3 = cs[2];
                double num4 = rs[0];
                double num5 = rs[1];
                double num6 = rs[2];
                double num7 = gsA[0];
                double num8 = gsA[1];
                double num9 = gsA[2];
                double num10 = gsB[0];
                double num11 = gsB[1];
                double num12 = gsB[2];
                kr = ((num3 - num) * (num8 - num7 - num11 + num10) - (num2 - num) * (num9 - num7 - num12 + num10)) / ((num3 - num) * (num5 - num4) - (num2 - num) * (num6 - num4));
                kc = ((num6 - num4) * (num8 - num7 - num11 + num10) - (num5 - num4) * (num9 - num7 - num12 + num10)) / ((num6 - num4) * (num2 - num) - (num5 - num4) * (num3 - num));
                b = num7 - num10 - num * kc - num4 * kr;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool 高度关系式系数排除kr(double[] rs, double[] cs, double[] gsA, double[] gsB, out double kr, out double kc, out double b, out double averageErr, out double maxErr)
        {
            kc = 0.0;
            kr = 0.0;
            b = 0.0;
            averageErr = 0.0;
            maxErr = 0.0;
            try
            {
                double num = cs[0];
                double num2 = cs[1];
                double num3 = cs[2];
                double num4 = cs[3];
                double num5 = rs[0];
                double num6 = rs[1];
                double num7 = rs[2];
                double num8 = rs[3];
                double num9 = gsA[0];
                double num10 = gsA[1];
                double num11 = gsA[2];
                double num12 = gsA[3];
                double num13 = gsB[0];
                double num14 = gsB[1];
                double num15 = gsB[2];
                double num16 = gsB[3];
                double num17 = (num10 - num9 - num14 + num13) / (num2 - num);
                double num18 = num9 - num13 - num * num17;
                double num19 = num15 + num18 + num3 * num17;
                double num20 = num16 + num18 + num4 * num17;
                double num21 = (num11 + num19) / 2.0;
                double num22 = (num12 + num20) / 2.0;
                kc = (num22 - num21 - num16 + num15) / (num4 - num3);
                b = num21 - num15 - num3 * kc;
                List<double> list = new List<double>();
                for (int i = 0; i < gsB.Length; i++)
                {
                    list.Add(Math.Abs(gsB[i] + b + cs[i] * kc - gsA[i]));
                }
                averageErr = list.Average();
                maxErr = list.Max();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static double GetgAByB(double kr, double kc, double b, double row, double column, double grayB)
        {
            return grayB + b + column * kc + row * kr;
        }

        [DllImport("SR3dexe.dll")]
        internal static extern void SR_3D_EXE_Show(IntPtr _BatchData, double x_true_step, double y_true_step, int x_Point_num, int y_batchPoint_num, double z_scale, double Ho, double Lo);
    }

    [Serializable]
    public class Calib
    {
        public Calib Clone() { return (Calib)this.MemberwiseClone(); }

        public bool Enable = false;

        public HHomMat2D hHomMat2D;

        public double kr;

        public double kc;

        public double b;

        public double avgXYErr;

        public double maxXYErr;

        public double avgZErr;

        public double maxZErr;

        public int nullFillCount;
    }
}
