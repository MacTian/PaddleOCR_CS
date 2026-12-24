using CV_app.Core;
using Xunit;

namespace CV_app.Core.Tests
{
    public class ProductionStateTests
    {
        [Fact]
        public void CountersIncrementAndReset()
        {
            var counters = new ProductionCounters();
            counters.IncrementTotal();
            counters.IncrementTotal();
            counters.IncrementNg();

            int total;
            int ng;
            counters.Snapshot(out total, out ng);
            Assert.Equal(2, total);
            Assert.Equal(1, ng);

            counters.Reset();
            counters.Snapshot(out total, out ng);
            Assert.Equal(0, total);
            Assert.Equal(0, ng);
        }

        [Fact]
        public void OutputPulseWithoutGapFiresOnNgFrame()
        {
            var policy = new OutputPulsePolicy();
            Assert.True(policy.Record(1, true, 0));
            Assert.False(policy.Record(2, false, 0));
        }

        [Fact]
        public void OutputPulseWithGapFiresAtScheduledFrame()
        {
            var policy = new OutputPulsePolicy();
            Assert.False(policy.Record(1, true, 2));
            Assert.False(policy.Record(2, false, 2));
            Assert.True(policy.Record(3, false, 2));
            Assert.False(policy.Record(4, false, 2));
        }

        [Fact]
        public void OutputPulseResetClearsPendingOutputs()
        {
            var policy = new OutputPulsePolicy();
            policy.Record(1, true, 2);
            policy.Reset();
            Assert.False(policy.Record(3, false, 2));
        }

        [Fact]
        public void QrResultAcceptsEmptyExpectation()
        {
            bool isNg;
            Assert.True(QrResultPolicy.TryEvaluate(new[] { "ABC" }, "", out isNg));
            Assert.False(isNg);
        }

        [Fact]
        public void QrResultRequiresMatchingCodeWhenExpected()
        {
            bool isNg;
            Assert.True(QrResultPolicy.TryEvaluate(new[] { "XYZ", "ABC" }, "ABC", out isNg));
            Assert.False(isNg);

            Assert.True(QrResultPolicy.TryEvaluate(new[] { "XYZ" }, "ABC", out isNg));
            Assert.True(isNg);

            Assert.True(QrResultPolicy.TryEvaluate(new string[0], "ABC", out isNg));
            Assert.True(isNg);
        }
    }
}
