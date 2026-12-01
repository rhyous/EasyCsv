using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhyous.EasyCsv.Extensions;

namespace Rhyous.EasyCsv.Tests.Extensions
{
    [TestClass]
    public class BoolExtensionsTests
    {
        [TestMethod]
        public void BoolExtensions_ToCsv_NullFormat_WritesLowerCase()
        {
            // Act
            var trueText = true.ToCsv(null);
            var falseText = false.ToCsv(null);

            // Assert
            Assert.AreEqual("true", trueText);
            Assert.AreEqual("false", falseText);
        }

        [TestMethod]
        public void BoolExtensions_ToCsv_LowerCasing_WritesLowerCase()
        {
            // Arrange
            var format = new CsvFormat { BooleanCasing = BooleanCasing.Lower };

            // Act
            var actual = true.ToCsv(format);

            // Assert
            Assert.AreEqual("true", actual);
        }

        [TestMethod]
        public void BoolExtensions_ToCsv_PascalCasing_WritesTrueAndFalse()
        {
            // Arrange
            var format = new CsvFormat { BooleanCasing = BooleanCasing.Pascal };

            // Act
            var trueText = true.ToCsv(format);
            var falseText = false.ToCsv(format);

            // Assert
            Assert.AreEqual("True", trueText);
            Assert.AreEqual("False", falseText);
        }
    }
}
