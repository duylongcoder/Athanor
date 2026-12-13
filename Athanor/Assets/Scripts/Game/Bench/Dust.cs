using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// The air of the room in the colour of the window's scene: motes rising, or ash or drops of water falling. A loop, each mote's position a
    /// pure function of time, all of them drawn as one SparkMesh (one renderer) at order 8.
    /// </summary>
    public sealed class Dust : MonoBehaviour
    {
        public int count = 14;
        /// <summary>Not used since the motes became one mesh (it has its own material); kept so the built scene still loads it.</summary>
        public Material material;
        public Sprite sprite;
        /// <summary>The motes' colour, and their alpha: base + swing * sin^2 of their own phase.</summary>
        public Color tint;
        public float alphaBase, alphaSwing;
        /// <summary>The motes fall instead of rising; drops are three pixels long. Set with the tint by DepthMood.</summary>
        [System.NonSerialized] public bool falls, drops;
        /// <summary>The motes live between the ceiling and this row of the room (art px), then start again.</summary>
        const float Floor = 260;
        SparkMesh motes;

        static float Hash(int a, int b) => Mathf.Abs(Mathf.Sin(a * 127.1f + b * 311.7f) * 43758.5453f) % 1;

        void Start() => motes = SparkMesh.Create(transform, "Motes", 8, sprite, null);

        void LateUpdate()
        {
            float t = Time.time;
            motes.Begin();
            for (int i = 0; i < count; i++)
            {
                float y = Mathf.Repeat(Hash(i, 0) * Floor + (falls ? 1 : -1) * t * (6 + Hash(i, 2) * 8), Floor);
                float x = Hash(i, 1) * Px.W + Mathf.Sin(t * 0.6f + i) * 8, s = Mathf.Sin(t * 2 + i * 2.1f);
                var color = tint.Alpha(alphaBase + alphaSwing * s * s);
                for (int k = 0; k < (drops ? 3 : 1); k++) motes.Add(Px.At(x, y + k), color, false);
            }
            motes.End();
        }
    }
}
