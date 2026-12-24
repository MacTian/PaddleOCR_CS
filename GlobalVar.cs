using CV_app.Core;
using Emgu.CV;
using OcrLiteLib;
using System.Collections.Concurrent;

namespace CV_app
{
    class GlobalVar
    {
        public static OcrLite ocrEngin;
        public static Setting frmSetting;
        public static Main frmMain;
        public static Camera camera = null;
        internal static WeChatQRCode qRCode;
        public static Mat templateImg;
        public static readonly ProductionCounters Counters = new ProductionCounters();
        public static AppLogger log;
        public static readonly object OcrEngineLock = new object();
        public static readonly object QrCodeLock = new object();
        public static readonly object TemplateLock = new object();
        public static ConcurrentDictionary<string, AppParam_CCD> ZAppParam_CCDs =
            new ConcurrentDictionary<string, AppParam_CCD>(
                System.StringComparer.OrdinalIgnoreCase);
    }
}
