using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CV_app
{
    public partial class Main : Form
    {
        private readonly Database database = new Database();
        private bool changingCameraState;

        public Main()
        {
            InitializeComponent();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            ReleaseCamera();
            lock (GlobalVar.QrCodeLock)
            {
                IDisposable qrCode = GlobalVar.qRCode as IDisposable;
                if (qrCode != null)
                    qrCode.Dispose();
                GlobalVar.qRCode = null;
            }
            lock (GlobalVar.OcrEngineLock)
            {
                IDisposable ocrEngine = GlobalVar.ocrEngin as IDisposable;
                if (ocrEngine != null)
                    ocrEngine.Dispose();
                GlobalVar.ocrEngin = null;
            }
            lock (GlobalVar.TemplateLock)
            {
                if (GlobalVar.templateImg != null)
                {
                    GlobalVar.templateImg.Dispose();
                    GlobalVar.templateImg = null;
                }
            }
            Log("关闭程序");
            base.OnFormClosing(e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnImageView_Click(object sender, EventArgs e)
        {
            using (var view = new ImageView())
                view.ShowDialog(this);
            Log("打开图像记录");
        }

        private void chkOutput_CheckedChanged(object sender, EventArgs e)
        {
            string value = chkOutput.Checked ? "true" : "false";
            database.setValue("output", value);
            chkOutput.Text = chkOutput.Checked ? "启用输出" : "禁用输出";
            chkOutput.Image = chkOutput.Checked
                ? Properties.Resources.enablealarm
                : Properties.Resources.disablealarm;

            if (!chkOutput.Checked && GlobalVar.camera != null)
                GlobalVar.camera.resultOutput(false);
            Log(chkOutput.Checked ? "启用输出" : "禁用输出");
        }

        private void chkConnectCam_CheckedChanged(object sender, EventArgs e)
        {
            if (changingCameraState)
                return;

            if (!chkConnectCam.Checked)
            {
                SetCameraOffline();
                ReleaseCamera();
                return;
            }

            if (GlobalVar.camera == null)
                GlobalVar.camera = new Camera();

            if (GlobalVar.camera.initialCamera())
            {
                chkConnectCam.BackColor = Color.Lime;
                chkConnectCam.Image = Properties.Resources.online;
                chkConnectCam.Text = "联机";
                Log("连接相机");
                return;
            }

            ReleaseCamera();
            SetCameraOffline();
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            Log("打开设置页");
            GlobalVar.frmSetting = new Setting();
            try
            {
                GlobalVar.frmSetting.ShowDialog(this);
            }
            finally
            {
                GlobalVar.frmSetting = null;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (GlobalVar.camera != null)
            {
                GlobalVar.camera.ClearData();
            }
            else
            {
                GlobalVar.Counters.Reset();
                lblTotal.Text = "0";
                lblNG.Text = "0";
            }

            lblResultstr.Text = "";
            Log("清除数据");
        }

        private void Main_Load(object sender, EventArgs e)
        {
            GlobalVar.log = new AppLogger(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt"));
            Log("运行程序");

            try
            {
                GlobalVar.ZAppParam_CCDs =
                    ZDatabase.Instance().GetParams<AppParam_CCD>("app_ccd");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "加载参数失败：" + ex.Message,
                    "初始化失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
                return;
            }

            chkOutput.Checked = string.Equals(
                database.getValue("output"),
                "true",
                StringComparison.OrdinalIgnoreCase);

            var parameters = new Parameters();
            string error;
            if (!parameters.initialParameters(out error))
            {
                Log("初始化失败：" + error);
                MessageBox.Show(
                    this,
                    error,
                    "模型初始化失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                Log("初始化完成");
            }
        }

        private void ReleaseCamera()
        {
            Camera camera = GlobalVar.camera;
            GlobalVar.camera = null;
            if (camera == null)
                return;

            try
            {
                camera.Dispose();
            }
            catch (Exception ex)
            {
                Log("释放相机失败：" + ex.Message);
            }
        }

        internal void HandleCameraOffline()
        {
            SetCameraOffline();
            ReleaseCamera();
            Log("相机离线，已断开连接");
        }

        private void SetCameraOffline()
        {
            changingCameraState = true;
            try
            {
                chkConnectCam.Checked = false;
                chkConnectCam.BackColor = Color.Red;
                chkConnectCam.Image = Properties.Resources.offline;
                chkConnectCam.Text = "脱机";
                Log("断开相机");
            }
            finally
            {
                changingCameraState = false;
            }
        }

        private static void Log(string message)
        {
            if (GlobalVar.log != null)
                GlobalVar.log.AppandText(message);
        }
    }
}
