using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// The journal: every material as an icon (a silhouette until it has been made), and for the selected one
    /// the reactions found so far, how many are still unknown, and any hints collected.
    /// </summary>
    public sealed class JournalView : MonoBehaviour
    {
        const int Cols = 10, LineCount = 15, HintCount = 5, PipCount = ContentDb.MaxReactivity;

        /// <summary>The book's grid and its right-hand page (art px, y down), stored in Journal.prefab; the numbers match JOURNAL in tools/art/ui.mjs.</summary>
        [Serializable]
        public struct Grid { public int x, y, cell, well, gridX, gridY, pageX, pageY, pageW, wrapAt; }
        [SerializeField] Grid grid;
        /// <summary>A well with its 1 px rim.</summary>
        int WellOut => grid.well + 2;
        /// <summary>The page's centre line.</summary>
        int PageMid => grid.pageX + grid.pageW / 2;

        /// <summary>The numbers of the book that are not its grid (art px, y down), stored in Journal.prefab.</summary>
        [Serializable]
        public struct Layout
        {
            /// <summary>What the tutorial lights: the page's reactivity line and pips, its recipe lines, the hints under the grid.</summary>
            public Rect indexRect, recipesRect, hintsRect;
            /// <summary>The title's top on the page for a short and a long name, the length that counts as long, and its two sizes.</summary>
            public float titleTop, titleTopLong; public int titleLongChars, titleSize, titleSizeLong;
            /// <summary>Hint ink, and the tint of a silhouette (a material not found yet).</summary>
            public Color hint, unknown;
            /// <summary>The Prev/Next buttons as the game's red button is drawn (tools/art/ui.mjs): four tones from the lip up to the highlight, enabled and disabled, and the text colour of each.</summary>
            public int bandSize, bandSizeVi;
            /// <summary>Side in px of the material icon drawn before each name in a recipe line (even, so it sits on whole pixels; the art is 24 px).</summary>
            public int iconSize;
            public Color[] btnOn, btnOff; public Color btnText, btnTextOff;
        }
        [SerializeField] Layout layout;

        public event Action Closed;
        public bool IsOpen => gameObject.activeSelf;

        /// <summary>Materials on one page of the grid: the page model's number (6 rows of Cols).</summary>
        public const int PerPage = JournalPages.PerPage;

        ContentDb db; Journal journal;
        Func<string, bool> isOpen;      // which starting materials this profile may use (the rest are still to be won)
        [SerializeField] JournalCell cellPrefab;
        [SerializeField] Label pageLabel, found, materialsCount, title, sub, pageTier, bandTitle, groupLabel, prev, next, seeds;
        [SerializeField] Label[] lines = new Label[LineCount], hints = new Label[HintCount];
        [SerializeField] SpriteRenderer pick, bigIcon;
        [SerializeField] RarityStars pageStars;
        [SerializeField] SpriteRenderer[] pips = new SpriteRenderer[PipCount];
        [SerializeField] Clickable outside, closeClick, prevClick, nextClick, seedsClick;
        int page;
        // the seed page: a second page of the book, there only once a WorldSeed has been made (the Seeds button does not exist before that)
        SpriteRenderer[] seedsFace;
        readonly List<JournalCell> seedCells = new List<JournalCell>();   // made when a seed is first listed: an unplanted seed has no object at all
        readonly List<string> plantedNow = new List<string>();            // the seeds planted so far, in planting order (what the page lists)
        bool seedPage;
        SpriteRenderer[] prevFace, nextFace;     // edge, rim, body, highlight, lip of each button; made in Bind, like the cells
        JournalPages pages;
        int Pages => pages.Pages.Count;
        readonly List<JournalCell> cells = new List<JournalCell>();
        readonly List<string> ids = new List<string>();                 // the material of cell k, in page order
        readonly List<int> cellPage = new List<int>(), cellSlot = new List<int>();   // its page and its place in that page's grid
        readonly Dictionary<string, int> indexOf = new Dictionary<string, int>();
        readonly HashSet<string> discovered = new HashSet<string>();
        int selected;
        bool wired;
        readonly List<SpriteRenderer> iconPool = new List<SpriteRenderer>();     // the icons before the names in recipe lines; all off, then reused, on every Select
        readonly List<(int line, string id)> placed = new List<(int line, string id)>();

        /// <summary>One line of the right-hand page: its text, its ink, and the icons in it (the char index where an icon's slot starts, and the material).</summary>
        readonly struct Row
        {
            public readonly string text; public readonly Color color; public readonly List<(int at, string id)> icons;
            public Row(string text, Color color, List<(int at, string id)> icons = null) { this.text = text; this.color = color; this.icons = icons; }
        }

        static Color Ink => Art.Palette.ink;
        static Color Faded => Art.Palette.faded;
        static Color Teal => Art.Palette.teal;

        /// <summary>The selected material's name on the right-hand page.</summary>
        public Label Title => title;
        /// <summary>The "Close" click at the top right of the book.</summary>
        public Clickable CloseClick => closeClick;
        /// <summary>The "previous page" and "next page" clicks beside the page label; each is off (not clickable) at its end.</summary>
        public Clickable PrevClick => prevClick;
        public Clickable NextClick => nextClick;
        /// <summary>The page number now showing (0 based) and the number of pages.</summary>
        public int Page => page;
        public int PageCount => Pages;
        /// <summary>The rarity band's title, the group header, the right-hand page's rarity word and the page label.</summary>
        public Label BandTitle => bandTitle;
        /// <summary>The small header over the grid's first row: "MATERIALS", or "STARTERS" on a page that opens with starters.</summary>
        public Label GroupLabel => groupLabel;
        public Label PageTier => pageTier;
        public Label PageLabel => pageLabel;
        /// <summary>The text of line k of the right-hand page, and the icons now drawn in the recipe lines (line, material id), in reading order.</summary>
        public string LineText(int k) => lines[k].Text;
        /// <summary>The "n / total" under the grid.</summary>
        public string MaterialsCountText => materialsCount.Text;
        public IReadOnlyList<(int line, string id)> LineIcons => placed;
        /// <summary>The Seeds / Back button of the top bar. Its object is off (nothing drawn, nothing to click) until a seed is planted.</summary>
        public Clickable SeedsClick => seedsClick;
        public bool SeedsTabShown => seedsClick.gameObject.activeSelf;
        /// <summary>True while the seed page shows; the seeds it lists (planting order); the seed icons drawn in its grid.</summary>
        public bool SeedPage => seedPage;
        public IReadOnlyList<string> SeedsListed => plantedNow;
        public IEnumerable<string> SeedIconsDrawn => seedCells.Where(c => c.icon.gameObject.activeSelf).Select(c => c.icon.name);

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
            closeClick.onClick = Close;
            prevFace = MakeFace(prevClick, prev); nextFace = MakeFace(nextClick, next);
            seedsFace = MakeFace(seedsClick, seeds);
            seedsClick.onClick = () => { Sfx.Play(Cue.UiClick); if (seedPage) LeaveSeeds(); else ShowSeeds(); };
            prevClick.onClick = () => { Sfx.Play(Cue.UiClick); ShowPage(page - 1); };
            nextClick.onClick = () => { Sfx.Play(Cue.UiClick); ShowPage(page + 1); };
            pages = JournalPages.Build(db, PerPage);
            for (int p = 0; p < pages.Pages.Count; p++)
            {
                var pg = pages.Pages[p];
                for (int k = 0; k < pg.Cells.Length; k++)
                {
                    int flat = cells.Count;
                    ids.Add(pg.Cells[k]); indexOf[pg.Cells[k]] = flat; cellPage.Add(p); cellSlot.Add(Slot(pg, k));
                    var cell = Instantiate(cellPrefab, transform);
                    SetUpCell(cell, flat);
                    cells.Add(cell);
                }
            }
        }

        /// <summary>The five rectangles of a button over its clickable's area, under its label: a dark edge, a rim, the body with a highlight along the top and a lip along the bottom.</summary>
        SpriteRenderer[] MakeFace(Clickable c, Label l)
        {
            const int lip = 2;
            var mid = (Vector2)c.transform.position + c.offset;                          // world, y up
            float w = c.size.x, h = c.size.y, x = mid.x - w / 2 + Px.W / 2f, y = Px.H / 2f - mid.y - h / 2;
            int o = l.main.sortingOrder;                 // the face is drawn at the label's order and above (the parchment is under it), the text above the face
            l.main.sortingOrder = o + 5;
            var edge = Spawn.Rect(c.transform, x, y, w, h, Color.black, o);
            var rim = Spawn.Rect(c.transform, x + 1, y + 1, w - 2, h - 2, Color.black, o + 1);
            var body = Spawn.Rect(c.transform, x + 2, y + 2, w - 4, h - 4 - lip, Color.black, o + 2);
            var lit = Spawn.Rect(c.transform, x + 2, y + 2, w - 4, 1, Color.black, o + 3);
            var low = Spawn.Rect(c.transform, x + 2, y + h - 2 - lip, w - 4, lip, Color.black, o + 3);
            return new[] { edge, rim, body, lit, low };
        }

        /// <summary>Paints a button enabled or off: its four tones (lip, rim, body, highlight), its text, and whether it takes clicks.</summary>
        void SetButton(Clickable c, Label l, SpriteRenderer[] face, bool on)
        {
            var k = on ? layout.btnOn : layout.btnOff;
            face[0].color = Color.black; face[1].color = k[1]; face[2].color = k[2]; face[3].color = k[3]; face[4].color = k[0];
            l.Color = on ? layout.btnText : layout.btnTextOff;
            c.enabled = on;
        }

        /// <summary>
        /// A cell's place in its page's grid: the starters fill whole rows, and the rest of the band starts on the next row.
        /// shortcut: a band that spills past the grid (60) is never padded into it today; the model splits at 60 cells, the padding adds under one row.
        /// </summary>
        static int Slot(JournalPage pg, int k) => pg.StarterCount == 0 || k < pg.StarterCount ? k : (pg.StarterCount + Cols - 1) / Cols * Cols + k - pg.StarterCount;

        /// <summary>Gives the cell its material's icon, its place in the grid and its click. A starter has no rarity, so no cell carries a star.</summary>
        void SetUpCell(JournalCell cell, int i)
        {
            var m = db.Material(ids[i]);
            cell.name = "Cell " + i;
            cell.icon.name = m.id;
            cell.icon.sprite = Art.Lib.Sprite(m.id);
            cell.icon.transform.position = CellCentre(i);
            cell.click.onClick = () => { Sfx.Play(Cue.UiClick); Select(i); };
        }

        Vector3 CellCentre(int i) => SlotCentre(cellSlot[i]);
        Vector3 SlotCentre(int slot) => Px.Mid(grid.x + grid.gridX + (slot % Cols) * grid.cell, grid.y + grid.gridY + (slot / Cols) * grid.cell, grid.well, grid.well);

        /// <summary>Shows one page of the grid: its title band, its cells and the two page buttons; the selection moves to that page's first material if it was on another.</summary>
        void ShowPage(int p)
        {
            page = Mathf.Clamp(p, 0, Pages - 1);
            prevClick.gameObject.SetActive(true); nextClick.gameObject.SetActive(true);
            var pg = pages.Pages[page];
            for (int i = 0; i < cells.Count; i++) cells[i].icon.gameObject.SetActive(cellPage[i] == page);
            bandTitle.SetSize(Loc.Vi ? layout.bandSizeVi : layout.bandSize); bandTitle.Text = Loc.T(pg.TitleKey); bandTitle.Color = Wording.RarityTone(pg.Rarity);   // the dark tone: the book is parchment
            groupLabel.SetKey(pg.StarterKey ?? "ui.journal.materials"); groupLabel.Text = Loc.Upper(Loc.T(pg.StarterKey ?? "ui.journal.materials"));
            pageLabel.Text = Pages > 1 ? Loc.T("ui.journal.page", ("n", page + 1), ("pages", Pages)) : "";
            prev.Text = Loc.T("ui.journal.prev"); next.Text = Loc.T("ui.journal.next");
            SetButton(prevClick, prev, prevFace, page > 0);
            SetButton(nextClick, next, nextFace, page < Pages - 1);
            if (cellPage[selected] != page) Select(FirstCellOf(page));
            else pick.enabled = true;
        }

        int FirstCellOf(int p) { for (int i = 0; i < cellPage.Count; i++) if (cellPage[i] == p) return i; return 0; }

        /// <summary>openStarters: which starting materials the player may use; null means all of them.</summary>
        public void Open(Journal book, Func<string, bool> openStarters = null, IReadOnlyList<string> planted = null)
        {
            Sfx.Play(Cue.UiOpen);
            journal = book; isOpen = openStarters;
            seedPage = false;
            plantedNow.Clear();
            var seedIds = JournalPages.SeedIds(db);
            if (planted != null) foreach (var id in planted) if (seedIds.Contains(id) && !plantedNow.Contains(id)) plantedNow.Add(id);     // only WorldSeeds the content has
            foreach (var c in seedCells) c.icon.gameObject.SetActive(false);
            seedsClick.gameObject.SetActive(plantedNow.Count > 0);                 // locked: no button, no hint of one
            if (plantedNow.Count > 0) { seeds.Text = Loc.T("ui.journal.seeds"); SetButton(seedsClick, seeds, seedsFace, true); }
            discovered.Clear();
            foreach (var m in db.Starters) if (isOpen == null || isOpen(m.id)) discovered.Add(m.id);
            foreach (var r in db.Recipes) if (journal.IsKnown(r.items)) discovered.Add(r.result);
            for (int i = 0; i < cells.Count; i++)
                cells[i].icon.color = discovered.Contains(ids[i]) ? Color.white : layout.unknown;
            // the seed recipes are not in the main journal (ATHANOR 8): neither their total nor the ones already found count here
            found.Text = Loc.T("ui.journal.found", ("known", JournalPages.RecipesFound(db, journal)), ("total", JournalPages.RecipeTotal(db)));
            ShowMaterialsCount();
            var open = new List<HintData>();
            for (int h = journal.Hints.Count - 1; h >= 0 && open.Count < HintCount; h--)
                if (db.Has(journal.Hints[h].material) && !journal.IsComplete(journal.Hints[h].material, db)) open.Add(journal.Hints[h]);
            for (int i = 0; i < HintCount; i++)
            {
                hints[i].Text = i < open.Count ? HudView.HintLine(open[i], db) : i == 0 ? Loc.T("ui.journal.hint_empty") : "";
                hints[i].Color = i < open.Count ? layout.hint : Faded;
            }
            gameObject.SetActive(true);
            selected = Mathf.Clamp(selected, 0, cells.Count - 1);
            ShowPage(cellPage[selected]);
            Select(selected);
        }

        /// <summary>" (heat 22)" after a recipe that needs lively company beside its hub; nothing after one that does not.</summary>
        string Heat(RecipeData r) => db.Company(r) > 0 ? " " + Loc.T("ui.journal.heat", ("n", r.minReactivity)).Replace(' ', '\u00a0') : "";

        /// <summary>Spaces that keep room for an icon before a name: the icon and 1 px, in the current font's space width.</summary>
        int SlotSpaces()
        {
            var m = lines[0].main;
            float space = (m.GetPreferredValues("a a").x - m.GetPreferredValues("aa").x) * m.transform.lossyScale.x;
            return Mathf.Max(1, Mathf.CeilToInt((layout.iconSize + 1) / Mathf.Max(space, 1f)));
        }

        /// <summary>
        /// A recipe line as words ("+", "=", the heat, each word of a name), broken between words so it stays on the page; later lines are
        /// indented. A found material's name starts with a slot (spaces) and its first word carries the icon, so a wrapped name keeps its icon.
        /// ids: the materials before "="; result: the one after it (null: none); plus: a "+" in front.
        /// </summary>
        IEnumerable<Row> Wrap(Color color, bool plus, IEnumerable<string> ids, string result, string heat)
        {
            var words = new List<(string word, string icon)>();
            string slot = new string(' ', SlotSpaces());
            void Name(string id)
            {
                var parts = db.Material(id).name.Split(' ');
                bool icon = seedPage || discovered.Contains(id);
                for (int i = 0; i < parts.Length; i++) words.Add((i == 0 && icon ? slot + parts[i] : parts[i], i == 0 && icon ? id : null));
            }
            if (plus) words.Add(("+", null));
            bool first = true;
            foreach (var id in ids) { if (!first) words.Add(("+", null)); first = false; Name(id); }
            if (result != null) { words.Add(("=", null)); Name(result); }
            if (heat != "") words.Add((heat.Trim(), null));

            var line = new StringBuilder("  "); int indent = 2;
            var icons = new List<(int at, string id)>();
            foreach (var (word, icon) in words)
            {
                if (line.Length > indent && line.Length + 1 + word.Length > grid.wrapAt)
                {
                    yield return new Row(Plain(line.ToString()), color, icons);
                    line = new StringBuilder("     "); indent = 5; icons = new List<(int at, string id)>();
                }
                if (line.Length > indent) line.Append(' ');
                if (icon != null) icons.Add((line.Length, icon));
                line.Append(word);
            }
            yield return new Row(Plain(line.ToString()), color, icons);
        }

        /// <summary>A no-break space keeps "(heat 22)" on one line while wrapping; the fonts only have the plain one.</summary>
        static string Plain(string line) => line.Replace('\u00a0', ' ');

        public void Close()
        {
            if (!gameObject.activeSelf) return;
            gameObject.SetActive(false);
            Sfx.Play(Cue.UiBack);
            Closed?.Invoke();
        }

        // ---- the tutorial points at parts of a page (art space, top left origin) ----
        /// <summary>The cell number of a material (an unknown id, or a WorldSeed, falls back to the first).</summary>
        int IndexOf(string id) => id != null && indexOf.TryGetValue(id, out int i) ? i : 0;

        /// <summary>Opens the page of a material (its cell picked) and returns the rectangle of its cell in the grid.</summary>
        public Rect ShowMaterial(string id)
        {
            int i = IndexOf(id);
            ShowPage(cellPage[i]); Select(i);
            return CellRect(i);
        }
        /// <summary>The cell of cell number i in the grid of its page (art space).</summary>
        public Rect CellRect(int i) => new Rect(grid.x + grid.gridX + (cellSlot[i] % Cols) * grid.cell - 1, grid.y + grid.gridY + (cellSlot[i] / Cols) * grid.cell - 1, WellOut, WellOut);
        /// <summary>The cell of a material by id, without opening its page.</summary>
        public Rect CellRect(string id) => CellRect(IndexOf(id));
        /// <summary>The page's line "heat/ reactivity" and its pips.</summary>
        public Rect IndexRect => layout.indexRect;
        /// <summary>The recipe lines of the page.</summary>
        public Rect RecipesRect => layout.recipesRect;
        /// <summary>The latest hints under the grid.</summary>
        public Rect HintsRect => layout.hintsRect;

        void Select(int i)
        {
            selected = i;
            pick.transform.position = CellCentre(i);
            var m = db.Material(ids[i]);
            bool known = discovered.Contains(m.id);
            bigIcon.sprite = Art.Lib.Sprite(m.id);
            bigIcon.color = known ? Color.white : layout.unknown;
            bool locked = m.tier == 0 && !known;
            title.Text = known ? m.name : locked ? Loc.T("ui.journal.locked") : Loc.T("ui.journal.unknown");
            title.SetSize(title.Text.Length > layout.titleLongChars ? layout.titleSizeLong : layout.titleSize);
            title.transform.position = Px.At(grid.x + PageMid, grid.y + grid.pageY + (title.Text.Length > layout.titleLongChars ? layout.titleTopLong : layout.titleTop));
            sub.Text = known ? (m.tier == 0 ? Loc.T("ui.journal.sub_starter", ("kind", Loc.Upper(Loc.Kind(m.kind))), ("r", m.reactivity)) : Loc.T("ui.journal.sub_tier", ("kind", Loc.Upper(Loc.Kind(m.kind))), ("tier", m.tier), ("r", m.reactivity))) : "";
            // a starter has no rarity (nothing here); a made material shows the rarity of its tier; one not found yet shows none
            string rarity = known ? Rarities.RarityOf(m) : "";
            pageStars.Show(rarity == "" ? 0 : RarityStars.Count(rarity), Wording.RarityColor(rarity));
            pageTier.Text = rarity == "" ? "" : Wording.RarityWord(rarity);
            pageTier.Color = Wording.RarityTone(rarity);
            for (int pip = 0; pip < PipCount; pip++)
                pips[pip].color = !known ? Color.clear : pip < m.reactivity ? Art.Palette.pipOn : Art.Palette.pipOff.Alpha(0.5f);

            var text = new List<Row>();
            if (locked) { text.Add(new Row(Loc.T("ui.journal.locked_text"), Faded)); text.Add(new Row(Loc.T("ui.journal.locked_how"), Faded)); }
            else if (!known) text.Add(new Row(Loc.T("ui.journal.empty"), Faded));
            else
            {
                if (m.tier > 0)
                {
                    text.Add(new Row(Loc.T("ui.journal.made_from"), Faded));
                    foreach (var r in db.Recipes)
                        if (r.result == m.id && journal.IsKnown(r.items)) text.AddRange(Wrap(Ink, false, r.items, null, Heat(r)));
                }
                int total = 0, got = 0;
                var reactions = new List<Row>();
                foreach (var r in db.RecipesContaining(m.id))
                {
                    if (!indexOf.ContainsKey(r.result)) continue;     // a WorldSeed is never named or shown in the journal (ATHANOR 8): not listed, not counted
                    total++;
                    if (!journal.IsKnown(r.items)) continue;
                    got++;
                    var others = new List<string>(r.items);
                    others.Remove(m.id);
                    reactions.AddRange(Wrap(Teal, true, others, r.result, Heat(r)));
                }
                text.Add(new Row(total == 0 ? Loc.T("ui.journal.no_more") : Loc.T("ui.journal.reactions_found", ("got", got), ("total", total)), Faded));
                text.AddRange(reactions);
                // hints stay on the material's page until everything it does has been found
                foreach (var h in journal.OpenHints(m.id, db)) text.Add(new Row(HudView.HintLine(h, db, false), layout.hint));
            }
            ShowLines(text);
        }

        /// <summary>Writes the rows into the right-hand page's lines (the last line says how many more there are), with the icons of the recipe lines.</summary>
        void ShowLines(List<Row> text)
        {
            foreach (var icon in iconPool) icon.gameObject.SetActive(false);
            placed.Clear();
            for (int k = 0; k < LineCount; k++)
            {
                bool cut = k == LineCount - 1 && text.Count > LineCount;
                lines[k].Text = cut ? Loc.T("ui.journal.more", ("n", text.Count - LineCount + 1)) : k < text.Count ? text[k].text : "";
                lines[k].Color = cut ? Faded : k < text.Count ? text[k].color : Ink;
                if (!cut && k < text.Count && text[k].icons != null && text[k].icons.Count > 0) PlaceIcons(k, text[k].icons);
            }
        }

        /// <summary>
        /// The seed page: left, the planted seeds' icons in the grid; right, each seed's name and the recipe that made it, with the same icons as the
        /// main journal's recipe lines. An unplanted seed is not drawn or named. The Seeds button reads Back and returns to the main pages.
        /// </summary>
        void ShowSeeds()
        {
            seedPage = true;
            foreach (var c in cells) c.icon.gameObject.SetActive(false);
            foreach (var c in seedCells) c.icon.gameObject.SetActive(false);
            for (int at = 0; at < plantedNow.Count; at++)
            {
                var id = plantedNow[at];
                var cell = seedCells.Find(c => c.icon.name == id);
                if (cell == null)
                {
                    cell = Instantiate(cellPrefab, transform);
                    cell.name = "Seed " + id; cell.icon.name = id; cell.icon.sprite = Art.Lib.Sprite(id); cell.click.enabled = false;
                    seedCells.Add(cell);
                }
                cell.icon.gameObject.SetActive(true); cell.icon.transform.position = SlotCentre(at);
            }
            pick.enabled = false;
            bandTitle.SetSize(Loc.Vi ? layout.bandSizeVi : layout.bandSize); bandTitle.Text = Loc.T("ui.journal.seeds_title"); bandTitle.Color = Ink;
            groupLabel.SetKey("ui.journal.seeds"); groupLabel.Text = Loc.Upper(Loc.T("ui.journal.seeds"));
            pageLabel.Text = ""; materialsCount.Text = "";
            prevClick.gameObject.SetActive(false); nextClick.gameObject.SetActive(false);
            seeds.Text = Loc.T("ui.journal.seeds_back");
            bigIcon.sprite = null; title.Text = ""; sub.Text = ""; pageTier.Text = ""; pageStars.Show(0, Color.white);
            foreach (var pip in pips) pip.color = Color.clear;
            var text = new List<Row>();
            foreach (var id in plantedNow)
            {
                if (text.Count > 0) text.Add(new Row("", Ink));
                text.AddRange(Wrap(Ink, false, new[] { id }, null, ""));
                var r = db.Recipes.FirstOrDefault(x => x.result == id);
                if (r != null) text.AddRange(Wrap(Teal, false, r.items, null, Heat(r)));
            }
            ShowLines(text);
        }

        void ShowMaterialsCount() => materialsCount.Text = discovered.Count(indexOf.ContainsKey) + " / " + pages.Count;

        void LeaveSeeds()
        {
            seedPage = false;
            ShowMaterialsCount();     // ShowSeeds blanked it
            foreach (var c in seedCells) c.icon.gameObject.SetActive(false);
            seeds.Text = Loc.T("ui.journal.seeds");
            ShowPage(page); Select(selected);
        }

        /// <summary>Draws each icon of a line in its slot: its left edge where the slot's first space starts, centred on the height of the name's first letter, on whole pixels.</summary>
        void PlaceIcons(int k, List<(int at, string id)> icons)
        {
            var tmp = lines[k].main;
            tmp.ForceMeshUpdate();
            var info = tmp.textInfo;
            int slot = SlotSpaces();
            foreach (var (at, id) in icons)
            {
                if (at + slot >= info.characterCount) continue;
                var letter = info.characterInfo[at + slot];
                var w = tmp.transform.TransformPoint(info.characterInfo[at].origin, (letter.topLeft.y + letter.bottomLeft.y) / 2, 0);
                while (iconPool.Count <= placed.Count) { var n = Spawn.Sprite(transform, "dot", Vector3.zero, 0); n.name = "recipeIcon"; iconPool.Add(n); }
                var r = iconPool[placed.Count];
                r.sprite = Art.Lib.Sprite(id);
                r.sortingOrder = tmp.sortingOrder + 1;
                r.transform.localScale = Vector3.one * layout.iconSize / r.sprite.rect.width;
                r.transform.position = new Vector3(Mathf.Round(w.x) + layout.iconSize / 2f, Mathf.Round(w.y), 0);
                r.gameObject.SetActive(true);
                placed.Add((k, id));
            }
        }

        void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Close();
        }
    }
}
