using HalconDotNet;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using OpenCvSharp;
//using SixLabors.ImageSharp.ColorSpaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace VisionLin
{
    static public class Onnx
    {
        public static string ErrMsg => _ErrMsg;
        static string _ErrMsg = string.Empty;
        public static bool HImageToMat(HImage hImage, out Mat result)
        {
            int count = hImage.CountChannels();
            if (count == 1)
            {
                // Get pointer to image data
                IntPtr ptr = hImage.GetImagePointer1(out string type, out int width, out int height);
                // Create OpenCV Mat
                Mat mat;
                if (type == "byte")
                {
                    mat = Mat.FromPixelData(height, width, MatType.CV_8UC1, ptr);
                }
                else
                {
                    mat = Mat.FromPixelData(height, width, MatType.CV_16UC1, ptr);
                }
                
                
                // Clone the data since the pointer might become invalid
                result = mat.Clone();
                mat.Dispose();
            }
            else if (count == 3)
            {
                hImage.GetImagePointer3(out IntPtr ptrR, out IntPtr ptrG, out IntPtr ptrB, out string type, out int width, out int height);
                Mat matR = Mat.FromPixelData(height, width, MatType.CV_8UC1, ptrR);
                Mat matG = Mat.FromPixelData(height, width, MatType.CV_8UC1, ptrG);
                Mat matB = Mat.FromPixelData(height, width, MatType.CV_8UC1, ptrB);
                Mat[] multi = new Mat[] { matB, matG, matR };
                Mat mat = new Mat(width, height, MatType.CV_8UC3);
                Cv2.Merge(multi, mat);
                result = mat.Clone();
                matR.Dispose();
                matG.Dispose();
                matB.Dispose();
                mat.Dispose();
            }
            else
            {
                _ErrMsg = $"不支持输入{count}通道图像";
                result = null;
                return false;
            }
            return true;
        }

        public static bool ProcessImage(Mat inputImg,out Mat outputImg)
        {
            outputImg = new Mat();
            Mat processImg = new Mat();
            OpenCvSharp.Size sz1 = new OpenCvSharp.Size(8, 8);
            CLAHE clahe = Cv2.CreateCLAHE(36, sz1);
            clahe.Apply(inputImg, processImg);

            Cv2.Normalize(processImg, outputImg,0,255,NormTypes.MinMax,MatType.CV_8U);

            return true;

        }
    }
    static public class OcrOnnx
    {
        private const string DllName = "RaiVasAlgOCRDet.dll"; // Replace with the actual DLL 
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int initModel(string modelPath, bool useGPU);
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int setPara(double OCRThre);
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int runOCR(IntPtr img, out int len);

        /// \brief getOCRAndDepthResult 获取字符结果
        /// \param index 输入结果id
        /// \param locateOCRClassId 输出结果类型id
        /// \param locateOCRScore 输出结果分数
        /// \param locateOCRX 输出结果位置x，左上角（单位像素）
        /// \param locateOCRY 输出结果位置y，左上角（单位像素）
        /// \param locateOCRW 输出结果位置宽度（单位像素）
        /// \param locateOCRH 输出结果位置高度（单位像素）
        /// \param locateOCRRow 输出结果行id
        /// \param locateOCROrder 输出结果当前行中的第几个
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int getOCRResult(int index, out int locateOCRClassId, out float locateOCRScore, out float locateOCRX,
            out float locateOCRY, out float locateOCRW, out float locateOCRH, out int locateOCRRow, out int locateOCROrder);

        public static readonly Dictionary<int, string> ClassIDNames = new Dictionary<int, string>{{0, "0"},
                {1, "1"},
                {2, "2"},
                {3, "3"},
                {4, "4"},
                {5, "5"},
                {6, "6"},
                {7, "7"},
                {8, "8"},
                {9, "9"},
                {10, "A"},
                {11, "B"},
                {12, "C"},
                {13, "D"},
                {14, "E"},
                {15, "F"},
                {16, "G"},
                {17, "H"},
                {18, "I"},
                {19, "J"},
                {20, "K"},
                {21, "L"},
                {22, "M"},
                {23, "N"},
                {24, "O"},
                {25, "P"},
                {26, "Q"},
                {27, "R"},
                {28, "S"},
                {29, "T"},
                {30, "U"},
                {31, "V"},
                {32, "W"},
                {33, "X"},
                {34, "Y"},
                {35, "Z"},
                {36, "*"},
            };

        public static string ErrMsg => _ErrMsg;
        static string _ErrMsg = string.Empty;

        static bool isInit = false;
        public static bool Init()
        {
            if (!isInit)
            {
                int re = InitClass("Data\\ocr_class.json");
                if (re != 0)
                {
                    _ErrMsg = $"InitClass函数运行报错，返回码{re}";
                    return false;
                }
                re = initModel("Data\\best_ocr.onnx", false);
                if (re != 0)
                {
                    _ErrMsg = $"initModel函数运行报错，返回码{re}";
                    return false;
                }
                //re = setPara(0.5);//OCR阈值，默认0.25
                //if (re != 0)
                //{
                //    _ErrMsg = $"setPara函数运行报错，返回码{re}";
                //    return false;
                //}
                isInit = true;
                return true;
            }
            return true;
        }
        public static int InitClass(string fileClass)
        {
            if (File.Exists(fileClass))
            {
                // 反序列化 JSON 数据
                string json = File.ReadAllText(fileClass);
                dynamic data = JsonConvert.DeserializeObject(json);
                //遍历所有key和value
                ClassIDNames.Clear();
                foreach (JProperty property in data.Properties())
                {
                    ClassIDNames.Add(Convert.ToInt32(property.Name), property.Value.ToString());
                }

            }
            else
            {

                return -1;
            }
            return 0;
        }
        public static bool RunOCR(HImage hImage, out int len)
        {
            if (Init())
            {
                if (Onnx.HImageToMat(hImage, out Mat mat))
                {
                    //要处理一下图片
                    Onnx.ProcessImage(mat, out Mat gray_clahe);

                    //Cv2.ImShow("mat", mat);
                    //Cv2.WaitKey(0);
                    int re = runOCR(gray_clahe.CvPtr, out len);
                    if (re != 0)
                    {
                        _ErrMsg = $"runOCR函数运行报错，返回码{re}";
                        return false;
                    }
                    return true;
                }
                else
                {
                    _ErrMsg = Onnx.ErrMsg;
                }
            }
            len = 0;
            return false;
        }

        public static void GetOCRResults(int len, out string[] locateOCRClassIdName, out float[] locateOCRScore, out float[] locateOCRX,
            out float[] locateOCRY, out float[] locateOCRW, out float[] locateOCRH, out int[] locateOCRRow, out int[] locateOCROrder)
        {
            locateOCRClassIdName = new string[len];
            locateOCRScore = new float[len];
            locateOCRX = new float[len];
            locateOCRY = new float[len];
            locateOCRW = new float[len];
            locateOCRH = new float[len];
            locateOCRRow = new int[len];
            locateOCROrder = new int[len];
            for (int i = 0; i < len; i++)
            {
                getOCRResult(i, out int locateOCRClassId, out locateOCRScore[i], out locateOCRX[i], out locateOCRY[i], out locateOCRW[i], out locateOCRH[i], out locateOCRRow[i], out locateOCROrder[i]);
                locateOCRClassIdName[i] = ClassIDNames[locateOCRClassId];
            }
        }

        public static bool RunOCRInHRegion(HImage hImage, HRegion[] rectangles, out string[] OCRIdName, out double[] OCRScore, out HRegion[] hCharRegion)
        {
            OCRIdName = new string[rectangles.Length];
            OCRScore = new double[rectangles.Length];
            hCharRegion = new HRegion[rectangles.Length];
            if (RunOCR(hImage, out int len))
            {
                GetOCRResults(len, out string[] locateOCRClassIdName, out float[] locateOCRScore, out float[] locateOCRX, out float[] locateOCRY, out float[] locateOCRW, out float[] locateOCRH, out int[] locateOCRRow, out int[] locateOCROrder);
                for (int i = 0; i < rectangles.Length; i++)
                {
                    rectangles[i].SmallestRectangle1(out int row1, out int column1, out int row2, out int column2);
                    for (int j = 0; j < len; j++)
                    {
                        float cx = locateOCRX[j] + locateOCRW[j] / 2;
                        float cy = locateOCRY[j] + locateOCRH[j] / 2;
                        if (column1 < cx && cx < column2 && row1 < cy && cy < row2)
                        {
                            OCRIdName[i] = locateOCRClassIdName[j];
                            OCRScore[i] = locateOCRScore[j];
                            hCharRegion[i] = new HRegion((double)locateOCRY[j], locateOCRX[j], locateOCRY[j] + locateOCRH[j], locateOCRX[j] + locateOCRW[j]);
                            break;
                        }
                    }
                }
                return true;
            }
            return false;
        }
    }
  
}
