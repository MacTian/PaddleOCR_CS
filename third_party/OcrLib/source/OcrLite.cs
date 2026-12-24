// Modified for PaddleOCR_CS on 2026-11-29:
// Added the in-memory Mat overload DetectAndRecognize while retaining the
// upstream GPLv2 detection and recognition logic.
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace OcrLiteLib
{
    public class OcrLite : IDisposable
    {
        public bool isPartImg { get; set; }
        public bool isDebugImg { get; set; }
        private DbNet dbNet;
        private AngleNet angleNet;
        private CrnnNet crnnNet;

        public OcrLite()
        {
            dbNet = new DbNet();
            angleNet = new AngleNet();
            crnnNet = new CrnnNet();
        }

        public void Dispose()
        {
            if (dbNet != null)
            {
                dbNet.Dispose();
                dbNet = null;
            }
            if (angleNet != null)
            {
                angleNet.Dispose();
                angleNet = null;
            }
            if (crnnNet != null)
            {
                crnnNet.Dispose();
                crnnNet = null;
            }
        }

        public void InitModels(string detPath, string clsPath, string recPath, string keysPath, int numThread)
        {
            try
            {
                dbNet.InitModel(detPath, numThread);
                angleNet.InitModel(clsPath, numThread);
                crnnNet.InitModel(recPath, keysPath, numThread);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public OcrResult Detect(string img, int padding, int imgResize, float boxScoreThresh, float boxThresh,
                              float unClipRatio, bool doAngle, bool mostAngle)
        {
            using (Mat brgSrc = CvInvoke.Imread(img, ImreadModes.Color))//default : BGR
            using (Mat originSrc = new Mat())
            using (Mat paddingSrc = new Mat())
            {
                CvInvoke.CvtColor(brgSrc, originSrc, ColorConversion.Bgr2Rgb);// convert to RGB
                Rectangle originRect = new Rectangle(padding, padding, originSrc.Cols, originSrc.Rows);
                if (padding > 0)
                {
                    CvInvoke.CopyMakeBorder(originSrc, paddingSrc, padding, padding, padding, padding,
                        BorderType.Isolated, new MCvScalar(255, 255, 255));
                }
                else
                {
                    originSrc.CopyTo(paddingSrc);
                }

                Mat source = padding > 0 ? paddingSrc : originSrc;
                int resize = imgResize <= 0
                    ? Math.Max(source.Cols, source.Rows)
                    : imgResize;
                ScaleParam scale = ScaleParam.GetScaleParam(source, resize);

                return DetectOnce(source, originRect, scale, boxScoreThresh, boxThresh, unClipRatio, doAngle, mostAngle);
            }
        }

        public OcrResult DetectAndRecognize(Mat image, int padding, int imgResize,
            float boxScoreThresh, float boxThresh, float unClipRatio,
            bool doAngle, bool mostAngle)
        {
            if (image == null || image.IsEmpty)
                throw new ArgumentException("OCR image is empty.", "image");

            Mat rgbSrc = new Mat();
            Mat paddingSrc = null;
            try
            {
                if (image.NumberOfChannels == 1)
                    CvInvoke.CvtColor(image, rgbSrc, ColorConversion.Gray2Rgb);
                else
                    CvInvoke.CvtColor(image, rgbSrc, ColorConversion.Bgr2Rgb);

                Rectangle originRect = new Rectangle(
                    padding,
                    padding,
                    rgbSrc.Cols,
                    rgbSrc.Rows);
                paddingSrc = OcrUtils.MakePadding(rgbSrc, padding);

                int resize = imgResize <= 0
                    ? Math.Max(paddingSrc.Cols, paddingSrc.Rows)
                    : imgResize;
                ScaleParam scale = ScaleParam.GetScaleParam(paddingSrc, resize);

                return DetectOnce(
                    paddingSrc,
                    originRect,
                    scale,
                    boxScoreThresh,
                    boxThresh,
                    unClipRatio,
                    doAngle,
                    mostAngle);
            }
            finally
            {
                rgbSrc.Dispose();
                if (paddingSrc != null && paddingSrc != rgbSrc)
                    paddingSrc.Dispose();
            }
        }

        private OcrResult DetectOnce(Mat src, Rectangle originRect, ScaleParam scale, float boxScoreThresh, float boxThresh,
                              float unClipRatio, bool doAngle, bool mostAngle)
        {
            if (dbNet == null || angleNet == null || crnnNet == null)
                throw new ObjectDisposedException("OcrLite");

            var startTicks = DateTime.Now.Ticks;

            using (Mat textBoxPaddingImg = src.Clone())
            {
                int thickness = OcrUtils.GetThickness(src);
                var textBoxes = dbNet.GetTextBoxes(src, scale, boxScoreThresh, boxThresh, unClipRatio);
                if (textBoxes == null)
                    throw new InvalidOperationException("OCR text detection failed.");
                var dbNetTime = (DateTime.Now.Ticks - startTicks) / 10000F;

                OcrUtils.DrawTextBoxes(textBoxPaddingImg, textBoxes, thickness);

                //---------- getPartImages ----------
                List<Mat> partImages = OcrUtils.GetPartImages(src, textBoxes);
                try
                {
                    if (isPartImg)
                    {
                        for (int i = 0; i < partImages.Count; i++)
                        {
                            CvInvoke.Imshow($"PartImg({i})", partImages[i]);
                        }
                    }

                    List<Angle> angles = angleNet.GetAngles(partImages, doAngle, mostAngle);

                    //Rotate partImgs
                    for (int i = 0; i < partImages.Count; ++i)
                    {
                        if (angles[i].Index == 0)
                        {
                            OcrUtils.MatRotateClockWise180(partImages[i]);
                        }
                        if (isDebugImg)
                        {
                            CvInvoke.Imshow($"DebugImg({i})", partImages[i]);
                        }
                    }

                    List<TextLine> textLines = crnnNet.GetTextLines(partImages);

                    List<TextBlock> textBlocks = new List<TextBlock>();
                    for (int i = 0; i < textLines.Count; ++i)
                    {
                        TextBlock textBlock = new TextBlock();
                        textBlock.BoxPoints = textBoxes[i].Points;
                        textBlock.BoxScore = textBoxes[i].Score;
                        textBlock.AngleIndex = angles[i].Index;
                        textBlock.AngleScore = angles[i].Score;
                        textBlock.AngleTime = angles[i].Time;
                        textBlock.Text = textLines[i].Text;
                        textBlock.CharScores = textLines[i].CharScores;
                        textBlock.CrnnTime = textLines[i].Time;
                        textBlock.BlockTime = angles[i].Time + textLines[i].Time;
                        textBlocks.Add(textBlock);
                    }

                    var endTicks = DateTime.Now.Ticks;
                    var fullDetectTime = (endTicks - startTicks) / 10000F;

                    //cropped to original size
                    Mat boxImg = new Mat();
                    try
                    {
                        using (Mat rgbBoxImg = new Mat(textBoxPaddingImg, originRect))
                        {
                            CvInvoke.CvtColor(rgbBoxImg, boxImg, ColorConversion.Rgb2Bgr);//convert to BGR for Output Result Img
                        }

                        StringBuilder strRes = new StringBuilder();
                        textBlocks.ForEach(x => strRes.AppendLine(x.Text));

                        OcrResult ocrResult = new OcrResult();
                        ocrResult.TextBlocks = textBlocks;
                        ocrResult.DbNetTime = dbNetTime;
                        ocrResult.BoxImg = boxImg;
                        ocrResult.DetectTime = fullDetectTime;
                        ocrResult.StrRes = strRes.ToString();

                        return ocrResult;
                    }
                    catch
                    {
                        boxImg.Dispose();
                        throw;
                    }
                }
                finally
                {
                    foreach (Mat partImage in partImages)
                    {
                        if (partImage != null)
                            partImage.Dispose();
                    }
                }
            }
        }

    }
}
