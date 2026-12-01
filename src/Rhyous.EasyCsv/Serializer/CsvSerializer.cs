using Rhyous.EasyCsv.Extensions;
using Rhyous.StringLibrary;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Rhyous.EasyCsv
{
    public class CsvSerializer : ICsvSerializer
    {
        public CsvFormat Format { get; set; }

        public string Serialize(object o, string delimn = ",")
        {
            IEnumerable<string> headers;
            if (o.GetType().IsGenericType && o is IEnumerable<object> enumerable)
            {
                var first = enumerable.FirstOrDefault();
                if (first == null)
                    return string.Empty;
                headers = first.GetType().GetProperties().Select(p => p.Name);
                var csv = new StringBuilder();
                foreach (var item in enumerable)
                {
                    csv.Append(item.ToCsvRow(headers, delimn, Format));
                    csv.Append(Environment.NewLine);
                }
                return csv.ToString();
            }
            headers = o.GetType().GetProperties().Select(p => p.Name);
            return o.ToCsvRow(headers, delimn, Format);
        }

        public T Deserialize<T>(string csvString)
            where T : new()
        {
            return Deserialize<T>(csvString.ToStream());
        }

        public T Deserialize<T>(Stream csvStream)
            where T : new()
        {
            var csv = new Csv(csvStream);
            var typeOfT = typeof(T);

            if (typeOfT.IsGenericType && typeof(IEnumerable<object>).IsAssignableFrom(typeOfT))
            {
                var itemType = typeOfT.GetGenericArguments().First();
                var mi = GetType().GetMethod(nameof(DeserializeList), BindingFlags.NonPublic | BindingFlags.Instance);
                var method = mi.MakeGenericMethod(itemType);
                var result = method.Invoke(this, new[] { csv });
                return (T)result;
            }

            return DeserializeSingleObject<T>(csv);
        }

        private T DeserializeSingleObject<T>(ICsv csv)
            where T : new()
        {
            var list = new List<T>();
            foreach (var csvRow in csv.Rows)
            {
                var tObj = new T();
                foreach (var header in csv.Headers)
                {
                    var propInfo = typeof(T).GetPropertyInfo(header, StringComparison.OrdinalIgnoreCase);
                    var value = csvRow[header];
                    propInfo.SetValue(tObj, value.ToType(propInfo.PropertyType));
                }
                list.Add(tObj);
            }
            // T is not a list
            return (T)list.First();
        }

        /// <summary>Used to make a generic method.</summary>
        /// <typeparam name="T">The item type of the list elements.</typeparam>
        /// <param name="csv">The <see cref="ICsv"/> instance of the csv.</param>
        /// <returns>A list instance of the deserialized items.</returns>
        private List<T> DeserializeList<T>(ICsv csv)
            where T : new()
        {
            var list = new List<T>();
            foreach (var csvRow in csv.Rows)
            {
                var tObj = new T();
                foreach (var header in csv.Headers)
                {
                    var propInfo = typeof(T).GetPropertyInfo(header, StringComparison.OrdinalIgnoreCase);
                    var value = csvRow[header];
                    propInfo.SetValue(tObj, value.ToType(propInfo.PropertyType));
                }
                list.Add(tObj);
            }
            // T is not a list
            return list;
        }
    }
}
