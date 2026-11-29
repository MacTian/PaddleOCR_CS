using System;

namespace CV_app.Core
{
    public struct ImageResizePlan
    {
        public bool NeedsResize { get; set; }
        public double Scale { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public static class ImageResizeCalculator
    {
        public static ImageResizePlan Calculate(
            int width,
            int height,
            int minimumDimension)
        {
            if (width <= 0 || height <= 0 || minimumDimension <= 0)
                throw new ArgumentOutOfRangeException("width", "图像和最小尺寸必须大于零。");

            int smallest = Math.Min(width, height);
            if (smallest >= minimumDimension)
            {
                return new ImageResizePlan
                {
                    NeedsResize = false,
                    Scale = 1d,
                    Width = width,
                    Height = height
                };
            }

            double scale = (double)minimumDimension / smallest;
            return new ImageResizePlan
            {
                NeedsResize = true,
                Scale = scale,
                Width = (int)Math.Round(width * scale),
                Height = (int)Math.Round(height * scale)
            };
        }
    }
}
