using System;
using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>The panels round the bench: depth and potency, catalysts, trials and redraws, the last-reaction note, journal and Ignite.</summary>
    public sealed class HudView : MonoBehaviour
    {
        public event Action IgniteClicked, JournalClicked, RedrawClicked, PauseClicked;
        /// <summary>Catalyst socket index the pointer is over, or -1.</summary>
        public int HoveredCatalyst { get; private set; } = -1;
        public bool RedrawHovered { get; private set; }
        /// <summary>The pointer is over the pause button's 44x44 hit box.</summary>
        public bool PauseHovered { get; private set; }
        /// <summary>The pause button's sort order.</summary>
        public const int PauseOrder = 650;
        /// <summary>Index of the held aspect the pointer is over (in the strip under the depth panel), or -1.</summary>
        public int HoveredAspect { get; private set; } = -1;
        /// <summary>The pointer is over the seed slot, or over the legend of the Overheat marks.</summary>
        public bool SeedHovered { get; private set; }
        public bool OverheatHovered { get; private set; }
        /// <summary>The most catalysts the sockets can show: four from clearing depths and two from shrines.</summary>
        public const int MaxCatalysts = 6, MaxAspects = 3;

        /// <summary>The HUD's layout numbers (art pixels, y down), stored in Hud.prefab. Everything that never moves has its place in the prefab.</summary>
        [Serializable]
        public struct Layout
        {
            /// <summary>The potency number ends where the target begins, this far from it; the right edge both end at; the word's right neighbour keeps the same gap.</summary>
            public float potencyRight, potencyGap;
            /// <summary>Where light flying to the potency bar lands.</summary>
            public Vector2 potencyAnchor;
            /// <summary>The depth notes' sheet: its top with and without held aspects, its height without a row, the pitch of a row, what it adds to the longest row's width.</summary>
            public int noteTopAspects, noteTop, noteHead, noteRow, notePad;
            /// <summary>The Ignite button's glow, the bar's bright tip and the frame of a held catalyst and aspect.</summary>
            public Color pulseColor, tipColor, catalystFrame, aspectFrame;
            /// <summary>The Ignite glow's alpha (min, swing), and the share of the target from which the bar's tip pulses.</summary>
            public Vector2 pulseAlpha;
            public float nearTarget;
            /// <summary>The potency number's colour below the target, with it met, and for a moment after points landed.</summary>
            public Color potencyColor, metColor, bumpColor;
        }

        [SerializeField] Label depth, depthName, potency, potencyWord, target, trials, redraws, journalWord, journalCount, note, hintText;
        [SerializeField] KitGauge bar;
        [SerializeField] SpriteRenderer barTip, ignitePulse;
        [SerializeField] UiButton ignite, redraw, pause;
        [SerializeField] KitSlot[] catalystSlot = new KitSlot[MaxCatalysts], aspectSlot = new KitSlot[MaxAspects];
        [SerializeField] KitPart depthNotes;
        [SerializeField] Label depthNotesWord;
        [SerializeField] Label[] depthNote = new Label[3];
        [SerializeField] GameObject pauseGroup, seedGroup, overheatGroup;
        [SerializeField] KitSlot seedSlot;
        [SerializeField] Label seedScore, seedCrack, surgeWord;
        // the areas that are no button of their own: the pause button's larger one (44x44), the journal's line, the seed panel and the legend
        [SerializeField] Clickable pauseHit, journalHit, seedHit, overheatHit;
        [SerializeField] Layout layout;
        float shown, bump; long goal, targetValue; bool canIgnite, canRedraw, wired;
        // what Tick last wrote, so a frame that changes nothing writes nothing
        long shownRounded = long.MinValue;
        bool shownVi, measuredVi, tipLit;
        string measuredPotency, measuredTarget;
        int placedBumpDy, potencyLook = -1, igniteLook = -1;
        float potencyX, potencyY = float.NaN;

        /// <summary>The bench can be switched off under the pointer, which then never sends exit or release: forget them.</summary>
        void OnDisable()
        {
            HoveredCatalyst = HoveredAspect = -1;
            RedrawHovered = PauseHovered = SeedHovered = OverheatHovered = false;
        }

        /// <summary>Shows or hides the pause button (and its hit box): shown only while the bench is the player's.</summary>
        public void SetPauseShown(bool shown)
        {
            if (pauseGroup == null || pauseGroup.activeSelf == shown) return;
            pauseGroup.SetActive(shown);
            if (!shown) PauseHovered = false;
        }
        public bool PauseShown => pauseGroup != null && pauseGroup.activeSelf;

        /// <summary>A part's place in art space (top-left origin).</summary>
        static Rect RectOf(Component part)
        {
            var at = part.transform.position; var size = part.GetComponent<KitPart>().Size;
            return new Rect(at.x + Px.W / 2f, Px.H / 2f - at.y, size.x, size.y);
        }
        static Vector3 CentreOf(Component part) { var r = RectOf(part); return Px.At(r.center.x, r.center.y); }

        /// <summary>The Redraw and the pause button in art space (top-left origin).</summary>
        public Rect RedrawRect => RectOf(redraw);
        public Rect PauseRect => RectOf(pause);
        /// <summary>Where light flying to the potency lands: the bar.</summary>
        public Vector3 PotencyPosition => Px.At(layout.potencyAnchor.x, layout.potencyAnchor.y);
        /// <summary>Where a tooltip points: the middle of what it is about.</summary>
        public Vector3 CatalystAnchor(int i) => CentreOf(catalystSlot[i]);
        public Vector3 AspectAnchor(int i) => CentreOf(aspectSlot[i]);
        public Vector3 RedrawAnchor => CentreOf(redraw);
        public Vector3 PauseAnchor => CentreOf(pause);
        public Vector3 SeedAnchor => CentreOf(seedSlot);
        public Vector3 OverheatAnchor => overheatHit.transform.position + (Vector3)overheatHit.offset;
        /// <summary>The Redraw button is live: a redraw is left and the bench is being played (not an offer, not a cleared depth).</summary>
        public static bool CanRedraw(RunState run) => run != null && run.Phase == RunPhase.Playing && run.RedrawsLeft > 0;
        public static string Number(long n) => Loc.Number(n);
        /// <summary>1.5 in English, 1,5 in Vietnamese: what a carried seed multiplies the score by.</summary>
        public static string Multiplier(double x)
        {
            string s = x.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
            return Loc.Vi ? s.Replace('.', ',') : s;
        }

        /// <summary>Hooks the buttons and slots to the hover and click handlers. Once per instance.</summary>
        public void Bind()
        {
            if (wired) return;
            wired = true;
            for (int i = 0; i < catalystSlot.Length; i++)
            {
                int index = i;
                catalystSlot[i].Bind();
                catalystSlot[i].Hovered += on => { if (on) HoveredCatalyst = index; else if (HoveredCatalyst == index) HoveredCatalyst = -1; };
            }
            for (int i = 0; i < aspectSlot.Length; i++)
            {
                int index = i;
                aspectSlot[i].Bind();
                aspectSlot[i].Hovered += on => { if (on) HoveredAspect = index; else if (HoveredAspect == index) HoveredAspect = -1; };
            }
            foreach (var b in new[] { ignite, redraw, pause }) { b.Bind(); b.ClickCue = null; }      // what they start has a sound of its own
            ignite.Clicked += () => { if (canIgnite) IgniteClicked?.Invoke(); };
            redraw.Clicked += () => { if (canRedraw) RedrawClicked?.Invoke(); };
            redraw.Hovered += on => RedrawHovered = on;
            // the pause button's area is larger than its picture: it passes everything on
            var picture = pause.GetComponent<Clickable>();
            pauseHit.onClick = () => PauseClicked?.Invoke();
            pauseHit.onEnter = () => { PauseHovered = true; picture.onEnter(); };
            pauseHit.onExit = () => { PauseHovered = false; picture.onExit(); };
            pauseHit.onDown = () => picture.onDown();
            pauseHit.onUp = () => picture.onUp();
            journalHit.onClick = () => JournalClicked?.Invoke();
            journalHit.onEnter = () => journalWord.Color = Art.Palette.kit.hover;
            journalHit.onExit = () => journalWord.Color = Art.Palette.kit.text;
            seedHit.onEnter = () => SeedHovered = true;
            seedHit.onExit = () => SeedHovered = false;
            overheatHit.onEnter = () => OverheatHovered = true;
            overheatHit.onExit = () => OverheatHovered = false;
        }

        /// <summary>
        /// Everything except the potency number, which is animated separately. keepRedraw leaves the Redraw button and its
        /// counter as they are: GameManager.Resolve passes it while an Ignite plays out, so they do not show the outcome early.
        /// atDepth names the next depth while the run still stands on the cleared one (the descent shows the bench arrived, before the
        /// catalyst is chosen): its number, name and target, no leftovers of the old depth's event, potency 0; the rest is the run's as it is.
        /// </summary>
        public void Show(RunState run, ContentDb db, Journal journal, bool inputEnabled, bool keepRedraw = false, int atDepth = 0)
        {
            int at = atDepth > 0 ? atDepth : run.Depth;
            long aim = atDepth > 0 ? db.TargetFor(at) : run.Target;
            depth.Text = Loc.T("ui.hud.depth", ("n", at));
            depthName.Text = Loc.DepthName(db, at);
            targetValue = aim;
            target.Text = aim > 0 ? "/ " + Number(aim) : Loc.T("ui.hud.no_target");
            trials.Text = run.TrialsLeft.ToString();
            redraws.Text = run.RedrawsLeft.ToString();
            // the button follows the run, not inputEnabled: it stays lit while a reaction plays (clicks are gated in BenchView);
            // keepRedraw holds it as it was while an Ignite plays out, the run being settled already
            if (!keepRedraw)
            {
                canRedraw = CanRedraw(run);
                redraw.Disabled = !canRedraw;
                redraws.Alpha = canRedraw ? 1 : 0.35f;
            }
            for (int i = 0; i < MaxCatalysts; i++)
            {
                bool has = i < run.Catalysts.Count;
                if (has) catalystSlot[i].Show(Art.Lib.Sprite("cat_" + run.Catalysts[i].id), layout.catalystFrame); else catalystSlot[i].Clear();
            }
            for (int i = 0; i < MaxAspects; i++)
            {
                bool has = i < run.Aspects.Count;
                aspectSlot[i].gameObject.SetActive(has);
                if (has) aspectSlot[i].Show(Art.Lib.Sprite("asp_" + run.Aspects[i].Data.id), layout.aspectFrame);
            }
            if (run.Aspects.Count == 0) HoveredAspect = -1;
            ShowDepthNotes(run, atDepth == 0);
            ShowSeed(run, db);
            journalCount.Text = JournalPages.RecipesFound(db, journal) + "/" + JournalPages.RecipeTotal(db);
            canIgnite = inputEnabled && run.CanIgnite;
            ignite.Disabled = !canIgnite;
            if (atDepth > 0) SetPotency(0, true);
        }

        /// <summary>What this depth's event left behind (shut and warm tiles show on the bench itself): a small sheet under the aspects, as wide as its longest row.</summary>
        void ShowDepthNotes(RunState run, bool here)
        {
            depthNotes.gameObject.SetActive(here && (run.RiShift != 0 || run.HandDelta != 0 || run.TripleFirst));
            if (!depthNotes.gameObject.activeSelf) return;
            int rows = 0; float widest = depthNotesWord.Width;
            void Say(string text) { var l = depthNote[rows++]; l.gameObject.SetActive(true); l.Text = text; widest = Mathf.Max(widest, l.Width); }
            if (run.RiShift != 0) Say(Loc.T("ui.hud.depth_ri", ("n", run.RiShift)));
            if (run.HandDelta != 0) Say(Loc.P("ui.hud.depth_hand", run.HandDelta));
            if (run.TripleFirst) Say(Loc.T("ui.hud.next_triple"));
            for (int i = 0; i < depthNote.Length; i++) depthNote[i].gameObject.SetActive(i < rows);
            var at = depthNotes.transform.position;
            depthNotes.transform.position = new Vector3(at.x, Px.At(0, run.Aspects.Count > 0 ? layout.noteTopAspects : layout.noteTop).y, at.z);
            depthNotes.Resize(Mathf.CeilToInt(widest) + layout.notePad, layout.noteHead + rows * layout.noteRow);
        }

        /// <summary>The seed slot: only while a seed is held, with what carrying it multiplies every reaction by and the next roll that can crack it.</summary>
        void ShowSeed(RunState run, ContentDb db)
        {
            bool held = run.SeedHeld != null;
            seedGroup.SetActive(held);
            if (!held) { SeedHovered = false; return; }
            seedSlot.Show(Art.Lib.Sprite(run.SeedHeld), layout.aspectFrame);
            seedScore.Text = Loc.T("ui.hud.seed_score", ("n", Multiplier(run.CarryMult)));
            seedCrack.Text = run.NextCrackDepth > 0 ? Loc.T("ui.hud.seed_crack", ("depth", run.NextCrackDepth), ("n", run.NextCrack)) : Loc.T("ui.hud.seed_safe");
        }

        /// <summary>Shows what the Overheat marks mean while a tile is hot (surge: what a Surge multiplies a reaction by), or hides it (0).</summary>
        public void ShowOverheat(int surge)
        {
            overheatGroup.SetActive(surge > 0);
            if (surge > 0) surgeWord.Text = Loc.T("ui.heat.surged", ("n", surge)); else OverheatHovered = false;
        }

        public void SetPotency(long value, bool instant = false) { goal = value; if (instant) shown = value; }

        /// <summary>Writes one reaction on the note: what went in, what came of it and its potency.</summary>
        public void Note(ReactionEvent e, ContentDb db)
        {
            if (e.Sputter) { note.Text = "<color=" + FadedInk + ">" + Loc.T("ui.hud.sputter") + "</color>"; return; }
            // a pair is written out; a combo names its hub and counts the rest (the journal has the full recipe)
            string text = db.Material(e.Items[0]).name + "\n"
                + (e.Items.Length == 2 ? "+ " + db.Material(e.Items[1]).name : Loc.P("ui.hud.around", e.Items.Length - 1)) + "\n";
            if (e.Exploded) text += "<color=" + BlastInk + ">" + Loc.T("ui.heat.blasted") + "</color>\n+0";
            else if (e.Result == null) text += "<color=" + FadedInk + ">" + Loc.T("ui.hud.nothing_happens") + "</color>";
            else text += "<color=" + ResultInk + ">= " + db.Material(e.Result).name + "</color>\n+" + Number(e.Potency)
                + (e.Surge ? "  " + Loc.T("ui.heat.surged", ("n", db.Rules.risk.surgeMult)) : e.Discovery ? "  " + Loc.T("ui.hud.new") : e.Chain > 1 ? "  " + Loc.T("ui.hud.chain", ("n", e.Chain)) : "");
            note.Text = text;
            if (e.Hint != null) Hint(e.Hint, db);
        }
        /// <summary>The note's inks for what came of a reaction, for nothing and for a Blast.</summary>
        const string ResultInk = "#0f6a6a", BlastInk = "#a02818", FadedInk = "#7a5a34";

        public void Hint(HintData h, ContentDb db)
        {
            if (h == null) { hintText.Text = ""; return; }
            hintText.Text = HintLine(h, db);
        }

        /// <summary>"Ember Coal stirs near a potion.", or for a recipe the bench was too dull for, "Ember Coal needs heat 14."</summary>
        public static string HintLine(HintData h, ContentDb db, bool withName = true)
        {
            if (h.heat > 0) return withName ? Loc.T("ui.hud.hint_heat", ("item", db.Material(h.material).name), ("n", h.heat)) : Loc.T("ui.hud.hint_heat_short", ("n", h.heat));
            string kind = Loc.Indef(h.partnerKind);
            return withName ? Loc.T("ui.hud.hint_kind", ("item", db.Material(h.material).name), ("kind", kind)) : Loc.T("ui.hud.hint_kind_short", ("kind", kind));
        }

        /// <summary>A short kick of the potency number when points land on it.</summary>
        public void Bump() => bump = 1;

        public void ClearNote() => note.Text = "";

        void Update() => Tick(Time.deltaTime);

        /// <summary>
        /// One frame of the HUD. Idle frames build no string: the potency text is formatted only when the rounded number changes and
        /// placed only when a width does. Only the glows (Ignite while it is live, the bar's tip near the target) are written every frame.
        /// </summary>
        public void Tick(float deltaTime)
        {
            // potency counts toward its goal: fast when far away, never slower than a few points a second
            if (shown != goal)
            {
                float step = Mathf.Max(30, Mathf.Abs(goal - shown) * 6) * deltaTime;
                shown = Mathf.MoveTowards(shown, goal, step);
            }
            long rounded = (long)Mathf.Round(shown);
            bool vi = Loc.Vi;
            if (rounded != shownRounded || vi != shownVi) { shownRounded = rounded; shownVi = vi; potency.Text = Number(rounded); }
            bump = Mathf.Max(0, bump - deltaTime * 6);
            // number and target end at the panel's right edge; when they run into the word before them, the word goes
            string potencyText = potency.Text, targetText = target.Text;
            if (float.IsNaN(potencyY)) potencyY = potency.transform.position.y;        // the row is the prefab's
            if (!ReferenceEquals(potencyText, measuredPotency) || !ReferenceEquals(targetText, measuredTarget) || vi != measuredVi)
            {
                measuredPotency = potencyText; measuredTarget = targetText; measuredVi = vi;
                float right = layout.potencyRight - Mathf.Ceil(target.Width) - layout.potencyGap;
                potencyX = Px.At(right, 0).x;
                potencyWord.gameObject.SetActive(potencyWord.transform.position.x + potencyWord.Width + layout.potencyGap <= potencyX - potency.Width);
                placedBumpDy = -1;
            }
            int bumpDy = Mathf.CeilToInt(bump * 2);   // 2 px in the first half of the kick, 1 px in the second
            if (bumpDy != placedBumpDy)
            {
                placedBumpDy = bumpDy;
                potency.transform.position = new Vector3(potencyX, potencyY + bumpDy, 0);
            }
            float fill = targetValue > 0 ? Mathf.Clamp01(shown / targetValue) : 0;       // the last depth has no target: the bar stays empty
            if (fill != bar.Value) bar.Value = fill;
            int look = bump > 0.4f ? 2 : fill >= 1 ? 1 : 0;
            if (look != potencyLook) { potencyLook = look; potency.Color = look == 2 ? layout.bumpColor : look == 1 ? layout.metColor : layout.potencyColor; }
            float tip = bump > 0 ? bump : fill > layout.nearTarget && fill < 1 ? 0.35f + 0.3f * Mathf.Sin(Time.time * 6) : 0;
            if (tip > 0 || tipLit)
            {
                tipLit = tip > 0;
                barTip.color = layout.tipColor.Alpha(tip);
                barTip.transform.localPosition = new Vector3(bar.FillEnd, -bar.Size.y / 2, 0);
            }
            int igniteNow = canIgnite ? 1 : 0;
            if (igniteNow != igniteLook) { igniteLook = igniteNow; if (!canIgnite) ignitePulse.color = Color.clear; }
            if (canIgnite) ignitePulse.color = layout.pulseColor.Alpha(layout.pulseAlpha.x + layout.pulseAlpha.y * (0.5f + 0.5f * Mathf.Sin(Time.time * 3)));
        }
    }
}
