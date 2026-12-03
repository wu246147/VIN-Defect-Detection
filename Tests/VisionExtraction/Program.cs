using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Serialization;
using HalconDotNet;
using VisionLin;

/// <summary>
/// 独立字符框回归测试入口，使用真实 HALCON 合成图验证分割、外扩、资源缓存、结果判定和设置兼容性。
/// 不连接相机、不加载生产模型、不写入生产配置；必须在 STA 线程运行界面检查。
/// </summary>
internal static class Program
{
    /// <summary>本次执行中已通过的断言数量，仅由主测试线程递增。</summary>
    private static int passed;

    /// <summary>依次执行算法、判定、XML 和界面回归，失败时输出异常并返回非零退出码。</summary>
    /// <param name="args">可选第一个参数为设置页预览 PNG 的输出绝对路径；未提供时不输出图片。</param>
    /// <returns>全部验证成功返回 0；任何验证或 HALCON 运行失败返回 1。</returns>
    /// <remarks>仅操作合成图及独立测试输出；HALCON 与界面资源在验证结束时释放。</remarks>
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            Segmentation();
            Morphology();
            ResultChecks();
            CharacterHeightChecks();
            SettingsAndUi(args.Length == 0 ? null : args[0]);
            Console.WriteLine("通过断言：" + passed);
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    /// <summary>验证不等尺寸、不等间距、每帧位置变化、重叠外扩、边界裁剪、数量异常和两种阈值模式。</summary>
    /// <remarks>合成字符均为矩形，避免依赖生产 OCR 模型；所有视觉缓存和输入图像在结束时释放。</remarks>
    private static void Segmentation()
    {
        Vision vision = new Vision();
        GeneralSet settings = new GeneralSet
        {
            independentRectangles = true, count = 3, min = 100, max = 255, colsing = 0,
            剔除面积 = 10, independentMaxArea = 1000, rectangleExpandX = 10, rectangleExpandY = 4
        };
        try
        {
            using (HImage image = Image(new[,] { { 10, 5, 30, 10 }, { 12, 28, 35, 39 }, { 8, 76, 32, 91 }, { 1, 50, 1, 50 } }))
            {
                HRegion[] regions = vision.ExtractConfiguredCharacters(image, settings, 20, 5, 28, 85, out HRegion[] boxes, out PointF[] points);
                Bounds(boxes[0], 6, 0, 34, 20);
                Bounds(boxes[1], 8, 18, 39, 49);
                Bounds(boxes[2], 4, 66, 36, 101);
                Check(regions.Length == 3 && regions[0].Area.D == 126 && regions[1].Area.D == 288, "面积筛选或逐字符区域不正确");
                Check(Math.Abs(points[1].X - 22.85) < 0.001 && points[1].Y == 33.5f, "上下基准未按实际列坐标沿标准线计算");
                settings.rectangleExpandX = 30;
                regions = vision.ExtractConfiguredCharacters(image, settings, 20, 5, 28, 85, out boxes, out points);
                Check(regions[0].Area.D == 126 && regions[1].Area.D == 288, "重叠扩展框混入邻字");
                settings.rectangleExpandX = 0;
                settings.rectangleExpandY = 0;
                vision.ExtractConfiguredCharacters(image, settings, 20, 5, 28, 85, out boxes, out points);
                Bounds(boxes[1], 12, 28, 35, 39);

                settings.count = 4;
                try
                {
                    vision.ExtractConfiguredCharacters(image, settings, 20, 5, 28, 85, out boxes, out points);
                    throw new Exception("数量不符未报错");
                }
                catch (InvalidOperationException)
                {
                    Check(settings.count == 4 && vision._regions == null && vision._rectangles == null && vision._basePoints == null,
                        "数量异常改写配置或保留了上一帧区域");
                }
                settings.count = 3;
                settings.min = 200;
                settings.max = 0;
                using (HImage reversed = image.ScaleImage(1.0, 20.0))
                    Check(vision.ExtractConfiguredCharacters(reversed, settings, 20, 5, 28, 85, out boxes, out points).Length == 3, "反向阈值不兼容");
            }

            settings.min = 100;
            settings.max = 255;
            using (HImage empty = Image(new int[0, 4]))
            {
                try
                {
                    vision.ExtractConfiguredCharacters(empty, settings, 20, 5, 28, 85, out HRegion[] boxes, out PointF[] points);
                    throw new Exception("空图未触发数量异常");
                }
                catch (InvalidOperationException) { Check(vision._regions == null, "空图保留旧区域"); }
                settings.independentMaxArea = settings.剔除面积 - 1;
                try
                {
                    vision.ExtractConfiguredCharacters(empty, settings, 20, 5, 28, 85, out HRegion[] boxes, out PointF[] points);
                    throw new Exception("面积上下限无效时未报错");
                }
                catch (ArgumentException) { Check(vision._rectangles == null, "参数异常保留旧检测框"); }
                settings.independentMaxArea = 1000;
            }
            using (HImage next = Image(new[,] { { 4, 2, 15, 7 }, { 15, 44, 34, 58 }, { 9, 90, 20, 110 } }))
            {
                vision.ExtractConfiguredCharacters(next, settings, 20, 5, 28, 85, out HRegion[] boxes, out PointF[] points);
                Bounds(boxes[1], 15, 44, 34, 58);
                settings.rectangleExpandX = settings.rectangleExpandY = 1000;
                vision.ExtractConfiguredCharacters(next, settings, 20, 5, 28, 85, out boxes, out points);
                Bounds(boxes[2], 0, 0, 59, 119);
                settings.independentMaxArea = 200;
                settings.count = 1;
                vision.ExtractConfiguredCharacters(next, settings, 20, 5, 28, 85, out boxes, out points);
                Check(vision._regions[0].Area.D == 72, "面积上限未剔除较大连通域");
            }

            settings.count = 1;
            settings.independentMaxArea = 1000;
            settings.动态阈值 = true;
            settings.均值大小 = 11;
            settings.差异阈值 = 40;
            settings.剔除面积 = 1;
            using (HImage dynamicImage = Image(new[,] { { 20, 30, 22, 32 } }))
                Check(vision.ExtractConfiguredCharacters(dynamicImage, settings, 20, 5, 28, 85, out HRegion[] boxes, out PointF[] points).Length == 1,
                    "动态阈值独立分割失败");

            settings.independentRectangles = false;
            settings.动态阈值 = false;
            settings.min = 100;
            settings.max = 255;
            settings.halfWidth = 6;
            settings.halfHeight = 8;
            using (HImage single = Image(new[,] { { 20, 30, 22, 32 } }))
            {
                vision.ExtractConfiguredCharacters(single, settings, 21, 31, 21, 31, out HRegion[] boxes, out PointF[] points);
                Bounds(boxes[0], 13, 25, 29, 37);
                Check(points[0] == new PointF(21, 31), "统一模式单字符基准无效");
            }
        }
        finally { vision.ClearHImageMemory(); }
    }

    /// <summary>验证开运算去除小噪声、闭运算连接断笔及按面积填充孔洞的配置实际生效。</summary>
    /// <remarks>每个场景独立构图，结束时释放所有区域、图像及视觉缓存。</remarks>
    private static void Morphology()
    {
        Vision vision = new Vision();
        GeneralSet settings = new GeneralSet { independentRectangles = true, count = 1, min = 100, max = 255, colsing = 0, 剔除面积 = 0 };
        try
        {
            using (HImage noise = Image(new[,] { { 15, 20, 35, 40 }, { 3, 80, 3, 80 } }))
            {
                settings.openingRadius = 1.5;
                Check(vision.ExtractConfiguredCharacters(noise, settings, 25, 30, 25, 30, out HRegion[] boxes, out PointF[] points).Length == 1,
                    "开运算未去除孤立噪声");
            }
            settings.openingRadius = 0;
            settings.colsing = 2.5;
            using (HImage broken = Image(new[,] { { 15, 20, 35, 25 }, { 15, 28, 35, 33 } }))
                Check(vision.ExtractConfiguredCharacters(broken, settings, 25, 25, 25, 25, out HRegion[] boxes, out PointF[] points).Length == 1,
                    "闭运算未连接断笔");

            settings.colsing = 0;
            using (HRegion outer = new HRegion(10.0, 10.0, 30.0, 30.0))
            using (HRegion hole = new HRegion(18.0, 18.0, 20.0, 20.0))
            using (HRegion ring = outer.Difference(hole))
            using (HImage blank = new HImage())
            {
                blank.GenImageConst("byte", 120, 60);
                using (HImage image = blank.PaintRegion(ring, 200.0, "fill"))
                {
                    settings.填充面积 = 0;
                    double unfilled = vision.ExtractConfiguredCharacters(image, settings, 20, 20, 20, 20, out HRegion[] boxes, out PointF[] points)[0].Area.D;
                    settings.填充面积 = 9;
                    double filled = vision.ExtractConfiguredCharacters(image, settings, 20, 20, 20, 20, out boxes, out points)[0].Area.D;
                    Check(filled - unfilled == 9, "孔洞面积填充阈值未生效");
                }
            }
        }
        finally { vision.ClearHImageMemory(); }
    }

    /// <summary>确认独立模式只豁免逐字符左右字偏，统一模式左右字偏、独立模式上下及整体左右偏移仍能导致 NG。</summary>
    private static void ResultChecks()
    {
        Vision vision = new Vision();
        GeneralSet settings = new GeneralSet { independentRectangles = true, depthMin = 0, depthMax = 1 };
        Data data = new Data
        {
            Value = new[] { "A" }, X = new[] { 0.0 }, Y = new[] { 10000.0 }, Angle = new[] { 0.0 },
            IntervalX = new double[0], IntervalY = new double[0], Depth = new[] { 0.0 },
            DefectResults = new Dictionary<string, bool[]>(), DepthMin = new double[1], DepthMax = new double[1],
            WidthMin = new double[1], WidthMax = new double[1]
        };
        Check(vision.GetResult(data, settings).Result, "独立模式仍因逐字符左右字偏判 NG");
        settings.independentRectangles = false;
        Check(!vision.GetResult(data, settings).Y[0] && !vision.GetResult(data, settings).Result, "统一模式左右字偏被意外关闭");
        settings.independentRectangles = true;
        data.X[0] = 10000;
        Check(!vision.GetResult(data, settings).X[0] && !vision.GetResult(data, settings).Result, "上下字偏被意外关闭");
        data.X[0] = 0;
        data.yAll = 10000;
        Check(!vision.GetResult(data, settings).yAll && !vision.GetResult(data, settings).Result, "整体左右偏移被意外关闭");
    }

    /// <summary>使用三个不同高度的合成字符验证两种提取模式的测量、首尾区间选择、闭区间及字符结果位。</summary>
    /// <remarks>只使用内存图像和合成匹配数据，最终释放图像及提取缓存。</remarks>
    private static void CharacterHeightChecks()
    {
        Vision vision = new Vision();
        GeneralSet settings = new GeneralSet
        {
            independentRectangles = true, count = 3, min = 100, max = 255, colsing = 0,
            rectangleExpandY = 5, halfHeight = 20, halfWidth = 10, xScale = 0.2, yScale = 0.02,
            depthMin = 0, depthMax = 1, characterHeightMin = 3, characterHeightMax = 3,
            endCharacterHeightMin = 4, endCharacterHeightMax = 4.2
        };
        try
        {
            using (HImage image = Image(new[,] { { 16, 10, 35, 17 }, { 17, 47, 31, 54 }, { 20, 83, 40, 90 } }))
            {
                HRegion[] regions = vision.ExtractConfiguredCharacters(image, settings, 28, 14, 28, 86, out _, out _);
                double[] heights = vision.GetCharacterHeights(regions, settings.xScale);
                Check(heights[0] == 4 && heights[1] == 3 && heights[2] == 4.2, "高度未按原始外接矩形及行比例计算");

                settings.independentRectangles = false;
                regions = vision.ExtractConfiguredCharacters(image, settings, 28, 14, 28, 86, out _, out _);
                heights = vision.GetCharacterHeights(regions, settings.xScale);
                Check(heights[0] == 4 && heights[1] == 3 && heights[2] == 4.2, "统一检测框尺寸影响了字符高度");

                Data data = new Data
                {
                    Value = new[] { "A", "B", "C" }, X = new double[3], Y = new double[3],
                    Angle = new double[3], IntervalX = new double[2], IntervalY = new[] { 425.0, 425.0 },
                    Depth = new double[3], CharacterHeights = heights
                };
                Check(vision.GetResult(data, settings).Result, "字符高度等于上下界时应合格");

                settings.characterHeightMax = 2.99;
                bResult result = vision.GetResult(data, settings);
                Check(!result.Result && !result.CharacterHeight[1] && result.iResult == 5, "中间字符超限未影响对应结果位");
                settings.characterHeightMax = 3;

                settings.endCharacterHeightMax = 4.19;
                result = vision.GetResult(data, settings);
                Check(!result.Result && !result.CharacterHeight[2] && result.iResult == 3, "尾字符超限未影响对应结果位");
                settings.endCharacterHeightMax = 4.2;

                settings.endCharacterHeightMin = 4.01;
                result = vision.GetResult(data, settings);
                Check(!result.Result && !result.CharacterHeight[0] && result.iResult == 6, "首字符超限未影响对应结果位");

                data.CharacterHeights[1] = double.NaN;
                result = vision.GetResult(data, settings);
                Check(!result.CharacterHeight[1], "配置高度阈值后，未测得的字符不应通过");
                using (HRegion singlePixel = new HRegion(0.0, 0.0, 0.0, 0.0))
                using (HRegion empty = new HRegion())
                {
                    empty.GenEmptyRegion();
                    heights = vision.GetCharacterHeights(new[] { singlePixel, empty }, settings.xScale);
                    Check(heights[0] == 0.2 && double.IsNaN(heights[1]), "单像素和空区域的高度边界处理错误");
                }
            }
        }
        finally { vision.ClearHImageMemory(); }
    }

    /// <summary>验证旧 XML 默认值、新参数序列化往返及提取和匹配页的配置绑定，可选输出独立模式界面预览。</summary>
    /// <param name="previewPath">预览 PNG 的绝对路径，允许为空；目录必须已存在。</param>
    /// <remarks>不调用生产配置保存，不创建相机连接；仅创建内存配置和离屏 WinForms 控件。</remarks>
    private static void SettingsAndUi(string previewPath)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(GeneralSet));
        GeneralSet legacy = (GeneralSet)serializer.Deserialize(new StringReader("<GeneralSet><count>17</count></GeneralSet>"));
        Check(!legacy.independentRectangles && legacy.count == 17 && legacy.independentMaxArea == 10000000,
            "旧模板未保持统一框默认行为");
        Check(legacy.characterHeightMin == 0 && legacy.characterHeightMax == 10000 &&
            legacy.endCharacterHeightMin == 0 && legacy.endCharacterHeightMax == 10000, "旧模板的高度范围默认值错误");
        Param param = new Param { NowCarName = "测试" };
        param.vision.sets.Add("测试", new Setting("测试"));
        GeneralSet settings = param.vision.sets["测试"].gSet;
        using (var view = new _2UserControlExtract(param))
        {
            ComboBox mode = Field<ComboBox>(view, "comboBoxRectangleMode");
            Check(mode.SelectedIndex == 0 && !Field<NumericUpDown>(view, "numericUpDownOpening").Enabled &&
                Field<NumericUpDown>(view, "numericUpDownHalfWidth").Enabled, "统一模式控件状态错误");
            mode.SelectedIndex = 1;
            Field<NumericUpDown>(view, "numericUpDownOpening").Value = 2.5m;
            Field<NumericUpDown>(view, "numericUpDownMaxArea").Value = 12345;
            Field<NumericUpDown>(view, "numericUpDownExpandX").Value = 12;
            Field<NumericUpDown>(view, "numericUpDownExpandY").Value = 7;
            Check(settings.independentRectangles && settings.openingRadius == 2.5 && settings.independentMaxArea == 12345 &&
                settings.rectangleExpandX == 12 && settings.rectangleExpandY == 7 && param.isAlter &&
                !Field<NumericUpDown>(view, "numericUpDownHalfWidth").Enabled, "界面修改未写入配置或模式联动失败");
            using (var matching = new _4UserControlMatching(param))
            {
                Check(!Field<NumericUpDown>(matching, "numericUpDown_yDeviation").Enabled, "独立模式匹配页仍启用左右字偏公差输入");
                NumericUpDown spacing = Field<NumericUpDown>(matching, "numericUpDown_intervalYMin");
                NumericUpDown height = Field<NumericUpDown>(matching, "numericUpDown_characterHeightMin");
                NumericUpDown endHeight = Field<NumericUpDown>(matching, "numericUpDown_endCharacterHeightMin");
                Check(spacing.Bottom <= height.Top && height.Bottom <= endHeight.Top,
                    $"高度输入未依次排在字符间距下方：{spacing.Bounds}、{height.Bounds}、{endHeight.Bounds}");
                Check(height.DecimalPlaces == spacing.DecimalPlaces && height.Increment == spacing.Increment &&
                    endHeight.DecimalPlaces == spacing.DecimalPlaces && endHeight.Increment == spacing.Increment,
                    "高度输入的精度或步进与字符间距设置不符");
                height.Value = 4.25m;
                endHeight.Value = 3.75m;
                Field<NumericUpDown>(matching, "numericUpDown_characterHeightMax").Value = 5.25m;
                Field<NumericUpDown>(matching, "numericUpDown_endCharacterHeightMax").Value = 4.5m;
                Check(settings.characterHeightMin == 4.25 && settings.characterHeightMax == 5.25 &&
                    settings.endCharacterHeightMin == 3.75 && settings.endCharacterHeightMax == 4.5, "高度输入未同步到车型配置");
            }
            using (StringWriter text = new StringWriter())
            {
                serializer.Serialize(text, settings);
                GeneralSet restored = (GeneralSet)serializer.Deserialize(new StringReader(text.ToString()));
                Check(restored.independentRectangles && restored.openingRadius == 2.5 && restored.independentMaxArea == 12345 &&
                    restored.rectangleExpandX == 12 && restored.rectangleExpandY == 7, "新增参数 XML 往返丢失");
                Check(restored.characterHeightMin == 4.25 && restored.characterHeightMax == 5.25 &&
                    restored.endCharacterHeightMin == 3.75 && restored.endCharacterHeightMax == 4.5, "两组高度阈值 XML 往返丢失");
            }
            if (previewPath != null)
            {
                // 子控件建立真实句柄后再离屏绘制，避免 NumericUpDown 和 ComboBox 的内容在预览中为空。
                using (Form host = new Form { ShowInTaskbar = false, Opacity = 0, ClientSize = view.Size })
                {
                    host.Controls.Add(view);
                    host.Show();
                    Application.DoEvents();
                    using (Bitmap preview = new Bitmap(view.Width, view.Height))
                    {
                        view.DrawToBitmap(preview, view.ClientRectangle);
                        preview.Save(previewPath);
                    }
                    host.Controls.Remove(view);
                    host.Close();
                }
            }
            mode.SelectedIndex = 0;
            Check(!settings.independentRectangles && settings.rectangleExpandX == 12, "切换模式丢失独立参数");
            using (var matching = new _4UserControlMatching(param))
            {
                Check(Field<NumericUpDown>(matching, "numericUpDown_yDeviation").Enabled, "统一模式左右字偏公差输入未恢复");
                Check(Field<NumericUpDown>(matching, "numericUpDown_characterHeightMin").Value == 4.25m &&
                    Field<NumericUpDown>(matching, "numericUpDown_characterHeightMax").Value == 5.25m &&
                    Field<NumericUpDown>(matching, "numericUpDown_endCharacterHeightMin").Value == 3.75m &&
                    Field<NumericUpDown>(matching, "numericUpDown_endCharacterHeightMax").Value == 4.5m,
                    "重新打开匹配页未恢复两组高度阈值");
            }
        }
        param.vision.ClearHImageMemory();
    }

    /// <summary>用若干亮矩形在黑底图上构造可重复的字符连通域。</summary>
    /// <param name="bounds">每行依次为上、左、下、右的整数像素坐标，矩形须位于 120×60 图像内。</param>
    /// <returns>由调用方负责释放的 byte 类型合成图像。</returns>
    /// <remarks>每次绘制后释放被替换的图像；异常时释放尚未移交的图像。</remarks>
    private static HImage Image(int[,] bounds)
    {
        HImage image = new HImage();
        try
        {
            image.GenImageConst("byte", 120, 60);
            for (int i = 0; i < bounds.GetLength(0); i++)
            {
                using (HRegion region = new HRegion((double)bounds[i, 0], bounds[i, 1], bounds[i, 2], bounds[i, 3]))
                {
                    HImage next = image.PaintRegion(region, 200.0, "fill");
                    image.Dispose();
                    image = next;
                }
            }
            return image;
        }
        catch { image.Dispose(); throw; }
    }

    /// <summary>断言检测框的轴对齐边界与预期一致。</summary>
    /// <param name="box">待检查的有效区域，本方法不释放。</param>
    /// <param name="top">预期上边界行坐标。</param>
    /// <param name="left">预期左边界列坐标。</param>
    /// <param name="bottom">预期下边界行坐标。</param>
    /// <param name="right">预期右边界列坐标。</param>
    /// <exception cref="Exception">实际边界与预期不同。</exception>
    private static void Bounds(HRegion box, int top, int left, int bottom, int right)
    {
        box.SmallestRectangle1(out int actualTop, out int actualLeft, out int actualBottom, out int actualRight);
        Check(actualTop == top && actualLeft == left && actualBottom == bottom && actualRight == right,
            $"检测框边界不符：实际 {actualTop},{actualLeft},{actualBottom},{actualRight}，预期 {top},{left},{bottom},{right}");
    }

    /// <summary>读取设置页私有输入控件以验证用户界面和配置的实际绑定。</summary>
    /// <typeparam name="T">预期控件或字段类型，必须与字段运行时类型兼容。</typeparam>
    /// <param name="view">已构造的设置页实例。</param>
    /// <param name="name">需要检查的私有实例字段名称。</param>
    /// <returns>字段值，不转移控件所有权。</returns>
    private static T Field<T>(object view, string name)
    {
        return (T)view.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(view);
    }

    /// <summary>检查一个回归条件，成功时累加断言数，失败时保留业务原因抛出异常。</summary>
    /// <param name="condition">必须成立的条件。</param>
    /// <param name="message">条件失败时的中文错误说明。</param>
    /// <exception cref="Exception">条件不成立。</exception>
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        passed++;
    }
}
