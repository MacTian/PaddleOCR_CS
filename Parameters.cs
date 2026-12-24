using Emgu.CV;
using OcrLiteLib;
using System;
using System.Collections.Generic;
using System.IO;

namespace CV_app
{
    internal class Parameters
    {
        private readonly Database database = new Database();

        public bool initialParameters()
        {
            string error;
            return initialParameters(out error);
        }

        public bool initialParameters(out string error)
        {
            var errors = new List<string>();
            error = "";

            initFilePath();

            string modelError;
            if (!initPPOCR(out modelError))
                errors.Add(modelError);

            if (Convert.ToBoolean(database.getValue("readqr")))
            {
                if (!TryInitializeQrCode(out modelError))
                {
                    errors.Add(modelError);
                    database.setValue("readqr", "false");
                    if (GlobalVar.log != null)
                        GlobalVar.log.AppandText("二维码初始化失败，已自动关闭二维码识别");
                }
            }
            else
            {
                ClearQrCode();
            }

            if (!initTemplate(out modelError))
                errors.Add(modelError);

            if (errors.Count > 0)
            {
                error = string.Join(Environment.NewLine, errors);
                return false;
            }

            return true;
        }

        private bool initPPOCR(out string error)
        {
            error = "";
            string detPath;
            string recPath;
            bool engServer = Convert.ToBoolean(database.getValue("engserver"));

            if (!engServer)
            {
                detPath = database.getValue("detpath");
                recPath = database.getValue("recpath");
            }
            else
            {
                detPath = database.getValue("detpath_server");
                recPath = database.getValue("recpath_server");
            }

            string clsPath = database.getValue("clspath");
            string keysPath = database.getValue("keyspath");

            if (!File.Exists(detPath))
                error += "检测模型不存在：" + detPath + Environment.NewLine;
            if (!File.Exists(clsPath))
                error += "方向分类模型不存在：" + clsPath + Environment.NewLine;
            if (!File.Exists(recPath))
                error += "识别模型不存在：" + recPath + Environment.NewLine;
            if (!File.Exists(keysPath))
                error += "字典文件不存在：" + keysPath + Environment.NewLine;

            if (error.Length > 0)
                return false;

            OcrLite newEngine = null;
            try
            {
                newEngine = new OcrLite();
                newEngine.InitModels(detPath, clsPath, recPath, keysPath, 4);

                OcrLite oldEngine;
                lock (GlobalVar.OcrEngineLock)
                {
                    oldEngine = GlobalVar.ocrEngin;
                    GlobalVar.ocrEngin = newEngine;
                }

                newEngine = null;
                IDisposable disposableEngine = oldEngine as IDisposable;
                if (disposableEngine != null)
                    disposableEngine.Dispose();
                GlobalVar.log.AppandText("OCR初始化完成");
                return true;
            }
            catch (Exception ex)
            {
                IDisposable disposableEngine = newEngine as IDisposable;
                if (disposableEngine != null)
                    disposableEngine.Dispose();
                error = "OCR 初始化失败：" + ex.Message;
                ClearOcrEngine();
                return false;
            }
        }

        public bool TryInitializeQrCode(out string error)
        {
            error = "";
            string detProto = database.getValue("detproto");
            string detModel = database.getValue("detmodel");
            string supRsProto = database.getValue("suprsproto");
            string supRsModel = database.getValue("suprsmodel");

            if (!File.Exists(detProto))
                error += "二维码检测配置不存在：" + detProto + Environment.NewLine;
            if (!File.Exists(detModel))
                error += "二维码检测模型不存在：" + detModel + Environment.NewLine;
            if (!File.Exists(supRsProto))
                error += "二维码超分配置不存在：" + supRsProto + Environment.NewLine;
            if (!File.Exists(supRsModel))
                error += "二维码超分模型不存在：" + supRsModel + Environment.NewLine;

            if (error.Length > 0)
            {
                ClearQrCode();
                return false;
            }

            WeChatQRCode newQrCode = null;
            try
            {
                newQrCode =
                    new WeChatQRCode(detProto, detModel, supRsProto, supRsModel);
                WeChatQRCode oldQrCode;
                lock (GlobalVar.QrCodeLock)
                {
                    oldQrCode = GlobalVar.qRCode;
                    GlobalVar.qRCode = newQrCode;
                }

                newQrCode = null;
                IDisposable disposableQrCode = oldQrCode as IDisposable;
                if (disposableQrCode != null)
                    disposableQrCode.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                IDisposable disposableQrCode = newQrCode as IDisposable;
                if (disposableQrCode != null)
                    disposableQrCode.Dispose();
                error = "二维码初始化失败：" + ex.Message;
                ClearQrCode();
                return false;
            }
        }

        private bool initTemplate(out string error)
        {
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Models",
                "Pattern1.bmp");

            if (!File.Exists(path))
            {
                error = "模板图片不存在：" + path;
                return false;
            }

            Mat template = CvInvoke.Imread(path);
            if (template == null || template.IsEmpty)
            {
                if (template != null)
                    template.Dispose();
                error = "模板图片无法读取：" + path;
                return false;
            }

            Mat oldTemplate;
            lock (GlobalVar.TemplateLock)
            {
                oldTemplate = GlobalVar.templateImg;
                GlobalVar.templateImg = template;
            }

            if (oldTemplate != null)
                oldTemplate.Dispose();
            error = "";
            return true;
        }

        private void initFilePath()
        {
            string modelsDir = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Models");

            SetPathWhenMissingOrUnavailable("detpath",
                Path.Combine(modelsDir, "ch_PP-OCRv2_det_infer.onnx"));
            SetPathWhenMissingOrUnavailable("recpath",
                Path.Combine(modelsDir, "ch_PP-OCRv2_rec_infer.onnx"));
            SetPathWhenMissingOrUnavailable("clspath",
                Path.Combine(modelsDir, "ch_ppocr_mobile_v2.0_cls_infer.onnx"));
            SetPathWhenMissingOrUnavailable("keyspath",
                Path.Combine(modelsDir, "ppocr_keys_v1.txt"));
            SetPathWhenMissingOrUnavailable("detproto",
                Path.Combine(modelsDir, "detect.prototxt"));
            SetPathWhenMissingOrUnavailable("detmodel",
                Path.Combine(modelsDir, "detect.caffemodel"));
            SetPathWhenMissingOrUnavailable("suprsproto",
                Path.Combine(modelsDir, "sr.prototxt"));
            SetPathWhenMissingOrUnavailable("suprsmodel",
                Path.Combine(modelsDir, "sr.caffemodel"));
        }

        private void SetPathWhenMissingOrUnavailable(string key, string localPath)
        {
            string configured = database.getValue(key);
            if (string.IsNullOrWhiteSpace(configured) || !File.Exists(configured))
                database.setValue(key, localPath);
        }

        private static void ClearOcrEngine()
        {
            OcrLite oldEngine;
            lock (GlobalVar.OcrEngineLock)
            {
                oldEngine = GlobalVar.ocrEngin;
                GlobalVar.ocrEngin = null;
            }

            IDisposable disposableEngine = oldEngine as IDisposable;
            if (disposableEngine != null)
                disposableEngine.Dispose();
        }

        private static void ClearQrCode()
        {
            WeChatQRCode oldQrCode;
            lock (GlobalVar.QrCodeLock)
            {
                oldQrCode = GlobalVar.qRCode;
                GlobalVar.qRCode = null;
            }

            IDisposable disposableQrCode = oldQrCode as IDisposable;
            if (disposableQrCode != null)
                disposableQrCode.Dispose();
        }
    }
}
