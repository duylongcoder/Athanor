using System;
using System.Collections.Generic;
using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    public class RunStateTests
    {
        static ContentData Custom(int[] targets, string ultimate = "y")
        {
            var d = TestContent.Tiny();
            d.depthTargets = targets; d.ultimate = ultimate;
            if (targets.Length != d.depthNames.Length - 1)
                d.depthNames = Enumerable.Range(1, targets.Length + 1).Select(i => i.ToString()).ToArray();
            d.catalysts = new[] { TestContent.Cat(Effects.ExtraHand), TestContent.Cat(Effects.ExtraTrial), TestContent.Cat(Effects.FirstTriple), TestContent.Cat(Effects.ChainPlus) };
            return d;
        }

        /// <summary>A run whose opening hand holds every wanted id (searches seeds).</summary>
        static RunState RunWith(ContentData d, int startDepth, params string[] want)
        {
            for (int seed = 1; seed < 500; seed++)
            {
                var r = new RunState(new ContentDb(d), new Journal(), seed, startDepth);
                var hand = r.Hand.ToList();
                if (want.All(w => hand.Remove(w))) return r;
            }
            throw new Exception("no seed gives that hand");
        }
        static bool PlaceId(RunState r, string id, int tile) => r.Place(r.Hand.ToList().IndexOf(id), tile);
        static int Starters(RunState r) => r.Hand.Count(h => h == "a" || h == "b" || h == "c" || h == "d");
        static readonly int[] Far = { 999999, 999999, 999999, 999999, 999999, 999999, 999999, 999999, 999999 };

        [Test] public void ChooseCatalyst_AllSlotsHeld_LaterDepthsStillOfferAndSkipKeepsTheSet()
        {
            // Arrange: hard rule H9, a run holds at most catalystSlots catalysts (the HUD has that many sockets)
            var d = Custom(new[] { 1, 1, 1, 1, 1, 1, 1, 1, 1 });
            d.rules.catalystSlots = 2;
            var r = new RunState(new ContentDb(d), new Journal(), 1);
            var offered = new List<int>();
            // Act: clear four depths, taking the first card while a slot is free, then skipping the swap
            for (int k = 0; k < 4; k++)
            {
                r.Cheat(DevCheat.ClearDepth); r.Place(0, 0); r.Place(0, 1); r.Ignite();
                Assert.AreEqual(RunPhase.DepthCleared, r.Phase, "clear " + k);
                offered.Add(r.CatalystOffer.Count);
                r.ChooseCatalyst(r.CatalystSlotsFull ? null : r.CatalystOffer[0].id);
            }
            // Assert: four catalysts, two held, so the swaps offer the other two
            CollectionAssert.AreEqual(new[] { 3, 3, 2, 2 }, offered);
            Assert.AreEqual(2, r.Catalysts.Count);
            Assert.AreEqual(5, r.Depth);
        }

        [Test] public void NewRun_Has5Cards_4Trials_2Redraws_Target300()
        {
            var r = new RunState(new ContentDb(TestContent.Load()), new Journal(), 1);
            Assert.AreEqual(5, r.Hand.Count); Assert.AreEqual(4, r.TrialsLeft); Assert.AreEqual(2, r.RedrawsLeft);
            Assert.AreEqual(300, r.Target); Assert.AreEqual(1, r.Depth); Assert.AreEqual(RunPhase.Playing, r.Phase);
            Assert.AreEqual(0, r.Potency);
        }

        [Test] public void Cheat_ClearDepth_PutsPotencyAtTarget_AndTheNextIgniteIsTheNormalPath()
        {
            var r = new RunState(new ContentDb(TestContent.Load()), new Journal(), 1);
            Assert.IsTrue(r.Cheat(DevCheat.ClearDepth));
            Assert.AreEqual(r.Target, r.Potency);
            Assert.AreEqual(RunPhase.Playing, r.Phase);
        }

        [Test] public void Cheat_AddTrialsAndRedraws_AddThree()
        {
            var r = new RunState(new ContentDb(TestContent.Load()), new Journal(), 1);
            int t = r.TrialsLeft, d = r.RedrawsLeft;
            Assert.IsTrue(r.Cheat(DevCheat.AddTrials)); Assert.IsTrue(r.Cheat(DevCheat.AddRedraws));
            Assert.AreEqual(t + 3, r.TrialsLeft); Assert.AreEqual(d + 3, r.RedrawsLeft);
        }

        [Test] public void Place_Then_Unplace_ReturnsCard()
        {
            var r = RunWith(Custom(new[] { 300, 900, 2500, 7000, 15000, 30000, 60000, 120000, 250000 }), 1, "a");
            Assert.IsTrue(PlaceId(r, "a", 4));
            Assert.AreEqual(4, r.Hand.Count); Assert.AreEqual("a", r.Bench.Tiles[4]);
            Assert.IsTrue(r.Unplace(4));
            Assert.AreEqual(5, r.Hand.Count); Assert.IsNull(r.Bench.Tiles[4]);
            Assert.IsFalse(r.Unplace(4));
        }

        [Test] public void Place_OnOccupiedTile_False()
        {
            var r = RunWith(Custom(new[] { 300, 900, 2500, 7000, 15000, 30000, 60000, 120000, 250000 }), 1, "a", "b");
            Assert.IsTrue(PlaceId(r, "a", 0));
            Assert.IsFalse(PlaceId(r, "b", 0));
            Assert.IsFalse(r.Place(99, 1)); Assert.IsFalse(r.Place(0, 9));
        }

        [Test] public void CanIgnite_False_WithoutAdjacentPair()
        {
            var r = RunWith(Custom(new[] { 300, 900, 2500, 7000, 15000, 30000, 60000, 120000, 250000 }), 1, "a", "b");
            Assert.IsFalse(r.CanIgnite);
            PlaceId(r, "a", 0); PlaceId(r, "b", 8);
            Assert.IsFalse(r.CanIgnite);
            Assert.Throws<InvalidOperationException>(() => r.Ignite());
            Assert.AreEqual(4, r.TrialsLeft);
        }

        [Test] public void Ignite_SpendsTrial_ClearsBench_RefillsHand_KeepsUnplayedCards()
        {
            var r = RunWith(Custom(new[] { 300, 900, 2500, 7000, 15000, 30000, 60000, 120000, 250000 }), 1, "a", "b");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1);
            var kept = r.Hand.ToList();
            var o = r.Ignite();
            Assert.AreEqual(40, o.Gained); Assert.AreEqual(40, r.Potency);
            Assert.AreEqual(3, r.TrialsLeft); Assert.AreEqual(0, r.Bench.Count);
            Assert.AreEqual(5, Starters(r));
            CollectionAssert.IsSubsetOf(kept, r.Hand.ToList());
            Assert.AreEqual(RunPhase.Playing, o.PhaseAfter);
            Assert.AreEqual(1, r.DiscoveriesThisRun);
        }

        [Test] public void ReachingTarget_GivesDepthCleared_WithThreeDistinctOffers()
        {
            var r = RunWith(Custom(new[] { 30, 900, 2500, 7000, 15000, 30000, 60000, 120000, 250000 }), 1, "a", "b");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1);
            Assert.AreEqual(RunPhase.DepthCleared, r.Ignite().PhaseAfter);
            Assert.AreEqual(3, r.CatalystOffer.Select(c => c.id).Distinct().Count());
            Assert.IsFalse(r.CanIgnite);
        }

        [Test] public void ChooseCatalyst_AdvancesDepth_ResetsPotencyAndTrials()
        {
            var r = RunWith(Custom(new[] { 30, 900, 2500, 7000, 15000, 30000, 60000, 120000, 250000 }), 1, "a", "b");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1); r.Ignite();
            r.Redraw();
            var pick = r.CatalystOffer[0];
            r.ChooseCatalyst(pick.id);
            Assert.AreEqual(2, r.Depth); Assert.AreEqual(0, r.Potency); Assert.AreEqual(900, r.Target);
            Assert.AreEqual(RunPhase.Playing, r.Phase);
            Assert.AreEqual(pick.effect == Effects.ExtraTrial ? 8 : 7, r.TrialsLeft); // 4 new + 3 unspent (+1 Hourglass)
            Assert.AreEqual(2, r.RedrawsLeft);
            Assert.AreEqual(pick.id, r.Catalysts.Single().id);
            Assert.AreEqual(r.HandSize, Starters(r));
            Assert.Throws<InvalidOperationException>(() => r.ChooseCatalyst(pick.id));
        }

        [Test] public void OutOfTrials_BelowTarget_IsLost()
        {
            var r = new RunState(new ContentDb(Custom(new[] { 999999, 1, 1, 1, 1, 1, 1, 1, 1 })), new Journal(), 3);
            for (int i = 0; i < 4; i++)
            {
                Assert.AreEqual(RunPhase.Playing, r.Phase);
                r.Place(0, 0); r.Place(0, 1);
                r.Ignite();
            }
            Assert.AreEqual(RunPhase.Lost, r.Phase); Assert.AreEqual(0, r.TrialsLeft);
            Assert.IsFalse(r.Place(0, 0)); Assert.IsFalse(r.Redraw());
        }

        [Test] public void Depth5_HasSixTrials_NoTarget_AndMakingUltimate_IsWon()
        {
            var r = RunWith(Custom(new[] { 1, 1, 1, 1 }, "x"), 5, "a", "b");
            Assert.AreEqual(6, r.TrialsLeft); Assert.AreEqual(0, r.Target);
            PlaceId(r, "a", 0); PlaceId(r, "b", 1);
            Assert.AreEqual(RunPhase.Won, r.Ignite().PhaseAfter);
        }

        [Test] public void Depth5_PotencyAlone_DoesNotClear()
        {
            var r = RunWith(Custom(new[] { 1, 1, 1, 1 }), 5, "a", "b");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1);
            Assert.AreEqual(RunPhase.Playing, r.Ignite().PhaseAfter);
        }

        [Test] public void Redraw_ReplacesHand_AndDecrements_FalseAtZero()
        {
            var r = new RunState(new ContentDb(TestContent.Load()), new Journal(), 5);
            Assert.IsTrue(r.Redraw()); Assert.AreEqual(5, r.Hand.Count); Assert.AreEqual(1, r.RedrawsLeft);
            Assert.IsTrue(r.Redraw()); Assert.IsFalse(r.Redraw()); Assert.AreEqual(0, r.RedrawsLeft);
        }

        [Test] public void ExtraHand_WhenChosenAsCatalyst_Gives6Cards()
        {
            var d = Custom(new[] { 30, 900, 2500, 7000, 15000, 30000, 60000, 120000, 250000 }); d.catalysts = new[] { TestContent.Cat(Effects.ExtraHand) };
            var r = RunWith(d, 1, "a", "b");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1); r.Ignite();
            Assert.AreEqual(1, r.CatalystOffer.Count);
            r.ChooseCatalyst(Effects.ExtraHand);
            Assert.AreEqual(6, r.HandSize); Assert.AreEqual(6, Starters(r));
        }

        [Test] public void SmallSatchel_WithFewerCardsThanTheHand_DrawsWhatExists()
        {
            var d = Custom(new[] { 999999, 1, 1, 1, 1, 1, 1, 1, 1 });
            d.materials = new[] { TestContent.Mat("a", "Ore", 0), TestContent.Mat("b", "Ore", 0), TestContent.Mat("x", "Metal", 1) };
            d.recipes = new[] { TestContent.Rec("a", "b", "x") }; d.ultimate = "x"; d.depthTargets = new[] { 999999, 1, 1, 1, 1, 1, 1, 1, 1 };
            var r = new RunState(new ContentDb(d), new Journal(), 1, 2);
            Assert.AreEqual(4, r.Hand.Count);
            r.Place(0, 0); r.Place(0, 1);
            Assert.DoesNotThrow(() => r.Ignite());
            Assert.That(r.Hand.Count, Is.LessThanOrEqualTo(5));
        }

        [Test] public void Discovery_StaysInHand_WithoutTakingAStarterSlot()
        {
            var r = RunWith(Custom(Far, ""), 1, "a", "b");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1); r.Ignite();
            Assert.AreEqual(1, r.Owned("x"));
            Assert.AreEqual(5, Starters(r)); Assert.AreEqual(6, r.Hand.Count);
        }

        [Test] public void Discovery_ThatReacts_IsUsedUp_ButStartersGoBackToTheSatchel()
        {
            var r = RunWith(Custom(Far, ""), 1, "a", "b", "c");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1); r.Ignite();
            PlaceId(r, "x", 0); PlaceId(r, "c", 1); r.Ignite();
            Assert.AreEqual(0, r.Owned("x")); Assert.AreEqual(1, r.Owned("y"));
            Assert.AreEqual(8, r.SatchelSize);
        }

        [Test] public void PlacedDiscovery_NeverReacting_IsLost()
        {
            var r = RunWith(Custom(Far, ""), 1, "a", "b", "d");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1); r.Ignite();
            PlaceId(r, "x", 0); PlaceId(r, "d", 1);
            var o = r.Ignite();
            Assert.IsNull(o.Events.Single().Result);
            Assert.AreEqual(0, r.Owned("x")); Assert.AreEqual(0, r.Bench.Count);
            Assert.AreEqual(5, Starters(r));   // the starter went back to the satchel and the hand refilled
        }

        [Test] public void Unplace_BeforeIgnite_KeepsTheDiscovery()
        {
            var r = RunWith(Custom(Far, ""), 1, "a", "b");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1); r.Ignite();
            PlaceId(r, "x", 4);
            Assert.IsTrue(r.Unplace(4));
            Assert.AreEqual(1, r.Owned("x")); Assert.AreEqual(1, r.Hand.Count(h => h == "x"));
        }

        [Test] public void PlacedStarters_AfterIgnite_AlwaysReturnToTheSatchel()
        {
            var r = RunWith(Custom(Far, ""), 1, "a", "b", "d");
            int before = r.SatchelSize;
            PlaceId(r, "a", 0); PlaceId(r, "b", 1); PlaceId(r, "d", 8);
            r.Ignite();
            Assert.AreEqual(before, r.SatchelSize);
            Assert.AreEqual(5, Starters(r));
        }

        [Test] public void ChainSurvivor_GoesToRack_ConsumedIntermediateDoesNot()
        {
            var r = RunWith(Custom(Far, ""), 1, "a", "b", "c");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1); PlaceId(r, "c", 3);   // a+b => x on tile 0, then x+c => y
            var o = r.Ignite();
            CollectionAssert.AreEqual(new[] { "x", "y" }, o.Events.Select(e => e.Result).ToList());
            Assert.AreEqual(0, r.Owned("x")); Assert.AreEqual(1, r.Owned("y"));
            Assert.AreEqual(2, r.DiscoveriesThisRun);
            Assert.AreEqual("y", o.Final[0]); Assert.IsTrue(o.Made[0]);   // where the survivor stood, for the screen
            Assert.AreEqual(1, o.Made.Count(m => m));
        }

        [Test] public void Ultimate_MadeMidChain_Wins()
        {
            var r = RunWith(Custom(Far, "y"), 1, "a", "b", "c");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1); PlaceId(r, "c", 3);
            Assert.AreEqual(RunPhase.Won, r.Ignite().PhaseAfter);
        }

        [Test] public void HasFired_BeforeAndAfterIgnitingTheRecipe_ReportsByRecipe()
        {
            var d = Custom(Far, "");
            var r = RunWith(d, 1, "a", "b");
            var db = new ContentDb(Custom(Far, ""));
            Assert.IsFalse(r.HasFired(db.Recipes[0]));
            PlaceId(r, "a", 0); PlaceId(r, "b", 1); r.Ignite();
            Assert.IsTrue(r.HasFired(db.Recipes[0])); Assert.IsTrue(r.HasFired("b", "a"));
        }

        [Test] public void Redraw_AfterMakingADiscovery_KeepsDiscoveries()
        {
            var r = RunWith(Custom(Far, ""), 1, "a", "b");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1); r.Ignite();
            Assert.IsTrue(r.Redraw());
            Assert.AreEqual(1, r.Owned("x")); Assert.AreEqual(5, Starters(r));
        }

        [Test] public void FullRack_SeveralResults_StaysAt12_AndDropsTheWeakest()
        {
            var d = new ContentData
            {
                rules = TestContent.Rules(),
                materials = new[] { TestContent.Mat("a", "Ore", 0), TestContent.Mat("b", "Ore", 0), TestContent.Mat("x", "Metal", 1), TestContent.Mat("y", "Crystal", 2) },
                recipes = new[] { TestContent.Rec("a", "b", "x"), TestContent.Rec("x", "x", "y") },
                catalysts = new CatalystData[0], depthTargets = new[] { 1, 1, 1, 1 }, depthNames = new[] { "1", "2", "3", "4", "5" }, ultimate = "",
            };
            var r = new RunState(new ContentDb(d), new Journal(), 1);   // hand is always a,a,b,b
            IgniteOutcome o = null;
            int guard = 0;
            while (r.Owned("x") < TestContent.Today.rackSize && guard++ < 20)
            {
                if (r.Phase == RunPhase.DepthCleared) r.ChooseCatalyst(null);
                PlaceId(r, "a", 0); PlaceId(r, "b", 1); PlaceId(r, "b", 7); PlaceId(r, "a", 8);   // two x, on tiles 0 and 7
                o = r.Ignite();
                Assert.AreEqual(0, o.Dropped.Count);
            }
            Assert.AreEqual(TestContent.Today.rackSize, r.Owned("x"));
            Assert.AreEqual(RunPhase.Playing, r.Phase);
            PlaceId(r, "x", 3); PlaceId(r, "x", 4);                                               // x+x => y
            PlaceId(r, "a", 2); PlaceId(r, "b", 5); PlaceId(r, "b", 6); PlaceId(r, "a", 7);       // two more x
            o = r.Ignite();
            Assert.AreEqual(1, r.Owned("y"));
            Assert.AreEqual(TestContent.Today.rackSize - 1, r.Owned("x"));
            CollectionAssert.AreEqual(new[] { "x" }, o.Dropped);
            Assert.AreEqual(TestContent.Today.rackSize, r.Hand.Count(h => h == "x" || h == "y"));
        }

        [Test] public void MakingTheUltimate_AtDepthOne_WinsAtAnyDepth()
        {
            var r = RunWith(Custom(Far, "x"), 1, "a", "b");
            PlaceId(r, "a", 0); PlaceId(r, "b", 1);
            Assert.AreEqual(RunPhase.Won, r.Ignite().PhaseAfter);
        }

        /// <summary>Tiny content plus three tier 12 world seeds (a+b, a+c, b+c) and a tier 11 result (a+d); no single ultimate id is named.</summary>
        static ContentData SeedContent()
        {
            var d = Custom(Far, "");
            d.materials = d.materials.Concat(new[]
            {
                TestContent.Mat("w1", "Crystal", 12), TestContent.Mat("w2", "Crystal", 12), TestContent.Mat("w3", "Crystal", 12), TestContent.Mat("m11", "Crystal", 11),
            }).ToArray();
            d.recipes = new[] { TestContent.Rec("a", "b", "w1"), TestContent.Rec("a", "c", "w2"), TestContent.Rec("b", "c", "w3"), TestContent.Rec("a", "d", "m11") };
            d.rules.potencyByTier = new long[] { 0, 20, 60, 180, 500, 1500, 4500, 13500, 40500, 121500, 364500, 1093500, 3280500 };
            return d;
        }

        [TestCase("a", "b")] [TestCase("a", "c")] [TestCase("b", "c")]
        public void MakingAnyWorldSeed_AtDepthOne_WinsTheRun(string first, string second)
        {
            var r = RunWith(SeedContent(), 1, first, second);
            PlaceId(r, first, 0); PlaceId(r, second, 1);
            Assert.AreEqual(RunPhase.Won, r.Ignite().PhaseAfter);
        }

        // ---- which seed ended the run, and the profile's planted set ----------------------------------

        static RunState WonBySeed(string first, string second, ContentData d = null)
        {
            var r = RunWith(d ?? SeedContent(), 1, first, second);
            PlaceId(r, first, 0); PlaceId(r, second, 1);
            Assert.AreEqual(RunPhase.Won, r.Ignite().PhaseAfter);
            return r;
        }

        [TestCase("a", "b", "w1")] [TestCase("a", "c", "w2")] [TestCase("b", "c", "w3")]
        public void RunState_MadeSeed_IsTheWorldSeedThatEndedTheRun(string first, string second, string seed)
        {
            Assert.AreEqual(seed, WonBySeed(first, second).MadeSeed);
        }

        [Test] public void RunState_MadeSeed_IsNullBeforeAWin_AndForALowTierNamedUltimate()
        {
            var r = RunWith(SeedContent(), 1, "a", "d");
            Assert.IsNull(r.MadeSeed);
            PlaceId(r, "a", 0); PlaceId(r, "d", 1); r.Ignite();
            Assert.IsNull(r.MadeSeed);
            Assert.IsNull(WonBySeed("a", "b", Custom(Far, "x")).MadeSeed);     // x is tier 1, named ultimate: wins but is no WorldSeed
        }

        [TestCase("a", "b", "w1")] [TestCase("a", "c", "w2")] [TestCase("b", "c", "w3")]
        public void Profile_FirstWinBySeed_PlantsItOnce_AndUnlocksThePage(string first, string second, string seed)
        {
            var p = new Profile();
            Assert.IsFalse(p.PlantedAny);
            p.RunEnded(WonBySeed(first, second));
            CollectionAssert.AreEqual(new[] { seed }, p.Planted);
            Assert.IsTrue(p.PlantedAny);
            p.RunEnded(WonBySeed(first, second));                               // the same seed again
            CollectionAssert.AreEqual(new[] { seed }, p.Planted);
            Assert.AreEqual(2, p.RunsWon);
        }

        [Test] public void Profile_Planted_KeepsTheOrderOfFirstPlanting()
        {
            var p = new Profile();
            p.RunEnded(WonBySeed("b", "c")); p.RunEnded(WonBySeed("a", "b")); p.RunEnded(WonBySeed("b", "c"));
            CollectionAssert.AreEqual(new[] { "w3", "w1" }, p.Planted);
        }

        [Test] public void Profile_ALostRun_OrALowTierWin_PlantsNothing()
        {
            var p = new Profile();
            p.RunEnded(WonBySeed("a", "b", Custom(Far, "x")));
            Assert.AreEqual(1, p.RunsWon);
            Assert.IsFalse(p.PlantedAny);
            CollectionAssert.IsEmpty(p.Planted);
        }

        [Test] public void Profile_Planted_RoundTripsThroughData_AndAnOldSaveLoadsEmpty()
        {
            var db = new ContentDb(SeedContent());
            var p = new Profile(); p.RunEnded(WonBySeed("a", "c"));
            var q = Profile.FromData(p.ToData(), db);
            CollectionAssert.AreEqual(new[] { "w2" }, q.Planted);
            var old = new ProfileData { rewardSeed = 5, runsWon = 3 };        // no planted field at all
            var o = Profile.FromData(old, db);
            CollectionAssert.IsEmpty(o.Planted); Assert.IsFalse(o.PlantedAny); Assert.AreEqual(3, o.RunsWon);
        }

        [Test] public void Profile_FromData_KeepsOnlyWorldSeeds_Once()
        {
            var db = new ContentDb(SeedContent());
            var d = new ProfileData { rewardSeed = 5, planted = new[] { "w3", "m11", "a", "gone", "", null, "w3", "w1" } };
            CollectionAssert.AreEqual(new[] { "w3", "w1" }, Profile.FromData(d, db).Planted);
        }

        [Test] public void MakingATierElevenResult_AtDepthOne_DoesNotWinTheRun()
        {
            var r = RunWith(SeedContent(), 1, "a", "d");
            PlaceId(r, "a", 0); PlaceId(r, "d", 1);
            Assert.AreNotEqual(RunPhase.Won, r.Ignite().PhaseAfter);
        }

        [Test] public void ContentDb_IsUltimate_IsTheWorldSeedRarity_ElseTheNamedId()
        {
            var db = new ContentDb(SeedContent());
            CollectionAssert.AreEquivalent(new[] { "w1", "w2", "w3" }, new[] { "w1", "w2", "w3", "m11", "x", "y", "a" }.Where(db.IsUltimate));
            Assert.IsFalse(db.IsUltimate(null)); Assert.IsFalse(db.IsUltimate("nope"));
            Assert.IsTrue(new ContentDb(Custom(Far, "x")).IsUltimate("x"));   // a fixture can still name its own
        }

        [Test] public void Bot_KnowingOnlyTheWayToOneWorldSeed_Wins()
        {
            var d = SeedContent();
            d.recipes = new[] { TestContent.Rec("b", "c", "w3") };
            var db = new ContentDb(d);
            var bot = new AutoPlayer(db);
            Assert.IsTrue(bot.KnowsTheWay);
            int wins = 0;
            for (int seed = 1; seed <= 20; seed++)
            {
                var r = new RunState(db, FullJournal(db), seed);
                for (int i = 0; i < 40 && r.Phase != RunPhase.Won && r.Phase != RunPhase.Lost; i++) bot.Step(r);
                if (r.Phase == RunPhase.Won) wins++;
            }
            Assert.Greater(wins, 10);
        }

        static Journal FullJournal(ContentDb db) => Sim.FullJournal(db);

        [Test] public void Bot_PlacesFiveItemCombo_WithTheLiveliestOnTheCentre()
        {
            var r = RunWith(TestContent.Combo(), 1, "s", "p", "q", "r", "t");
            var bot = new AutoPlayer(new ContentDb(TestContent.Combo()));
            Assert.AreEqual(AutoMove.ReadyToIgnite, bot.Decide(r));
            Assert.AreEqual("s", r.Bench.Tiles[Bench.Centre]);
            Assert.AreEqual(5, r.Bench.Count);
            Assert.AreEqual(RunPhase.Won, r.Ignite().PhaseAfter);   // "big" is that content's ultimate
        }

        [Test] public void Bot_WithARecipeAskingForCompany_GivesItTheCompanyItNeeds()
        {
            // p(8) + q(5) is 13 of its own and 22 is asked: the second q(5) and t(4) must both touch the hub
            var d = TestContent.Combo();
            d.recipes = new[] { TestContent.Rec(new[] { "p", "q" }, 22, "x") };
            d.ultimate = "x";
            var r = RunWith(d, 1, "p", "q", "q", "t");
            var bot = new AutoPlayer(new ContentDb(d));
            Assert.AreEqual(AutoMove.ReadyToIgnite, bot.Decide(r));
            Assert.AreEqual(RunPhase.Won, r.Ignite().PhaseAfter, "bench " + string.Join(" ", r.Bench.Tiles.Select(t => t ?? ".")));
        }

        [Test] public void Bot_WithAMadeDiscoveryAskingForCompany_GivesItTheCompanyItNeeds()
        {
            // x(6) + v(1) is 7 of its own and 20 is asked: the made x has to wait for two lively starters beside it
            var d = TestContent.Combo();
            d.recipes = new[] { TestContent.Rec(new[] { "p", "q" }, 0, "x"), TestContent.Rec(new[] { "x", "v" }, 20, "u") };
            d.ultimate = "u";
            d.depthTargets = Far;
            d.depthNames = Enumerable.Range(1, Far.Length + 1).Select(i => i.ToString()).ToArray();
            var db = new ContentDb(d);
            int wins = 0;
            for (int seed = 1; seed <= 30; seed++)
            {
                var r = new RunState(db, FullJournal(db), seed);
                var bot = new AutoPlayer(db);
                for (int guard = 0; guard < 40 && r.Phase == RunPhase.Playing; guard++) bot.Step(r);
                if (r.Phase == RunPhase.Won) wins++;
            }
            Assert.That(wins, Is.GreaterThanOrEqualTo(26), "wins " + wins + "/30");
        }

        [Test] public void Bot_WithTwoRecipes_PlansByTheOneThatNeedsNoStarterWonFromAGoal()
        {
            var d = Custom(Far, "z");
            var won = TestContent.Mat("s", "Ore", 0);
            won.locked = true; won.rarity = "Uncommon";
            d.materials = d.materials.Concat(new[] { won, TestContent.Mat("z", "Crystal", 3), TestContent.Mat("w", "Metal", 1) }).ToArray();
            d.recipes = d.recipes.Concat(new[] { TestContent.Rec("x", "d", "z"), TestContent.Rec("s", "c", "z"), TestContent.Rec("s", "a", "w") }).ToArray();

            var bot = new AutoPlayer(new ContentDb(d));

            Assert.AreEqual(2, bot.CostOf("z"), "a+b then x+d: a fresh profile cannot count on the shorter road through s");
            Assert.IsTrue(bot.CanMake("w"), "with no other road the one through s is still known");
        }

        [Test] public void Bot_DoesNotThrowAwayADiscovery_WhenForcedToIgnite()
        {
            var d = Custom(Far, "y");
            var r = RunWith(d, 1, "a", "b");
            var bot = new AutoPlayer(new ContentDb(d));
            for (int k = 0; k < 12 && r.Phase == RunPhase.Playing; k++)
            {
                int had = r.Owned("x");
                if (bot.Decide(r) != AutoMove.ReadyToIgnite) continue;
                bool usesX = r.Bench.Tiles.Contains("x");
                var o = r.Ignite();
                if (usesX) Assert.IsTrue(o.Events.Any(e => e.Result == "y"), "x was placed without making y");
            }
        }

        [Test] public void InformedPlayer_Over40Seeds_WinsMostSeeds()
        {
            var db = new ContentDb(TestContent.Load());
            int wins = 0; var depths = new List<string>();
            for (int seed = 1; seed <= 40; seed++)
            {
                var run = Sim.Autoplay(db, seed);
                if (run.Phase == RunPhase.Won) wins++;
                depths.Add(run.Phase == RunPhase.Won ? "W" + run.TrialsLeft : run.Depth + ":" + run.Potency);
            }
            // Phase 3: a run with no profile draws its catalysts from the nine a fresh profile has open, not the ten of Phase 2
            // (the stronger ones are now won from goals), and the owner's target for a fresh profile is 60 to 70%.
            // Phase3Tests holds the full profile to its 80%.
            Assert.That(wins, Is.InRange(24, 31), "wins " + wins + "/40: " + string.Join(" ", depths));
        }

        /// <summary>The balance pass left five-item combos as a rare peak, not the standard way to win.</summary>
        [Test] public void InformedPlayer_Over40Seeds_RarelyFiresAFiveItemCombo()
        {
            var db = new ContentDb(TestContent.Load());
            int runsWith5 = 0;
            for (int seed = 1; seed <= 40; seed++)
            {
                var st = new Sim.RunStats();
                Sim.Autoplay(db, seed, null, st);
                if (st.BySize[5] > 0) runsWith5++;
            }
            Assert.That(runsWith5, Is.LessThanOrEqualTo(8), "runs with a five-item combo: " + runsWith5 + "/40");
        }
    }
}
