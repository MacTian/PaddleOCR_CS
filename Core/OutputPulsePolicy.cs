using System.Collections.Generic;

namespace CV_app.Core
{
    public sealed class OutputPulsePolicy
    {
        private readonly object sync = new object();
        private readonly List<int> pendingOutputs = new List<int>();

        public void Reset()
        {
            lock (sync)
                pendingOutputs.Clear();
        }

        public bool Record(int currentCount, bool isNg, int outGap)
        {
            lock (sync)
            {
                if (isNg)
                    pendingOutputs.Add(currentCount + outGap);

                bool output = false;
                for (int index = pendingOutputs.Count - 1; index >= 0; index--)
                {
                    int value = pendingOutputs[index];
                    if (value == currentCount)
                        output = true;
                    if (value <= currentCount)
                        pendingOutputs.RemoveAt(index);
                }

                return output;
            }
        }
    }
}
