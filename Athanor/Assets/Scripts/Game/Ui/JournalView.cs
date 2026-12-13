using System;
using System.Collections.Generic;
using System.Linq;
using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// The journal. Materials page: every material in one grid (a silhouette until it has been made), and for the selected one its reactions
    /// found so far as pictures, how many are still to be found, and its hints. Seeds page: the three WorldSeeds with their ending chapters.
    /// </summary>
    public sealed class JournalView : MonoBehaviour
    {
        const int Cols = 10, PipCount = ContentDb.MaxReactivity;

        /// <summary>The numbers of the page that code needs (art px, y down), stored in Journal.prefab by JournalPrefabTool.</summary>
        [Serializable]
        public struct Layout
        {
            /// <summary>The first cell of the grid, the step from cell to cell and a cell's side.</summary>
            public int gridX, gridY, pitch, cell;
            /// <summary>Recipe lines: the first picture's centre, the step between pictures, the gap from the result to its name, where the page ends;
            /// and from a line's centre to the baseline of one text, or of the name over the heat and of the heat.</summary>
            public int rowX, rowStep, nameGap, pageRight, oneLine, upperLine, lowerLine;
            /// <summary>What the tutorial lights: the reactivity line, the recipe lines, the latest hints.</summary>
            public Rect indexRect, recipesRect, hintsRect;
        }
        [SerializeField] Layout layout;

        /// <summary>The colours only this screen uses.</summary>
        [Serializable]
        public struct Colors
        {
            /// <summary>The tint of a material not found yet in the grid and in a dark well; that well's colour then, and normally.</summary>
            public Color silhouette, wellSilhouette, wellUnknown, well;
            public Color chipText, kindChip, result, pipOn, pipHot, seedRest, seedOpen;
            /// <summary>Chip text by <see cref="Kind"/>.</summary>
            public Color[] kinds;
            /// <summary>Pips from this one on are hot.</summary>
            public int hotFrom;
        }
        [SerializeField] Colors colors;

        public event Action Closed;
        public bool IsOpen => gameObject.activeSelf;

        [Header("Frame and header")]
        [SerializeField] Clickable outside;
        [SerializeField] KitTab materialsTab, seedsTab;
        [SerializeField] Label found;
        [SerializeField] KitLink close;
        [SerializeField] GameObject materialsPage, seedsPage;

        [Header("Materials: the grid and the latest hints")]
        [SerializeField] JournalCell cellPrefab;
        [SerializeField] Transform cellGroup;
        [SerializeField] SpriteRenderer pick;
        [SerializeField] Label hovered, noHints;
        [SerializeField] JournalCell[] hintCells;
        [SerializeField] Label[] hintTexts;

        [Header("Materials: the selected one")]
        [SerializeField] SpriteRenderer bigWell;
        [SerializeField] SpriteRenderer bigGlow, bigIcon;
        [SerializeField] Label title, note, index;
        [SerializeField] KitChip kindChip, rarityChip;
        [SerializeField] SpriteRenderer[] pips;
        [SerializeField] GameObject knownGroup, reactionsGroup, unknownGroup;
        [SerializeField] KitPart reactionsHeader;
        [SerializeField] KitLink pager;
        [SerializeField] JournalRow[] rows;
        [SerializeField] GameObject[] unknownCells;
        [SerializeField] Label unknownText;

        [Header("Seeds")]
        [SerializeField] JournalSeed[] seeds;
        [SerializeField] Label seedTitle, seedCount;
        [SerializeField] Label[] openingLines;
        [SerializeField] GameObject chapterList, openChapter;
        [SerializeField] JournalChapter[] chapterRows;
        [SerializeField] JournalRow seedRecipe;
        [SerializeField] Label chapterTitle, chapterText;
        [SerializeField] KitChip chapterChip;
        [SerializeField] KitLink chapterBack;

        ContentDb db; Journal journal; Profile profile;
        string[] ids, seedIds;                                      // the grid's materials in order; the WorldSeeds
        readonly List<JournalCell> cells = new List<JournalCell>();
        readonly HashSet<string> discovered = new HashSet<string>();
        int selected, page, seedAt;
        bool wired;

        RiskData Risk => db.Rules.risk ?? new RiskData();
        static KitColors Kit => Art.Palette.kit;

        /// <summary>The selected material's name.</summary>
        public Label Title => title;
        /// <summary>The "Close" link at the top right of the book.</summary>
        public Clickable CloseClick => close.GetComponent<Clickable>();
        /// <summary>The "1/2 >" link over the recipe lines; off while they fit on one page.</summary>
        public KitLink Pager => pager;
        public KitTab MaterialsTab => materialsTab;
        public KitTab SeedsTab => seedsTab;
        /// <summary>The recipe and hint lines of the selected material's page, the seeds' cards and the lines of the open seed's chapter list.</summary>
        public IReadOnlyList<JournalRow> Rows => rows;
        public IReadOnlyList<JournalSeed> Seeds => seeds;
        public IReadOnlyList<JournalChapter> ChapterRows => chapterRows;
        /// <summary>The text of the open chapter; null while the list shows.</summary>
        public string OpenChapterText => openChapter.activeSelf ? chapterText.Text : null;
        /// <summary>How many "?" cells the selected material's page shows, and the words beside them.</summary>
        public int UnknownCells => unknownGroup.activeSelf ? unknownCells.Count(c => c.activeSelf) : 0;
        public string UnknownText => unknownGroup.activeSelf ? unknownText.Text : "";
        /// <summary>"Found n/total reactions".</summary>
        public string FoundText => found.Text;

        /// <summary>
        /// Takes the content and makes one cell per material from the JournalCell part (cells are not baked: a new material needs its cell).
        /// Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab.
        /// </summary>
        public void Bind(ContentDb content)
        {
            db = content;
            if (wired) return;
            wired = true;
            outside.onClick = Close;                          // a click outside the book closes it
            foreach (var part in GetComponentsInChildren<KitTouch>(true)) part.Bind();
            close.Clicked += Close; close.ClickCue = null;    // Close plays its own
            materialsTab.Clicked += () => ShowPage(false);
            seedsTab.Clicked += () => ShowPage(true);
            pager.Clicked += () => { page++; ShowReactions(); };
            chapterBack.Clicked += ShowSeed;

            ids = JournalPages.Materials(db); seedIds = JournalPages.SeedIds(db);
            if (ids.Length > JournalPages.Capacity) Debug.LogError("JournalView: " + ids.Length + " materials, the grid holds " + JournalPages.Capacity);
            for (int i = 0; i < ids.Length; i++)
            {
                var cell = Instantiate(cellPrefab, cellGroup);
                cell.name = "Cell " + i;
                cell.transform.position = Px.At(layout.gridX + i % Cols * layout.pitch, layout.gridY + i / Cols * layout.pitch);
                Hook(cell);
                cells.Add(cell);
            }
            foreach (var row in rows.Append(seedRecipe)) foreach (var cell in row.cells) Hook(cell);
            foreach (var cell in hintCells) Hook(cell);
            for (int s = 0; s < seeds.Length; s++)
            {
                int at = s;
                seeds[s].click.onClick = () => { Sfx.Play(Cue.UiClick); seedAt = at; ShowSeed(); };
                Hook(seeds[s].chapters, n => { seedAt = at; ShowSeed(); OpenChapter(n); });
            }
            Hook(chapterRows, OpenChapter);
        }

        /// <summary>A picture opens its material's page and says its name under the grid while it is pointed at.</summary>
        void Hook(JournalCell cell)
        {
            cell.click.onClick = () => { Sfx.Play(Cue.UiClick); ShowMaterial(cell.icon.name); };
            cell.click.onEnter = () => { cell.Point(true); Name(cell.icon.name); };
            cell.click.onExit = () => { cell.Point(false); Name(null); };
        }

        static void Hook(JournalChapter[] chapters, Action<int> open)
        {
            for (int i = 0; i < chapters.Length; i++)
            {
                var c = chapters[i]; int n = i + 1;
                c.click.onClick = () => { Sfx.Play(Cue.UiClick); open(n); };
                c.click.onEnter = () => c.Point(true);
                c.click.onExit = () => c.Point(false);
            }
        }

        /// <summary>The name of the material pointed at, or how many of them are found.</summary>
        void Name(string id) => hovered.Text = id == null ? Loc.T("ui.common.of", ("a", ids.Count(discovered.Contains)), ("b", ids.Length)) : NameOf(id);

        string NameOf(string id) => discovered.Contains(id) ? db.Material(id).name : Loc.T(db.Material(id).tier == 0 ? "ui.journal.locked" : "ui.journal.unknown");

        /// <summary>openStarters: which starting materials the player may use (null: all of them); seedLog: whose planted seeds and chapters to show (null: none).</summary>
        public void Open(Journal book, Func<string, bool> openStarters = null, Profile seedLog = null)
        {
            Sfx.Play(Cue.UiOpen);
            journal = book; profile = seedLog ?? new Profile();
            discovered.Clear();
            foreach (var m in db.Starters) if (openStarters == null || openStarters(m.id)) discovered.Add(m.id);
            foreach (var r in db.Recipes) if (journal.IsKnown(r.items)) discovered.Add(r.result);
            for (int i = 0; i < cells.Count; i++)
            {
                bool known = discovered.Contains(ids[i]);
                cells[i].Show(ids[i], known, colors.silhouette, known ? Kit.Rarity(Rarities.RarityOf(db.Material(ids[i]))) : Kit.paperLine);
            }
            found.Text = Loc.T("ui.journal.found", ("known", JournalPages.RecipesFound(db, journal)), ("total", JournalPages.RecipeTotal(db)));
            Name(null);

            var open = journal.Hints.Reverse().Where(h => db.Has(h.material) && !journal.IsComplete(h.material, db)).Take(hintCells.Length).ToList();
            for (int i = 0; i < hintCells.Length; i++)
            {
                hintCells[i].gameObject.SetActive(i < open.Count);
                hintTexts[i].Text = i < open.Count ? HudView.HintLine(open[i], db) : "";
                if (i < open.Count) hintCells[i].Show(open[i].material, discovered.Contains(open[i].material), colors.silhouette, Color.clear);
            }
            noHints.gameObject.SetActive(open.Count == 0);

            gameObject.SetActive(true);
            seedAt = Mathf.Max(0, Array.FindIndex(seedIds, Planted));
            ShowPage(false);
            Select(selected);
        }

        public void Close()
        {
            if (!gameObject.activeSelf) return;
            gameObject.SetActive(false);
            Sfx.Play(Cue.UiBack);
            Closed?.Invoke();
        }

        void ShowPage(bool seedsOpen)
        {
            materialsTab.Open = !seedsOpen; seedsTab.Open = seedsOpen;
            materialsPage.SetActive(!seedsOpen); seedsPage.SetActive(seedsOpen);
            if (seedsOpen) ShowSeed();
        }

        // ---- the tutorial points at parts of a page (art space, top left origin) ----

        /// <summary>The cell number of a material (an unknown id, or a WorldSeed, falls back to the first).</summary>
        int IndexOf(string id) => Mathf.Max(0, Array.IndexOf(ids, id));

        /// <summary>Opens the page of a material and returns the rectangle of its cell in the grid. A WorldSeed opens its card on the seeds page.</summary>
        public Rect ShowMaterial(string id)
        {
            int seed = Array.IndexOf(seedIds, id);
            if (seed >= 0) { seedAt = seed; ShowPage(true); return default; }
            ShowPage(false);
            Select(IndexOf(id));
            return CellRect(id);
        }
        /// <summary>The cell of a material, without opening its page.</summary>
        public Rect CellRect(string id)
        {
            int i = IndexOf(id);
            return new Rect(layout.gridX + i % Cols * layout.pitch - 1, layout.gridY + i / Cols * layout.pitch - 1, layout.cell + 2, layout.cell + 2);
        }
        /// <summary>The page's reactivity line and its pips.</summary>
        public Rect IndexRect => layout.indexRect;
        /// <summary>The recipe lines of the page.</summary>
        public Rect RecipesRect => layout.recipesRect;
        /// <summary>The latest hints under the grid.</summary>
        public Rect HintsRect => layout.hintsRect;

        // ---- a material's page ----

        void Select(int i)
        {
            selected = i; page = 0;
            pick.transform.position = cells[i].transform.position + new Vector3(layout.cell / 2f, -layout.cell / 2f, 0);
            var m = db.Material(ids[i]);
            bool known = discovered.Contains(m.id);
            string rarity = Rarities.RarityOf(m);
            bigIcon.sprite = Art.Lib.Sprite(m.id);
            bigIcon.color = known ? Color.white : colors.wellSilhouette;
            bigWell.color = known ? colors.well : colors.wellUnknown;
            bigGlow.enabled = known; bigGlow.color = Kit.Rarity(rarity).Alpha(bigGlow.color.a);
            title.Text = NameOf(m.id);
            knownGroup.SetActive(known); reactionsGroup.SetActive(known); unknownGroup.SetActive(false); note.gameObject.SetActive(!known);
            if (!known) { note.Text = Loc.T(m.tier == 0 ? "ui.journal.locked_text" : "ui.journal.empty"); return; }

            kindChip.Show(Loc.Upper(Loc.Kind(m.kind)), colors.kindChip, colors.kinds[(int)Enum.Parse(typeof(Kind), m.kind)]);
            rarityChip.Show(rarity == "" ? Loc.T("ui.journal.starter") : Wording.RarityWord(rarity), Kit.Rarity(rarity), colors.chipText);
            rarityChip.transform.position = kindChip.transform.position + new Vector3(kindChip.Size.x + 4, 0, 0);
            index.Text = Loc.T("ui.journal.index", ("n", m.reactivity));
            for (int pip = 0; pip < PipCount; pip++) pips[pip].color = pip >= m.reactivity ? Kit.paperCell : pip >= colors.hotFrom ? colors.pipHot : colors.pipOn;
            ShowReactions();
        }

        /// <summary>One page of the selected material's lines: its known recipes, then its open hints. The "?" cells say how many reactions are left, never which.</summary>
        void ShowReactions()
        {
            string id = ids[selected];
            var all = JournalPages.ReactionsOf(db, id);
            var known = all.Where(r => journal.IsKnown(r.items)).ToList();
            var hints = journal.OpenHints(id, db).ToList();
            int pages = Mathf.Max(1, (known.Count + hints.Count + rows.Length - 1) / rows.Length);
            page %= pages;
            reactionsHeader.Text.Text = Loc.T("ui.journal.reactions_found", ("got", known.Count), ("total", all.Length));
            pager.gameObject.SetActive(pages > 1);
            pager.Text.Text = page + 1 + "/" + pages + " >";
            for (int k = 0; k < rows.Length; k++)
            {
                int at = page * rows.Length + k;
                rows[k].gameObject.SetActive(at < known.Count + hints.Count);
                if (at < known.Count) ShowRecipe(rows[k], known[at], id);
                else if (at < known.Count + hints.Count) ShowRecipe(rows[k], null, null, HudView.HintLine(hints[at - known.Count], db, false));
            }
            int left = all.Length - known.Count;
            unknownGroup.SetActive(left > 0);
            for (int k = 0; k < unknownCells.Length; k++) unknownCells[k].SetActive(k < left);
            unknownText.Text = Loc.T("ui.journal.left", ("n", left));
        }

        /// <summary>
        /// Fills a line: the items, "=", the result with its name, and under that the heat a recipe needs beside its hub.
        /// A name that would leave the page is left out (the picture says it when pointed at). own: the page's material, named in a quieter ink. No recipe: the hint.
        /// </summary>
        void ShowRecipe(JournalRow row, RecipeData recipe, string own, string hint = "")
        {
            int n = recipe == null ? 0 : recipe.items.Length;
            for (int k = 0; k < row.cells.Length; k++)
            {
                row.cells[k].gameObject.SetActive(recipe != null && k <= n);
                if (recipe == null || k > n) continue;
                string id = k < n ? recipe.items[k] : recipe.result;
                row.cells[k].Show(id, discovered.Contains(id), colors.silhouette, Color.clear);
            }
            for (int k = 0; k < row.signs.Length; k++) row.signs[k].Text = k >= n ? "" : k < n - 1 ? "+" : "=";
            row.hint.Text = hint;
            row.result.Text = row.heat.Text = "";
            if (recipe == null) return;
            int y = Mathf.RoundToInt(Px.H / 2f - row.transform.position.y), x = layout.rowX + n * layout.rowStep + layout.nameGap;
            row.result.Text = NameOf(recipe.result);
            row.result.Color = recipe.result == own ? Kit.paperCaption : colors.result;
            if (row.result.Width > layout.pageRight - x) row.result.Text = "";
            if (db.Company(recipe) > 0) row.heat.Text = Loc.T("ui.journal.heat", ("n", recipe.minReactivity));
            bool both = row.result.Text != "" && row.heat.Text != "";
            Stand(row.result, x, y + (both ? layout.upperLine : layout.oneLine));
            Stand(row.heat, x, y + (both ? layout.lowerLine : layout.oneLine));
        }

        static void Stand(Label label, int x, int baseline) => label.transform.position = Px.At(x, baseline - KitPart.Ascent(label));

        // ---- the seeds page ----

        bool Planted(string seed) => profile.Planted.Contains(seed);

        Color ChapterColor(int n, bool got) => got ? Kit.Rarity(RiskRules.ChapterRarity(Risk, n)) : Kit.paperCell;

        /// <summary>The three cards, and the open seed's chapters on the right. A seed that was never planted is a silhouette without a name.</summary>
        void ShowSeed()
        {
            for (int s = 0; s < seeds.Length; s++)
            {
                var card = seeds[s]; string id = seedIds[s];
                bool planted = Planted(id); int depth = profile.BestPlantDepth(id);
                card.face.color = s == seedAt ? colors.seedOpen : colors.seedRest;
                card.well.color = planted ? colors.well : colors.wellUnknown;
                card.glow.enabled = planted;
                card.icon.sprite = Art.Lib.Sprite(id); card.icon.color = planted ? Color.white : colors.wellSilhouette;
                card.title.Text = SeedName(id);
                card.depth.Text = depth > 0 ? Loc.T("ui.runover.deepest_planting", ("n", depth)) : "";
                ShowChapters(card.chapters, id);
            }
            string open = seedIds[seedAt];
            bool known = Planted(open);
            seedTitle.Text = SeedName(open);
            seedCount.Text = Loc.T("ui.journal.chapters", ("n", profile.ChaptersOf(open).Count), ("all", chapterRows.Length));
            openingLines[0].Text = known ? Loc.T("story.ending.1") : "";
            openingLines[1].Text = known ? Loc.T("story.ending.2." + open) : "";
            ShowChapters(chapterRows, open);
            seedRecipe.gameObject.SetActive(known);
            if (known) ShowRecipe(seedRecipe, db.Recipes.First(r => r.result == open), open);
            chapterList.SetActive(true); openChapter.SetActive(false);
        }

        string SeedName(string id) => Planted(id) ? db.Material(id).name : Loc.T("ui.journal.seed_unplanted");

        void ShowChapters(JournalChapter[] boxes, string seed)
        {
            var got = profile.ChaptersOf(seed);
            for (int i = 0; i < boxes.Length; i++)
            {
                bool has = got.Contains(i + 1);
                boxes[i].Show(i + 1, has, ChapterColor(i + 1, has), has ? ChapterText(seed, i + 1).Split('\n')[0] : "…");
            }
        }

        static string ChapterText(string seed, int n) => Loc.T("story.chapter." + n + "." + seed);

        /// <summary>Puts the whole text of a chapter in the list's place; Back returns to the list.</summary>
        void OpenChapter(int n)
        {
            chapterList.SetActive(false); openChapter.SetActive(true);
            chapterTitle.Text = Loc.T("ui.journal.chapter", ("n", n));
            string rarity = RiskRules.ChapterRarity(Risk, n);
            chapterChip.Show(Wording.RarityWord(rarity), Kit.Rarity(rarity), colors.chipText);
            chapterText.Text = ChapterText(seedIds[seedAt], n);
        }

        void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Close();
        }
    }
}
