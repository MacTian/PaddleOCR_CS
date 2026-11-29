using CV_app.Core;
using Xunit;

namespace CV_app.Core.Tests
{
    public class OcrResultEvaluatorTests
    {
        [Fact]
        public void RemovesWhitespaceBeforeComparison()
        {
            bool isNg;
            string actual;
            string expected;

            bool ok = OcrResultEvaluator.TryEvaluate(
                " A 123 ", "A123", out isNg, out actual, out expected);

            Assert.True(ok);
            Assert.False(isNg);
            Assert.Equal("A123", actual);
            Assert.Equal("A123", expected);
        }

        [Fact]
        public void TreatsMissingExpectedTextAsConfigurationError()
        {
            bool isNg;
            string actual;
            string expected;

            bool ok = OcrResultEvaluator.TryEvaluate(
                "ABC", "  ", out isNg, out actual, out expected);

            Assert.False(ok);
        }
    }
}
