using System;
using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>
    /// Release 0.7.0 (owner 2026-12-04): a catalyst with depths above 0 lasts that many depths, the one it is taken in included; it holds a
    /// slot and frees it at the start of the depth after its last; a shrine does not upgrade it.
    /// </summary>
    public class TimedCatalystTests
    {
        static CatalystData Cat(string id, string effect, int depths = 0, float amount = 0, string rarity = null) =>
            new CatalystData { id = id, name = id, text = id, effect = effect, amount = amount, depths = depths, rarity = rarity };

        /// <summary>Tiny with these catalysts, eight depths of target 1, and (event) one event at these depths.</summary>
        static ContentData Content(CatalystData[] catalysts, EventData evt = null)
        {
            var d = TestContent.Tiny();
            d.ultimate = "";
            d.depthNames = Enumerable.Range(1, 8).Select(i => i.ToString()).ToArray();
            d.depthTargets = Enumerable.Repeat(1, 7).ToArray();
            d.catalysts = catalysts;
            if (evt != null) { d.events = new[] { evt }; d.noEventWeight = 0; }
            return d;
        }

        static EventOption Option(string label, string requires, params EffectData[] gain) => new EventOption
        {
            label = label, requires = requires, outcomes = new[] { new EventOutcome { weight = 1, text = label, gain = gain } },
        };

        static EventData Event(int minDepth, int maxDepth, params EventOption[] options) => new EventData
        {
            id = "e", name = "e", text = "e", type = "Shrine", minDepth = minDepth, maxDepth = maxDepth, weight = 1, options = options,
        };

        /// <summary>Clears the depth and takes this catalyst (or skips when null and allowed).</summary>
        static void Descend(RunState r, string take = null)
        {
            EventCadenceTests.Clear(r);
            Assert.AreEqual(RunPhase.DepthCleared, r.Phase);
            r.ChooseCatalyst(take);
        }

        [Test]
        public void TimedCatalyst_TakenAfterDepthOne_LastsItsDepthsThenIsRemoved()
        {
            // Arrange: +2 cards for two depths, the only catalyst there is
            var db = new ContentDb(Content(new[] { Cat("spill", Effects.ExtraHand, depths: 2, amount: 2) }));
            var r = new RunState(db, new Journal(), 1);
            int baseHand = r.HandSize;
            // Act + Assert: taken after depth 1, so depths 2 and 3 are its own
            Descend(r, "spill");
            Assert.AreEqual(2, r.CatalystDepthsLeft(r.Catalysts[0]), "depth 2");
            Assert.AreEqual(baseHand + 2, r.HandSize);
            Descend(r);
            Assert.AreEqual(1, r.CatalystDepthsLeft(r.Catalysts[0]), "depth 3");
            Descend(r);
            Assert.AreEqual(0, r.Catalysts.Count, "gone at the start of depth 4");
            Assert.AreEqual(baseHand, r.HandSize);
            Assert.IsNull(RunInvariants.Check(r, db));
        }

        [Test]
        public void CatalystDepthsLeft_WholeRunCatalyst_IsZero()
        {
            // Arrange
            var r = new RunState(new ContentDb(Content(new[] { Cat("hand", Effects.ExtraHand) })), new Journal(), 1);
            // Act
            Descend(r, "hand");
            // Assert
            Assert.AreEqual(0, r.CatalystDepthsLeft(r.Catalysts[0]));
        }

        [Test]
        public void TimedCatalyst_Expired_FreesItsSlotForATakeWithoutADrop()
        {
            // Arrange: one slot, a one-depth catalyst and a whole-run one
            var d = Content(new[] { Cat("vial", Effects.AllScale, depths: 1, amount: 3), Cat("hand", Effects.ExtraHand) });
            d.rules.catalystSlots = 1;
            var r = new RunState(new ContentDb(d), new Journal(), 1);
            Descend(r, "vial");
            Assert.IsTrue(r.CatalystSlotsFull, "depth 2: the vial holds the slot");
            Descend(r);                              // the swap skipped
            // Act: depth 3, the vial is gone
            Descend(r, "hand");
            // Assert
            Assert.AreEqual("hand", string.Join(",", r.Catalysts.Select(c => c.id)));
        }

        [Test]
        public void TimedGift_FromAnEvent_CountsTheEventDepth()
        {
            // Arrange: a gift at depth 1 only, of a one-depth catalyst
            var gift = Option("go", null, new EffectData { op = Ops.CatalystGift });
            var db = new ContentDb(Content(new[] { Cat("vial", Effects.AllScale, depths: 1, amount: 3) }, Event(1, 1, gift)));
            var r = new RunState(db, new Journal(), 1, 1, new RunOptions { Events = true });
            // Act
            r.ChooseEventOption(0);
            // Assert
            Assert.AreEqual(1, r.CatalystDepthsLeft(r.Catalysts[0]), "depth 1 is its one depth");
            Descend(r);
            Assert.AreEqual(0, r.Catalysts.Count, "gone at the start of depth 2");
        }

        [Test]
        public void CatalystUpgrade_TimedCatalystHeld_IsNotOffered()
        {
            // Arrange: a timed Common held, a whole-run Uncommon open; the shrine comes at depth 2
            var up = Option("offer", Ops.NeedCatalyst, new EffectData { op = Ops.CatalystUpgrade });
            var d = Content(new[] { Cat("vial", Effects.AllScale, depths: 3, amount: 3, rarity: Rarities.Common), Cat("hand", Effects.ExtraHand, rarity: Rarities.Uncommon) },
                Event(2, 2, up, Option("walk", null)));
            var r = new RunState(new ContentDb(d), new Journal(), 1, 1, new RunOptions { Events = true });
            // Act
            Descend(r, "vial");
            // Assert: nothing to trade up, so the shrine (walking on aside) has nothing to offer and is not met
            Assert.AreEqual(RunPhase.Playing, r.Phase);
            Assert.AreEqual("vial", r.Catalysts[0].id);
        }

        [Test]
        public void CatalystUpgrade_OnlyATimedOneAbove_IsNotOffered()
        {
            // Arrange: a whole-run Common held; the one Uncommon is timed
            var up = Option("offer", Ops.NeedCatalyst, new EffectData { op = Ops.CatalystUpgrade });
            var d = Content(new[] { Cat("hand", Effects.ExtraHand, rarity: Rarities.Common), Cat("vial", Effects.AllScale, depths: 3, amount: 3, rarity: Rarities.Uncommon) },
                Event(2, 2, up, Option("walk", null)));
            var r = new RunState(new ContentDb(d), new Journal(), 1, 1, new RunOptions { Events = true });
            // Act
            Descend(r, "hand");
            // Assert
            Assert.AreEqual(RunPhase.Playing, r.Phase, "the shrine is not met");
            Assert.AreEqual("hand", r.Catalysts[0].id);
        }

        [Test]
        public void AutoPlayer_TimedAndWholeRunCardOfOneEffect_TakesTheWholeRunOne()
        {
            // Arrange: the bot values a timed catalyst by the depths it has (owner 2026-12-04), so the balance reports stay meaningful
            var db = new ContentDb(Content(new[] { Cat("vial", Effects.AllScale, depths: 1, amount: 3), Cat("fire", Effects.AllScale, amount: 3) }));
            for (int seed = 1; seed <= 12; seed++)
            {
                var r = new RunState(db, new Journal(), seed);
                EventCadenceTests.Clear(r);
                // Act
                new AutoPlayer(db).Decide(r);
                // Assert
                Assert.AreEqual("fire", r.Catalysts[0].id, "seed " + seed);
            }
        }

        [Test]
        public void Depths_Negative_Throws()
        {
            // Arrange
            var d = Content(new[] { Cat("vial", Effects.AllScale, depths: -1, amount: 3) });
            // Act + Assert
            Assert.Throws<ArgumentException>(() => new ContentDb(d));
        }

        [Test]
        public void RunSave_PastATimedCatalystsEnd_ReplaysToTheSameRun()
        {
            // Arrange
            var db = new ContentDb(Content(new[] { Cat("spill", Effects.ExtraHand, depths: 2, amount: 2), Cat("hand", Effects.ExtraTrial) }));
            var r = new RunState(db, new Journal(), 3);
            Descend(r, "spill"); Descend(r, "hand"); Descend(r);
            // Act
            var back = RunSave.Restore(db, RunSave.Capture(r), new Journal(), out var why);
            // Assert: hard rule H7
            Assert.IsNotNull(back, why);
            Assert.AreEqual(4, back.Depth);
            Assert.AreEqual("hand", string.Join(",", back.Catalysts.Select(c => c.id)));
            Assert.AreEqual(r.HandSize, back.HandSize);
        }
    }
}
