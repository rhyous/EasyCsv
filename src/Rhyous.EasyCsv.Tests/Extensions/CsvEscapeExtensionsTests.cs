using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhyous.EasyCsv.Extensions;

namespace Rhyous.EasyCsv.Tests.Extensions
{
    [TestClass]
    public class CsvEscapeExtensionsTests
    {
        [TestMethod]
        public void CsvEscapeExtensions_NeedsCsvQuotes_DetectsDelimiterQuoteAndNewLine()
        {
            // Assert
            Assert.IsFalse(((string)null).NeedsCsvQuotes(","));
            Assert.IsFalse(string.Empty.NeedsCsvQuotes(","));
            Assert.IsFalse("Ada".NeedsCsvQuotes(","));
            Assert.IsTrue("Ada, Inc".NeedsCsvQuotes(","));
            Assert.IsFalse("Ada, Inc".NeedsCsvQuotes("|"));
            Assert.IsTrue("Say \"Hi\"".NeedsCsvQuotes(","));
            Assert.IsTrue("a\nb".NeedsCsvQuotes(","));
            Assert.IsTrue("a\rb".NeedsCsvQuotes(","));
        }

        [TestMethod]
        public void CsvEscapeExtensions_EscapeCsv_Null_ReturnsEmpty()
        {
            // Act
            var actual = ((string)null).EscapeCsv(",", true);

            // Assert
            Assert.AreEqual(string.Empty, actual);
        }

        [TestMethod]
        public void CsvEscapeExtensions_EscapeCsv_PlainText_StaysPlain()
        {
            // Act
            var actual = "Ada".EscapeCsv(",", true);

            // Assert
            Assert.AreEqual("Ada", actual);
        }

        [TestMethod]
        public void CsvEscapeExtensions_EscapeCsv_Formula_IsPrefixed()
        {
            // Act
            var actual = "=1+1".EscapeCsv(",", true);

            // Assert
            Assert.AreEqual("'=1+1", actual);
        }

        [TestMethod]
        public void CsvEscapeExtensions_EscapeCsv_FormulaNeutralizingOff_IsNotPrefixed()
        {
            // Act
            var actual = "=1+1".EscapeCsv(",", false);

            // Assert
            Assert.AreEqual("=1+1", actual);
        }

        [TestMethod]
        public void CsvEscapeExtensions_EscapeCsv_InternationalPhone_IsNotPrefixed()
        {
            // Act
            var actual = "+1 555-0100".EscapeCsv(",", true);

            // Assert
            Assert.AreEqual("+1 555-0100", actual);
        }

        [TestMethod]
        public void CsvEscapeExtensions_EscapeCsv_QuoteAndNewLine_AreQuoted()
        {
            // Act
            var actual = "Say \"Hi\"\nthere".EscapeCsv(",", false);

            // Assert
            Assert.AreEqual("\"Say \"\"Hi\"\"\nthere\"", actual);
        }

        [TestMethod]
        public void CsvEscapeExtensions_EscapeCsv_LeadingCarriageReturn_IsPrefixedAndQuoted()
        {
            // Act
            var actual = "\rcell".EscapeCsv(",", true);

            // Assert
            Assert.AreEqual("\"'\rcell\"", actual);
        }
    }
}
