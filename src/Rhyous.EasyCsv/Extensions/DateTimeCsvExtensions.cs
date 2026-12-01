using System;
using System.Globalization;

namespace Rhyous.EasyCsv.Extensions
{
    public static class DateTimeCsvExtensions
    {
        public static string ToCsvUtc(this DateTime date)
        {
            var utc = date.Kind == DateTimeKind.Local
                ? date.ToUniversalTime()
                : DateTime.SpecifyKind(date, DateTimeKind.Utc);
            return utc.ToString("o", CultureInfo.InvariantCulture);
        }

        public static string ToCsvUtc(this DateTimeOffset offset)
        {
            return offset.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture);
        }
    }
}
