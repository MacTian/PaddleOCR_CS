using System;

namespace CV_app.Core
{
    public static class SqlIdentifier
    {
        public static bool IsValid(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            if (!char.IsLetter(value[0]) && value[0] != '_')
                return false;

            for (int i = 1; i < value.Length; i++)
            {
                char current = value[i];
                if (!char.IsLetterOrDigit(current) && current != '_')
                    return false;
            }

            return true;
        }

        public static string Quote(string value)
        {
            if (!IsValid(value))
                throw new ArgumentException("数据库标识符不合法。", "value");

            return "\"" + value + "\"";
        }
    }
}
