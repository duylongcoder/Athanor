using UnityEngine;

namespace Athanor.Game
{
    /// <summary>Keeps a part as wide as its text (links and chips), also when the language changes. The edge named by the side stays where it is.</summary>
    [RequireComponent(typeof(KitPart))]
    public sealed class KitFit : MonoBehaviour
    {
        [SerializeField] int padding;
        [SerializeField] Align side;
        KitPart part;
        string fitted;       // the text last measured; null: measure again

        void OnEnable() { Loc.Changed += Forget; Forget(); }
        void OnDisable() => Loc.Changed -= Forget;
        void Forget() => fitted = null;
        // LateUpdate, not the event: the label changes its own font and text on Loc.Changed, maybe after this
        void LateUpdate() { if (fitted == null || !ReferenceEquals(fitted, part.Text.Text)) Fit(); }

        /// <summary>Measures the text and resizes the part to it.</summary>
        public void Fit()
        {
            if (part == null) part = GetComponent<KitPart>();
            fitted = part.Text.Text;
            int was = part.Size.x, now = Mathf.CeilToInt(part.Text.Width) + padding;
            if (now == was) return;
            part.Resize(now, part.Size.y);
            int move = side == Align.Right ? was - now : side == Align.Centre ? (was - now) / 2 : 0;
            transform.localPosition += new Vector3(move, 0, 0);
        }
    }
}
