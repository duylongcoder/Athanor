using System.Collections.Generic;
using System.Linq;
using System.Text;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>
    /// The hard rules (RunInvariants) hold whatever is mixed: any stack of catalysts, any tile multipliers, any bench, and whole runs
    /// played by a player that picks at random. Every random choice comes from a fixed seed, so a failure names its seed.
    /// </summary>
    public class RunInvariantsTests
    {
        const int Cases = 400, Runs = 60, MoveGuard = 3000;

        static ContentDb Db() => new ContentDb(TestContent.Load());

        // ---- one reaction and one Ignite ------------------------------------------------------------

        [Test]
        public void Score_AnyStackOfCatalystsAndTileMultipliers_StaysInRange()
        {
            // Arrange
            var db = Db();
            var rng = new Rng(7);
            for (int c = 0; c < Cases; c++)
            {
                var catalysts = RandomStack(db, rng, rng.Range(120));
                var rules = RandomRules(rng);
                var recipe = db.Recipes[rng.Range(db.Recipes.Count)];
                var tiles = new[] { Bench.Centre, 1, 3, 5, 7 }.Take(recipe.items.Length).ToArray();
                var ctx = new ScoreContext { Depth = 1 + rng.Range(100), Rules = rules, EmptyTiles = rng.Range(9), TripleFirst = rng.Range(2) == 0 };
                // Act
                long p = IgniteResolver.Score(db, recipe, tiles, true, true, 1 + rng.Range(8), catalysts, ctx);
                // Assert
                Assert.That(p, Is.InRange(0L, IgniteResolver.MaxReactionPotency), "case " + c + ", " + catalysts.Count + " catalysts");
            }
        }

        [Test]
        public void Resolve_AnyBenchAndAnyStack_EndsAndMakesNothingFromNothing()
        {
            // Arrange
            var db = Db();
            var rng = new Rng(11);
            var ids = db.Materials.Select(m => m.id).ToArray();
            for (int c = 0; c < Cases; c++)
            {
                var bench = new Bench();
                for (int t = 0; t < Bench.TileCount; t++) if (rng.Range(4) != 0) bench.Tiles[t] = ids[rng.Range(ids.Length)];
                var catalysts = RandomStack(db, rng, rng.Range(40));
                var ctx = new ScoreContext { Depth = 1 + rng.Range(100), Rules = RandomRules(rng) };
                // Act
                var r = IgniteResolver.Resolve(bench, db, new Journal(), new HashSet<string>(), catalysts, ctx);
                var outcome = new IgniteOutcome { Events = r.Events, Gained = r.Events.Sum(e => e.Potency), Final = r.Final };
                // Assert
                Assert.IsNull(RunInvariants.CheckIgnite(outcome, bench.Count), "case " + c);
            }
        }

        // ---- whole runs -----------------------------------------------------------------------------

        [Test]
        public void Run_RandomPlayerEveryUnlock_KeepsEveryHardRuleAndEnds()
        {
            var db = Db();
            Deepest = 0;
            for (int seed = 1; seed <= Runs; seed++)
            {
                // Act
                PlayRandom(db, seed, Unlocks.All(db), out var broken, out var ended);
                // Assert
                Assert.IsNull(broken, "seed " + seed + ": " + broken);
                Assert.IsTrue(ended, "seed " + seed + ": the run did not end within " + MoveGuard + " moves");
            }
            Assert.AreEqual(db.FinalDepth, Deepest, "no random run reached the final depth");
        }

        [Test]
        public void Run_RandomPlayerFreshProfile_KeepsEveryHardRuleAndEnds()
        {
            var db = Db();
            for (int seed = 101; seed <= 100 + Runs; seed++)
            {
                // Act
                PlayRandom(db, seed, Unlocks.Fresh(db), out var broken, out var ended);
                // Assert
                Assert.IsNull(broken, "seed " + seed + ": " + broken);
                Assert.IsTrue(ended, "seed " + seed);
            }
        }

        [Test]
        public void Run_SameSeedAndSameChoices_IsTheSameRun()
        {
            // Arrange
            var db = Db();
            for (int seed = 1; seed <= 10; seed++)
            {
                // Act
                var a = PlayRandom(db, seed, Unlocks.All(db), out _, out _);
                var b = PlayRandom(db, seed, Unlocks.All(db), out _, out _);
                // Assert
                Assert.AreEqual(a, b, "seed " + seed);
            }
        }

        [Test]
        public void Run_SameSeedEmptyOrFullJournal_DrawsTheSameRun()
        {
            // Arrange: a shared seed is the same run for every player, whatever their journal holds (hard rule H7). What a player
            // knows may change how well they do (a discovery scores more, some catalysts make it cost no trial), so one of the two
            // may end first; up to there every draw must be the same, and a hint must have been taken before it.
            var db = Db();
            var full = new Journal();
            foreach (var r in db.Recipes) full.Learn(r.items);
            int hintsBeforeAnEnd = 0;
            for (int seed = 1; seed <= Runs; seed++)
            {
                // Act
                var a = Descend(db, seed, new Journal());
                var b = Descend(db, seed, Journal.FromData(full.ToData()));
                // Assert
                int shared = System.Math.Min(a.Count, b.Count) - 1;     // the last line is the end of the shorter run
                Assert.AreEqual(a.Take(shared).ToArray(), b.Take(shared).ToArray(), "seed " + seed);
                if (a.Take(shared - 1).Any(l => l.EndsWith(HintTaken))) hintsBeforeAnEnd++;
            }
            Assert.That(hintsBeforeAnEnd, Is.GreaterThan(0), "no run took a hint option with draws after it: the test proves nothing");
        }

        [Test]
        public void Run_ScriptedPlayerEveryUnlock_KeepsEveryHardRule()
        {
            var db = Db();
            for (int seed = 1; seed <= 20; seed++)
            {
                // Arrange
                var run = new RunState(db, new Journal(), seed, 1, RunOptions.Full(Unlocks.All(db)));
                var bot = new AutoPlayer(db);
                // Act + Assert, after every move
                for (int guard = 0; guard < 120 * db.FinalDepth && !Over(run); guard++)
                {
                    if (bot.Decide(run) == AutoMove.ReadyToIgnite)
                    {
                        int placed = run.Bench.Count;
                        Assert.IsNull(RunInvariants.CheckIgnite(run.Ignite(), placed), "seed " + seed);
                    }
                    Assert.IsNull(RunInvariants.Check(run, db), "seed " + seed);
                }
                Assert.IsTrue(Over(run), "seed " + seed);
            }
        }

        [Test]
        public void Targets_TheShippedContent_RiseEveryDepthAndStayInsideALong()
        {
            // Arrange
            var db = Db();
            // Act
            var broken = RunInvariants.CheckTargets(db);
            // Assert
            Assert.IsNull(broken);
        }

        // ---- helpers --------------------------------------------------------------------------------

        /// <summary>The deepest depth any random run reached (the fuzz must meet the final depth, or it proves little).</summary>
        static int Deepest;

        static bool Over(RunState run) => run.Phase == RunPhase.Won || run.Phase == RunPhase.Lost;

        /// <summary>Any catalysts of the content, repeats allowed (free mixing has no limit on count).</summary>
        static List<CatalystData> RandomStack(ContentDb db, Rng rng, int n)
        {
            var list = new List<CatalystData>();
            for (int i = 0; i < n; i++) list.Add(db.Catalysts[rng.Range(db.Catalysts.Count)]);
            return list;
        }

        static BenchRules RandomRules(Rng rng)
        {
            var r = new BenchRules { Diagonals = rng.Range(3) == 0, HeatPlus = rng.Range(4), RiShift = rng.Range(7) - 3 };
            for (int t = 0; t < Bench.TileCount; t++)
            {
                r.HubMult[t] = 1 + rng.Range(1000);
                r.Heavy[t] = rng.Range(2) == 0;
                r.RiBonus[t] = rng.Range(4);
                r.SeedBonus[t] = rng.Range(50);
            }
            return r;
        }

        /// <summary>
        /// A player that chooses at random: any offer, any event option, redraws now and then, and lays a random part of its hand.
        /// Checks the hard rules after every move. Returns a trace of the run (for the determinism test).
        /// </summary>
        static string PlayRandom(ContentDb db, int seed, Unlocks unlocks, out string broken, out bool ended)
        {
            var run = new RunState(db, new Journal(), seed, 1, RunOptions.Full(unlocks));
            var rng = new Rng(seed * 31 + 5);
            var trace = new StringBuilder();
            broken = RunInvariants.Check(run, db);
            for (int move = 0; move < MoveGuard && broken == null && !Over(run); move++)
            {
                switch (run.Phase)
                {
                    case RunPhase.DepthCleared:
                    case RunPhase.GiftOffer:
                        TestContent.TakeAny(run, rng);
                        break;
                    case RunPhase.SeedChoice: TestContent.SeedMove(run, rng); break;
                    case RunPhase.AspectOffer:
                        run.ChooseAspect(run.AspectOffer[rng.Range(run.AspectOffer.Count)].Data.id);
                        break;
                    case RunPhase.EventOffer:
                        run.ChooseEventOption(rng.Range(run.EventOptions.Count));
                        break;
                    case RunPhase.Playing:
                        if (rng.Range(6) == 0 && run.Redraw()) break;
                        if (rng.Range(3) == 0) run.Cheat(DevCheat.ClearDepth);   // a random player alone never leaves depth 1: push it down to meet every depth
                        LayRandom(run, rng);
                        int placed = run.Bench.Count;
                        broken = RunInvariants.CheckIgnite(run.Ignite(), placed);
                        break;
                }
                trace.Append(run.Phase).Append(' ').Append(run.Depth).Append(' ').Append(run.Potency).Append(' ').Append(string.Join(",", run.Hand)).Append('\n');
                if (broken == null) broken = RunInvariants.Check(run, db);
            }
            ended = Over(run);
            Deepest = System.Math.Max(Deepest, run.Depth);
            return trace.ToString();
        }

        /// <summary>
        /// Walks a run down to its end with choices that do not depend on the journal (each depth cleared at once, offers and event
        /// options picked by a seeded roll, hint options always taken) and returns what was drawn, one line a move: hands, offers,
        /// events, outcomes; the last line is how the run ended.
        /// </summary>
        static List<string> Descend(ContentDb db, int seed, Journal journal)
        {
            var run = new RunState(db, journal, seed, 1, RunOptions.Full(Unlocks.All(db)));
            var rng = new Rng(seed * 7 + 3);
            var lines = new List<string>();
            for (int move = 0; move < MoveGuard && !Over(run); move++)
            {
                var trace = new StringBuilder();
                trace.Append(run.Phase).Append(" d").Append(run.Depth).Append(" hand ").Append(string.Join(",", run.Hand));
                switch (run.Phase)
                {
                    case RunPhase.DepthCleared:
                    case RunPhase.GiftOffer:
                        trace.Append(" offer ").Append(string.Join(",", run.CatalystOffer.Select(c => c.id)));
                        TestContent.TakeAny(run, rng);
                        trace.Append(" held ").Append(string.Join(",", run.Catalysts.Select(c => c.id)));
                        break;
                    case RunPhase.SeedChoice: TestContent.SeedMove(run, rng); break;
                    case RunPhase.AspectOffer:
                        trace.Append(" aspects ").Append(string.Join(",", run.AspectOffer.Select(x => x.Data.id)));
                        run.ChooseAspect(run.AspectOffer[rng.Range(run.AspectOffer.Count)].Data.id);
                        break;
                    case RunPhase.EventOffer:
                        int pick = run.EventOptions.ToList().FindIndex(o => (o.cost ?? new EffectData[0]).Concat(o.outcomes.SelectMany(x => x.gain ?? new EffectData[0])).Any(e => e.op == Ops.Hint));
                        bool hint = pick >= 0;
                        if (!hint) pick = rng.Range(run.EventOptions.Count);
                        trace.Append(" event ").Append(run.CurrentEvent.id).Append(" -> ").Append(run.ChooseEventOption(pick).Text);
                        if (hint) trace.Append(HintTaken);
                        break;
                    case RunPhase.Playing:
                        run.Cheat(DevCheat.ClearDepth);       // the potency gained then differs by journal (discoveries), the depth is cleared all the same
                        LayRandom(run, rng);
                        run.Ignite();
                        break;
                }
                lines.Add(trace.ToString());
            }
            lines.Add("end " + run.Phase + " d" + run.Depth);
            return lines;
        }

        const string HintTaken = " [hint]";

        /// <summary>Puts a random number of hand cards on random open tiles, then makes sure two of them touch.</summary>
        static void LayRandom(RunState run, Rng rng)
        {
            var open = Enumerable.Range(0, Bench.TileCount).Where(t => !run.Rules.Blocked[t]).ToList();
            rng.Shuffle(open);
            int n = 2 + rng.Range(System.Math.Max(1, run.Hand.Count - 1));
            foreach (int t in open)
            {
                if (n == 0 || run.Hand.Count == 0) break;
                if (run.Place(rng.Range(run.Hand.Count), t)) n--;
            }
            if (run.CanIgnite) return;
            for (int t = 0; t < Bench.TileCount; t++) run.Unplace(t);
            for (int a = 0; a < Bench.TileCount; a++)
                foreach (int b in run.Rules.Around(a))
                    if (!run.Rules.Blocked[a] && !run.Rules.Blocked[b] && run.Place(0, a) && run.Place(0, b)) return;
        }
    }
}
