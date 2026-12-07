using System;
using System.Collections.Generic;
using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>
    /// Two simulated players on the full Phase 3 game (unlocks, aspects, events), each starting from an
    /// empty journal and a fresh profile and keeping both from run to run.
    ///   Admin: knows every recipe and how a bench resolves (the scripted player on the real content).
    ///   Newcomer: knows only what its own journal holds, plans with that, and spends spare tiles trying
    ///   pairs it has not tried, following the journal's hints.
    /// Run the report: dotnet run --project tools/CoreReports -- roles (the simulation itself is in Sim.cs)
    /// </summary>
    public class RoleSimTests
    {
        [Test] public void Newcomer_OverFortyRuns_LearnsAndReachesTheDeep()
        {
            // a smoke test of the simulated newcomer: it must fill its journal and reach the deep
            var db = new ContentDb(TestContent.Load());
            var career = Sim.Play(db, false, 1, 40);
            Assert.That(career.Journal.Last(), Is.GreaterThan(career.Journal.First()), "the journal never grew");
            Assert.That(career.Journal.Last(), Is.GreaterThanOrEqualTo(20), "journal " + career.Journal.Last());
            Assert.That(career.Depth.Max(), Is.GreaterThanOrEqualTo(3), "deepest " + career.Depth.Max());
        }

        // The two player tiers the owner set on 2026-12-04 (docs/handover/PLAN-R3.md § 10): the bands the depth targets were picked by.

        // 100 seeds and 20 players: the whole runs of the plan (200, 60 x 30) take more than ten minutes on Mono.

        [TestCase(false), TestCase(true), Timeout(600000)]
        public void Expert_Over100Seeds_ReachesDepthTenInTheOwnersBand(bool fullProfile)
        {
            var db = new ContentDb(TestContent.Load());
            var runs = Enumerable.Range(1, 100).Select(seed => Sim.Autoplay(db, seed, RunOptions.Full(fullProfile ? Unlocks.All(db) : Unlocks.Fresh(db)))).ToList();
            int reached = runs.Count(r => r.Depth >= 10);   // a run won by a seed before depth 10 does not count
            Assert.That(reached, Is.InRange(65, 85), "depth 10 in " + reached + "/100: the target is 65 to 85%");
        }

        [Test, Timeout(600000)] public void Learner_TwentyPlayersOverThirtyRuns_FirstReachesDepthTenWhenTheOwnerAsks()
        {
            var db = new ContentDb(TestContent.Load());
            var careers = Enumerable.Range(1, 20).Select(player => Sim.Play(db, false, player, 30)).ToList();
            var first = careers.Select(c => c.Depth.FindIndex(d => d >= 10) + 1).ToList();   // 0: never
            Assert.AreEqual(0, first.Count(run => run == 0), "players who never reached depth 10 in 30 runs");
            first.Sort();
            Assert.That(first[first.Count / 2], Is.InRange(8, 20), "median run of the first depth 10");
            double early = careers.SelectMany(c => c.Depth.Take(3)).Average();
            Assert.Less(early, 5.0, "average depth of the first three runs");
        }

        [Test] public void Admin_WithinADozenRuns_WinsFromAFreshProfile()
        {
            var db = new ContentDb(TestContent.Load());
            var career = Sim.Play(db, true, 1, 12);
            Assert.That(career.FirstWin, Is.InRange(1, 12), "an informed player should make the Ultimate within a dozen runs");
        }
    }
}
