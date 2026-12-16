using System;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>The seven panels of the opening story: the frame sprite (Art library id) and the Lang keys typed under it, in order (docs/ATHANOR.md section 8; the nine lines are word for word).</summary>
    public static class IntroPanels
    {
        public readonly struct Panel
        {
            public readonly string Frame;
            public readonly string[] Keys;
            public Panel(string frame, params string[] keys) { Frame = frame; Keys = keys; }
        }

        public static readonly Panel[] All =
        {
            new Panel("cellar_stair", "story.intro.1"),
            new Panel("intro_grown", "story.intro.2"),
            new Panel("intro_descent", "story.intro.3"),
            new Panel("intro_planting", "story.intro.4"),
            new Panel("intro_last_keeper", "story.intro.5"),
            new Panel("intro_bench", "story.intro.6"),
            new Panel("intro_brew", "story.intro.7", "story.intro.8", "story.intro.9"),
        };
    }

    /// <summary>
    /// When each panel of the intro starts, in seconds from the first fade in, from the serialized <see cref="SimpleCutscene.IntroPage"/>
    /// and the length of each line (typed at typeRate letters a second). Clicks only shorten the waits, so this is the longest run.
    /// </summary>
    public readonly struct IntroTimeline
    {
        /// <summary>Each panel: the page before fades its text out, the frames slide, the lines are typed with their holds.</summary>
        public readonly float[] PanelStart;
        /// <summary>The last line is held; "click to begin" appears.</summary>
        public readonly float PromptAt;
        /// <summary>The prompt waited its longest, and the fade to black is done.</summary>
        public readonly float Total;

        public IntroTimeline(SimpleCutscene.IntroPage page, float typeRate, Func<string, int> letters)
        {
            PanelStart = new float[IntroPanels.All.Length];
            float t = page.fadeIn;
            for (int p = 0; p < PanelStart.Length; p++)
            {
                PanelStart[p] = t;
                var keys = IntroPanels.All[p].Keys;
                if (p > 0) t += page.lineFade;
                t += page.slide;
                for (int i = 0; i < keys.Length; i++)
                {
                    t += Mathf.Ceil(letters(keys[i]) / typeRate * 60f) / 60f;
                    t += i < keys.Length - 1 ? page.hold : p == PanelStart.Length - 1 ? page.lastHold : page.finalHold;
                }
            }
            PromptAt = t;
            Total = t + page.promptHold + page.fadeOut;
        }
    }
}
