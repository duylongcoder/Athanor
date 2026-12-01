using Athanor.Game;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>The Settings scroll list's maths (design/ux/settings-scroll.md section 1): range, wheel, drag, bar and clipping.</summary>
    public class ScrollRowsTests
    {
        const int Pitch = 28, Pad = 2, View = 86, Slop = 4, Step = 14;

        [TestCase(1, 0), TestCase(3, 0), TestCase(4, 28), TestCase(5, 56), TestCase(6, 84)]
        public void Max_IsTwentyEightPerRowPastThree(int rows, int max) => Assert.AreEqual(max, ScrollRows.Max(rows, Pitch, Pad, View));

        [Test]
        public void Wheel_MovesHalfARow_ByTheSignOnly_AndStopsAtBothEnds()
        {
            Assert.AreEqual(14, ScrollRows.Wheel(0, -1, Step, 28), "wheel down: content up");
            Assert.AreEqual(14, ScrollRows.Wheel(0, -120, Step, 28), "a big delta is still one step");
            Assert.AreEqual(28, ScrollRows.Wheel(14, -0.01f, Step, 28));
            Assert.AreEqual(28, ScrollRows.Wheel(28, -1, Step, 28), "hard stop at the end");
            Assert.AreEqual(0, ScrollRows.Wheel(0, 1, Step, 28), "hard stop at the top");
            Assert.AreEqual(14, ScrollRows.Wheel(28, 5, Step, 28));
            Assert.AreEqual(7, ScrollRows.Wheel(7, 0, Step, 28), "no wheel, no move");
            Assert.AreEqual(0, ScrollRows.Wheel(0, -1, Step, 0), "three rows or fewer: ignored");
        }

        [TestCase(4, 62), TestCase(5, 50), TestCase(6, 41)]
        public void Thumb_Height_ByRowCount(int rows, int thumb) => Assert.AreEqual(thumb, ScrollRows.ThumbH(82, View, rows * Pitch + Pad, 8));

        [Test]
        public void Thumb_NeverShorterThanTheMinimum_AndTravelsTheTrack()
        {
            Assert.AreEqual(8, ScrollRows.ThumbH(82, View, 2000, 8));
            Assert.AreEqual(0, ScrollRows.ThumbTop(82, 62, 0, 28));
            Assert.AreEqual(20, ScrollRows.ThumbTop(82, 62, 28, 28), "129 + 20 = 149, the spec's end position");
            Assert.AreEqual(0, ScrollRows.ThumbTop(82, 62, 0, 0));
        }

        [Test]
        public void Drag_FollowsThePointer_FromThePress_AndClamps()
        {
            var d = new ScrollDrag(); d.Press(300, 150, 14);
            Assert.AreEqual(14, d.Move(300, 148, Slop, 28, 14), "2 px: under the slop, nothing moves");
            Assert.IsFalse(d.Dragging);
            Assert.AreEqual(14 + 10, d.Move(302, 140, Slop, 28, 14), "10 px up: content up 10, no jump at the threshold");
            Assert.AreEqual(28, d.Move(300, 100, Slop, 28, 24), "clamped at the end");
            Assert.AreEqual(0, d.Move(300, 250, Slop, 28, 28), "clamped at the top");
            Assert.IsTrue(d.Dragging);
        }

        [Test]
        public void Drag_StaysADrag_OnceTheSlopIsPassed_EvenWhenThePointerComesBack()
        {
            var d = new ScrollDrag(); d.Press(300, 150, 0);
            d.Move(300, 146, Slop, 28, 0);
            Assert.IsTrue(d.Dragging, "4 px is a drag");
            d.Move(300, 150, Slop, 28, 4); d.Release();
            Assert.IsTrue(d.Dragging, "a click handler asked after the release still sees it");
            d.Press(300, 150, 0);
            Assert.IsFalse(d.Dragging, "the next press starts clean");
        }

        [Test]
        public void Drag_ThreePx_IsStillATap()
        {
            var d = new ScrollDrag(); d.Press(300, 150, 0);
            d.Move(303, 152, Slop, 28, 0); Assert.IsFalse(d.Dragging);
            d.Move(300, 147, Slop, 28, 0); Assert.IsFalse(d.Dragging, "3 px up is under the slop");
            d.Move(296, 150, Slop, 28, 0); Assert.IsTrue(d.Dragging, "4 px sideways counts too");
        }

        [Test]
        public void Clip_IsTheCellInsideTheViewport_AndNothingWhenOutside()
        {
            // viewport 52..138 (rel); cells 26 high on a pitch of 28 from 54
            Assert.IsTrue(ScrollRows.Clip(54, 26, 52, 86, out var top, out var h)); Assert.AreEqual((54f, 26f), (top, h));
            Assert.IsTrue(ScrollRows.Clip(138 - 10, 26, 52, 86, out top, out h)); Assert.AreEqual((128f, 10f), (top, h), "the bottom row, 10 px in");
            Assert.IsTrue(ScrollRows.Clip(40, 26, 52, 86, out top, out h)); Assert.AreEqual((52f, 14f), (top, h), "scrolled past the top, 14 px left");
            Assert.IsFalse(ScrollRows.Clip(138, 26, 52, 86, out _, out _), "wholly below");
            Assert.IsFalse(ScrollRows.Clip(26, 26, 52, 86, out _, out _), "wholly above");
        }

        [Test]
        public void Inside_PartialCell_OnlyForAWholeCell()
        {
            Assert.IsTrue(ScrollRows.Inside(54, 26, 52, 86)); Assert.IsTrue(ScrollRows.Inside(110, 26, 52, 86));
            Assert.IsFalse(ScrollRows.Inside(138 - 10, 26, 52, 86)); Assert.IsFalse(ScrollRows.Inside(40, 26, 52, 86));
        }
    }
}
