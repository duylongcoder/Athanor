using System;
using System.Collections.Generic;
using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>Release 0.7.0 (owner 2026-12-04): an event comes once every rules.eventEvery depths, and then always one.</summary>
    public class EventCadenceTests
    {
        const int Depths = 20;

        static EventData Event(string id, string type = "Boon", int weight = 1) => new EventData
        {
            id = id, name = id, text = id, type = type, minDepth = 1, maxDepth = Depths, weight = weight,
            options = new[] { new EventOption { label = "go", outcomes = new[] { new EventOutcome { weight = 1, text = "go", gain = new EffectData[0] } } } },
        };

        /// <summary>Two starters, twenty depths of target 1, these events and this cadence.</summary>
        static ContentData Content(int eventEvery, int noEventWeight, params EventData[] events)
        {
            var d = TestContent.Tiny();
            d.ultimate = "";
            d.depthNames = Enumerable.Range(1, Depths).Select(i => i.ToString()).ToArray();
            d.depthTargets = Enumerable.Repeat(1, Depths - 1).ToArray();
            d.events = events; d.noEventWeight = noEventWeight;
            d.rules.eventEvery = eventEvery;
            return d;
        }

        /// <summary>Clears the depth at once: the dev cheat, then two touching open tiles.</summary>
        internal static void Clear(RunState r)
        {
            r.Cheat(DevCheat.ClearDepth);
            for (int a = 0; a < Bench.TileCount && !r.CanIgnite; a++)
                foreach (int b in r.Rules.Around(a))
                    if (!r.Rules.Blocked[a] && !r.Rules.Blocked[b] && r.Place(0, a) && r.Place(0, b)) break;
            r.Ignite();
        }

        /// <summary>Walks a run to its last depth (skipping every offer, taking option 0) and lists "depth:event" for each event met.</summary>
        static List<string> EventsMet(ContentDb db, int seed, RunOptions options)
        {
            var r = new RunState(db, new Journal(), seed, 1, options);
            var met = new List<string>();
            for (int guard = 0; guard < 2000 && r.Phase != RunPhase.Won && r.Phase != RunPhase.Lost; guard++)
            {
                switch (r.Phase)
                {
                    case RunPhase.EventOffer: met.Add(r.Depth + ":" + r.CurrentEvent.id); r.ChooseEventOption(0); break;
                    case RunPhase.SeedChoice: if (r.CanCarry) r.CarrySeed(); else r.PlantSeed(); break;
                    case RunPhase.AspectOffer: r.ChooseAspect(r.AspectOffer[0].Data.id); break;
                    case RunPhase.DepthCleared: case RunPhase.GiftOffer:
                        r.ChooseCatalyst(r.CatalystSlotsFull || r.CatalystOffer.Count == 0 ? null : r.CatalystOffer[0].id);
                        break;
                    case RunPhase.Playing:
                        if (r.Depth == db.FinalDepth) return met;
                        Clear(r);
                        break;
                }
            }
            return met;
        }

        [Test]
        public void EventEveryFive_HeavyNoEventWeight_EventAtEachFifthDepthOnly()
        {
            // Arrange: the no-event weight would leave almost every depth empty; the cadence ignores it
            var db = new ContentDb(Content(5, 100000, Event("e")));
            // Act
            var met = EventsMet(db, 1, new RunOptions { Events = true });
            // Assert
            CollectionAssert.AreEqual(new[] { "5:e", "10:e", "15:e", "20:e" }, met);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void EventEveryZeroOrOne_NoEventWeightZero_EventAtEveryDepthAsBefore(int every)
        {
            // Arrange
            var db = new ContentDb(Content(every, 0, Event("e")));
            // Act
            var met = EventsMet(db, 1, new RunOptions { Events = true });
            // Assert
            CollectionAssert.AreEqual(Enumerable.Range(1, Depths).Select(d => d + ":e").ToArray(), met);
        }

        [Test]
        public void EventEveryFive_LastLoreDrawnAgain_StillMeetsAnotherEvent()
        {
            // Arrange: the Lore event seen last time outweighs the other a thousand to one
            var db = new ContentDb(Content(5, 0, Event("seen", "Lore", 1000), Event("other", "Lore", 1)));
            // Act
            var met = EventsMet(db, 3, new RunOptions { Events = true, LastLore = "seen" });
            // Assert: depth 5 cannot repeat "seen", so it meets "other"; the next Lore may be "seen" again
            Assert.AreEqual("5:other", met[0]);
            Assert.AreEqual(4, met.Count, "one event at every fifth depth");
        }

        [Test]
        public void ForceEvent_EventEveryFive_StillMeetsItAtTheDepthAsked()
        {
            // Arrange: balance checks and golden shots force an event at depth 1
            var db = new ContentDb(Content(5, 0, Event("e")));
            // Act
            var r = new RunState(db, new Journal(), 1, 1, new RunOptions { Events = true, ForceEvent = "e", ForceEventAt = 1 });
            // Assert
            Assert.AreEqual(RunPhase.EventOffer, r.Phase);
        }

        [Test]
        public void EventEvery_Negative_Throws()
        {
            // Arrange
            var d = Content(-1, 0, Event("e"));
            // Act + Assert
            Assert.Throws<ArgumentException>(() => new ContentDb(d));
        }

        [Test]
        public void ShippedContent_SameSeedTwice_MeetsTheSameEventsAtFifthDepthsOnly()
        {
            // Arrange: hard rule H7 on the shipped content and its cadence
            var db = new ContentDb(TestContent.Load());
            var options = RunOptions.Full(Unlocks.All(db));
            for (int seed = 1; seed <= 5; seed++)
            {
                // Act
                var a = EventsMet(db, seed, options);
                var b = EventsMet(db, seed, RunOptions.Full(Unlocks.All(db)));
                // Assert
                CollectionAssert.AreEqual(a, b, "seed " + seed);
                Assert.IsTrue(a.All(x => int.Parse(x.Split(':')[0]) % db.Rules.eventEvery == 0), "seed " + seed + ": " + string.Join(" ", a));
                Assert.AreEqual(db.FinalDepth / db.Rules.eventEvery, a.Count, "seed " + seed + ": one event at every fifth depth");
            }
        }
    }
}
