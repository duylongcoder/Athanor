using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>Release 2 checkpoints (handover D18): kept where a checkpoint depth begins, replayed to the very same place.</summary>
    public class CheckpointTests
    {
        /// <summary>Tiny content, twelve depths that each need 1 potency, four catalysts, a checkpoint at depth 3.</summary>
        static ContentDb Db()
        {
            var d = TestContent.Tiny();
            d.depthNames = Enumerable.Range(1, 12).Select(i => i.ToString()).ToArray();
            d.depthTargets = Enumerable.Repeat(1, 11).ToArray();
            d.catalysts = new[] { TestContent.Cat(Effects.ExtraHand), TestContent.Cat(Effects.ExtraTrial), TestContent.Cat(Effects.FirstTriple), TestContent.Cat(Effects.ChainPlus) };
            d.rules.checkpointDepths = new[] { 3 };
            return new ContentDb(d);
        }

        /// <summary>Clears the depth at once (dev cheat, then any Ignite) and takes the first catalyst on offer.</summary>
        static void ClearAndDescend(RunState r)
        {
            r.Cheat(DevCheat.ClearDepth); r.Place(0, 0); r.Place(0, 1); r.Ignite();
            Assert.AreEqual(RunPhase.DepthCleared, r.Phase);
            r.ChooseCatalyst(r.CatalystOffer.Count > 0 ? r.CatalystOffer[0].id : null);
        }

        [Test]
        public void JustReached_ComingDownToACheckpointDepth_IsTrueOnlyUntilTheNextMove()
        {
            // Arrange
            var db = Db();
            var r = new RunState(db, new Journal(), 4);
            // Act
            ClearAndDescend(r);
            bool atTwo = Checkpoint.JustReached(r, db);
            ClearAndDescend(r);
            bool atThree = Checkpoint.JustReached(r, db);
            r.Place(0, 0);
            bool afterAMove = Checkpoint.JustReached(r, db);
            // Assert
            Assert.AreEqual(3, r.Depth);
            Assert.IsFalse(atTwo, "depth 2 is no checkpoint");
            Assert.IsTrue(atThree, "came down to depth 3");
            Assert.IsFalse(afterAMove, "the start of depth 3 is past");
        }

        [Test]
        public void Replaces_ByDepth_TheDeepestStaysAndATieGoesToTheNewer()
        {
            // Arrange + Act + Assert
            Assert.IsTrue(Checkpoint.Replaces(10, 0), "nothing kept yet");
            Assert.IsTrue(Checkpoint.Replaces(30, 10));
            Assert.IsTrue(Checkpoint.Replaces(30, 30));
            Assert.IsFalse(Checkpoint.Replaces(10, 30));
        }

        [Test]
        public void Capture_AtACheckpointThenRestore_StartsAtThatDepthWithTheSameRun()
        {
            // Arrange
            var db = Db();
            var r = new RunState(db, new Journal(), 4);
            ClearAndDescend(r); ClearAndDescend(r);
            // Act
            var kept = Checkpoint.Capture(r);
            var again = RunSave.Restore(db, kept.run, new Journal(), out var why);
            // Assert
            Assert.IsNull(why);
            Assert.AreEqual(3, kept.depth);
            Assert.AreEqual(3, again.Depth);
            Assert.AreEqual(r.Phase, again.Phase);
            CollectionAssert.AreEqual(r.Catalysts.Select(c => c.id).ToArray(), again.Catalysts.Select(c => c.id).ToArray());
            CollectionAssert.AreEqual(r.Hand.ToArray(), again.Hand.ToArray());
            Assert.AreEqual(r.TrialsLeft, again.TrialsLeft);
        }
    }
}
