using System;
using System.IO;
using Xunit;

namespace CV_app.Core.Tests
{
    public class AppLoggerTests
    {
        [Fact]
        public void RotatesLogWhenSizeExceedsLimit()
        {
            string directory = Path.Combine(
                Path.GetTempPath(),
                "cv-app-log-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "log.txt");

            try
            {
                var logger = new AppLogger(path, 20);
                logger.AppandText("first-line-long-enough");
                logger.AppandText("second-line-long-enough");

                Assert.True(File.Exists(path));
                Assert.True(File.Exists(path + ".1"));
            }
            finally
            {
                if (Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }
    }
}
