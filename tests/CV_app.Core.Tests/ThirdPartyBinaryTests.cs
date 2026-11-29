using System;
using System.IO;
using System.Security.Cryptography;
using Xunit;

namespace CV_app.Core.Tests
{
    public class ThirdPartyBinaryTests
    {
        [Theory]
        [InlineData(
            "third_party/GalaxySDK/2.6.2611.9031/GxIAPINET.dll",
            "c4daec135cd6dafe0123616453e5f47c38af9f902a48748ebfcf402a3d913725")]
        [InlineData(
            "third_party/GalaxySDK/2.6.2611.9031/GxIAPI.dll",
            "6f30a5600e7b83afc64e268d932f85ba9771fa98e00b85e55f15b9ad0f8d7a63")]
        [InlineData(
            "third_party/OcrLib/lib/OcrLib.dll",
            "04067f8e71ca805b9474c04b3331294f681982262943c1a5b54bb2985dca0d69")]
        public void BundledBinaryMatchesRecordedHash(string relativePath, string expected)
        {
            string root = FindRepositoryRoot();
            string path = Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar));
            Assert.True(File.Exists(path), "Missing bundled binary: " + relativePath);

            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
            {
                Assert.Equal(
                    expected,
                    BitConverter.ToString(sha.ComputeHash(stream))
                        .Replace("-", "")
                        .ToLowerInvariant());
            }
        }

        [Fact]
        public void OcrLibSourceAndLicenseAreBundled()
        {
            string root = FindRepositoryRoot();
            Assert.True(File.Exists(Path.Combine(root, "third_party", "OcrLib", "LICENSE")));
            Assert.True(File.Exists(Path.Combine(root, "third_party", "OcrLib", "source", "OcrLite.cs")));
            Assert.True(File.Exists(Path.Combine(root, "third_party", "GalaxySDK", "2.6.2611.9031", "EULA.rtf")));
        }

        private static string FindRepositoryRoot()
        {
            DirectoryInfo current = new DirectoryInfo(AppContext.BaseDirectory);
            while (current != null)
            {
                if (File.Exists(Path.Combine(current.FullName, "CV_app.csproj")))
                    return current.FullName;
                current = current.Parent;
            }

            throw new InvalidOperationException("Could not locate repository root.");
        }
    }
}
