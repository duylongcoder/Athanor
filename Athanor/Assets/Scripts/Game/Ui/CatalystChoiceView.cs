using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Athanor.Gameplay;
using DG.Tweening;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>What one card of the chooser shows.</summary>
    public sealed class ChoiceCard
    {
        public string id, sprite, name, text, kicker, cost;
        public string rarity;     // the rarity named on the strip; null for an aspect, whose strip shows the kicker
        public int[] tiles;       // bench tiles to light on the little bench beside the icon; null: no bench
        public int[] dimTiles;    // tiles the lit ones are joined to
    }

    /// <summary>
    /// Pick one card. After a depth: three catalysts face up and a sealed one, with the six slots held below; with every slot held the
    /// card taken replaces one of them, or none. At the start of a run and of depths 3 and 5: three aspects, each showing the tile it would land on.
    /// </summary>
    public sealed class CatalystChoiceView : MonoBehaviour
    {
        /// <summary>Stops what this component started so nothing runs on into the next Play (domain reload off).</summary>
        void OnDestroy() { StopAllCoroutines(); Motion.StopOn(this); }

        /// <summary>
        /// The development-build log line once the dealt cards take a click (tools/web/webtest.mjs and descents.mjs click a card after it).
        /// Not "[choice] ...": descents.mjs counts that one from GameManager.Descend.
        /// </summary>
        public const string OpenHook = "[cards] open";

        /// <summary>One card's size, the gap between cards and the top of the row (art px), stored in CatalystChoice.prefab.</summary>
        [Serializable]
        public struct CardRow { public int width, height, gap, top; }
        /// <summary>The row of catalysts, and the row of aspects: their rules are longer, so their cards are larger.</summary>
        [SerializeField] CardRow cardRow, aspectRow;
        /// <summary>The chooser's motion in seconds: the shade, a card's flight and the wait between two, the others falling away, the chosen card to the middle, the wait before the sealed card turns and its turn, the new catalyst into its slot, the fade out, and the flash on a pick.</summary>
        [Serializable]
        public struct Timing { public float shade, dealFly, stagger, away, centre, sealWait, turn, take, fadeOut; public Vector2 pickFlash; }
        /// <summary>The chooser's distances (px) and looks: the shade's alpha, how far below home cards start and fall to, the hover lift and its speed, how small a card gets on its way into a slot, the colour of an aspect's cost, the pick burst.</summary>
        [Serializable]
        public struct Layout { public float dim, startDrop, fallDrop, hoverLift, liftSpeed, takeScale; public Color cost, aspect, tradeOff; public BurstSpec pickBurst; }
        [SerializeField] Timing timing;
        [SerializeField] Layout layout;

        [Serializable]
        sealed class Card
        {
            public KitCard face;
            public GameObject bench;
            public SpriteRenderer[] tiles = new SpriteRenderer[Bench.TileCount];
        }

        /// <summary>Cards the prefab lays out. Layout, not a rule: rules.offerSize must not exceed it.</summary>
        const int Slots = 3, Sealed = Slots;
        [SerializeField] Card[] cards = new Card[Slots];
        /// <summary>The sealed card turns around its middle: its back, and the two faces it may have.</summary>
        [SerializeField] Transform sealedCard, sealedTurn;
        [SerializeField] KitCardBack sealedBack;
        [SerializeField] KitCard sealedFace;
        [SerializeField] GameObject sealedAsh;
        [SerializeField] SpriteRenderer[] ashes = new SpriteRenderer[0];
        [SerializeField] Label sealedOdds;
        [SerializeField] KitSlot[] held = new KitSlot[0];
        [SerializeField] GameObject heldGroup, noteGroup;
        [SerializeField] SpriteRenderer noteFace;
        [SerializeField] Label note;
        [SerializeField] UiButton keep, proceed;
        [SerializeField] SpriteRenderer shade;
        [SerializeField] Label over, heading, sub;

        // the row being shown: index 0..2 the open cards, Sealed the sealed one
        readonly Vector3[] home = new Vector3[Slots + 1];
        readonly float[] lift = new float[Slots + 1];
        readonly string[] ids = new string[Slots];
        readonly List<CatalystData> have = new List<CatalystData>();
        readonly Dictionary<string, Sprite> catalystArt = new Dictionary<string, Sprite>();
        int hovered = -1, count, taken, swapSlot;
        bool hasSealed, open, swapping, wired;
        string picked;

        static Color Off => Art.Palette.pipOff;
        static Color On => Art.Palette.pipOn;
        static Color Joined => Art.Palette.faded;

        /// <summary>The name label of card i.</summary>
        public Label CardName(int i) => cards[i].face.Text;
        /// <summary>Card i, for what its strip and text say.</summary>
        public KitCard CardFace(int i) => cards[i].face;
        /// <summary>The sealed card's back.</summary>
        public KitCardBack SealedBack => sealedBack;
        /// <summary>A held slot: with every slot held, the one the new catalyst goes into.</summary>
        public KitSlot HeldSlot(int i) => held[i];
        /// <summary>Keeps every held catalyst and passes the new one.</summary>
        public UiButton Keep => keep;
        /// <summary>Goes on after ash.</summary>
        public UiButton Continue => proceed;

        FxRefs fx;

        /// <summary>Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab.</summary>
        public void Bind(FxRefs effects)
        {
            if (effects == null) throw new System.ArgumentNullException(nameof(effects));
            fx = effects;
            if (wired) return;
            wired = true;
            for (int i = 0; i < Slots; i++) Hook(cards[i].face, i);
            Hook(sealedBack, Sealed);
            for (int i = 0; i < held.Length; i++)
            {
                int index = i;
                held[i].ClickCue = null;
                held[i].Bind();
                held[i].Clicked += () => PickSlot(index);
                held[i].Hovered += on => ShowNote(on ? index : -1);
            }
            keep.ClickCue = Cue.UiBack;
            keep.Bind(); proceed.Bind();
            keep.Clicked += () => { if (swapping) swapSlot = held.Length; };
            proceed.Clicked += () => open = false;
        }

        void Hook(KitTouch card, int index)
        {
            card.ClickCue = null;          // a card that is still flying takes no click, so the pick plays its own
            card.Bind();
            card.Clicked += () => PickCard(index);
            card.Hovered += on => { if (on) hovered = index; else if (hovered == index) hovered = -1; };
        }

        void PickCard(int index)
        {
            if (!open || taken >= 0) return;
            taken = index;
            picked = index < Slots ? ids[index] : null;
            Sfx.Play(Cue.ChoicePick);
        }

        void PickSlot(int index) { if (swapping && index < have.Count) swapSlot = index; }

        /// <summary>
        /// The catalyst offer of a cleared depth, or an event's gift when every slot is held. done gets what RunState.ChooseCatalyst takes: the
        /// catalyst (null: none) and the held one it replaces. The sealed card is turned over on the run at once.
        /// autoAfter >= 0 takes the first card after that many seconds, or keeps what is held when every slot is (scripted play).
        /// </summary>
        public IEnumerator Choose(RunState run, Action<string, string> done, float autoAfter = -1)
        {
            if (run.CatalystOffer.Count == 0) { done(null, null); yield break; }
            var list = new List<ChoiceCard>();
            foreach (var c in run.CatalystOffer) list.Add(CardOf(c));
            have.Clear(); have.AddRange(run.Catalysts);
            hasSealed = run.HasSealed;
            if (hasSealed)
            {
                sealedBack.Show(Loc.T("ui.sealed.title"), Loc.T("ui.sealed.hint"), Loc.T("ui.sealed.ash_chance", ("n", run.Risk.ash)));
                sealedOdds.Text = OddsText(run);
            }
            over.Text = run.Phase == RunPhase.DepthCleared ? Loc.Upper(Loc.T("ui.choice.cleared", ("n", run.Depth))) : "";
            heldGroup.SetActive(true);
            for (int i = 0; i < held.Length; i++) ShowHeld(i);
            yield return Deal(Loc.T("ui.choice.catalyst_title"), Loc.T("ui.choice.catalyst_sub"), list, cardRow, autoAfter);

            bool full = run.CatalystSlotsFull;
            var chosen = taken < Slots ? run.CatalystOffer.First(c => c.id == picked) : null;
            yield return Away();
            if (taken == Sealed)
            {
                chosen = run.FlipSealed();
                yield return Turn(chosen);
                if (chosen == null)
                {
                    sub.Text = Loc.T("ui.sealed.ash"); sub.Alpha = 1;
                    proceed.gameObject.SetActive(true);
                    open = true;
                    while (open) yield return null;
                    proceed.gameObject.SetActive(false);
                    yield return Close();
                    done(null, null);
                    yield break;
                }
            }
            int slot = have.Count;
            if (full)
            {
                heading.Text = Loc.T("ui.choice.swap_title", ("n", have.Count));
                keep.Text.SetKey("ui.choice.keep", ("n", have.Count)); keep.gameObject.SetActive(true);
                swapSlot = autoAfter >= 0 ? held.Length : -1; swapping = true;
                while (swapSlot < 0) yield return null;
                swapping = false;
                keep.gameObject.SetActive(false);
                for (int i = 0; i < held.Length; i++) ShowHeld(i);
                slot = swapSlot;
            }
            ShowNote(-1);
            bool takes = slot < held.Length;
            string drop = full && takes ? have[slot].id : null;
            if (takes) yield return Take(chosen, slot);
            yield return Close();
            done(takes ? chosen.id : null, drop);
        }

        static ChoiceCard CardOf(CatalystData c) =>
            new ChoiceCard { id = c.id, sprite = "cat_" + c.id, name = c.name, text = Loc.C("catalyst." + c.id + ".text", c.text), rarity = Rarities.Of(c.rarity) };

        /// <summary>The aspects offered at the start of a run and of depths 3 and 5.</summary>
        public IEnumerator Choose(IReadOnlyList<AspectInstance> offer, Action<string> done, float autoAfter = -1)
        {
            var list = new List<ChoiceCard>();
            foreach (var a in offer)
                list.Add(new ChoiceCard
                {
                    id = a.Data.id, sprite = "asp_" + a.Data.id, name = a.Data.name, text = Wording.AspectRule(a, false), cost = Wording.AspectCost(a),
                    kicker = Loc.T(a.Data.tradeOff ? "ui.choice.tradeoff" : "ui.choice.aspect"), tiles = a.Tiles,
                    dimTiles = a.Data.effect == AspectEffects.OpenBench ? new[] { Bench.Centre } : null,
                });
            return Choose(Loc.T("ui.choice.aspect_title"), Loc.T("ui.choice.aspect_sub"), list, done, autoAfter);
        }

        /// <summary>Shows up to three cards, nothing held below them, and waits for a pick. autoAfter >= 0 takes the first card after that many seconds (scripted play).</summary>
        public IEnumerator Choose(string title, string line, IReadOnlyList<ChoiceCard> offer, Action<string> done, float autoAfter = -1)
        {
            if (offer.Count == 0) { done(null); yield break; }
            hasSealed = false; over.Text = "";
            heldGroup.SetActive(false);
            var deal = Deal(title, line, offer, aspectRow, autoAfter);      // stepped here, not handed on: its first steps are this one's
            while (deal.MoveNext()) yield return deal.Current;
            yield return Away();
            yield return Close();
            done(picked);
        }

        /// <summary>Writes the cards, deals them from below and waits for one to be taken.</summary>
        IEnumerator Deal(string title, string line, IReadOnlyList<ChoiceCard> offer, CardRow row, float autoAfter)
        {
            picked = null; hovered = -1; taken = -1; open = swapping = false;
            gameObject.SetActive(true);          // first: the cards lay themselves out when they wake
            count = Mathf.Min(offer.Count, Slots);
            heading.Text = title; sub.Text = line;
            keep.gameObject.SetActive(false); proceed.gameObject.SetActive(false); ShowNote(-1);
            sealedCard.gameObject.SetActive(hasSealed); sealedOdds.gameObject.SetActive(hasSealed);
            sealedTurn.localScale = Vector3.one;
            sealedBack.gameObject.SetActive(true); sealedFace.gameObject.SetActive(false); sealedAsh.SetActive(false);
            int shown = count + (hasSealed ? 1 : 0);
            int start = (Px.W - (shown * row.width + (shown - 1) * row.gap)) / 2;
            for (int i = 0; i <= Slots; i++)
            {
                lift[i] = 0;
                home[i] = Px.At(start + (i == Sealed ? count : i) * (row.width + row.gap), row.top);
                Place(i).localScale = Vector3.one;
                if (i == Sealed) continue;
                cards[i].face.gameObject.SetActive(i < count);
                if (i < count) { ids[i] = offer[i].id; Write(cards[i], offer[i], row); }
            }
            heading.Alpha = sub.Alpha = over.Alpha = 0;

            // the shade and the heading come up first; the cards fly in one after another
            var deal = Motion.Seq()
                .Group(Motion.Fade(shade, 0, layout.dim, timing.shade))
                .Group(Motion.Fade(heading, 0, 1, timing.shade))
                .Group(Motion.Fade(over, 0, 1, timing.shade))
                .Group(Motion.Fade(sub, 0, 1, timing.shade));
            int nth = 0;
            for (int i = 0; i <= Slots; i++)
            {
                if (!Shown(i)) continue;
                var from = home[i] + new Vector3(0, layout.startDrop, 0);
                Place(i).position = from;
                deal.Insert(nth++ * timing.stagger, Motion.Move(Place(i), from, home[i], timing.dealFly, Ease.OutBack));
            }
            yield return deal.ToYieldInstruction();
            open = true;
            Dev.Hook(OpenHook);                // development builds only: from here a click on a card is taken
            for (float waited = 0; taken < 0; waited += Time.deltaTime)
            {
                if (autoAfter >= 0 && waited > autoAfter) { taken = 0; picked = ids[0]; }
                yield return null;
            }
            open = false;
        }

        Transform Place(int i) => i == Sealed ? sealedCard : cards[i].face.transform;
        bool Shown(int i) => i == Sealed ? hasSealed : i < count;

        void Write(Card c, ChoiceCard o, CardRow row)
        {
            c.face.Resize(row.width, row.height);
            string text = string.IsNullOrEmpty(o.cost) ? o.text : o.text + "\n<color=#" + ColorUtility.ToHtmlStringRGB(layout.cost) + ">" + o.cost + "</color>";
            var sprite = Art.Lib.Sprite(o.sprite);
            if (o.rarity != null) c.face.Show(o.name, text, o.rarity, sprite);
            else c.face.Show(o.name, text, o.kicker ?? "", string.IsNullOrEmpty(o.cost) ? layout.aspect : layout.tradeOff, sprite);
            bool bench = o.tiles != null && o.tiles.Length > 0;
            c.bench.SetActive(bench);
            for (int k = 0; bench && k < Bench.TileCount; k++)
                c.tiles[k].color = Array.IndexOf(o.tiles, k) >= 0 ? On : o.dimTiles != null && Array.IndexOf(o.dimTiles, k) >= 0 ? Joined : Off;
        }

        /// <summary>The cards not taken fall; the one taken goes to the middle.</summary>
        IEnumerator Away()
        {
            sealedOdds.gameObject.SetActive(false);
            var away = Motion.Seq().Group(Motion.Fade(sub, 1, 0, timing.away));
            for (int i = 0; i <= Slots; i++)
            {
                if (!Shown(i)) continue;
                var at = Place(i).position;
                int width = i == Sealed ? sealedBack.Size.x : cards[i].face.Size.x;
                if (i == taken) away.Insert(0, Motion.Move(Place(i), at, new Vector3(-width / 2, home[i].y, 0), timing.centre, Ease.OutCubic));
                else away.Insert(0, Motion.Move(Place(i), at, at + new Vector3(0, layout.fallDrop, 0), timing.away, Ease.InQuad));
            }
            if (taken < Slots) Cheer(taken);
            yield return away.ToYieldInstruction();
            for (int i = 0; i <= Slots; i++) if (Shown(i) && i != taken) Place(i).gameObject.SetActive(false);
        }

        void Cheer(int i)
        {
            fx.Screen.Flash(timing.pickFlash.x, timing.pickFlash.y);
            layout.pickBurst.Play(fx.Sparks, new Vector3(0, Place(i).position.y - cardRow.height / 2, 0));
        }

        /// <summary>The sealed card turns over: a catalyst, or ash.</summary>
        IEnumerator Turn(CatalystData card)
        {
            if (card != null) sealedFace.Show(card.name, CardOf(card).text, Rarities.Of(card.rarity), Art.Lib.Sprite("cat_" + card.id));
            yield return Anim.Wait(timing.sealWait);
            Sfx.Play(Cue.BenchPlace);                 // until the CardFlip cue is there
            yield return Motion.Custom(this, 0, 1, timing.turn, (v, k) =>
            {
                v.sealedTurn.localScale = new Vector3(Mathf.Max(0.03f, Mathf.Abs(Mathf.Cos(k * Mathf.PI))), 1, 1);
                bool turned = k >= 0.5f;
                v.sealedBack.gameObject.SetActive(!turned);
                v.sealedFace.gameObject.SetActive(turned && card != null);
                v.sealedAsh.SetActive(turned && card == null);
            }).ToYieldInstruction();
            if (card == null) { Sfx.Play(Cue.ReactFizzle); Drift(0); }      // until the CardAsh cue is there
            else Cheer(Sealed);
        }

        /// <summary>The new catalyst shrinks into its slot.</summary>
        IEnumerator Take(CatalystData card, int slot)
        {
            var place = Place(taken);
            yield return Motion.Seq()
                .Group(Motion.Move(place, place.position, held[slot].transform.position, timing.take, Ease.InQuad))
                .Group(Motion.Scale(place, 1, layout.takeScale, timing.take, Ease.InQuad))
                .ToYieldInstruction();
            place.gameObject.SetActive(false);
            if (slot < have.Count) have[slot] = card; else have.Add(card);
            ShowHeld(slot);
            Sfx.Play(Cue.RackCollect);
            var burst = layout.pickBurst; burst.count /= 3; burst.speed /= 3;
            burst.Play(fx.Sparks, held[slot].transform.position + new Vector3(held[slot].Size.x / 2, -held[slot].Size.y / 2, 0));
        }

        IEnumerator Close()
        {
            if (taken >= 0 && Place(taken).gameObject.activeSelf)
            {
                var at = Place(taken).position;
                yield return Motion.Move(Place(taken), at, at + new Vector3(0, layout.fallDrop, 0), timing.away, Ease.InQuad).ToYieldInstruction();
            }
            yield return Motion.Seq()
                .Group(Motion.Fade(shade, layout.dim, 0, timing.fadeOut))
                .Group(Motion.Fade(heading, 1, 0, timing.fadeOut))
                .Group(Motion.Fade(over, 1, 0, timing.fadeOut))
                .ToYieldInstruction();
            gameObject.SetActive(false);
        }

        void ShowHeld(int i)
        {
            if (i < have.Count) held[i].Show(CatalystArt(have[i].id), Art.Palette.kit.Rarity(have[i].rarity));
            else held[i].Clear();
        }

        Sprite CatalystArt(string id)
        {
            if (!catalystArt.TryGetValue(id, out var sprite)) catalystArt[id] = sprite = Art.Lib.Sprite("cat_" + id);
            return sprite;
        }

        /// <summary>What the held catalyst pointed at does; below 0: nothing.</summary>
        void ShowNote(int i)
        {
            bool on = i >= 0 && i < have.Count;
            noteGroup.SetActive(on);
            if (!on) return;
            note.Text = have[i].name + ": " + CardOf(have[i]).text;
            noteFace.transform.localScale = new Vector3((Mathf.Ceil(note.Width / 2) * 2 + 12) / Px.DotSize, noteFace.transform.localScale.y, 1);
        }

        /// <summary>The chance of each rarity under the seal; with the chance of ash they add up to 100.</summary>
        static string OddsText(RunState run)
        {
            var odds = run.SealedOdds();
            var parts = new List<string>();
            foreach (var r in Rarities.All)
            {
                double share = odds.Where(o => Rarities.Of(o.card.rarity) == r).Sum(o => o.share);
                int percent = (int)Math.Round(share * (100 - run.Risk.ash));
                if (percent > 0) parts.Add("<color=#" + ColorUtility.ToHtmlStringRGB(Wording.RarityColor(r)) + ">" + Loc.Rarity(r) + " " + percent + "%</color>");
            }
            return string.Join("  ", parts);
        }

        void Update()
        {
            if (sealedAsh.activeInHierarchy) Drift(Time.time);
            if (swapping)
            {
                var pulse = Art.Palette.kit.hover.Alpha(0.5f + 0.5f * Mathf.Sin(Time.time * 6));
                for (int i = 0; i < have.Count && i < held.Length; i++) held[i].Show(CatalystArt(have[i].id), pulse);
            }
            if (!open || taken >= 0) return;
            for (int i = 0; i <= Slots; i++)
            {
                if (!Shown(i)) continue;
                lift[i] = Mathf.MoveTowards(lift[i], hovered == i ? layout.hoverLift : 0, Time.deltaTime * layout.liftSpeed);
                Place(i).position = Px.Snap(home[i] + new Vector3(0, lift[i], 0));
            }
        }

        /// <summary>The flakes over the ash card sink slowly.</summary>
        void Drift(float t)
        {
            for (int i = 0; i < ashes.Length; i++)
            {
                var at = ashes[i].transform.localPosition;
                ashes[i].transform.localPosition = new Vector3(at.x, -Mathf.Round(20 + Mathf.Repeat(t * 9 + i * 37, 130)), 0);
            }
        }
    }
}
