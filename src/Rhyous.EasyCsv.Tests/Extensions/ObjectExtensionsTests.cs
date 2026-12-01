using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhyous.EasyCsv;
using Rhyous.EasyCsv.Extensions;
using Rhyous.EasyCsv.Tests.Model;

namespace Rhyous.EasyCsv.Tests.Extensions
{
    [TestClass]
    public class ObjectExtensionsTests
    {
        [TestMethod]
        public void ObjectExtensions_ToCsvRow_NullObject_Test()
        {
            // Arrange
            A a = null;
            var expected = ",";
            var headers = typeof(A).GetHeaders();

            // Act
            var actual = a.ToCsvRow(headers);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_NullValue_Test()
        {
            // Arrange
            A a = new A { Id = 10 };
            var expected = "10,";
            var headers = typeof(A).GetHeaders();

            // Act
            var actual = a.ToCsvRow(headers);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_Basic_Test()
        {
            // Arrange
            var a = new A { Id = 10, Name = "Awesome Name" };
            var expected = "10,Awesome Name";
            var headers = typeof(A).GetHeaders();

            // Act
            var actual = a.ToCsvRow(headers);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_HasDelimn_Test()
        {
            // Arrange
            var a = new A { Id = 10, Name = "Awesome Name, Inc" };
            var expected = "10,\"Awesome Name, Inc\"";
            var headers = typeof(A).GetHeaders();

            // Act
            var actual = a.ToCsvRow(headers);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_DateAndNullable_Test()
        {
            // Arrange
            var a = new B
            {
                Id = 10,
                Name = "Awesome Name",
                Date = new DateTime(2019, 1, 1),
                NullableInt = 27,
                Guid = Guid.Parse("13f2ab47-9141-4ff0-8c27-c8c98c8429d3")
            };
            var expected = "10,Awesome Name,2019-01-01T00:00:00.0000000Z,27,13f2ab47-9141-4ff0-8c27-c8c98c8429d3";
            var headers = typeof(B).GetHeaders();

            // Act
            var actual = a.ToCsvRow(headers);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_NullableIsNull_Test()
        {
            // Arrange
            var a = new B
            {
                Id = 10,
                Name = "Awesome Name",
                Date = new DateTime(2019, 1, 1)
            };
            var expected = "10,Awesome Name,2019-01-01T00:00:00.0000000Z,,00000000-0000-0000-0000-000000000000";
            var headers = typeof(B).GetHeaders();

            // Act
            var actual = a.ToCsvRow(headers);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_Bool_WritesLowerCase()
        {
            var row = new Flag { OptedIn = true, Declined = false };
            var headers = typeof(Flag).GetHeaders();

            var actual = row.ToCsvRow(headers);

            Assert.AreEqual("true,false", actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_Bool_PascalCasing_WritesTrueAndFalse()
        {
            var row = new Flag { OptedIn = true, Declined = false };
            var format = new CsvFormat { BooleanCasing = BooleanCasing.Pascal };

            var actual = row.ToCsvRow(new[] { "OptedIn", "Declined" }, format: format);

            Assert.AreEqual("True,False", actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_LocalDate_WritesUtc()
        {
            var local = new DateTime(2019, 6, 1, 12, 0, 0, DateTimeKind.Local);
            var row = new Dated { When = local };
            var expected = local.ToUniversalTime().ToString("o", System.Globalization.CultureInfo.InvariantCulture);

            var actual = row.ToCsvRow(new[] { "When" });

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_NegativeNumber_StaysANumber()
        {
            var row = new A { Id = -5, Name = "n" };

            var actual = row.ToCsvRow(new[] { "Id", "Name" });

            Assert.AreEqual("-5,n", actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_QuoteAndNewLine_AreQuoted()
        {
            var row = new A { Id = 1, Name = "Say \"Hi\"\nthere" };

            var actual = row.ToCsvRow(new[] { "Id", "Name" });

            Assert.AreEqual("1,\"Say \"\"Hi\"\"\nthere\"", actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_FormulaText_IsPrefixed()
        {
            var row = new A { Id = 1, Name = "=1+1" };

            var actual = row.ToCsvRow(new[] { "Id", "Name" });

            Assert.AreEqual("1,'=1+1", actual);
        }

        [TestMethod]
        public void ObjectExtensions_ToCsvRow_InternationalPhone_IsNotPrefixed()
        {
            var row = new A { Id = 1, Name = "+1 555-0100" };

            var actual = row.ToCsvRow(new[] { "Id", "Name" });

            Assert.AreEqual("1,+1 555-0100", actual);
        }
    }

    public class Flag
    {
        public bool OptedIn { get; set; }
        public bool Declined { get; set; }
    }

    public class Dated
    {
        public DateTime When { get; set; }
    }
}
