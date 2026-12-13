using UnityEngine;

namespace Athanor.Game
{
    /// <summary>A text link: it turns gold and gets a line under it when pointed at. KitFit keeps its click area on the text.</summary>
    public sealed class KitLink : KitTouch
    {
        [SerializeField] SpriteRenderer underline;
        [SerializeField] Color normal, hover;

        protected override void Look() { Text.Color = Lit ? hover : normal; underline.enabled = Lit; }
    }
}
