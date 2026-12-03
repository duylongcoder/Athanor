using System;
using System.Collections.Generic;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>One row of the cue table: the clip and its runtime values (baked from tools/sound/cues.json).</summary>
    [Serializable]
    public struct SfxCueData
    {
        /// <summary>The cue id (<see cref="Cue"/>).</summary>
        public string id;
        /// <summary>The clip, <c>Audio/Sfx/&lt;id&gt;.wav</c>.</summary>
        public AudioClip clip;
        /// <summary>Relative loudness 0..1 (every clip has the same peak).</summary>
        public float volume;
        /// <summary>Random pitch spread, plus or minus this fraction.</summary>
        public float pitchJitter;
        /// <summary>Seconds before the same cue may play again.</summary>
        public float minGap;
        /// <summary>Higher is stolen last when all voices are busy.</summary>
        public int priority;
    }

    /// <summary>
    /// Plays the cues <see cref="Sfx"/> lets through, on a pool of sources. Not affected by Time.timeScale; AudioMute silences
    /// it through AudioListener.pause. A cue asked for before the browser allows sound is simply played by the engine later or not at all.
    /// </summary>
    public sealed class SfxPlayer : MonoBehaviour
    {
        [SerializeField] SfxCueData[] cues = new SfxCueData[0];
        [SerializeField] int voices = 8;

        AudioSource[] sources;
        VoiceGate gate;
        readonly Dictionary<string, int> index = new Dictionary<string, int>();

        /// <summary>How many cues got a voice (tests read it instead of listening).</summary>
        public int Played { get; private set; }

        /// <summary>Replaces the cue table (the builder and tests; the scene serializes <c>cues</c>).</summary>
        public void SetCues(SfxCueData[] table) { cues = table; index.Clear(); }

        void OnEnable() => Sfx.Sink += Handle;
        void OnDisable() => Sfx.Sink -= Handle;

        /// <summary>The <see cref="Sfx.Sink"/> subscriber: find the cue, ask the gate for a voice, play. Unknown cues are ignored.</summary>
        public void Handle(string cue, float gain, float pitch)
        {
            if (cues == null || !Find(cue, out var d) || d.clip == null) return;
            if (sources == null) Build();
            for (int i = 0; i < sources.Length; i++) if (!sources[i].isPlaying) gate.Release(i);
            if (!gate.TryAcquire(cue, d.priority, d.minGap, Time.unscaledTime, out int slot)) return;
            var s = sources[slot];
            s.Stop();
            s.clip = d.clip;
            s.volume = Mathf.Clamp01(gain * d.volume);
            s.pitch = pitch * (1f + UnityEngine.Random.Range(-d.pitchJitter, d.pitchJitter));
            s.Play();
            Played++;
        }

        bool Find(string cue, out SfxCueData d)
        {
            if (index.Count == 0) for (int i = 0; i < cues.Length; i++) index[cues[i].id] = i;
            if (cue != null && index.TryGetValue(cue, out int k)) { d = cues[k]; return true; }
            d = default; return false;
        }

        void Build()
        {
            int n = Mathf.Max(1, voices);
            sources = new AudioSource[n];
            gate = new VoiceGate(n);
            for (int i = 0; i < n; i++)
            {
                var s = gameObject.AddComponent<AudioSource>();
                s.playOnAwake = false; s.loop = false; s.spatialBlend = 0f;
                sources[i] = s;
            }
        }
    }
}
