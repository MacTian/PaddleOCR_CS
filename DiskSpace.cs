using System;
using System.IO;

namespace CV_app
{
    class DiskSpace
    {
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
