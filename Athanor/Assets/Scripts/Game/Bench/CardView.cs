using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>A starting material in the hand, drawn as a parchment card.</summary>
    public sealed class CardView : MonoBehaviour
    {
        public const int W = 74, H = 70;
        /// <summary>The lettering of a fanned card starts at least this far inside the card's left edge (the frame's border), never over the card before.</summary>
        public const float TextInset = 2;
        public int handIndex;
        public string id;
        string fullName;
        public Vector3 home;              // world position of the card's centre when at rest
        public bool Lifted, Selected, Dimmed;

        // serialized so Parts/Card.prefab keeps its parts; Show fills them in for one material
        [SerializeField] SpriteRenderer frame, glow, icon;
        [SerializeField] RarityStars stars;
        [SerializeField] Label line1, line2, kind;
        [SerializeField] Transform lettering, picture;         // the lettering and the icon, which slide left while the next card covers this one's right
        /// <summary>Offsets and speeds of the card, stored in Card.prefab.</summary>
        [System.Serializable]
        public struct Layout
        {
            /// <summary>The name's height from the card's middle: a one-line name, and the first of two lines. It takes one line when that fits with nameMargin left over.</summary>
            public float nameOneLine, nameTwoLines, nameMargin;
            /// <summary>The icon slides left no further than this (it stays inside its window).</summary>
            public float pictureSlideMax;
            /// <summary>A dealt card starts this far below its place.</summary>
            public float dealDrop;
            /// <summary>How far a selected and a pointed-at card rise, how fast, and the selected one's bob (amplitude, speed).</summary>
            public float selectedLift, liftedLift, liftSpeed, bobAmp, bobSpeed;
        }
        [SerializeField] Layout layout;
        float lift, delay, shift, slid;
        int baseOrder, frontOrder, shownOrder;
        // what Tick last wrote, so a card at rest writes nothing (NaN / -1 / false: not written yet)
        float shownAlpha = float.NaN;
        int shownFrame = -1;
        bool slidPlaced;

        /// <summary>The per-material part of a card: its icon and glow, name (one or two lines), kind, rarity stars and sorting order.</summary>
        public void Show(MaterialData m, int order)
        {
            id = m.id; baseOrder = order;
            glow.color = string.IsNullOrEmpty(m.glow) ? Color.clear : Px.Hex(m.glow, 0.45f);
            icon.sprite = Art.Lib.Sprite(m.id);
            fullName = m.name;
            WriteName(W);
            kind.Text = Loc.Upper(Loc.Kind(m.kind)); kind.Color = Px.Hex(KindColors.Of(m.kind));
            var rarity = Rarities.RarityOf(m);      // a starter has none: no star
            if (rarity == "") stars.Show(0, Color.white); else stars.Show(rarity);
            shownOrder = -1; SetOrder(order);       // -1: apply the order whatever the card showed before
            shownAlpha = float.NaN;                 // the label colours were just reset: Tick writes the alpha again
        }

        /// <summary>The name on one line when it fits the width that shows, else its first word over the rest.</summary>
        void WriteName(float visible)
        {
            int cut = fullName.IndexOf(' ');
            line1.Text = fullName;
            bool two = cut > 0 && line1.Width > visible - layout.nameMargin;
            if (two) { line1.Text = fullName.Substring(0, cut); line2.Text = fullName.Substring(cut + 1); }
            line2.gameObject.SetActive(two);
            line1.transform.localPosition = new Vector3(0, two ? layout.nameTwoLines : layout.nameOneLine, 0);
        }

        /// <summary>
        /// In a hand too wide to lay side by side the next card covers this one's right. visible is the width left
        /// showing: the name and the icon move to the middle of it. While the card is pointed at or picked it comes
        /// to the front (order front) and reads as a whole card again.
        /// </summary>
        public void Fan(float visible, int front)
        {
            WriteName(visible);
            // Never so far that the lettering starts outside this card's border, over the card before (this card is drawn on
            // top of it). A name wider than the part that shows runs under the next card, which covers it (B34). Floor: Slide rounds.
            float widest = Mathf.Max(line1.Width, line2.gameObject.activeSelf ? line2.Width : 0, kind.Width);
            shift = slid = Mathf.Max(0, Mathf.Min((W - visible) / 2f, Mathf.Floor(W / 2f - TextInset - widest / 2f)));
            frontOrder = front;
            Slide();
        }

        void Slide()
        {
            lettering.localPosition = new Vector3(-Mathf.Round(slid), 0, 0);
            picture.localPosition = new Vector3(-Mathf.Round(Mathf.Min(slid, layout.pictureSlideMax)), 0, 0);   // the icon stays inside its window
        }

        void SetOrder(int order)
        {
            if (order == shownOrder) return;
            shownOrder = order;
            frame.sortingOrder = order; glow.sortingOrder = order + 1; icon.sortingOrder = order + 2; stars.SetOrder(order + 3);
            line1.Order = order + 3; line2.Order = order + 3; kind.Order = order + 3;
        }

        /// <summary>Starts below the screen and slides up after a short stagger.</summary>
        public void DealIn(float wait) { delay = wait; transform.position = home + new Vector3(0, -layout.dealDrop, 0); }

        public bool Contains(Vector2 world)
        {
            Vector2 c = transform.position;
            return Mathf.Abs(world.x - c.x) <= W / 2f && world.y <= c.y + H / 2f && world.y >= -Px.H / 2f;
        }

        void Update() => Tick(Time.deltaTime);

        /// <summary>One frame of the card. A card at rest writes nothing: the position, slide, frame sprite and alpha are written only when they change.</summary>
        public void Tick(float deltaTime)
        {
            if (delay > 0) { delay -= deltaTime; return; }
            lift = Mathf.MoveTowards(lift, Selected ? layout.selectedLift : Lifted ? layout.liftedLift : 0, deltaTime * layout.liftSpeed);
            var target = home + new Vector3(0, lift + (Selected ? Mathf.Round(Mathf.Sin(Time.time * layout.bobSpeed) * layout.bobAmp) : 0), 0);
            var now = transform.position;
            var next = Px.Snap(Vector3.Lerp(now, target, 1 - Mathf.Exp(-deltaTime * 18)));
            if (next.x != now.x || next.y != now.y || next.z != now.z) transform.position = next;
            bool front = Selected || Lifted;
            float moved = Mathf.MoveTowards(slid, front ? 0 : shift, deltaTime * 160);
            if (moved != slid || !slidPlaced) { slid = moved; slidPlaced = true; Slide(); }
            SetOrder(front && frontOrder > 0 ? frontOrder : baseOrder);
            int look = Selected ? 1 : 0;
            if (look != shownFrame) { shownFrame = look; frame.sprite = Art.Lib.Sprite(look == 1 ? "card_sel" : "card"); }
            float a = Dimmed ? 0.35f : 1;
            if (a != shownAlpha)
            {
                shownAlpha = a;
                frame.color = icon.color = Color.white.Alpha(a);
                stars.SetAlpha(a);
                line1.Alpha = a; line2.Alpha = a; kind.Alpha = a;
            }
        }
    }
}
