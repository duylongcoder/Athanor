using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Athanor.Gameplay;
using Athanor.Game;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>
    /// The tutorial steps are scene objects of Main.unity. The baseline (tutorial_lit_baseline.json) is what each step lit when the rects were
    /// numbers in TutorialTargets and lists in Drive (art pixels, before the hole snap); the steps must still light exactly that.
    /// </summary>
    public class TutorialStepsBakeTests
    {
        public const string BaselinePath = "Assets/Tests/EditModeGame/Baselines/tutorial_lit_baseline.json";

        /// <summary>Every step id Drive, AfterEvent, AfterIgnite and OnOffer ask for.</summary>
        public static readonly string[] AllStepIds =
        {
            "1.1", "1.2", "1.3", "1.4", "1.5", "1.6", "1.6b", "1.7", "2.1", "2.2", "2.3", "2.4", "2.5", "2.6", "2.7", "3.0", "3.1", "3.2", "3.3", "3.3e",
            "3.4", "3.5", "3.6", "5.1", "5.2", "5.3", "5.4", "5.4i", "5.4r", "5.5",
        };

        [Serializable] public class StepRects { public string id; public Rect[] lit; }
        [Serializable] public class Baseline { public List<StepRects> steps = new List<StepRects>(); }

        MainSceneFixture main;
        TutorialManager tutorial;

        [SetUp] public void Open() { main = new MainSceneFixture(); tutorial = main.FlowField<TutorialManager>("tutorial"); tutorial.Bind(main.Flow);
            main.Flow.JournalView.Bind(new ContentDb(ContentAssets.Data()));   // the cells the tutorial points at
        }
        [TearDown] public void Close() => main?.Dispose();

        [Test]
        public void EveryStepId_UsedByTheScript_ExistsInTheSequence()
        {
            // Arrange
            var s = tutorial.Sequence;
            var named = s.script.Select(a => a.step)
                .Concat(s.trials.SelectMany(t => new[] { t.reactionStep, t.reactionFollowUp, t.fizzleStep }.Concat(t.afterIgnite.Select(a => a.step))))
                .Concat(s.catalystTrials.SelectMany(c => new[] { c.trial.reactionStep }))
                .Concat(s.offerLines).Concat(new[] { s.offerHold })
                .Where(id => !string.IsNullOrEmpty(id)).Distinct();
            // Act
            var missing = named.Where(id => s.steps.All(st => st.id != id)).ToList();
            // Assert
            CollectionAssert.IsEmpty(missing);
            foreach (var id in AllStepIds) Assert.DoesNotThrow(() => tutorial.Step(id), "missing step " + id);
        }

        [Test]
        public void StepsShownWithoutAHub_InTheScript_NeverLightTheEventHub()
        {
            // Arrange: only the reaction popups are handed a hub (TutorialManager.AfterEvent); every other line is shown without one
            var s = tutorial.Sequence;
            var trials = s.trials.Concat(s.catalystTrials.Select(c => c.trial)).ToList();
            var withHub = trials.SelectMany(t => new[] { t.reactionStep, t.reactionFollowUp }).ToList();
            var withoutHub = s.script.Concat(trials.SelectMany(t => t.afterIgnite)).Select(a => a.step)
                .Concat(trials.Select(t => t.fizzleStep)).Concat(s.offerLines).Concat(new[] { s.offerHold })
                .Where(id => !string.IsNullOrEmpty(id) && !withHub.Contains(id)).Distinct();
            // Act
            var dark = withoutHub.Where(id => tutorial.Step(id).areas.Any(a => a.region == TutorialRegion.EventHub)).ToList();
            // Assert
            CollectionAssert.IsEmpty(dark, "these steps would light nothing: " + string.Join(", ", dark));
        }

        [Test]
        public void EveryStep_TextKey_HasEnglishAndVietnamese()
        {
            string[] Keys(string file) => Regex.Matches(File.ReadAllText("Assets/Resources/lang/" + file + ".json"), "\"key\":\\s*\"([^\"]+)\"").Cast<Match>().Select(m => m.Groups[1].Value).ToArray();
            var en = Keys("en"); var vi = Keys("vi");
            foreach (var id in AllStepIds)
            {
                var key = tutorial.Step(id).textKey;
                Assert.IsNotEmpty(key, id);
                CollectionAssert.Contains(en, key, "en " + id); CollectionAssert.Contains(vi, key, "vi " + id);
            }
        }

        [Test]
        public void EveryStep_Areas_HaveAHoleAndEveryFixedRegionHasASize()
        {
            foreach (var id in AllStepIds)
                foreach (var a in tutorial.Step(id).areas)
                {
                    var hole = tutorial.HoleOf(a.region);   // throws when the Holes object lacks one
                    if (TutorialRect.IsFixed(a.region)) Assert.IsTrue(hole.FixedRect.width > 0 && hole.FixedRect.height > 0, id + " " + a.region);
                }
        }

        [Test]
        public void HoleOf_EveryRegion_IsNamedAfterIt()
        {
            foreach (TutorialRegion r in System.Enum.GetValues(typeof(TutorialRegion)))
            {
                var hole = tutorial.HoleOf(r);
                Assert.AreEqual(r.ToString(), hole.name, "the hole object is named after its region");
            }
        }

        [Test]
        public void SlotOf_BenchRegion_IsItsTileIndex()
        {
            for (int i = 0; i < 9; i++) Assert.AreEqual(i, TutorialRect.SlotOf((TutorialRegion)i));
            Assert.AreEqual(-1, TutorialRect.SlotOf(TutorialRegion.FullBench));
        }

        [Test]
        public void EveryStep_Rects_EqualTheBaseline()
        {
            var baseline = JsonUtility.FromJson<Baseline>(File.ReadAllText(BaselinePath));
            Assert.GreaterOrEqual(baseline.steps.Count, 20);
            int hub = tutorial.Sequence.Trial(2).Lay[1].Tile;   // the baseline stands the chain hub in for "the hub of the event that just played"
            foreach (var want in baseline.steps)
            {
                var got = tutorial.Holes(tutorial.Step(want.id), hub);
                Assert.AreEqual(want.lit.Length, got.Length, "areas of " + want.id);
                for (int i = 0; i < got.Length; i++)
                {
                    Assert.AreEqual(want.lit[i].x, got[i].x, 0.5f, want.id + "[" + i + "].x"); Assert.AreEqual(want.lit[i].y, got[i].y, 0.5f, want.id + "[" + i + "].y");
                    Assert.AreEqual(want.lit[i].width, got[i].width, 0.5f, want.id + "[" + i + "].w"); Assert.AreEqual(want.lit[i].height, got[i].height, 0.5f, want.id + "[" + i + "].h");
                }
            }
        }

        [Test]
        public void ClickRules_PassFlags_MatchTheOldBehaviour()
        {
            // awaited steps let clicks through their areas; read steps keep them (a click advances)
            foreach (var id in new[] { "1.2", "1.3", "1.5", "2.1", "2.2", "2.4", "3.1", "3.3", "5.3", "5.4", "5.4i" })
                foreach (var a in tutorial.Step(id).areas) Assert.IsTrue(a.clicksPass, id + " " + a.name);
            foreach (var id in new[] { "1.1", "1.4", "1.6", "1.7", "2.5", "2.6", "3.0", "3.2", "3.5", "3.6" })
                foreach (var a in tutorial.Step(id).areas) Assert.IsFalse(a.clicksPass, id + " " + a.name);
            var last = tutorial.Step("2.7"); Assert.IsFalse(last.dark); Assert.IsFalse(last.lockPad);
            var offer = tutorial.Step("5.3"); Assert.IsFalse(offer.dark); Assert.IsTrue(offer.lockPad);
            Assert.IsTrue(tutorial.Step("2.5").useBoxPos); Assert.AreEqual(262f, tutorial.Step("2.5").boxPos.y);
        }
    }
}
