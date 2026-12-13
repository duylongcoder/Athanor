using UnityEngine;

namespace Athanor.Game
{
    /// <summary>A dark square that holds one icon, with a one-pixel frame in the colour of what it holds (catalysts, aspects, materials).</summary>
    public sealed class KitSlot : KitTouch
    {
        [SerializeField] SpriteRenderer icon, frame;
        [SerializeField] Color emptyFrame, hoverFrame;
        [SerializeField] Color held;
        [SerializeField] int scale = 1;

        /// <summary>Puts an icon in, framed in a colour (Art.Palette.kit.Rarity(..)).</summary>
        public void Show(Sprite sprite, Color frameColor, int iconScale = 1)
        {
            icon.sprite = sprite; held = frameColor; scale = iconScale;
            Layout(); Look();
        }

        /// <summary>Takes the icon out.</summary>
        public void Clear() => Show(null, emptyFrame);

        public override void Layout() { base.Layout(); Centre(icon, icon.sprite, Size.x / 2, Size.y / 2, scale); }

        protected override void Look() => frame.color = Lit ? hoverFrame : icon.sprite != null ? held : emptyFrame;
    }
}
