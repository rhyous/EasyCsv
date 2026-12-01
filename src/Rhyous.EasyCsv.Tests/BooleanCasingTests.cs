using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Rhyous.EasyCsv.Tests
{
    [TestClass]
    public class BooleanCasingTests
    {
        [TestMethod]
        public void BooleanCasing_HasLowerAndPascal()
        {
            // Arrange
            var names = System.Enum.GetNames(typeof(BooleanCasing));

            // Act
            var lower = BooleanCasing.Lower;
            var pascal = BooleanCasing.Pascal;

            // Assert
            CollectionAssert.AreEquivalent(new[] { "Lower", "Pascal" }, names);
            Assert.AreNotEqual(lower, pascal);
        }
    }
}
