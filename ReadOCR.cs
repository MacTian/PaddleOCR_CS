using CV_app.Core;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using OcrLiteLib;
using System;
using System.Drawing;
using System.Globalization;

namespace CV_app
{
    internal class ReadOCR
    {
        private readonly Database database = new Database();

        public Rectangle createROI(Mat image)
        {
            string[] info = database.getValue("mark_data").Split('$');
            if (info.Length < 5)
                throw new InvalidOperationException("标刻数据格式不完整。");

            double lasercx = ConvertToDouble(info[1]);
            double lasercy = ConvertToDouble(info[2]);
            double laserca = ConvertToDouble(info[3]);
            double lasercb = ConvertToDouble(info[4]);
            double visionox = ConvertToDouble(database.getValue("visionox"));
            double visionoy = ConvertToDouble(database.getValue("visionoy"));
            double visionor = ConvertToDouble(database.getValue("visionor"));
            double laserox = ConvertToDouble(database.getValue("laserox"));
            double laseroy = ConvertToDouble(database.getValue("laseroy"));
            double scale = ConvertToDouble(database.getValue("scale"));
            double rangex = ConvertToDouble(database.getValue("rangex"));
            double rangey = ConvertToDouble(database.getValue("rangey"));

            double rx = visionox + (lasercx - laserox) * scale
                - visionor - rangex * scale;
            double ry = visionoy - (lasercy - laseroy) * scale
                + visionor + rangey * scale;
            double ra = laserca * scale + rangex * scale * 2;
            double rb = lasercb * scale + rangey * scale * 2;
            var region = new Rectangle(
                (int)rx,
                (int)ry - (int)rb,
                Math.Max(1, (int)ra),
                Math.Max(1, (int)rb));

            CvInvoke.Rectangle(image, region, new MCvScalar(255, 0, 0), 1);
            return region;
        }

        public OcrResult recognizeText(Mat image)
        {
            if (GlobalVar.ocrEngin == null || image == null || image.IsEmpty)
                return null;

            try
            {
                if (image.Height < 96 || image.Width < 96)
                    resizeImage(image);

                lock (GlobalVar.OcrEngineLock)
                {
                    if (GlobalVar.ocrEngin == null)
                        return null;
                    return GlobalVar.ocrEngin.DetectAndRecognize(
                        image,
                        0,
                        1024,
                        0.7f,
                        0.3f,
                        2.0f,
                        true,
                        false);
                }
            }
            catch (Exception ex)
            {
                GlobalVar.log.AppandText("OCR失败：" + ex.Message);
                return null;
            }
        }

        public bool checkResult(string str)
        {
            string expected = database.getValue("lasercontent");
            bool isNg;
            string actual;
            string normalizedExpected;
            bool configurationValid = OcrResultEvaluator.TryEvaluate(
                str,
                expected,
                out isNg,
                out actual,
                out normalizedExpected);

            GlobalVar.log.AppandText("标刻OCR:" + normalizedExpected);
            GlobalVar.log.AppandText("读取OCR:" + actual);

            if (!configurationValid)
            {
                GlobalVar.log.AppandText("OCR比对失败：标刻内容为空");
                GlobalVar.iNG += 1;
                return true;
            }

            if (isNg)
                GlobalVar.iNG += 1;
            return isNg;
        }

        public bool TryMatchTemplate(
            Mat source,
            out Rectangle ocrRegion,
            out string error)
        {
            ocrRegion = new Rectangle();
            error = "";
            Mat template = null;

            try
            {
                if (source == null || source.IsEmpty)
                {
                    error = "采集图像为空。";
                    return false;
                }

                lock (GlobalVar.TemplateLock)
                {
                    if (GlobalVar.templateImg == null
                        || GlobalVar.templateImg.IsEmpty)
                    {
                        error = "模板图片未初始化。";
                        return false;
                    }

                    template = GlobalVar.templateImg.Clone();
                }

                int xstart = ConvertToInt(database.getValue("xstart"));
                int ystart = ConvertToInt(database.getValue("ystart"));
                int swidth = ConvertToInt(database.getValue("swidth"));
                int sheight = ConvertToInt(database.getValue("sheight"));

                PixelRectangle search;
                if (!TemplateMatchPolicy.TryResolveSearchRegion(
                    source.Width,
                    source.Height,
                    xstart,
                    ystart,
                    swidth,
                    sheight,
                    template.Width,
                    template.Height,
                    out search,
                    out error))
                {
                    return false;
                }

                using (Mat searchImage = new Mat(
                    source,
                    new Rectangle(search.X, search.Y, search.Width, search.Height)))
                using (Mat result = new Mat())
                {
                    CvInvoke.MatchTemplate(
                        searchImage,
                        template,
                        result,
                        TemplateMatchingType.CcoeffNormed);

                    double minValue = 0;
                    double maxValue = 0;
                    Point minLocation = new Point();
                    Point maxLocation = new Point();
                    CvInvoke.MinMaxLoc(
                        result,
                        ref minValue,
                        ref maxValue,
                        ref minLocation,
                        ref maxLocation);

                    double threshold = ConvertToDouble(
                        database.getValue("matchthreshold"));
                    if (!TemplateMatchPolicy.IsMatchAccepted(maxValue, threshold))
                    {
                        error = string.Format(
                            CultureInfo.InvariantCulture,
                            "模板匹配置信度不足：{0:F3}，阈值 {1:F3}。",
                            maxValue,
                            threshold);
                        return false;
                    }

                    int matchX = search.X + maxLocation.X;
                    int matchY = search.Y + maxLocation.Y;
                    int offsetX = ConvertToInt(database.getValue("xoffset"));
                    int offsetY = ConvertToInt(database.getValue("yoffset"));
                    int width = ConvertToInt(database.getValue("woffset"));
                    int height = ConvertToInt(database.getValue("hoffset"));

                    PixelRectangle resolved;
                    if (!TemplateMatchPolicy.TryResolveOcrRegion(
                        source.Width,
                        source.Height,
                        matchX,
                        matchY,
                        template.Width,
                        template.Height,
                        offsetX,
                        offsetY,
                        width,
                        height,
                        out resolved,
                        out error))
                    {
                        return false;
                    }

                    ocrRegion = new Rectangle(
                        resolved.X,
                        resolved.Y,
                        resolved.Width,
                        resolved.Height);
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = "模板匹配失败：" + ex.Message;
                return false;
            }
            finally
            {
                if (template != null)
                    template.Dispose();
            }
        }

        public ImageResizePlan resizeImage(Mat src)
        {
            ImageResizePlan plan = ImageResizeCalculator.Calculate(
                src.Width,
                src.Height,
                256);

            if (!plan.NeedsResize)
                return plan;

            CvInvoke.Resize(
                src,
                src,
                new Size(plan.Width, plan.Height));
            GlobalVar.log.AppandText(
                "区域较小，缩放:" + plan.Scale.ToString(
                    "F3",
                    CultureInfo.InvariantCulture));
            return plan;
        }

        private static int ConvertToInt(string value)
        {
            int result;
            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
                throw new FormatException("参数不是有效整数：" + value);
            return result;
        }

        private static double ConvertToDouble(string value)
        {
            double result;
            if (!double.TryParse(
                value,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out result))
            {
                throw new FormatException("参数不是有效数字：" + value);
            }

            return result;
        }
    }
}
