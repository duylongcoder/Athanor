using System;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>The random wait before a spot sound: min + u x (max - min), u clamped to 0..1.</summary>
    public static class SpotTimer
    {
        /// <summary>The wait for the draw <paramref name="u"/> (0..1) between <paramref name="min"/> and <paramref name="max"/> seconds.</summary>
        public static float Next(float u, float min, float max) => min + Mathf.Clamp01(u) * (max - min);
    }

    /// <summary>One spot sound: the window picture it belongs to (1..5), its cue, and the wait between two plays in seconds.</summary>
    [Serializable]
    public struct SpotRule { public int view; public string cue; public float min, max; }

    /// <summary>
    /// The small one-shot sounds that go with the window picture (a drip, a breath, a creak, a flicker). One timer per rule; a rule
    /// runs only while its picture is the one showing and <c>active</c> is true. Time does not pass while inactive, so nothing bursts on
    /// return, and one Tick plays at most one sound per rule. The picture's period is not read: the timers free-run (see sound-direction.md).
    /// </summary>
    public sealed class AmbienceSpots : MonoBehaviour
    {
        [SerializeField] SpotRule[] rules =
        {
            new SpotRule { view = 2, cue = Cue.AmbDrip, min = 3, max = 8 },
            new SpotRule { view = 3, cue = Cue.AmbBreath, min = 5, max = 5 },       // the glow's breathePeriod
            new SpotRule { view = 4, cue = Cue.AmbRoot, min = 10, max = 25 },
            new SpotRule { view = 5, cue = Cue.AmbFlicker, min = 45, max = 90 },
        };

        /// <summary>The random source (0..1); tests replace it.</summary>
        public Func<float> Rng = () => UnityEngine.Random.value;

        float[] left;
        int shown = -1;

        /// <summary>Advance by <paramref name="dt"/> seconds with window picture <paramref name="view"/> (0: the night sky, none).</summary>
        public void Tick(float dt, int view, bool active)
        {
            if (!active) return;
            if (left == null || left.Length != rules.Length) { left = new float[rules.Length]; shown = -1; }
            if (view != shown) { shown = view; for (int i = 0; i < rules.Length; i++) left[i] = Wait(rules[i]); }   // a new picture starts its timers afresh
            for (int i = 0; i < rules.Length; i++)
            {
                if (rules[i].view != view) continue;
                left[i] -= dt;
                if (left[i] > 0) continue;
                Sfx.Play(rules[i].cue);
                left[i] = Wait(rules[i]);
            }
        }

        float Wait(SpotRule r) => SpotTimer.Next(Rng(), r.min, r.max);
    }
}
