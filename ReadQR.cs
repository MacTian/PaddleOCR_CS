using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace CV_app
{
    internal class ReadQR
    {
        private readonly MCvScalar regionColor = new MCvScalar(0, 0, 255);

        public bool TryDecode(
            Mat image,
            out List<string> codes,
            out string error)
        {
            codes = new List<string>();
            error = "";

            if (image == null || image.IsEmpty)
            {
                error = "二维码识别图像为空。";
                return false;
            }

            try
            {
                WeChatQRCode.QRCode[] results;
                lock (GlobalVar.QrCodeLock)
                {
                    if (GlobalVar.qRCode == null)
                    {
                        error = "二维码模型尚未初始化。";
                        return false;
                    }

                    results = GlobalVar.qRCode.DetectAndDecode(image);
                }

                foreach (WeChatQRCode.QRCode code in results)
                {
                    if (string.IsNullOrEmpty(code.Code))
                        continue;

                    codes.Add(code.Code);
                    CvInvoke.Polylines(
                        image,
                        code.Region,
                        true,
                        regionColor,
                        1);
                    Point textLocation = new Point(
                        code.Region[3].X,
                        code.Region[3].Y + 30);
                    CvInvoke.PutText(
                        image,
                        code.Code,
                        textLocation,
                        FontFace.HersheyComplex,
                        1.0,
                        regionColor,
                        1,
                        LineType.Filled);
                    GlobalVar.log.AppandText("读取QR:" + code.Code);
                }

                return true;
            }
            catch (Exception ex)
            {
                error = "二维码识别失败：" + ex.Message;
                return false;
            }
        }
    }
}
