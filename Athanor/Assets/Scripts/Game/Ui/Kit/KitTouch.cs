using System;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>A kit part that can be pointed at and clicked (tab, link, slot, card). Buttons are UiButton.</summary>
    public abstract class KitTouch : KitPart
    {
        /// <summary>The cue a click plays (null or empty: none).</summary>
        public string ClickCue { get; set; } = Cue.UiClick;
        /// <summary>Raised on a click.</summary>
        public event Action Clicked;
        /// <summary>Raised with true when the pointer comes onto the part and false when it leaves (tooltips).</summary>
        public event Action<bool> Hovered;

        /// <summary>The pointer is on it and a click would do something: only then does it light up.</summary>
        protected bool Lit { get; private set; }

        void Awake() => Bind();

        /// <summary>Hooks the part's Clickable to it. Safe to call more than once; a view under a hidden root calls it from its own Bind.</summary>
        public void Bind()
        {
            var c = GetComponent<Clickable>();
            c.onClick = () => { if (Clicked == null) return; if (!string.IsNullOrEmpty(ClickCue)) Sfx.Play(ClickCue); Clicked(); };
            c.onEnter = () => Point(true);
            c.onExit = () => Point(false);
            Look();
        }

        void Point(bool on) { Lit = on && Clicked != null; Look(); Hovered?.Invoke(on); }

        protected override void OnDisable() { base.OnDisable(); Lit = false; Look(); }

        /// <summary>Shows the part's state: pointed at or not, chosen or not.</summary>
        protected abstract void Look();
    }
}
