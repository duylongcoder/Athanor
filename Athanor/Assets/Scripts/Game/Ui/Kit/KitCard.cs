using UnityEngine;

namespace Athanor.Game
{
    /// <summary>The face of a choice card: a lit window with the icon, name, what it does, and a strip with the rarity. The frame doubles when pointed at.</summary>
    public sealed class KitCard : KitTouch
    {
        [SerializeField] Label body, strip;
        [SerializeField] SpriteRenderer icon, glow, stripFace, frame, hoverFrame;
        [SerializeField] int iconY, nameY, nameStep, bodyGap;
        [SerializeField] Vector2 glowAlpha;

        /// <summary>Writes the card; rarity is a Rarities name. Call it again when the language changes.</summary>
        public void Show(string title, string text, string rarity, Sprite sprite) => Show(title, text, Wording.RarityWord(rarity), Art.Palette.kit.Rarity(rarity), sprite);

        /// <summary>The same for a card without a rarity (an aspect): the words of its strip, and its colour.</summary>
        public void Show(string title, string text, string stripWords, Color color, Sprite sprite)
        {
            Text.Text = title; body.Text = text; strip.Text = stripWords;
            Centre(icon, sprite, Size.x / 2, iconY, 2);
            glow.color = stripFace.color = frame.color = hoverFrame.color = color;
            Layout(); Look();
        }

        /// <summary>The text starts under the name, however many lines that takes.</summary>
        public override void Layout()
        {
            base.Layout();
            Wrap(Text, Size.x - 8); Wrap(body, Size.x - 16);
            Text.main.ForceMeshUpdate();
            int lines = Mathf.Max(1, Text.main.textInfo.lineCount);
            body.transform.localPosition = new Vector3(Size.x / 2, -(nameY + lines * nameStep + bodyGap - Ascent(body)), 0);
        }

        protected override void Look() { hoverFrame.enabled = Lit; glow.color = glow.color.Alpha(Lit ? glowAlpha.y : glowAlpha.x); }
    }
}
