using System;

namespace CV_app.Core
{
    public static class TemplateMatchPolicy
    {
        public static bool TryResolveSearchRegion(
            int imageWidth,
            int imageHeight,
            int x,
            int y,
            int width,
            int height,
            int templateWidth,
            int templateHeight,
            out PixelRectangle region,
            out string error)
        {
            region = new PixelRectangle();
            error = "";

            if (imageWidth <= 0 || imageHeight <= 0)
            {
                error = "图像尺寸无效。";
                return false;
            }

            if (templateWidth <= 0 || templateHeight <= 0)
            {
                error = "模板尺寸无效，请重新创建模板。";
                return false;
            }

            if (width <= 0 || height <= 0)
            {
                region = new PixelRectangle(0, 0, imageWidth, imageHeight);
                return true;
            }

            if (x < 0 || y < 0 || width < templateWidth || height < templateHeight)
            {
                error = "搜索区域必须位于图像内，且不能小于模板。";
                return false;
            }

            if ((long)x + width > imageWidth || (long)y + height > imageHeight)
            {
                error = "搜索区域超出图像边界。";
                return false;
            }

            region = new PixelRectangle(x, y, width, height);
            return true;
        }

        public static bool TryResolveOcrRegion(
            int imageWidth,
            int imageHeight,
            int matchX,
            int matchY,
            int templateWidth,
            int templateHeight,
            int offsetX,
            int offsetY,
            int regionWidth,
            int regionHeight,
            out PixelRectangle region,
            out string error)
        {
            region = new PixelRectangle();
            error = "";

            int width = regionWidth > 0 ? regionWidth : templateWidth;
            int height = regionHeight > 0 ? regionHeight : templateHeight;
            int x = matchX - offsetX;
            int y = matchY - offsetY;

            if (width <= 0 || height <= 0 || x < 0 || y < 0)
            {
                error = "OCR 区域参数无效。";
                return false;
            }

            if ((long)x + width > imageWidth || (long)y + height > imageHeight)
            {
                error = "OCR 区域超出图像边界。";
                return false;
            }

            region = new PixelRectangle(x, y, width, height);
            return true;
        }

        public static bool IsMatchAccepted(double matchScore, double threshold)
        {
            if (double.IsNaN(matchScore) || double.IsInfinity(matchScore))
                return false;
            if (double.IsNaN(threshold) || threshold < 0 || threshold > 1)
                return false;
            return matchScore >= threshold;
        }
    }
}
