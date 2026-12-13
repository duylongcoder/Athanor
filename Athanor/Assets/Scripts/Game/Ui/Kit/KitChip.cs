using UnityEngine;

namespace Athanor.Game
{
    /// <summary>A small filled badge as wide as its words: a rarity, a kind, a reward, an event's type.</summary>
    public sealed class KitChip : KitPart
    {
        [SerializeField] SpriteRenderer face;

        /// <summary>Writes the badge and fits it to the words.</summary>
        public void Show(string words, Color faceColor, Color textColor)
        {
            face.color = faceColor; Text.Color = textColor; Text.Text = words;
            GetComponent<KitFit>().Fit();
        }
    }
}
