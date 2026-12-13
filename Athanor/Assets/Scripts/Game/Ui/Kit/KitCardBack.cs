using UnityEngine;

namespace Athanor.Game
{
    /// <summary>The back of a choice card: the sealed one, with its seal, name, promise and warning.</summary>
    public sealed class KitCardBack : KitTouch
    {
        [SerializeField] Label promise, warning;
        [SerializeField] SpriteRenderer glow;
        [SerializeField] Vector2 glowAlpha;

        /// <summary>Writes the back. Call it again when the language changes.</summary>
        public void Show(string title, string promiseText, string warningText) { Text.Text = title; promise.Text = promiseText; warning.Text = warningText; }

        public override void Layout() { base.Layout(); Wrap(promise, Size.x - 14); Wrap(warning, Size.x - 14); }

        protected override void Look() => glow.color = glow.color.Alpha(Lit ? glowAlpha.y : glowAlpha.x);
    }
}
