using System;
using System.Globalization;

namespace Rhyous.EasyCsv
{
    /// <summary>Formats one object as a CSV cell.</summary>
    public static class CsvCell
    {
        private static readonly char[] FormulaLead = { '=', '+', '-', '@', '\t', '\r' };

        public static string Format(object value, string delimiter = ",", CsvFormat format = null)
        {
            if (value == null)
                return string.Empty;

            return Escape(ToText(value, format), delimiter, NeutralizeFormula(value));
        }

        private static string ToText(object value, CsvFormat format)
        {
            if (value is bool boolean)
                return FormatBoolean(boolean, format);
            if (value is DateTime date)
                return AsUtc(date).ToString("o", CultureInfo.InvariantCulture);
            if (value is DateTimeOffset offset)
                return offset.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture);
            if (value is string text)
                return text;
            if (value is IFormattable formattable)
                return formattable.ToString(null, CultureInfo.InvariantCulture);
            return value.ToString() ?? string.Empty;
        }

        private static string FormatBoolean(bool boolean, CsvFormat format)
        {
            if (format != null && format.BooleanCasing == BooleanCasing.Pascal)
                return boolean ? "True" : "False";
            return boolean ? "true" : "false";
        }

        private static DateTime AsUtc(DateTime date)
        {
            if (date.Kind == DateTimeKind.Local)
                return date.ToUniversalTime();
            return DateTime.SpecifyKind(date, DateTimeKind.Utc);
        }

        private static bool NeutralizeFormula(object value)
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

        private static string Escape(string text, string delimiter, bool neutralizeFormula)
        {
            if (neutralizeFormula && IsFormulaTrigger(text) && !IsInternationalPhone(text))
                text = "'" + text;
            if (!NeedsQuotes(text, delimiter))
                return text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        private static bool IsFormulaTrigger(string text)
        {
            return text.Length > 0 && text.IndexOfAny(FormulaLead) == 0;
        }

        private static bool IsInternationalPhone(string value)
        {
            if (value.Length < 2 || value[0] != '+')
                return false;
            foreach (var character in value)
            {
                if (!IsPhoneCharacter(character))
                    return false;
            }
            return true;
        }

        private static bool IsPhoneCharacter(char character)
        {
            return (character >= '0' && character <= '9')
                || character == '+'
                || character == ' '
                || character == '('
                || character == ')'
                || character == '.'
                || character == '-';
        }

        private static bool NeedsQuotes(string text, string delimiter)
        {
            if (text.IndexOf('"') >= 0 || text.IndexOf('\r') >= 0 || text.IndexOf('\n') >= 0)
                return true;
            return !string.IsNullOrEmpty(delimiter) && text.Contains(delimiter);
        }
    }
}
