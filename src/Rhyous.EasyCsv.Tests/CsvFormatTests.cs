using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Rhyous.EasyCsv.Tests
{
    [TestClass]
    public class CsvFormatTests
    {
        [TestMethod]
        public void CsvFormat_DefaultsToLowerBooleanCasing()
        {
            // Act
            var format = new CsvFormat();

            // Assert
            Assert.AreEqual(BooleanCasing.Lower, format.BooleanCasing);
        }

        [TestMethod]
        public void CsvFormat_BooleanCasing_CanBePascal()
        {
            // Arrange
            var format = new CsvFormat();

            // Act
            format.BooleanCasing = BooleanCasing.Pascal;

            // Assert
            Assert.AreEqual(BooleanCasing.Pascal, format.BooleanCasing);
        }
    }
}
