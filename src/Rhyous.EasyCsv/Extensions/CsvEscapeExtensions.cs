namespace Rhyous.EasyCsv.Extensions
{
    public static class CsvEscapeExtensions
    {
        public static string EscapeCsv(this string text, string delimiter, bool neutralizeFormula)
        {
            if (text == null)
                text = string.Empty;
            if (neutralizeFormula && text.IsFormulaTrigger() && !text.IsInternationalPhone())
                text = "'" + text;
            if (!text.NeedsCsvQuotes(delimiter))
                return text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        public static bool NeedsCsvQuotes(this string text, string delimiter)
        {
            if (string.IsNullOrEmpty(text))
                return false;
            if (text.IndexOf('"') >= 0 || text.IndexOf('\r') >= 0 || text.IndexOf('\n') >= 0)
                return true;
            return !string.IsNullOrEmpty(delimiter) && text.Contains(delimiter);
        }
    }
}
