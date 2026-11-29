using System;
using System.IO;

namespace CV_app.Core
{
    public static class PathResolver
    {
        public static string ResolveAgainstBase(string baseDirectory, string configuredPath)
        {
            if (string.IsNullOrWhiteSpace(baseDirectory))
                throw new ArgumentException("应用目录不能为空。", "baseDirectory");

            string value = string.IsNullOrWhiteSpace(configuredPath)
                ? "Images"
                : configuredPath.Trim();

            string combined = Path.IsPathRooted(value)
                ? value
                : Path.Combine(baseDirectory, value);

            return Path.GetFullPath(combined);
        }
    }
}
