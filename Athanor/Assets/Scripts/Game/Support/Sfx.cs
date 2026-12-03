using System;
using System.Collections.Generic;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>Sound-effect cue ids (the cue table in the sound plan). Call sites name a cue by constant, never a clip.</summary>
    public static class Cue
    {
        public const string UiClick = "ui.click", UiBack = "ui.back", UiToggle = "ui.toggle", UiOpen = "ui.open",
            BenchPlace = "bench.place", BenchRemove = "bench.remove", BenchRedraw = "bench.redraw", BenchIgnite = "bench.ignite",
            ReactPop = "react.pop", ReactCombo = "react.combo", ReactBig = "react.big", ReactPull = "react.pull",
            ReactFizzle = "react.fizzle", ReactHint = "react.hint", ReactSputter = "react.sputter",
            RackCollect = "rack.collect", DiscoverStinger = "discover.stinger",
            RunDescend = "run.descend", RunWin = "run.win", RunLose = "run.lose",
            GoalToast = "goal.toast", ChoicePick = "choice.pick",
            AmbDrip = "amb.drip", AmbBreath = "amb.breath", AmbRoot = "amb.root", AmbFlicker = "amb.flicker";

        /// <summary>Every cue id, once each.</summary>
        public static readonly string[] All =
        {
            UiClick, UiBack, UiToggle, UiOpen, BenchPlace, BenchRemove, BenchRedraw, BenchIgnite,
            ReactPop, ReactCombo, ReactBig, ReactPull, ReactFizzle, ReactHint, ReactSputter,
            RackCollect, DiscoverStinger, RunDescend, RunWin, RunLose, GoalToast, ChoicePick,
            AmbDrip, AmbBreath, AmbRoot, AmbFlicker,
        };
    }

    /// <summary>The volume curve shared by sound effects, beds and music.</summary>
    public static class Mix
    {
        /// <summary>Linear gain for a 0..10 volume setting: (v/10) squared, the setting clamped first.</summary>
        public static float Gain(int volume)
        {
            float v = Mathf.Clamp(volume, 0, 10) / 10f;
            return v * v;
        }
    }

    /// <summary>
    /// Pure sound-effect plan, same shape as <see cref="Haptics"/>: <see cref="Play"/> decides, <see cref="Sink"/> receives.
    /// The player subscribes through <see cref="Sink"/> too, so there is one path and tests read it without playing a clip.
    /// </summary>
    public static class Sfx
    {
        static readonly int[] Degrees = { 0, 2, 4, 7, 9 };

        /// <summary>The player's SFX setting, 0..10 (from Settings.sfx).</summary>
        public static int Volume = 8;
        /// <summary>Receives (cue, gain, pitch) for every cue that passes the plan.</summary>
        public static Action<string, float, float> Sink;

        /// <summary>Back to the declared defaults before the first scene (domain reload off).</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetStatics() { Volume = 8; Sink = null; }

        /// <summary>Pitch multiplier of the n-th link of a chain: one pentatonic step per link, capped at 16 semitones; a negative chain counts as 0.</summary>
        public static float ChainPitch(int chain)
        {
            if (chain < 0) chain = 0;
            int s = Mathf.Clamp(Degrees[chain % 5] + 12 * (chain / 5), 0, 16);
            return Mathf.Pow(2f, s / 12f);
        }

        /// <summary>Whether a cue plays at all: not while muted, not at volume 0.</summary>
        public static bool Plan(bool muted, int volume) => !muted && volume > 0;

        /// <summary>Request a cue. Dropped silently while muted or at volume 0; a cue never waits to play later.</summary>
        public static void Play(string cue, float pitch = 1f)
        {
            if (Plan(AudioMute.Muted, Volume)) Sink?.Invoke(cue, Mix.Gain(Volume), pitch);
        }
    }

    /// <summary>
    /// Decides which of a fixed number of voices a cue may use: a free one, else the oldest of the lowest priority when that
    /// is no higher than the request; the same cue inside its minimum gap is refused. Allocation-free after warm-up.
    /// </summary>
    public sealed class VoiceGate
    {
        readonly bool[] busy;
        readonly int[] priority;
        readonly float[] started;
        readonly Dictionary<string, float> last = new Dictionary<string, float>();

        /// <summary>A gate with <paramref name="maxVoices"/> voices (at least 1).</summary>
        public VoiceGate(int maxVoices)
        {
            int n = Math.Max(1, maxVoices);
            busy = new bool[n]; priority = new int[n]; started = new float[n];
        }

        /// <summary>Ask for a voice. True with the voice in <paramref name="slot"/>; false (slot -1) when refused.</summary>
        public bool TryAcquire(string cue, int priority, float minGap, float now, out int slot)
        {
            slot = -1;
            if (minGap > 0 && last.TryGetValue(cue, out float t) && now - t < minGap) return false;
            int pick = -1;
            for (int i = 0; i < busy.Length && pick < 0; i++) if (!busy[i]) pick = i;
            if (pick < 0)
            {
                for (int i = 0; i < busy.Length; i++)
                    if (pick < 0 || this.priority[i] < this.priority[pick]
                        || (this.priority[i] == this.priority[pick] && started[i] < started[pick])) pick = i;
                if (this.priority[pick] > priority) return false;
            }
            busy[pick] = true; this.priority[pick] = priority; started[pick] = now;
            last[cue] = now;
            slot = pick;
            return true;
        }

        /// <summary>The voice finished (or was cut); it is free again.</summary>
        public void Release(int slot) { if (slot >= 0 && slot < busy.Length) busy[slot] = false; }
    }
}
