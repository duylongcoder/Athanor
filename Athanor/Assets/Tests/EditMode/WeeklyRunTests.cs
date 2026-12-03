using System;
using System.Collections.Generic;
using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>
    /// The run of the week rotates every Monday 00:00 UTC; every player gets the same run that week (a run code with the
    /// open-by-default unlocks), and is asked about it once a week. The player's level is one plus the goals they completed.
    /// </summary>
    public class WeeklyRunTests
    {
        static ContentDb Db() => new ContentDb(TestContent.Load());

        [Test]
        public void WeekOf_SundayLastSecondThenMondayMidnightUtc_TurnsTheWeek()
        {
            // Arrange
            var sunday = new DateTime(2026, 12, 6, 23, 59, 59, DateTimeKind.Utc);
            var monday = new DateTime(2026, 12, 7, 0, 0, 0, DateTimeKind.Utc);
            // Act
            int a = WeeklyRun.WeekOf(sunday), b = WeeklyRun.WeekOf(monday);
            // Assert
            Assert.AreEqual(a + 1, b);
            Assert.AreEqual(b, WeeklyRun.WeekOf(monday.AddDays(6.99)));
        }

        [Test]
        public void WeekOf_LocalTimeOfTheSameInstant_IsTheSameWeek()
        {
            // Arrange: Monday 05:00 in Hanoi (UTC+7) is still Sunday 22:00 UTC
            var utc = new DateTime(2026, 12, 6, 22, 0, 0, DateTimeKind.Utc);
            var hanoi = new DateTimeOffset(2026, 12, 7, 5, 0, 0, TimeSpan.FromHours(7));
            // Act
            int a = WeeklyRun.WeekOf(utc), b = WeeklyRun.WeekOf(hanoi.UtcDateTime);
            // Assert
            Assert.AreEqual(a, b);
        }

        [Test]
        public void WeekOf_TheEpochAndTheWeekBefore_AreZeroAndMinusOne()
        {
            // Act + Assert
            Assert.AreEqual(0, WeeklyRun.WeekOf(WeeklyRun.Epoch));
            Assert.AreEqual(-1, WeeklyRun.WeekOf(WeeklyRun.Epoch.AddSeconds(-1)));
        }

        [Test]
        public void CodeOf_ThreeYearsOfWeeks_EveryWeekItsOwnRun()
        {
            // Arrange
            var db = Db();
            var seen = new HashSet<string>();
            for (int week = 0; week < 156; week++)
            {
                // Act
                string code = WeeklyRun.CodeOf(db, week);
                // Assert
                Assert.IsTrue(seen.Add(code), "week " + week + " repeats " + code);
                Assert.AreEqual(code, WeeklyRun.CodeOf(db, week), "the same week is the same run for everyone");
            }
        }

        [Test]
        public void CodeOf_AnyWeek_IsTheWeeksSeedWithTheOpenByDefaultUnlocks()
        {
            // Arrange
            var db = Db();
            // Act
            bool ok = SeedCode.TryDecode(db, WeeklyRun.CodeOf(db, 42), out int seed, out var unlocks);
            // Assert
            Assert.IsTrue(ok);
            Assert.AreEqual(WeeklyRun.SeedOf(42), seed);
            CollectionAssert.AreEqual(Unlocks.Fresh(db).Ids.ToArray(), unlocks.Ids.ToArray());
        }

        [TestCase(10, 10, false)]
        [TestCase(11, 10, true)]
        [TestCase(9, 10, true)]        // the clock went back: ask again rather than never
        [TestCase(0, int.MinValue, true)]
        public void ShouldAsk_ThisWeekAndTheWeekLastAsked_AsksOncePerWeek(int week, int lastAsked, bool expected)
        {
            // Act
            bool ask = WeeklyRun.ShouldAsk(week, lastAsked);
            // Assert
            Assert.AreEqual(expected, ask);
        }

        [Test]
        public void Level_FreshProfile_IsOne()
        {
            // Act + Assert
            Assert.AreEqual(1, new Profile().Level);
        }

        [Test]
        public void Level_EachGoalCompleted_IsOneLevelAndOneUnlock()
        {
            // Arrange: a journal that meets every journal goal, and a profile that meets every run goal
            var db = Db();
            var journal = new Journal();
            foreach (var r in db.Recipes) journal.Learn(r.items);
            var data = new ProfileData { runsStarted = 1000, runsWon = 1000, wonNoRedraw = 1000, depthReached = 1000, ignites = 100000, chainLongest = 100, comboLargest = 100, bestIgnite = long.MaxValue / 2 };
            var profile = Profile.FromData(data, db, 3);
            // Act
            var done = profile.Evaluate(db, journal);
            // Assert
            Assert.AreEqual(1 + done.Count, profile.Level);
            Assert.AreEqual(db.Goals.Count, done.Count);
            Assert.AreEqual(done.Count(r => r.Item != null), profile.UnlockedStarters.Count + profile.UnlockedCatalysts.Count);
        }
    }
}
