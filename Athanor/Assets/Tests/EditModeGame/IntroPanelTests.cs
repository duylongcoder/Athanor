using System.Linq;
using System.Reflection;
using Athanor.Game;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>
    /// The intro of Task 7b: seven static frames, each sliding up from below the canvas into the top 240 px, its lines typed in the
    /// 120 px text band under it. The coroutine runs only in PlayMode (IntroTests); here are its page list, poses, timeline and the band.
    /// </summary>
    public sealed class IntroPanelTests
    {
        static readonly string[] Frames = { "cellar_stair", "intro_grown", "intro_descent", "intro_planting", "intro_last_keeper", "intro_bench", "intro_brew" };

        [TearDown] public void English() { EditorGlobals.Inject(); Loc.Set(Loc.English); }

        [Test]
        public void IntroPanels_SevenInOrder_EveryFrameIsInTheArtLibrary()
        {
            CollectionAssert.AreEqual(Frames, IntroPanels.All.Select(p => p.Frame).ToArray());
            var lib = AssetDatabase.LoadAssetAtPath<ArtLibrary>("Assets/Art/ArtLibrary.asset");
            foreach (var p in IntroPanels.All) Assert.IsNotNull(lib.Sprite(p.Frame), p.Frame);
        }

        [Test]
        public void LinesPerPanel_AreOneToSixAndThreeOnTheLast_WithTheNineApprovedKeys()
        {
            CollectionAssert.AreEqual(new[] { 1, 1, 1, 1, 1, 1, 3 }, IntroPanels.All.Select(p => p.Keys.Length).ToArray());
            CollectionAssert.AreEqual(Enumerable.Range(1, 9).Select(i => "story.intro." + i).ToArray(), IntroPanels.All.SelectMany(p => p.Keys).ToArray());
            foreach (var lang in new[] { Loc.English, Loc.Vietnamese })
            {
                Loc.Set(lang);
                foreach (var k in IntroPanels.All.SelectMany(p => p.Keys)) Assert.AreNotEqual(k, Loc.T(k), lang + " " + k);
            }
        }

        [Test]
        public void FramePoses_StartBelowTheCanvas_RestInTheTop240_LeaveUpwardAtTheSamePace()
        {
            using var main = new MainSceneFixture();
            var page = MainSceneFixture.Field<SimpleCutscene.IntroPage>(main.FlowField<SimpleCutscene>("story"), "introPage");
            const float half = 120;       // the frames are 640x240
            Assert.GreaterOrEqual(page.fromY - half, 360, "waiting: the frame's top edge is at or below the canvas bottom");
            Assert.GreaterOrEqual(page.restY - half, 0); Assert.LessOrEqual(page.restY + half, 240, "at rest: inside the top 240");
            Assert.LessOrEqual(page.exitY + half, 0, "gone: the frame's bottom edge is at or above the canvas top");
            Assert.AreEqual(page.fromY - page.restY, page.restY - page.exitY, "the frame leaving and the one coming move the same distance");
            Assert.Greater(page.slide, 0.5f); Assert.LessOrEqual(page.slide, 0.9f);
        }

        [Test]
        public void Timeline_IsPinned_AndPanelsRunInOrder()
        {
            using var main = new MainSceneFixture();
            var t = main.FlowField<SimpleCutscene>("story").IntroBeats();
            Assert.AreEqual(32.05f, t.PromptAt, 0.05f, "0.9 fade + 7 slides + 6 page fades + typing of nine lines + holds (2 x 0.8, 6 x 1.6, 2.4)");
            Assert.AreEqual(40.45f, t.Total, 0.05f, "plus the prompt at its longest (8) and the fade out (0.4)");
            for (int p = 1; p < t.PanelStart.Length; p++) Assert.Greater(t.PanelStart[p], t.PanelStart[p - 1]);
        }

        /// <summary>Every line in each language fits one line of the band, and the three lines of the last panel fit above the prompt.</summary>
        [TestCase(Loc.English)]
        [TestCase(Loc.Vietnamese)]
        public void BandText_FitsTheBand_InBothLanguages(string lang)
        {
            using var main = new MainSceneFixture();
            var story = main.FlowField<SimpleCutscene>("story");
            var band = MainSceneFixture.Field<Label[]>(story, "bandLines");
            var prompt = MainSceneFixture.Field<Label>(story, "prompt");
            Loc.Set(lang);
            var relabel = typeof(Label).GetMethod("Relabel", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (var l in band) relabel.Invoke(l, null);
            float width = band[0].main.rectTransform.sizeDelta.x;
            Assert.LessOrEqual(width, 640);
            foreach (var key in IntroPanels.All.SelectMany(p => p.Keys))
            {
                var l = band[0];
                l.Text = Loc.T(key); l.main.ForceMeshUpdate();
                TestContext.Out.WriteLine(lang + " " + key + " " + l.main.preferredWidth + " px x " + l.main.preferredHeight);
                Assert.LessOrEqual(l.main.preferredWidth, width, lang + " " + key + " would wrap in the band");
            }
            // the last panel: three lines, each in its own row, the third clear of the prompt and inside the band
            float bottom = 0;
            for (int i = 0; i < 3; i++)
            {
                var l = band[i];
                l.Text = Loc.T("story.intro." + (7 + i)); l.main.ForceMeshUpdate();
                float top = l.transform.position.y;
                bottom = top - l.main.preferredHeight;
                if (i < 2) Assert.LessOrEqual(l.main.preferredHeight, top - band[i + 1].transform.position.y, lang + " line " + i + " overlaps the next");
            }
            Assert.GreaterOrEqual(bottom, -180, "inside the canvas");
            Assert.GreaterOrEqual(bottom, prompt.transform.position.y - 0.5f, "above the prompt (its top is at " + prompt.transform.position.y + ")");
            Assert.LessOrEqual(band[0].transform.position.y, -60, "the first line starts in the band");
        }
    }
}
