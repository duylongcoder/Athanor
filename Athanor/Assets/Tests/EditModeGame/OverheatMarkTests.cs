using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>When the materials on the bench are marked as at risk.</summary>
    public class OverheatMarkTests
    {
        [Test]
        public void MayBlast_HotTile_UnlessItsChanceIsKnownToBeZero()
        {
            Assert.IsFalse(OverheatMark.MayBlast(default), "a cold tile");
            Assert.IsTrue(OverheatMark.MayBlast(new HeatMark { Hot = true }), "chances not known");
            Assert.IsTrue(OverheatMark.MayBlast(new HeatMark { Hot = true, Surge = 24, Blast = 18 }));
            Assert.IsFalse(OverheatMark.MayBlast(new HeatMark { Hot = true, Surge = 24, Blast = 0 }));
        }
    }
}
