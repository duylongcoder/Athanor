using UnityEngine;

namespace Athanor.Game
{
    /// <summary>A tab over a paper page: the open one is paper and stands taller, the others are wood.</summary>
    public sealed class KitTab : KitTouch
    {
        [SerializeField] SpriteRenderer openFace, closedFace;
        [SerializeField] Color closedColor, hoverColor, openText, closedText;
        [SerializeField] bool open;

        /// <summary>Whether this tab's page is the one showing.</summary>
        public bool Open { get => open; set { open = value; Look(); } }

        protected override void Look()
        {
            openFace.enabled = open; closedFace.enabled = !open;
            closedFace.color = Lit ? hoverColor : closedColor;
            Text.Color = open ? openText : closedText;
            Text.shadow.enabled = !open;
        }
    }
}
