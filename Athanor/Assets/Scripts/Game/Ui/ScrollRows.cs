using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// The numbers of a hand-built scroll list (the Settings rows): how far it scrolls, the wheel step, the bar's thumb and how a row
    /// is clipped to the viewport. Plain maths on whole art px, no scene, so a test can drive it. Rows are cells of one height on a
    /// fixed pitch; y runs down.
    /// </summary>
    public static class ScrollRows
    {
        /// <summary>The farthest the list scrolls: its height (rows on the pitch plus the pad above the first row) less the viewport; 0 when it fits.</summary>
        public static int Max(int rows, int pitch, int pad, int viewH) => Mathf.Max(0, rows * pitch + pad - viewH);

        public static int Clamp(int scroll, int max) => Mathf.Clamp(scroll, 0, max);

        /// <summary>One wheel frame: <paramref name="wheelY"/> is the input's scroll.y (below 0 = wheel down = content moves up). Only the sign counts, so a trackpad burst is one step.</summary>
        public static int Wheel(int scroll, float wheelY, int step, int max) =>
            wheelY == 0 ? scroll : Clamp(scroll + (wheelY < 0 ? step : -step), max);

        /// <summary>The thumb's height on a track: the viewport's share of the content, at least <paramref name="min"/>.</summary>
        public static int ThumbH(int track, int viewH, int content, int min) => Mathf.Max(min, Mathf.RoundToInt(track * viewH / (float)content));

        /// <summary>The thumb's top below the track's top for this scroll (0 at the top, track - thumb at the end).</summary>
        public static int ThumbTop(int track, int thumb, int scroll, int max) => max <= 0 ? 0 : Mathf.RoundToInt((track - thumb) * scroll / (float)max);

        /// <summary>The part of a cell (top, height) that is inside the viewport; false when none of it is.</summary>
        public static bool Clip(float top, float h, float viewTop, float viewH, out float clipTop, out float clipH)
        {
            clipTop = Mathf.Max(top, viewTop);
            clipH = Mathf.Min(top + h, viewTop + viewH) - clipTop;
            return clipH > 0;
        }

        /// <summary>True when the whole cell is inside the viewport.</summary>
        public static bool Inside(float top, float h, float viewTop, float viewH) => top >= viewTop && top + h <= viewTop + viewH;
    }

    /// <summary>
    /// One press-and-move on a scroll list: the content follows the pointer 1:1 from where it was pressed, and once the pointer is
    /// <c>slop</c> art px away on either axis the press is a drag for good (a release then changes nothing).
    /// </summary>
    public sealed class ScrollDrag
    {
        float x0, y0; int s0;
        public bool Held { get; private set; }
        /// <summary>True from the move that passed the slop until the next press (a click handler asks it after the release).</summary>
        public bool Dragging { get; private set; }

        /// <summary>A press at art-space (x, y) while the list is at <paramref name="scroll"/>.</summary>
        public void Press(float x, float y, int scroll) { x0 = x; y0 = y; s0 = scroll; Held = true; Dragging = false; }

        /// <summary>The pointer is at art-space (x, y): the new scroll (it stays at the press's value until the slop is passed).</summary>
        public int Move(float x, float y, int slop, int max, int current)
        {
            if (!Held) return current;
            if (!Dragging && Mathf.Max(Mathf.Abs(x - x0), Mathf.Abs(y - y0)) >= slop) Dragging = true;
            return Dragging ? ScrollRows.Clamp(Mathf.RoundToInt(s0 + (y0 - y)), max) : current;
        }

        public void Release() => Held = false;
    }
}
