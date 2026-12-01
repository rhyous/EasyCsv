namespace Rhyous.EasyCsv
{
    /// <summary>How a <see cref="bool"/> is written in a cell.</summary>
    public enum BooleanCasing
    {
        /// <summary><c>true</c> and <c>false</c>.</summary>
        Lower,

        /// <summary><c>True</c> and <c>False</c>.</summary>
        Pascal
    }

    /// <summary>Options for writing CSV cells. The default bool text is <c>true</c> and <c>false</c>.</summary>
    public class CsvFormat
    {
        public BooleanCasing BooleanCasing { get; set; } = BooleanCasing.Lower;
    }
}
