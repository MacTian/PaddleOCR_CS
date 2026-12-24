using CV_app.Core;
using Xunit;

namespace CV_app.Core.Tests
{
    public class AppParameterDefaultsTests
    {
        [Fact]
        public void ContainsEveryRuntimeKeyUsedByTheApplication()
        {
            var defaults = AppParameterDefaults.CreateDictionary();

            string[] required =
            {
                "binary", "binaryinverse", "blocksize", "cameraid",
                "capturedelay", "clspath", "detmodel", "detpath",
                "detpath_server", "detproto", "dilatex", "dilatey",
                "engserver", "erodex", "erodey", "filtersize", "hoffset",
                "imageprocess", "imagesave", "imagespath", "keyspath",
                "lasercontent", "laseroa", "laserob", "laserox", "laseroy",
                "mark_data", "matchthreshold", "mindiskfree", "outgap", "output", "rangex",
                "qrcontent", "rangey", "readqr", "recpath", "recpath_server", "scale",
                "sheight", "suprsmodel", "suprsproto", "swidth", "visionor",
                "visionox", "visionoy", "woffset", "xoffset", "xstart",
                "yoffset", "ystart"
            };

            foreach (string key in required)
            {
                Assert.True(defaults.ContainsKey(key), "Missing default: " + key);
            }
        }

        [Fact]
        public void UsesSafeDefaultsForAnUnconfiguredInstallation()
        {
            var defaults = AppParameterDefaults.CreateDictionary();

            Assert.Equal("false", defaults["readqr"]);
            Assert.Equal("Images", defaults["imagespath"]);
            Assert.Equal("0.8", defaults["matchthreshold"]);
            Assert.Equal("0", defaults["swidth"]);
        }
    }
}
