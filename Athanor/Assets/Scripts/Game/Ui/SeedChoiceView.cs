using System;
using System.Collections;
using Athanor.Gameplay;
using DG.Tweening;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// Plant or carry: what planting the WorldSeed here gives, what carrying it down gives and risks, and, when it is carried past a
    /// crack roll, how the roll fell.
    /// </summary>
    public sealed class SeedChoiceView : MonoBehaviour
    {
        /// <summary>How the dialog comes in and goes (as in EventView), how long the seed shakes before the roll falls and how hard, how long what fell stays up, and the flash of a crack.</summary>
        [Serializable]
        public struct Timing { public float fadeIn, fadeOut, slide, shadeAlpha, slideFrom, roll, shake, after; public Vector2 crackFlash; }
        [SerializeField] Timing timing;
        [SerializeField] SpriteRenderer shade;
        [SerializeField] Transform body;
        [SerializeField] WallNiche niche;
        [SerializeField] KitChip seedName;
        [SerializeField] Label depth, heading, line, chapters, plantHint, mult, multHint, crack;
        [SerializeField] GameObject options;
        [SerializeField] UiButton plant, carry;
        [SerializeField] BurstSpec shards;
        FxRefs fx;
        bool wired, open, planted;

        /// <summary>Plants the seed.</summary>
        public UiButton Plant => plant;
        /// <summary>Carries it on; greyed when there is no way on.</summary>
        public UiButton Carry => carry;

        /// <summary>Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab.</summary>
        public void Bind(FxRefs effects)
        {
            if (effects == null) throw new ArgumentNullException(nameof(effects));
            fx = effects;
            if (wired) return;
            wired = true;
            plant.ClickCue = null;                          // planting has a sound of its own
            plant.Bind(); carry.Bind();
            plant.Clicked += () => Choose(true);
            carry.Clicked += () => Choose(false);
        }

        void OnDestroy() { StopAllCoroutines(); Motion.StopOn(this); }

        void Choose(bool plants) { if (open) { planted = plants; open = false; } }

        /// <summary>
        /// Asks at the run's open seed choice and plays the answer on the run. settled is called at once, before anything is shown of it,
        /// so closing the page during the ending cannot lose a win.
        /// </summary>
        public IEnumerator Show(RunState run, Action settled)
        {
            gameObject.SetActive(true);                     // first: badges and buttons lay themselves out when they wake
            Write(run);
            open = false;
            yield return Motion.Seq()
                .Group(Motion.Fade(shade, 0, timing.shadeAlpha, timing.fadeIn))
                .Group(Motion.MoveLocal(body, new Vector3(0, timing.slideFrom, 0), Vector3.zero, timing.slide, Ease.OutBack))
                .ToYieldInstruction();
            open = true;
            Dev.Hook("[plant] choice");                      // development builds only
            while (open) yield return null;

            bool rolls = !planted && run.CrackRollsNow;
            if (planted) run.PlantSeed(); else run.CarrySeed();
            settled?.Invoke();
            if (planted) { Sfx.Play(Cue.DiscoverStinger); niche.Rays = true; }      // until the SeedPlant cue is there
            if (rolls)
            {
                options.SetActive(false); line.Text = ""; heading.Text = "";
                yield return Motion.Custom(this, 0, 1, timing.roll, (v, k) => v.body.localPosition = Px.Snap(new Vector3(Mathf.Sin(k * 90) * v.timing.shake * k, 0, 0))).ToYieldInstruction();
                body.localPosition = Vector3.zero;
                if (run.Cracked) ShowCrack(run); else heading.SetKey("ui.seed.holds");
                yield return Anim.Wait(timing.after);
            }
            yield return Motion.Fade(shade, timing.shadeAlpha, 0, timing.fadeOut).ToYieldInstruction();
            gameObject.SetActive(false);
        }

        void Write(RunState run)
        {
            var colors = Art.Palette.kit;
            var item = run.Db.Material(run.SeedHeld);
            niche.Show("Boon", colors.hover, Art.Lib.Sprite(item.id));
            seedName.Show(item.name, colors.hover, colors.well);
            depth.Text = Loc.T("ui.hud.depth", ("n", run.Depth));
            heading.SetKey("ui.seed.title");
            line.Text = run.SeedDepth == run.Depth ? Loc.T("ui.runover.won_sub", ("item", item.name)) : Loc.T("ui.seed.carry_mult", ("n", Times(run.CarryMult)));
            options.SetActive(true);
            chapters.Text = Loc.P("ui.seed.chapters", RiskRules.ChapterDraws(run.Risk, run.Depth));
            plantHint.SetKey("ui.seed.plant_hint", ("n", run.Depth));

            int next = run.Depth + 1;
            bool last = run.SeedChoiceDescends && next == run.Db.FinalDepth;
            carry.Disabled = !run.CanCarry;
            mult.gameObject.SetActive(run.CanCarry); multHint.gameObject.SetActive(run.CanCarry);
            mult.Text = "x" + Times(1 + run.Risk.carryPercent / 100.0 * (next - run.SeedDepth));
            multHint.SetKey(last ? "ui.seed.last" : "ui.seed.next_mult", ("n", next));
            crack.Color = !run.CanCarry || run.CrackRollsNow ? colors.Rarity(Rarities.Mythic) : colors.muted;
            if (!run.CanCarry) crack.SetKey("ui.seed.no_carry");
            else if (run.CrackRollsNow) crack.SetKey("ui.seed.crack_now", ("n", run.NextCrack));
            else if (run.NextCrackDepth > 0) crack.SetKey("ui.seed.crack_next", ("depth", run.NextCrackDepth), ("n", run.NextCrack));
            else crack.SetKey("ui.seed.no_roll");
        }

        static string Times(double n) => n.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);

        void ShowCrack(RunState run)
        {
            Sfx.Play(Cue.ReactSputter);                     // until the SeedCrack cue is there
            fx.Screen.Flash(timing.crackFlash.x, timing.crackFlash.y);
            shards.Play(fx.Sparks, niche.Icon.transform.position);
            niche.Rays = false; niche.Dim = 0.4f; niche.Icon.color = Px.Hex("#5a504a");
            heading.SetKey("ui.seed.cracked");
            line.Text = Loc.T("ui.runover.cracked_sub", ("n", run.Depth));
        }
    }
}
