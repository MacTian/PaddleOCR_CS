using System;
using System.IO;

namespace CV_app
{
    public sealed class AppLogger
    {
        private readonly object sync = new object();
        private readonly string path;

        public AppLogger(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("日志路径不能为空。", "path");
            this.path = path;
        }

        public void AppandText(string message)
        {
            string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")
                + " " + (message ?? "") + Environment.NewLine;

            lock (sync)
            {
                try
                {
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
