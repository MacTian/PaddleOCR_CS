using System;
using System.Collections.Generic;
using System.Globalization;

namespace CV_app.Core
{
    public static class ParameterValidator
    {
        private static readonly HashSet<string> BoolKeys = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase)
        {
            "engserver", "output", "imageprocess", "readqr",
            "binary", "binaryinverse"
        };

        private static readonly HashSet<string> NonNegativeIntKeys =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "capturedelay", "outgap", "mindiskfree", "xstart", "ystart",
                "swidth", "sheight", "woffset", "hoffset",
                "erodex", "erodey", "dilatex", "dilatey"
            };

        private static readonly HashSet<string> NumericKeys =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "matchthreshold", "laserox", "laseroy", "laseroa", "laserob",
                "lasercx", "lasercy", "laserca", "lasercb",
                "visionox", "visionoy", "visionor", "scale",
                "rangex", "rangey"
            };

        public static bool TryValidate(string key, string value, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(key))
            {
                error = "参数名不能为空。";
                return false;
            }

            value = value ?? "";
            if (BoolKeys.Contains(key))
            {
                bool parsed;
                if (!bool.TryParse(value.Trim(), out parsed))
                {
                    error = "参数 " + key + " 必须是 true 或 false。";
                    return false;
                }
                return true;
            }

            if (string.Equals(key, "imagesave", StringComparison.OrdinalIgnoreCase))
            {
                string normalized = value.Trim();
                if (!string.Equals(normalized, "null", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(normalized, "ng", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(normalized, "all", StringComparison.OrdinalIgnoreCase))
                {
                    error = "保存模式必须是 null、ng 或 all。";
                    return false;
                }
                return true;
            }

            if (string.Equals(key, "matchthreshold", StringComparison.OrdinalIgnoreCase))
            {
                double threshold;
                if (!TryParseDouble(value, out threshold)
                    || double.IsNaN(threshold)
                    || double.IsInfinity(threshold)
                    || threshold < 0d
                    || threshold > 1d)
                {
                    error = "模板匹配阈值必须在 0 到 1 之间。";
                    return false;
                }
                return true;
            }

            if (NonNegativeIntKeys.Contains(key))
            {
                int parsed;
                if (!int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed)
                    || parsed < 0)
                {
                    error = "参数 " + key + " 必须是大于等于 0 的整数。";
                    return false;
                }
                return true;
            }

            if (string.Equals(key, "blocksize", StringComparison.OrdinalIgnoreCase)
                || string.Equals(key, "filtersize", StringComparison.OrdinalIgnoreCase))
            {
                int parsed;
                if (!int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed)
                    || parsed < 0)
                {
                    error = "参数 " + key + " 必须是非负整数。";
                    return false;
                }
                if (string.Equals(key, "blocksize", StringComparison.OrdinalIgnoreCase)
                    && parsed != 0
                    && (parsed < 3 || parsed % 2 == 0))
                {
                    error = "二值化区块值必须是 0，或大于等于 3 的奇数。";
                    return false;
                }
                return true;
            }

            if (NumericKeys.Contains(key))
            {
                double parsed;
                if (!TryParseDouble(value, out parsed)
                    || double.IsNaN(parsed)
                    || double.IsInfinity(parsed))
                {
                    error = "参数 " + key + " 必须是有效数字。";
                    return false;
                }
                return true;
            }

            if (string.Equals(key, "mark_data", StringComparison.OrdinalIgnoreCase))
            {
                string[] parts = value.Split('$');
                if (parts.Length < 5)
                {
                    error = "标刻数据格式不完整，至少需要 5 段。";
                    return false;
                }
                for (int i = 1; i <= 4; i++)
                {
                    double parsed;
                    if (!TryParseDouble(parts[i], out parsed))
                    {
                        error = "标刻数据第 " + (i + 1) + " 段不是有效数字。";
                        return false;
                    }
                }
                return true;
            }

            return true;
        }

        private static bool TryParseDouble(string value, out double parsed)
        {
            if (double.TryParse(
                (value ?? "").Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out parsed))
            {
                return true;
            }

            return double.TryParse(
                (value ?? "").Trim(),
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out parsed);
        }
    }
}
