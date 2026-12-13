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

        [TestCase(6)] [TestCase(9)] [TestCase(50)]
        public void View_DeeperThanFive_KeepsTheLast(int depth)
            => Assert.AreEqual(5, DepthLook.View(depth));

        [TestCase(0)] [TestCase(-1)]
        public void View_BelowOne_IsTheFirst(int depth) => Assert.AreEqual(1, DepthLook.View(depth));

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
        public void Scene_EachHalfOfTheRun_ShowsEverySceneOnce()
        {
            var all = Enumerable.Range(1, DepthLook.Scenes).ToArray();
            CollectionAssert.AreEqual(all, all.Select(DepthLook.Scene).ToArray());
            CollectionAssert.AreEquivalent(all, all.Select(d => DepthLook.Scene(d + DepthLook.Scenes)).ToArray());
            Assert.AreEqual(5, DepthLook.Scene(DepthLook.Depths), "the last depth: the seed");
        }

        [Test]
        public void Hue_OnlyTheSecondHalf_IsTurned_AndTheLastKeepsTheSeedsColours()
        {
            for (int d = 1; d <= DepthLook.Depths; d++) Assert.AreEqual(d > DepthLook.Scenes && d < DepthLook.Depths, DepthLook.Hue(d).On, "depth " + d);
        }
    }
}
