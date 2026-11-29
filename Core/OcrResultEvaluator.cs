using System;
using System.Text.RegularExpressions;

namespace CV_app.Core
{
    public static class OcrResultEvaluator
    {
        public static bool TryEvaluate(
            string actual,
            string expected,
            out bool isNg,
            out string normalizedActual,
            out string normalizedExpected)
        {
            normalizedActual = Normalize(actual);
            normalizedExpected = Normalize(expected);
            isNg = true;

            if (normalizedExpected.Length == 0)
                return false;

            isNg = !string.Equals(
                normalizedActual,
                normalizedExpected,
                StringComparison.Ordinal);
            return true;
        }

        public static string Normalize(string value)
        {
            return value == null ? "" : Regex.Replace(value, @"\s", "");
        }
    }
}
