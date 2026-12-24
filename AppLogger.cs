using System;
using System.IO;

namespace CV_app
{
    public sealed class AppLogger
    {
        private const long DefaultMaxBytes = 5 * 1024 * 1024;
        private readonly object sync = new object();
        private readonly string path;
        private readonly long maxBytes;

        public AppLogger(string path)
            : this(path, DefaultMaxBytes)
        {
        }

        public AppLogger(string path, long maxBytes)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("日志路径不能为空。", "path");
            this.path = path;
            this.maxBytes = maxBytes;
        }

        public void AppandText(string message)
        {
            string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")
                + " " + (message ?? "") + Environment.NewLine;

            lock (sync)
            {
                try
                {
                    if (maxBytes > 0 && File.Exists(path))
                    {
                        var info = new FileInfo(path);
                        if (info.Length >= maxBytes)
                        {
                            string rotated = path + ".1";
                            if (File.Exists(rotated))
                                File.Delete(rotated);
                            File.Move(path, rotated);
                        }
                    }

                    File.AppendAllText(path, line);
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }
        }
    }
}
