using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// The niche in the workshop wall beside an event, the seed choice and the run summary: one thing on a pedestal in a light of its own.
    /// Each of the seven event types has its light (mock 2026-12, screens.js niche). Its origin is its top-left corner.
    /// </summary>
    public sealed class WallNiche : MonoBehaviour
    {
        /// <summary>The niche's size, and where its light stands (art px from its top-left corner, y down).</summary>
        public const int W = 150, H = 240, LightX = 75, LightY = 132;
        const int IconScale = 3, Sill = 30;

        [SerializeField] SpriteRenderer glow, icon;
        [SerializeField] Transform rays;
        [SerializeField] SpriteRenderer[] beams = new SpriteRenderer[0];
        [SerializeField] SpriteRenderer[] sides = new SpriteRenderer[2];           // the two lights of a choice
        [SerializeField] GameObject candles;                                       // a shrine's
        [SerializeField] SpriteRenderer[] flames = new SpriteRenderer[0], flameGlows = new SpriteRenderer[0], motes = new SpriteRenderer[0];
        [SerializeField] Color grit;                                               // what falls in a hazard
        string type;
        Color color;

        /// <summary>Beams around the thing: a find, a boon, or something won.</summary>
        public bool Rays { set => rays.gameObject.SetActive(value); }
        /// <summary>How bright its light is: 1, or less for something spent.</summary>
        public float Dim { get; set; } = 1;
        /// <summary>The thing on the pedestal.</summary>
        public SpriteRenderer Icon => icon;

        /// <summary>The light and the thing in it. type is an event type (Choice, Gamble, Find, Shrine, Hazard, Boon, Lore).</summary>
        public void Show(string type, Color color, Sprite sprite)
        {
            this.type = type; this.color = color;
            icon.sprite = sprite; icon.color = Color.white;
            Dim = 1;
            Rays = type == "Find" || type == "Boon";
            foreach (var b in beams) b.color = color.Alpha(0.3f);
            foreach (var s in sides) s.enabled = type == "Choice";
            candles.SetActive(type == "Shrine");
            Tick(0);
        }

        void Update() => Tick(Time.time);

        /// <summary>The niche at a moment of its idle loop, in seconds.</summary>
        public void Tick(float t)
        {
            bool hazard = type == "Hazard", falls = hazard || type == "Lore";
            glow.color = color.Alpha(Dim * (hazard ? 0.35f + 0.25f * Mathf.Abs(Mathf.Sin(t * 5)) : 0.5f + 0.12f * Mathf.Sin(t * 2)));
            rays.localRotation = Quaternion.Euler(0, 0, -t * 0.25f * Mathf.Rad2Deg);
            for (int i = 0; i < sides.Length; i++) if (sides[i].enabled) sides[i].color = sides[i].color.Alpha(0.3f + 0.3f * Mathf.Sin(t * 2 + (i == 0 ? -1.57f : 1.57f)));
            if (candles.activeSelf)
                for (int i = 0; i < flames.Length; i++)
                {
                    int up = Mathf.Sin(t * 12 + i) > 0 ? 1 : 0;
                    flames[i].transform.localPosition = new Vector3(0, 12 + up, 0);
                    flameGlows[i].color = flameGlows[i].color.Alpha(0.5f + 0.1f * up);
                }
            float bob = type == "Gamble" ? Mathf.Abs(Mathf.Sin(t * 3)) * 14 : Mathf.Sin(t * 1.8f) * 3;
            float shiver = hazard && Mathf.Sin(t * 1.3f) > 0.6f ? Mathf.Sin(t * 40) * 1.2f : 0;
            icon.transform.localPosition = Px.Snap(new Vector3(LightX + shiver, -(LightY + 14) + bob, 0));
            icon.transform.localScale = new Vector3(IconScale, IconScale, 1);
            for (int i = 0; i < motes.Length; i++)
            {
                float p = Mathf.Repeat(t * (0.12f + Hash(i, 0) * 0.15f) * (hazard ? 2.5f : 1) + Hash(i, 1), 1);
                float y = falls ? p * (H - 4) : H - Sill - p * (H - Sill - 10);
                motes[i].transform.localPosition = Px.Snap(new Vector3(Mathf.Clamp(Hash(i, 2) * W + Mathf.Sin(t + i) * 4, 3, W - 4), -y, 0));
                motes[i].color = hazard ? grit : color.Alpha(Dim * (p > 0.6f ? 0.4f : 0.8f));
            }
        }

        static float Hash(int i, int j) => Mathf.Repeat(Mathf.Sin(i * 127.1f + j * 311.7f + 1) * 43758.55f, 1);
    }
}
