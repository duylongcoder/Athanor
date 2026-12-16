using UnityEngine;

namespace Athanor.Game
{
    /// <summary>A bar that fills from the left in whole pixels and changes colour when it is full.</summary>
    public sealed class KitGauge : KitPart
    {
        [SerializeField] SpriteRenderer fill, shine;
        [SerializeField] Color fillColor, shineColor, fullColor, fullShine;
        [SerializeField] int inset;
        [SerializeField, Range(0, 1)] float value;

        /// <summary>How full it is, 0 to 1. Move it with Motion.Custom(gauge, from, to, seconds, (g, v) =&gt; g.Value = v).</summary>
        public float Value { get => value; set { this.value = Mathf.Clamp01(value); Draw(); } }

        /// <summary>Where the fill ends, in pixels from the part's left edge: the place for a spark.</summary>
        public int FillEnd => inset + Mathf.RoundToInt(value * (Size.x - 2 * inset));

        /// <summary>One colour for the fill, full or not (a goal's rarity).</summary>
        public void Paint(Color color) { fillColor = fullColor = color; Draw(); }

        public override void Layout() { base.Layout(); Draw(); }

        void Draw()
        {
            int w = FillEnd - inset, h = Size.y - 2 * inset;
            bool full = value >= 1;
            Fill(fill, inset, inset, w, h); fill.color = full ? fullColor : fillColor;
            if (shine != null) { Fill(shine, inset, inset, w, Mathf.Min(2, h)); shine.color = full ? fullShine : shineColor; }
        }
    }
}
