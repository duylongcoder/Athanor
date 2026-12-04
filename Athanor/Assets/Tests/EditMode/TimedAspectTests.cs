using System;
using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>
    /// Release 0.7.0 (owner 2026-12-04): the event op TempAspect places an aspect (arg) for amount depths, the event's depth included. It is
    /// placed like any aspect (a free tile, Cold never on the centre), is never a copy of one held, gives nothing with no tile free, and
    /// is removed at the start of the depth after its last.
    /// </summary>
    public class TimedAspectTests
    {
        static AspectData Aspect(string id, string effect, string scope = "Tile") =>
            new AspectData { id = id, name = id, text = id, effect = effect, scope = scope, group = "Cheap" };

        static EffectData Temp(string id, int depths) => new EffectData { op = Ops.TempAspect, arg = id, amount = depths };

        /// <summary>Tiny with these aspects, eight depths of target 1, and one event at these depths whose one option gains these.</summary>
        static ContentData Content(AspectData[] aspects, int minDepth, int maxDepth, params EffectData[] gain)
        {
            var d = TestContent.Tiny();
            d.ultimate = "";
            d.depthNames = Enumerable.Range(1, 8).Select(i => i.ToString()).ToArray();
            d.depthTargets = Enumerable.Repeat(1, 7).ToArray();
            d.aspects = aspects;
            d.events = new[] { new EventData { id = "e", name = "e", text = "e", type = "Boon", minDepth = minDepth, maxDepth = maxDepth, weight = 1,
                options = new[] { new EventOption { label = "go", outcomes = new[] { new EventOutcome { weight = 1, text = "go", gain = gain } } } } } };
            d.noEventWeight = 0;
            return d;
        }

        static readonly AspectData Kiln = Aspect("kiln", AspectEffects.Kiln), Cold = Aspect("cold", AspectEffects.Cold);

        static RunState Start(ContentDb db, int seed = 1) => new RunState(db, new Journal(), seed, 1, new RunOptions { Events = true });

        /// <summary>Takes the event when one is open, clears the depth and descends (no catalysts, so nothing to take).</summary>
        static void Descend(RunState r)
        {
            if (r.Phase == RunPhase.EventOffer) r.ChooseEventOption(0);
            EventCadenceTests.Clear(r);
            r.ChooseCatalyst(null);
        }

        [Test]
        public void TempAspect_FromAnEventAtDepthTwo_LastsTwoDepthsCountingThatOne()
        {
            // Arrange
            var db = new ContentDb(Content(new[] { Kiln }, 2, 2, Temp("kiln", 2)));
            var r = Start(db);
            Descend(r);
            // Act
            r.ChooseEventOption(0);
            // Assert
            Assert.AreEqual(1, r.Aspects.Count);
            int tile = r.Aspects[0].Tiles[0];
            Assert.IsTrue(r.Rules.Kiln[tile], "depth 2: the kiln works");
            Assert.AreEqual(2, r.AspectDepthsLeft(r.Aspects[0]));
            Descend(r);
            Assert.AreEqual(1, r.AspectDepthsLeft(r.Aspects[0]), "depth 3");
            Descend(r);
            Assert.AreEqual(0, r.Aspects.Count, "gone at the start of depth 4");
            Assert.IsFalse(r.Rules.Kiln.Any(k => k));
            Assert.IsNull(RunInvariants.Check(r, db));
        }

        [Test]
        public void TempAspect_SameAspectAlreadyHeld_PlacesNoCopy()
        {
            // Arrange: the same gift at depths 1 and 2, lasting two depths
            var db = new ContentDb(Content(new[] { Kiln }, 1, 2, Temp("kiln", 2)));
            var r = Start(db);
            Descend(r);
            // Act
            r.ChooseEventOption(0);
            // Assert
            Assert.AreEqual(1, r.Aspects.Count);
            Assert.AreEqual(1, r.AspectDepthsLeft(r.Aspects[0]), "the first one, not renewed");
        }

        [Test]
        public void TempAspect_Cold_NeverShutsTheCentre()
        {
            // Arrange
            var db = new ContentDb(Content(new[] { Cold }, 1, 1, Temp("cold", 1)));
            int placed = 0;
            for (int seed = 1; seed <= 60; seed++)
            {
                var r = Start(db, seed);
                // Act
                r.ChooseEventOption(0);
                // Assert: hard rule H4
                Assert.IsFalse(r.Rules.Blocked[Bench.Centre], "seed " + seed);
                placed += r.Aspects.Count;
            }
            Assert.AreEqual(60, placed, "every seed placed the cold tile");
        }

        [Test]
        public void TempAspect_Cold_AddsTheTrialATakenColdTileAdds()
        {
            // Arrange
            var r = Start(new ContentDb(Content(new[] { Cold }, 1, 1, Temp("cold", 1))));
            int before = r.TrialsLeft;
            // Act
            r.ChooseEventOption(0);
            // Assert
            Assert.AreEqual(before + 1, r.TrialsLeft);
        }

        [Test]
        public void TempAspect_TenTileAspectsAtOnce_PlacesNineOnDistinctTilesAndNoTenth()
        {
            // Arrange: ten doubled tiles in one outcome, nine tiles
            var many = Enumerable.Range(0, 10).Select(i => Aspect("d" + i, AspectEffects.Doubled)).ToArray();
            var r = Start(new ContentDb(Content(many, 1, 1, many.Select(a => Temp(a.id, 1)).ToArray())));
            // Act
            r.ChooseEventOption(0);
            // Assert
            Assert.AreEqual(Bench.TileCount, r.Aspects.Count);
            Assert.AreEqual(Bench.TileCount, r.Aspects.Select(a => a.Tiles[0]).Distinct().Count());
        }

        [Test]
        public void RunSave_ARunWithATimedAspect_ReplaysToTheSameAspects()
        {
            // Arrange
            var db = new ContentDb(Content(new[] { Kiln, Cold }, 1, 8, Temp("kiln", 2), Temp("cold", 1)));
            var r = Start(db, 5);
            Descend(r); Descend(r);
            r.ChooseEventOption(0);
            // Act
            var back = RunSave.Restore(db, RunSave.Capture(r), new Journal(), out var why);
            // Assert: hard rule H7
            Assert.IsNotNull(back, why);
            string Of(RunState x) => string.Join(";", x.Aspects.Select(a => a.Data.id + "@" + string.Join(",", a.Tiles) + "/" + x.AspectDepthsLeft(a)));
            Assert.AreEqual(Of(r), Of(back));
            Assert.AreEqual(r.TrialsLeft, back.TrialsLeft);
        }

        [Test]
        public void TempAspect_UnknownAspect_Throws()
        {
            // Arrange
            var d = Content(new[] { Kiln }, 1, 1, Temp("nope", 1));
            // Act + Assert
            Assert.Throws<ArgumentException>(() => new ContentDb(d));
        }

        [Test]
        public void TempAspect_NoDepths_Throws()
        {
            // Arrange
            var d = Content(new[] { Kiln }, 1, 1, Temp("kiln", 0));
            // Act + Assert
            Assert.Throws<ArgumentException>(() => new ContentDb(d));
        }
    }
}
