using System;
using System.Threading;

namespace CV_app.Core
{
    public sealed class LatestFrameBuffer<T> : IDisposable
    {
        private readonly object gate = new object();
        private readonly AutoResetEvent ready = new AutoResetEvent(false);
        private readonly Action<T> discard;
        private T pending;
        private bool hasPending;
        private bool completed;
        private int droppedCount;

        public LatestFrameBuffer(Action<T> discardAction)
        {
            if (discardAction == null)
                throw new ArgumentNullException("discardAction");
            discard = discardAction;
        }

        public int DroppedCount
        {
            get { lock (gate) return droppedCount; }
        }

        public bool Publish(T item)
        {
            T old = default(T);
            bool hadPending = false;
            bool accepted;

            lock (gate)
            {
                if (completed)
                {
                    accepted = false;
                }
                else
                {
                    old = pending;
                    hadPending = hasPending;
                    pending = item;
                    if (hasPending)
                        droppedCount++;
                    hasPending = true;
                    accepted = true;
                }
            }

            if (!accepted)
            {
                discard(item);
                return false;
            }

            if (hadPending && !ReferenceEquals(old, null))
                discard(old);

            ready.Set();
            return true;
        }

        public bool TryTake(int millisecondsTimeout, out T item)
        {
            item = default(T);
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(
                Math.Max(0, millisecondsTimeout));

            while (true)
            {
                lock (gate)
                {
                    if (hasPending)
                    {
                        item = pending;
                        pending = default(T);
                        hasPending = false;
                        return true;
                    }

                    if (completed)
                        return false;
                }

                int remaining = (int)Math.Max(
                    0,
                    (deadline - DateTime.UtcNow).TotalMilliseconds);
                if (!ready.WaitOne(remaining))
                    return false;
            }
        }

        public void Complete()
        {
            lock (gate)
                completed = true;
            ready.Set();
        }

        public void Dispose()
        {
            Complete();

            T item;
            if (TryTake(0, out item) && !ReferenceEquals(item, null))
                discard(item);

            ready.Dispose();
        }
    }
}
