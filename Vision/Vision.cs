using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Camera;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using HalconDotNet;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.Drawing;
using System.Xml.Linq;
using System.Windows.Input;

namespace VisionLin
{
    public class Vision
    {
        public ICam cam;
        public CarNameIdSet car = new CarNameIdSet();
        public Dictionary<string, Setting> sets = new Dictionary<string, Setting>();
        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;
        public void ShowVisionSetForm()
        {
            new FormVisionSet(this).ShowDialog();
        }
        public void ShowCarSetForm()
        {
            car.ShowCarSetForm(cam.GetParamNames());
        }

        public bool Load()
        {
            _errMsg = string.Empty;
            bool result = true;
            if (!cam.Load())
            {
                result = false;
                _errMsg += "\r\n" + cam.ErrMsg;
            }
            if (!car.Load())
            {
                result = false;
                _errMsg += "\r\n" + car.ErrMsg;
            }
            else
            {
                sets.Clear();
                foreach (var item in car.Cars.Values)
                {
                    Setting set = new Setting(item.Name);
                    if (!set.Load())
                    {
                        result = false;
                        _errMsg += "\r\n" + set.ErrMsg;
                    }
                    sets.Add(item.Name, set);
                }
            }
            return result;
        }
        public string[] LoadCarName()
        {
            return car.LoadName();
        }
        //public bool Save()
        //{
        //    bool result = true;
        //    try
        //    {


        //    }
        //    catch (Exception) { result = false; }
        //    return result;
        //}

        #region 处理方法
        public string ImageName => _imageName;
        string _imageName = string.Empty;
        /// <summary>
        /// 原图
        /// </summary>
        public HImage _image;//
        public HImage GetCamImage()
        {
            if (cam == null)
            {
                return null;
            }
            if (_image != null)
            {
                _image.Dispose();
            }
            _image = cam.IsTwo ? cam.GetMergeHeightHImage() : cam.GetHeightHImage(0);//可能要克隆，因为上面释放了资源
            _imageName = "cam" + DateTime.Now.ToString("yyyy-MM-dd HH_mm_ss");
            return _image;
        }
        public HImage LoadFileImage(string filePath)
        {
            if (_image != null)
            {
                _image.Dispose();
            }
            _image = new HImage(filePath);
            _imageName = Path.GetFileNameWithoutExtension(filePath);
            return _image;
        }

        /// <summary>
        /// 旋转翻转后图片
        /// </summary>
        public HImage _imageRun;//
        /// <summary>
        /// 
        /// </summary>
        /// <param name="hImage"></param>
        /// <param name="isRotate"></param>
        /// <param name="rotate">-90.0</param>
        /// <param name="isMirror"></param>
        /// <param name="mirror">"row"</param>
        /// <returns></returns>
        public HImage ImageRun(HImage hImage, bool isRotate, double rotate, bool isMirror, string mirror)
        {
            _imageRun = hImage.Clone();
            if (isRotate)
            {
                HImage imageTemp = _imageRun.RotateImage(rotate, "constant");
                _imageRun.Dispose();
                _imageRun = imageTemp;
            }
            if (isMirror)
            {
                HImage imageTemp = _imageRun.MirrorImage(mirror);
                _imageRun.Dispose();
                _imageRun = imageTemp;
            }
            return _imageRun;
        }

        /// <summary>
        /// 矫正后图片
        /// </summary>
        public HImage _imageAdjust;//
        //public HImage _imageGrayAdjust;//
        public HImage ImageAdjust(HImage hImage, int mean, int median, int Row1, int Column1, int Row2, int Column2, int 矫正半高, int 图像半高, int zeroPlane, int maxPlane, bool isRow/*, bool 灰度图跟随运行 = true*/)
        {
            //判断方框是否在图像内
            int w, h;
            hImage.GetImageSize(out w, out h);
            if (!(0 <= Row1 - 矫正半高 && Row1 + 矫正半高 <= h && 0 <= Row2 - 矫正半高 && Row2 + 矫正半高 <= h && 0 <= Column1 && Column2 <= w))
            {
                Exception ex = new Exception("矫正框超限");
                throw ex;
            }
            if (!(0 <= Row1 - 图像半高 && Row1 + 图像半高 <= h && 0 <= Row2 - 图像半高 && Row2 + 图像半高 <= h && 0 <= Column1 && Column2 <= w))
            {
                Exception ex = new Exception("图像半高超限");
                throw ex;
            }
            if (矫正半高 > 图像半高)
            {
                Exception ex = new Exception("矫正半高不能超过图像半高");
                throw ex;
            }

            HRegion ho_Regions = hImage.Threshold(10.0, 65525);
            if (ho_Regions.Area.D < 100)
            {
                Exception ex = new Exception($"图像有效像素为{ho_Regions.Area.D}，几乎空白");
                ho_Regions.Dispose();
                throw ex;
            }
            HImage ho_ImageReduce = hImage.ReduceDomain(ho_Regions);
            HImage ho_ImageMean = mean > 0 ? ho_ImageReduce.MeanImage(mean, mean) : ho_ImageReduce.Clone();

            //中值滤波后图像数据
            string imageMeanType; int imageMeanWidth; int imageMeanHeight;
            IntPtr imageMeanPtr = ho_ImageMean.GetImagePointer1(out imageMeanType, out imageMeanWidth, out imageMeanHeight);
            short[] imageMean = new short[imageMeanWidth * imageMeanHeight];
            Marshal.Copy(imageMeanPtr, imageMean, 0, imageMean.Length);
            //原始图像数据
            string imageType; int imageWidth; int imageHeight;
            IntPtr imagePtr = ho_ImageReduce.GetImagePointer1(out imageType, out imageWidth, out imageHeight);
            short[] image = new short[imageWidth * imageHeight];
            Marshal.Copy(imagePtr, image, 0, image.Length);

            int width;
            int height;
            ushort[] imageAdjust;

            if (!isRow)
            {
                //横向
                //System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
                //sw.Start();
                width = Column2 - Column1 + 1;
                height = 图像半高 * 2 + 1;
                imageAdjust = new ushort[width * height];

                double kr = (double)(Row2 - Row1) / (Column2 - Column1);
                double 图像开始RowUp = Row1 - 图像半高;
                double 矫正开始RowUp = Row1 - 矫正半高;
                double BASE = zeroPlane;
                double max = maxPlane;
                Parallel.For(Column1, Column2 + 1, Column =>
                {
                    int 图像RowUp = (int)(kr * (Column - Column1) + 图像开始RowUp);
                    int 图像RowDown = 图像RowUp + 图像半高 * 2;
                    int 矫正RowUp = 图像RowUp + (图像半高 - 矫正半高);
                    int 矫正RowDown = 矫正RowUp + 矫正半高 * 2;
                    double Grayval1 = (ushort)imageMean[imageMeanWidth * 矫正RowUp + Column];
                    double Grayval2 = (ushort)imageMean[imageMeanWidth * 矫正RowDown + Column];
                    double k = (Grayval2 - Grayval1) / (矫正RowDown - 矫正RowUp);
                    double b = k * (图像RowUp - 矫正RowUp) + Grayval1;
                    for (int Row = 图像RowUp; Row <= 图像RowDown; Row++)
                    {
                        double Grayval = (ushort)image[imageWidth * Row + Column];
                        double baseGrayval = k * (Row - 图像RowUp) + b;

                        double value = baseGrayval - Grayval + BASE;
                        if (value < 0)
                        {
                            value = BASE;
                        }
                        else if (value > max)
                        {
                            value = BASE;
                        }
                        imageAdjust[width * (Row - 图像RowUp) + Column - Column1] = (ushort)(value);
                    }
                });
                //sw.Stop();    
            }
            else
            {
                //竖向
                //System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
                //sw.Start();
                width = Column2 - Column1 + 1;
                height = Math.Abs(Row2 - Row1) + 1 + 图像半高 * 2;
                imageAdjust = new ushort[width * height];

                double BASE = zeroPlane;
                double max = maxPlane;
                int RowUp = (Row2 + Row1) / 2 - (height - 1) / 2;
                int RowDown = RowUp + height - 1;
                Parallel.For(RowUp, RowDown + 1, Row =>
                {
                    double Grayval1 = (ushort)imageMean[imageMeanWidth * Row + Column1];
                    double Grayval2 = (ushort)imageMean[imageMeanWidth * Row + Column2];
                    double k = (Grayval2 - Grayval1) / (Column2 - Column1);
                    double b = Grayval1;

                    for (int Column = Column1; Column <= Column2; Column++)
                    {
                        double Grayval = (ushort)image[imageWidth * Row + Column];
                        double baseGrayval = k * (Column - Column1) + b;

                        double value = baseGrayval - Grayval + BASE;
                        if (value < 0)
                        {
                            value = BASE;
                        }
                        else if (value > max)
                        {
                            value = BASE;
                        }
                        imageAdjust[width * (Row - RowUp) + Column - Column1] = (ushort)(value);
                    }
                });
                //sw.Stop();    
            }

            if (_imageAdjust != null)
            {
                _imageAdjust.Dispose();
            }
            using (PinnedObject pImage = new PinnedObject(imageAdjust))
            {
                _imageAdjust = new HImage("uint2", width, height, pImage.Pointer);
            }

            if (median > 0)
            {
                HImage imageTemp = _imageAdjust.MedianImage("circle", median, "mirrored");
                _imageAdjust.Dispose();
                _imageAdjust = imageTemp;
            }
            ho_Regions.Dispose();
            ho_ImageReduce.Dispose();
            ho_ImageMean.Dispose();

            //if (灰度图跟随运行)
            //{
            //    byte[] imageGray = null;
            //    if (_imageGrayRun != null)
            //    {
            //        //原始灰度图像数据
            //        string imageGrayType; int imageGrayWidth; int imageGrayHeight;
            //        IntPtr imageGrayPtr = _imageGrayRun.GetImagePointer1(out imageGrayType, out imageGrayWidth, out imageGrayHeight);
            //        imageGray = new byte[imageGrayWidth * imageGrayHeight];
            //        Marshal.Copy(imageGrayPtr, imageGray, 0, imageGray.Length);

            //        int widthGray;
            //        int heightGray;
            //        byte[] imageGrayAdjust;

            //        if (!isRow)
            //        {
            //            //横向
            //            //System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            //            //sw.Start();
            //            widthGray = Column2 - Column1 + 1;
            //            heightGray = 图像半高 * 2 + 1;
            //            imageGrayAdjust = new byte[widthGray * heightGray];

            //            double kr = (double)(Row2 - Row1) / (Column2 - Column1);
            //            double br = Row1 - 图像半高;
            //            Parallel.For(Column1, Column2 + 1, Column =>
            //            {
            //                int RowUp = (int)(kr * (Column - Column1) + br);
            //                int RowDown = RowUp + 图像半高 * 2;
            //                for (int Row = RowUp; Row <= RowDown; Row++)
            //                {
            //                    imageGrayAdjust[widthGray * (Row - RowUp) + Column - Column1] = imageGray[imageGrayWidth * Row + Column];
            //                }
            //            });
            //            //sw.Stop();    
            //        }
            //        else
            //        {
            //            //竖向
            //            //System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            //            //sw.Start();
            //            widthGray = Column2 - Column1 + 1;
            //            heightGray = Math.Abs(Row2 - Row1) + 1 + 图像半高 * 2;
            //            imageGrayAdjust = new byte[widthGray * heightGray];

            //            int RowUp = (Row2 + Row1) / 2 - (heightGray - 1) / 2;
            //            int RowDown = RowUp + heightGray - 1;
            //            Parallel.For(RowUp, RowDown + 1, Row =>
            //            {
            //                for (int Column = Column1; Column <= Column2; Column++)
            //                {
            //                    imageGrayAdjust[widthGray * (Row - RowUp) + Column - Column1] = imageGray[imageWidth * Row + Column];
            //                }
            //            });
            //            //sw.Stop();    
            //        }

            //        if (_imageGrayAdjust != null)
            //        {
            //            _imageGrayAdjust.Dispose();
            //        }
            //        using (PinnedObject pImage = new PinnedObject(imageGrayAdjust))
            //        {
            //            _imageGrayAdjust = new HImage("byte", widthGray, heightGray, pImage.Pointer);
            //        }
            //    }
            //}

            return _imageAdjust;
        }

        /// <summary>
        /// 字符区域
        /// </summary>
        public HRegion[] _regions;//

        // 自动提取字符区域（固定阈值）
        public HRegion[] ImageAutoExtract(HImage hImage, double min, double max, double closing, int count)
        {
            HRegion hRegion = hImage.Threshold(min, max);
            HRegion hRegionClosing;
            if (closing < 0.5)
            {
                hRegionClosing = hRegion.Clone();
            }
            else
            {
                hRegionClosing = hRegion.ClosingCircle(closing);
            }
            HRegion hRegionConnection = hRegionClosing.Connection();
            if (hRegionConnection.CountObj() > count)
            {
                HTuple indices;
                HOperatorSet.TupleSortIndex(hRegionConnection.Area, out indices);
                double areaMin = hRegionConnection.Area[(int)indices[indices.Length - count]];
                double areaMax = hRegionConnection.Area[(int)indices[indices.Length - 1]];
                HRegion hRegionSelect = hRegionConnection.SelectShape("area", "and", areaMin, areaMax);
                hRegionConnection.Dispose();
                hRegionConnection = hRegionSelect;
            }
            HRegion regions = hRegionConnection.SortRegion("first_point", "true", "column");//排序
            if (_regions != null)
            {
                for (int i = 0; i < _regions.Length; i++)
                {
                    if (_regions[i] != null)
                    {
                        _regions[i].Dispose();
                    }
                }
            }
            int length = regions.CountObj();
            _regions = new HRegion[length];
            for (int i = 0; i < length; i++)
            {
                _regions[i] = regions[i + 1];
            }
            regions.Dispose();
            hRegion.Dispose();
            hRegionClosing.Dispose();
            hRegionConnection.Dispose();
            return _regions;
        }
        // 自动提取字符区域（动态阈值）
        public HRegion[] ImageAutoExtractDyn(HImage hImage, int 均值大小, double 差异阈值, double closing, int count)
        {
            HImage hImageMean;
            if (均值大小 < 1)
            {
                hImageMean = hImage.MeanImage(1, 1);
            }
            else
            {
                hImageMean = hImage.MeanImage(均值大小, 均值大小);
            }
            HRegion hRegion = hImage.DynThreshold(hImageMean, 差异阈值, "not_equal");
            HRegion hRegionClosing;
            if (closing < 0.5)
            {
                hRegionClosing = hRegion.Clone();
            }
            else
            {
                hRegionClosing = hRegion.ClosingCircle(closing);
            }

            HRegion hRegionConnection = hRegionClosing.Connection();
            if (hRegionConnection.CountObj() > count)
            {
                HTuple indices;
                HOperatorSet.TupleSortIndex(hRegionConnection.Area, out indices);
                double areaMin = hRegionConnection.Area[(int)indices[indices.Length - count]];
                double areaMax = hRegionConnection.Area[(int)indices[indices.Length - 1]];
                HRegion hRegionSelect = hRegionConnection.SelectShape("area", "and", areaMin, areaMax);
                hRegionConnection.Dispose();
                hRegionConnection = hRegionSelect;
            }
            HRegion regions = hRegionConnection.SortRegion("first_point", "true", "column");//排序
            if (_regions != null)
            {
                for (int i = 0; i < _regions.Length; i++)
                {
                    if (_regions[i] != null)
                    {
                        _regions[i].Dispose();
                    }
                }
            }
            int length = regions.CountObj();
            _regions = new HRegion[length];
            for (int i = 0; i < length; i++)
            {
                _regions[i] = regions[i + 1];
            }
            regions.Dispose();
            hImageMean.Dispose();
            hRegion.Dispose();
            hRegionClosing.Dispose();
            hRegionConnection.Dispose();
            return _regions;
        }

        public double[] FindLocation(HImage hImage, HShapeModel model)
        {
            double[] doubles = new double[0];
            hImage.GetImageSize(out int w, out int h);

            HImage hImage0 = hImage.Rectangle1Domain(0, 0, h, w / 3);
            model.FindShapeModel(hImage0, -0.2, 0.4, 0.8, 1, 0.9, "least_squares", 0, 0.9, out HTuple hRow0, out HTuple hColumn0, out HTuple hAngle0, out HTuple hScore0);
            hImage0.Dispose();

            HImage hImage1 = hImage.Rectangle1Domain(0, w * 2 / 3, h, w);
            model.FindShapeModel(hImage1, -0.2, 0.4, 0.8, 1, 0.9, "least_squares", 0, 0.9, out HTuple hRow1, out HTuple hColumn1, out HTuple hAngle1, out HTuple hScore1);
            hImage1.Dispose();

            if (hScore0.Length == 1 && hScore1.Length == 1)
            {
                doubles = new double[4] { hRow0.D, hColumn0.D, hRow1.D, hColumn1.D };
            }
            return doubles;
        }
        public double[] GetOffset(double[] oldXY, double[] newXY)
        {
            double xAll = 0, yAll = 0, rAll = 0;
            if (oldXY != null && oldXY.Length == 4 && newXY != null && newXY.Length == 4)
            {
                xAll = (newXY[0] - oldXY[0] + newXY[2] - oldXY[2]) / 2;
                yAll = (newXY[1] - oldXY[1] + newXY[3] - oldXY[3]) / 2;

                double na = newXY[3] - newXY[1];//Y
                double nb = -(newXY[2] - newXY[0]);//X
                double nc = Math.Sqrt(na * na + nb * nb);
                double nR = Math.Acos(na / nc);
                if (nR > Math.PI / 2)
                {
                    nR = nR - Math.PI;
                }
                double oa = oldXY[3] - oldXY[1];
                double ob = -(oldXY[2] - oldXY[0]);
                double oc = Math.Sqrt(oa * oa + ob * ob);
                double oR = Math.Acos(oa / oc);
                if (oR > Math.PI / 2)
                {
                    oR = oR - Math.PI;
                }
                rAll = (nR - oR);
            }
            return new[] { xAll, yAll, rAll };
        }

        /// <summary>
        /// 方框
        /// </summary>
        public HRegion[] _rectangles;//

        /// <summary>根据首尾中心等间距生成统一尺寸的字符检测框，并替换当前检测框缓存。</summary>
        /// <param name="RowFirst">首个字符中心行坐标，单位为矫正图像素。</param>
        /// <param name="ColumnFirst">首个字符中心列坐标，单位为矫正图像素。</param>
        /// <param name="RowLast">末个字符中心行坐标；只有一个字符时不参与插值。</param>
        /// <param name="ColumnLast">末个字符中心列坐标；只有一个字符时不参与插值。</param>
        /// <param name="count">检测框数量，必须大于零。</param>
        /// <param name="halfWidth">每个框的水平半宽，单位为像素，不得小于零。</param>
        /// <param name="halfHeight">每个框的垂直半高，单位为像素，不得小于零。</param>
        /// <returns>由当前视觉实例持有的检测框数组；调用方不得释放，下一次生成时失效。</returns>
        /// <exception cref="ArgumentOutOfRangeException">数量或半尺寸无效。</exception>
        /// <remarks>会释放旧检测框；同一视觉实例不支持并发提取。</remarks>
        public HRegion[] ExtractRectangle(double RowFirst, double ColumnFirst, double RowLast, double ColumnLast, int count, int halfWidth, int halfHeight)
        {
            if (count < 1 || halfWidth < 0 || halfHeight < 0)
                throw new ArgumentOutOfRangeException(nameof(count), "检测框数量必须大于零，半宽和半高不得小于零。");
            double addRow = count == 1 ? 0 : (RowLast - RowFirst) / (count - 1);
            double addColumn = count == 1 ? 0 : (ColumnLast - ColumnFirst) / (count - 1);
            if (_rectangles != null)
            {
                for (int i = 0; i < _rectangles.Length; i++)
                {
                    if (_rectangles[i] != null)
                    {
                        _rectangles[i].Dispose();
                    }
                }
            }
            _rectangles = new HRegion[count];
            for (int i = 0; i < count; i++)
            {
                _rectangles[i] = new HRegion(RowFirst + addRow * i - halfHeight, ColumnFirst + addColumn * i - halfWidth, RowFirst + addRow * i + halfHeight, ColumnFirst + addColumn * i + halfWidth);
            }
            return _rectangles;
        }

        /// <summary>
        /// 字偏计算基准
        /// </summary>
        public PointF[] _basePoints;
        /// <summary>按首尾中心等间距生成统一框模式的字偏基准，并替换当前基准缓存。</summary>
        /// <param name="RowFirst">首个标准中心的行坐标，单位为像素。</param>
        /// <param name="ColumnFirst">首个标准中心的列坐标，单位为像素。</param>
        /// <param name="RowLast">末个标准中心的行坐标；单字符时忽略。</param>
        /// <param name="ColumnLast">末个标准中心的列坐标；单字符时忽略。</param>
        /// <param name="count">标准中心数量，必须大于零。</param>
        /// <returns>与检测框顺序一致的基准；沿用项目约定，X 保存行坐标，Y 保存列坐标。</returns>
        /// <exception cref="ArgumentOutOfRangeException">数量小于一。</exception>
        /// <remarks>只修改当前实例的基准缓存；不得与同一实例的其他提取操作并发执行。</remarks>
        public PointF[] ExtractPoints(double RowFirst, double ColumnFirst, double RowLast, double ColumnLast, int count)
        {
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count), "字符数量必须大于零。");
            double addRow = count == 1 ? 0 : (RowLast - RowFirst) / (count - 1);
            double addColumn = count == 1 ? 0 : (ColumnLast - ColumnFirst) / (count - 1);

            _basePoints = new PointF[count];
            for (int i = 0; i < count; i++)
            {
                _basePoints[i] = new PointF((float)(RowFirst + addRow * i), (float)(ColumnFirst + addColumn * i));
            }
            return _basePoints;
        }

        /// <summary>
        /// 按车型配置提取字符：统一模式沿用等间距检测框，独立模式每帧分割连通域并扩展各自外接矩形。
        /// 两种模式均同步更新字符区域、检测框和字偏基准缓存，供预览与正式检测共同使用。
        /// </summary>
        /// <param name="image">有效的矫正图像；调用期间由调用方保持有效，本方法不释放输入图像。</param>
        /// <param name="settings">当前车型参数，不得为空；包含阈值、形态学、面积、数量和扩展配置。</param>
        /// <param name="rowFirst">首个标准参考中心的行坐标，单位为像素，可由标志符定位更新。</param>
        /// <param name="columnFirst">首个标准参考中心的列坐标，单位为像素。</param>
        /// <param name="rowLast">末个标准参考中心的行坐标；独立模式以首尾参考线计算上下字偏基准。</param>
        /// <param name="columnLast">末个标准参考中心的列坐标；与首列相同时使用首行作为水平基准。</param>
        /// <param name="rectangles">输出按字符顺序排列的轴对齐检测框，由当前实例持有，调用方不得释放。</param>
        /// <param name="basePoints">输出字偏基准，X 为行、Y 为列；独立模式的列基准仅供数据显示。</param>
        /// <returns>与检测框一一对应的字符区域，由当前实例持有，下次提取或清理时失效。</returns>
        /// <exception cref="ArgumentNullException">图像或配置为空。</exception>
        /// <exception cref="ArgumentException">独立模式的分割参数无效。</exception>
        /// <exception cref="InvalidOperationException">独立模式筛选后的连通域数量与期望数量不符。</exception>
        /// <remarks>替换并释放旧区域缓存；独立模式失败时清空缓存，防止后续页面使用上一帧数据。同一实例不得并发调用。</remarks>
        public HRegion[] ExtractConfiguredCharacters(HImage image, GeneralSet settings,
            double rowFirst, double columnFirst, double rowLast, double columnLast,
            out HRegion[] rectangles, out PointF[] basePoints)
        {
            if (image == null) throw new ArgumentNullException(nameof(image));
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            if (settings.independentRectangles)
            {
                DisposeExtractionRegions(_regions);
                DisposeExtractionRegions(_rectangles);
                _regions = null;
                _rectangles = null;
                _basePoints = null;
                return ExtractIndependentCharacters(image, settings, rowFirst, columnFirst, rowLast, columnLast,
                    out rectangles, out basePoints);
            }

            rectangles = ExtractRectangle(rowFirst, columnFirst, rowLast, columnLast,
                settings.count, settings.halfWidth, settings.halfHeight);
            basePoints = ExtractPoints(rowFirst, columnFirst, rowLast, columnLast, settings.count);
            return settings.动态阈值
                ? ImageExtractDyn(image, rectangles, settings.均值大小, settings.差异阈值, settings.colsing, settings.填充面积, settings.剔除面积)
                : ImageExtract(image, rectangles, settings.min, settings.max, settings.colsing, settings.填充面积, settings.剔除面积);
        }

        /// <summary>
        /// 使用固定或动态阈值分割当前图像，经开运算、闭运算、孔洞填充及面积范围筛选后，
        /// 将各连通域的最小轴对齐外接矩形对称扩展；字符区域保持独立，避免扩展框重叠时混入邻字。
        /// </summary>
        /// <param name="image">有效矫正图像，由调用方持有，处理期间不得释放或并发修改。</param>
        /// <param name="settings">独立模式参数；数量须为正，面积上限不得小于下限，半径和每侧扩展像素不得为负。</param>
        /// <param name="rowFirst">模板或定位后首个参考中心行坐标，单位为像素。</param>
        /// <param name="columnFirst">首个参考中心列坐标，单位为像素。</param>
        /// <param name="rowLast">末个参考中心行坐标，单位为像素。</param>
        /// <param name="columnLast">末个参考中心列坐标，单位为像素。</param>
        /// <param name="rectangles">输出扩展后且裁剪至图像边界的检测框，所有权交给当前视觉实例。</param>
        /// <param name="basePoints">输出参考线上的上下字偏基准；实际字符列坐标仅用于左右偏移数值展示。</param>
        /// <returns>从左到右排列的独立字符区域，所有权交给当前视觉实例。</returns>
        /// <exception cref="ArgumentException">分割参数无效。</exception>
        /// <exception cref="InvalidOperationException">连通域数量与期望数量不一致。</exception>
        /// <remarks>临时 HALCON 对象在成功和异常路径均释放；只在全部生成成功后发布缓存，不支持同一实例并发调用。</remarks>
        private HRegion[] ExtractIndependentCharacters(HImage image, GeneralSet settings,
            double rowFirst, double columnFirst, double rowLast, double columnLast,
            out HRegion[] rectangles, out PointF[] basePoints)
        {
            if (settings.count < 1 || settings.剔除面积 < 0 || settings.填充面积 < 0 ||
                double.IsNaN(settings.independentMaxArea) || double.IsInfinity(settings.independentMaxArea) ||
                settings.independentMaxArea < settings.剔除面积 ||
                double.IsNaN(settings.openingRadius) || double.IsInfinity(settings.openingRadius) || settings.openingRadius < 0 ||
                double.IsNaN(settings.colsing) || double.IsInfinity(settings.colsing) || settings.colsing < 0 ||
                settings.rectangleExpandX < 0 || settings.rectangleExpandY < 0)
                throw new ArgumentException("独立框参数无效：请检查数量、面积上下限、形态学半径及扩展像素。", nameof(settings));

            HImage meanImage = null;
            HRegion threshold = null;
            HRegion[] regions = null;
            HRegion[] boxes = null;
            bool published = false;
            rectangles = null;
            basePoints = null;
            try
            {
                if (settings.动态阈值)
                {
                    int meanSize = Math.Max(1, settings.均值大小);
                    meanImage = image.MeanImage(meanSize, meanSize);
                    threshold = image.DynThreshold(meanImage, (double)settings.差异阈值, "not_equal");
                }
                else if (settings.min <= settings.max)
                {
                    threshold = image.Threshold((double)settings.min, (double)settings.max);
                }
                else
                {
                    // 与原逐框提取保持一致，反向阈值表示两个灰度区间的并集。
                    using (HRegion high = image.Threshold((double)settings.min, 65535.0))
                    using (HRegion low = image.Threshold(0.0, (double)settings.max))
                        threshold = high.Union2(low);
                }

                using (HRegion opened = settings.openingRadius < 0.5 ? threshold.Clone() : threshold.OpeningCircle(settings.openingRadius))
                using (HRegion closed = settings.colsing < 0.5 ? opened.Clone() : opened.ClosingCircle(settings.colsing))
                using (HRegion filled = settings.填充面积 < 1 ? closed.Clone() : closed.FillUpShape("area", 1.0, (double)settings.填充面积))
                using (HRegion connected = filled.Connection())
                using (HRegion selected = connected.SelectShape("area", "and", settings.剔除面积, settings.independentMaxArea))
                using (HRegion sorted = selected.SortRegion("first_point", "true", "column"))
                {
                    int count = sorted.CountObj();
                    if (count != settings.count)
                        throw new InvalidOperationException($"独立检测框分割数量不符：期望 {settings.count} 个，面积筛选后为 {count} 个。请检查阈值、开闭运算半径及面积上下限。");

                    image.GetImageSize(out int width, out int height);
                    regions = new HRegion[count];
                    boxes = new HRegion[count];
                    PointF[] points = new PointF[count];
                    for (int i = 0; i < count; i++)
                    {
                        regions[i] = sorted[i + 1];
                        regions[i].SmallestRectangle1(out int top, out int left, out int bottom, out int right);
                        double centerColumn = (left + (double)right) / 2;
                        // 按实际列位置在标准参考线上求行基准，保留不等间距字符的上下偏移检测。
                        double referenceRow = columnLast == columnFirst ? rowFirst :
                            rowFirst + (rowLast - rowFirst) * (centerColumn - columnFirst) / (columnLast - columnFirst);
                        points[i] = new PointF((float)referenceRow, (float)centerColumn);
                        // 先转成 double 再扩展，避免异常配置中的整数相加溢出；只限制搜索框，不移动标准基准。
                        boxes[i] = new HRegion(Math.Max(0, top - (double)settings.rectangleExpandY),
                            Math.Max(0, left - (double)settings.rectangleExpandX),
                            Math.Min(height - 1, bottom + (double)settings.rectangleExpandY),
                            Math.Min(width - 1, right + (double)settings.rectangleExpandX));
                    }
                    _regions = regions;
                    rectangles = _rectangles = boxes;
                    basePoints = _basePoints = points;
                    published = true;
                    return regions;
                }
            }
            finally
            {
                threshold?.Dispose();
                meanImage?.Dispose();
                if (!published)
                {
                    DisposeExtractionRegions(regions);
                    DisposeExtractionRegions(boxes);
                }
            }
        }

        /// <summary>释放提取过程中创建的区域数组，支持数组为空或只完成部分元素初始化的异常清理。</summary>
        /// <param name="regions">待释放的区域数组，可为空；元素不得与仍在使用的区域共享同一托管实例。</param>
        /// <remarks>释放各非空元素的 HALCON 资源，不修改数组引用；调用方须确保没有其他线程使用这些区域。</remarks>
        private static void DisposeExtractionRegions(HRegion[] regions)
        {
            if (regions == null) return;
            foreach (HRegion region in regions) region?.Dispose();
        }

        // 方框提取字符区域（固定阈值）
        public HRegion[] ImageExtract(HImage hImage, HRegion[] extractRectangle, double min, double max, double closing, double 填充面积, double 剔除面积)
        {
            HRegion hRegion;
            if (min <= max)
            {
                hRegion = hImage.Threshold(min, max);
            }
            else
            {
                HRegion hRegionMin = hImage.Threshold(min, 65535);
                HRegion hRegionMax = hImage.Threshold(0, max);
                hRegion = hRegionMin.Union2(hRegionMax);
                hRegionMin.Dispose();
                hRegionMax.Dispose();
            }
            HRegion hRegionClosing;
            if (closing < 0.5)
            {
                hRegionClosing = hRegion.Clone();
            }
            else
            {
                hRegionClosing = hRegion.ClosingCircle(closing);
            }
            HRegion hRegionFillUp = hRegionClosing.FillUpShape("area", 1, 填充面积);
            HRegion hRegionConnection = hRegionFillUp.Connection();
            HRegion hRegionSelect = hRegionConnection.SelectShape("area", "and", 剔除面积, 10000000);
            HRegion hRegionUnion = hRegionSelect.Union1();

            HRegion[] regions = new HRegion[extractRectangle.Length];
            for (int i = 0; i < extractRectangle.Length; i++)
            {
                regions[i] = extractRectangle[i].Intersection(hRegionUnion);
            }

            hRegion.Dispose();
            hRegionClosing.Dispose();
            hRegionFillUp.Dispose();
            hRegionConnection.Dispose();
            hRegionSelect.Dispose();
            hRegionUnion.Dispose();
            if (_regions != null)
            {
                for (int i = 0; i < _regions.Length; i++)
                {
                    if (_regions[i] != null)
                    {
                        _regions[i].Dispose();
                    }
                }
            }
            _regions = regions;

            return regions;
        }
        // 方框提取字符区域（动态阈值）
        public HRegion[] ImageExtractDyn(HImage hImage, HRegion[] extractRectangle, int 均值大小, double 差异阈值, double closing, double 填充面积, double 剔除面积)
        {
            HImage hImageMean;
            if (均值大小 < 1)
            {
                hImageMean = hImage.MeanImage(1, 1);
            }
            else
            {
                hImageMean = hImage.MeanImage(均值大小, 均值大小);
            }
            HRegion hRegion = hImage.DynThreshold(hImageMean, 差异阈值, "not_equal");
            HRegion hRegionClosing;
            if (closing < 0.5)
            {
                hRegionClosing = hRegion.Clone();
            }
            else
            {
                hRegionClosing = hRegion.ClosingCircle(closing);
            }
            HRegion hRegionFillUp = hRegionClosing.FillUpShape("area", 1, 填充面积);
            HRegion hRegionConnection = hRegionFillUp.Connection();
            HRegion hRegionSelect = hRegionConnection.SelectShape("area", "and", 剔除面积, 10000000);
            HRegion hRegionUnion = hRegionSelect.Union1();

            HRegion[] regions = new HRegion[extractRectangle.Length];
            for (int i = 0; i < extractRectangle.Length; i++)
            {
                regions[i] = extractRectangle[i].Intersection(hRegionUnion);
            }

            hImageMean.Dispose();
            hRegion.Dispose();
            hRegionClosing.Dispose();
            hRegionFillUp.Dispose();
            hRegionConnection.Dispose();
            hRegionSelect.Dispose();
            hRegionUnion.Dispose();
            if (_regions != null)
            {
                for (int i = 0; i < _regions.Length; i++)
                {
                    if (_regions[i] != null)
                    {
                        _regions[i].Dispose();
                    }
                }
            }
            _regions = regions;

            return regions;
        }

        /// <summary>
        /// 获取总长
        /// </summary>
        /// <param name="regions"></param>
        /// <returns></returns>
        public int GetLengthAll(HRegion[] regions)
        {
            int length = regions.Length;
            if (length >= 2)
            {
                regions[0].SmallestRectangle1(out int row1, out int column1, out int row2, out int column2);
                regions[length - 1].SmallestRectangle1(out int row11, out int column11, out int row12, out int column12);
                int leng = column12 - column1;
                return leng;
            }
            return 0;
        }


        /// <summary>
        /// 按提取顺序测量各字符区域的最小轴对齐外接矩形高度。使用扩展前的区域，避免检测框的外扩或裁剪影响测量。
        /// </summary>
        /// <param name="regions">第 3 步提取的字符区域，顺序与匹配结果一致；数组不得为 null，每项对应一个字符，缺少区域或前景时记为未测得。</param>
        /// <param name="xScale">行方向的标定比例，单位为毫米/像素，与上下字偏使用相同的比例。</param>
        /// <returns>与输入长度相同的高度数组，单位为毫米，保留两位小数；未测得的项为 <see cref="double.NaN"/>。</returns>
        /// <remarks>不接管 HALCON 区域的所有权。调用期间须保持区域有效，HALCON 测量异常由调用方处理。</remarks>
        public double[] GetCharacterHeights(HRegion[] regions, double xScale)
        {
            double[] heights = new double[regions.Length];
            for (int i = 0; i < regions.Length; i++)
            {
                HRegion region = regions[i];
                if (region == null || region.CountObj() == 0 || region.Area.D == 0)
                {
                    heights[i] = double.NaN;
                    continue;
                }

                region.SmallestRectangle1(out int top, out _, out int bottom, out _);
                // HALCON 的上、下边界都包含在区域内，单行字符占 1 个像素。
                heights[i] = Math.Round((bottom - (double)top + 1) * xScale, 2);
            }
            return heights;
        }

        /// <summary>
        /// OCR识别结果
        /// </summary>
        public string[] _ocrResults;

        public string[] DoOcrMlps(HRegion[] regions, HImage image, HTuple OCRHandle, Dictionary<string, CharOCR> charOCRs, bool enabledConfidence, out double[] confidence)
        {
            int length = regions.Length;
            string[] charVal = new string[length];
            confidence = new double[length];
            for (int i = 0; i < length; i++)
            {
                HTuple hCharVal, hConfidence;
                if (regions[i].Area > 100)
                {
                    HOperatorSet.DoOcrSingleClassMlp(regions[i], image, OCRHandle, 1, out hCharVal, out hConfidence);
                    if (!enabledConfidence || (hCharVal.Length > 0 && hConfidence >= (charOCRs.ContainsKey(hCharVal) ? charOCRs[hCharVal].OCRScore : 0.8)))
                    {
                        charVal[i] = hCharVal;
                        confidence[i] = hConfidence;
                    }
                    else
                    {
                        charVal[i] = " ";
                        confidence[i] = 0;
                    }
                }
                else
                {
                    charVal[i] = " ";
                    confidence[i] = 0;
                }

            }
            _ocrResults = charVal;
            return _ocrResults;
        }


        public string[] DoOnnxOCRs(HRegion[] regions, HImage image, out double[] confidence)
        {
            int length = regions.Length;
            string[] charVal = new string[length];

            HRegion[] _hCharHRegions;
            //HImage himg8 = image.ScaleImage(255.0 / 65535.0, 0)   // 线性缩到 0-255
            //                    .ConvertImageType("byte");     // 转 unsigned 8-bit

            OcrOnnx.RunOCRInHRegion(image, regions, out charVal, out confidence, out _hCharHRegions);
            _ocrResults = charVal;
            return _ocrResults;
        }

        /// <summary>
        /// 匹配字符结果
        /// </summary>
        public string[] _modelResults;
        public double[] _rows, _columns, _angles, _scaleds;
        //public string[] DoModelMatchings(HImage image, HRegion[] rectangles, string[] ocrResults, Dictionary<string, HShapeModel> models, Dictionary<string, CharModel> charModels, PointF[] _basePoints,
        //    out double[] rows, out double[] columns, out double[] angles, out double[] scores, out double[] x, out double[] y, out double[] interval)
        //{
        //    int count = ocrResults.Length;
        //    rows = new double[count];
        //    columns = new double[count];
        //    angles = new double[count];
        //    scores = new double[count];
        //    string[] modelResults = (string[])ocrResults.Clone();
        //    for (int i = 0; i < count; i++)
        //    {
        //        string key = ocrResults[i];
        //        if (key != "" && models.ContainsKey(key))
        //        {
        //            HImage hImage = image.ReduceDomain(rectangles[i]);
        //            HTuple hRow, hColumn, hAngle, hScore;
        //            models[key].FindShapeModel(hImage, -0.2, 0.4, 0.5, 1, 0.9, "least_squares_high", 0, 0.9, out hRow, out hColumn, out hAngle, out hScore);
        //            //认可
        //            if (hScore.Length != 0 && hScore.D >= charModels[key].ModelScore)
        //            {
        //                rows[i] = hRow.D;
        //                columns[i] = hColumn.D;
        //                angles[i] = hAngle.D;
        //                scores[i] = hScore.D;
        //                modelResults[i] = key;
        //            }
        //            //不认可,找出匹配分数最高的
        //            else
        //            {
        //                foreach (var item in models.Keys)
        //                {
        //                    HTuple Row, Column, Angle, Score;
        //                    models[item].FindShapeModel(hImage, -0.2, 0.4, 0.7, 1, 0.9, "least_squares", 0, 0.9, out Row, out Column, out Angle, out Score);
        //                    if (Score.Length != 0 && Score.D > scores[i])
        //                    {
        //                        rows[i] = Row.D;
        //                        columns[i] = Column.D;
        //                        angles[i] = Angle.D;
        //                        scores[i] = Score.D;
        //                        modelResults[i] = item;
        //                    }
        //                }
        //            }
        //            hImage.Dispose();
        //        }
        //        else //if (key == " ")
        //        {
        //            HImage hImage = image.ReduceDomain(rectangles[i]);
        //            foreach (var item in models.Keys)
        //            {
        //                HTuple Row, Column, Angle, Score;
        //                models[item].FindShapeModel(hImage, -0.2, 0.4, 0.7, 1, 0.9, "least_squares", 0, 0.9, out Row, out Column, out Angle, out Score);
        //                if (Score.Length != 0 && Score.D > scores[i])
        //                {
        //                    rows[i] = Row.D;
        //                    columns[i] = Column.D;
        //                    angles[i] = Angle.D;
        //                    scores[i] = Score.D;
        //                    modelResults[i] = item;
        //                }
        //            }
        //            hImage.Dispose();
        //        }
        //    }
        //    x = new double[count];
        //    y = new double[count];
        //    for (int i = 0; i < count; i++)
        //    {
        //        if (modelResults[i] != null)
        //        {
        //            if (charModels.ContainsKey(modelResults[i]))
        //            {
        //                x[i] = rows[i] - _basePoints[i].X + charModels[modelResults[i]].Xoffset;
        //                y[i] = columns[i] - _basePoints[i].Y + charModels[modelResults[i]].Yoffset;
        //            }
        //            else
        //            {
        //                x[i] = rows[i] - _basePoints[i].X;
        //                y[i] = columns[i] - _basePoints[i].Y;
        //            }
        //        }
        //    }
        //    interval = new double[count - 1];
        //    for (int i = 0; i < count - 1; i++)
        //    {
        //        interval[i] = columns[i + 1] - columns[i];
        //    }

        //    _rows = rows;
        //    _columns = columns;
        //    _angles = angles;
        //    _modelResults = modelResults;
        //    return _modelResults;
        //}
        public string[] DoModelMatchings(HImage image, HRegion[] rectangles, string[] ocrResults, Dictionary<string, HShapeModel> models, Dictionary<string, CharModel> charModels, PointF[] _basePoints, double scaleMin, double scaleMax,
            out double[] rows, out double[] columns, out double[] angles, out double[] scaleds, out double[] scores, out double[] x, out double[] y, out double[] intervalX, out double[] intervalY, out double levelness)
        {
            int count = ocrResults.Length;
            rows = new double[count];
            columns = new double[count];
            angles = new double[count];
            scaleds = new double[count];
            scores = new double[count];
            string[] modelResults = (string[])ocrResults.Clone();
            for (int i = 0; i < count; i++)
            {
                string key = ocrResults[i];
                if (key != "" && models.ContainsKey(key) && charModels.ContainsKey(key))
                {
                    HImage hImage = image.ReduceDomain(rectangles[i]);

                    //image.GetImageSize(out HTuple imgW, out HTuple imgH);
                    //HImage hImage = rectangles[i].RegionToBin(255, 0, imgW, imgH);


                    HTuple hRow, hColumn, hAngle, hScaled, hScore;
                    //models[key].FindShapeModel(hImage, -0.2, 0.4, 0.5, 1, 0.9, "least_squares_high", 0, 0.9, out hRow, out hColumn, out hAngle, out hScore);
                    models[key].FindScaledShapeModel(hImage, -0.2, 0.4, scaleMin, scaleMax, 0.5, 1, 0.9, "least_squares_high", 0, 0.9, out hRow, out hColumn, out hAngle, out hScaled, out hScore);
                    //认可
                    if (hScore.Length != 0 && hScore.D >= charModels[key].ModelScore)
                    {
                        rows[i] = hRow.D;
                        columns[i] = hColumn.D;
                        angles[i] = hAngle.D;
                        scaleds[i] = hScaled.D;
                        scores[i] = hScore.D;
                        modelResults[i] = key;
                    }
                    //不认可,找出匹配分数最高的
                    else
                    {
                        foreach (var item in models.Keys)
                        {
                            if (charModels.ContainsKey(item))
                            {
                                HTuple Row, Column, Angle, Scaled, Score;
                                //models[item].FindShapeModel(hImage, -0.2, 0.4, 0.7, 1, 0.9, "least_squares", 0, 0.9, out Row, out Column, out Angle, out Score);
                                models[item].FindScaledShapeModel(hImage, -0.2, 0.4, scaleMin, scaleMax, 0.7, 1, 0.9, "least_squares_high", 0, 0.9, out Row, out Column, out Angle, out Scaled, out Score);
                                if (Score.Length != 0 && Score.D > scores[i])
                                {
                                    rows[i] = Row.D;
                                    columns[i] = Column.D;
                                    angles[i] = Angle.D;
                                    scaleds[i] = Scaled.D;
                                    scores[i] = Score.D;
                                    modelResults[i] = item;
                                }
                            }
                        }
                    }
                    hImage.Dispose();
                }
                else //if (key == " ")
                {
                    HImage hImage = image.ReduceDomain(rectangles[i]);
                    //image.GetImageSize(out HTuple imgW, out HTuple imgH);
                    //HImage hImage = rectangles[i].RegionToBin(255, 0, imgW, imgH);


                    foreach (var item in models.Keys)
                    {
                        if (charModels.ContainsKey(item))
                        {
                            HTuple Row, Column, Angle, Scaled, Score;
                            //models[item].FindShapeModel(hImage, -0.2, 0.4, 0.7, 1, 0.9, "least_squares", 0, 0.9, out Row, out Column, out Angle, out Score);
                            models[item].FindScaledShapeModel(hImage, -0.2, 0.4, scaleMin, scaleMax, 0.7, 1, 0.9, "least_squares_high", 0, 0.9, out Row, out Column, out Angle, out Scaled, out Score);
                            if (Score.Length != 0 && Score.D > scores[i])
                            {
                                rows[i] = Row.D;
                                columns[i] = Column.D;
                                angles[i] = Angle.D;
                                scaleds[i] = Scaled.D;
                                scores[i] = Score.D;
                                modelResults[i] = item;
                            }
                        }
                    }
                    hImage.Dispose();
                }
            }
            x = new double[count];
            y = new double[count];
            for (int i = 0; i < count; i++)
            {
                if (modelResults[i] != null)
                {
                    if (charModels.ContainsKey(modelResults[i]))
                    {
                        x[i] = rows[i] - _basePoints[i].X + charModels[modelResults[i]].Xoffset;
                        y[i] = columns[i] - _basePoints[i].Y + charModels[modelResults[i]].Yoffset;
                    }
                    else
                    {
                        x[i] = rows[i] - _basePoints[i].X;
                        y[i] = columns[i] - _basePoints[i].Y;
                    }
                }
            }
            intervalX = new double[count - 1];
            intervalY = new double[count - 1];
            for (int i = 0; i < count - 1; i++)
            {
                intervalX[i] = rows[i + 1] - rows[i];
                intervalY[i] = columns[i + 1] - columns[i];
            }
            if (count <= 1)
            {
                levelness = 0;
            }
            else if (count <= 3)
            {
                levelness = rows[0] - rows[count - 1];
            }
            else if (count <= 5)
            {
                levelness = (rows[0] + rows[1]) / 2 - (rows[count - 2] + rows[count - 1]) / 2;
            }
            else
            {
                levelness = (rows[0] + rows[1] + rows[2]) / 3 - (rows[count - 3] + rows[count - 2] + rows[count - 1]) / 3;
            }

            _rows = rows;
            _columns = columns;
            _angles = angles;
            _scaleds = scaleds;
            _modelResults = modelResults;
            return _modelResults;
        }
        /// <summary>
        /// 根据 OCR 结果在各字符区域执行缩放模板匹配，结合主模板和补充模板确定字符的位置、角度、缩放及得分。
        /// 两个有效候选取各项均值，三个及以上候选的位置取最接近外接矩形中心的候选，角度、缩放和得分取均值，以减小单个模板波动对检测结果的影响。
        /// 随后根据基准点和字符模板偏移计算逐字符偏差、相邻间距及整体水平度。
        /// </summary>
        /// <param name="image">待匹配的有效 HALCON 图像，由调用方持有并保持有效。</param>
        /// <param name="rectangles">各字符的匹配区域，按字符顺序排列，数量与 OCR 结果一致，由调用方负责释放。</param>
        /// <param name="ocrResults">按字符顺序排列的 OCR 识别结果，至少包含一个字符，空字符串表示待重新搜索的字符。</param>
        /// <param name="models">字符名称到主匹配模板的映射，模板须在调用期间有效。</param>
        /// <param name="modelOthers">按字符名称组织的补充匹配模板，同一字符可以包含多个有效模板。</param>
        /// <param name="charModels">字符模板的匹配阈值和行列偏移配置。</param>
        /// <param name="_basePoints">逐字符基准位置，X 表示行坐标，Y 表示列坐标，单位为像素，数量与字符数一致。</param>
        /// <param name="scaleMin">HALCON 缩放匹配的最小缩放比例，须为正数且不大于 scaleMax。</param>
        /// <param name="scaleMax">HALCON 缩放匹配的最大缩放比例。</param>
        /// <param name="rows">输出各字符的匹配行坐标，单位为像素。</param>
        /// <param name="columns">输出各字符的匹配列坐标，单位为像素。</param>
        /// <param name="angles">输出各字符的匹配旋转角度，单位为弧度。</param>
        /// <param name="scaleds">输出各字符的匹配缩放比例。</param>
        /// <param name="scores">输出各字符的匹配得分，HALCON 得分范围为 0 至 1。</param>
        /// <param name="x">输出各字符相对于基准位置的行方向偏差，单位为像素。</param>
        /// <param name="y">输出各字符相对于基准位置的列方向偏差，单位为像素。</param>
        /// <param name="intervalX">输出相邻字符的行坐标差，单位为像素，长度为字符数减一。</param>
        /// <param name="intervalY">输出相邻字符的列坐标差，单位为像素，长度为字符数减一。</param>
        /// <param name="levelness">输出首尾字符组的行坐标均值差，单位为像素。</param>
        /// <returns>匹配后的字符序列，按输入 OCR 顺序排列；未匹配成功的位置保留原 OCR 结果。</returns>
        /// <remarks>方法会更新当前 Vision 实例用于后续检测的匹配结果缓存，应由同一个检测或调试线程使用实例。输入图像、区域和模板的所有权仍属于调用方，HALCON 匹配异常向调用方传递。</remarks>
        public string[] DoModelMatchings(HImage image, HRegion[] rectangles, string[] ocrResults, Dictionary<string, HShapeModel> models, Dictionary<string, Dictionary<string, HShapeModel>> modelOthers, Dictionary<string, CharModel> charModels, PointF[] _basePoints,
            double scaleMin, double scaleMax, out double[] rows, out double[] columns, out double[] angles, out double[] scaleds, out double[] scores, out double[] x, out double[] y, out double[] intervalX, out double[] intervalY, out double levelness)
        {
            int count = ocrResults.Length;
            rows = new double[count];
            columns = new double[count];
            angles = new double[count];
            scaleds = new double[count];
            scores = new double[count];
            string[] modelResults = (string[])ocrResults.Clone();
            for (int i = 0; i < count; i++)
            {
                string key = ocrResults[i];
                HImage hImage = image.ReduceDomain(rectangles[i]);

                //image.GetImageSize(out HTuple imgW, out HTuple imgH);
                //HImage hImage = rectangles[i].RegionToBin(255, 0, imgW, imgH);


                if (key != "" && models.ContainsKey(key) && charModels.ContainsKey(key))
                {
                    HTuple hRow, hColumn, hAngle, hScaled, hScore;


                    //models[key].FindShapeModel(hImage, -0.2, 0.4, 0.5, 1, 0.9, "least_squares_high", 0, 0.9, out hRow, out hColumn, out hAngle, out hScore);
                    models[key].FindScaledShapeModel(hImage, -0.2, 0.4, scaleMin, scaleMax, 0.5, 1, 0.9, "least_squares_high", 0, 0.9, out hRow, out hColumn, out hAngle, out hScaled, out hScore);

                    //HTuple hType =  hImage.GetImageType();
                    //hImage.WriteImage("tiff", 0, $"{i}_{key}");

                    //认可
                    if (hScore.Length != 0 && hScore.D >= charModels[key].ModelScore)
                    {
                        rows[i] = hRow.D;
                        columns[i] = hColumn.D;
                        angles[i] = hAngle.D;
                        scaleds[i] = hScaled.D;
                        scores[i] = hScore.D;
                        modelResults[i] = key;
                    }
                    //不认可,找出匹配分数最高的
                    else
                    {
                        foreach (var item in models.Keys)
                        {
                            if (charModels.ContainsKey(item))
                            {
                                HTuple Row, Column, Angle, Scaled, Score;
                                //models[item].FindShapeModel(hImage, -0.2, 0.4, 0.7, 1, 0.9, "least_squares", 0, 0.9, out Row, out Column, out Angle, out Score);
                                models[item].FindScaledShapeModel(hImage, -0.2, 0.4, scaleMin, scaleMax, 0.7, 1, 0.9, "least_squares_high", 0, 0.9, out Row, out Column, out Angle, out Scaled, out Score);
                                if (Score.Length != 0 && Score.D > scores[i])
                                {
                                    rows[i] = Row.D;
                                    columns[i] = Column.D;
                                    angles[i] = Angle.D;
                                    scaleds[i] = Scaled.D;
                                    scores[i] = Score.D;
                                    modelResults[i] = item;
                                }
                            }
                        }
                    }
                }
                else //if (key == " ")
                {
                    foreach (var item in models.Keys)
                    {
                        if (charModels.ContainsKey(item))
                        {
                            HTuple Row, Column, Angle, Scaled, Score;
                            //models[item].FindShapeModel(hImage, -0.2, 0.4, 0.7, 1, 0.9, "least_squares", 0, 0.9, out Row, out Column, out Angle, out Score);
                            models[item].FindScaledShapeModel(hImage, -0.2, 0.4, scaleMin, scaleMax, 0.7, 1, 0.9, "least_squares_high", 0, 0.9, out Row, out Column, out Angle, out Scaled, out Score);
                            if (Score.Length != 0 && Score.D > scores[i])
                            {
                                rows[i] = Row.D;
                                columns[i] = Column.D;
                                angles[i] = Angle.D;
                                scaleds[i] = Scaled.D;
                                scores[i] = Score.D;
                                modelResults[i] = item;
                            }
                        }
                    }
                }

                //多匹配模板位置校正
                if (charModels.ContainsKey(modelResults[i]) && modelOthers.ContainsKey(modelResults[i]) && modelOthers[modelResults[i]].Count > 0)
                {
                    List<string> nameList = new List<string>() { "" };
                    List<double> rowsList = new List<double>() { rows[i] };
                    List<double> columnsList = new List<double>() { columns[i] };
                    List<double> anglesList = new List<double>() { angles[i] };
                    List<double> scaledsList = new List<double>() { scaleds[i] };
                    List<double> scoresList = new List<double>() { scores[i] };
                    foreach (var item in modelOthers[modelResults[i]])
                    {
                        HTuple Row, Column, Angle, Scaled, Score;
                        //models[item].FindShapeModel(hImage, -0.2, 0.4, 0.7, 1, 0.9, "least_squares", 0, 0.9, out Row, out Column, out Angle, out Score);
                        item.Value.FindScaledShapeModel(hImage, -0.2, 0.4, scaleMin, scaleMax, 0.7, 1, 0.9, "least_squares_high", 0, 0.9, out Row, out Column, out Angle, out Scaled, out Score);
                        if (Score.Length != 0 && Score.D >= charModels[modelResults[i]].ModelScore)
                        {
                            nameList.Add(item.Key);
                            rowsList.Add(Row.D);
                            columnsList.Add(Column.D);
                            anglesList.Add(Angle.D);
                            scaledsList.Add(Scaled.D);
                            scoresList.Add(Score.D);
                        }
                    }
                    if (nameList.Count < 2) { }
                    else if (nameList.Count == 2)
                    {
                        rows[i] = rowsList.Average();
                        columns[i] = columnsList.Average();
                        angles[i] = anglesList.Average();
                        scaleds[i] = scaledsList.Average();
                        scores[i] = scoresList.Average();
                    }
                    else
                    {
                        // 位置取最接近候选外接矩形中心的匹配点，角度、缩放和得分取所有候选均值，减少单个模板的波动。
                        double rowAverage = (rowsList.Max() + rowsList.Min()) / 2;
                        double columnAverage = (columnsList.Max() + columnsList.Min()) / 2;

                        double dd = double.MaxValue;
                        int index = 0;
                        for (int j = 0; j < nameList.Count; j++)
                        {
                            double ndd = Math.Sqrt(Math.Pow(rowsList[j] - rowAverage, 2) + Math.Pow(columnsList[j] - columnAverage, 2));
                            if (ndd < dd)
                            {
                                dd = ndd;
                                index = j;
                            }
                        }
                        rows[i] = rowsList[index];
                        columns[i] = columnsList[index];
                        angles[i] = anglesList.Average();
                        scaleds[i] = scaledsList.Average();
                        scores[i] = scoresList.Average();
                    }
                }
                hImage.Dispose();
            }
            x = new double[count];
            y = new double[count];
            for (int i = 0; i < count; i++)
            {
                if (modelResults[i] != null)
                {
                    if (charModels.ContainsKey(modelResults[i]))
                    {
                        x[i] = rows[i] - _basePoints[i].X + charModels[modelResults[i]].Xoffset;
                        y[i] = columns[i] - _basePoints[i].Y + charModels[modelResults[i]].Yoffset;
                    }
                    else
                    {
                        x[i] = rows[i] - _basePoints[i].X;
                        y[i] = columns[i] - _basePoints[i].Y;
                    }
                }
            }
            intervalX = new double[count - 1];
            intervalY = new double[count - 1];
            for (int i = 0; i < count - 1; i++)
            {
                intervalX[i] = rows[i + 1] - rows[i];
                intervalY[i] = columns[i + 1] - columns[i];
            }
            if (count <= 1)
            {
                levelness = 0;
            }
            else if (count <= 3)
            {
                levelness = rows[0] - rows[count - 1];
            }
            else if (count <= 5)
            {
                levelness = (rows[0] + rows[1]) / 2 - (rows[count - 2] + rows[count - 1]) / 2;
            }
            else
            {
                levelness = (rows[0] + rows[1] + rows[2]) / 3 - (rows[count - 3] + rows[count - 2] + rows[count - 1]) / 3;
            }

            _rows = rows;
            _columns = columns;
            _angles = angles;
            _scaleds = scaleds;
            _modelResults = modelResults;
            return _modelResults;
        }
        /// <summary>
        /// 位置转换后的字符模板区域
        /// </summary>
        public HRegion[] _affRegionBases;//
        public HRegion[] GetRegionsFromXLD(string[] modelResults, Dictionary<string, HShapeModel> models, double[] rows, double[] columns, double[] angles)
        {
            HRegion[] regionsFromXLD = new HRegion[modelResults.Length];
            for (int i = 0; i < modelResults.Length; i++)
            {
                if (modelResults[i] != null)
                {
                    if (models.ContainsKey(modelResults[i]))
                    {
                        HXLDCont xld = models[modelResults[i]].GetShapeModelContours(1);
                        HTuple homMat2D;
                        HOperatorSet.VectorAngleToRigid(0, 0, 0, rows[i], columns[i], angles[i], out homMat2D);
                        HHomMat2D hHomMat2D = new HHomMat2D(homMat2D);
                        HXLDCont xldAff = xld.AffineTransContourXld(hHomMat2D);
                        xld.Dispose();
                        HRegion regionBase = xldAff.GenRegionContourXld("filled");
                        xldAff.Dispose();
                        if (regionBase.CountObj() > 1)
                        {
                            HTuple indices;
                            HOperatorSet.TupleSortIndex(regionBase.Area, out indices);
                            HRegion regionSymm = regionBase[indices[indices.Length - 1] + 1];//最大的
                            for (int j = 2; j <= indices.Length; j++)
                            {
                                HRegion temp = regionSymm.SymmDifference(regionBase[indices[indices.Length - j] + 1]);
                                regionSymm.Dispose();
                                regionBase[indices[indices.Length - j] + 1].Dispose();
                                regionSymm = temp;
                            }
                            regionBase.Dispose();
                            regionBase = regionSymm;
                        }
                        regionsFromXLD[i] = regionBase;
                    }
                }
            }
            if (_affRegionBases != null)
            {
                for (int i = 0; i < _affRegionBases.Length; i++)
                {
                    if (_affRegionBases[i] != null)
                    {
                        _affRegionBases[i].Dispose();
                    }
                }
            }
            _affRegionBases = regionsFromXLD;
            return _affRegionBases;
        }
        public HRegion[] GetAffRegionBases(string[] modelResults, Dictionary<string, HRegion> regionBases, double[] rows, double[] columns, double[] angles, bool anglesEnabled)
        {
            HRegion[] affRegionBase = new HRegion[modelResults.Length];
            for (int i = 0; i < modelResults.Length; i++)
            {
                if (modelResults[i] != null)
                {
                    if (regionBases.ContainsKey(modelResults[i]))
                    {
                        int row1, column1, row2, column2;
                        regionBases[modelResults[i]].SmallestRectangle1(out row1, out column1, out row2, out column2);
                        HTuple homMat2D;
                        if (anglesEnabled)
                        {
                            HOperatorSet.VectorAngleToRigid((row2 - row1) / 2.0, (column2 - column1) / 2.0, 0, rows[i], columns[i], angles[i], out homMat2D);
                        }
                        else
                        {
                            HOperatorSet.VectorAngleToRigid((row2 - row1) / 2.0, (column2 - column1) / 2.0, 0, rows[i], columns[i], 0, out homMat2D);
                        }
                        HHomMat2D hHomMat2D = new HHomMat2D(homMat2D);
                        affRegionBase[i] = regionBases[modelResults[i]].AffineTransRegion(hHomMat2D, "constant");
                    }
                }
            }

            if (_affRegionBases != null)
            {
                for (int i = 0; i < _affRegionBases.Length; i++)
                {
                    if (_affRegionBases[i] != null)
                    {
                        _affRegionBases[i].Dispose();
                    }
                }
            }
            _affRegionBases = affRegionBase;
            return _affRegionBases;
        }

        /// <summary>
        /// 单向均值
        /// </summary>
        /// <param name="image"></param>
        /// <param name="regionBase"></param>
        /// <param name="erosion"></param>
        /// <returns></returns>
        public double[] GetDepths_OneMean(HImage image, HRegion[] regionBase, double erosion, int zeroPlane, double depthScale, int iterations, double targetDepth)
        {
            double[] depths = new double[regionBase.Length];
            //HImage imageMedian = image.MedianImage("circle", 3, "mirrored");
            HTuple hDepth;
            HTuple hDeviation;//方差
            for (int i = 0; i < regionBase.Length; i++)
            {
                if (regionBase[i] != null)
                {
                    HRegion depthRegion = erosion < 0.5 ? regionBase[i].Clone() : regionBase[i].ErosionCircle(erosion);
                    if (depthRegion.Area > 0)
                    {
                        hDepth = depthRegion.Intensity(image, out hDeviation);//均值
                        int count = 1;
                        while (count < iterations && hDepth < zeroPlane + (targetDepth / depthScale))
                        {
                            HImage imageReduceDomain = image.ReduceDomain(depthRegion);
                            depthRegion.Dispose();
                            depthRegion = imageReduceDomain.Threshold(hDepth.D, zeroPlane + targetDepth * 1.5 / depthScale);
                            imageReduceDomain.Dispose();
                            if (depthRegion.Area <= 0) break;
                            hDepth = depthRegion.Intensity(image, out hDeviation);//均值
                            count++;
                        }
                    }
                    else
                    {
                        hDepth = zeroPlane;
                    }
                    depthRegion.Dispose();
                    depths[i] = hDepth.D - zeroPlane;
                }
            }
            //imageMedian.Dispose();
            return depths;
        }
        /// <summary>
        /// 双向均值
        /// </summary>
        /// <param name="image"></param>
        /// <param name="regionBase"></param>
        /// <param name="dilationIn"></param>
        /// <param name="dilationOut"></param>
        /// <param name="erosion"></param>
        /// <returns></returns>
        public double[] GetDepths_TwoMean(HImage image, HRegion[] regionBase, double dilationIn, double dilationOut, double erosion, int zeroPlane, double depthScale, int iterations, double targetDepth)
        {
            double[] depths = new double[regionBase.Length];
            //HImage imageMedian = image.MedianImage("circle", 3, "mirrored");
            HTuple hDeviation;//方差
            for (int i = 0; i < regionBase.Length; i++)
            {
                if (regionBase[i] != null)
                {
                    //腐蚀区域
                    HRegion erosionRegion = erosion < 0.5 ? regionBase[i].Clone() : regionBase[i].ErosionCircle(erosion);
                    HTuple hDepth_L;
                    if (erosionRegion.Area > 0)
                    {
                        hDepth_L = erosionRegion.Intensity(image, out hDeviation);//均值
                        int count_L = 1;
                        while (count_L < iterations && hDepth_L < zeroPlane + (targetDepth / depthScale))
                        {
                            HImage imageReduceDomain = image.ReduceDomain(erosionRegion);
                            erosionRegion.Dispose();
                            erosionRegion = imageReduceDomain.Threshold(hDepth_L.D, zeroPlane + targetDepth * 1.5 / depthScale);
                            imageReduceDomain.Dispose();
                            if (erosionRegion.Area <= 0) break;
                            hDepth_L = erosionRegion.Intensity(image, out hDeviation);//均值
                            count_L++;
                        }
                    }
                    else
                    {
                        hDepth_L = zeroPlane;
                    }
                    erosionRegion.Dispose();

                    //膨胀区域
                    HTuple hDepth_H;
                    if (hDepth_L.D > zeroPlane)
                    {
                        HRegion dilationRegion1 = dilationIn < 0.5 ? regionBase[i].Clone() : regionBase[i].DilationCircle(dilationIn);
                        HRegion dilationRegion2 = dilationOut < 0.5 ? regionBase[i].Clone() : regionBase[i].DilationCircle(dilationOut);
                        HRegion diffRegion = dilationRegion2.Difference(dilationRegion1);
                        dilationRegion1.Dispose();
                        dilationRegion2.Dispose();
                        if (diffRegion.Area > 0)
                        {
                            hDepth_H = diffRegion.Intensity(image, out hDeviation);//均值
                            int count_H = 1;
                            while (count_H < iterations && hDepth_L.D - hDepth_H.D < zeroPlane + (targetDepth / depthScale))
                            {
                                HImage imageReduceDomain = image.ReduceDomain(diffRegion);
                                diffRegion.Dispose();
                                diffRegion = imageReduceDomain.Threshold(zeroPlane * 0.2, hDepth_H.D);
                                imageReduceDomain.Dispose();
                                if (diffRegion.Area <= 0) break;
                                hDepth_H = diffRegion.Intensity(image, out hDeviation);//均值
                                count_H++;
                            }
                        }
                        else
                        {
                            hDepth_H = zeroPlane;
                        }
                        diffRegion.Dispose();
                    }
                    else
                    {
                        hDepth_H = hDepth_L;
                    }

                    depths[i] = hDepth_L.D - hDepth_H.D;
                }
            }
            //imageMedian.Dispose();
            return depths;
        }
        /// <summary>
        /// 单向位值
        /// </summary>
        /// <param name="image"></param>
        /// <param name="regionBase"></param>
        /// <param name="erosion"></param>
        /// <param name="percentL"></param>
        /// <returns></returns>
        public double[] GetDepths_OnePercent(HImage image, HRegion[] regionBase, double erosion, double percentL, int zeroPlane)
        {
            double[] depths = new double[regionBase.Length];
            //HImage imageMedian = image.MedianImage("circle", 3, "mirrored");
            HTuple hDepth;
            HTuple hDeviation;//方差
            for (int i = 0; i < regionBase.Length; i++)
            {
                if (regionBase[i] != null)
                {
                    //腐蚀区域
                    HRegion erosionRegion = erosion < 0.5 ? regionBase[i].Clone() : regionBase[i].ErosionCircle(erosion);
                    if (erosionRegion.Area > 0)
                    {
                        erosionRegion.MinMaxGray(image, percentL, out double min, out double max, out double range);
                        HImage imageReduceDomain = image.ReduceDomain(erosionRegion);
                        erosionRegion.Dispose();
                        HRegion depthRegion = imageReduceDomain.Threshold(min, max);
                        imageReduceDomain.Dispose();
                        hDepth = depthRegion.Intensity(image, out hDeviation);//均值                                                                       
                        depthRegion.Dispose();
                    }
                    else
                    {
                        hDepth = zeroPlane;
                    }

                    depths[i] = hDepth - zeroPlane;
                }
            }
            //imageMedian.Dispose();
            return depths;
        }
        /// <summary>
        /// 双向位值
        /// </summary>
        /// <param name="image"></param>
        /// <param name="regionBase"></param>
        /// <param name="dilationIn"></param>
        /// <param name="dilationOut"></param>
        /// <param name="percentH"></param>
        /// <param name="erosion"></param>
        /// <param name="percentL"></param>
        /// <returns></returns>
        public double[] GetDepths_TwoPercent(HImage image, HRegion[] regionBase, double dilationIn, double dilationOut, double percentH, double erosion, double percentL, int zeroPlane)
        {
            double[] depths = new double[regionBase.Length];
            //HImage imageMedian = image.MedianImage("circle", 3, "mirrored");
            HTuple hDeviation;
            for (int i = 0; i < regionBase.Length; i++)
            {
                if (regionBase[i] != null)
                {
                    //膨胀区域
                    HRegion dilationRegion1 = dilationIn < 0.5 ? regionBase[i].Clone() : regionBase[i].DilationCircle(dilationIn);
                    HRegion dilationRegion2 = dilationOut < 0.5 ? regionBase[i].Clone() : regionBase[i].DilationCircle(dilationOut);
                    HRegion diffRegion = dilationRegion2.Difference(dilationRegion1);
                    dilationRegion1.Dispose();
                    dilationRegion2.Dispose();

                    HTuple hDepth_H;
                    if (diffRegion.Area > 0)
                    {
                        double min, max, range;
                        diffRegion.MinMaxGray(image, percentH, out min, out max, out range);
                        HImage imageReduceDomain_H = image.ReduceDomain(diffRegion);
                        diffRegion.Dispose();
                        HRegion depthRegion_H = imageReduceDomain_H.Threshold(min, max);
                        imageReduceDomain_H.Dispose();
                        hDepth_H = depthRegion_H.Intensity(image, out hDeviation);//均值                                                                       
                        depthRegion_H.Dispose();
                    }
                    else
                    {
                        hDepth_H = zeroPlane;
                    }

                    //腐蚀区域
                    HRegion erosionRegion = erosion < 0.5 ? regionBase[i].Clone() : regionBase[i].ErosionCircle(erosion);
                    HTuple hDepth_L;
                    if (erosionRegion.Area > 0)
                    {
                        double min, max, range;
                        erosionRegion.MinMaxGray(image, percentL, out min, out max, out range);
                        HImage imageReduceDomain_L = image.ReduceDomain(erosionRegion);
                        erosionRegion.Dispose();
                        HRegion depthRegion_L = imageReduceDomain_L.Threshold(min, max);
                        imageReduceDomain_L.Dispose();
                        hDepth_L = depthRegion_L.Intensity(image, out hDeviation);//均值                               
                        depthRegion_L.Dispose();
                    }
                    else
                    {
                        hDepth_L = hDepth_H;
                    }

                    depths[i] = hDepth_L.D - hDepth_H.D;
                }
            }
            //imageMedian.Dispose();
            return depths;
        }

        /// <summary>
        /// 用于检测缺陷的区域
        /// </summary>
        public HRegion[] _regions_Defect;//
        public HRegion[] ImageExtractDefect(HImage hImage, HRegion[] extractRectangle, double min, double max, double closing, double 填充面积)
        {
            HRegion hRegion = hImage.Threshold(min, max);
            HRegion hRegionClosing;
            if (closing < 0.5)
            {
                hRegionClosing = hRegion.Clone();
            }
            else
            {
                hRegionClosing = hRegion.ClosingCircle(closing);
            }
            HRegion hRegionFillUp = hRegionClosing.FillUpShape("area", 1, 填充面积);
            HRegion hRegionConnection = hRegionFillUp.Connection();
            HRegion hRegionSelect = hRegionConnection.SelectShape("area", "and", 20, 10000000);
            HRegion hRegionUnion = hRegionSelect.Union1();

            HRegion[] regions = new HRegion[extractRectangle.Length];
            for (int i = 0; i < extractRectangle.Length; i++)
            {
                regions[i] = extractRectangle[i].Intersection(hRegionUnion);
            }

            hRegion.Dispose();
            hRegionClosing.Dispose();
            hRegionFillUp.Dispose();
            hRegionConnection.Dispose();
            hRegionSelect.Dispose();
            hRegionUnion.Dispose();

            if (_regions_Defect != null)
            {
                for (int i = 0; i < _regions_Defect.Length; i++)
                {
                    if (_regions_Defect[i] != null)
                    {
                        _regions_Defect[i].Dispose();
                    }
                }
            }
            _regions_Defect = regions;

            return regions;
        }
        public HRegion[] ImageExtractDefectOther(HImage hImage, HRegion[] extractRectangle, double min, double otherMin, double max, double closing, double 填充面积)
        {
            HRegion hRegion = hImage.Threshold(min, max);
            HRegion hRegionClosing;
            if (closing < 0.5)
            {
                hRegionClosing = hRegion.Clone();
            }
            else
            {
                hRegionClosing = hRegion.ClosingCircle(closing);
            }
            HRegion hRegionFillUp = hRegionClosing.FillUpShape("area", 1, 填充面积);
            HRegion hRegionConnection = hRegionFillUp.Connection();
            HRegion hRegionSelect = hRegionConnection.SelectShape("area", "and", 20, 10000000);
            HRegion hRegionUnion = hRegionSelect.Union1();

            HRegion hRegionOther = hImage.Threshold(otherMin, max);
            HRegion hRegionClosingOther;
            if (closing < 0.5)
            {
                hRegionClosingOther = hRegionOther.Clone();
            }
            else
            {
                hRegionClosingOther = hRegionOther.ClosingCircle(closing);
            }
            HRegion hRegionFillUpOther = hRegionClosingOther.FillUpShape("area", 1, 填充面积);
            HRegion hRegionConnectionOther = hRegionFillUpOther.Connection();
            HRegion hRegionSelectOther = hRegionConnectionOther.SelectShape("area", "and", 20, 10000000);
            HRegion hRegionUnionOther = hRegionSelectOther.Union1();

            HRegion[] regions = new HRegion[extractRectangle.Length];
            for (int i = 0; i < extractRectangle.Length; i++)
            {
                if (i == 0 || i == extractRectangle.Length - 1)
                {
                    regions[i] = extractRectangle[i].Intersection(hRegionUnionOther);
                }
                else
                {
                    regions[i] = extractRectangle[i].Intersection(hRegionUnion);
                }
            }

            hRegion.Dispose();
            hRegionClosing.Dispose();
            hRegionFillUp.Dispose();
            hRegionConnection.Dispose();
            hRegionSelect.Dispose();
            hRegionUnion.Dispose();
            hRegionOther.Dispose();
            hRegionClosingOther.Dispose();
            hRegionFillUpOther.Dispose();
            hRegionConnectionOther.Dispose();
            hRegionSelectOther.Dispose();
            hRegionUnionOther.Dispose();

            if (_regions_Defect != null)
            {
                for (int i = 0; i < _regions_Defect.Length; i++)
                {
                    if (_regions_Defect[i] != null)
                    {
                        _regions_Defect[i].Dispose();
                    }
                }
            }
            _regions_Defect = regions;

            return regions;
        }
        public HRegion[] ImageExtractDynDefect(HImage hImage, HRegion[] extractRectangle, int 均值大小, double 差异阈值, double closing, double 填充面积)
        {
            HImage hImageMean;
            if (均值大小 < 1)
            {
                hImageMean = hImage.MeanImage(1, 1);
            }
            else
            {
                hImageMean = hImage.MeanImage(均值大小, 均值大小);
            }
            HRegion hRegion = hImage.DynThreshold(hImageMean, 差异阈值, "not_equal");
            HRegion hRegionClosing;
            if (closing < 0.5)
            {
                hRegionClosing = hRegion.Clone();
            }
            else
            {
                hRegionClosing = hRegion.ClosingCircle(closing);
            }
            HRegion hRegionFillUp = hRegionClosing.FillUpShape("area", 1, 填充面积);
            HRegion hRegionConnection = hRegionFillUp.Connection();
            HRegion hRegionSelect = hRegionConnection.SelectShape("area", "and", 20, 10000000);
            HRegion hRegionUnion = hRegionSelect.Union1();

            HRegion[] regions = new HRegion[extractRectangle.Length];
            for (int i = 0; i < extractRectangle.Length; i++)
            {
                regions[i] = extractRectangle[i].Intersection(hRegionUnion);
            }

            hImageMean.Dispose();
            hRegion.Dispose();
            hRegionClosing.Dispose();
            hRegionFillUp.Dispose();
            hRegionConnection.Dispose();
            hRegionSelect.Dispose();
            hRegionUnion.Dispose();

            if (_regions_Defect != null)
            {
                for (int i = 0; i < _regions_Defect.Length; i++)
                {
                    if (_regions_Defect[i] != null)
                    {
                        _regions_Defect[i].Dispose();
                    }
                }
            }
            _regions_Defect = regions;

            return regions;
        }


        public HRegion[] ImageExtractDefectAlone(HImage hImage, HRegion[] extractRectangle, string[] CharVal, List<string> charKey, List<int> charListMin, double max, double closing, double 填充面积)
        {
             HRegion[] regions = new HRegion[extractRectangle.Length];

            for (int i = 0; i < extractRectangle.Length; i++)
            {
                //如果检测结果不在参数列表内，则区域为空
                int charID = charKey.IndexOf(CharVal[i]);
                if (charID < 0 || charID >= charListMin.Count)
                {
                    regions[i] = null;
                    continue;
                }
                double min = charListMin[charID];

                HRegion hRegion = hImage.Threshold(min, max);
                HRegion hRegionClosing;
                if (closing < 0.5)
                {
                    hRegionClosing = hRegion.Clone();
                }
                else
                {
                    hRegionClosing = hRegion.ClosingCircle(closing);
                }
                HRegion hRegionFillUp = hRegionClosing.FillUpShape("area", 1, 填充面积);
                HRegion hRegionConnection = hRegionFillUp.Connection();
                HRegion hRegionSelect = hRegionConnection.SelectShape("area", "and", 20, 10000000);
                HRegion hRegionUnion = hRegionSelect.Union1();


                regions[i] = extractRectangle[i].Intersection(hRegionUnion);

                hRegion.Dispose();
                hRegionClosing.Dispose();
                hRegionFillUp.Dispose();
                hRegionConnection.Dispose();
                hRegionSelect.Dispose();
            }

            if (_regions_Defect != null)
            {
                for (int i = 0; i < _regions_Defect.Length; i++)
                {
                    if (_regions_Defect[i] != null)
                    {
                        _regions_Defect[i].Dispose();
                    }
                }
            }
            _regions_Defect = regions;

            return regions;
        }


        public bool[] _defectResults;
        /// <summary>
        /// 缺陷区域
        /// </summary>
        public HRegion[] _regionDefects;//
        public bool[] DoDefect(HRegion[] regions, HRegion[] regionBase, double opening, double area, out HRegion[] regionDefects, bool bUpData)
        {
            regionDefects = new HRegion[regionBase.Length];
            bool[] defectResults = new bool[regionBase.Length];
            for (int i = 0; i < regionBase.Length; i++)
            {
                if (regionBase[i] != null)
                {
                    HRegion regionSymmDiff = regionBase[i].SymmDifference(regions[i]);
                    regionDefects[i] = opening < 0.5 ? regionSymmDiff.Clone() : regionSymmDiff.OpeningCircle(opening);
                    regionSymmDiff.Dispose();
                    defectResults[i] = regionDefects[i].Area.D < area;
                }
            }
            if (bUpData)
            {
                if (_regionDefects != null)
                {
                    for (int i = 0; i < _regionDefects.Length; i++)
                    {
                        if (_regionDefects[i] != null)
                        {
                            _regionDefects[i].Dispose();
                        }
                    }
                }
                _regionDefects = regionDefects;
            }
            _defectResults = defectResults;
            return _defectResults;
        }
        public bool[] DoDefectOther(HRegion[] regions, HRegion[] regionBase, double opening, double area, double otherOpening, double otherArea, out HRegion[] regionDefects, bool bUpData)
        {
            regionDefects = new HRegion[regionBase.Length];
            bool[] defectResults = new bool[regionBase.Length];
            for (int i = 0; i < regionBase.Length; i++)
            {
                if (regionBase[i] != null)
                {
                    if (i == 0 || i == regionBase.Length - 1)
                    {
                        HRegion regionSymmDiff = regionBase[i].SymmDifference(regions[i]);
                        regionDefects[i] = otherOpening < 0.5 ? regionSymmDiff.Clone() : regionSymmDiff.OpeningCircle(otherOpening);
                        regionSymmDiff.Dispose();
                        defectResults[i] = regionDefects[i].Area.D < otherArea;
                    }
                    else
                    {
                        HRegion regionSymmDiff = regionBase[i].SymmDifference(regions[i]);
                        regionDefects[i] = opening < 0.5 ? regionSymmDiff.Clone() : regionSymmDiff.OpeningCircle(opening);
                        regionSymmDiff.Dispose();
                        defectResults[i] = regionDefects[i].Area.D < area;
                    }
                }
            }
            if (bUpData)
            {
                if (_regionDefects != null)
                {
                    for (int i = 0; i < _regionDefects.Length; i++)
                    {
                        if (_regionDefects[i] != null)
                        {
                            _regionDefects[i].Dispose();
                        }
                    }
                }
                _regionDefects = regionDefects;
            }
            _defectResults = defectResults;
            return _defectResults;
        }

        public bool[] DoDefectAlone(HRegion[] regions, HRegion[] regionBase, string[] CharVal, List<string> charKey, List<double> charListOpening, List<double> charListArea,
            out HRegion[] regionDefects, bool bUpData)
        {
            regionDefects = new HRegion[regionBase.Length];
            bool[] defectResults = new bool[regionBase.Length];
            for (int i = 0; i < regionBase.Length; i++)
            {
                if (regionBase[i] != null)
                {
                    //如果检测结果不在参数列表内，则区域为空
                    int charID = charKey.IndexOf(CharVal[i]);
                    if (charID < 0 || charID >= charListOpening.Count)
                    {
                        defectResults[i] = false;
                        continue;
                    }
                    double opening = charListOpening[charID];
                    double area = charListArea[charID];


                    HRegion regionSymmDiff = regionBase[i].SymmDifference(regions[i]);
                    regionDefects[i] = opening < 0.5 ? regionSymmDiff.Clone() : regionSymmDiff.OpeningCircle(opening);
                    regionSymmDiff.Dispose();
                    defectResults[i] = regionDefects[i].Area.D < area;

                }
            }
            if (bUpData)
            {
                if (_regionDefects != null)
                {
                    for (int i = 0; i < _regionDefects.Length; i++)
                    {
                        if (_regionDefects[i] != null)
                        {
                            _regionDefects[i].Dispose();
                        }
                    }
                }
                _regionDefects = regionDefects;
            }
            _defectResults = defectResults;
            return _defectResults;
        }

        /// <summary>
        /// 各套参数下的缺陷区域
        /// </summary>
        public Dictionary<string, HRegion[]> _regionDefectsDictionary;//
        public void DoAllDefects(HImage imageAdjust, HRegion[] rectangles, string[] modelResults, double[] rows, double[] columns, double[] angles, Setting set, out Dictionary<string, HRegion[]> regionDefects, out Dictionary<string, bool[]> defectResults)
        {
            defectResults = new Dictionary<string, bool[]>();
            regionDefects = new Dictionary<string, HRegion[]>();
            foreach (var item in set.Defects.Keys)
            {
                if (set.Defects[item].generalDefect.enabled)
                {
                    //获取计算缺陷的区域
                    HRegion[] regionBases = GetAffRegionBases(modelResults, set.Defects[item].Regions, rows, columns, angles, set.Defects[item].generalDefect.enabledAngle);

                    bool[] defectResult; HRegion[] regionDefect;
                    if (!set.Defects[item].generalDefect.动态阈值)
                    {
                        if (set.Defects[item].generalDefect.aloneParam)
                        {
                            HRegion[] regionNow = ImageExtractDefectAlone(imageAdjust, rectangles, modelResults, set.Defects[item].generalDefect.ocrKey, set.Defects[item].generalDefect.aloneCharGray, set.gSet.max, set.Defects[item].generalDefect.closing, set.Defects[item].generalDefect.填充面积);
                            defectResult = DoDefectAlone(regionNow, regionBases, modelResults, set.Defects[item].generalDefect.ocrKey, set.Defects[item].generalDefect.aloneCharOpening, set.Defects[item].generalDefect.aloneCharArea, out regionDefect, false);
                        }
                        else
                        {
                        if (set.Defects[item].generalDefect.otherParam)
                        {
                            HRegion[] regionNow = ImageExtractDefectOther(imageAdjust, rectangles, set.Defects[item].generalDefect.gray, set.Defects[item].generalDefect.otherGray, set.gSet.max, set.Defects[item].generalDefect.closing, set.Defects[item].generalDefect.填充面积);
                            defectResult = DoDefectOther(regionNow, regionBases, set.Defects[item].generalDefect.opening, set.Defects[item].generalDefect.area, set.Defects[item].generalDefect.otherOpening, set.Defects[item].generalDefect.otherArea, out regionDefect, false);
                        }
                        else
                        {
                            HRegion[] regionNow = ImageExtractDefect(imageAdjust, rectangles, set.Defects[item].generalDefect.gray, set.gSet.max, set.Defects[item].generalDefect.closing, set.Defects[item].generalDefect.填充面积);
                            defectResult = DoDefect(regionNow, regionBases, set.Defects[item].generalDefect.opening, set.Defects[item].generalDefect.area, out regionDefect, false);
                        }
                    }

                    }
                    else
                    {
                        HRegion[] regionNow = ImageExtractDynDefect(imageAdjust, rectangles, set.Defects[item].generalDefect.均值大小, set.Defects[item].generalDefect.差异阈值, set.Defects[item].generalDefect.closing, set.Defects[item].generalDefect.填充面积);

                        if (set.Defects[item].generalDefect.aloneParam)
                        {
                            defectResult = DoDefectAlone(regionNow, regionBases, modelResults, set.Defects[item].generalDefect.ocrKey, set.Defects[item].generalDefect.aloneCharOpening, set.Defects[item].generalDefect.aloneCharArea, out regionDefect, false);
                        }
                        else
                        {
                        if (set.Defects[item].generalDefect.otherParam)
                        {
                            defectResult = DoDefectOther(regionNow, regionBases, set.Defects[item].generalDefect.opening, set.Defects[item].generalDefect.area, set.Defects[item].generalDefect.otherOpening, set.Defects[item].generalDefect.otherArea, out regionDefect, false);
                        }
                        else
                        {
                            defectResult = DoDefect(regionNow, regionBases, set.Defects[item].generalDefect.opening, set.Defects[item].generalDefect.area, out regionDefect, false);
                        }
                    }

                    }
                    defectResults.Add(item, defectResult);
                    regionDefects.Add(item, regionDefect);
                }
            }
            if (_regionDefectsDictionary != null)
            {
                foreach (var items in _regionDefectsDictionary.Values)
                {
                    if (items != null)
                    {
                        foreach (var item in items)
                        {
                            item?.Dispose();
                        }
                    }
                }
            }
            _regionDefectsDictionary = regionDefects;
        }

        /// <summary>
        /// 槽宽检测图像
        /// </summary>
        public HImage _widthImage = null;
        public HImage GetWidthImage(HImage hImage, HRegion[] hRegions)
        {
            HImage Image = hImage.Clone();
            foreach (var item in hRegions)
            {
                HImage ImageTemp = Image.PaintRegion(item, 60000.0, "fill");
                Image.Dispose();
                Image = ImageTemp;
            }
            _widthImage?.Dispose();
            _widthImage = Image;
            return Image;
        }
        public HXLDCont AffineTransContourXld(double row, double column, double angle, HXLDCont HXLDCont)
        {
            HHomMat2D hHomMat2D = new HHomMat2D();
            hHomMat2D.VectorAngleToRigid(0, 0, 0, row, column, angle);
            return HXLDCont.AffineTransContourXld(hHomMat2D);
        }
        public Dictionary<string, HXLDCont> AffineTransContourXld(double row, double column, double angle, Dictionary<string, HXLDCont> HXLDConts)
        {
            Dictionary<string, HXLDCont> affXLDCont = new Dictionary<string, HXLDCont>();
            foreach (var item in HXLDConts.Keys)
            {
                affXLDCont.Add(item, AffineTransContourXld(row, column, angle, HXLDConts[item]));
            }
            return affXLDCont;
        }
        public Dictionary<string, Dictionary<string, HXLDCont>> AffineTransContourXlds(string[] charNames, double[] rows, double[] columns, double[] angles, Dictionary<string, Width> Widths)
        {
            Dictionary<string, Dictionary<string, HXLDCont>> affXLDConts = new Dictionary<string, Dictionary<string, HXLDCont>>();
            for (int i = 0; i < charNames.Length; i++)
            {
                affXLDConts.Add(charNames[i], AffineTransContourXld(rows[i], columns[i], angles[i], Widths[charNames[i]].HXLDConts));
            }
            return affXLDConts;
        }
        public void RunXLD(HImage hImage, HXLDCont hXLDCont, int step, int halfLength, int halfWidth, int threshold, double xScale, double yScale, double 截面深度, double 锥度, out WidthInform inform)
        {
            hXLDCont.GetContourXld(out HTuple rows, out HTuple columns);
            HTuple angles = new HTuple();
            if (rows.Length >= 5)
            {
                angles = hXLDCont.GetContourAngleXld("abs", "range", 1);
            }
            else if (rows.Length >= 2)
            {
                //自己求角度
                double[] phi = new double[rows.Length];
                HOperatorSet.LineOrientation(rows[0], columns[0], rows[1], columns[1], out HTuple angle0);
                phi[0] = angle0.D;
                for (int i = 1; i < phi.Length - 1; i++)
                {
                    HXLDCont XLDCont = new HXLDCont(new HTuple(rows[i - 1].D, rows[i].D, rows[i + 1].D), new HTuple(columns[i - 1].D, columns[i].D, columns[i + 1].D));
                    XLDCont.FitLineContourXld("regression", -1, 0, 2, 2, out double rowBegin, out double colBegin, out double rowEnd, out double colEnd, out double nr, out double nc, out double dist);
                    XLDCont.Dispose();
                    HOperatorSet.LineOrientation(rowBegin, colBegin, rowEnd, colEnd, out HTuple angle);
                    phi[i] = angle.D;
                }
                HOperatorSet.LineOrientation(rows[phi.Length - 2], columns[phi.Length - 2], rows[phi.Length - 1], columns[phi.Length - 1], out HTuple angle9);
                phi[phi.Length - 1] = angle9.D;
                angles = new HTuple(phi);
            }

            int count = angles.Length;
            hImage.GetImageSize(out int imageWidth, out int imageHeight);
            int num = (count + step - 1) / step;
            inform = new WidthInform(num);
            for (int i = 0; i < num; i++)
            {
                int index = i * step + (count + step - 1) % step / 2;
                HMeasure hMeasure = new HMeasure(rows[index], columns[index], angles[index].D - 1.57, halfLength, halfWidth, imageWidth, imageHeight, "nearest_neighbor");
                hMeasure.MeasurePos(hImage, 1, threshold, "positive", "first", out HTuple rowEdge1, out HTuple columnEdge1, out HTuple amplitude1, out HTuple distance1);
                hMeasure.MeasurePos(hImage, 1, threshold, "negative", "last", out HTuple rowEdge2, out HTuple columnEdge2, out HTuple amplitude2, out HTuple distance2);
                hMeasure.Dispose();
                double d = -1;
                if (rowEdge1.Length > 0 && rowEdge2.Length > 0)
                {
                    double x = (rowEdge2.D - rowEdge1.D) * xScale;
                    double y = (columnEdge2.D - columnEdge1.D) * yScale;
                    d = Math.Round(Math.Sqrt(x * x + y * y), 2);
                    double 补偿 = 2 * 截面深度 * Math.Tan(锥度 / 180 * Math.PI);
                    d = Math.Round(d + 补偿, 2);
                    inform.rowEdge1[i] = rowEdge1.D;
                    inform.columnEdge1[i] = columnEdge1.D;
                    inform.rowEdge2[i] = rowEdge2.D;
                    inform.columnEdge2[i] = columnEdge2.D;
                }
                inform.row[i] = rows[index];
                inform.column[i] = columns[index];
                inform.angle[i] = angles[index].D - 1.57;
                inform.width[i] = d;
                inform.halfLength[i] = halfLength;
                inform.halfWidth[i] = halfWidth;
            }
        }
        public double[] GetWidths(HImage widthImage, string[] modelResults, double[] rows, double[] columns, double[] angles, Dictionary<string, Width> Widths, double xScale, double yScale, double 截面深度, double 锥度, out WidthInform[] informs, out double[] widthMins, out double[] widthMaxs)
        {
            double[] widthAvgs = new double[modelResults.Length];
            widthMins = new double[modelResults.Length];
            widthMaxs = new double[modelResults.Length];
            informs = new WidthInform[modelResults.Length];
            for (int i = 0; i < modelResults.Length; i++)
            {
                if (Widths.ContainsKey(modelResults[i]))
                {
                    WidthInform inform = new WidthInform(0);
                    Dictionary<string, HXLDCont> hXLDConts = AffineTransContourXld(rows[i], columns[i], angles[i], Widths[modelResults[i]].HXLDConts);
                    foreach (var item in hXLDConts.Keys)
                    {
                        GeneralWidth generalWidth = Widths[modelResults[i]].generalWidth[item];
                        RunXLD(widthImage, hXLDConts[item], generalWidth.step, generalWidth.halfLength, generalWidth.halfWidth, generalWidth.threshold, xScale, yScale, 截面深度, 锥度, out WidthInform inform0);
                        inform.Add(inform0);
                    }

                    var Iwidths = inform.width.SkipWhile(n => n == -1);
                    //平均数
                    if (Iwidths.Count() > 0)
                    {
                        widthAvgs[i] = Iwidths.Average();
                    }
                    else
                    {
                        widthAvgs[i] = 0;
                    }
                    //最大最小
                    int skipMin = Widths[modelResults[i]].skip.skipMinCount;
                    int skipMax = Widths[modelResults[i]].skip.skipMaxCount;
                    int half = Iwidths.Count() / 2;
                    if (skipMin > half)//限制不超一半
                    {
                        skipMin = half;
                    }
                    if (skipMax > half)
                    {
                        skipMax = half;
                    }
                    widthMins[i] = Iwidths.OrderBy(n => n).ToArray()[skipMin];
                    widthMaxs[i] = Iwidths.OrderByDescending(n => n).ToArray()[skipMax];

                    informs[i] = inform;
                }
            }
            return widthAvgs;
        }
        public void ShowWidthInforms(HWindow HalconWindow, WidthInform inform, double widthMin, double widthMax)
        {
            if (inform != null)
            {
                for (int i = 0; i < inform.Length; i++)
                {
                    if (inform.width[i] < widthMin || inform.width[i] > widthMax)
                    {
                        //显示
                        HalconWindow.SetColor("blue");
                        //HOperatorSet.SetColor(hv_WindowHandle, informs[i].bResult ? "green" : "red");
                        HOperatorSet.GenRectangle2ContourXld(out HObject rectangle, inform.row[i], inform.column[i], inform.angle[i], inform.halfLength[i], inform.halfWidth[i]);
                        HalconWindow.DispObj(rectangle);
                        rectangle.Dispose();
                        if (inform.width[i] != -1)
                        {
                            HalconWindow.SetColor("yellow");
                            HOperatorSet.GenCrossContourXld(out HObject cross1, inform.rowEdge1[i], inform.columnEdge1[i], 20, inform.angle[i] + 0.78);
                            HalconWindow.DispObj(cross1);
                            cross1.Dispose();
                            HOperatorSet.GenCrossContourXld(out HObject cross2, inform.rowEdge2[i], inform.columnEdge2[i], 20, inform.angle[i] + 0.78);
                            HalconWindow.DispObj(cross2);
                            cross2.Dispose();

                            HalconWindow.SetColor("red");
                            HalconWindow.SetTposition((int)inform.row[i], (int)inform.column[i]);
                            //HOperatorSet.SetFont(hv_WindowHandle, "-Times New Roman-Normal-28-");
                            HalconWindow.SetFont("-Arial-9-5-");
                            //HOperatorSet.SetFont(hv_WindowHandle, "-fixed-9-5-");
                            HalconWindow.WriteString(inform.width[i].ToString("0.00"));
                        }
                    }
                }
            }
        }

        public void RunXLD(HImage hImage, HXLDCont hXLDCont, int step, int halfLength, int halfWidth, double percentH, double percentL, double k, double b, KB kb, double depthScale, out DepthInform inform)
        {
            hXLDCont.GetContourXld(out HTuple rows, out HTuple columns);
            HTuple angles = new HTuple();
            if (rows.Length >= 5)
            {
                angles = hXLDCont.GetContourAngleXld("abs", "range", 1);
            }
            else if (rows.Length >= 2)
            {
                //自己求角度
                double[] phi = new double[rows.Length];
                HOperatorSet.LineOrientation(rows[0], columns[0], rows[1], columns[1], out HTuple angle0);
                phi[0] = angle0.D;
                for (int i = 1; i < phi.Length - 1; i++)
                {
                    HXLDCont XLDCont = new HXLDCont(new HTuple(rows[i - 1].D, rows[i].D, rows[i + 1].D), new HTuple(columns[i - 1].D, columns[i].D, columns[i + 1].D));
                    XLDCont.FitLineContourXld("regression", -1, 0, 2, 2, out double rowBegin, out double colBegin, out double rowEnd, out double colEnd, out double nr, out double nc, out double dist);
                    XLDCont.Dispose();
                    HOperatorSet.LineOrientation(rowBegin, colBegin, rowEnd, colEnd, out HTuple angle);
                    phi[i] = angle.D;
                }
                HOperatorSet.LineOrientation(rows[phi.Length - 2], columns[phi.Length - 2], rows[phi.Length - 1], columns[phi.Length - 1], out HTuple angle9);
                phi[phi.Length - 1] = angle9.D;
                angles = new HTuple(phi);
            }

            int count = angles.Length;
            hImage.GetImageSize(out int imageWidth, out int imageHeight);
            int num = (count + step - 1) / step;
            inform = new DepthInform(num);
            for (int i = 0; i < num; i++)
            {
                int index = i * step + (count + step - 1) % step / 2;

                HRegion hRegion = new HRegion();
                hRegion.GenRectangle2(rows[index], columns[index], angles[index].D - 1.57, halfLength, halfWidth);
                hRegion.MinMaxGray(hImage, percentH, out double minH, out double maxH, out double rangeH);
                hRegion.MinMaxGray(hImage, percentL, out double minL, out double maxL, out double rangeL);
                hRegion.Dispose();

                double d = Math.Round(((maxL - minH) * depthScale * k + b) * kb.k + kb.b, 2);

                inform.row[i] = rows[index];
                inform.column[i] = columns[index];
                inform.angle[i] = angles[index].D - 1.57;
                inform.depth[i] = d;
                inform.halfLength[i] = halfLength;
                inform.halfWidth[i] = halfWidth;
            }
        }
        public double[] GetDepths(HImage depthImage, string[] modelResults, double[] rows, double[] columns, double[] angles, Dictionary<string, Depth> Depths, Dictionary<int, KB> Depths固定位置补偿, double depthScale, double depthsMin, double depthsMax, out DepthInform[] informs, out double[] depthMins, out double[] depthMaxs)
        {
            double[] depthAvgs = new double[modelResults.Length];
            depthMins = new double[modelResults.Length];
            depthMaxs = new double[modelResults.Length];
            informs = new DepthInform[modelResults.Length];
            for (int i = 0; i < modelResults.Length; i++)
            {
                if (Depths.ContainsKey(modelResults[i]))
                {
                    DepthInform inform = new DepthInform(0);
                    Dictionary<string, HXLDCont> hXLDConts = AffineTransContourXld(rows[i], columns[i], angles[i], Depths[modelResults[i]].HXLDConts);
                    foreach (var item in hXLDConts.Keys)
                    {
                        GeneralDepth generalDepth = Depths[modelResults[i]].generalDepth[item];
                        KB kb = Depths固定位置补偿.ContainsKey(i) ? Depths固定位置补偿[i] : new KB(i);
                        RunXLD(depthImage, hXLDConts[item], generalDepth.step, generalDepth.halfLength, generalDepth.halfWidth, generalDepth.percentH, generalDepth.percentL, generalDepth.k, generalDepth.b, kb, depthScale, out DepthInform inform0);
                        inform.Add(inform0);
                    }

                    var Idepths = inform.depth.SkipWhile(n => n == 0);
                    //平均数
                    if (Idepths.Count() > 0)
                    {
                        depthAvgs[i] = Idepths.Average();
                    }
                    else
                    {
                        depthAvgs[i] = 0;
                    }
                    //最大最小
                    int skipMin = Depths[modelResults[i]].skip.skipMinCount;
                    int skipMax = Depths[modelResults[i]].skip.skipMaxCount;
                    int half = (Idepths.Count() - 1) / 2;
                    if (skipMin > half)//限制不超一半
                    {
                        skipMin = half;
                    }
                    if (skipMax > half)
                    {
                        skipMax = half;
                    }
                    depthMins[i] = Idepths.OrderBy(n => n).ToArray()[skipMin];
                    depthMaxs[i] = Idepths.OrderByDescending(n => n).ToArray()[skipMax];
                    if (depthMins[i] < depthsMin)
                    {
                        depthMins[i] = Idepths.Min();
                    }
                    if (depthMaxs[i] > depthsMax)
                    {
                        depthMaxs[i] = Idepths.Max();
                    }
                    informs[i] = inform;
                }
            }
            return depthAvgs;
        }
        public void ShowDepthInforms(HWindow HalconWindow, DepthInform inform, double depthMin, double depthMax)
        {
            if (inform != null)
            {
                for (int i = 0; i < inform.Length; i++)
                {
                    if (inform.depth[i] < depthMin || inform.depth[i] > depthMax)
                    {
                        //显示
                        HalconWindow.SetColor("blue");
                        //HOperatorSet.SetColor(hv_WindowHandle, informs[i].bResult ? "green" : "red");
                        HOperatorSet.GenRectangle2ContourXld(out HObject rectangle, inform.row[i], inform.column[i], inform.angle[i], inform.halfLength[i], inform.halfWidth[i]);
                        HalconWindow.DispObj(rectangle);
                        rectangle.Dispose();
                        if (inform.depth[i] != -1)
                        {

                            HalconWindow.SetColor("red");
                            HalconWindow.SetTposition((int)inform.row[i], (int)inform.column[i]);
                            //HOperatorSet.SetFont(hv_WindowHandle, "-Times New Roman-Normal-28-");
                            HalconWindow.SetFont("-Arial-9-5-");
                            //HOperatorSet.SetFont(hv_WindowHandle, "-fixed-9-5-");
                            HalconWindow.WriteString(inform.depth[i].ToString("0.00"));
                        }
                    }
                }
            }
        }

        public int[] 自动直线坐标 = null;
        public int[] 自动定位矫正(HImage image, HShapeModel hShapeModel, int 定位矫正半宽)
        {
            double[] 自动定位坐标 = FindLocation(image, hShapeModel);
            if (自动定位坐标 != null && 自动定位坐标.Length == 4)
            {
                double RowFirst定位矫正 = 自动定位坐标[0];
                double ColumnFirst定位矫正 = 自动定位坐标[1];
                double RowLast定位矫正 = 自动定位坐标[2];
                double ColumnLast定位矫正 = 自动定位坐标[3];

                int halfWidth = 定位矫正半宽;
                int tColumn1 = (int)(ColumnFirst定位矫正 - halfWidth);
                int tColumn2 = (int)(ColumnLast定位矫正 + halfWidth);
                double k = (RowLast定位矫正 - RowFirst定位矫正) / (ColumnLast定位矫正 - ColumnFirst定位矫正);
                int tRow1 = (int)(RowFirst定位矫正 - halfWidth * k);
                int tRow2 = (int)(RowLast定位矫正 + halfWidth * k);
                自动直线坐标 = new int[] { tRow1, tColumn1, tRow2, tColumn2 };
            }
            else
            {
                自动直线坐标 = null;
            }
            return 自动直线坐标;
        }

        /// <summary>执行图像矫正、字符提取、OCR、模板匹配及缺陷和深宽检测，并由提取区域外接矩形测量字符高度。</summary>
        /// <param name="image">输入高度图像，调用期间必须有效，所有权保留在调用方。</param>
        /// <param name="set">当前车型配置及已加载的字符模型，不得为空；独立模式每帧使用其形态学和面积参数分割。</param>
        /// <param name="imageAdjust">输出矫正图像，同时由当前视觉实例缓存，下一次处理或清理后失效。</param>
        /// <param name="regionDefects">输出按缺陷名称组织的逐字符缺陷区域，生命周期沿用当前实例的缺陷缓存。</param>
        /// <param name="depthInforms">输出逐字符槽深测量明细，顺序与字符结果一致。</param>
        /// <param name="widthInforms">输出逐字符槽宽测量明细，顺序与字符结果一致。</param>
        /// <returns>包含字符、偏移、间距、字符高度、缺陷及深宽测量值的数据；是否合格由 GetResult 判定。</returns>
        /// <exception cref="InvalidOperationException">独立模式分割后的字符数量不符合期望数量。</exception>
        /// <remarks>会替换图像、区域和识别缓存，HALCON 或模型错误向调用方传播；同一实例不得并发运行。</remarks>
        public Data RunAll(HImage image, Setting set, out HImage imageAdjust, out Dictionary<string, HRegion[]> regionDefects, out DepthInform[] depthInforms, out WidthInform[] widthInforms)
        {
            HImage imageRun = ImageRun(image, set.gSet.isRotate, set.gSet.rotate, set.gSet.isMirror, set.gSet.mirror);

            int[] 自动直线坐标 = null;
            if (set.gSet.自动定位矫正 && set.charModels.ContainsKey(set.gSet.定位矫正标志符))
            {
                自动直线坐标 = 自动定位矫正(imageRun, set.Models[set.gSet.定位矫正标志符], set.gSet.定位矫正半宽);
            }
            if (自动直线坐标 != null && 自动直线坐标.Length == 4)
            {
                imageAdjust = ImageAdjust(imageRun, set.gSet.mean, set.gSet.median, 自动直线坐标[0], 自动直线坐标[1], 自动直线坐标[2], 自动直线坐标[3], set.gSet.矫正半高, set.gSet.图像半高, set.gSet.zeroPlane, set.gSet.maxPlane, set.gSet.isRow);
            }
            else
            {
                imageAdjust = ImageAdjust(imageRun, set.gSet.mean, set.gSet.median, set.gSet.Row1, set.gSet.Column1, set.gSet.Row2, set.gSet.Column2, set.gSet.矫正半高, set.gSet.图像半高, set.gSet.zeroPlane, set.gSet.maxPlane, set.gSet.isRow);
            }

            double RowFirst = set.gSet.RowFirst;
            double ColumnFirst = set.gSet.ColumnFirst;
            double RowLast = set.gSet.RowLast;
            double ColumnLast = set.gSet.ColumnLast;
            if (set.gSet.bFindLocation && !string.IsNullOrEmpty(set.gSet.FindString) && set.Models.ContainsKey(set.gSet.FindString))
            {
                double[] doubles = FindLocation(imageAdjust, set.Models[set.gSet.FindString]);
                if (doubles != null && doubles.Length == 4)
                {
                    RowFirst = doubles[0];
                    ColumnFirst = doubles[1];
                    RowLast = doubles[2];
                    ColumnLast = doubles[3];
                }
            }

            HRegion[] regions = ExtractConfiguredCharacters(imageAdjust, set.gSet, RowFirst, ColumnFirst, RowLast, ColumnLast,
                out HRegion[] rectangles, out PointF[] basePoints);

            string[] ocrResults;

            if (set.gSet.OCRmodel == "traditionAlg")
            {
                ocrResults = DoOcrMlps(regions, imageAdjust, set.OCRHandle, set.charOCRs, set.gSet.enabledConfidenceOCR, out double[] confidence);
            }
            else
            {
                ocrResults = DoOnnxOCRs(rectangles, imageAdjust, out double[] confidence);
            }

            HImage widthImage = GetWidthImage(imageAdjust, regions);
            
            double[] rows, columns, angles, scaleds, scores, x, y, intervalX, intervalY; double levelness; string[] modelResults;
            if (set.gSet.binaryzation)
            {
                modelResults = DoModelMatchings(widthImage, rectangles, ocrResults, set.Models, set.ModelOthers, set.charModels, basePoints, set.gSet.scaleMin, set.gSet.scaleMax, out rows, out columns, out angles, out scaleds, out scores, out x, out y, out intervalX, out intervalY, out levelness);
            }
            else
            {
                modelResults = DoModelMatchings(imageAdjust, rectangles, ocrResults, set.Models, set.ModelOthers, set.charModels, basePoints, set.gSet.scaleMin, set.gSet.scaleMax, out rows, out columns, out angles, out scaleds, out scores, out x, out y, out intervalX, out intervalY, out levelness);
            }

            //计算整体偏移
            double[] oldXY, newXY;
            if (自动直线坐标 != null && 自动直线坐标.Length == 4)
            {
                oldXY = new double[] { set.gSet.Row1, set.gSet.Column1, set.gSet.Row2, set.gSet.Column2 };//模板直线坐标
                newXY = new double[] { 自动直线坐标[0], 自动直线坐标[1], 自动直线坐标[2], 自动直线坐标[3] };//自动定位直线坐标
            }
            else
            {
                oldXY = new double[] { set.gSet.RowFirst, set.gSet.ColumnFirst, set.gSet.RowLast, set.gSet.ColumnLast };//模板矩形坐标
                newXY = new double[] { rows[0], columns[0], rows[rows.Length - 1], columns[columns.Length - 1] };//首尾字符坐标
            }
            double[] allOffset = GetOffset(oldXY, newXY);
            int lengthAll = GetLengthAll(regions);
            double[] characterHeights = GetCharacterHeights(regions, set.gSet.xScale);

            double[] depths = new double[regions.Length];
            depthInforms = new DepthInform[regions.Length];
            double[] depthMins = new double[regions.Length];
            double[] depthMaxs = new double[regions.Length];
            if (!set.gSet.enabledDepthsCheck)
            {
                //获取计算深度的区域
                HRegion[] regionDepths;
                if (set.gSet.areaSelect == "Gray")
                {
                    regionDepths = regions;
                }
                else//"Match"
                {
                    regionDepths = GetRegionsFromXLD(modelResults, set.Models, rows, columns, angles);
                }
                //计算深度
                if (set.gSet.algorithmSelect == "TwoMean")
                {
                    depths = GetDepths_TwoMean(imageAdjust, regionDepths, set.gSet.dilationIn, set.gSet.dilationOut, set.gSet.erosion, set.gSet.zeroPlane, set.gSet.depthScale, set.gSet.iterations, set.gSet.targetDepth);
                }
                else if (set.gSet.algorithmSelect == "OnePercent")
                {
                    depths = GetDepths_OnePercent(imageAdjust, regionDepths, set.gSet.erosion, set.gSet.percentL, set.gSet.zeroPlane);
                }
                else if (set.gSet.algorithmSelect == "TwoPercent")
                {
                    depths = GetDepths_TwoPercent(imageAdjust, regionDepths, set.gSet.dilationIn, set.gSet.dilationOut, set.gSet.percentH, set.gSet.erosion, set.gSet.percentL, set.gSet.zeroPlane);
                }
                else//"OneMean"
                {
                    depths = GetDepths_OneMean(imageAdjust, regionDepths, set.gSet.erosion, set.gSet.zeroPlane, set.gSet.depthScale, set.gSet.iterations, set.gSet.targetDepth);
                }
            }
            else
            {
                double[] depthAvgs = GetDepths(imageAdjust, modelResults, rows, columns, angles, set.Depths, set.Depths固定位置补偿, set.gSet.depthScale, set.gSet.depthsMin, set.gSet.depthsMax, out depthInforms, out depthMins, out depthMaxs);
            }

            DoAllDefects(imageAdjust, rectangles, modelResults, rows, columns, angles, set, out regionDefects, out Dictionary<string, bool[]> defectResults);

            widthInforms = new WidthInform[regions.Length];
            double[] widthMins = new double[regions.Length];
            double[] widthMaxs = new double[regions.Length];
            if (set.gSet.enabledWidthsCheck)
            {
                double[] widthAvgs = GetWidths(widthImage, modelResults, rows, columns, angles, set.Widths, set.gSet.xScale, set.gSet.yScale, (set.gSet.min - set.gSet.zeroPlane) * set.gSet.depthScale, set.gSet.锥度, out widthInforms, out widthMins, out widthMaxs);
            }

            Data data = new Data();
            data.Value = modelResults;
            data.X = x;
            data.Y = y;
            data.Angle = angles;
            data.IntervalX = intervalX;
            data.IntervalY = intervalY;
            data.CharacterHeights = characterHeights;
            data.levelness = levelness;
            data.Depth = depths;
            data.DefectResults = defectResults;
            data.DepthMin = depthMins;
            data.DepthMax = depthMaxs;
            data.WidthMin = widthMins;
            data.WidthMax = widthMaxs;
            data.xAll = allOffset[0];
            data.yAll = allOffset[1];
            data.angleAll = allOffset[2];
            data.lengthAll = lengthAll;
            return data;
        }


        /// <summary>
        /// 按车型公差和预期 VIN 判定逐字符及整体检测结果，旋转角度由弧度换算为度并保留两位小数，起始符可使用独立公差。
        /// 字符高度按首尾和中间位置分别使用对应区间。
        /// </summary>
        /// <param name="data">完整检测测量数据，至少包含一个字符，各逐字符数组须与 Value 长度一致，旧记录可缺少字符高度。</param>
        /// <param name="gSet">当前车型公差和检测模式；独立框模式只豁免逐字符左右字偏，高度和旋转角度在两种模式下均正常判定。</param>
        /// <param name="VIN">用于核对的预期字符内容，默认空串；超出此字符串长度的字符仅检查是否识别成功。</param>
        /// <returns>包含各单项布尔值、字符结果位及总结果的判定对象，不修改输入测量数据。</returns>
        /// <remarks>不操作 HALCON 资源，调用期间不得并发修改输入数据或配置。</remarks>
        public bResult GetResult(Data data, GeneralSet gSet, string VIN = "")
        {
            int length = data.Value.Length;
            bResult result = new bResult();
            result.Value = new bool[length];
            result.X = new bool[length];
            result.Y = new bool[length];
            result.Angle = new bool[length];
            result.IntervalX = new bool[length - 1];
            result.IntervalY = new bool[length - 1];
            result.CharacterHeight = new bool[length];
            result.levelness = false;
            result.Depth = new bool[length];
            result.DefectResult = new bool[length];
            result.DepthMin = new bool[length];
            result.DepthMax = new bool[length];
            result.WidthMin = new bool[length];
            result.WidthMax = new bool[length];
            result.xAll = false;
            result.yAll = false;
            result.angleAll = false;
            result.lengthAll = false;
            result.iResult = 0;
            result.Result = false;

            for (int i = 0; i < length; i++)
            {
                if (data.Value[i] != null && data.Value[i] != "")
                {
                    if (i < VIN.Length)
                    {
                        result.Value[i] = data.Value[i][0] == VIN[i];
                    }
                    else
                    {
                        result.Value[i] = true;
                    }
                }

                if (Math.Abs(Math.Round(data.X[i] * gSet.xScale, 2)) <= gSet.xDeviation) result.X[i] = true;

                // 独立框跟随本帧字符位置生成，逐字符左右字偏不参与合格判定；其他偏移和间距仍按原规则检测。
                if (gSet.independentRectangles || Math.Abs(Math.Round(data.Y[i] * gSet.yScale, 2)) <= gSet.yDeviation) result.Y[i] = true;

                if (Math.Abs(Math.Round(data.Angle[i] * 180 / Math.PI, 2)) <= gSet.GetCharacterAngleDeviation(i)) result.Angle[i] = true;

                if (i >= 1 && Math.Abs(Math.Round(data.IntervalX[i - 1] * gSet.xScale, 2)) <= gSet.intervalX) result.IntervalX[i - 1] = true;

                if (i >= 1 && Math.Round(data.IntervalY[i - 1] * gSet.yScale, 2) >= gSet.intervalYMin && Math.Round(data.IntervalY[i - 1] * gSet.yScale, 2) <= gSet.intervalYMax) result.IntervalY[i - 1] = true;

                double height = data.CharacterHeights != null && i < data.CharacterHeights.Length
                    ? data.CharacterHeights[i] : double.NaN;
                result.CharacterHeight[i] = gSet.IsCharacterHeightInRange(height, i, length);

                if (!gSet.enabledDepthsCheck)
                {
                    if (Math.Round(data.Depth[i] * gSet.depthScale, 2) >= gSet.depthMin && Math.Round(data.Depth[i] * gSet.depthScale, 2) <= gSet.depthMax) result.Depth[i] = true;
                    result.DepthMin[i] = true;
                    result.DepthMax[i] = true;
                }
                else
                {
                    result.Depth[i] = true;
                    if (Math.Round(data.DepthMin[i], 2) >= gSet.depthsMin) result.DepthMin[i] = true;
                    if (Math.Round(data.DepthMax[i], 2) <= gSet.depthsMax) result.DepthMax[i] = true;
                }

                result.DefectResult[i] = true;
                foreach (var item in data.DefectResults.Values)
                {
                    if (!item[i])
                    {
                        result.DefectResult[i] = false;
                        break;
                    }
                }

                if (gSet.enabledWidthsCheck)
                {
                    if (Math.Round(data.WidthMin[i], 2) >= gSet.widthMin) result.WidthMin[i] = true;
                    if (Math.Round(data.WidthMax[i], 2) <= gSet.widthMax) result.WidthMax[i] = true;
                }
                else
                {
                    result.WidthMin[i] = true;
                    result.WidthMax[i] = true;
                }

                if (i == 0)
                {
                    if (Math.Abs(Math.Round(data.levelness * gSet.yScale, 2)) <= gSet.levelness) result.levelness = true;

                    if (Math.Abs(Math.Round(data.xAll * gSet.xScale, 2)) <= gSet.xAllDeviation) result.xAll = true;

                    if (Math.Abs(Math.Round(data.yAll * gSet.yScale, 2)) <= gSet.yAllDeviation) result.yAll = true;

                    if (Math.Abs(Math.Round(data.angleAll * 180 / Math.PI, 2)) <= gSet.angleAllDeviation) result.angleAll = true;

                    if (Math.Round(data.lengthAll * gSet.yScale, 2) >= gSet.lengthMin && Math.Round(data.lengthAll * gSet.yScale, 2) <= gSet.lengthMax) result.lengthAll = true;
                }
            }

            //判断各点结果
            int iResult = 0;
            for (int i = 0; i < result.Value.Length; i++)
            {
                iResult += 1 << i;//应该结果
                if (i == 0)
                {
                    if (result.Value[i] && result.X[i] && result.Y[i] && result.Angle[i] && result.CharacterHeight[i] && result.Depth[i] && result.DefectResult[i] && result.DepthMin[i] && result.DepthMax[i] && result.WidthMin[i] && result.WidthMax[i] && result.levelness && result.xAll && result.yAll && result.angleAll && result.lengthAll)
                    {
                        result.iResult += 1 << i;
                    }
                }
                else
                {
                    if (result.Value[i] && result.X[i] && result.Y[i] && result.Angle[i] && result.IntervalX[i - 1] && result.IntervalY[i - 1] && result.CharacterHeight[i] && result.Depth[i] && result.DefectResult[i] && result.DepthMin[i] && result.DepthMax[i] && result.WidthMin[i] && result.WidthMax[i])
                    {
                        result.iResult += 1 << i;
                    }
                }
            }
            result.Result = iResult == result.iResult;

            return result;
        }

        /// <summary>
        /// 清除图片区域内存
        /// </summary>
        public void ClearHImageMemory()
        {
            if (_image != null)
            {
                _image.Dispose();
                _image = null;
            }
            if (_imageAdjust != null)
            {
                _imageAdjust.Dispose();
                _imageAdjust = null;
            }
            if (_imageRun != null)
            {
                _imageRun.Dispose();
                _imageRun = null;
            }
            if (_widthImage != null)
            {
                _widthImage.Dispose();
                _widthImage = null;
            }
            if (_rectangles != null)
            {
                for (int i = 0; i < _rectangles.Length; i++)
                {
                    if (_rectangles[i] != null)
                    {
                        _rectangles[i].Dispose();
                        _rectangles[i] = null;
                    }
                }
                _rectangles = null;
            }
            if (_regions != null)
            {
                for (int i = 0; i < _regions.Length; i++)
                {
                    if (_regions[i] != null)
                    {
                        _regions[i].Dispose();
                        _regions[i] = null;
                    }
                }
                _regions = null;
            }
            if (_affRegionBases != null)
            {
                for (int i = 0; i < _affRegionBases.Length; i++)
                {
                    if (_affRegionBases[i] != null)
                    {
                        _affRegionBases[i].Dispose();
                        _affRegionBases[i] = null;
                    }
                }
                _affRegionBases = null;
            }
            if (_regions_Defect != null)
            {
                for (int i = 0; i < _regions_Defect.Length; i++)
                {
                    if (_regions_Defect[i] != null)
                    {
                        _regions_Defect[i].Dispose();
                        _regions_Defect[i] = null;
                    }
                }
                _regions_Defect = null;
            }
            if (_regionDefects != null)
            {
                for (int i = 0; i < _regionDefects.Length; i++)
                {
                    if (_regionDefects[i] != null)
                    {
                        _regionDefects[i].Dispose();
                        _regionDefects[i] = null;
                    }
                }
                _regionDefects = null;
            }
            if (_regionDefectsDictionary != null)
            {
                var regionDefectKeys = _regionDefectsDictionary.Keys.ToList();
                regionDefectKeys.ForEach(key =>
                {
                    if (_regionDefectsDictionary[key] != null)
                    {
                        for (int i = 0; i < _regionDefectsDictionary[key].Length; i++)
                        {
                            if (_regionDefectsDictionary[key][i] != null)
                            {
                                _regionDefectsDictionary[key][i].Dispose();
                                _regionDefectsDictionary[key][i] = null;
                            }
                        }
                        _regionDefectsDictionary[key] = null;
                    }
                });
                _regionDefectsDictionary = null;
            }
        }
        /// <summary>
        /// 清除Halcon所有内存
        /// </summary>
        public void ClearHalconAllMemory()
        {
            foreach (var item in sets.Keys)
            {
                if (sets[item].OCRHandle != null)
                {
                    HOperatorSet.ClearOcrClassMlp(sets[item].OCRHandle);
                    sets[item].OCRHandle = null;
                }

                var modelKeys = sets[item].Models.Keys.ToList();
                modelKeys.ForEach(key =>
                {
                    if (sets[item].Models[key] != null)
                    {
                        sets[item].Models[key].Dispose();
                        sets[item].Models[key] = null;
                    }
                });

                var defectsKeys = sets[item].Defects.Keys.ToList();
                defectsKeys.ForEach(defectkey =>
                {
                    var regionKeys = sets[item].Defects[defectkey].Regions.Keys.ToList();
                    regionKeys.ForEach(key =>
                    {
                        if (sets[item].Defects[defectkey].Regions[key] != null)
                        {
                            sets[item].Defects[defectkey].Regions[key].Dispose();
                            sets[item].Defects[defectkey].Regions[key] = null;
                        }
                    });
                });
            }
            ClearHImageMemory();
        }

        #endregion

    }

    #region 参数类（图像）
    public class Setting
    {
        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;

        string CarName;
        /// <summary>
        /// 常规参数
        /// </summary>
        public GeneralSet gSet = new GeneralSet();
        /// <summary>
        /// OCR参数
        /// </summary>
        public Dictionary<string, CharOCR> charOCRs = new Dictionary<string, CharOCR>();
        /// <summary>
        /// 匹配参数
        /// </summary>
        public Dictionary<string, CharModel> charModels = new Dictionary<string, CharModel>();
        /// <summary>
        /// OCR识别句柄
        /// </summary>
        public HTuple OCRHandle;
        /// <summary>
        /// 匹配识别模板
        /// </summary>
        public Dictionary<string, HShapeModel> Models = new Dictionary<string, HShapeModel>();
        /// <summary>
        /// 多匹配识别模板
        /// </summary>
        public Dictionary<string, Dictionary<string, HShapeModel>> ModelOthers = new Dictionary<string, Dictionary<string, HShapeModel>>();
        /// <summary>
        /// 缺陷检测参数
        /// </summary>
        public Dictionary<string, Defect> Defects = new Dictionary<string, Defect>();
        /// <summary>
        /// 槽深检测参数
        /// </summary>
        public Dictionary<string, Depth> Depths = new Dictionary<string, Depth>();
        public Dictionary<int, KB> Depths固定位置补偿 = new Dictionary<int, KB>();
        /// <summary>
        /// 槽宽检测参数
        /// </summary>
        public Dictionary<string, Width> Widths = new Dictionary<string, Width>();

        public Setting(string name)
        {
            this.CarName = name;
        }

        public bool Load()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\Project\\" + CarName + "\\";
            if (!Load(basePath))
            {
                string err = _errMsg;
                string basePath_bak = AppDomain.CurrentDomain.BaseDirectory + "Data\\Project\\" + CarName + "_bak\\";
                if (!Load(basePath_bak))
                {
                    _errMsg = err;
                    return false;
                }
                else
                {
                    CopyDirectory(basePath_bak, basePath);
                }
            }
            return true;
        }

        private bool Load(string basePath)
        {
            _errMsg = string.Empty;
            bool result1 = true;
            try
            {
                gSet = new GeneralSet();
                string fPath = basePath + "Setting.xml";
                if (File.Exists(fPath))
                {
                    XmlSerializer xml = new XmlSerializer(gSet.GetType());
                    using (FileStream stream = new FileStream(fPath, FileMode.Open))
                    {
                        gSet = (GeneralSet)xml.Deserialize(stream);
                    }
                    if (gSet == null)
                    {
                        gSet = new GeneralSet();
                        result1 = false;
                        _errMsg += "\r\n" + fPath + "文件格式异常";
                    }
                }
                else
                {
                    _errMsg += "\r\n" + fPath + "文件不存在";
                    result1 = false;
                }
            }
            catch (Exception ex)
            {
                _errMsg += "\r\n" + ex.ToString();
                result1 = false;
            }
            if (!result1)
            {
                //result1 = true;
                //try
                //{
                //    string fPath = basePath + "Setting_bak.xml";
                //    if (File.Exists(fPath))
                //    {
                //        XmlSerializer xml = new XmlSerializer(gSet.GetType());
                //        using (FileStream stream = new FileStream(fPath, FileMode.OpenOrCreate))
                //        {
                //            gSet = (GeneralSet)xml.Deserialize(stream);
                //            //stream.Close();
                //        }
                //        if (gSet == null)
                //        {
                //            gSet = new GeneralSet();
                //            result1 = false;
                //        }
                //        else
                //        {
                //            File.Copy(fPath, basePath + "Setting.xml", true);
                //        }
                //    }
                //    else
                //    {
                //        result1 = false;
                //    }
                //}
                //catch (Exception ex)
                //{
                //    result1 = false;
                //    File.AppendAllText("Error.log", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss  ") + ex.ToString() + "\r\n\r\n");
                //}
            }

            bool result2 = true;
            try
            {
                charOCRs.Clear();
                string charOCRPath = basePath + "CharOCR.xml";
                if (File.Exists(charOCRPath))
                {
                    List<CharOCR> listCharOCRs = new List<CharOCR>();
                    XmlSerializer xmlOCR = new XmlSerializer(listCharOCRs.GetType());
                    using (FileStream stream = new FileStream(charOCRPath, FileMode.Open))
                    {
                        listCharOCRs = (List<CharOCR>)xmlOCR.Deserialize(stream);
                    }
                    if (listCharOCRs == null)
                    {
                        result2 = false;
                        _errMsg += "\r\n" + charOCRPath + "文件格式异常";
                    }
                    else
                    {
                        charOCRs = listCharOCRs.ToDictionary(n => { return n.Name; });
                    }
                }
                else
                {
                    _errMsg += "\r\n" + charOCRPath + "文件不存在";
                    result2 = false;
                }
            }
            catch (Exception ex)
            {
                result2 = false;
                _errMsg += "\r\n" + ex.ToString();
            }
            if (!result2)
            {
                //result2 = true;
                //try
                //{
                //    string charOCRPath = basePath + "CharOCR_bak.xml";
                //    if (File.Exists(charOCRPath))
                //    {
                //        List<CharOCR> listCharOCRs = new List<CharOCR>();
                //        XmlSerializer xmlOCR = new XmlSerializer(listCharOCRs.GetType());
                //        using (FileStream stream = new FileStream(charOCRPath, FileMode.OpenOrCreate))
                //        {
                //            listCharOCRs = (List<CharOCR>)xmlOCR.Deserialize(stream);
                //        }
                //        if (listCharOCRs == null)
                //        {
                //            result2 = false;
                //        }
                //        else
                //        {
                //            charOCRs = listCharOCRs.ToDictionary(n => { return n.Name; });
                //            File.Copy(charOCRPath, basePath + "CharOCR.xml", true);
                //        }
                //    }
                //    else
                //    {
                //        result2 = false;
                //    }
                //}
                //catch (Exception ex)
                //{
                //    result2 = false;
                //    File.AppendAllText("Error.log", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss  ") + ex.ToString() + "\r\n\r\n");
                //}
            }

            bool result3 = true;
            try
            {
                charModels.Clear();
                string charModelPath = basePath + "CharModel.xml";
                if (File.Exists(charModelPath))
                {
                    List<CharModel> listCharModels = new List<CharModel>();
                    XmlSerializer xmlModel = new XmlSerializer(listCharModels.GetType());
                    using (FileStream stream = new FileStream(charModelPath, FileMode.Open))
                    {
                        listCharModels = (List<CharModel>)xmlModel.Deserialize(stream);
                    }
                    if (listCharModels == null)
                    {
                        result3 = false;
                        _errMsg += "\r\n" + charModelPath + "文件格式异常";
                    }
                    else
                    {
                        charModels = listCharModels.ToDictionary(n => { return n.Name; });
                    }
                }
                else
                {
                    _errMsg += "\r\n" + charModelPath + "文件不存在";
                    result3 = false;
                }
            }
            catch (Exception ex)
            {
                result3 = false;
                _errMsg += "\r\n" + ex.ToString();
            }
            if (!result3)
            {
                //result3 = true;
                //try
                //{
                //    string charModelPath = basePath + "CharModel_bak.xml";
                //    if (File.Exists(charModelPath))
                //    {
                //        List<CharModel> listCharModels = new List<CharModel>();
                //        XmlSerializer xmlModel = new XmlSerializer(listCharModels.GetType());
                //        using (FileStream stream = new FileStream(charModelPath, FileMode.OpenOrCreate))
                //        {
                //            listCharModels = (List<CharModel>)xmlModel.Deserialize(stream);
                //        }
                //        if (listCharModels == null)
                //        {
                //            result3 = false;
                //        }
                //        else
                //        {
                //            charModels = listCharModels.ToDictionary(n => { return n.Name; });
                //            File.Copy(charModelPath, basePath + "CharModel.xml", true);
                //        }
                //    }
                //    else
                //    {
                //        result3 = false;
                //    }
                //}
                //catch (Exception ex)
                //{
                //    result3 = false;
                //    File.AppendAllText("Error.log", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss  ") + ex.ToString() + "\r\n\r\n");
                //}
            }

            bool result4 = true;
            try
            {
                OCRHandle = null;
                string omcPath = basePath + "ocr_mlp.omc";
                if (File.Exists(omcPath))
                {
                    if (OCRHandle != null)
                    {
                        HOperatorSet.ClearOcrClassMlp(OCRHandle);
                    }
                    HOperatorSet.ReadOcrClassMlp(omcPath, out OCRHandle);
                }
                else
                {
                    result4 = false;
                    _errMsg += "\r\n" + omcPath + "文件不存在";
                }
            }
            catch (Exception ex)
            {
                result4 = false;
                _errMsg += "\r\n" + ex.ToString();
            }
            if (!result4)
            {
                //result4 = true;
                //try
                //{
                //    string omcPath = basePath + "ocr_mlp_bak.omc";
                //    if (File.Exists(omcPath))
                //    {
                //        if (OCRHandle != null)
                //        {
                //            HOperatorSet.ClearOcrClassMlp(OCRHandle);
                //        }
                //        HOperatorSet.ReadOcrClassMlp(omcPath, out OCRHandle);
                //        File.Copy(omcPath, basePath + "ocr_mlp.omc", true);
                //    }
                //    else
                //    {
                //        result4 = false;
                //    }
                //}
                //catch (Exception ex)
                //{
                //    result4 = false;
                //    File.AppendAllText("Error.log", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss  ") + ex.ToString() + "\r\n\r\n");
                //}
            }

            bool result5 = true;
            try
            {
                Models.Clear();
                string modelBasePath = basePath + "Model\\";
                if (Directory.Exists(modelBasePath))
                {
                    string[] modelPaths = Directory.GetFiles(modelBasePath, "*.shm");
                    for (int i = 0; i < modelPaths.Length; i++)
                    {
                        string name = Path.GetFileNameWithoutExtension(modelPaths[i]);
                        string key = name;
                        if (name.Length > 1)
                        {
                            key = ((char)Convert.ToByte(name)).ToString();
                        }
                        if (Models.ContainsKey(key))
                        {
                            if (Models[key] != null)
                            {
                                Models[key].Dispose();
                            }
                            Models[key] = new HShapeModel(modelPaths[i]);

                            

                        }
                        else
                        {
                            Models.Add(key, new HShapeModel(modelPaths[i]));

                            Models[key].GetShapeModelParams(out double angleStart, out double angleExtent, out double angleStep, out HTuple scaleMin_2, out HTuple scaleMax_2, out HTuple scaleStep, out string metric, out int minContrast);
                        }
                    }
                }
                else
                {
                    _errMsg += "\r\n" + modelBasePath + "文件夹不存在";
                    result5 = false;
                }
            }
            catch (Exception ex)
            {
                result5 = false;
                _errMsg += "\r\n" + ex.ToString();
            }

            //多匹配补充  ModelOthers
            try
            {
                ModelOthers.Clear();
                string modelOthersBasePath = basePath + "ModelOthers\\";
                if (Directory.Exists(modelOthersBasePath))
                {
                    string[] charPaths = Directory.GetDirectories(modelOthersBasePath);
                    for (int i = 0; i < charPaths.Length; i++)
                    {
                        string name = Path.GetFileNameWithoutExtension(charPaths[i]);
                        string key = name;
                        if (name.Length > 1)
                        {
                            key = ((char)Convert.ToByte(name)).ToString();
                        }
                        if (!ModelOthers.ContainsKey(key))
                        {
                            ModelOthers.Add(key, new Dictionary<string, HShapeModel>());
                        }
                        string[] modelPaths = Directory.GetFiles(charPaths[i], "*.shm");
                        for (int j = 0; j < modelPaths.Length; j++)
                        {
                            string fileName = Path.GetFileNameWithoutExtension(modelPaths[j]);
                            if (ModelOthers[key].ContainsKey(fileName))
                            {
                                if (ModelOthers[key][fileName] != null)
                                {
                                    ModelOthers[key][fileName].Dispose();
                                }
                                ModelOthers[key][fileName] = new HShapeModel(modelPaths[j]);
                            }
                            else
                            {
                                ModelOthers[key].Add(fileName, new HShapeModel(modelPaths[j]));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }

            bool result6 = true;
            try
            {
                Defects.Clear();
                string defectsBasePath = basePath + "Defects\\";
                if (Directory.Exists(defectsBasePath))
                {
                    string[] defectPaths = Directory.GetDirectories(defectsBasePath);
                    for (int i = 0; i < defectPaths.Length; i++)
                    {
                        string defectName = Path.GetFileNameWithoutExtension(defectPaths[i]);
                        if (!Defects.ContainsKey(defectName))
                        {
                            Defects.Add(defectName, new Defect());
                        }

                        try
                        {
                            string generalDefectPath = defectPaths[i] + "\\defect.xml";
                            if (File.Exists(generalDefectPath))
                            {
                                XmlSerializer xml = new XmlSerializer(typeof(GeneralDefect));
                                using (FileStream stream = new FileStream(generalDefectPath, FileMode.Open))
                                {
                                    Defects[defectName].generalDefect = (GeneralDefect)xml.Deserialize(stream);
                                }
                                if (Defects[defectName].generalDefect == null)
                                {
                                    Defects[defectName].generalDefect = new GeneralDefect();
                                    result6 = false;
                                    _errMsg += "\r\n" + generalDefectPath + "文件格式异常";
                                }
                            }
                            else
                            {
                                result6 = false;
                                _errMsg += "\r\n" + generalDefectPath + "文件夹不存在";
                            }
                        }
                        catch (Exception ex)
                        {
                            result6 = false;
                            _errMsg += "\r\n" + ex.ToString();
                        }

                        string[] regionPaths = Directory.GetFiles(defectPaths[i], "*.tif");
                        for (int j = 0; j < regionPaths.Length; j++)
                        {
                            string name = Path.GetFileNameWithoutExtension(regionPaths[j]);
                            string key = name;
                            if (name.Length > 1)
                            {
                                key = ((char)Convert.ToByte(name)).ToString();
                            }
                            if (Defects[defectName].Regions.ContainsKey(key))
                            {
                                if (Defects[defectName].Regions[key] != null)
                                {
                                    Defects[defectName].Regions[key].Dispose();
                                }
                                HImage hImage = new HImage(regionPaths[j]);
                                Defects[defectName].Regions[key] = hImage.Threshold(127.0, 255);
                                hImage.Dispose();
                            }
                            else
                            {
                                HImage hImage = new HImage(regionPaths[j]);
                                Defects[defectName].Regions.Add(key, hImage.Threshold(127.0, 255));
                                hImage.Dispose();
                            }
                        }
                    }
                }
                else
                {
                    result6 = false;
                    _errMsg += "\r\n" + defectsBasePath + "文件夹不存在";
                }
            }
            catch (Exception ex)
            {
                result6 = false;
                _errMsg += "\r\n" + ex.ToString();
            }

            bool result7 = true;
            try
            {
                Depths.Clear();
                string depthsBasePath = basePath + "Depths\\";
                if (Directory.Exists(depthsBasePath))
                {
                    string[] depthPaths = Directory.GetDirectories(depthsBasePath);
                    for (int i = 0; i < depthPaths.Length; i++)
                    {
                        string generalDepthPath = depthPaths[i] + "\\depth.xml";
                        if (File.Exists(generalDepthPath))
                        {
                            string name = Path.GetFileNameWithoutExtension(depthPaths[i]);
                            string depthName = name;
                            if (name.Length > 1)
                            {
                                depthName = ((char)Convert.ToByte(name)).ToString();
                            }
                            if (!Depths.ContainsKey(depthName))
                            {
                                Depths.Add(depthName, new Depth());
                            }

                            string sipkPath = depthPaths[i] + "\\sipk.xml";
                            Skip skip = new Skip();
                            if (File.Exists(sipkPath))
                            {
                                XmlSerializer xmlskip = new XmlSerializer(skip.GetType());
                                using (FileStream stream = new FileStream(sipkPath, FileMode.Open))
                                {
                                    skip = (Skip)xmlskip.Deserialize(stream);
                                }
                                if (skip == null)
                                {
                                    skip = new Skip();
                                    result7 = false;
                                }
                            }
                            else
                            {
                                result7 = false;
                                _errMsg += "\r\n" + sipkPath + "文件不存在";
                            }
                            Depths[depthName].skip = skip;

                            List<GeneralDepth> list = new List<GeneralDepth>();
                            XmlSerializer xml = new XmlSerializer(list.GetType());
                            using (FileStream stream = new FileStream(generalDepthPath, FileMode.Open))
                            {
                                list = (List<GeneralDepth>)xml.Deserialize(stream);
                            }
                            if (list == null)
                            {
                                list = new List<GeneralDepth>();
                                result7 = false;
                            }
                            Depths[depthName].generalDepth = list.ToDictionary(n => { return n.key; });

                            string[] regionPaths = Directory.GetFiles(depthPaths[i], "*.gen");
                            for (int j = 0; j < regionPaths.Length; j++)
                            {
                                string key = Path.GetFileNameWithoutExtension(regionPaths[j]);
                                if (Depths[depthName].HXLDConts.ContainsKey(key))
                                {
                                    if (Depths[depthName].HXLDConts[key] != null)
                                    {
                                        Depths[depthName].HXLDConts[key].Dispose();
                                    }
                                    Depths[depthName].HXLDConts[key] = new HXLDCont();
                                    Depths[depthName].HXLDConts[key].ReadContourXldArcInfo(regionPaths[j]);
                                }
                                else
                                {
                                    Depths[depthName].HXLDConts.Add(key, new HXLDCont());
                                    Depths[depthName].HXLDConts[key].ReadContourXldArcInfo(regionPaths[j]);
                                }
                            }
                        }
                        else
                        {
                            result7 = false;
                            _errMsg += "\r\n" + generalDepthPath + "文件不存在";
                        }
                    }
                }
                else
                {
                    result7 = false;
                    _errMsg += "\r\n" + depthsBasePath + "文件夹不存在";
                }
            }
            catch (Exception ex)
            {
                result7 = false;
                _errMsg += "\r\n" + ex.ToString();
            }
            try
            {
                Depths固定位置补偿.Clear();
                for (int i = 0; i < 19; i++)
                {
                    Depths固定位置补偿.Add(i, new KB(i));
                }
                string depthsBasePath = basePath + "Depths.xml";
                if (File.Exists(depthsBasePath))
                {
                    XmlSerializer xml = new XmlSerializer(typeof(List<KB>));
                    using (FileStream stream = new FileStream(depthsBasePath, FileMode.Open))
                    {
                        var list = (List<KB>)xml.Deserialize(stream);
                        if (list != null)
                        {
                            foreach (KB kb in list)
                            {
                                if (Depths固定位置补偿.ContainsKey(kb.Index))
                                {
                                    Depths固定位置补偿[kb.Index] = kb;
                                }
                                else
                                {
                                    Depths固定位置补偿.Add(kb.Index, kb);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }

            bool result8 = true;
            try
            {
                Widths.Clear();
                string widthsBasePath = basePath + "Widths\\";
                if (Directory.Exists(widthsBasePath))
                {
                    string[] widthPaths = Directory.GetDirectories(widthsBasePath);
                    for (int i = 0; i < widthPaths.Length; i++)
                    {
                        string generalWidthPath = widthPaths[i] + "\\width.xml";
                        if (File.Exists(generalWidthPath))
                        {
                            string name = Path.GetFileNameWithoutExtension(widthPaths[i]);
                            string widthName = name;
                            if (name.Length > 1)
                            {
                                widthName = ((char)Convert.ToByte(name)).ToString();
                            }
                            if (!Widths.ContainsKey(widthName))
                            {
                                Widths.Add(widthName, new Width());
                            }

                            string sipkPath = widthPaths[i] + "\\sipk.xml";
                            Skip skip = new Skip();
                            if (File.Exists(sipkPath))
                            {
                                XmlSerializer xmlskip = new XmlSerializer(skip.GetType());
                                using (FileStream stream = new FileStream(sipkPath, FileMode.Open))
                                {
                                    skip = (Skip)xmlskip.Deserialize(stream);
                                }
                                if (skip == null)
                                {
                                    skip = new Skip();
                                    result8 = false;
                                }
                            }
                            else
                            {
                                result8 = false;
                                _errMsg += "\r\n" + sipkPath + "文件不存在";
                            }
                            Widths[widthName].skip = skip;

                            List<GeneralWidth> list = new List<GeneralWidth>();
                            XmlSerializer xml = new XmlSerializer(list.GetType());
                            using (FileStream stream = new FileStream(generalWidthPath, FileMode.Open))
                            {
                                list = (List<GeneralWidth>)xml.Deserialize(stream);
                            }
                            if (list == null)
                            {
                                list = new List<GeneralWidth>();
                                result8 = false;
                            }
                            Widths[widthName].generalWidth = list.ToDictionary(n => { return n.key; });

                            string[] regionPaths = Directory.GetFiles(widthPaths[i], "*.gen");
                            for (int j = 0; j < regionPaths.Length; j++)
                            {
                                string key = Path.GetFileNameWithoutExtension(regionPaths[j]);
                                if (Widths[widthName].HXLDConts.ContainsKey(key))
                                {
                                    if (Widths[widthName].HXLDConts[key] != null)
                                    {
                                        Widths[widthName].HXLDConts[key].Dispose();
                                    }
                                    Widths[widthName].HXLDConts[key] = new HXLDCont();
                                    Widths[widthName].HXLDConts[key].ReadContourXldArcInfo(regionPaths[j]);
                                }
                                else
                                {
                                    Widths[widthName].HXLDConts.Add(key, new HXLDCont());
                                    Widths[widthName].HXLDConts[key].ReadContourXldArcInfo(regionPaths[j]);
                                }
                            }
                        }
                        else
                        {
                            result8 = false;
                            _errMsg += "\r\n" + generalWidthPath + "文件不存在";
                        }
                    }
                }
                else
                {
                    result8 = false;
                    _errMsg += "\r\n" + widthsBasePath + "文件夹不存在";
                }
            }
            catch (Exception ex)
            {
                result8 = false;
                _errMsg += "\r\n" + ex.ToString();
            }

            return result1 && result2 && result3 && result4 && result5 && result6 && result7 && result8;
        }

        public bool Save()
        {
            bool result = true;

            string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\Project\\" + CarName + "\\";
            try
            {
                if (!Directory.Exists(basePath))
                {
                    Directory.CreateDirectory(basePath);
                }
                string fPath = basePath + "Setting.xml";
                XmlSerializer xml = new XmlSerializer(gSet.GetType());
                using (FileStream stream = new FileStream(fPath, FileMode.Create))
                {
                    xml.Serialize(stream, gSet);
                }

                List<CharOCR> listCharOCRs = charOCRs.Values.ToList();
                string charOCRPath = basePath + "CharOCR.xml";
                XmlSerializer xmlCharOCR = new XmlSerializer(listCharOCRs.GetType());
                using (FileStream stream = new FileStream(charOCRPath, FileMode.Create))
                {
                    xmlCharOCR.Serialize(stream, listCharOCRs);
                }

                List<CharModel> listCharModels = charModels.Values.ToList();
                string charModelPath = basePath + "CharModel.xml";
                XmlSerializer xmlModel = new XmlSerializer(listCharModels.GetType());
                using (FileStream stream = new FileStream(charModelPath, FileMode.Create))
                {
                    xmlModel.Serialize(stream, listCharModels);
                }

                string trfTempPath = AppDomain.CurrentDomain.BaseDirectory + "temp\\train_ocr.trf";
                string trfPath = basePath + "train_ocr.trf";
                if (File.Exists(trfTempPath))
                {
                    File.Copy(trfTempPath, trfPath, true);
                    File.Delete(trfTempPath);
                }
                if (OCRHandle != null && OCRHandle.Length > 0)
                {
                    string omcPath = basePath + "ocr_mlp.omc";
                    HOperatorSet.WriteOcrClassMlp(OCRHandle, omcPath);
                }

                string modelBasePath = basePath + "Model\\";
                if (Directory.Exists(modelBasePath))
                {
                    Directory.Delete(modelBasePath, true);
                }
                Directory.CreateDirectory(modelBasePath);
                foreach (var item in Models.Keys)
                {
                    string name = item;
                    //Windows不允许在文件名出现/\|"<>*?:字符，且英文不区分大小写，用ASCII码作文件名
                    {
                        string ASCII = ((byte)Convert.ToChar(name)).ToString();//转ASCII
                        string key = ((char)Convert.ToByte(ASCII)).ToString();//反转
                        if (key == name)//反转一致,可用ASCII码作文件名
                        {
                            name = ASCII;
                        }
                    }
                    string modelPath = modelBasePath + name + ".shm";
                    Models[item].WriteShapeModel(modelPath);
                }

                string modelOthersBasePath = basePath + "ModelOthers\\";
                if (Directory.Exists(modelOthersBasePath))
                {
                    //全删
                    //Directory.Delete(modelOthersBasePath, true);
                    //只删shm文件
                    string[] charPaths = Directory.GetDirectories(modelOthersBasePath);
                    foreach (string charPath in charPaths)
                    {
                        string[] modelPaths = Directory.GetFiles(charPath, "*.shm");
                        foreach (string modelPath in modelPaths)
                        {
                            File.Delete(modelPath);
                        }
                    }
                }
                Directory.CreateDirectory(modelOthersBasePath);
                foreach (var item in ModelOthers)
                {
                    string name = item.Key;
                    //Windows不允许在文件名出现/\|"<>*?:字符，且英文不区分大小写，用ASCII码作文件名
                    {
                        string ASCII = ((byte)Convert.ToChar(name)).ToString();//转ASCII
                        string key = ((char)Convert.ToByte(ASCII)).ToString();//反转
                        if (key == name)//反转一致,可用ASCII码作文件名
                        {
                            name = ASCII;
                        }
                    }
                    string charPath = modelOthersBasePath + name;
                    if (!Directory.Exists(charPath))
                    {
                        Directory.CreateDirectory(charPath);
                    }
                    foreach (var model in item.Value)
                    {
                        string modelPath = $"{charPath}\\{model.Key}.shm";
                        model.Value.WriteShapeModel(modelPath);
                    }
                }

                string defectsBasePath = basePath + "Defects\\";
                if (Directory.Exists(defectsBasePath))
                {
                    Directory.Delete(defectsBasePath, true);
                }
                Directory.CreateDirectory(defectsBasePath);
                //方法1
                //string defectsPath = defectsBasePath + "defects.def";
                //using (FileStream stream = new FileStream(defectsPath, FileMode.Create))
                //{
                //    BinaryFormatter bf = new BinaryFormatter();
                //    bf.Serialize(stream, Defects);
                //    //stream.Close();
                //}
                //方法2
                foreach (var item in Defects.Keys)
                {
                    string defectPath = defectsBasePath + item + "\\";
                    Directory.CreateDirectory(defectPath);

                    string generalDefectPath = defectPath + "defect.xml";
                    XmlSerializer xmlDefect = new XmlSerializer(Defects[item].generalDefect.GetType());
                    using (FileStream stream = new FileStream(generalDefectPath, FileMode.Create))
                    {
                        xmlDefect.Serialize(stream, Defects[item].generalDefect);
                    }

                    foreach (var i in Defects[item].Regions.Keys)
                    {
                        string name = i;
                        //Windows不允许在文件名出现/\|"<>*?:字符，且英文不区分大小写，用ASCII码作文件名
                        {
                            string ASCII = ((byte)Convert.ToChar(name)).ToString();//转ASCII
                            string key = ((char)Convert.ToByte(ASCII)).ToString();//反转
                            if (key == name)//反转一致,可用ASCII码作文件名
                            {
                                name = ASCII;
                            }
                        }
                        string regionPath = defectPath + name + ".tif";//hobj, .reg, .tif, .tiff
                        Defects[item].Regions[i].WriteRegion(regionPath);
                    }
                }

                string depthsBasePath = basePath + "Depths\\";
                if (Directory.Exists(depthsBasePath))
                {
                    Directory.Delete(depthsBasePath, true);
                }
                Directory.CreateDirectory(depthsBasePath);
                foreach (var item in Depths.Keys)
                {
                    string name = item;
                    //Windows不允许在文件名出现/\|"<>*?:字符，且英文不区分大小写，用ASCII码作文件名
                    {
                        string ASCII = ((byte)Convert.ToChar(name)).ToString();//转ASCII
                        string key = ((char)Convert.ToByte(ASCII)).ToString();//反转
                        if (key == name)//反转一致,可用ASCII码作文件名
                        {
                            name = ASCII;
                        }
                    }

                    string depthPath = depthsBasePath + name + "\\";
                    Directory.CreateDirectory(depthPath);

                    string sipkPath = depthPath + "sipk.xml";
                    XmlSerializer xmlsipk = new XmlSerializer(Depths[item].skip.GetType());
                    using (FileStream stream = new FileStream(sipkPath, FileMode.Create))
                    {
                        xmlsipk.Serialize(stream, Depths[item].skip);
                    }

                    string generalDepthPath = depthPath + "depth.xml";
                    List<GeneralDepth> list = Depths[item].generalDepth.Values.ToList();
                    XmlSerializer xmlDepth = new XmlSerializer(list.GetType());
                    using (FileStream stream = new FileStream(generalDepthPath, FileMode.Create))
                    {
                        xmlDepth.Serialize(stream, list);
                    }

                    foreach (var i in Depths[item].HXLDConts.Keys)
                    {
                        string regionPath = depthPath + i + ".gen";
                        Depths[item].HXLDConts[i].WriteContourXldArcInfo(regionPath);
                    }
                }

                try
                {
                    using (FileStream stream = new FileStream(basePath + "Depths.xml", FileMode.Create))
                    {
                        new XmlSerializer(typeof(List<KB>)).Serialize(stream, Depths固定位置补偿.Values.ToList());
                    }
                }
                catch (Exception ex)
                {

                }

                string widthsBasePath = basePath + "Widths\\";
                if (Directory.Exists(widthsBasePath))
                {
                    Directory.Delete(widthsBasePath, true);
                }
                Directory.CreateDirectory(widthsBasePath);
                foreach (var item in Widths.Keys)
                {
                    string name = item;
                    //Windows不允许在文件名出现/\|"<>*?:字符，且英文不区分大小写，用ASCII码作文件名
                    {
                        string ASCII = ((byte)Convert.ToChar(name)).ToString();//转ASCII
                        string key = ((char)Convert.ToByte(ASCII)).ToString();//反转
                        if (key == name)//反转一致,可用ASCII码作文件名
                        {
                            name = ASCII;
                        }
                    }

                    string widthPath = widthsBasePath + name + "\\";
                    Directory.CreateDirectory(widthPath);

                    string sipkPath = widthPath + "sipk.xml";
                    XmlSerializer xmlsipk = new XmlSerializer(Widths[item].skip.GetType());
                    using (FileStream stream = new FileStream(sipkPath, FileMode.Create))
                    {
                        xmlsipk.Serialize(stream, Widths[item].skip);
                    }

                    string generalWidthPath = widthPath + "width.xml";
                    List<GeneralWidth> list = Widths[item].generalWidth.Values.ToList();
                    XmlSerializer xmlWidth = new XmlSerializer(list.GetType());
                    using (FileStream stream = new FileStream(generalWidthPath, FileMode.Create))
                    {
                        xmlWidth.Serialize(stream, list);
                    }

                    foreach (var i in Widths[item].HXLDConts.Keys)
                    {
                        string regionPath = widthPath + i + ".gen";
                        Widths[item].HXLDConts[i].WriteContourXldArcInfo(regionPath);
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                _errMsg = ex.ToString();
            }

            if (result)
            {
                string destPath = AppDomain.CurrentDomain.BaseDirectory + "Data\\Project\\" + CarName + "_bak";
                if (Directory.Exists(destPath))
                {
                    Directory.Delete(destPath, true);
                }
                CopyDirectory(basePath, destPath);
            }

            return result;
        }

        private void CopyDirectory(string sourcePath, string destPath)
        {
            string floderName = Path.GetFileName(sourcePath);
            DirectoryInfo di = Directory.CreateDirectory(Path.Combine(destPath, floderName));
            string[] files = Directory.GetFileSystemEntries(sourcePath);

            foreach (string file in files)
            {
                if (Directory.Exists(file))
                {
                    CopyDirectory(file, di.FullName);
                }
                else
                {
                    File.Copy(file, Path.Combine(di.FullName, Path.GetFileName(file)), true);
                }
            }
        }
    }

    /// <summary>
    /// 保存单个车型的图像处理、字符提取及检测公差，由 Setting 通过 Setting.xml 持久化。
    /// 默认使用统一提取框。启用独立框后按每帧连通域生成框，并跳过逐字符左右字偏判定。
    /// 两种模式均按字符位置选用中间或首尾高度区间。
    /// </summary>
    /// <remarks>属于可变配置，设置界面负责修改和保存；检测期间不得并发修改。缺失新增字段的旧 XML 使用字段默认值。</remarks>
    [Serializable]
    public class GeneralSet
    {
        //图像
        public bool isRotate; public double rotate; public bool isMirror; public string mirror; public int median = 2;
        //矫正
        public int mean = 27; public int Row1, Column1, Row2, Column2; public int zeroPlane = 500, maxPlane = 3500; public bool isRow = false;
        public int 图像半高 = 300, 矫正半高 = 250;
        public bool 自动定位矫正; public string 定位矫正标志符; public int 定位矫正半宽;
        //提取
        public bool 动态阈值 = false; public int 均值大小 = 5, 差异阈值 = 50, 填充面积, 剔除面积 = 20;
        public int min = 220, max = 2800; public double colsing = 4.5; public double RowFirst, ColumnFirst, RowLast, ColumnLast; public int count = 19;
        public int halfWidth = 212, halfHeight = 250; public bool bFindLocation; public string FindString;
        /// <summary>是否每帧按连通域生成独立检测框；默认 false，保持旧模板的统一尺寸、等间距行为。</summary>
        public bool independentRectangles = false;
        /// <summary>独立模式开运算圆半径，单位为像素；0 至小于 0.5 表示禁用，默认 0。先开运算再闭运算。</summary>
        public double openingRadius = 0;
        /// <summary>独立模式连通域面积上限，单位为像素数，包含边界；不得小于剔除面积，默认 10000000。</summary>
        public double independentMaxArea = 10000000;
        /// <summary>独立模式外接矩形左、右每侧扩展的像素数，非负，默认 10；超出图像的部分裁剪。</summary>
        public int rectangleExpandX = 10;
        /// <summary>独立模式外接矩形上、下每侧扩展的像素数，非负，默认 10；超出图像的部分裁剪。</summary>
        public int rectangleExpandY = 10;
        //OCR
        public bool enabledConfidenceOCR;
        //算法选择
        public string OCRmodel = "traditionAlg";

        //匹配
        public double scaleMin = 0.9, scaleMax = 1.1, xScale = 0.02, yScale = 0.02, xDeviation = 1, yDeviation = 1, angleDeviation = 3, xAllDeviation = 2, yAllDeviation = 2,
            angleAllDeviation = 5, lengthMin = 0, lengthMax = 200, intervalX = 1.5, intervalYMin = 8, intervalYMax = 9, levelness = 4.34; public bool binaryzation;

        /// <summary>字符高度输入的最大值，也是旧车型高度上限的默认值，单位为毫米。</summary>
        internal const int DefaultCharacterHeightMax = 10000;
        /// <summary>中间单个字符的高度下限，单位为毫米，包含边界，默认 0。</summary>
        [OptionalField]
        public double characterHeightMin;
        /// <summary>中间单个字符的高度上限，单位为毫米，包含边界，默认 10000。</summary>
        [OptionalField]
        public double characterHeightMax = DefaultCharacterHeightMax;
        /// <summary>首、尾字符各自适用的高度下限，单位为毫米，包含边界，默认 0。</summary>
        [OptionalField]
        public double endCharacterHeightMin;
        /// <summary>首、尾字符各自适用的高度上限，单位为毫米，包含边界，默认 10000。</summary>
        [OptionalField]
        public double endCharacterHeightMax = DefaultCharacterHeightMax;

        /// <summary>匹配页和正式检测共用的高度判定，首尾字符使用起止阈值，其余字符使用单个字符阈值。</summary>
        /// <param name="height">提取区域的外接矩形高度，单位为毫米，已保留两位小数；未测得时为 <see cref="double.NaN"/>。</param>
        /// <param name="index">字符的零基位置，范围为 0 至 <paramref name="count"/> 减 1。</param>
        /// <param name="count">当前帧的字符数量，应为正数；只有一个字符时使用起止阈值。</param>
        /// <returns>高度在对应闭区间内时为 true。缺少测量值时，仅未收紧默认范围的配置通过。</returns>
        internal bool IsCharacterHeightInRange(double height, int index, int count)
        {
            bool isEnd = index == 0 || index == count - 1;
            double min = isEnd ? endCharacterHeightMin : characterHeightMin;
            double max = isEnd ? endCharacterHeightMax : characterHeightMax;
            if (double.IsNaN(height))
                return min == 0 && max == DefaultCharacterHeightMax;

            return height >= min && height <= max;
        }

        /// <summary>在读取二进制结果缓存前初始化高度上限和起始符角度公差，缺失字段使用默认值，新记录中的值随后由序列化器恢复。</summary>
        /// <param name="context">序列化器提供的反序列化上下文；初始化规则与数据来源无关。</param>
        [OnDeserializing]
        private void InitializeLegacyDefaults(StreamingContext context)
        {
            characterHeightMax = DefaultCharacterHeightMax;
            endCharacterHeightMax = DefaultCharacterHeightMax;
            startAngleDeviation = 3;
        }

        /// <summary>
        /// 是否为字符序列的第一位启用独立角度公差。旧车型配置和历史记录缺少此字段时，使用通用角度公差。
        /// </summary>
        [OptionalField]
        public bool enabledStartAngleDeviation;

        /// <summary>
        /// 起始符允许的角度偏差绝对值，单位为度。匹配界面允许设置 0 至 180 度，新车型和缺少此项的车型配置默认使用 3 度。
        /// </summary>
        [OptionalField]
        public double startAngleDeviation = 3;

        /// <summary>
        /// 按匹配结果中的字符位置选择角度公差，供匹配预览和正式检测共用。
        /// </summary>
        /// <param name="characterIndex">字符在匹配结果中的索引，有效范围为 0 至字符数减一。索引 0 对应起始符。</param>
        /// <returns>允许的角度偏差绝对值，单位为度。启用独立设置时第一位使用起始符公差，其余情况使用通用公差。</returns>
        public double GetCharacterAngleDeviation(int characterIndex)
        {
            return enabledStartAngleDeviation && characterIndex == 0 ? startAngleDeviation : angleDeviation;
        }

        //深度
        public double depthScale = 0.0002, depthKen = 12, depthMin = 0.2, depthMax = 0.5, dilationIn = 5, dilationOut = 7, erosion = 5, percentH = 10, percentL = 10;
        /// <summary>
        /// 迭代次数
        /// </summary>
        public int iterations = 1; public double targetDepth = 0.3;
        public string areaSelect, algorithmSelect;
        public bool enabledDepthsCheck = false;
        //槽深
        public double depthsMin = 0.2, depthsMax = 0.5;

        //槽宽
        public double widthMin = 0.0, widthMax = 0.8, 锥度 = 0;
        public bool enabledWidthsCheck = false;

        public bool saveOKimageData, saveNGimageData;
        public bool saveOKimage, saveNGimage;
        public bool saveOKimageGray, saveNGimageGray;
        public string imagePath = "D:\\image";
        
        // 保留数据期限，单位：日
        public int saveLimitTime = 30;


    }

    [Serializable]
    public class CharOCR
    {
        public string Name;
        public double OCRScore = 0.8;
        public CharOCR() { }
        public CharOCR(string name)
        {
            this.Name = name;
        }
        public CharOCR(string name, double score)
        {
            this.Name = name;
            this.OCRScore = score;
        }
    }

    [Serializable]
    public class CharModel
    {
        public string Name;
        public double ModelScore = 0.8;
        /// <summary>
        /// X(上下)向补偿量
        /// </summary>
        public double Xoffset;
        /// <summary>
        /// Y(左右)向补偿量
        /// </summary>
        public double Yoffset;
        public CharModel() { }
        public CharModel(string name)
        {
            this.Name = name;
        }
        public CharModel(string name, double score)
        {
            this.Name = name;
            this.ModelScore = score;
        }
        public CharModel(string name, double score, double xOffset, double yOffset)
        {
            this.Name = name;
            this.ModelScore = score;
            this.Xoffset = xOffset;
            this.Yoffset = yOffset;
        }
    }

    [Serializable]
    public class Defect
    {
        public GeneralDefect generalDefect = new GeneralDefect();
        public Dictionary<string, HRegion> Regions = new Dictionary<string, HRegion>();
    }
    [Serializable]
    public class GeneralDefect
    {
        //缺陷
        public bool 动态阈值 = false; public int 均值大小 = 5, 差异阈值 = 50, 填充面积;
        public bool enabled; public bool enabledAngle = true; public string color = "red"; public int gray = 600;
        public double closing = 4.5; public double opening = 4.5; public double area = 500;

        //起始位独立
        public bool otherParam; public int otherGray = 600; public double otherOpening = 4.5; public double otherArea = 500;

        //按照字符来划分参数
        public bool aloneParam = false;
        public List<string> ocrKey = new List<string>();
        public List<int> aloneCharGray = new List<int>();
        public List<double> aloneCharOpening = new List<double>();
        public List<double> aloneCharArea = new List<double>();


    }

    [Serializable]
    public class Depth
    {
        public Skip skip = new Skip();
        public Dictionary<string, GeneralDepth> generalDepth = new Dictionary<string, GeneralDepth>();
        public Dictionary<string, HXLDCont> HXLDConts = new Dictionary<string, HXLDCont>();
    }
    [Serializable]
    public class GeneralDepth
    {
        public string key;
        //槽深
        public int step = 5, halfLength = 30, halfWidth = 3;
        public double percentH = 0, percentL = 0, k = 1, b = 0;
        public double[] rows, cols, tangents;
    }
    public class DepthInform
    {
        public double[] row = new double[0],
            column = new double[0],
            angle = new double[0];

        public double[] depth = new double[0];

        public int[] halfLength = new int[0],
            halfWidth = new int[0];

        int _length = 0;
        public int Length => _length;

        public DepthInform(int length)
        {
            row = new double[length];
            column = new double[length];
            angle = new double[length];
            depth = new double[length];
            halfLength = new int[length];
            halfWidth = new int[length];
            _length = length;
        }

        public void Add(DepthInform inform)
        {
            row = row.Concat(inform.row).ToArray();
            column = column.Concat(inform.column).ToArray();
            angle = angle.Concat(inform.angle).ToArray();
            depth = depth.Concat(inform.depth).ToArray();
            halfLength = halfLength.Concat(inform.halfLength).ToArray();
            halfWidth = halfWidth.Concat(inform.halfWidth).ToArray();
            _length += inform.Length;
        }
    }
    [Serializable]
    public class KB
    {
        public int Index;
        public double k = 1, b = 0;
        public KB(int index) { this.Index = index; }
        KB() { }
    }

    [Serializable]
    public class Width
    {
        public Skip skip = new Skip();
        public Dictionary<string, GeneralWidth> generalWidth = new Dictionary<string, GeneralWidth>();
        public Dictionary<string, HXLDCont> HXLDConts = new Dictionary<string, HXLDCont>();
    }
    [Serializable]
    public class Skip
    {
        public int skipMinCount = 0, skipMaxCount = 0;
    }
    [Serializable]
    public class GeneralWidth
    {
        public string key;
        //槽宽
        public int step = 5, halfLength = 30, halfWidth = 3, threshold = 100;
        public double[] rows, cols, tangents;
    }
    public class WidthInform
    {
        public double[] row = new double[0],
            column = new double[0],
            angle = new double[0];

        public double[] rowEdge1 = new double[0],
            columnEdge1 = new double[0];

        public double[] rowEdge2 = new double[0],
            columnEdge2 = new double[0];

        public double[] width = new double[0];

        public int[] halfLength = new int[0],
            halfWidth = new int[0];

        int _length = 0;
        public int Length => _length;

        public WidthInform(int length)
        {
            row = new double[length];
            column = new double[length];
            angle = new double[length];
            rowEdge1 = new double[length];
            columnEdge1 = new double[length];
            rowEdge2 = new double[length];
            columnEdge2 = new double[length];
            width = new double[length];
            halfLength = new int[length];
            halfWidth = new int[length];
            _length = length;
        }

        public void Add(WidthInform inform)
        {
            row = row.Concat(inform.row).ToArray();
            column = column.Concat(inform.column).ToArray();
            angle = angle.Concat(inform.angle).ToArray();
            rowEdge1 = rowEdge1.Concat(inform.rowEdge1).ToArray();
            columnEdge1 = columnEdge1.Concat(inform.columnEdge1).ToArray();
            rowEdge2 = rowEdge2.Concat(inform.rowEdge2).ToArray();
            columnEdge2 = columnEdge2.Concat(inform.columnEdge2).ToArray();
            width = width.Concat(inform.width).ToArray();
            halfLength = halfLength.Concat(inform.halfLength).ToArray();
            halfWidth = halfWidth.Concat(inform.halfWidth).ToArray();
            _length += inform.Length;
        }
    }
    [Serializable]
    public class Data
    {
        public string[] Value;
        public double[] X;
        public double[] Y;
        public double[] Angle;
        public double[] IntervalX;
        public double[] IntervalY;
        /// <summary>按字符顺序保存外接矩形高度，单位为毫米，保留两位小数；未测得的项为 NaN，旧二进制记录可为空。</summary>
        [OptionalField]
        public double[] CharacterHeights;
        public double levelness;
        public double[] Depth;
        public Dictionary<string, bool[]> DefectResults = new Dictionary<string, bool[]>();
        public double[] DepthMin;
        public double[] DepthMax;
        public double[] WidthMin;
        public double[] WidthMax;
        public double xAll;
        public double yAll;
        public double angleAll;
        public int lengthAll;
    }
    [Serializable]
    public class bResult
    {
        public bool[] Value = new bool[0];
        public bool[] X = new bool[0];
        public bool[] Y = new bool[0];
        public bool[] Angle = new bool[0];
        public bool[] IntervalX = new bool[0];
        public bool[] IntervalY = new bool[0];
        /// <summary>按字符顺序保存高度判定，true 表示符合对应的高度区间；旧二进制记录可为空。</summary>
        [OptionalField]
        public bool[] CharacterHeight;
        public bool levelness;
        public bool[] Depth = new bool[0];
        public bool[] DefectResult = new bool[0];
        public bool[] DepthMin = new bool[0];
        public bool[] DepthMax = new bool[0];
        public bool[] WidthMin = new bool[0];
        public bool[] WidthMax = new bool[0];
        public bool xAll;
        public bool yAll;
        public bool angleAll;
        /// <summary>
        /// 整体长度
        /// </summary>
        public bool lengthAll;
        /// <summary>
        /// 各位置结果
        /// </summary>
        public int iResult;
        /// <summary>
        /// 总结果
        /// </summary>
        public bool Result;
    }
    #endregion


    public class CarNameIdSet
    {
        public Dictionary<Guid, Car> Cars = new Dictionary<Guid, Car>();

        public string ErrMsg => _errMsg;
        string _errMsg = string.Empty;

        public void ShowCarSetForm(string[] CamParamNames)
        {
            Load();
            FormCarSet fcs = new FormCarSet(Cars, CamParamNames);
            if (System.Windows.Forms.DialogResult.Yes == fcs.ShowDialog())
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\Project\\";
                //改名//删除
                foreach (var item in Cars.Keys)
                {
                    if (fcs.NewCars.ContainsKey(item))
                    {
                        if (Cars[item].Name != fcs.NewCars[item].Name)
                        {
                            //修改文件夹名称Cars[item].Name→fcs.NewCars[item].Name
                            string oldPath = basePath + Cars[item].Name;
                            string newPath = basePath + fcs.NewCars[item].Name;

                            if (Directory.Exists(oldPath))
                            {
                                if (!Directory.Exists(newPath))
                                {
                                    Directory.Move(oldPath, newPath);
                                }
                            }
                            else
                            {
                                if (!Directory.Exists(newPath))
                                {
                                    Directory.CreateDirectory(newPath);
                                }
                            }
                        }
                    }
                    else
                    {
                        //删除文件夹名称Cars[item].Name
                        if (Directory.Exists(basePath + Cars[item].Name))
                        {
                            Directory.Delete(basePath + Cars[item].Name, true);
                        }
                    }
                }
                //添加
                foreach (var item in fcs.NewCars.Keys)
                {
                    if (!Cars.ContainsKey(item))
                    {
                        //添加fcs.NewCars[item].Name
                        Directory.CreateDirectory(basePath + fcs.NewCars[item].Name);
                    }
                }
                Cars = fcs.NewCars;
                Save();
            }

        }
        public bool Load()
        {
            bool result = true;
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";
                string fPath = basePath + "CarID";
                if (File.Exists(fPath))
                {
                    using (FileStream stream = new FileStream(fPath, FileMode.OpenOrCreate))
                    {
                        BinaryFormatter bf = new BinaryFormatter();
                        Cars = (Dictionary<Guid, Car>)bf.Deserialize(stream);
                    }
                    if (Cars == null)
                    {
                        Cars = new Dictionary<Guid, Car>();
                        result = false;
                        _errMsg = fPath + "文件格式异常";
                    }
                }
                else
                {
                    Cars = new Dictionary<Guid, Car>();
                    result = false;
                    _errMsg = fPath + "文件不存在";
                }
            }
            catch (Exception ex)
            {
                Cars = new Dictionary<Guid, Car>();
                result = false;
                _errMsg = ex.ToString();
            }
            if (!result)
            {
                result = true;
                try
                {
                    string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";
                    string fPath = basePath + "CarID_bak";
                    if (File.Exists(fPath))
                    {
                        using (FileStream stream = new FileStream(fPath, FileMode.OpenOrCreate))
                        {
                            BinaryFormatter bf = new BinaryFormatter();
                            Cars = (Dictionary<Guid, Car>)bf.Deserialize(stream);
                        }
                        if (Cars == null)
                        {
                            Cars = new Dictionary<Guid, Car>();
                            result = false;
                        }
                        else
                        {
                            File.Copy(fPath, basePath + "CarID", true);
                        }
                    }
                    else
                    {
                        Cars = new Dictionary<Guid, Car>();
                        result = false;
                    }
                }
                catch (Exception ex)
                {
                    Cars = new Dictionary<Guid, Car>();
                    result = false;
                }
            }

            return result;
        }
        bool Save()
        {
            bool result = true;
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";
                if (!Directory.Exists(basePath))
                {
                    Directory.CreateDirectory(basePath);
                }
                string fPath = basePath + "CarID";
                using (FileStream stream = new FileStream(fPath, FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(stream, Cars);
                }
                File.Copy(fPath, basePath + "CarID_bak", true);
            }
            catch (Exception ex)
            {
                result = false;
                _errMsg = ex.ToString();
            }
            return result;
        }

        public string[] LoadName()
        {
            List<string> names = new List<string>();
            if (Load())
            {
                foreach (var item in Cars.Values)
                {
                    names.Add(item.Name);
                }
            }
            return names.ToArray();
        }
    }

    [Serializable]
    public class Car
    {
        public string Name;
        public List<int> IDs;
        public string CamParamName;
        public Car() { }
        public Car(string name, List<int> ids, string camParamName)
        {
            this.Name = name;
            this.IDs = ids;
            this.CamParamName = camParamName;
        }
    }
}
