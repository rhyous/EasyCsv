using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rhyous.EasyCsv.Extensions
{
    public static class ObjectExtensions
    {
        public static string ToCsvRow(this object o, IEnumerable<string> headers, string delimn = ",", CsvFormat format = null)
        {
            if (o == null)
            {
                if (headers == null || !headers.Any())
                    return string.Empty;
                return string.Join(delimn, headers.Select(h => string.Empty));
            }

            var headerArray = headers == null ? new string[0] : headers.ToArray();
            var row = new StringBuilder();
            for (int i = 0; i < headerArray.Length; i++)
            {
                if (i > 0)
                    row.Append(delimn);
                row.Append(CsvCell.Format(o.GetPropertyValue(headerArray[i]), delimn, format));
            }
            return row.ToString();
        }
    }
}
