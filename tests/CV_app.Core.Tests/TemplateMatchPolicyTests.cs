using CV_app.Core;
using Xunit;

namespace CV_app.Core.Tests
{
    public class TemplateMatchPolicyTests
    {
        [Fact]
        public void UsesWholeImageWhenConfiguredSearchSizeIsZero()
        {
            PixelRectangle region;
            string error;

            bool ok = TemplateMatchPolicy.TryResolveSearchRegion(
                1280, 1024, 0, 0, 0, 0, 100, 40, out region, out error);

            Assert.True(ok, error);
            Assert.Equal(new PixelRectangle(0, 0, 1280, 1024), region);
        }

        [Fact]
        public void RejectsSearchRegionLargerThanImage()
        {
            PixelRectangle region;
            string error;

            bool ok = TemplateMatchPolicy.TryResolveSearchRegion(
                640, 480, 0, 0, 700, 480, 100, 40, out region, out error);

            Assert.False(ok);
            Assert.Contains("搜索区域", error);
        }

        [Fact]
        public void RejectsSearchRegionSmallerThanTemplate()
        {
            PixelRectangle region;
            string error;

            bool ok = TemplateMatchPolicy.TryResolveSearchRegion(
                640, 480, 0, 0, 80, 200, 100, 40, out region, out error);

            Assert.False(ok);
            Assert.Contains("模板", error);
        }

        [Fact]
        public void RejectsOcrRegionOutsideImage()
        {
            PixelRectangle region;
            string error;

            bool ok = TemplateMatchPolicy.TryResolveOcrRegion(
                640, 480, 600, 100, 50, 50, 0, 0, 100, 50, out region, out error);

            Assert.False(ok);
            Assert.Contains("OCR", error);
        }

        [Fact]
        public void AcceptsMatchAtThresholdAndRejectsBelowIt()
        {
            Assert.True(TemplateMatchPolicy.IsMatchAccepted(0.81, 0.80));
            Assert.False(TemplateMatchPolicy.IsMatchAccepted(0.79, 0.80));
        }
    }
}
