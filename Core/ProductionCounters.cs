namespace CV_app.Core
{
    public sealed class ProductionCounters
    {
        private readonly object sync = new object();
        private int total;
        private int ng;

        public int Total
        {
            get { lock (sync) return total; }
        }

        public int Ng
        {
            get { lock (sync) return ng; }
        }

        public void IncrementTotal()
        {
            lock (sync)
                total++;
        }

        public void IncrementNg()
        {
            lock (sync)
                ng++;
        }

        public void Snapshot(out int total, out int ng)
        {
            lock (sync)
            {
                total = this.total;
                ng = this.ng;
            }
        }

        public void Reset()
        {
            lock (sync)
            {
                total = 0;
                ng = 0;
            }
        }
    }
}
