using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>What one loop layer (music or bed) should do: which track, how loud (before the volume setting), fade length.</summary>
    public readonly struct LoopCue
    {
        /// <summary>Track id, or null for silence.</summary>
        public readonly string Track;
        /// <summary>0..1, multiplied by the volume setting at play time.</summary>
        public readonly float Level;
        /// <summary>Seconds to fade to this cue.</summary>
        public readonly float Fade;

        /// <summary>A cue for <paramref name="track"/> at <paramref name="level"/>, reached over <paramref name="fade"/> seconds.</summary>
        public LoopCue(string track, float level, float fade) { Track = track; Level = level; Fade = fade; }

        /// <summary>Silence with no fade.</summary>
        public static readonly LoopCue None = new LoopCue(null, 0f, 0f);
    }

    /// <summary>Music and bed track ids (the files in Audio/Music and Audio/Ambience).</summary>
    public static class Track
    {
        public const string MusicTitle = "music.title", MusicIntro = "music.intro", MusicEnding = "music.ending";

        /// <summary>The music of a group of depths (1..5, <see cref="SoundPlan.Group"/>). Group 5 has no track of its own yet: it keeps the lowest drone, depth4.</summary>
        public static string MusicDepth(int group) => "music.depth" + Mathf.Min(group, 4);

        /// <summary>The bed of a group of depths.</summary>
        public static string Bed(int group) => "amb.bed" + group;

        /// <summary>All 7 music and 5 bed ids.</summary>
        public static readonly string[] All =
        {
            MusicTitle, MusicIntro, "music.depth1", "music.depth2", "music.depth3", "music.depth4", MusicEnding,
            "amb.bed1", "amb.bed2", "amb.bed3", "amb.bed4", "amb.bed5",
        };
    }

    /// <summary>The music and bed rules (the "Mix rules" table of the sound plan). Pure: state in, <see cref="LoopCue"/> out.</summary>
    public static class SoundPlan
    {
        const float Journal = 0.6f, PausedDuck = 0.35f, CutsceneMusic = 0.25f, CutsceneBed = 0.5f;
        const float MusicFade = 2f, BedFade = 3f, DescentMusicFade = 1f, RunOverFade = 1.5f;
        const int IntroSilentScene = 5;      // the intro music drops out on entering this scene (1-based) and returns on the next
        const float IntroOutFade = 0.35f, IntroBackFade = 1.8f;

        /// <summary>Which of the five groups of ten depths (1..5) a depth belongs to: each has its own music, bed and spot sounds.</summary>
        public static int Group(int depth) => (Mathf.Clamp(depth, 1, DepthLook.Depths) - 1) / 10 + 1;

        /// <summary>
        /// The music for a screen. <paramref name="depth"/> is the current (on Descent, the new) depth.
        /// <paramref name="introScene"/> (1..7, 0 before the first) matters only in the Intro: scene 5 is silent, scene 6 brings the music back.
        /// </summary>
        public static LoopCue Music(FlowState state, int depth, bool inRun, bool paused, bool cutscene, int introScene = 0)
        {
            int v = Group(depth);
            LoopCue c;
            switch (state)
            {
                case FlowState.Title: c = new LoopCue(Track.MusicTitle, 1f, MusicFade); break;
                case FlowState.Intro:
                    c = introScene == IntroSilentScene ? new LoopCue(Track.MusicIntro, 0f, IntroOutFade)
                      : introScene > IntroSilentScene ? new LoopCue(Track.MusicIntro, 1f, IntroBackFade)
                      : new LoopCue(Track.MusicIntro, 1f, MusicFade);
                    break;
                case FlowState.Bench: case FlowState.Resolving: case FlowState.CatalystChoice:
                case FlowState.AspectChoice: case FlowState.Event: case FlowState.SeedChoice:
                    c = new LoopCue(Track.MusicDepth(v), 1f, MusicFade); break;
                case FlowState.Journal: case FlowState.Goals:
                    c = new LoopCue(inRun ? Track.MusicDepth(v) : Track.MusicTitle, Journal, MusicFade); break;
                case FlowState.Descent: c = new LoopCue(null, 0f, DescentMusicFade); break;
                case FlowState.Ending: c = new LoopCue(Track.MusicEnding, 1f, MusicFade); break;
                case FlowState.RunOver: c = new LoopCue(null, 0f, RunOverFade); break;
                default: c = new LoopCue(null, 0f, MusicFade); break;
            }
            return Duck(c, paused, cutscene ? CutsceneMusic : 1f);
        }

        /// <summary>The bed for a screen; only in a run (the Journal and Goals opened from Title have none).</summary>
        public static LoopCue Bed(FlowState state, int depth, bool inRun, bool paused, bool cutscene)
        {
            string bed = Track.Bed(Group(depth));
            LoopCue c;
            switch (state)
            {
                case FlowState.Bench: case FlowState.Resolving: case FlowState.CatalystChoice:
                case FlowState.AspectChoice: case FlowState.Event: case FlowState.SeedChoice: case FlowState.Descent:
                    c = new LoopCue(bed, 1f, BedFade); break;
                case FlowState.Journal: case FlowState.Goals:
                    c = new LoopCue(inRun ? bed : null, inRun ? Journal : 0f, BedFade); break;
                default: c = new LoopCue(null, 0f, BedFade); break;
            }
            return Duck(c, paused, cutscene ? CutsceneBed : 1f);
        }

        static LoopCue Duck(LoopCue c, bool paused, float cutscene) =>
            c.Track == null ? c : new LoopCue(c.Track, c.Level * (paused ? PausedDuck : 1f) * cutscene, c.Fade);
    }

    /// <summary>The fade step used by both loop layers; runs on unscaled time at the call site.</summary>
    public static class Fade
    {
        /// <summary>Move <paramref name="current"/> linearly toward <paramref name="target"/> by dt/seconds, never past it; seconds &lt;= 0 snaps.</summary>
        public static float Step(float current, float target, float seconds, float dt) =>
            seconds <= 0f ? target : Mathf.MoveTowards(current, target, dt / seconds);
    }
}
