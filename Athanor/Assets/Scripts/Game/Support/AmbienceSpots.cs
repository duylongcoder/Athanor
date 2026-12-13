using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Athanor.Game
{
    /// <summary>The random wait before a spot sound: min + u x (max - min), u clamped to 0..1.</summary>
    public static class SpotTimer
    {
        /// <summary>The wait for the draw <paramref name="u"/> (0..1) between <paramref name="min"/> and <paramref name="max"/> seconds.</summary>
        public static float Next(float u, float min, float max) => min + Mathf.Clamp01(u) * (max - min);
    }

    /// <summary>One spot sound: the group of depths it belongs to (1..5, <see cref="SoundPlan.Group"/>), its cue, and the wait between two plays in seconds.</summary>
    [Serializable]
    public struct SpotRule { [FormerlySerializedAs("view")] public int group; public string cue; public float min, max; }

    /// <summary>
    /// The small one-shot sounds that go with a group of depths (a drip, a breath, a creak, a flicker). One timer per rule; a rule
    /// runs only while the run is in its group and <c>active</c> is true. Time does not pass while inactive, so nothing bursts on
    /// return, and one Tick plays at most one sound per rule.
    /// </summary>
    public sealed class AmbienceSpots : MonoBehaviour
    {
        [SerializeField] SpotRule[] rules =
        {
            new SpotRule { group = 2, cue = Cue.AmbDrip, min = 3, max = 8 },
            new SpotRule { group = 3, cue = Cue.AmbBreath, min = 5, max = 5 },       // the glow's breathePeriod
            new SpotRule { group = 4, cue = Cue.AmbRoot, min = 10, max = 25 },
            new SpotRule { group = 5, cue = Cue.AmbFlicker, min = 45, max = 90 },
        };

        /// <summary>The random source (0..1); tests replace it.</summary>
        public Func<float> Rng = () => UnityEngine.Random.value;

        float[] left;
        int shown = -1;

        /// <summary>Advance by <paramref name="dt"/> seconds in group <paramref name="group"/>.</summary>
        public void Tick(float dt, int group, bool active)
        {
            if (!active) return;
            if (left == null || left.Length != rules.Length) { left = new float[rules.Length]; shown = -1; }
            if (group != shown) { shown = group; for (int i = 0; i < rules.Length; i++) left[i] = Wait(rules[i]); }   // a new group starts its timers afresh
            for (int i = 0; i < rules.Length; i++)
            {
                if (rules[i].group != group) continue;
                left[i] -= dt;
                if (left[i] > 0) continue;
                Sfx.Play(rules[i].cue);
                left[i] = Wait(rules[i]);
            }
        }

        float Wait(SpotRule r) => SpotTimer.Next(Rng(), r.min, r.max);
    }
}
