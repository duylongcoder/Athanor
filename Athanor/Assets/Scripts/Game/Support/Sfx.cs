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
            ReactThump = "react.thump", ReactFizzle = "react.fizzle", ReactHint = "react.hint", ReactSputter = "react.sputter",
            RackCollect = "rack.collect", DiscoverStinger = "discover.stinger",
            RunDescend = "run.descend", RunWin = "run.win", RunLose = "run.lose",
            GoalToast = "goal.toast", ChoicePick = "choice.pick",
            AmbDrip = "amb.drip", AmbBreath = "amb.breath", AmbRoot = "amb.root", AmbFlicker = "amb.flicker";

        /// <summary>Cues without a clip of their own: several clips played together (<see cref="Blends"/>), so they cost no download.</summary>
        public const string Surge = "surge", Blast = "blast", TargetMet = "target.met", ScoreTick = "score.tick",
            SeedCrack = "seed.crack", SeedPlant = "seed.plant", CardFlip = "card.flip", CardAsh = "card.ash";

        /// <summary>What each of those plays: the clip's cue, its gain and its pitch.</summary>
        public static readonly IReadOnlyDictionary<string, (string cue, float gain, float pitch)[]> Blends = new Dictionary<string, (string, float, float)[]>
        {
            { Surge, new[] { (ReactBig, 0.9f, 1.12f), (ReactThump, 0.9f, 1f), (GoalToast, 1f, 1f) } },
            { Blast, new[] { (ReactBig, 1f, 0.7f), (ReactFizzle, 1f, 0.7f), (ReactThump, 1f, 0.7f), (RunLose, 0.45f, 1.25f) } },
            { TargetMet, new[] { (RunWin, 0.67f, 1f), (ReactThump, 0.6f, 1f) } },
            { ScoreTick, new[] { (RackCollect, 0.4f, 1.2f) } },
            { SeedCrack, new[] { (BenchPlace, 1f, 0.55f), (ReactSputter, 1f, 1.4f), (ReactThump, 0.7f, 1.3f) } },
            { SeedPlant, new[] { (BenchPlace, 0.8f, 0.5f), (AmbRoot, 0.8f, 1f), (ReactHint, 1f, 0.5f) } },
            { CardFlip, new[] { (UiOpen, 1f, 0.8f), (BenchPlace, 0.6f, 1.3f) } },
            { CardAsh, new[] { (ReactFizzle, 1f, 0.75f), (ReactSputter, 0.7f, 0.6f) } },
        };

        /// <summary>Every cue id with a clip, once each.</summary>
        public static readonly string[] All =
        {
            UiClick, UiBack, UiToggle, UiOpen, BenchPlace, BenchRemove, BenchRedraw, BenchIgnite,
            ReactPop, ReactCombo, ReactBig, ReactPull, ReactThump, ReactFizzle, ReactHint, ReactSputter,
            RackCollect, DiscoverStinger, RunDescend, RunWin, RunLose, GoalToast, ChoicePick,
            AmbDrip, AmbBreath, AmbRoot, AmbFlicker,
        };
    }

    /// <summary>The volume curves: one for sound effects, one for beds and music.</summary>
    public static class Mix
    {
        /// <summary>Linear gain for a 0..10 volume setting: (v/10) squared, the setting clamped first.</summary>
        public static float Gain(int volume)
        {
            float v = Mathf.Clamp(volume, 0, 10) / 10f;
            return v * v;
        }

        /// <summary>Linear gain of the loops (music, beds) and the room's spot sounds: v/10, so the default settings leave the quiet tracks loud enough to hear.</summary>
        public static float LoopGain(int volume) => Mathf.Clamp(volume, 0, 10) / 10f;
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
        /// <summary>The player's ambience setting, 0..10 (from Settings.ambience): the level of the room's spot sounds, the "amb." cues.</summary>
        public static int Ambience = 6;
        /// <summary>Receives (cue, gain, pitch) for every cue that passes the plan.</summary>
        public static Action<string, float, float> Sink;

        /// <summary>Back to the declared defaults before the first scene (domain reload off).</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetStatics() { Volume = 8; Ambience = 6; Sink = null; }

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
            bool room = cue.StartsWith("amb.", StringComparison.Ordinal);
            if (!Plan(AudioMute.Muted, room ? Ambience : Volume)) return;
            float gain = room ? Mix.LoopGain(Ambience) : Mix.Gain(Volume);
            if (!Cue.Blends.TryGetValue(cue, out var layers)) { Sink?.Invoke(cue, gain, pitch); return; }
            foreach (var l in layers) Sink?.Invoke(l.cue, gain * l.gain, pitch * l.pitch);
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
