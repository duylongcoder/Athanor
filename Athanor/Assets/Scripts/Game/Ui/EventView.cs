using System;
using System.Collections;
using Athanor.Gameplay;
using DG.Tweening;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// The event at the start of a depth: the niche it was found in, the options that can be taken (each with what it costs in red and
    /// may give in green, a gamble with its chances), then what came of the one chosen.
    /// </summary>
    public sealed class EventView : MonoBehaviour
    {
        // the rows stand on the dialog's floor: the last option's and Continue's places never change
        const int MaxOptions = 3;

        /// <summary>A coloured badge and the bright line at its left end.</summary>
        [Serializable]
        sealed class Chip { public KitChip chip; public SpriteRenderer edge; }
        [Serializable]
        sealed class Row { public UiButton button; public Label label; public Chip[] chips = new Chip[0]; }

        /// <summary>The colour of one event type: its light, its badge.</summary>
        [Serializable]
        public struct TypeColor { public string type; public Color color; }

        /// <summary>How the dialog comes in and goes: fade and slide durations, the shade's alpha, where the body slides from, the flash after a result with notes, and how the notes come in one after another.</summary>
        [Serializable]
        public struct Timing { public float fadeIn, fadeOut, slide, shadeAlpha, slideFrom; public Vector2 noteFlash; public float noteSlide, noteStagger; }
        /// <summary>Where things stand in the dialog (art px from its top-left corner, y down): the row under the last option and the height of one, a row's words with and without badges, the name's baseline by its size.</summary>
        [Serializable]
        public struct Layout { public int optionsBottom, optionStep, labelAlone, labelOver, chipX, chipGap, nameBig, nameSmall, nameWidth; }
        /// <summary>The badges: face, words and edge of a gain, a cost and a chance.</summary>
        [Serializable]
        public struct ChipColors { public Color goodFace, goodText, goodEdge, badFace, badText, badEdge, chanceFace; }
        [SerializeField] Timing timing;
        [SerializeField] Layout layout;
        [SerializeField] ChipColors chipColors;
        [SerializeField] TypeColor[] typeColors = new TypeColor[0];
        [SerializeField] Row[] rows = new Row[MaxOptions];
        [SerializeField] Chip[] notes = new Chip[0];
        [SerializeField] SpriteRenderer shade, halo;
        [SerializeField] WallNiche niche;
        [SerializeField] KitChip kind;
        [SerializeField] Label depth, heading, text, outcome;
        [SerializeField] UiButton proceed;
        [SerializeField] Transform body;
        int picked, count;
        bool choosing, closing, wired;

        /// <summary>The label of option row i (rows past the event's option count are hidden).</summary>
        public Label OptionLabel(int i) => rows[i].label;
        /// <summary>What came of the option taken.</summary>
        public Label Outcome => outcome;
        /// <summary>The niche beside the words.</summary>
        public WallNiche Niche => niche;

        FxRefs fx;

        /// <summary>Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab.</summary>
        public void Bind(FxRefs effects)
        {
            if (effects == null) throw new System.ArgumentNullException(nameof(effects));
            fx = effects;
            if (wired) return;
            wired = true;
            for (int i = 0; i < MaxOptions; i++)
            {
                int index = i;
                rows[i].button.ClickCue = null;
                rows[i].button.Bind();
                rows[i].button.Clicked += () => PickOption(index);
            }
            proceed.Bind();                     // the button's own Awake runs only when the dialog first opens
            proceed.Clicked += Proceed;
        }

        void OnDestroy()
        {
            StopAllCoroutines(); Motion.StopOn(this);
            if (wired) proceed.Clicked -= Proceed;
        }

        void PickOption(int index) { if (choosing && index < count) { picked = index; Sfx.Play(Cue.ChoicePick); } }
        void Proceed() => closing = true;

        /// <summary>Shows the run's current event, takes the option the player picks and shows what it did. Ends when Continue is pressed.</summary>
        public IEnumerator Show(RunState run, Action changed)
        {
            var e = run.CurrentEvent;
            count = Mathf.Min(run.EventOptions.Count, MaxOptions);
            gameObject.SetActive(true);                  // first: badges and buttons lay themselves out when they wake
            var color = Array.Find(typeColors, c => c.type == e.type).color;
            niche.Show(e.type, color, Art.Lib.Sprite("evt_" + e.type.ToLowerInvariant()));
            halo.color = color.Alpha(halo.color.a);
            kind.Show(Loc.Upper(Loc.T("event_type." + e.type.ToLowerInvariant())), color, Art.Palette.kit.well);
            depth.Text = Loc.T("ui.hud.depth", ("n", run.Depth));
            ShowName(Loc.C(Lang.EventKey(e.id, "name"), e.name)); text.Text = Loc.C(Lang.EventKey(e.id, "text"), e.text);
            for (int i = 0; i < MaxOptions; i++)
            {
                rows[i].button.gameObject.SetActive(i < count);
                if (i < count) ShowRow(i, Wording.OptionLabel(e, run.EventOptions[i]), Wording.OptionChips(run.EventOptions[i], run.Db));
            }
            outcome.Text = ""; foreach (var n in notes) n.chip.gameObject.SetActive(false);
            proceed.gameObject.SetActive(false);
            picked = -1; closing = false; choosing = false;
            yield return Motion.Seq()
                .Group(Motion.Fade(shade, 0, timing.shadeAlpha, timing.fadeIn))
                .Group(Motion.MoveLocal(body, new Vector3(0, timing.slideFrom, 0), Vector3.zero, timing.slide, Ease.OutBack))
                .ToYieldInstruction();
            choosing = true;
            Dev.Hook("[event] options " + count);      // development builds only: tools/web/webtest.mjs waits for these three lines
            while (picked < 0) yield return null;
            choosing = false;

            var option = run.EventOptions[picked];      // ChooseEventOption empties EventOptions, so keep the option for the outcome text
            var result = run.ChooseEventOption(picked);
            changed?.Invoke();
            foreach (var r in rows) r.button.gameObject.SetActive(false);
            text.Text = "";
            outcome.Text = Wording.OutcomeText(e, option, result.Text);
            bool good = false;
            for (int i = 0; i < notes.Length && i < result.Notes.Count; i++)
            {
                bool helps = Wording.Good(result.Notes[i], run.Db);
                good |= helps;
                Fill(notes[i], Wording.NoteText(result.Notes[i]), helps, 0);
                var t = notes[i].chip.transform; var home = t.localPosition;
                Motion.Seq().Insert(i * timing.noteStagger, Motion.MoveLocal(t, home + new Vector3(-24, 0, 0), home, timing.noteSlide, Ease.OutBack));
            }
            niche.Rays = good;
            if (result.Notes.Count > 0) fx.Screen.Flash(timing.noteFlash.x, timing.noteFlash.y);
            proceed.gameObject.SetActive(true);
            Dev.Hook("[event] result");
            while (!closing) yield return null;
            yield return Motion.Fade(shade, timing.shadeAlpha, 0, timing.fadeOut).ToYieldInstruction();
            gameObject.SetActive(false);
            Dev.Hook("[event] closed");
        }

        /// <summary>The event's name, twice the size when it fits on one line so.</summary>
        void ShowName(string words)
        {
            heading.SetSize(32); heading.Text = words;
            bool big = heading.Width <= layout.nameWidth;
            if (!big) heading.SetSize(16);
            var at = heading.transform.localPosition;
            heading.transform.localPosition = new Vector3(at.x, -((big ? layout.nameBig : layout.nameSmall) - KitPart.Ascent(heading)), 0);
        }

        void ShowRow(int i, string words, System.Collections.Generic.List<Wording.EffectChip> effects)
        {
            var r = rows[i];
            var at = r.button.transform.localPosition;
            r.button.transform.localPosition = new Vector3(at.x, -(layout.optionsBottom - (count - i) * layout.optionStep), 0);
            r.label.Text = words;
            var label = r.label.transform.localPosition;
            r.label.transform.localPosition = new Vector3(label.x, -((effects.Count > 0 ? layout.labelOver : layout.labelAlone) - KitPart.Ascent(r.label)), 0);
            float x = layout.chipX;
            for (int k = 0; k < r.chips.Length; k++)
            {
                bool on = k < effects.Count;
                r.chips[k].chip.gameObject.SetActive(on);
                if (!on) continue;
                Fill(r.chips[k], effects[k].words, effects[k].good, effects[k].percent);
                var t = r.chips[k].chip.transform;
                t.localPosition = new Vector3(x, t.localPosition.y, 0);
                x += r.chips[k].chip.Size.x + layout.chipGap;
            }
        }

        void Fill(Chip c, string words, bool good, int percent)
        {
            c.chip.gameObject.SetActive(true);
            if (percent > 0) words = "<color=#" + ColorUtility.ToHtmlStringRGB(Art.Palette.kit.hover) + ">" + percent + "%</color> " + words;
            c.chip.Show(words, percent > 0 ? chipColors.chanceFace : good ? chipColors.goodFace : chipColors.badFace, good ? chipColors.goodText : chipColors.badText);
            c.edge.color = good ? chipColors.goodEdge : chipColors.badEdge;
        }
    }
}
