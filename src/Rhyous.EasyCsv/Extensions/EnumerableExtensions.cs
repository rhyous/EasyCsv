using System;
using System.Collections.Generic;
using System.Text;

namespace Rhyous.EasyCsv.Extensions
{
    public static class EnumerableExtensions
    {
        public static string ToCsv<T>(this IEnumerable<T> ts, string delimn = ",", string newLine = "\r\n", bool includeHeaders = true, IComparer<string> comparer = null, CsvFormat format = null)
            where T : class
        {
            var headers = typeof(T).GetHeaders(comparer);
            var csv = new StringBuilder();
            if (includeHeaders && headers != null)
            {
                csv.Append(string.Join(delimn, headers));
                csv.Append(newLine);
            }

            if (ts == null)
                return csv.ToString();

            var hasRow = false;
            foreach (var item in ts)
            {
                if (hasRow)
                    csv.Append(newLine);
                csv.Append(item.ToCsvRow(headers, delimn, format));
                hasRow = true;
            }

            return csv.ToString();
        }
    }
}
