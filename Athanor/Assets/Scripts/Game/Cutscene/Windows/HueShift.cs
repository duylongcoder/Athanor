using UnityEngine;

namespace Athanor.Game
{
    /// <summary>Turns colours around the colour wheel and keeps their brightness: the CSS hue-rotate the mock gives depths 26 to 50.</summary>
    public readonly struct HueShift
    {
        /// <summary>False for a turn of 0: nothing to do.</summary>
        public readonly bool On;
        readonly float rr, rg, rb, gr, gg, gb, br, bg, bb;

        public HueShift(float degrees)
        {
            On = degrees != 0;
            float c = Mathf.Cos(degrees * Mathf.Deg2Rad), s = Mathf.Sin(degrees * Mathf.Deg2Rad);
            rr = 0.213f + c * 0.787f - s * 0.213f; rg = 0.715f - c * 0.715f - s * 0.715f; rb = 0.072f - c * 0.072f + s * 0.928f;
            gr = 0.213f - c * 0.213f + s * 0.143f; gg = 0.715f + c * 0.285f + s * 0.14f; gb = 0.072f - c * 0.072f - s * 0.283f;
            br = 0.213f - c * 0.213f - s * 0.787f; bg = 0.715f - c * 0.715f + s * 0.715f; bb = 0.072f + c * 0.928f + s * 0.072f;
        }

        public Color32 Apply(Color32 p) => new Color32(
            Channel(p.r * rr + p.g * rg + p.b * rb), Channel(p.r * gr + p.g * gg + p.b * gb), Channel(p.r * br + p.g * bg + p.b * bb), p.a);

        static byte Channel(float v) => (byte)Mathf.Clamp(v + 0.5f, 0, 255);
    }
}
