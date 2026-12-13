using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>
    /// A run can be put down at any moment and picked up again: the save is the seed, the options, the journal as the run found it
    /// and every move made; picking it up replays the moves. The replayed run must be the same run, move for move.
    /// </summary>
    public class RunSaveTests
    {
        static ContentDb Db() => new ContentDb(TestContent.Load());

        /// <summary>What a player sees of a run, as one line: equal lines mean the same run as far as play goes.</summary>
        static string Look(RunState r) =>
            r.Phase + " d" + r.Depth + " p" + r.Potency + " t" + r.TrialsLeft + " r" + r.RedrawsLeft + " hand[" + string.Join(",", r.Hand) + "]"
            + " bench[" + string.Join(",", r.Bench.Tiles.Select(t => t ?? "-")) + "] cat[" + string.Join(",", r.Catalysts.Select(c => c.id)) + "]"
            + " asp[" + string.Join(",", r.Aspects.Select(a => a.Data.id + "@" + string.Join("/", a.Tiles))) + "] ev " + (r.CurrentEvent?.id ?? "-")
            + " offer[" + string.Join(",", r.CatalystOffer.Select(c => c.id)) + string.Join(",", r.AspectOffer.Select(a => a.Data.id)) + "] satchel " + r.SatchelSize
            + " seed " + (r.SeedHeld ?? "-") + r.SeedDepth + " planted " + r.PlantDepth + " rolls " + r.CrackRolls + (r.HasSealed ? " sealed" : "");

        [Test]
        public void Restore_AtEveryMoveOfARandomRun_IsTheSameRun()
        {
            var db = Db();
            for (int seed = 1; seed <= 12; seed++)
            {
                // Arrange: a run played at random, and a fresh journal for it that the moves fill as they go
                var journal = new Journal();
                var run = new RunState(db, journal, seed, 1, RunOptions.Full(Unlocks.All(db)));
                var rng = new Rng(seed);
                for (int move = 0; move < 400 && run.Phase != RunPhase.Won && run.Phase != RunPhase.Lost; move++)
                {
                    RandomMove(run, rng);
                    // Act: put it down and pick it up
                    var save = RunSave.Capture(run);
                    var back = RunSave.Restore(db, save, Journal.FromData(journal.ToData()), out var why);
                    // Assert
                    Assert.IsNotNull(back, "seed " + seed + " move " + move + ": " + why);
                    Assert.AreEqual(Look(run), Look(back), "seed " + seed + " move " + move);
                }
            }
        }

        [Test]
        public void Restore_ThenPlayOn_GoesExactlyAsTheRunWouldHave()
        {
            // Arrange
            var db = Db();
            var a = new RunState(db, new Journal(), 5, 1, RunOptions.Full(Unlocks.All(db)));
            var rngA = new Rng(99);
            for (int i = 0; i < 25; i++) RandomMove(a, rngA);
            var b = RunSave.Restore(db, RunSave.Capture(a), new Journal(), out _);
            rngA = new Rng(1234); var rngB = new Rng(1234);       // from here both are played with the same choices
            // Act
            for (int i = 0; i < 40 && a.Phase != RunPhase.Won && a.Phase != RunPhase.Lost; i++) { RandomMove(a, rngA); RandomMove(b, rngB); }
            // Assert
            Assert.AreEqual(Look(a), Look(b));
        }

        [Test]
        public void Restore_TheRestoredRun_LearnsIntoTheJournalItIsGiven()
        {
            // Arrange
            var db = Db();
            var run = new RunState(db, new Journal(), 3, 1, RunOptions.Full(Unlocks.All(db)));
            var live = new Journal();
            var back = RunSave.Restore(db, RunSave.Capture(run), live, out _);
            var bot = new AutoPlayer(db);
            // Act: play until something is learnt
            for (int i = 0; i < 200 && live.KnownPairs.Count == 0 && back.Phase != RunPhase.Won && back.Phase != RunPhase.Lost; i++) bot.Step(back);
            // Assert
            Assert.That(live.KnownPairs.Count, Is.GreaterThan(0), "discoveries of the restored run go to the live journal");
        }

        [Test]
        public void Capture_ThroughJson_RestoresTheSameRun()
        {
            // Arrange
            var db = Db();
            var journal = new Journal();
            var options = RunOptions.Full(Unlocks.Fresh(db)); options.LastLore = "quiet_room";
            var run = new RunState(db, journal, 8, 1, options);
            var rng = new Rng(8);
            for (int i = 0; i < 30; i++) RandomMove(run, rng);
            // Act
            var json = JsonUtility.ToJson(RunSave.Capture(run));
            var back = RunSave.Restore(db, JsonUtility.FromJson<RunSaveData>(json), Journal.FromData(journal.ToData()), out var why);
            // Assert
            Assert.IsNotNull(back, why);
            Assert.AreEqual(Look(run), Look(back));
            Assert.AreEqual("quiet_room", back.Options.LastLore);
        }

        [Test]
        public void Restore_AMoveTheContentNoLongerAllows_ReturnsNullWithAReason()
        {
            // Arrange
            var db = Db();
            var run = new RunState(db, new Journal(), 2, 1, RunOptions.Full(Unlocks.All(db)));
            var save = RunSave.Capture(run);
            save.actions = save.actions.Concat(new[] { new RunAction { kind = RunActionKind.Place, a = 99, b = 0 } }).ToArray();
            // Act
            var back = RunSave.Restore(db, save, new Journal(), out var why);
            // Assert
            Assert.IsNull(back);
            StringAssert.Contains("Place", why);
        }

        [Test]
        public void Restore_ASaveOfAnotherVersion_ReturnsNull()
        {
            // Arrange
            var db = Db();
            var save = RunSave.Capture(new RunState(db, new Journal(), 2, 1, RunOptions.Full(Unlocks.All(db))));
            save.version = RunSave.Version + 1;
            // Act
            var back = RunSave.Restore(db, save, new Journal(), out var why);
            // Assert
            Assert.IsNull(back);
            StringAssert.Contains("version", why);
        }

        /// <summary>One random move of any kind the player can make (the same shapes as RunInvariantsTests' random player, plus taking a tile back).</summary>
        static void RandomMove(RunState run, Rng rng)
        {
            switch (run.Phase)
            {
                case RunPhase.DepthCleared: case RunPhase.GiftOffer: TestContent.TakeAny(run, rng); return;
                case RunPhase.SeedChoice: TestContent.SeedMove(run, rng); return;
                case RunPhase.AspectOffer: run.ChooseAspect(run.AspectOffer[rng.Range(run.AspectOffer.Count)].Data.id); return;
                case RunPhase.EventOffer: run.ChooseEventOption(rng.Range(run.EventOptions.Count)); return;
                case RunPhase.Playing:
                    int roll = rng.Range(10);
                    if (roll == 0 && run.Redraw()) return;
                    if (roll == 9 && run.Cheat(DevCheat.ClearDepth)) return;        // reach the later depths, their offers and events
                    if (roll == 1 && run.Bench.Count > 0) { for (int t = 0; t < Bench.TileCount; t++) if (run.Unplace(t)) return; }
                    if (roll < 6 && run.Hand.Count > 0) { run.Place(rng.Range(run.Hand.Count), rng.Range(Bench.TileCount)); return; }
                    if (run.CanIgnite) { run.Ignite(); return; }
                    for (int a = 0; a < Bench.TileCount; a++)
                        foreach (int b in run.Rules.Around(a))
                            if (run.Place(0, a) && run.Place(0, b)) return;
                    return;
            }
        }
    }
}
