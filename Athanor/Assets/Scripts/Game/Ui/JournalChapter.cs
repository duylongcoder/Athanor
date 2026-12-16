using UnityEngine;

namespace Athanor.Game
{
    /// <summary>An ending chapter of a seed: a numbered box in its rarity's colour, and in the seeds page's list its first words. Empty until found.</summary>
    public sealed class JournalChapter : MonoBehaviour
    {
        public SpriteRenderer face, shine;
        public Label number, text;
        public Clickable click;
        [SerializeField] Color rest, lit;

        /// <summary>Shows chapter n, found or not; words is its line in the list ("…" while it is missing).</summary>
        public void Show(int n, bool found, Color color, string words)
        {
            face.color = color;
            shine.enabled = found;
            number.Text = found ? n.ToString() : "";
            click.enabled = found;
            if (text != null) text.Text = words;
            Point(false);
        }

        /// <summary>Darkens the line while the pointer is on it.</summary>
        public void Point(bool on) { if (text != null) text.Color = on ? lit : click.enabled ? rest : Art.Palette.kit.paperCaption; }
    }
}
