using Application.Common;
using Application.Settings;
using Domain.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests.Application
{
    [TestClass]
    public class DrawerSessionTests
    {
        [TestMethod]
        public void Close_StoresVarianceAgainstExpectedCash()
        {
            var session = DrawerSession.Open(7, 5000m, 5000m, false, null).Value!;

            var closed = session.Close(7, 5700m, 5650m, 5600m, "نقص 50");

            Assert.IsTrue(closed.IsSuccess);
            Assert.AreEqual(DrawerSessionStatus.Closed, session.Status);
            Assert.AreEqual(-50m, session.Variance);
            Assert.AreEqual(5600m, session.CountedCash);
        }

        [TestMethod]
        public void Close_Twice_IsRefused()
        {
            var session = DrawerSession.Open(7, 0m, 0m).Value!;
            Assert.IsTrue(session.Close(7, 100m, 100m, 100m, null).IsSuccess);

            Assert.IsFalse(session.Close(7, 200m, 200m, 200m, null).IsSuccess);
            Assert.AreEqual(100m, session.CountedCash);
        }

        [TestMethod]
        public void Close_WithNegativeCount_IsRefused()
        {
            var session = DrawerSession.Open(7, 0m, 0m).Value!;

            Assert.IsFalse(session.Close(7, 100m, 100m, -1m, null).IsSuccess);
            Assert.AreEqual(DrawerSessionStatus.Open, session.Status);
        }

        [TestMethod]
        public void Open_WithoutAUser_IsRefused()
        {
            Assert.IsFalse(DrawerSession.Open(0, 0m, 0m).IsSuccess);
        }
    }

    [TestClass]
    public class BusinessClockTests
    {
        private static IBusinessClock Cairo() => new BusinessClock(new CenterSettings { TimeZoneId = "Africa/Cairo" });

        [TestMethod]
        public void LateUtcEvening_IsTheNextDayInCairo()
        {
            var clock = Cairo();

            var businessDate = clock.ToBusinessDate(new System.DateTime(2026, 11, 30, 22, 30, 0, System.DateTimeKind.Utc));

            Assert.AreEqual(new System.DateOnly(2026, 12, 1), businessDate);
        }

        [TestMethod]
        public void StartOfDay_RoundTripsToTheSameBusinessDate()
        {
            var clock = Cairo();
            var day = new System.DateOnly(2026, 12, 1);

            var start = clock.StartOfDayUtc(day);

            Assert.AreEqual(System.DateTimeKind.Utc, start.Kind);
            Assert.AreEqual(day, clock.ToBusinessDate(start));
            Assert.AreEqual(day.AddDays(-1), clock.ToBusinessDate(start.AddSeconds(-1)));
        }

        [TestMethod]
        public void UnknownZone_FallsBackInsteadOfThrowing()
        {
            var clock = new BusinessClock(new CenterSettings { TimeZoneId = "Nowhere/Atlantis" });

            Assert.IsTrue(clock.Today.Year > 2000);
        }
    }
}
