using System;
using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>
    /// Release 0.7.0 (owner 2026-12-04): with every catalyst slot held a cleared depth still offers catalysts; the player takes one and
    /// names a held one to drop, or skips. An event's gift with every slot held is offered as the same swap. Hard rule H9 holds throughout.
    /// </summary>
    public class CatalystSwapTests
    {
        /// <summary>Tiny with five catalysts, two slots, targets of 1, and (gift) a gift event at every depth.</summary>
        static ContentData Content(bool gift = false)
        {
            var d = TestContent.Tiny();
            d.ultimate = "";
            d.depthNames = Enumerable.Range(1, 8).Select(i => i.ToString()).ToArray();
            d.depthTargets = Enumerable.Repeat(1, 7).ToArray();
            d.catalysts = new[]
            {
                TestContent.Cat(Effects.ExtraHand), TestContent.Cat(Effects.ExtraTrial), TestContent.Cat(Effects.FirstTriple),
                TestContent.Cat(Effects.ChainPlus), TestContent.Cat(Effects.PairBonus),
            };
            d.rules.catalystSlots = 2;
            if (gift)
            {
                var gain = new[] { new EffectData { op = Ops.CatalystGift } };
                d.events = new[] { new EventData { id = "shrine", name = "shrine", text = "shrine", type = "Shrine", minDepth = 1, maxDepth = 8, weight = 1,
                    options = new[] { new EventOption { label = "go", outcomes = new[] { new EventOutcome { weight = 1, text = "go", gain = gain } } } } } };
                d.noEventWeight = 0;
            }
            return d;
        }

        static RunOptions Options(bool gift) => gift ? new RunOptions { Events = true } : null;

        /// <summary>A run at a cleared depth with every slot held (the first card taken at each earlier depth).</summary>
        static RunState Full(int seed = 1)
        {
            var r = new RunState(new ContentDb(Content()), new Journal(), seed);
            for (int k = 0; k < 2; k++) { EventCadenceTests.Clear(r); r.ChooseCatalyst(r.CatalystOffer[0].id); }
            EventCadenceTests.Clear(r);
            Assert.AreEqual(RunPhase.DepthCleared, r.Phase);
            Assert.IsTrue(r.CatalystSlotsFull);
            return r;
        }

        /// <summary>A gift run at the start of depth 2, its event open, both slots held (the gift of depth 1 and the card taken after it).</summary>
        static RunState TwoGifts(ContentDb db, int seed)
        {
            var r = new RunState(db, new Journal(), seed, 1, Options(true));
            r.ChooseEventOption(0); EventCadenceTests.Clear(r); r.ChooseCatalyst(r.CatalystOffer[0].id);
            Assert.AreEqual(2, r.Catalysts.Count, "a gift and a card, both slots held");
            Assert.AreEqual(RunPhase.EventOffer, r.Phase);
            return r;
        }

        static string Ids(RunState r) => string.Join(",", r.Catalysts.Select(c => c.id));

        [Test]
        public void ClearedDepth_EverySlotHeld_StillOffersCatalystsNotHeld()
        {
            // Arrange + Act
            var r = Full();
            // Assert
            Assert.AreEqual(3, r.CatalystOffer.Count);
            Assert.IsTrue(r.CatalystOffer.All(c => r.Catalysts.All(h => h.id != c.id)), "a held catalyst is never offered");
        }

        [Test]
        public void ChooseCatalyst_SwapNamingAHeldOne_PutsTheNewOneInThatSlot()
        {
            // Arrange
            var r = Full();
            string keep = r.Catalysts[0].id, drop = r.Catalysts[1].id, take = r.CatalystOffer[0].id;
            // Act
            r.ChooseCatalyst(take, drop);
            // Assert
            Assert.AreEqual(keep + "," + take, Ids(r));
            Assert.AreEqual(4, r.Depth);
            Assert.AreEqual(RunInvariants.Check(r, new ContentDb(Content())), null);
        }

        [Test]
        public void ChooseCatalyst_SkipWithEverySlotHeld_KeepsTheCatalystsAndDescends()
        {
            // Arrange
            var r = Full();
            string before = Ids(r);
            // Act
            r.ChooseCatalyst(null);
            // Assert
            Assert.AreEqual(before, Ids(r));
            Assert.AreEqual(4, r.Depth);
        }

        [Test]
        public void ChooseCatalyst_EverySlotHeldAndNoDrop_Throws()
        {
            // Arrange
            var r = Full();
            // Act + Assert: hard rule H9, a seventh catalyst never joins
            Assert.Throws<ArgumentException>(() => r.ChooseCatalyst(r.CatalystOffer[0].id));
            Assert.AreEqual(2, r.Catalysts.Count);
        }

        [Test]
        public void ChooseCatalyst_DropNotHeld_Throws()
        {
            // Arrange
            var r = Full();
            // Act + Assert
            Assert.Throws<ArgumentException>(() => r.ChooseCatalyst(r.CatalystOffer[0].id, r.CatalystOffer[1].id));
        }

        [Test]
        public void ChooseCatalyst_DropWithASlotFree_Throws()
        {
            // Arrange
            var r = new RunState(new ContentDb(Content()), new Journal(), 1);
            EventCadenceTests.Clear(r); r.ChooseCatalyst(r.CatalystOffer[0].id);
            EventCadenceTests.Clear(r);
            // Act + Assert: only a full set swaps
            Assert.Throws<ArgumentException>(() => r.ChooseCatalyst(r.CatalystOffer[0].id, r.Catalysts[0].id));
        }

        [Test]
        public void RunSave_ARunWithASwap_ReplaysToTheSameCatalysts()
        {
            // Arrange
            var r = Full(4);
            r.ChooseCatalyst(r.CatalystOffer[2].id, r.Catalysts[0].id);
            EventCadenceTests.Clear(r);
            r.ChooseCatalyst(r.CatalystOffer[1].id, r.Catalysts[1].id);
            // Act
            var back = RunSave.Restore(new ContentDb(Content()), RunSave.Capture(r), new Journal(), out var why);
            // Assert: hard rule H7
            Assert.IsNotNull(back, why);
            Assert.AreEqual(Ids(r), Ids(back));
            Assert.AreEqual(r.Depth, back.Depth);
        }

        [Test]
        public void CatalystGift_EverySlotHeld_OffersTheGiftAsASwap()
        {
            // Arrange: a gift at every depth; depth 1 fills both slots
            var db = new ContentDb(Content(gift: true));
            var r = TwoGifts(db, 1);
            // Act: the second gift
            r.ChooseEventOption(0);
            // Assert
            Assert.AreEqual(RunPhase.GiftOffer, r.Phase);
            Assert.AreEqual(1, r.CatalystOffer.Count);
            Assert.IsTrue(r.CatalystSlotsFull);
        }

        [Test]
        public void ChooseCatalyst_GiftSwapped_ReplacesTheDroppedOneAndOpensTheBench()
        {
            // Arrange
            var db = new ContentDb(Content(gift: true));
            var r = TwoGifts(db, 1);
            r.ChooseEventOption(0);
            string gift = r.CatalystOffer[0].id, keep = r.Catalysts[1].id;
            // Act
            r.ChooseCatalyst(gift, r.Catalysts[0].id);
            // Assert: the same depth goes on
            Assert.AreEqual(RunPhase.Playing, r.Phase);
            Assert.AreEqual(2, r.Depth);
            Assert.AreEqual(gift + "," + keep, Ids(r));
            Assert.IsNull(RunInvariants.Check(r, db));
        }

        [Test]
        public void ChooseCatalyst_GiftDeclined_KeepsTheCatalystsAndOpensTheBench()
        {
            // Arrange
            var db = new ContentDb(Content(gift: true));
            var r = TwoGifts(db, 1);
            r.ChooseEventOption(0);
            string before = Ids(r);
            // Act
            r.ChooseCatalyst(null);
            // Assert
            Assert.AreEqual(RunPhase.Playing, r.Phase);
            Assert.AreEqual(before, Ids(r));
        }

        [Test]
        public void RunSave_AGiftSwap_ReplaysToTheSameCatalysts()
        {
            // Arrange
            var db = new ContentDb(Content(gift: true));
            var r = TwoGifts(db, 2);
            r.ChooseEventOption(0);
            r.ChooseCatalyst(r.CatalystOffer[0].id, r.Catalysts[1].id);
            // Act
            var back = RunSave.Restore(db, RunSave.Capture(r), new Journal(), out var why);
            // Assert
            Assert.IsNotNull(back, why);
            Assert.AreEqual(Ids(r), Ids(back));
            Assert.AreEqual(r.Phase, back.Phase);
        }
    }
}
