using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhyous.EasyCsv.Extensions;

namespace Rhyous.EasyCsv.Tests.Extensions
{
    [TestClass]
    public class DateTimeCsvExtensionsTests
    {
        [TestMethod]
        public void DateTimeCsvExtensions_ToCsvUtc_Unspecified_LabelsTheClockTimeUtc()
        {
            // Arrange
            var date = new DateTime(2019, 1, 1);

            // Act
            var actual = date.ToCsvUtc();

            // Assert
            Assert.AreEqual("2019-01-01T00:00:00.0000000Z", actual);
        }

        [TestMethod]
        public void DateTimeCsvExtensions_ToCsvUtc_Utc_KeepsTheInstant()
        {
            // Arrange
            var date = new DateTime(2019, 1, 1, 3, 4, 5, DateTimeKind.Utc);

            // Act
            var actual = date.ToCsvUtc();

            // Assert
            Assert.AreEqual("2019-01-01T03:04:05.0000000Z", actual);
        }

        [TestMethod]
        public void DateTimeCsvExtensions_ToCsvUtc_Local_ConvertsToUtc()
        {
            // Arrange
            var local = new DateTime(2019, 6, 1, 12, 0, 0, DateTimeKind.Local);
            var expected = local.ToUniversalTime().ToString("o", System.Globalization.CultureInfo.InvariantCulture);

            // Act
            var actual = local.ToCsvUtc();

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void DateTimeCsvExtensions_ToCsvUtc_DateTimeOffset_ConvertsToUtc()
        {
            // Arrange
            var offset = new DateTimeOffset(2019, 1, 1, 2, 0, 0, TimeSpan.FromHours(2));

            // Act
            var actual = offset.ToCsvUtc();

            // Assert
            Assert.AreEqual("2019-01-01T00:00:00.0000000+00:00", actual);
        }
    }
}
