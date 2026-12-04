using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// One cell of the journal's grid: the material's icon with its click. No star: a starter has no rarity, and the page's title band names it.
    /// </summary>
    public sealed class JournalCell : MonoBehaviour
    {
        public SpriteRenderer icon;
        public Clickable click;
    }
}
