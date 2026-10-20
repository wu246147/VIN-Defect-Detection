using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Camera
{
    public interface ICam
    {
        string ParamName { get; set; }
        string[] GetParamNames();
        bool IsExistParamName(string name);
        void CopyParam(string source, string target);

        /// <summary>
        /// 错误信息回调
        /// </summary>
        event Action<string> ErrStr;
        /// <summary>
        /// 获取最后一次错误信息
        /// </summary>
        /// <returns></returns>
        string ErrMsg { get; }
        /// <summary>
        /// 标定数据
        /// </summary>
        byte[] Calibration { get; set; }
        /// <summary>
        /// 标定数据
        /// </summary>
        Calib Calib { get; set; }
        /// <summary>
        /// 相机采集完成标志
        /// </summary>
        int CamFinish { get; }
        /// <summary>
        /// 图像采集完成标志
        /// </summary>
        int ImageFinish { get; }
        /// <summary>
        /// 是否双头
        /// </summary>
        bool IsTwo { get; }
        /// <summary>
        /// 是否输出灰度图
        /// </summary>
        bool IsOutPutGray { get; }
        /// <summary>
        /// 图像宽度
        /// </summary>
        int ImageWidth { get; }
        /// <summary>
        /// 图像长（高）度
        /// </summary>
        int ImageHeight { get; }
        /// <summary>
        /// X向分辨率
        /// </summary>
        double XInterval { get; }
        /// <summary>
        /// Y向分辨率
        /// </summary>
        double YInterval { get; }
        /// <summary>
        /// 深度视野范围（mm）
        /// </summary>
        double DepthKen { get; }


        /// <summary>
        /// 显示设置窗口
        /// </summary>
        void ShowCamSetForm();
        /// <summary>
        /// 显示标定窗口
        /// </summary>
        void ShowCalibrationForm();
        /// <summary>
        /// 加载参数
        /// </summary>
        /// <returns></returns>
        bool Load();
        /// <summary>
        /// 保存参数
        /// </summary>
        /// <returns></returns>
        bool Save();
        /// <summary>
        /// 打开（连接）相机
        /// </summary>
        /// <returns></returns>
        bool Open();
        /// <summary>
        /// 关闭（断开）相机
        /// </summary>
        /// <returns></returns>
        bool Close();
        /// <summary>
        /// 初始化相机设置
        /// </summary>
        /// <returns></returns>
        bool InitSet();
        /// <summary>
        /// 开始采集
        /// </summary>
        /// <returns></returns>
        bool Start();
        /// <summary>
        /// 停止采集
        /// </summary>
        /// <returns></returns>
        bool Stop();
        /// <summary>
        /// 获取高度数据
        /// </summary>
        /// <param name="iAB">0：A相机，1：B相机</param>
        /// <returns></returns>
        int[] GetHeightImage(int iAB);
        /// <summary>
        /// 获取高度图片
        /// </summary>
        /// <param name="iAB">0：A相机，1：B相机</param>
        /// <returns></returns>
        HImage GetHeightHImage(int iAB);
        /// <summary>
        /// 获取高度合成图片
        /// </summary>
        /// <returns></returns>
        HImage GetMergeHeightHImage();
        /// <summary>
        /// 获取灰度数据
        /// </summary>
        /// <param name="iAB">0：A相机，1：B相机</param>
        /// <returns></returns>
        byte[] GetGrayImage(int iAB);
        /// <summary>
        /// 获取灰度图片
        /// </summary>
        /// <param name="iAB">0：A相机，1：B相机</param>
        /// <returns></returns>
        HImage GetGrayHImage(int iAB);

        /// <summary>
        /// 将高度数据转化为图片
        /// </summary>
        /// <param name="image32Data"></param>
        /// <returns></returns>
        HImage Int32ToHImage(int[] image32Data);

        /// <summary>
        /// 标定数据计算
        /// </summary>
        /// <param name="imageA">A相机标定块图像数据</param>
        /// <param name="imageB">B相机标定块图像数据</param>
        /// <param name="width">图像宽度</param>
        /// <param name="height">图像长（高）度</param>
        /// <param name="xInterval">X向分辨率</param>
        /// <param name="yInterval">Y向分辨率</param>
        /// <param name="Calibration">标定数据</param>
        /// <returns></returns>
        int PointAndPointCalibration(int[] imageA, int[] imageB, int width, int height, double xInterval, double yInterval, out byte[] Calibration);

        /// <summary>
        /// 高度数据合成
        /// </summary>
        /// <param name="imageA">A相机图像数据</param>
        /// <param name="imageB">B相机图像数据</param>
        /// <param name="width">图像宽度</param>
        /// <param name="height">图像长（高）度</param>
        /// <param name="xInterval">X向分辨率</param>
        /// <param name="yInterval">Y向分辨率</param>
        /// <param name="calibration">标定数据</param>
        /// <param name="image">合成的图像数据</param>
        /// <returns></returns>
        int PointAndPointMerge(int[] imageA, int[] imageB, int width, int height, double xInterval, double yInterval, byte[] calibration, out int[] image);

        /// <summary>
        /// 高度数据合成
        /// </summary>
        /// <param name="imagePtr1">A相机图像数据</param>
        /// <param name="imagePtr2">B相机图像数据</param>
        /// <param name="width">图像宽度</param>
        /// <param name="height">图像长（高）度</param>
        /// <param name="xInterval">X向分辨率</param>
        /// <param name="yInterval">Y向分辨率</param>
        /// <param name="calibration">标定数据</param>
        /// <param name="mergeDataPtr">合成的图像数据</param>
        /// <returns></returns>
        int PointAndPointMerge(IntPtr imagePtr1, IntPtr imagePtr2, int width, int height, double xInterval, double yInterval, byte[] calibration, IntPtr mergeDataPtr);

        int PointAndPointCalibration(int[] image1, int[] image2, int width, int height, double xInterval, double yInterval, double depthScale, out Calib calib);
        int PointAndPointMerge(int[] image1, int[] image2, int width, int height, double depthScale, Calib calib, out ushort[] mergeData);
        int PointAndPointMerge(int[] image1, int[] image2, int width, int height, double depthScale, Calib calib, out int[] mergeData);
        int PointAndPointMerge(int[] image1, int[] image2, int width, int height, double depthScale, Calib calib, out HImage mergeHImage);
    }
}
