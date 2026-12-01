namespace Rhyous.EasyCsv.Extensions
{
    public static class BoolExtensions
    {
        public static string ToCsv(this bool value, CsvFormat format)
        {
            if (format != null && format.BooleanCasing == BooleanCasing.Pascal)
                return value ? "True" : "False";
            return value ? "true" : "false";
        }
    }
}
