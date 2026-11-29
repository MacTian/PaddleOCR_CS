using CV_app.Core;
using System.IO;
using Xunit;

namespace CV_app.Core.Tests
{
    public class PathResolverTests
    {
        [Fact]
        public void ResolvesRelativeImageDirectoryUnderApplicationBase()
        {
            string baseDirectory = Path.Combine(Path.GetTempPath(), "cv-app-base");

            string result = PathResolver.ResolveAgainstBase(baseDirectory, "Images");

            Assert.Equal(
                Path.GetFullPath(Path.Combine(baseDirectory, "Images")),
                result);
        }

        [Fact]
        public void UsesDefaultImageDirectoryWhenConfigurationIsEmpty()
        {
            string baseDirectory = Path.Combine(Path.GetTempPath(), "cv-app-base");

            string result = PathResolver.ResolveAgainstBase(baseDirectory, "");

            Assert.Equal(
                Path.GetFullPath(Path.Combine(baseDirectory, "Images")),
                result);
        }
    }
}
