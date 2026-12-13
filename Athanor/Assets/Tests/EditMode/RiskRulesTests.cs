using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>
    /// The risk rules (owner 2026-12-12): Overheat, the sealed card, carrying the seed and the ending chapters. Chances are set to 0 or 100
    /// where a test needs one outcome, so nothing here depends on a lucky seed.
    /// </summary>
    public class RiskRulesTests
    {
        const int LastDepth = 12;

        /// <summary>a+b makes the WorldSeed x, x+c makes y. Every depth but the last asks for target.</summary>
        static ContentData Content(RiskData risk, int target = 999999)
        {
            var d = TestContent.Tiny();
            d.ultimate = "";
            d.materials.First(m => m.id == "x").tier = Rarities.MaxTier;
            d.rules.potencyByTier = Enumerable.Repeat(10L, Rarities.MaxTier + 1).ToArray();
            d.depthNames = Enumerable.Range(1, LastDepth).Select(i => i.ToString()).ToArray();
            d.depthTargets = Enumerable.Repeat(target, LastDepth - 1).ToArray();
            d.catalysts = new[] { Effects.ExtraHand, Effects.ExtraTrial, Effects.FirstTriple, Effects.ChainPlus, Effects.PairBonus }
                .Select(e => TestContent.Cat(e)).ToArray();
            d.rules.risk = risk;
            return d;
        }

        /// <summary>Every reaction overheats, and surges or explodes this often (percent).</summary>
        static RiskData Hot(int surge, int blast) =>
            new RiskData { heatFloor = 0, heatOver = 1, surgePer = surge, surgeCap = surge, blastPer = blast, blastCap = blast };

        static RunState Start(ContentData d, int depth = 1, RunOptions options = null, Journal journal = null)
        {
            for (int seed = 1; seed < 500; seed++)
            {
                var r = new RunState(new ContentDb(d), journal ?? new Journal(), seed, depth, options);
                if (new[] { "a", "b", "c" }.All(r.Hand.Contains)) return r;
            }
            throw new System.Exception("no seed gives that hand");
        }

        static IgniteOutcome Ignite(RunState r, params (string id, int tile)[] lay)
        {
            foreach (var (id, tile) in lay) Assert.IsTrue(r.Place(r.Hand.ToList().IndexOf(id), tile), id);
            return r.Ignite();
        }
        static IgniteOutcome MakeSeed(RunState r) => Ignite(r, ("a", 0), ("b", 1));

        // ---- the approved numbers -------------------------------------------------------------------

        [TestCase(17, 0, 0)]
        [TestCase(18, 0, 1)]
        [TestCase(19, 0, 2)]
        [TestCase(37, 30, 0)]
        [TestCase(38, 30, 1)]
        public void Over_HeatAgainstNeed_StartsEightAboveTheLargerOfNeedAndTen(int heat, int need, int expected)
        {
            Assert.AreEqual(expected, RiskRules.Over(new RiskData(), heat, need));
        }

        [Test]
        public void Chances_ApprovedNumbers_RiseAndStopAtTheirCeilings()
        {
            var r = new RiskData();
            CollectionAssert.AreEqual(new[] { 4, 8, 40 }, new[] { 1, 2, 50 }.Select(x => RiskRules.Surge(r, x)));
            CollectionAssert.AreEqual(new[] { 3, 6, 30 }, new[] { 1, 2, 50 }.Select(x => RiskRules.Blast(r, x)));
            CollectionAssert.AreEqual(new[] { 5, 12, 19, 26, 60 }, new[] { 1, 2, 3, 4, 50 }.Select(n => RiskRules.Crack(r, n)));
            CollectionAssert.AreEqual(new[] { 1, 1, 2, 2, 3 }, new[] { 1, 39, 40, 50, 200 }.Select(d => RiskRules.ChapterDraws(r, d)));
            CollectionAssert.AreEqual(new[] { 0, 10, 20 }, new[] { 20, 30, 50 }.Select(d => RiskRules.LegendaryChapter(r, d)));
            CollectionAssert.AreEqual(new[] { 20, 50 }, new[] { 20, 50 }.Select(d => RiskRules.RareChapter(r, d)));
        }

        [Test]
        public void ShippedContent_RiskNumbers_AreTheApprovedOnes()
        {
            var shipped = TestContent.Load();
            Assert.AreEqual(JsonUtility.ToJson(new RiskData()), JsonUtility.ToJson(shipped.rules.risk));
            Assert.AreEqual(50, shipped.depthNames.Length);
        }

        // ---- Overheat -------------------------------------------------------------------------------

        [Test]
        public void Ignite_Explodes_ScoresNothingLosesDiscoveriesKeepsStartersAndTheJournal()
        {
            // Arrange: y is made first on a cold bench, then laid on one that always explodes
            var d = Content(Hot(0, 100));
            d.materials.First(m => m.id == "x").tier = 1;
            var journal = new Journal();
            var r = Start(d, journal: journal, options: new RunOptions { Overheat = OverheatMode.Off });
            MakeSeed(r);
            r.SetOverheat(OverheatMode.On);
            int satchel = r.SatchelSize, trials = r.TrialsLeft; long before = r.Potency;
            if (!r.Hand.Contains("c")) Assert.IsTrue(r.Deal(new[] { "a", "b", "c" }));
            // Act
            var o = Ignite(r, ("x", 0), ("c", 1));
            // Assert
            Assert.IsTrue(o.Exploded);
            Assert.AreEqual(0, o.Gained); Assert.AreEqual(before, r.Potency);
            Assert.AreEqual(trials - 1, r.TrialsLeft);
            Assert.AreEqual(satchel, r.SatchelSize, "starting materials come back");
            Assert.AreEqual(0, r.Owned("x") + r.Owned("y"), "the discovery laid is lost and nothing is made");
            Assert.IsTrue(journal.IsKnown("c", "x"), "what was seen stays learnt");
            Assert.IsNull(RunInvariants.CheckIgnite(o, 2));
        }

        [Test]
        public void Ignite_Surges_ScoresThreeTimes()
        {
            long plain = MakeSeed(Start(Content(Hot(0, 0)))).Gained;
            var o = MakeSeed(Start(Content(Hot(100, 0))));
            Assert.IsTrue(o.Events[0].Surge);
            Assert.AreEqual(3 * plain, o.Gained);
        }

        [Test]
        public void Score_SurgeAndCarriedSeed_MultiplyBeforeFlatBonuses()
        {
            var db = new ContentDb(Content(new RiskData()));
            var flat = new[] { TestContent.Cat(Effects.FlatPerReaction, amount: 7) };
            long p = IgniteResolver.Score(db, db.Recipes[0], new[] { 0, 1 }, false, false, 1, flat, new ScoreContext { Carry = 1.5 }, 3);
            Assert.AreEqual(10 * 3 * 1.5 + 7, p);
        }

        [Test]
        public void Ignite_OverheatNoBlastOrOff_NeverExplodes()
        {
            var taught = MakeSeed(Start(Content(Hot(0, 100)), options: new RunOptions { Overheat = OverheatMode.NoBlast }));
            var off = MakeSeed(Start(Content(Hot(0, 100)), options: new RunOptions { Overheat = OverheatMode.Off }));
            Assert.IsFalse(taught.Exploded); Assert.That(taught.Events[0].Over, Is.GreaterThan(0));
            Assert.IsFalse(off.Exploded); Assert.AreEqual(0, off.Events[0].Over);
        }

        [Test]
        public void Ignite_ExplosionAfterTheSeedInTheSameChain_KeepsTheSeedNotTheScore()
        {
            // Arrange: a+b needs all the heat there is, so only x+c overheats
            var d = Content(Hot(0, 100));
            d.recipes[0].minReactivity = 15;
            var r = Start(d);
            // Act
            var o = Ignite(r, ("a", 0), ("b", 1), ("c", 3));
            // Assert
            Assert.IsTrue(o.Exploded); Assert.AreEqual(0, o.Gained);
            Assert.AreEqual("x", r.SeedHeld); Assert.AreEqual("x", o.SeedMade);
            Assert.AreEqual(RunPhase.SeedChoice, r.Phase);
        }

        [Test]
        public void Ignite_TheSeedsOwnReactionExplodes_MakesNoSeedButLearnsTheRecipe()
        {
            var journal = new Journal();
            var r = Start(Content(Hot(0, 100)), journal: journal);
            MakeSeed(r);
            Assert.IsNull(r.SeedHeld); Assert.IsNull(r.MadeSeed);
            Assert.AreEqual(RunPhase.Playing, r.Phase);
            Assert.IsTrue(journal.IsKnown("a", "b"));
        }

        // ---- the preview ----------------------------------------------------------------------------

        static readonly string[] HotPair = { "a", "d", null, null, null, null, null, null, null };

        [Test]
        public void HeatPreview_PairNotFoundYet_IsTheSameWhetherOrNotItReacts()
        {
            // Arrange: two contents, one where a+d reacts
            var without = Content(Hot(40, 30)); var with = Content(Hot(40, 30));
            with.recipes = with.recipes.Concat(new[] { TestContent.Rec("a", "d", "y") }).ToArray();
            // Act
            var dud = new RunState(new ContentDb(without), new Journal(), 1).HeatPreview(HotPair);
            var real = new RunState(new ContentDb(with), new Journal(), 1).HeatPreview(HotPair);
            // Assert
            CollectionAssert.AreEqual(dud, real);
            Assert.IsTrue(real[0].Hot && real[1].Hot, "both are hot enough");
            Assert.IsNull(real[0].Blast, "and the chance is not told");
            Assert.IsFalse(real[2].Hot, "an empty tile says nothing");
        }

        [Test]
        public void HeatPreview_PairInTheJournal_GivesTheChancesOnItsHub()
        {
            var journal = new Journal(); journal.Learn("a", "b");
            var r = new RunState(new ContentDb(Content(Hot(40, 30))), journal, 1);
            var marks = r.HeatPreview(new[] { "a", "b", null, null, null, null, null, null, null });
            Assert.AreEqual(new HeatMark { Hot = true, Surge = 40, Blast = 30 }, marks[0]);
            Assert.IsFalse(marks[1].Hot, "the other half only feeds the hub");
        }

        [Test]
        public void HeatPreview_OverheatOff_SaysNothing()
        {
            var r = new RunState(new ContentDb(Content(Hot(40, 30))), new Journal(), 1, 1, new RunOptions { Overheat = OverheatMode.Off });
            Assert.IsTrue(r.HeatPreview(HotPair).All(m => !m.Hot));
        }

        // ---- carrying the seed ----------------------------------------------------------------------

        [Test]
        public void MakingTheSeed_OpensTheChoice_AndPlantingWins()
        {
            var r = Start(Content(new RiskData()));
            var o = MakeSeed(r);
            Assert.AreEqual(RunPhase.SeedChoice, o.PhaseAfter);
            Assert.AreEqual("x", r.SeedHeld); Assert.AreEqual(0, r.Owned("x"), "its own slot, not the rack");
            Assert.IsFalse(r.SeedChoiceDescends); Assert.IsFalse(r.CrackRollsNow);
            r.PlantSeed();
            Assert.AreEqual(RunPhase.Won, r.Phase); Assert.AreEqual(1, r.PlantDepth);
        }

        [Test]
        public void CarrySeed_MidDepth_GoesOnWithTheSameDepthAndAFullHand()
        {
            var r = Start(Content(new RiskData()));
            MakeSeed(r);
            Assert.IsTrue(r.CarrySeed());
            Assert.AreEqual(RunPhase.Playing, r.Phase); Assert.AreEqual(1, r.Depth);
            Assert.AreEqual(r.HandSize, r.Hand.Count);
        }

        [Test]
        public void CarryMult_EachDepthCarried_AddsAHalf()
        {
            var r = Start(Content(new RiskData(), target: 1));
            MakeSeed(r);
            Assert.AreEqual(1.0, r.CarryMult);
            r.CarrySeed(); r.ChooseCatalyst(r.CatalystOffer[0].id);
            Assert.AreEqual(1.5, r.CarryMult);
            EventCadenceTests.Clear(r);
            Assert.AreEqual(RunPhase.SeedChoice, r.Phase, "asked again at every cleared depth");
            r.CarrySeed(); r.ChooseCatalyst(r.CatalystOffer[0].id);
            Assert.AreEqual(2.0, r.CarryMult);
        }

        [Test]
        public void CarrySeed_AfterAFifthDepth_RollsAndACrackLosesTheRun()
        {
            var r = Start(Content(new RiskData { crackBase = 100, crackCap = 100 }, target: 1), depth: 5);
            MakeSeed(r);
            Assert.IsTrue(r.CrackRollsNow); Assert.AreEqual(100, r.NextCrack); Assert.AreEqual(5, r.NextCrackDepth);
            Assert.IsFalse(r.CarrySeed());
            Assert.AreEqual(RunPhase.Lost, r.Phase); Assert.IsTrue(r.Cracked); Assert.IsNull(r.SeedHeld);
        }

        [Test]
        public void CarrySeed_AfterAnotherDepth_DoesNotRoll_WhateverTrialsAreLeft()
        {
            var r = Start(Content(new RiskData { crackBase = 100, crackCap = 100 }, target: 1), depth: 4);
            MakeSeed(r);
            Assert.That(r.TrialsLeft, Is.GreaterThan(0));
            Assert.IsFalse(r.CrackRollsNow); Assert.AreEqual(5, r.NextCrackDepth);
            Assert.AreEqual(100, r.NextCrack, "unspent trials do not lower it");
            Assert.IsTrue(r.CarrySeed()); Assert.AreEqual(0, r.CrackRolls);
        }

        [Test]
        public void CarrySeed_IntoTheLastDepth_PlantsThere()
        {
            var r = Start(Content(new RiskData(), target: 1), depth: LastDepth - 1);
            MakeSeed(r);
            Assert.IsTrue(r.CarrySeed());
            Assert.AreEqual(RunPhase.Won, r.Phase);
            Assert.AreEqual(LastDepth, r.Depth); Assert.AreEqual(LastDepth, r.PlantDepth);
        }

        [Test]
        public void MakingTheSeed_AtTheLastDepth_PlantsWithoutAsking()
        {
            var r = Start(Content(new RiskData()), depth: LastDepth);
            Assert.AreEqual(RunPhase.Won, MakeSeed(r).PhaseAfter);
            Assert.AreEqual(LastDepth, r.PlantDepth);
        }

        [Test]
        public void MakingTheSeed_WithTheLastTrialShortOfTheTarget_CanOnlyBePlanted()
        {
            var d = Content(new RiskData()); d.rules.trials = 1;
            var r = Start(d);
            MakeSeed(r);
            Assert.AreEqual(RunPhase.SeedChoice, r.Phase); Assert.IsFalse(r.CanCarry);
            Assert.Throws<System.InvalidOperationException>(() => r.CarrySeed());
            r.PlantSeed();
            Assert.AreEqual(RunPhase.Won, r.Phase);
        }

        // ---- the sealed card ------------------------------------------------------------------------

        [Test]
        public void FlipSealed_ACard_IsTheWholeOfferAndWasNotAmongTheOpenOnes()
        {
            var r = Start(Content(new RiskData { ash = 0 }, target: 1));
            EventCadenceTests.Clear(r);
            if (r.Phase == RunPhase.SeedChoice) r.CarrySeed();
            var open = r.CatalystOffer.Select(c => c.id).ToArray();
            Assert.AreEqual(3, open.Length); Assert.IsTrue(r.HasSealed);
            Assert.AreEqual(1.0, r.SealedOdds().Sum(o => o.share), 1e-9);
            var card = r.FlipSealed();
            CollectionAssert.DoesNotContain(open, card.id);
            Assert.AreEqual(card.id, r.CatalystOffer.Single().id); Assert.IsFalse(r.HasSealed);
            r.ChooseCatalyst(card.id);
            Assert.AreEqual(card.id, r.Catalysts.Single().id); Assert.AreEqual(2, r.Depth);
        }

        [Test]
        public void FlipSealed_Ash_GivesNothingAndTheRunGoesOn()
        {
            var r = Start(Content(new RiskData { ash = 100 }, target: 1));
            EventCadenceTests.Clear(r);
            if (r.Phase == RunPhase.SeedChoice) r.CarrySeed();
            Assert.IsNull(r.FlipSealed());
            Assert.AreEqual(0, r.CatalystOffer.Count);
            r.ChooseCatalyst(null);
            Assert.AreEqual(0, r.Catalysts.Count); Assert.AreEqual(2, r.Depth);
        }

        [TestCase("Common", "Uncommon")]
        [TestCase("Rare", "Legendary")]
        [TestCase("Legendary", "Legendary")]
        public void OneUp_ADrawnRarity_IsTheNextOne(string drawn, string expected) => Assert.AreEqual(expected, RiskRules.OneUp(drawn));

        // ---- seeds and saves ------------------------------------------------------------------------

        [Test]
        public void RiskDice_DoNotMoveTheHandsAndOffersOfASeed()
        {
            // Arrange: the same seed with and without the risk rules, on a bench too cool to overheat
            var d = Content(new RiskData(), target: 1);
            d.recipes = new[] { TestContent.Rec("x", "c", "y") };
            var db = new ContentDb(d);
            var with = new RunState(db, new Journal(), 7);
            var without = new RunState(db, new Journal(), 7, 1, new RunOptions { OldRules = true });
            for (int depth = 1; depth < LastDepth - 1; depth++)
            {
                // Act
                EventCadenceTests.Clear(with); EventCadenceTests.Clear(without);
                // Assert
                CollectionAssert.AreEqual(without.CatalystOffer.Select(c => c.id), with.CatalystOffer.Select(c => c.id), "depth " + depth);
                string pick = with.CatalystOffer.FirstOrDefault()?.id;
                with.ChooseCatalyst(pick); without.ChooseCatalyst(pick);
                CollectionAssert.AreEqual(without.Hand, with.Hand, "depth " + depth);
            }
        }

        [Test]
        public void RunSave_ARunWithEveryRiskMove_ReplaysToTheSameState()
        {
            // Arrange
            var db = new ContentDb(Content(new RiskData { crackBase = 0, crackStep = 0 }, target: 1));
            var r = new RunState(db, new Journal(), Start(Content(new RiskData(), target: 1)).Seed, 1, new RunOptions { Overheat = OverheatMode.Off });
            r.SetOverheat(OverheatMode.On);
            MakeSeed(r); r.CarrySeed();
            r.ChooseCatalyst(r.FlipSealed()?.id);
            // Act
            var json = JsonUtility.ToJson(RunSave.Capture(r));
            var back = RunSave.Restore(db, JsonUtility.FromJson<RunSaveData>(json), new Journal(), out var why);
            // Assert
            Assert.IsNotNull(back, why);
            Assert.AreEqual(r.SeedHeld, back.SeedHeld); Assert.AreEqual(r.SeedDepth, back.SeedDepth);
            Assert.AreEqual(r.Overheat, back.Overheat); Assert.AreEqual(r.Phase, back.Phase); Assert.AreEqual(r.Depth, back.Depth);
            CollectionAssert.AreEqual(r.Hand, back.Hand);
            CollectionAssert.AreEqual(r.Catalysts.Select(c => c.id), back.Catalysts.Select(c => c.id));
        }

        [Test]
        public void RunSave_FromBeforeTheRiskRules_LoadsAndEndsByTheOldRules()
        {
            // Arrange: a version 2 save, as 0.7.0 wrote it (no overheat field)
            var db = new ContentDb(Content(Hot(0, 100)));
            int seed = Start(Content(new RiskData())).Seed;
            var save = JsonUtility.FromJson<RunSaveData>("{\"version\":2,\"seed\":" + seed + ",\"pouchMode\":2,\"unlocks\":[\"a\",\"b\",\"c\",\"d\"]}");
            // Act
            var r = RunSave.Restore(db, save, new Journal(), out var why);
            // Assert
            Assert.IsNotNull(r, why);
            Assert.AreEqual(2, RunSave.Capture(r).version, "put down again it is still that kind of run");
            Assert.AreEqual(RunPhase.Won, MakeSeed(r).PhaseAfter, "no explosion, and the seed wins at once");
        }

        // ---- ending chapters ------------------------------------------------------------------------

        [Test]
        public void DrawChapters_ARarityWithOneMissing_GivesThatOneFirst()
        {
            var r = new RiskData();
            for (int seed = 1; seed <= 200; seed++)
                foreach (var c in RiskRules.DrawChapters(r, "x", 1, new[] { 1, 2, 3 }, new Rng(seed)))
                    if (c.Rarity == Rarities.Common) { Assert.AreEqual(4, c.Number); Assert.IsTrue(c.New); }
        }

        [Test]
        public void ChapterRarity_EightChapters_AreFourThenThreeThenOne()
        {
            var r = new RiskData();
            string all = string.Join(" ", Enumerable.Range(1, RiskRules.ChapterCount(r)).Select(n => RiskRules.ChapterRarity(r, n)));
            Assert.AreEqual("Common Common Common Common Rare Rare Rare Legendary", all);
        }

        [Test]
        public void RunEnded_APlantedSeed_KeepsItsChaptersAndBestDepthThroughASave()
        {
            // Arrange
            var d = Content(new RiskData());
            var db = new ContentDb(d);
            var profile = new Profile(1);
            var r = Start(d, depth: 7); MakeSeed(r); r.PlantSeed();
            // Act
            profile.RunEnded(r);
            var back = Profile.FromData(JsonUtility.FromJson<ProfileData>(JsonUtility.ToJson(profile.ToData())), db);
            // Assert
            Assert.AreEqual(1, profile.LastChapters.Count);
            CollectionAssert.AreEqual(new[] { profile.LastChapters[0].Number }, back.ChaptersOf("x"));
            Assert.AreEqual(7, back.BestPlantDepth("x"));
            CollectionAssert.AreEqual(new[] { "x" }, back.Planted);
        }

        [Test]
        public void FromData_AProfileFromBeforeTheChapters_LoadsWithNone()
        {
            var db = new ContentDb(Content(new RiskData()));
            var p = Profile.FromData(JsonUtility.FromJson<ProfileData>("{\"version\":1,\"rewardSeed\":3,\"runsWon\":2,\"planted\":[\"x\"]}"), db);
            Assert.AreEqual(2, p.RunsWon);
            CollectionAssert.AreEqual(new[] { "x" }, p.Planted);
            Assert.AreEqual(0, p.ChaptersOf("x").Count); Assert.AreEqual(0, p.BestPlantDepth("x"));
        }
    }
}
