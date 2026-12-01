using System;

namespace Rhyous.EasyCsv.Extensions
{
    public static class FormulaExtensions
    {
        private static readonly char[] FormulaLead = { '=', '+', '-', '@', '\t', '\r' };

        public static bool IsFormulaTrigger(this string text)
        {
            return text != null && text.Length > 0 && text.IndexOfAny(FormulaLead) == 0;
        }

        public static bool IsInternationalPhone(this string value)
        {
            if (value == null || value.Length < 2 || value[0] != '+')
                return false;
            foreach (var character in value)
            {
                var isDigit = character >= '0' && character <= '9';
                var isPhoneMark = character == '+'
                    || character == ' '
                    || character == '('
                    || character == ')'
                    || character == '.'
                    || character == '-';
                if (!isDigit && !isPhoneMark)
                    return false;
            }
            return true;
        }

        public static bool ShouldNeutralizeFormula(this object value)
        {
            return !(value is bool
                || value is DateTime
                || value is DateTimeOffset
                || value is Guid
                || value is byte
                || value is sbyte
                || value is short
                || value is ushort
                || value is int
                || value is uint
                || value is long
                || value is ulong
                || value is float
                || value is double
                || value is decimal);
        }
    }
}
