using System;

namespace Camera
{
    // SDK 的坐标分辨率为 nm，偏移为 μm；项目原始高度单位为 10 nm。
    internal sealed class LmiFrame
    {
        public const int InvalidHeight = -1000000000;
        public int Width, Height;
        public double XInterval, YInterval;
        public int[] Heights;
        public byte[] Gray;

        internal static int[] ConvertHeights(short[] ranges, int zResolution, int zOffset)
        {
            if (zResolution <= 0) throw new ArgumentException("设备返回的 Z 分辨率无效。");
            var result = new int[ranges.Length];
            for (int i = 0; i < result.Length; i++)
            {
                if (ranges[i] == short.MinValue) { result[i] = InvalidHeight; continue; }
                // 使用 64 位中间值，避免大偏移或负高度溢出。
                double value = (long)zOffset * 100.0 + (long)ranges[i] * zResolution / 10.0;
                if (value <= int.MinValue || value > int.MaxValue || Math.Round(value) == InvalidHeight)
                    throw new ArgumentException("设备高度超出项目原始高度格式可表达的范围。");
                result[i] = (int)Math.Round(value);
            }
            return result;
        }

        internal LmiFrame Crop(LmiSubParam param)
        {
            int columns = param.ImageColumns == 0 ? Width : param.ImageColumns;
            long firstRow = (long)param.StartOffset + param.ImageOffset;
            if (columns <= 0 || columns > Width || firstRow + param.ImageRows > Height || Heights == null || Heights.Length != checked(Width * Height))
                throw new ArgumentException("返回曲面尺寸不足以截取指定图像，请检查采集长度、ROI 和采样间距。");
            if (param.OutputGray && (Gray == null || Gray.Length != Heights.Length))
                throw new ArgumentException("未收到与高度图配对的完整灰度图。");
            var image = new LmiFrame { Width = columns, Height = param.ImageRows, XInterval = XInterval, YInterval = YInterval,
                Heights = new int[checked(columns * param.ImageRows)], Gray = param.OutputGray ? new byte[checked(columns * param.ImageRows)] : null };
            for (int row = 0; row < image.Height; row++)
            {
                int source = checked(((int)firstRow + row) * Width);
                Array.Copy(Heights, source, image.Heights, row * columns, columns);
                if (image.Gray != null) Array.Copy(Gray, source, image.Gray, row * columns, columns);
            }
            return image;
        }

        internal LmiFrame ResampleX(double spacing)
        {
            if (spacing <= 0 || double.IsNaN(spacing) || double.IsInfinity(spacing) || XInterval <= 0 || Width <= 0 || Height <= 0)
                throw new ArgumentException("X 输出间距或曲面分辨率无效。");
            if (Math.Abs(spacing - XInterval) < 1e-9) return this;
            double columns = Math.Floor((Width - 1) * XInterval / spacing + 1e-9) + 1;
            if (columns > int.MaxValue || columns * Height > int.MaxValue) throw new ArgumentException("重采样后的图像过大。");
            int width = (int)columns;
            var result = new LmiFrame { Width = width, Height = Height, XInterval = spacing, YInterval = YInterval,
                Heights = new int[checked(width * Height)], Gray = Gray == null ? null : new byte[checked(width * Height)] };
            for (int x = 0; x < width; x++)
            {
                int sourceX = Math.Min(Width - 1, (int)Math.Round(x * spacing / XInterval));
                for (int y = 0; y < Height; y++)
                {
                    result.Heights[y * width + x] = Heights[y * Width + sourceX];
                    if (Gray != null) result.Gray[y * width + x] = Gray[y * Width + sourceX];
                }
            }
            return result;
        }

        internal static void HeightBounds(LmiFrame[] images, out double min, out double max)
        {
            int low = int.MaxValue, high = int.MinValue;
            foreach (var image in images)
            {
                if (image == null || image.Heights == null) continue;
                foreach (int value in image.Heights)
                {
                    if (value == InvalidHeight) continue;
                    low = Math.Min(low, value); high = Math.Max(high, value);
                }
            }
            if (low > high) throw new InvalidOperationException("曲面没有有效高度点，请检查曝光、ROI 和被测物体。");
            min = low / 100000.0; max = high / 100000.0;
        }

        internal static double ResolveHeightCenter(LmiFrame[] images, double depthRange)
        {
            double min, max;
            HeightBounds(images, out min, out max);
            // 已符合旧接口零中心约定的数据保持原样，不引入不必要的偏移。
            double scale = depthRange / ushort.MaxValue;
            if (Math.Truncate(min / scale) >= short.MinValue + 1 && Math.Truncate(max / scale) <= short.MaxValue) return 0;
            return Math.Round((min + max) * 50000.0) / 100000.0;
        }

        internal LmiFrame WithHeightCenter(double center, double depthScale)
        {
            long origin = (long)Math.Round(center * 100000.0);
            var result = new LmiFrame { Width = Width, Height = Height, XInterval = XInterval, YInterval = YInterval,
                Heights = new int[Heights.Length], Gray = Gray };
            bool represented = false;
            for (int i = 0; i < Heights.Length; i++)
            {
                if (Heights[i] == InvalidHeight) { result.Heights[i] = InvalidHeight; continue; }
                long value = Heights[i] - origin;
                if (value <= int.MinValue || value > int.MaxValue || value == InvalidHeight)
                    throw new InvalidOperationException("减去高度零位后的值超出项目高度格式范围。");
                result.Heights[i] = (int)value;
                double code = Math.Truncate(value / 100000.0 / depthScale);
                if (code >= short.MinValue + 1 && code <= short.MaxValue) represented = true;
            }
            if (!represented)
                throw new InvalidOperationException("固定高度零位与深度视野未覆盖有效高度；请勾选“下次采集确定零位”，或调整高度零位/深度视野。");
            return result;
        }
    }
}
