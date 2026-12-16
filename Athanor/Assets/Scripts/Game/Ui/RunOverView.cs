using System.Collections;
using Athanor.Gameplay;
using DG.Tweening;
using UnityEngine;
using Hint = UnityEngine.TooltipAttribute;   // not "Tooltip": the game has a Tooltip view of its own

namespace Athanor.Game
{
    /// <summary>The summary at the end of a run: planted (with the chapters just read), out of trials, or the seed cracked.</summary>
    public sealed class RunOverView : MonoBehaviour
    {
        /// <summary>True when the player chose to start another run rather than return to the title.</summary>
        public bool Again { get; private set; }
        /// <summary>The line about goals was clicked: show the Goals page over this one.</summary>
        public event System.Action GoalsClicked;

        /// <summary>How the dialog comes in: fade and slide duration, the shade's alpha, where the body slides from.</summary>
        [System.Serializable]
        public struct Timing { public float fadeIn, slide, shadeAlpha, slideFrom; }
        [SerializeField] Timing timing;
        /// <summary>Letters of goal names that fit on one line before VIEW GOALS.</summary>
        [SerializeField, Hint("Letters of goal names that fit on one line before VIEW GOALS.")] int goalLineFits;
        [SerializeField] Label heading, sub, goalsLine;
        [SerializeField] Label[] names = new Label[4], values = new Label[4];
        [SerializeField] SpriteRenderer shade;
        [SerializeField] Transform body;
        [SerializeField] Clickable goalsClick;
        [SerializeField] UiButton again, toTitle;
        [SerializeField] Label codeLine;
        [SerializeField] WallNiche niche;
        /// <summary>One chapter drawn by the planting: its number, whether it is new, its rarity, its text.</summary>
        [System.Serializable]
        sealed class Chapter { public GameObject root; public Label title, text; public KitChip fresh, rarity; }
        [SerializeField] GameObject chapterGroup;
        [SerializeField] Chapter[] chapters = new Chapter[0];
        [SerializeField] Label deepest;
        /// <summary>The four lines of numbers (art px from the dialog's top-left corner, y down): one column on a loss; two, closer together, over the chapters of a planting.</summary>
        [System.Serializable]
        public struct Rows { public int x, top, step, width, columns, columnStep; }
        [SerializeField] Rows lostRows, wonRows;
        bool done, wired;

        /// <summary>Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab.</summary>
        public void Bind()
        {
            if (wired) return;
            wired = true;
            goalsClick.onClick = OnGoals;
            again.Bind(); toTitle.Bind();       // the buttons' own Awake runs only when the dialog first opens
            codeLine.gameObject.SetActive(false);
            again.Clicked += PickAgain;
            toTitle.Clicked += PickTitle;
        }

        void OnDestroy()
        {
            StopAllCoroutines(); Motion.StopOn(this);
            if (!wired) return;
            again.Clicked -= PickAgain;
            toTitle.Clicked -= PickTitle;
        }

        void OnGoals() { if (gameObject.activeSelf && !done) GoalsClicked?.Invoke(); }
        void PickAgain() => Pick(true);
        void PickTitle() => Pick(false);

        /// <summary>Closes the summary with the given choice (also used by scripted play).</summary>
        public void Pick(bool again) { if (gameObject.activeSelf && !done) { Again = again; done = true; } }

        /// <summary>The depth row's name label (the first row).</summary>
        public Label DepthName => names[0];
        /// <summary>The depth row's value label (right-aligned, empty on a won run).</summary>
        public Label DepthValue => values[0];

        /// <summary>
        /// Sets the depth row: "Depth reached n of 5" on a lost run, one line "Planted at depth n" on a won run (owner, phase-5-prep
        /// 2026-11-16: a win can come before depth 5). The view is reused between runs, so both paths set the name's key again.
        /// </summary>
        public void ShowDepth(bool won, int depth, int finalDepth)
        {
            // SetKey binds the key with its argument, so a language change rewrites whichever line is showing
            if (won) names[0].SetKey("ui.runover.planted_at", ("n", depth));
            else names[0].SetKey("ui.runover.depth_reached");
            values[0].Text = won ? "" : Loc.T("ui.common.of", ("a", depth), ("b", finalDepth));
        }

        /// <summary>Shows the run's code (SeedCode) in the dialog, so the run can be shared; null shows none (tutorial, sandbox).</summary>
        public void ShowCode(string code)
        {
            codeLine.gameObject.SetActive(code != null);
            if (code != null) codeLine.SetKey("ui.run.code", ("code", code));
        }

        /// <summary>Places the four lines of numbers.</summary>
        void Place(Rows rows)
        {
            for (int i = 0; i < names.Length; i++)
            {
                int x = rows.x + i % rows.columns * rows.columnStep, y = rows.top + i / rows.columns * rows.step;
                names[i].transform.localPosition = new Vector3(x, -(y - KitPart.Ascent(names[i])), 0);
                values[i].transform.localPosition = new Vector3(x + rows.width, -(y - KitPart.Ascent(values[i])), 0);
            }
        }

        /// <summary>The chapters a planting drew, and the deepest this seed was ever planted.</summary>
        public void ShowChapters(System.Collections.Generic.IReadOnlyList<ChapterDraw> drawn, int bestDepth)
        {
            chapterGroup.SetActive(drawn.Count > 0);
            Place(drawn.Count > 0 ? wonRows : lostRows);
            if (drawn.Count == 0) return;
            deepest.SetKey("ui.runover.deepest_planting", ("n", bestDepth));
            var colors = Art.Palette.kit;
            for (int i = 0; i < chapters.Length; i++)      // rules.risk.chapterMax must not exceed them
            {
                var c = chapters[i];
                c.root.SetActive(i < drawn.Count);
                if (i >= drawn.Count) continue;
                var d = drawn[i];
                c.title.SetKey("ui.runover.chapter", ("n", d.Number));
                c.rarity.Show(Wording.RarityWord(d.Rarity), colors.Rarity(d.Rarity), colors.well);
                c.fresh.gameObject.SetActive(d.New);
                if (d.New) c.fresh.Show(Loc.T("ui.runover.chapter_new"), colors.hover, colors.well);
                string key = "story.chapter." + d.Number + "." + d.Seed;
                c.text.Text = Loc.Has(key) ? Loc.T(key) : "";
            }
        }

        /// <summary>The seed a win made, for the ending and this screen: the one the run recorded (Burning, Keeping, Flowing), else the content's ultimate (a fixture win).</summary>
        public static string EndingSeed(string madeSeed, ContentDb db) => madeSeed ?? db.Ultimate;

        /// <summary>The "reactions found of total" value, counted like the Journal (no WorldSeed recipes).</summary>
        public static string ReactionsText(Journal journal, ContentDb db) => Loc.T("ui.common.of", ("a", JournalPages.RecipesFound(db, journal)), ("b", JournalPages.RecipeTotal(db)));

        public IEnumerator Show(bool won, RunState run, Journal journal, ContentDb db, Profile profile, System.Collections.Generic.IReadOnlyList<GoalReward> goals)
        {
            done = false;
            gameObject.SetActive(true);              // first: badges and buttons lay themselves out when they wake
            var colors = Art.Palette.kit;
            string seed = won ? EndingSeed(run.MadeSeed, db) : run.MadeSeed;
            heading.Text = Loc.T(won ? "ui.runover.won" : run.Cracked ? "ui.seed.cracked" : "ui.runover.lost");
            heading.Color = Px.Hex(won ? "#f8d250" : "#ee6a3c");
            sub.Text = won ? Loc.T("ui.runover.won_sub", ("item", db.Material(seed).name))
                : run.Cracked ? Loc.T("ui.runover.cracked_sub", ("n", run.Depth))
                : Loc.T("ui.runover.lost_sub", ("depth", Loc.DepthName(db, run.Depth)));
            if (won) niche.Show("Boon", colors.hover, Art.Lib.Sprite(seed));
            else
            {
                niche.Show("Lore", Px.Hex("#8a7e76"), Art.Lib.Sprite(run.Cracked ? seed : "everflame"));      // what is left falls as ash
                niche.Dim = 0.5f; niche.Icon.color = Px.Hex("#5a504a");
            }
            ShowChapters(won ? profile.LastChapters : new ChapterDraw[0], won ? profile.BestPlantDepth(seed) : 0);
            ShowDepth(won, run.Depth, db.FinalDepth);
            values[1].Text = run.DiscoveriesThisRun.ToString();
            values[2].Text = ReactionsText(journal, db);
            values[3].Text = goals.Count.ToString();
            // as many of the goals' names as fit on one line with "VIEW GOALS" after them: goalLineFits letters, inside the dialog's rules
            string list = "";
            for (int i = 0; i < goals.Count; i++)
            {
                string next = (list.Length > 0 ? ", " : "") + Loc.Upper(Loc.C("goal." + goals[i].Goal.id + ".text", goals[i].Goal.text));
                int left = goals.Count - i - 1;
                string more = left > 0 ? Loc.T("ui.runover.and_more", ("list", ""), ("n", left)) : "";
                if (list.Length + next.Length + more.Length > goalLineFits)
                {
                    // the names so far were checked with this ending last time round; with none so far, say how many
                    list = list.Length > 0 ? Loc.T("ui.runover.and_more", ("list", list), ("n", goals.Count - i)) : Loc.P("ui.runover.goal_count", goals.Count);
                    break;
                }
                list += next;
            }
            goalsLine.Text = goals.Count > 0 ? list + "  -  " + Loc.T("ui.runover.view_goals") : Loc.T("ui.runover.view_goals");
            yield return Motion.Seq()
                .Group(Motion.Fade(shade, 0, timing.shadeAlpha, timing.fadeIn))
                .Group(Motion.MoveLocal(body, new Vector3(0, timing.slideFrom, 0), Vector3.zero, timing.slide, Ease.OutBack))
                .ToYieldInstruction();
            while (!done) yield return null;
            gameObject.SetActive(false);
        }
    }
}
