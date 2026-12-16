using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// A material's picture that opens its page: a cell of the journal's grid, or one picture of a recipe (no face until pointed at, no band).
    /// </summary>
    public sealed class JournalCell : MonoBehaviour
    {
        public SpriteRenderer face, band, icon;
        public Clickable click;
        [SerializeField] Color rest, lit;

        /// <summary>Shows a material: its picture (a silhouette until it is found) and, under it, its rarity's colour (clear: no band).</summary>
        public void Show(string id, bool known, Color silhouette, Color rarity)
        {
            icon.name = id;
            icon.sprite = Art.Lib.Sprite(id);
            icon.color = known ? Color.white : silhouette;
            band.color = rarity;
            Point(false);
        }

        /// <summary>Lights the cell while the pointer is on it.</summary>
        public void Point(bool on) => face.color = on ? lit : rest;
    }
}
