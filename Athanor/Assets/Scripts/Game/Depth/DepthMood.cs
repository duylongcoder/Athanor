using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Athanor.Game
{
    /// <summary>
    /// The five depth presets of the HD-2D bench (HD-2D mockup SPEC, "Depth presets", with the URP conversions
    /// of "Mapping mockup values to Unity"): ambient light, moonbeam, bloom, vignette and the fog sheets. Deeper depths keep the last.
    /// In a run the window's scene colours the ambient light, the beam, the fog and the dust (<see cref="DepthLook.Light"/>).
    /// Depth 0 is today's look (the main scene's single setting).
    /// </summary>
    public sealed class DepthMood : MonoBehaviour
    {
        /// <summary>One depth's look.</summary>
        [Serializable]
        public struct Preset
        {
            /// <summary>For the inspector only; the player-facing depth names are Lang keys.</summary>
            public string label;
            public Color ambient;
            public float moon;
            public Color accent;
            /// <summary>URP Bloom.threshold and Bloom.intensity.</summary>
            public float bloomThreshold, bloomIntensity;
            /// <summary>URP Vignette.intensity.</summary>
            public float vignette;
            /// <summary>Alpha of the back and the front fog sheet, and how far the fog's white is tinted toward the ambient colour.</summary>
            public float backFog, frontFog, fogMix;
        }

        /// <summary>Depth 1..5 (index 0..4), set in Main.unity: ambient, moon and accent of GameManager's old arrays, bloom threshold 1.0 + (bth - 0.80), bloom intensity 1.1 * bin / 0.55, vignette 0.34 * vi / 0.30 (HD-2D SPEC).</summary>
        public Preset[] presets;
        /// <summary>The depth showing: 0 is today's look.</summary>
        public int depth;
        public Light2D ambient, moon;
        public Volume volume;
        public SpriteRenderer backFog, frontFog;
        /// <summary>The dust in the moonbeam.</summary>
        public Dust dust;
        // how much of the preset's ambient colour the window's light replaces, and how much darker the last depth is than the first
        const float WindowShare = 0.75f, DeepDark = 0.35f;
        Color? moonRest, dustRest;

        /// <summary>Shows depth d (0: today's look). window: the window shows the depth's scene and its light fills the room; false keeps the moonlight (the title).</summary>
        public void Set(int d, bool window)
        {
            depth = Mathf.Max(0, d);
            // today's single setting (the Main.unity volume as authored) and depth 1's lights, with depth 1's fog
            var p = presets[Mathf.Clamp(depth, 1, presets.Length) - 1];
            float threshold = depth == 0 ? 1.0f : p.bloomThreshold, intensity = depth == 0 ? 1.1f : p.bloomIntensity, vig = depth == 0 ? 0.34f : p.vignette;
            var light = DepthLook.Light(depth);
            var room = window ? Color.Lerp(p.ambient, light, WindowShare).Times(1 - DeepDark * DepthLook.Deep(depth)) : p.ambient;
            if (ambient != null) ambient.color = room;
            if (moon != null) { moonRest ??= moon.color; moon.intensity = p.moon; moon.color = window ? light : moonRest.Value; }
            if (dust != null)
            {
                dustRest ??= dust.tint; dust.tint = window ? DepthLook.Dust(depth) : dustRest.Value;
                dust.falls = window && DepthLook.AirFalls(depth); dust.drops = window && DepthLook.DripsWater(depth);
            }
            var profile = volume == null ? null : Application.isPlaying ? volume.profile : volume.sharedProfile;
            if (profile != null)
            {
                if (profile.TryGet(out Bloom bloom)) { bloom.threshold.Override(threshold); bloom.intensity.Override(intensity); }
                if (profile.TryGet(out Vignette v)) v.intensity.Override(vig);
            }
            Color fog = Color.Lerp(Color.white, room, p.fogMix);
            if (backFog != null) backFog.color = fog.Alpha(p.backFog);
            if (frontFog != null) frontFog.color = fog.Alpha(p.frontFog);
        }
    }
}
