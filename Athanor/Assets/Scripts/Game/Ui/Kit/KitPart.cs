using System;
using DG.Tweening;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// A part of the shared UI kit (Prefabs/Parts/Kit). Its origin is its top-left corner, so it always stands on whole pixels;
    /// Resize lays its pieces out again for a new size without stretching their pixel art.
    /// </summary>
    public class KitPart : MonoBehaviour
    {
        /// <summary>Sorting orders one part takes, from its base order up. Something placed on a part starts at base + Layers.</summary>
        public const int Layers = 5;

        /// <summary>
        /// One piece and where it goes (art px, y down, from the part's top-left): from and to are shares of the part's size, fromPx and toPx
        /// are pixels added to them. A sprite fills the rectangle; text (or a group that holds it) stands with its baseline at the rectangle's top-left.
        /// </summary>
        [Serializable]
        public struct Piece { public Transform target; public Vector2 from, to; public Vector2Int fromPx, toPx; }

        [SerializeField] Vector2Int size;
        [SerializeField] Piece[] pieces = new Piece[0];
        [SerializeField] Label text;

        /// <summary>The part's size in pixels.</summary>
        public Vector2Int Size => size;
        /// <summary>The part's main text; null when it has none.</summary>
        public Label Text => text;

        protected virtual void OnEnable() { Loc.Changed += Layout; Layout(); }
        protected virtual void OnDisable() => Loc.Changed -= Layout;
        void OnDestroy() => Motion.StopOn(this);

        /// <summary>Gives the part a new size; its top-left corner stays where it is.</summary>
        public void Resize(int w, int h) { size = new Vector2Int(Mathf.Max(1, w), Mathf.Max(1, h)); Layout(); }

        /// <summary>Puts every piece in its place for the size and the language's font.</summary>
        public virtual void Layout()
        {
            foreach (var p in pieces)
            {
                if (p.target == null) continue;
                int x0 = Mathf.FloorToInt(p.from.x * size.x) + p.fromPx.x, y0 = Mathf.FloorToInt(p.from.y * size.y) + p.fromPx.y;
                int x1 = Mathf.FloorToInt(p.to.x * size.x) + p.toPx.x, y1 = Mathf.FloorToInt(p.to.y * size.y) + p.toPx.y;
                if (p.target.TryGetComponent<SpriteRenderer>(out var r)) Fill(r, x0, y0, Mathf.Max(0, x1 - x0), Mathf.Max(0, y1 - y0));
                else
                {
                    var label = p.target.GetComponentInChildren<Label>(true);
                    p.target.localPosition = new Vector3(x0, -(y0 - (label != null ? Ascent(label) : 0)), 0);
                }
            }
            if (TryGetComponent<Clickable>(out var click)) { click.size = size; click.offset = new Vector2(size.x / 2f, -size.y / 2f); }
        }

        /// <summary>Covers a rectangle of the part (art px, y down) with a sprite: a nine-slice keeps its corners, the flat "dot" and the soft glow are scaled.</summary>
        protected static void Fill(SpriteRenderer r, float x, float y, float w, float h)
        {
            r.transform.localPosition = new Vector3(x + w / 2f, -(y + h / 2f), 0);
            if (r.drawMode != SpriteDrawMode.Simple) r.size = new Vector2(w, h);
            else if (r.sprite != null) r.transform.localScale = new Vector3(w / r.sprite.rect.width, h / r.sprite.rect.height, 1);
        }

        /// <summary>Centres an icon on a point of the part at a whole scale, with its edges on whole pixels. A null sprite hides it.</summary>
        protected static void Centre(SpriteRenderer r, Sprite sprite, int x, int y, int scale)
        {
            r.sprite = sprite; r.enabled = sprite != null;
            if (sprite == null) return;
            float w = sprite.rect.width * scale, h = sprite.rect.height * scale;
            r.transform.localScale = new Vector3(scale, scale, 1);
            r.transform.localPosition = new Vector3(Mathf.Round(x - w / 2) + w / 2, -(Mathf.Round(y - h / 2) + h / 2), 0);
        }

        /// <summary>Wraps a label at a width.</summary>
        protected static void Wrap(Label label, int width)
        {
            foreach (var t in new[] { label.main, label.shadow }) if (t != null) t.rectTransform.sizeDelta = new Vector2(width, t.rectTransform.sizeDelta.y);
        }

        /// <summary>Pixels from a label's origin down to its first baseline, in the font it has in this language (its vertical bias included).</summary>
        public static int Ascent(Label label)
        {
            var face = Fonts.FontFor(label.kind).faceInfo;
            return Mathf.RoundToInt(face.ascentLine * Fonts.SizeFor(label.kind, label.size) / face.pointSize - label.main.transform.localPosition.y);
        }

        /// <summary>The entrance the screens' panels share: it drops in from 60 px above with a small overshoot, also while the game is paused.</summary>
        public Tween DropIn()
        {
            DOTween.Complete(transform);
            var rest = transform.localPosition;
            return Motion.MoveLocal(transform, rest + new Vector3(0, 60, 0), rest, 0.28f, Ease.OutBack).SetUpdate(true);
        }
    }
}
