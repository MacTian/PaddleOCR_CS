using System;
using System.Collections.Generic;

namespace CV_app.Core
{
    public static class QrResultPolicy
    {
        public static bool TryEvaluate(
            IEnumerable<string> codes,
            string expected,
            out bool isNg)
        {
            isNg = false;
            if (string.IsNullOrWhiteSpace(expected))
                return true;

            string target = expected.Trim();
            if (codes != null)
            {
                foreach (string code in codes)
                {
                    if (string.Equals(code, target, StringComparison.Ordinal))
                        return true;
                }
            }

            isNg = true;
            return true;
        }
    }
}
