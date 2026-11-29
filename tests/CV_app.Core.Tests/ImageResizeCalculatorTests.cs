using CV_app.Core;
using Xunit;

namespace CV_app.Core.Tests
{
    public class ImageResizeCalculatorTests
    {
        [Fact]
        public void UsesFloatingPointScaleInsteadOfIntegerDivision()
        {
            ImageResizePlan plan = ImageResizeCalculator.Calculate(95, 200, 256);

            Assert.True(plan.NeedsResize);
            Assert.Equal(256d / 95d, plan.Scale, 6);
            Assert.Equal(256, plan.Width);
            Assert.Equal(539, plan.Height);
        }

        [Fact]
        public void LeavesLargeImagesUnchanged()
        {
            ImageResizePlan plan = ImageResizeCalculator.Calculate(640, 480, 96);

            Assert.False(plan.NeedsResize);
            Assert.Equal(640, plan.Width);
            Assert.Equal(480, plan.Height);
        }
    }
}
