using Athanor.Game;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>The pure choices behind the Ignite's bigger look and its "target reached" beat.</summary>
    public class IgniteSequenceTests
    {
        [TestCase(2, 0, false)]   // a pair that starts a chain: the plain look
        [TestCase(2, 1, false)]   // second link
        [TestCase(2, 2, true)]    // third link
        [TestCase(3, 0, true)]    // a combo of three tiles
        [TestCase(4, 5, true)]
        public void IsBig_ForThreeTilesOrTheThirdLink(int size, int chain, bool expected) =>
            Assert.AreEqual(expected, IgniteSequence.IsBig(size, chain, 3, 2));

        [TestCase(2, 0, 30L, false, false, 1)]
        [TestCase(3, 0, 30L, false, false, 2)]    // a combo of three
        [TestCase(2, 2, 30L, false, false, 2)]    // the third link
        [TestCase(2, 0, 40L, false, false, 3)]    // two fifths of the target at once
        [TestCase(2, 0, 30L, true, false, 3)]     // a Surge
        [TestCase(2, 0, 0L, false, true, 3)]      // a Blast
        public void TierOf_FollowsTheSpecTable(int size, int chain, long potency, bool surge, bool blast, int tier) =>
            Assert.AreEqual(tier, IgniteSequence.TierOf(new Athanor.Gameplay.ReactionEvent { Tiles = new int[size], Potency = potency, Surge = surge, Exploded = blast }, chain, 100, 0.4f, 3, 2));

        [TestCase(90L, 100L, 100L, false, true)]    // lands exactly on the target
        [TestCase(90L, 150L, 100L, false, true)]    // overshoots
        [TestCase(100L, 120L, 100L, false, false)]  // already past it: only the first crossing counts
        [TestCase(10L, 99L, 100L, false, false)]    // still short
        [TestCase(90L, 150L, 100L, true, false)]    // the final depth has no target
        [TestCase(0L, 5L, 0L, false, false)]        // no target set
        public void CrossedTarget_OnlyOnTheFirstLandingAtOrOverTheTarget(long before, long after, long target, bool finalDepth, bool expected) =>
            Assert.AreEqual(expected, IgniteSequence.CrossedTarget(before, after, target, finalDepth));
    }
}
