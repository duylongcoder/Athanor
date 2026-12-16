using System;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>One music or bed track: the clip, its loudness relative to the others, and whether it loops (the intro and ending do not).</summary>
    [Serializable]
    public struct LoopTrack
    {
        /// <summary>The track id (<see cref="Track"/>).</summary>
        public string id;
        /// <summary>The clip under Audio/Music or Audio/Ambience.</summary>
        public AudioClip clip;
        /// <summary>0..1, multiplied into the level and the volume setting.</summary>
        public float volume;
        /// <summary>False for one-shots.</summary>
        public bool loop;
    }

    /// <summary>
    /// One loop layer (music or bed) on two sources: the active one fades toward the cue's level, the outgoing one toward 0, so a change is
    /// always a crossfade. Fades run on the dt it is given (unscaled time in Update), so pausing ducks instead of freezing.
    /// Nothing starts before the first gesture (<see cref="Resume"/>): the browser would refuse it anyway.
    /// </summary>
    public sealed class LoopPlayer : MonoBehaviour
    {
        [SerializeField] LoopTrack[] tracks = new LoopTrack[0];

        /// <summary>The volume setting, 0..10 (Settings.music or Settings.ambience); null counts as 10.</summary>
        public Func<int> Volume;

        AudioSource[] src;
        readonly float[] gain = new float[2];
        readonly float[] trackVolume = new float[2];
        readonly string[] id = new string[2];
        readonly bool[] playing = new bool[2];   // started by us and not stopped by us (a one-shot that ended on its own stays true)
        int active;
        float level, fade;
        bool unlocked;

        /// <summary>The target track, null when silent.</summary>
        public string Track { get; private set; }
        /// <summary>Sum of both sources' gains right now.</summary>
        public float Output => gain[0] + gain[1];
        /// <summary>How many times a source was started (tests read it).</summary>
        public int Plays { get; private set; }
        /// <summary>How many cues were applied (tests read it).</summary>
        public int Applied { get; private set; }

        /// <summary>Replaces the track table (the builder and tests).</summary>
        public void SetTracks(LoopTrack[] table) => tracks = table;

        /// <summary>Gain of the source playing <paramref name="trackId"/>, 0 when none does.</summary>
        public float GainOf(string trackId) => id[0] == trackId ? gain[0] : id[1] == trackId ? gain[1] : 0f;

        /// <summary>Go to a cue: a new track crossfades in over <c>cue.Fade</c>, the same track only changes level, null fades to silence. An unknown id changes nothing.</summary>
        public void Apply(LoopCue cue)
        {
            Applied++;
            level = cue.Level; fade = cue.Fade;
            if (cue.Track == Track) return;
            if (cue.Track != null)
            {
                int k = Array.FindIndex(tracks, t => t.id == cue.Track);
                if (k < 0) return;
                Build();
                int next = 1 - active;
                gain[next] = 0f; src[next].Stop(); playing[next] = false;      // a still-fading third track is cut: two sources only
                src[next].clip = tracks[k].clip; src[next].loop = tracks[k].loop;
                trackVolume[next] = tracks[k].volume; id[next] = cue.Track;
                active = next;
                if (unlocked) Begin(next);
            }
            Track = cue.Track;
        }

        /// <summary>Move the fades by <paramref name="dt"/> seconds (the caller passes unscaled time).</summary>
        public void Tick(float dt)
        {
            if (src == null) return;
            float master = Mix.LoopGain(Volume != null ? Volume() : 10);
            for (int i = 0; i < 2; i++)
            {
                float target = i == active && Track != null ? level * master * trackVolume[i] : 0f;
                gain[i] = Fade.Step(gain[i], target, fade, dt);
                if (gain[i] <= 0f && target <= 0f && playing[i]) { src[i].Stop(); playing[i] = false; }
                else if (target > 0f && unlocked && !playing[i] && src[i].loop) Begin(i);   // the volume came back up after a stop at 0
                src[i].volume = gain[i];
            }
        }

        /// <summary>The first gesture arrived: start the active source if it should be playing. Safe to call every click.</summary>
        public void Resume()
        {
            if (unlocked) return;
            unlocked = true;
            if (Track != null) Begin(active);
        }

        void Update() => Tick(Time.unscaledDeltaTime);

        void Begin(int i) { src[i].volume = gain[i]; src[i].Play(); playing[i] = true; Plays++; }

        void Build()
        {
            if (src != null) return;
            src = new AudioSource[2];
            for (int i = 0; i < 2; i++)
            {
                src[i] = gameObject.AddComponent<AudioSource>();
                src[i].playOnAwake = false; src[i].spatialBlend = 0f; src[i].volume = 0f;
            }
        }
    }
}
