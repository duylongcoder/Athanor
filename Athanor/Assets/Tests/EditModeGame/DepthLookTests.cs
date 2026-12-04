using System.Linq;
using NUnit.Framework;

namespace Athanor.Game.Tests
{
    public class DepthLookTests
    {
        [TestCase(1, "depth.1.intro")]
        [TestCase(3, "depth.3.intro")]
        [TestCase(5, "depth.5.intro")]
        public void IntroKey_IsTheDepthsKey(int depth, string key) => Assert.AreEqual(key, DepthLook.IntroKey(depth));

        [TestCase(0)]
        [TestCase(6)]
        [TestCase(12)]
        public void IntroKey_NoneOutsideTheAuthoredDepths(int depth) => Assert.IsNull(DepthLook.IntroKey(depth));

        [TestCase(1, 1)] [TestCase(2, 2)] [TestCase(3, 3)] [TestCase(4, 4)] [TestCase(5, 5)]
        public void View_EachDepthHasItsOwn(int depth, int view) => Assert.AreEqual(view, DepthLook.View(depth));

        [TestCase(6)] [TestCase(9)] [TestCase(100)]
        public void View_DeeperThanFive_KeepsTheLast(int depth)
        {
            Assert.AreEqual(5, DepthLook.View(depth));
            Assert.AreEqual("window_d5", DepthLook.WindowSprite(depth));
        }

        [TestCase(0)] [TestCase(-1)]
        public void View_BelowOne_IsTheFirst(int depth) => Assert.AreEqual("window_d1", DepthLook.WindowSprite(depth));

        [Test]
        public void WindowSprite_AnyDepth_NamesTheArtSprite()
        {
            for (int d = 1; d <= DepthLook.Authored; d++) Assert.AreEqual("window_d" + d, DepthLook.WindowSprite(d));
        }

        [Test]
        public void ShowsRunIntro_OnlyDepthOneOfANormalRun_IsTrue()
        {
            Assert.IsTrue(DepthLook.ShowsRunIntro(1, false, false));
            Assert.IsFalse(DepthLook.ShowsRunIntro(1, true, false), "first-run tutorial");
            Assert.IsFalse(DepthLook.ShowsRunIntro(1, false, true), "How to play");
            Assert.IsFalse(DepthLook.ShowsRunIntro(1, true, true));
            for (int d = 2; d <= 7; d++) Assert.IsFalse(DepthLook.ShowsRunIntro(d, false, false), "later depths come by the descent: " + d);
            Assert.IsFalse(DepthLook.ShowsRunIntro(0, false, false));
        }

        [Test]
        public void ThemedWindow_OutsideANormalRun_IsFalse()
        {
            Assert.IsTrue(DepthLook.ThemedWindow(true, false, false));
            Assert.IsFalse(DepthLook.ThemedWindow(false, false, false), "title");
            Assert.IsFalse(DepthLook.ThemedWindow(true, true, false), "tutorial");
            Assert.IsFalse(DepthLook.ThemedWindow(true, false, true), "How to play");
        }

        static readonly int[] Seeds = Enumerable.Range(0, 50).Select(i => i * 7919 + 13).ToArray();

        [Test]
        public void WindowView_SameSeedAndDepth_SamePicture()
        {
            // pinned from the murmur3 finaliser of (seed, depth): a change to the hash changes which picture a run shows
            foreach (var (seed, depth, view) in new[] { (11, 1, 3), (11, 2, 2), (11, 3, 2), (22, 3, 2), (22, 4, 3), (7, 5, 2), (123, 9, 3) })
                Assert.AreEqual(view, DepthLook.WindowView(seed, depth), $"seed {seed} depth {depth}");
        }

        [Test]
        public void WindowView_AnyDepthUpTo120_IsOneToFive()
        {
            foreach (int s in Seeds.Concat(new[] { 0, -1, int.MinValue, int.MaxValue }))
                for (int d = 1; d <= 120; d++) Assert.That(DepthLook.WindowView(s, d), Is.InRange(1, 5), $"seed {s} depth {d}");
        }

        [Test]
        public void WindowView_OneDepthAcrossSeeds_ShowsAllFivePictures()
        {
            foreach (int d in new[] { 1, 2, 6 })
                CollectionAssert.AreEquivalent(new[] { 1, 2, 3, 4, 5 }, Seeds.Select(s => DepthLook.WindowView(s, d)).Distinct().ToArray(), "depth " + d);
        }

        [Test]
        public void WindowView_ConsecutiveDepths_MayShowTheSamePicture()
        {
            Assert.IsTrue(Seeds.Any(s => Enumerable.Range(1, 9).Any(d => DepthLook.WindowView(s, d) == DepthLook.WindowView(s, d + 1))));
        }

        [Test]
        public void WindowView_DifferentSeeds_GiveDifferentTenDepthSequences()
        {
            string Seq(int s) => string.Concat(Enumerable.Range(1, 10).Select(d => DepthLook.WindowView(s, d)));
            int distinct = Seeds.Select(Seq).Distinct().Count();
            Assert.GreaterOrEqual(distinct, 40, "distinct sequences of 50 seeds");
        }

        [Test]
        public void WindowView_TutorialAndSandbox_KeepTheNightSky()
        {
            // the picture is only asked for when ThemedWindow is true; outside a normal run the night sky stays
            Assert.IsFalse(DepthLook.ThemedWindow(true, true, false));
            Assert.IsFalse(DepthLook.ThemedWindow(true, false, true));
            Assert.IsFalse(DepthLook.ThemedWindow(false, false, false));
        }
    }
}
