using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Athanor.Game
{
    /// <summary>A flickering flame: cycles its frames and wavers the light and halo that go with it.</summary>
    public sealed class Flame : MonoBehaviour
    {
        public Sprite[] frames;
        public SpriteRenderer body, halo;
        public Light2D glowLight;
        public float lightIntensity = 1, haloAlpha = 0.5f, framesPerSecond = 11, phase;

        static float heat, heatAt;
        /// <summary>Every flame flares by heat (0..1.6) and settles within about a second: the bench's big moments.</summary>
        public static void Flare(float amount) { heat = amount; heatAt = Time.time; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => heat = heatAt = 0;

        void Update()
        {
            float t = Time.time;
            if (frames != null && frames.Length > 0) body.sprite = frames[(int)((t + phase) * framesPerSecond) % frames.Length];
            float flicker = 0.85f + 0.15f * Mathf.Sin(t * 11 + phase) * Mathf.Sin(t * 5.3f + phase * 2);
            flicker *= 1 + 0.8f * Mathf.Max(0, heat - 1.4f * (t - heatAt));
            if (glowLight != null) glowLight.intensity = lightIntensity * flicker;
            if (halo != null) halo.color = halo.color.Alpha(haloAlpha * flicker);
        }
    }
}
