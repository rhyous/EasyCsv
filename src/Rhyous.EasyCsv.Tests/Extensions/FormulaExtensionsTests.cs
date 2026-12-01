using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhyous.EasyCsv.Extensions;

namespace Rhyous.EasyCsv.Tests.Extensions
{
    [TestClass]
    public class FormulaExtensionsTests
    {
        [TestMethod]
        public void FormulaExtensions_IsFormulaTrigger_MatchesALeadingTrigger()
        {
            // Assert
            Assert.IsTrue("=1+1".IsFormulaTrigger());
            Assert.IsTrue("+1".IsFormulaTrigger());
            Assert.IsTrue("-5".IsFormulaTrigger());
            Assert.IsTrue("@sum".IsFormulaTrigger());
            Assert.IsTrue("\tcell".IsFormulaTrigger());
            Assert.IsTrue("\rcell".IsFormulaTrigger());
        }

        [TestMethod]
        public void FormulaExtensions_IsFormulaTrigger_RejectsOrdinaryText()
        {
            // Assert
            Assert.IsFalse(((string)null).IsFormulaTrigger());
            Assert.IsFalse(string.Empty.IsFormulaTrigger());
            Assert.IsFalse("Ada".IsFormulaTrigger());
        }

        [TestMethod]
        public void FormulaExtensions_IsInternationalPhone_AcceptsAPhone()
        {
            // Assert
            Assert.IsTrue("+1 555-0100".IsInternationalPhone());
            Assert.IsTrue("+1(555)0100".IsInternationalPhone());
        }

        [TestMethod]
        public void FormulaExtensions_IsInternationalPhone_RejectsOtherPlusText()
        {
            // Assert
            Assert.IsFalse(((string)null).IsInternationalPhone());
            Assert.IsFalse("+".IsInternationalPhone());
            Assert.IsFalse("+cmd".IsInternationalPhone());
            Assert.IsFalse("555".IsInternationalPhone());
        }

        [TestMethod]
        public void FormulaExtensions_ShouldNeutralizeFormula_SkipsWriterFormattedTypes()
        {
            // Assert
            Assert.IsFalse(true.ShouldNeutralizeFormula());
            Assert.IsFalse(new DateTime(2019, 1, 1).ShouldNeutralizeFormula());
            Assert.IsFalse(DateTimeOffset.UtcNow.ShouldNeutralizeFormula());
            Assert.IsFalse(Guid.Empty.ShouldNeutralizeFormula());
            Assert.IsFalse(((byte)1).ShouldNeutralizeFormula());
            Assert.IsFalse(((sbyte)1).ShouldNeutralizeFormula());
            Assert.IsFalse(((short)1).ShouldNeutralizeFormula());
            Assert.IsFalse(((ushort)1).ShouldNeutralizeFormula());
            Assert.IsFalse(1.ShouldNeutralizeFormula());
            Assert.IsFalse(1U.ShouldNeutralizeFormula());
            Assert.IsFalse(1L.ShouldNeutralizeFormula());
            Assert.IsFalse(1UL.ShouldNeutralizeFormula());
            Assert.IsFalse(1.5f.ShouldNeutralizeFormula());
            Assert.IsFalse(1.5d.ShouldNeutralizeFormula());
            Assert.IsFalse(1.5m.ShouldNeutralizeFormula());
        }

        [TestMethod]
        public void FormulaExtensions_ShouldNeutralizeFormula_IncludesText()
        {
            // Assert
            Assert.IsTrue("=1+1".ShouldNeutralizeFormula());
            Assert.IsTrue(new object().ShouldNeutralizeFormula());
        }
    }
}
