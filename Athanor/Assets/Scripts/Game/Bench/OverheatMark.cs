using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// What Overheat says about one tile before an Ignite: a hot glow with the Surge chance left of the material and the Blast chance right of it,
    /// and under any material what a Blast would do to it. Drawn by the UI camera over the tile, so the numbers stay sharp.
    /// </summary>
    public sealed class OverheatMark : MonoBehaviour
    {
        [SerializeField] SpriteRenderer glow, fate;
        [SerializeField] GameObject chances;
        [SerializeField] Label surge, blast;
        /// <summary>A discovery is lost in a Blast; a starting material goes back to the pouch.</summary>
        [SerializeField] Sprite lost, returns;
        /// <summary>The glow's alpha (middle, swing) and speed.</summary>
        [SerializeField] Vector3 pulse;

        /// <summary>
        /// Shows the tile's mark. Chances the player cannot know are "?", the same whether or not the pair reacts. endangered: some tile may
        /// Blast, which takes everything on the bench with it; tier is that of the material here, -1 for none.
        /// </summary>
        public void Show(HeatMark mark, bool endangered, int tier)
        {
            glow.enabled = mark.Hot;
            chances.SetActive(mark.Hot);
            if (mark.Hot) { surge.Text = Chance(mark.Surge); blast.Text = Chance(mark.Blast); }
            fate.enabled = endangered && tier >= 0;
            fate.sprite = tier > 0 ? lost : returns;
        }

        static string Chance(int? percent) => percent.HasValue ? percent.Value + "%" : "?";

        /// <summary>A tile may Blast: it says so, or it is hot and the chance is not known.</summary>
        public static bool MayBlast(HeatMark mark) => mark.Hot && mark.Blast != 0;

        void Update() { if (glow.enabled) glow.color = glow.color.Alpha(pulse.x + pulse.y * Mathf.Sin(Time.time * pulse.z)); }
    }
}
