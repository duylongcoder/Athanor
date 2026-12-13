using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// What a depth looks like from the bench: the intro line under its name, the scene through the window and the light it throws.
    /// Pure choices, no scene; the window is drawn by <see cref="WindowView"/>, the room is lit by <see cref="DepthMood"/>.
    /// </summary>
    public static class DepthLook
    {
        /// <summary>Depths that have their own line, sound and mood; deeper ones keep the last sound and mood and show no line.</summary>
        public const int Authored = 5;

        /// <summary>Lang key of the depth's intro line, or null when the depth has none (0, or beyond the authored five).</summary>
        public static string IntroKey(int depth) => depth >= 1 && depth <= Authored ? "depth." + depth + ".intro" : null;

        /// <summary>Which sound and mood (1..5) a depth has: the depth itself, clamped.</summary>
        public static int View(int depth) => Mathf.Clamp(depth, 1, Authored);

        /// <summary>The last depth; <see cref="Scenes"/> have a scene of their own, the rest show one of those that suits their name, in a second colour.</summary>
        public const int Depths = 50, Scenes = 25;

        // the scenes of depths 26 to 50, each once (PIC in the approved mock)
        static readonly int[] Again = { 4, 12, 16, 2, 10, 19, 24, 22, 3, 9, 15, 6, 14, 21, 7, 17, 1, 8, 20, 23, 18, 13, 11, 25, 5 };

        /// <summary>Which of the 25 window scenes (1..25) a depth shows.</summary>
        public static int Scene(int depth)
        {
            depth = Mathf.Clamp(depth, 1, Depths);
            return depth <= Scenes ? depth : Again[depth - Scenes - 1];
        }

        /// <summary>The turn of hue of a depth's scene; depth 50 keeps the colours of the seed.</summary>
        public static HueShift Hue(int depth)
        {
            depth = Mathf.Clamp(depth, 1, Depths);
            return new HueShift(depth <= Scenes || depth == Depths ? 0 : depth == 36 ? 170 : depth == 42 ? -170 : depth == 44 ? -10 : -38);
        }

        /// <summary>The colour of the light the window throws into the room, and of the dust in it.</summary>
        public static Color Light(int depth) => Shifted(WindowScenes.All[Scene(depth) - 1].Tint, depth);
        public static Color Dust(int depth) => Shifted(WindowScenes.All[Scene(depth) - 1].Air, depth);

        /// <summary>The air of a depth falls instead of rising: drops of water in the scenes of the waterfall and the black lake, ash at the ash door.</summary>
        public static bool DripsWater(int depth) => Scene(depth) == 2 || Scene(depth) == 15;
        public static bool AirFalls(int depth) => DripsWater(depth) || Scene(depth) == 12;

        static Color Shifted(int rgb, int depth) => Hue(depth).Apply(new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255));

        /// <summary>How far down a depth is: 0 at depth 1, 1 at the last.</summary>
        public static float Deep(int depth) => (Mathf.Clamp(depth, 1, Depths) - 1) / (Depths - 1f);

        /// <summary>
        /// Whether a run starts with the depth 1 line (depth 1 never goes through the descent cutscene). Not in the first-run
        /// tutorial nor in How to play, whose scripted start must not be held up.
        /// </summary>
        public static bool ShowsRunIntro(int depth, bool tutorial, bool sandbox) => !tutorial && !sandbox && IntroKey(depth) != null && depth == 1;
    }
}
