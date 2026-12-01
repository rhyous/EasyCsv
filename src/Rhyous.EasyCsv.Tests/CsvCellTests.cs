using System;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Rhyous.EasyCsv.Tests
{
    [TestClass]
    public class CsvCellTests
    {
        [TestMethod]
        public void CsvCell_Format_Null_ReturnsEmpty()
        {
            // Act
            var actual = CsvCell.Format(null);

            // Assert
            Assert.AreEqual(string.Empty, actual);
        }

        [TestMethod]
        public void CsvCell_Format_Bool_UsesTheFormat()
        {
            // Arrange
            var format = new CsvFormat { BooleanCasing = BooleanCasing.Pascal };

            // Act
            var lower = CsvCell.Format(false);
            var pascal = CsvCell.Format(true, format: format);

            // Assert
            Assert.AreEqual("false", lower);
            Assert.AreEqual("True", pascal);
        }

        [TestMethod]
        public void CsvCell_Format_DateTime_WritesUtc()
        {
            // Arrange
            var date = new DateTime(2019, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Act
            var actual = CsvCell.Format(date);

            // Assert
            Assert.AreEqual("2019-01-01T00:00:00.0000000Z", actual);
        }

        [TestMethod]
        public void CsvCell_Format_DateTimeOffset_WritesUtc()
        {
            // Arrange
            var offset = new DateTimeOffset(2019, 1, 1, 2, 0, 0, TimeSpan.FromHours(2));

            // Act
            var actual = CsvCell.Format(offset);

            // Assert
            Assert.AreEqual("2019-01-01T00:00:00.0000000+00:00", actual);
        }

        [TestMethod]
        public void CsvCell_Format_String_QuotesAndNeutralizesFormulas()
        {
            // Act
            var formula = CsvCell.Format("=1+1");
            var phone = CsvCell.Format("+1 555-0100");
            var comma = CsvCell.Format("Ada, Inc", "|");

            // Assert
            Assert.AreEqual("'=1+1", formula);
            Assert.AreEqual("+1 555-0100", phone);
            Assert.AreEqual("Ada, Inc", comma);
        }

        [TestMethod]
        public void CsvCell_Format_Number_UsesInvariantCulture()
        {
            // Arrange
            var original = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            try
            {
                // Act
                var actual = CsvCell.Format(-1.5d);

                // Assert
                Assert.AreEqual("-1.5", actual);
            }
            finally
            {
                CultureInfo.CurrentCulture = original;
            }
        }

        [TestMethod]
        public void CsvCell_Format_Guid_UsesTheDefaultText()
        {
            // Arrange
            var id = Guid.Parse("13f2ab47-9141-4ff0-8c27-c8c98c8429d3");

            // Act
            var actual = CsvCell.Format(id);

            // Assert
            Assert.AreEqual("13f2ab47-9141-4ff0-8c27-c8c98c8429d3", actual);
        }

        [TestMethod]
        public void CsvCell_Format_OtherObject_UsesToString()
        {
            // Act
            var actual = CsvCell.Format(new PlainValue());

            // Assert
            Assert.AreEqual("plain", actual);
        }

        private class PlainValue
        {
            public override string ToString()
            {
                return "plain";
            }
        }
    }
}
