using CV_app.Core;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using GxIAPINET;
using OcrLiteLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace CV_app
{
    internal class Camera : IDisposable
    {
        public IGXFactory m_objIGXFactory;
        public IGXDevice m_objIGXDevice;
        public IGXStream m_objIGXStream;
        public IGXFeatureControl m_objIGXStreamFeatureControl;
        public IGXFeatureControl m_objIGXFeatureControl;
        public GxBitmap m_objGxBitmap;

        private readonly Database database = new Database();
        private readonly ImageProcess imageProcess = new ImageProcess();
        private readonly ReadOCR readOCR = new ReadOCR();
        private readonly ReadQR readQR = new ReadQR();
        private readonly OutputPulsePolicy outputPulse = new OutputPulsePolicy();
        private readonly object currentFrameGate = new object();
        private readonly MCvScalar charColor = new MCvScalar(255, 0, 0);
        private readonly MCvScalar featureColor = new MCvScalar(0, 255, 0);
        private readonly MCvScalar regionColor = new MCvScalar(0, 0, 255);
        private LatestFrameBuffer<Mat> frameBuffer;
        private Thread processingThread;
        private Mat currentFrame;
        private volatile bool workerRunning;
        private int settingPreviewPending;
        private bool result;

        public Camera()
        {
        }

        public void Dispose()
        {
            releaseCam();
        }

        public bool initialCamera()
        {
            try
            {
                m_objIGXFactory = IGXFactory.GetInstance();
                m_objIGXFactory.Init();

                var devices = new List<IGXDeviceInfo>();
                m_objIGXFactory.UpdateDeviceList(200, devices);
                if (devices.Count == 0)
                {
                    Log("未发现工业相机");
                    return false;
                }

                string requestedCameraId = database.getValue("cameraid").Trim();
                bool opened = false;
                foreach (IGXDeviceInfo device in devices)
                {
                    string cameraName = device.GetUserID();
                    if (!string.Equals(
                        cameraName,
                        requestedCameraId,
                        StringComparison.Ordinal))
                    {
                        continue;
                    }

                    string mac = device.GetMAC();
                    if (device.GetAccessStatus()
                        != GX_ACCESS_STATUS.GX_ACCESS_STATUS_READWRITE)
                    {
                        m_objIGXFactory.GigEResetDevice(
                            mac,
                            GX_RESET_DEVICE_MODE.GX_MANUFACTURER_SPECIFIC_RECONNECT);
                    }

                    m_objIGXDevice = m_objIGXFactory.OpenDeviceByUserID(
                        cameraName,
                        GX_ACCESS_MODE.GX_ACCESS_EXCLUSIVE);
                    if (m_objIGXDevice == null)
                        continue;

                    m_objIGXFeatureControl =
                        m_objIGXDevice.GetRemoteFeatureControl();
                    m_objIGXStream = m_objIGXDevice.OpenStream(0);
                    m_objIGXStreamFeatureControl =
                        m_objIGXStream.GetFeatureControl();
                    m_objGxBitmap = new GxBitmap(m_objIGXDevice);

                    m_objIGXDevice.RegisterDeviceOfflineCallback(
                        this,
                        __DeviceOfflineCallbackPro);

                    try
                    {
                        m_objIGXStreamFeatureControl
                            .GetEnumFeature("StreamBufferHandlingMode")
                            .SetValue("OldestFirst");
                    }
                    catch (Exception ex)
                    {
                        Log("设置相机缓冲模式失败：" + ex.Message);
                    }

                    StartProcessing();
                    m_objIGXStream.RegisterCaptureCallback(
                        this,
                        __CaptureCallbackPro);
                    m_objIGXStream.StartGrab();
                    m_objIGXFeatureControl
                        .GetCommandFeature("AcquisitionStart")
                        .Execute();
                    opened = true;
                    break;
                }

                if (!opened)
                {
                    Log("未找到指定相机：" + requestedCameraId);
                    return false;
                }

                resultOutput(false);
                return true;
            }
            catch (Exception ex)
            {
                Log("相机初始化失败：" + ex.Message);
                releaseCam();
                return false;
            }
        }

        public bool releaseCam()
        {
            try
            {
                if (m_objIGXFeatureControl != null)
                {
                    m_objIGXFeatureControl
                        .GetCommandFeature("AcquisitionStop")
                        .Execute();
                }
            }
            catch (Exception ex)
            {
                Log("停止采集失败：" + ex.Message);
            }

            try
            {
                if (m_objIGXStream != null)
                {
                    m_objIGXStream.StopGrab();
                    m_objIGXStream.UnregisterCaptureCallback();
                }
            }
            catch (Exception ex)
            {
                Log("释放采集流失败：" + ex.Message);
            }

            StopProcessing();

            try
            {
                if (m_objIGXDevice != null)
                    m_objIGXDevice.Close();
            }
            catch (Exception ex)
            {
                Log("关闭相机失败：" + ex.Message);
            }

            try
            {
                if (m_objIGXFactory != null)
                    m_objIGXFactory.Uninit();
            }
            catch (Exception ex)
            {
                Log("释放相机 SDK 失败：" + ex.Message);
            }

            if (m_objGxBitmap != null)
                m_objGxBitmap.Dispose();

            m_objIGXStream = null;
            m_objIGXStreamFeatureControl = null;
            m_objIGXDevice = null;
            m_objIGXFeatureControl = null;
            m_objIGXFactory = null;
            m_objGxBitmap = null;
            return true;
        }

        public Mat GetCurrentFrame()
        {
            lock (currentFrameGate)
            {
                return currentFrame == null ? null : currentFrame.Clone();
            }
        }

        public void ClearData()
        {
            resultOutput(false);
            GlobalVar.Counters.Reset();
            outputPulse.Reset();
            updateData();
        }

        private void StartProcessing()
        {
            if (processingThread != null && processingThread.IsAlive)
                return;

            frameBuffer = new LatestFrameBuffer<Mat>(DisposeMat);
            workerRunning = true;
            processingThread = new Thread(ProcessLoop)
            {
                IsBackground = true,
                Name = "CV frame processor"
            };
            processingThread.Start();
        }

        private void StopProcessing()
        {
            workerRunning = false;
            LatestFrameBuffer<Mat> buffer = frameBuffer;
            frameBuffer = null;

            if (buffer != null)
                buffer.Complete();

            Thread thread = processingThread;
            processingThread = null;
            if (thread != null
                && thread.IsAlive
                && !thread.Join(TimeSpan.FromSeconds(3)))
            {
                Log("图像处理线程未在超时内退出");
            }

            if (buffer != null)
                buffer.Dispose();

            Interlocked.Exchange(ref settingPreviewPending, 0);
            lock (currentFrameGate)
            {
                if (currentFrame != null)
                {
                    currentFrame.Dispose();
                    currentFrame = null;
                }
            }
        }

        private void ProcessLoop()
        {
            while (workerRunning)
            {
                Mat frame;
                LatestFrameBuffer<Mat> buffer = frameBuffer;
                if (buffer == null)
                    break;
                if (!buffer.TryTake(100, out frame))
                    continue;

                using (frame)
                {
                    try
                    {
                        ProcessFrame(frame);
                    }
                    catch (Exception ex)
                    {
                        Log("处理帧失败：" + ex);
                    }
                }
            }
        }

        private void __CaptureCallbackPro(object objUserParam, IFrameData frameData)
        {
            try
            {
                Bitmap bitmap = m_objGxBitmap.GetBmp(frameData);
                using (Image<Bgr, byte> image = bitmap.ToImage<Bgr, byte>())
                {
                    Mat frame = image.Mat.Clone();
                    SetCurrentFrame(frame);

                    Setting setting = GlobalVar.frmSetting;
                    if (setting != null)
                    {
                        ShowSettingPreview(setting, frame.ToBitmap());
                        frame.Dispose();
                        return;
                    }

                    LatestFrameBuffer<Mat> buffer = frameBuffer;
                    if (buffer == null || !buffer.Publish(frame))
                        frame.Dispose();
                }
            }
            catch (Exception ex)
            {
                Log("采集回调失败：" + ex.Message);
            }
        }

        private void ProcessFrame(Mat frame)
        {
            Rectangle region;
            string error;
            if (!readOCR.TryMatchTemplate(frame, out region, out error))
            {
                HandleFailure(frame, region, error);
                return;
            }

            using (Mat roi = new Mat(frame, region))
            using (Mat ocrImage = roi.Clone())
            {
                if (Convert.ToBoolean(database.getValue("imageprocess")))
                {
                    if (!imageProcess.TryProcess(ocrImage, out error))
                    {
                        HandleFailure(frame, region, error);
                        return;
                    }
                }

                OcrResult ocrResult = readOCR.recognizeText(ocrImage);
                if (ocrResult == null)
                {
                    HandleFailure(frame, region, "OCR 未返回识别结果。");
                    return;
                }

                try
                {
                    bool qrFailed = false;
                    if (string.Equals(
                        database.getValue("readqr"),
                        "true",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        List<string> codes;
                        if (!readQR.TryDecode(frame, out codes, out error))
                        {
                            qrFailed = true;
                            Log(error);
                        }
                        else
                        {
                            bool qrNg;
                            QrResultPolicy.TryEvaluate(
                                codes,
                                database.getValue("qrcontent"),
                                out qrNg);
                            if (qrNg)
                            {
                                qrFailed = true;
                                error = "二维码内容不匹配。";
                            }
                        }
                    }

                    bool textNg = readOCR.checkResult(ocrResult.StrRes);
                    if (qrFailed && !textNg)
                        GlobalVar.Counters.IncrementNg();
                    result = textNg || qrFailed;
                    ApplyOutputDecision(result);
                    DrawResult(frame, region, result, error);
                    UpdateUi(frame, ocrImage, ocrResult.StrRes);
                    GlobalVar.Counters.IncrementTotal();
                    updateData();
                    saveImage(frame, error);
                }
                finally
                {
                    ocrResult.Dispose();
                }
            }
        }

        private void HandleFailure(Mat frame, Rectangle region, string error)
        {
            result = true;
            GlobalVar.Counters.IncrementNg();
            Log("检测失败：" + error);
            ApplyOutputDecision(true);
            DrawResult(frame, region, true, error);
            UpdateUi(frame, null, error);
            GlobalVar.Counters.IncrementTotal();
            updateData();
            saveImage(frame, error);
        }

        private void ApplyOutputDecision(bool isNg)
        {
            if (!string.Equals(
                database.getValue("output"),
                "true",
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            int outGap = Convert.ToInt32(database.getValue("outgap"));
            bool output = outputPulse.Record(
                GlobalVar.Counters.Total,
                isNg,
                outGap);
            resultOutput(output);
        }

        private static void DrawResult(
            Mat frame,
            Rectangle region,
            bool isNg,
            string error)
        {
            Point location = new Point(
                Math.Max(0, region.X),
                Math.Max(0, region.Y + 200));
            MCvScalar color = isNg
                ? new MCvScalar(0, 0, 255)
                : new MCvScalar(0, 255, 0);
            CvInvoke.PutText(
                frame,
                isNg ? "NG" : "OK",
                location,
                FontFace.HersheyComplex,
                4.0,
                color,
                4,
                LineType.Filled);

            if (!region.IsEmpty)
                CvInvoke.Rectangle(frame, region, color, 1);
        }

        private void UpdateUi(Mat frame, Mat ocrImage, string text)
        {
            Main main = GlobalVar.frmMain;
            if (main == null || main.IsDisposed)
                return;

            ReplacePicture(main.picImage, frame.ToBitmap());
            if (ocrImage != null)
                ReplacePicture(main.picRegion, ocrImage.ToBitmap());
            SetLabel(main.lblResultstr, text);
        }

        private static void ReplacePicture(PictureBox pictureBox, Bitmap bitmap)
        {
            try
            {
                if (pictureBox.IsDisposed)
                {
                    bitmap.Dispose();
                    return;
                }

                pictureBox.BeginInvoke(new MethodInvoker(delegate
                {
                    Image old = pictureBox.Image;
                    pictureBox.Image = bitmap;
                    if (old != null)
                        old.Dispose();
                }));
            }
            catch (InvalidOperationException)
            {
                bitmap.Dispose();
            }
        }

        private void ShowSettingPreview(Setting setting, Bitmap bitmap)
        {
            if (Interlocked.CompareExchange(
                ref settingPreviewPending,
                1,
                0) != 0)
            {
                bitmap.Dispose();
                return;
            }

            try
            {
                if (setting.IsDisposed || !setting.IsHandleCreated)
                {
                    bitmap.Dispose();
                    Interlocked.Exchange(ref settingPreviewPending, 0);
                    return;
                }

                setting.BeginInvoke(new MethodInvoker(delegate
                {
                    try
                    {
                        if (setting.IsDisposed)
                        {
                            bitmap.Dispose();
                            return;
                        }

                        Image old = setting.pictureBox1.Image;
                        setting.pictureBox1.Image = bitmap;
                        if (old != null)
                            old.Dispose();
                    }
                    finally
                    {
                        Interlocked.Exchange(ref settingPreviewPending, 0);
                    }
                }));
            }
            catch (InvalidOperationException)
            {
                bitmap.Dispose();
                Interlocked.Exchange(ref settingPreviewPending, 0);
            }
        }

        private static void SetLabel(Label label, string text)
        {
            if (label.IsDisposed)
                return;
            try
            {
                label.BeginInvoke(new MethodInvoker(delegate
                {
                    if (!label.IsDisposed)
                        label.Text = text ?? "";
                }));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void SetCurrentFrame(Mat frame)
        {
            Mat clone = frame.Clone();
            Mat old;
            lock (currentFrameGate)
            {
                old = currentFrame;
                currentFrame = clone;
            }

            if (old != null)
                old.Dispose();
        }

        private static void DisposeMat(Mat frame)
        {
            if (frame != null)
                frame.Dispose();
        }

        private void __SetEnumValue(
            string featureName,
            bool value,
            IGXFeatureControl featureControl)
        {
            if (featureControl == null)
                return;

            try
            {
                featureControl.GetBoolFeature(featureName).SetValue(value);
            }
            catch (Exception ex)
            {
                Log("设置相机输出失败：" + ex.Message);
            }
        }

        public void resultOutput(bool value)
        {
            __SetEnumValue("UserOutputValue", value, m_objIGXFeatureControl);
        }

        private void __DeviceOfflineCallbackPro(object obj)
        {
            Log("相机已离线");
            Main main = GlobalVar.frmMain;
            if (main == null || main.IsDisposed)
                return;
            try
            {
                main.BeginInvoke(new MethodInvoker(delegate
                {
                    if (!main.IsDisposed)
                        main.HandleCameraOffline();
                }));
            }
            catch (InvalidOperationException)
            {
            }
        }

        public void updateData()
        {
            Main main = GlobalVar.frmMain;
            if (main == null || main.IsDisposed)
                return;
            int total;
            int ng;
            GlobalVar.Counters.Snapshot(out total, out ng);
            SetLabel(main.lblTotal, total.ToString());
            SetLabel(main.lblNG, ng.ToString());
        }

        private void saveImage(Mat frame, string error)
        {
            try
            {
                string imageSave = database.getValue("imagesave");
                if (string.Equals(
                    imageSave,
                    "null",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                if (string.Equals(
                    imageSave,
                    "ng",
                    StringComparison.OrdinalIgnoreCase)
                    && !result)
                {
                    return;
                }

                string root = PathResolver.ResolveAgainstBase(
                    AppDomain.CurrentDomain.BaseDirectory,
                    database.getValue("imagespath"));
                long minFreeMb = 1000;
                long configuredMinFree;
                if (long.TryParse(
                    database.getValue("mindiskfree"),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out configuredMinFree)
                    && configuredMinFree >= 0)
                {
                    minFreeMb = configuredMinFree;
                }
                long freeMb = DiskSpace.GetHardDiskFreeSpaceForPath(root);
                if (freeMb < minFreeMb)
                {
                    Log("磁盘空间不足" + minFreeMb + "M，跳过保存：" + root);
                    return;
                }

                DateTime now = DateTime.Now;
                string datedDirectory = Path.Combine(
                    root,
                    now.ToString("yyyy_MM_dd", CultureInfo.InvariantCulture));
                Directory.CreateDirectory(datedDirectory);

                string fileName = (result ? "bad_" : "good_")
                    + now.ToString("yyyy_MM_dd_HH_mm_ss_fff", CultureInfo.InvariantCulture)
                    + ".bmp";
                string path = Path.Combine(datedDirectory, fileName);

                bool saved;
                if (string.IsNullOrEmpty(error))
                {
                    saved = CvInvoke.Imwrite(path, frame);
                }
                else
                {
                    saved = SaveWithDiagnosticText(frame, path, error);
                }

                if (saved)
                    Log("保存图像:" + path);
                else
                    Log("保存图像失败:" + path);
            }
            catch (Exception ex)
            {
                Log("保存图像失败：" + ex.Message);
            }
        }

        private bool SaveWithDiagnosticText(Mat frame, string path, string error)
        {
            using (Bitmap bitmap = frame.ToBitmap())
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (Font font = new Font("Microsoft YaHei", 16f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Brush brush = new SolidBrush(result ? Color.Red : Color.LimeGreen))
            {
                graphics.DrawString(error, font, brush, 10f, 10f);
                bitmap.Save(path, ImageFormat.Bmp);
                return true;
            }
        }

        private static void Log(string message)
        {
            if (GlobalVar.log != null)
                GlobalVar.log.AppandText(message);
        }
    }
}
