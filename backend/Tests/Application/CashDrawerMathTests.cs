using System;
using System.Linq;
using Application.Common;
using Application.Settings;
using Domain.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests.Application
{
    [TestClass]
    public class CashDrawerMathTests
    {
        private static CashMovementLine Line(int? methodId, string name, bool isCash, CashDirection direction, decimal amount)
            => new(methodId, name, isCash, direction, amount);

        [TestMethod]
        public void Net_SubtractsOutgoingMovements()
        {
            var lines = new[]
            {
                Line(1, "نقد", true, CashDirection.In, 700m),
                Line(1, "نقد", true, CashDirection.Out, 200m),
            };

            Assert.AreEqual(500m, CashDrawerMath.Net(lines));
        }

        [TestMethod]
        public void ExpectedClosing_IsOpeningPlusNet()
        {
            var lines = new[]
            {
                Line(1, "نقد", true, CashDirection.In, 1400m),
                Line(2, "تحويل بنكي", false, CashDirection.In, 600m),
                Line(1, "نقد", true, CashDirection.Out, 400m),
            };

            Assert.AreEqual(10000m, CashDrawerMath.ExpectedClosing(8400m, lines));
        }

        [TestMethod]
        public void ExpectedCashClosing_IgnoresNonCashMethods()
        {
            var lines = new[]
            {
                Line(1, "نقد", true, CashDirection.In, 700m),
                Line(2, "تحويل بنكي", false, CashDirection.In, 1000m),
            };

            Assert.AreEqual(2700m, CashDrawerMath.ExpectedClosing(1000m, lines));
            Assert.AreEqual(700m, CashDrawerMath.ExpectedCashClosing(0m, lines));
        }

        [TestMethod]
        public void Variance_IsNegativeWhenTheBoxIsShort()
        {
            Assert.AreEqual(-50m, CashDrawerMath.Variance(1950m, 2000m));
            Assert.AreEqual(25m, CashDrawerMath.Variance(2025m, 2000m));
        }

        [TestMethod]
        public void SplitByMethod_SeparatesCollectedFromRefunded()
        {
            var lines = new[]
            {
                Line(1, "نقد", true, CashDirection.In, 700m),
                Line(1, "نقد", true, CashDirection.In, 300m),
                Line(1, "نقد", true, CashDirection.Out, 200m),
                Line(2, "فيزا", false, CashDirection.In, 1200m),
            };

            var split = CashDrawerMath.SplitByMethod(lines);

            var cash = split.Single(s => s.MethodId == 1);
            Assert.AreEqual(1000m, cash.Collected);
            Assert.AreEqual(200m, cash.Refunded);
            Assert.AreEqual(800m, cash.Net);
            Assert.AreEqual(3, cash.Count);

            var card = split.Single(s => s.MethodId == 2);
            Assert.AreEqual(1200m, card.Collected);
            Assert.AreEqual(0m, card.Refunded);
            Assert.IsFalse(card.IsCash);
        }

        [TestMethod]
        public void SplitByMethod_KeepsUnassignedMovementsInTheTotal()
        {
            var lines = new[]
            {
                Line(1, "نقد", true, CashDirection.In, 500m),
                Line(null, "غير محددة", false, CashDirection.In, 250m),
            };

            var split = CashDrawerMath.SplitByMethod(lines);

            Assert.AreEqual(2, split.Count);
            Assert.AreEqual(750m, split.Sum(s => s.Net));
        }

        [TestMethod]
        public void Round_UsesTwoDecimalsAwayFromZero()
        {
            Assert.AreEqual(466.66m, CashDrawerMath.Round(466.655m));
            Assert.AreEqual(0.01m, CashDrawerMath.Round(0.005m));
        }
    }
}
