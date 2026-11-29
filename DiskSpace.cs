using System;
using System.IO;

namespace CV_app
{
    class DiskSpace
    {
        public static long GetHardDiskSpace(string str_HardDiskName)
        {
            long totalSize = new long();
            str_HardDiskName = str_HardDiskName + ":\\";
            System.IO.DriveInfo[] drives = System.IO.DriveInfo.GetDrives();
            foreach (System.IO.DriveInfo drive in drives)
            {
                if (drive.Name == str_HardDiskName)
                {
                    totalSize = drive.TotalSize;
                }
            }
            return totalSize;
        }

        /// <summary> 
        /// 获取指定驱动器的剩余空间总大小(单位为B) 
        /// </summary> 
        /// <param name="str_HardDiskName">只需输入代表驱动器的字母即可 </param> 
        /// <returns> </returns> 
        public static long GetHardDiskFreeSpace(string str_HardDiskName)
        {
            if (string.IsNullOrWhiteSpace(str_HardDiskName))
                return 0;

            string root = str_HardDiskName.TrimEnd(':', '\\') + ":\\";
            try
            {
                return new DriveInfo(root).AvailableFreeSpace / 1048576;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public static long GetHardDiskFreeSpaceForPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return 0;

            try
            {
                string fullPath = Path.GetFullPath(path);
                string root = Path.GetPathRoot(fullPath);
                return new DriveInfo(root).AvailableFreeSpace / 1048576;
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
