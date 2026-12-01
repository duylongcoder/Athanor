using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>
    /// The descent of Task 6b: the same total time as before, night before the new picture, and nothing left off-screen. The
    /// coroutine itself is not run here (EditMode has no frames); its beats are the timeline, its undo is RestoreFrame, and the
    /// live run is the PlayMode descent test.
    /// </summary>
    public sealed class DescentTimelineTests
    {
        static T Get<T>(SimpleCutscene s, string f) => MainSceneFixture.Field<T>(s, f);

        /// <summary>The total of the descent before 6b, rebuilt from the serialized timings: the leave, the name and the arrival each last as long as their longest tween.</summary>
        static float OldTotal(SimpleCutscene s, bool intro)
        {
            var b = Get<SimpleCutscene.DescentBanner>(s, "descentBanner"); var l = Get<SimpleCutscene.DescentLeave>(s, "descentLeave");
            var n = Get<SimpleCutscene.DescentName>(s, "descentName"); var a = Get<SimpleCutscene.DescentArrive>(s, "descentArrive");
            return b.rise + b.hold + Mathf.Max(l.fade, l.seconds) + Mathf.Max(n.fade, n.rise) + (intro ? n.introFade : 0) + n.hold + Mathf.Max(a.fade, a.runeFade, a.seconds);
        }

        [Test]
        public void Timeline_TotalDuration_IsTheOldOne()
        {
            using var main = new MainSceneFixture();
            var story = main.FlowField<SimpleCutscene>("story");
            Assert.AreEqual(OldTotal(story, true), story.Timeline(true).Total, 0.05f);
            Assert.AreEqual(OldTotal(story, false), story.Timeline(false).Total, 0.05f);
            Assert.AreEqual(6.15f, story.Timeline(true).Total, 0.05f, "the figure of the scene today: 0.3+0.9+0.9+0.45+0.3+2.4+0.9");
        }

        [Test]
        public void Timeline_NightAndPicture_NightComesFirstWithABeatBetween()
        {
            using var main = new MainSceneFixture();
            var t = main.FlowField<SimpleCutscene>("story").Timeline(true);
            Assert.Less(t.LeaveStart, t.NightAt);
            Assert.Less(t.NightAt, t.PictureAt);
            Assert.Less(t.PictureAt, t.ArriveStart);
            Assert.Less(t.ArriveStart, t.Total);
            Assert.GreaterOrEqual(t.PictureAt - t.NightAt, 0.3f, "the night sky must be seen for a moment before the new picture");
        }

        [Test]
        public void SlideAndClose_AtTheEnd_LeaveEverythingAtRest()
        {
            using var main = new MainSceneFixture();
            var story = main.FlowField<SimpleCutscene>("story");
            var rig = main.All<DepthRig>().Single();
            var root = MainSceneFixture.Field<Transform>(story, "root");
            var bench = MainSceneFixture.Field<GameObject>(story, "bench").GetComponent<BenchView>();
            story.BindRig(rig);
            var screen = main.All<ScreenFx>().Single();
            story.Bind(new FxRefs(screen, main.All<Sparks>().Single()));
            // the UI camera's slide is ScreenFx's (it rewrites the camera every LateUpdate), the picture and the root are moved by the cutscene
            Vector3[] Where() => new[] { (Vector3)screen.Slide, rig.worldDisplay.transform.position, root.position };
            var before = Where();
            story.SetSlide(400);
            CollectionAssert.AreNotEqual(before, Where(), "the slide must move the frame");
            Assert.AreEqual(-400f, screen.Slide.y, "the camera slide goes through ScreenFx");
            story.RestoreFrame();
            CollectionAssert.AreEqual(before, Where());
            // cut off in the middle (the run is abandoned): Close puts the frame and the tiles back
            story.SetSlide(217); story.HideTiles();
            Assert.IsFalse(bench.Tile(0).gameObject.activeSelf);
            story.Close();
            CollectionAssert.AreEqual(before, Where());
            for (int i = 0; i < Bench.TileCount; i++) Assert.IsTrue(bench.Tile(i).gameObject.activeSelf, "tile " + i);
        }
    }
}
