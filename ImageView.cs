using System;
using System.Collections.Generic;
using CV_app.Core;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CV_app
{
    public partial class ImageView : Form
    {
        private string filePath;
        private Image newbitmap;
        private List<string> imagelist;
        private string imgPath;
        private readonly Database database = new Database();

        public ImageView()
        {
            InitializeComponent();
        }

        private void btnListView_Click(object sender, EventArgs e)
        {
            ShowDirectory();
        }

        // 第一步
        // 获得预览图片文件路径下的图片集合
        public static List<string> GetImgCollection(string path)
        {
            string[] imgarray = Directory.GetFiles(path);
            return imgarray
                .Where(imgstring =>
                    imgstring.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                    imgstring.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                    imgstring.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                    imgstring.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .OrderBy(imgstring => Path.GetFileName(imgstring), StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        // 第二步
        // 获得打开图片在图片集合中的索引
        private int GetIndex(string imagepath)
        {
            if (imagelist == null || imagelist.Count == 0)
                return 0;

            int index = imagelist.IndexOf(imagepath);
            return index < 0 ? 0 : index;
        }

        // 切换图片的方法
        private void SwitchImg(int index)
        {
            if (imagelist == null || index < 0 || index >= imagelist.Count)
                return;

            string nextPath = imagelist[index];
            Image next = Image.FromFile(nextPath);
            Image old = newbitmap;
            newbitmap = next;
            picBoxView.Image = next;
            imgPath = nextPath;
            if (old != null)
                old.Dispose();
        }

        // 第三步
        // 上一张图片
        private void btnPre_Click(object sender, EventArgs e)
        {
            try
            {
                if (imagelist == null || imagelist.Count == 0)
                    return;
                int index = GetIndex(imgPath);
                SwitchImg(index == 0 ? imagelist.Count - 1 : index - 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("切换图片失败：" + ex.Message);
            }
        }

        // 下一张图片
        private void btnNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (imagelist == null || imagelist.Count == 0)
                    return;
                int index = GetIndex(imgPath);
                SwitchImg(index == imagelist.Count - 1 ? 0 : index + 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("切换图片失败：" + ex.Message);
            }
        }

        private void ImageView_Load(object sender, EventArgs e)
        {
            listView1.Dock = DockStyle.Fill;
            ShowDirectory();
        }

        public void ShowDirectory()
        {
            listView1.Clear();
            listView1.Show();
            // Obtain a handle to the system image list.
            NativeMethods.SHFILEINFO shfi = new NativeMethods.SHFILEINFO();
            IntPtr hSysImgList = NativeMethods.SHGetFileInfo("",
                                                             0,
                                                             ref shfi,
                                                             (uint)Marshal.SizeOf(shfi),
                                                             NativeMethods.SHGFI_SYSICONINDEX
                                                              | NativeMethods.SHGFI_LARGEICON);
            Debug.Assert(hSysImgList != IntPtr.Zero);  // cross our fingers and hope to succeed!

            // Set the ListView control to use that image list.
            IntPtr hOldImgList = NativeMethods.SendMessage(listView1.Handle,
                                                           NativeMethods.LVM_SETIMAGELIST,
                                                           NativeMethods.LVSIL_SMALL,
                                                           hSysImgList);

            // If the ListView control already had an image list, delete the old one.
            if (hOldImgList != IntPtr.Zero)
            {
                NativeMethods.ImageList_Destroy(hOldImgList);
            }

            // Set up the ListView control's basic properties.
            // Put it in "Details" mode, create a column so that "Details" mode will work,
            // and set its theme so it will look like the one used by Explorer.
            listView1.View = View.Details;
            listView1.Columns.Add("Name", 500);
            NativeMethods.SetWindowTheme(listView1.Handle, "Explorer", null);

            // Get the items from the file system, and add each of them to the ListView,
            // complete with their corresponding name and icon indices.
            string root;
            try
            {
                root = PathResolver.ResolveAgainstBase(
                    AppDomain.CurrentDomain.BaseDirectory,
                    database.getValue("imagespath"));
                if (!Directory.Exists(root))
                    Directory.CreateDirectory(root);
            }
            catch (Exception ex)
            {
                MessageBox.Show("无法打开图像目录：" + ex.Message);
                return;
            }

            string[] s;
            try
            {
                s = Directory.GetFileSystemEntries(root);
            }
            catch (Exception ex)
            {
                MessageBox.Show("无法读取图像目录：" + ex.Message);
                return;
            }

            Array.Sort(s, StringComparer.OrdinalIgnoreCase);
            foreach (string file in s)
            {
                NativeMethods.SHGetFileInfo(file,
                                            0,
                                            ref shfi,
                                            (uint)Marshal.SizeOf(shfi),
                                            NativeMethods.SHGFI_DISPLAYNAME
                                              | NativeMethods.SHGFI_SYSICONINDEX
                                              | NativeMethods.SHGFI_LARGEICON);
                listView1.Items.Add(shfi.szDisplayName, shfi.iIcon);
            }
        }

        internal static class NativeMethods
        {
            public const uint LVM_FIRST = 0x1000;
            public const uint LVM_GETIMAGELIST = (LVM_FIRST + 2);
            public const uint LVM_SETIMAGELIST = (LVM_FIRST + 3);

            public const uint LVSIL_NORMAL = 0;
            public const uint LVSIL_SMALL = 1;
            public const uint LVSIL_STATE = 2;
            public const uint LVSIL_GROUPHEADER = 3;

            [DllImport("user32", CharSet = CharSet.Unicode)]
            public static extern IntPtr SendMessage(IntPtr hWnd,
                                                    uint msg,
                                                    uint wParam,
                                                    IntPtr lParam);

            [DllImport("comctl32")]
            public static extern bool ImageList_Destroy(IntPtr hImageList);

            public const uint SHGFI_DISPLAYNAME = 0x200;
            public const uint SHGFI_ICON = 0x100;
            public const uint SHGFI_LARGEICON = 0x0;
            public const uint SHGFI_SMALLICON = 0x1;
            public const uint SHGFI_SYSICONINDEX = 0x4000;

            [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
            public struct SHFILEINFO
            {
                public IntPtr hIcon;
                public int iIcon;
                public uint dwAttributes;

                [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260 /* MAX_PATH */)]
                public string szDisplayName;

                [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
                public string szTypeName;
            };

            [DllImport("shell32", CharSet = CharSet.Unicode)]
            public static extern IntPtr SHGetFileInfo(string pszPath,
                                                      uint dwFileAttributes,
                                                      ref SHFILEINFO psfi,
                                                      uint cbSizeFileInfo,
                                                      uint uFlags);

            [DllImport("uxtheme", CharSet = CharSet.Unicode)]
            public static extern int SetWindowTheme(IntPtr hWnd,
                                                    string pszSubAppName,
                                                    string pszSubIdList);
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            string sfolder = listView1.SelectedItems[0].Text;
            try
            {
                string root = PathResolver.ResolveAgainstBase(
                    AppDomain.CurrentDomain.BaseDirectory,
                    database.getValue("imagespath"));
                filePath = Path.Combine(root, sfolder);
                if (Directory.Exists(filePath))
                    imagelist = GetImgCollection(filePath);
                else
                    imagelist = new List<string> { filePath };

                if (imagelist.Count == 0)
                {
                    MessageBox.Show("该目录没有可查看图片。");
                    return;
                }

                listView1.Hide();
                SwitchImg(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("打开图片失败：" + ex.Message);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            picBoxView.Image = null;
            if (newbitmap != null)
            {
                newbitmap.Dispose();
                newbitmap = null;
            }
            base.OnFormClosed(e);
        }
    }
}
