using UnityEngine;

namespace Athanor.Game
{
    /// <summary>A wide wood button with its words on the left and an optional quiet detail on the right ("Journal   17/88", an event's option).</summary>
    public sealed class KitRow : KitPart
    {
        [SerializeField] UiButton button;
        [SerializeField] Label detail;

        /// <summary>The button itself: Clicked, Disabled, ClickCue, Text.</summary>
        public UiButton Button => button;
        /// <summary>The quiet text at the right end; empty by default.</summary>
        public Label Detail => detail;
    }
}
