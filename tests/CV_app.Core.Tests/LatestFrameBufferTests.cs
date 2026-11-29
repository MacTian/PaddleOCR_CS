using CV_app.Core;
using System.Collections.Generic;
using Xunit;

namespace CV_app.Core.Tests
{
    public class LatestFrameBufferTests
    {
        [Fact]
        public void ReplacesOlderFrameAndDisposesIt()
        {
            var disposed = new List<int>();
            using (var buffer = new LatestFrameBuffer<int>(disposed.Add))
            {
                Assert.True(buffer.Publish(1));
                Assert.True(buffer.Publish(2));
                Assert.Equal(1, buffer.DroppedCount);
                Assert.Equal(new[] { 1 }, disposed);
            }
        }

        [Fact]
        public void PublishesAfterDisposeAreRejectedAndDisposed()
        {
            var disposed = new List<int>();
            var buffer = new LatestFrameBuffer<int>(disposed.Add);
            buffer.Dispose();

            Assert.False(buffer.Publish(7));
            Assert.Contains(7, disposed);
        }

        [Fact]
        public void TakeReturnsNewestQueuedFrame()
        {
            var disposed = new List<int>();
            using (var buffer = new LatestFrameBuffer<int>(disposed.Add))
            {
                buffer.Publish(10);
                buffer.Publish(20);

                int value;
                Assert.True(buffer.TryTake(1000, out value));
                Assert.Equal(20, value);
            }
        }
    }
}
