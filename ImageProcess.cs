using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System;
using System.Drawing;

namespace CV_app
{
    internal class ImageProcess
    {
        private readonly Database database = new Database();

        public bool TryProcess(Mat image, out string error)
        {
            error = "";

            try
            {
                if (image == null || image.IsEmpty)
                {
                    error = "待处理图像为空。";
                    return false;
                }

                bool binary = Convert.ToBoolean(database.getValue("binary"));
                bool binaryInverse = Convert.ToBoolean(
                    database.getValue("binaryinverse"));
                int blockSize = Convert.ToInt32(database.getValue("blocksize"));
                int filterSize = Convert.ToInt32(database.getValue("filtersize"));
                int erodeX = Convert.ToInt32(database.getValue("erodex"));
                int erodeY = Convert.ToInt32(database.getValue("erodey"));
                int dilateX = Convert.ToInt32(database.getValue("dilatex"));
                int dilateY = Convert.ToInt32(database.getValue("dilatey"));

                if (image.NumberOfChannels == 3)
                {
                    CvInvoke.CvtColor(image, image, ColorConversion.Bgr2Gray);
                }

                if (binary)
                {
                    if (blockSize < 3 || blockSize % 2 == 0)
                    {
                        error = "二值化区块值必须是大于等于 3 的奇数。";
                        return false;
                    }

                    CvInvoke.AdaptiveThreshold(
                        image,
                        image,
                        255,
                        AdaptiveThresholdType.MeanC,
                        ThresholdType.Binary,
                        blockSize,
                        filterSize);
                }
                else if (binaryInverse)
                {
                    if (blockSize < 3 || blockSize % 2 == 0)
                    {
                        error = "二值化区块值必须是大于等于 3 的奇数。";
                        return false;
                    }

                    CvInvoke.AdaptiveThreshold(
                        image,
                        image,
                        255,
                        AdaptiveThresholdType.MeanC,
                        ThresholdType.BinaryInv,
                        blockSize,
                        filterSize);
                }

                if ((erodeX > 0) != (erodeY > 0))
                {
                    error = "腐蚀 X/Y 必须同时为零或同时大于零。";
                    return false;
                }

                if ((dilateX > 0) != (dilateY > 0))
                {
                    error = "膨胀 X/Y 必须同时为零或同时大于零。";
                    return false;
                }

                if (erodeX > 0)
                {
                    using (Mat element = CvInvoke.GetStructuringElement(
                        ElementShape.Rectangle,
                        new Size(erodeX, erodeY),
                        new Point(-1, -1)))
                    {
                        CvInvoke.Erode(
                            image,
                            image,
                            element,
                            new Point(-1, -1),
                            1,
                            BorderType.Default,
                            new MCvScalar());
                    }
                }

                if (dilateX > 0)
                {
                    using (Mat element = CvInvoke.GetStructuringElement(
                        ElementShape.Rectangle,
                        new Size(dilateX, dilateY),
                        new Point(-1, -1)))
                    {
                        CvInvoke.Dilate(
                            image,
                            image,
                            element,
                            new Point(-1, -1),
                            1,
                            BorderType.Default,
                            new MCvScalar());
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                error = "图像预处理失败：" + ex.Message;
                return false;
            }
        }
    }
}
