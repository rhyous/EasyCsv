using System;
using System.Globalization;
using Rhyous.EasyCsv.Extensions;

namespace Rhyous.EasyCsv
{
    /// <summary>Formats one object as a CSV cell.</summary>
    public static class CsvCell
    {
        public static string Format(object value, string delimiter = ",", CsvFormat format = null)
        {
            if (value == null)
                return string.Empty;

            string text;
            if (value is bool boolean)
                text = boolean.ToCsv(format);
            else if (value is DateTime date)
                text = date.ToCsvUtc();
            else if (value is DateTimeOffset offset)
                text = offset.ToCsvUtc();
            else if (value is string raw)
                text = raw;
            else if (value is IFormattable formattable)
                text = formattable.ToString(null, CultureInfo.InvariantCulture);
            else
                text = value.ToString() ?? string.Empty;

            return text.EscapeCsv(delimiter, value.ShouldNeutralizeFormula());
        }
    }
}
