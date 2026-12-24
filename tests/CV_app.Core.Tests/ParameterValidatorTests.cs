using CV_app.Core;
using Xunit;

namespace CV_app.Core.Tests
{
    public class ParameterValidatorTests
    {
        [Theory]
        [InlineData("matchthreshold", "0.8", true)]
        [InlineData("matchthreshold", "1.5", false)]
        [InlineData("matchthreshold", "abc", false)]
        [InlineData("matchthreshold", "NaN", false)]
        [InlineData("imagesave", "ng", true)]
        [InlineData("imagesave", "all", true)]
        [InlineData("imagesave", "null", true)]
        [InlineData("imagesave", "bmp", false)]
        [InlineData("blocksize", "0", true)]
        [InlineData("blocksize", "3", true)]
        [InlineData("blocksize", "4", false)]
        [InlineData("blocksize", "1", false)]
        [InlineData("erodex", "-1", false)]
        [InlineData("outgap", "2", true)]
        [InlineData("outgap", "-1", false)]
        [InlineData("readqr", "true", true)]
        [InlineData("readqr", "yes", false)]
        [InlineData("mark_data", "06$-10.00$-10.00$20.00$20.00$", true)]
        [InlineData("mark_data", "06$-10.00$bad$20.00$20.00$", false)]
        [InlineData("cameraid", "CCD1", true)]
        public void ValidatesKnownParameterFormats(string key, string value, bool expected)
        {
            string error;
            Assert.Equal(expected, ParameterValidator.TryValidate(key, value, out error));
            if (!expected)
                Assert.NotEmpty(error);
        }
    }
}
