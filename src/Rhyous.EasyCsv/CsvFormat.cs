namespace Rhyous.EasyCsv
{
    /// <summary>Options for writing CSV cells. The default bool text is <c>true</c> and <c>false</c>.</summary>
    public class CsvFormat
    {
        public BooleanCasing BooleanCasing { get; set; } = BooleanCasing.Lower;
    }
}
