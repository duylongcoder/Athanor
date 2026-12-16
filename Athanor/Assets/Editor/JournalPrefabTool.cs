using System;
using System.Collections.Generic;
using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using TMPro;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Builds the Journal, the Goals page and the goal toast from the shared UI kit, at the 2026-12 mock's numbers (screens.js journal() and seeds(),
    /// index.html goals()). Everything under each prefab's root is made again; the root and its view stay, so Main.unity's references hold.
    /// Safe to run again. Batch: -executeMethod Athanor.EditorTools.JournalPrefabTool.Run
    /// </summary>
    public static class JournalPrefabTool
    {
        const string Views = "Assets/Prefabs/Views/", Parts = "Assets/Prefabs/Parts/";
        const int JournalAt = 440, GoalsAt = 470, ToastAt = 490;        // sorting orders of the three frames
        const UiKit.TextStyle Small = UiKit.TextStyle.Small, Medium = UiKit.TextStyle.Medium;

        static KitColors Kit => Art.Palette.kit;
        static Color Ink => Art.Palette.ink;
        static Color C(string hex) => Px.Hex(hex);

        [MenuItem("Athanor/Journal/Build Journal, Goals And Toast")]
        public static void Run()
        {
            EditorGlobals.Inject();
            Build(Parts + "JournalCell.prefab", Cell);
            Build(Parts + "GoalRow.prefab", Goal);
            Build(Views + "Journal.prefab", JournalScreen);
            Build(Views + "Goals.prefab", GoalsScreen);
            Build(Views + "GoalToast.prefab", Toast);
            Debug.Log("JournalPrefabTool: built");
        }

        static void Build(string path, Action<Transform> fill)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                while (root.transform.childCount > 0) Object.DestroyImmediate(root.transform.GetChild(0).gameObject);
                // a part's numbers count from its own corner: it is built at the canvas's corner and stored at zero, like the screens
                bool part = path.StartsWith(Parts);
                if (part) root.transform.position = Px.At(0, 0);
                fill(root.transform);
                if (part) root.transform.position = Vector3.zero;
                UiKit.Save(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        // ---------------------------------------------------------------- parts

        static void Cell(Transform root)
        {
            var face = Rect(root, "Face", 0, 0, 25, 25, Kit.paperCell, JournalAt + 1);
            var band = Rect(root, "Rarity band", 0, 23, 25, 2, Kit.paperLine, JournalAt + 2);
            var icon = Sprite(root, "Icon", "ember_coal", 12, 11, 1, JournalAt + 3);
            var click = Click(root, 0, 0, 26, 26, JournalAt + 4);
            Set(root.GetComponent<JournalCell>(), ("face", face), ("band", band), ("icon", icon), ("click", click), ("rest", Kit.paperCell), ("lit", C("#ecd8a4")));
        }

        static void Goal(Transform root)
        {
            const int at = GoalsAt + 1;
            var box = Rect(root, "Box", 0, 4, 9, 9, Kit.paperCell, at);
            var tick = Group(root, "Tick");
            Rect(tick, "Short stroke", 2, 8, 2, 2, Color.white, at + 1); Rect(tick, "Corner", 4, 9, 1, 2, Color.white, at + 1); Rect(tick, "Long stroke", 5, 6, 2, 3, Color.white, at + 1);
            var words = Group(root, "Words");
            var text = Text(words, "Goal", Small, 14, 12, at, "", Ink);
            var count = Text(words, "Count", Small, 256, 12, at, "", Kit.paperText, Align.Right);
            var gift = Group(root, "Reward");
            var chip = UiKit.Chip(gift, "Kind", 198, 2, at, Align.Right);
            var reward = Text(gift, "Item won", Small, 256, 12, at, "", Ink, Align.Right);
            var bar = UiKit.ThinGauge(root, "Progress", 14, 17, 242, at);
            Set(root.GetComponent<GoalRow>(), ("text", text), ("count", count), ("reward", reward), ("box", box), ("tick", tick.gameObject), ("chip", chip), ("bar", bar), ("chipText", C("#fff4d8")));
        }

        // ---------------------------------------------------------------- the journal

        static void JournalScreen(Transform root)
        {
            const int on = JournalAt + 1;
            var outside = Frame(root, JournalAt);
            var header = Group(root, "Header");
            Text(header, "Title", Medium, 38, 35, on + 1, "ui.journal.title", C("#f6e3c0"), shadow: true);
            var tabs = Group(header, "Tabs");
            var materialsTab = UiKit.Tab(tabs, "Materials tab", 130, 20, 90, 26, on, "ui.journal.materials", true);
            var seedsTab = UiKit.Tab(tabs, "Seeds tab", 226, 20, 90, 26, on, "ui.journal.seeds");
            var found = Text(header, "Reactions found", Small, 345, 38, on + 1, "", Kit.muted, shadow: true);
            var close = UiKit.Link(header, "Close", 602, 37, on, "ui.common.close", Align.Right);

            var view = root.GetComponent<JournalView>();
            Set(view, ("outside", outside), ("materialsTab", materialsTab), ("seedsTab", seedsTab), ("found", found), ("close", close));
            Materials(Group(root, "Materials page"), view, on);
            Seeds(Group(root, "Seeds page"), view, on);

            Set(view, ("cellPrefab", AssetDatabase.LoadAssetAtPath<JournalCell>(Parts + "JournalCell.prefab")),
                ("layout.gridX", 43), ("layout.gridY", 54), ("layout.pitch", 27), ("layout.cell", 25),
                ("layout.rowX", 370), ("layout.rowStep", 33), ("layout.nameGap", 16), ("layout.pageRight", 594), ("layout.oneLine", 4), ("layout.upperLine", -2), ("layout.lowerLine", 10),
                ("layout.indexRect", new Rect(430, 97, 140, 15)), ("layout.recipesRect", new Rect(356, 145, 240, 156)), ("layout.hintsRect", new Rect(41, 271, 274, 53)),
                ("colors.silhouette", new Color(0.16f, 0.1f, 0.05f, 0.22f)), ("colors.wellSilhouette", new Color(0.1f, 0.06f, 0.09f, 1)), ("colors.wellUnknown", C("#4a3a3a")), ("colors.well", C("#1a1016")),
                ("colors.chipText", C("#fff4d8")), ("colors.kindChip", Ink), ("colors.result", C("#0f6a6a")), ("colors.pipOn", C("#e88a2c")), ("colors.pipHot", C("#d8421c")), ("colors.hotFrom", 8),
                ("colors.seedRest", C("#dfc48c")), ("colors.seedOpen", C("#e8d09a")),
                // the order of Kind: Ore, Metal, Crystal, Powder, Potion, Plant, Beast
                ("colors.kinds", new[] { C("#f0a05a"), C("#c8d0e0"), C("#f0b0ff"), C("#d8c49a"), C("#8fd0ff"), C("#9be36a"), C("#ff9a8a") }));
        }

        static void Materials(Transform page, JournalView view, int on)
        {
            var grid = Group(page, "Grid");
            var cells = Group(grid, "Cells");
            var pick = Sprite(grid, "Selected", "journal_pick", 55, 66, 1, on + 3);

            var hints = Group(page, "Latest hints");
            Text(hints, "Caption", Small, 43, 281, on, "ui.journal.latest_hints", Kit.paperCaption);
            var hovered = Text(hints, "Pointed at", Small, 312, 281, on, "", Ink, Align.Right);
            var none = Text(hints, "No hints yet", Small, 43, 300, on, "ui.journal.hint_empty", Kit.paperCaption);
            var hintCells = new JournalCell[2]; var hintTexts = new Label[2];
            for (int i = 0; i < 2; i++)
            {
                var line = Group(hints, "Hint " + i);
                hintCells[i] = Picture(line, "Material", 54, 296 + i * 19);
                hintCells[i].click.size = new Vector2(270, 19); hintCells[i].click.offset = new Vector2(135, -11);      // the whole line
                Keep(hintCells[i].click);
                hintTexts[i] = Text(line, "Words", Small, 70, 300 + i * 19, on + 3, "", C("#5a2a80"));
            }

            var one = Group(page, "Selected material");
            var picture = Group(one, "Picture");
            var (well, glow, icon) = Well(picture, 359, 56, 62, on);
            var title = Text(one, "Name", Medium, 432, 70, on, "", Ink);
            var note = Text(one, "How to find it", Small, 432, 88, on, "", Art.Palette.faded, width: 160, lineHeight: 13);
            var facts = Group(one, "Facts");
            var kind = UiKit.Chip(facts, "Kind", 432, 78, on); var rarity = UiKit.Chip(facts, "Rarity", 476, 78, on);
            var index = Text(facts, "Reaction index", Small, 432, 108, on, "", Kit.paperText);
            var pipGroup = Group(facts, "Index pips");
            var pips = Enumerable.Range(0, ContentDb.MaxReactivity).Select(i => Rect(pipGroup, "Pip " + (i + 1), 496 + i * 7, 101, 5, 7, Kit.paperCell, on)).ToArray();

            var reactions = Group(page, "Reactions");
            var caption = UiKit.Header(reactions, "Caption", 359, 129, 234, on, "", true);
            var pager = PaperLink(reactions, "Next lines", 593, 138, on, "", Align.Right);
            var rowGroup = Group(reactions, "Lines");
            var rows = Enumerable.Range(0, 6).Select(i => Row(rowGroup, "Line " + i, 158 + i * 26, on)).ToArray();
            var unknown = Group(reactions, "Still to find");
            var boxes = Group(unknown, "Cells"); var unknownCells = new GameObject[8];
            for (int i = 0; i < unknownCells.Length; i++)
            {
                var cell = Group(boxes, "Unknown " + i); unknownCells[i] = cell.gameObject;
                Rect(cell, "Face", 359 + i * 17, 302, 14, 14, Kit.paperCell, on);
                Text(cell, "Mark", Small, 366 + i * 17, 313, on + 1, "", Kit.paperCaption, Align.Centre).Text = "?";
            }
            var left = Text(unknown, "How many", Small, 593, 313, on, "", Kit.paperCaption, Align.Right);

            Set(view, ("materialsPage", page.gameObject), ("cellGroup", cells), ("pick", pick), ("hovered", hovered), ("noHints", none), ("hintCells", hintCells), ("hintTexts", hintTexts),
                ("bigWell", well), ("bigGlow", glow), ("bigIcon", icon), ("title", title), ("note", note), ("index", index), ("kindChip", kind), ("rarityChip", rarity), ("pips", pips),
                ("knownGroup", facts.gameObject), ("reactionsGroup", reactions.gameObject), ("unknownGroup", unknown.gameObject), ("reactionsHeader", caption), ("pager", pager), ("rows", rows),
                ("unknownCells", unknownCells), ("unknownText", left));
        }

        static void Seeds(Transform page, JournalView view, int on)
        {
            var cards = Group(page, "Seeds");
            var seeds = new JournalSeed[3];
            for (int s = 0; s < 3; s++)
            {
                int y = 58 + s * 84;
                var card = Group(cards, "Seed " + s);
                var face = Rect(card, "Face", 40, y, 274, 76, C("#dfc48c"), on);
                var (well, glow, icon) = Well(Group(card, "Picture"), 46, y + 8, 60, on + 1);
                var words = Group(card, "Words");
                var name = Text(words, "Name", Medium, 116, y + 22, on + 2, "", Ink);
                var depth = Text(words, "Deepest planting", Small, 116, y + 38, on + 2, "", Art.Palette.faded);
                var boxes = Group(card, "Chapters");
                var chapters = Enumerable.Range(0, 8).Select(i => Chapter(boxes, "Chapter " + (i + 1), 116 + i * 22, y + 48, 18, on + 2, false)).ToArray();
                seeds[s] = card.gameObject.AddComponent<JournalSeed>();
                Set(seeds[s], ("face", face), ("well", well), ("glow", glow), ("icon", icon), ("title", name), ("depth", depth), ("chapters", chapters), ("click", Click(card, 40, y, 274, 76, on)));
            }

            var open = Group(page, "Open seed");
            var heading = Group(open, "Heading");
            var seedTitle = Text(heading, "Name", Medium, 475, 70, on, "", Ink, Align.Centre);
            var count = Text(heading, "Chapters found", Small, 475, 86, on, "", Kit.paperCaption, Align.Centre);
            UiKit.Divider(heading, "Rule", 359, 92, 234, on, true);

            var list = Group(open, "Chapter list");
            var opening = new[] { Text(list, "Opening 1", Small, 359, 108, on, "", Ink), Text(list, "Opening 2", Small, 359, 122, on, "", Ink) };
            var lineGroup = Group(list, "Chapters");
            var lines = Enumerable.Range(0, 8).Select(i => Chapter(lineGroup, "Chapter " + (i + 1), 359, 133 + i * 18, 14, on, true)).ToArray();
            var recipe = Row(list, "Its recipe", 299, on);

            var chapter = Group(open, "Open chapter");
            var chapterTitle = Text(chapter, "Title", Medium, 475, 122, on, "", Ink, Align.Centre);
            var chip = UiKit.Chip(chapter, "Rarity", 475, 130, on, Align.Centre);
            var text = Text(chapter, "Text", Medium, 359, 172, on, "", Ink, width: 234, lineHeight: 18);
            text.main.paragraphSpacing = 60; EditorUtility.SetDirty(text.main);
            var back = PaperLink(chapter, "Back", 359, 313, on, "ui.journal.seeds_back", Align.Left);

            Set(view, ("seedsPage", page.gameObject), ("seeds", seeds), ("seedTitle", seedTitle), ("seedCount", count), ("openingLines", opening), ("chapterList", list.gameObject), ("openChapter", chapter.gameObject),
                ("chapterRows", lines), ("seedRecipe", recipe), ("chapterTitle", chapterTitle), ("chapterText", text), ("chapterChip", chip), ("chapterBack", back));
            page.gameObject.SetActive(false); chapter.gameObject.SetActive(false);
        }

        /// <summary>A line of a page whose pictures stand at height y: six pictures, the signs between them, the result's name, the heat, or a hint's words.</summary>
        static JournalRow Row(Transform parent, string name, int y, int on)
        {
            var line = Group(parent, name);
            line.position = Px.At(0, y);
            var pictures = Group(line, "Pictures"); var signs = Group(line, "Signs"); var words = Group(line, "Words");
            var row = line.gameObject.AddComponent<JournalRow>();
            Set(row, ("cells", Enumerable.Range(0, 6).Select(k => Picture(pictures, "Picture " + k, 370 + k * 33, y)).ToArray()),
                ("signs", Enumerable.Range(0, 5).Select(k => Text(signs, "Sign " + k, Small, 384 + k * 33, y + 4, on, "", Kit.paperCaption)).ToArray()),
                ("result", Text(words, "Result", Small, 419, y + 4, on, "", Ink)), ("heat", Text(words, "Heat", Small, 419, y + 4, on, "", C("#a8481c"))),
                ("hint", Text(words, "Hint", Small, 359, y + 4, on, "", C("#5a2a80"))));
            return row;
        }

        /// <summary>A material's picture centred on (x, y), without a face until it is pointed at.</summary>
        static JournalCell Picture(Transform parent, string name, int x, int y)
        {
            var cell = (JournalCell)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<JournalCell>(Parts + "JournalCell.prefab"), parent);
            cell.name = name; cell.transform.position = Px.At(x - 12, y - 11);
            Keep(cell.gameObject); Keep(cell.transform);
            Set(cell, ("rest", Color.clear));
            cell.face.color = cell.band.color = Color.clear; Keep(cell.face); Keep(cell.band);
            return cell;
        }

        /// <summary>A chapter's numbered box, 14 high; line: with its first words beside it, all of it clickable.</summary>
        static JournalChapter Chapter(Transform parent, string name, int x, int y, int w, int on, bool line)
        {
            var box = Group(parent, name);
            var face = Rect(box, "Face", x, y, w, 14, Kit.paperCell, on);
            var shine = Rect(box, "Shine", x, y, w, 2, new Color(1, 1, 1, 0.4f), on + 1);
            var number = Text(box, "Number", Small, x + w / 2, y + 11, on + 2, "", C("#fff4d8"), Align.Centre);
            Label words = null;
            if (line)
            {
                words = Text(box, "First words", Small, x + 20, y + 11, on, "", Kit.paperText);
                words.main.rectTransform.sizeDelta = new Vector2(214, 14); words.main.overflowMode = TextOverflowModes.Ellipsis;
                EditorUtility.SetDirty(words.main);
            }
            var chapter = box.gameObject.AddComponent<JournalChapter>();
            Set(chapter, ("face", face), ("shine", shine), ("number", number), ("text", words), ("rest", Kit.paperText), ("lit", C("#c8481c")),
                ("click", Click(box, x, y - 2, line ? 234 : w, 18, on + 3)));
            return chapter;
        }

        /// <summary>A dark window with a brown rim, a glow and a picture at twice its size.</summary>
        static (SpriteRenderer well, SpriteRenderer glow, SpriteRenderer icon) Well(Transform group, int x, int y, int size, int on)
        {
            Rect(group, "Rim", x, y, size, size, C("#8a5a2c"), on);
            var well = Rect(group, "Well", x + 1, y + 1, size - 2, size - 2, C("#1a1016"), on + 1);
            var glow = Spawn.Sprite(group, "glow", Px.Mid(x, y, size, size), on + 2, AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Shaders/Glow.mat"));
            glow.name = "Glow"; glow.transform.localScale = Vector3.one * (size - 2) / glow.sprite.rect.width; glow.color = C("#ffe08a").Alpha(0.6f);
            return (well, glow, Sprite(group, "Icon", "worldseed_flowing", x + size / 2, y + size / 2, 2, on + 3));
        }

        // ---------------------------------------------------------------- goals and the toast

        static void GoalsScreen(Transform root)
        {
            const int on = GoalsAt + 1;
            var outside = Frame(root, GoalsAt);
            var header = Group(root, "Header");
            Text(header, "Title", Medium, 38, 35, on + 1, "ui.goals.title", C("#f6e3c0"), shadow: true);
            var found = Text(header, "Goals complete", Small, 320, 35, on + 1, "", Kit.muted, Align.Centre, true);
            var close = UiKit.Link(header, "Close", 602, 37, on, "ui.common.close", Align.Right);
            var body = Group(root, "Body");
            var heads = Group(body, "Captions");
            Set(root.GetComponent<GoalsView>(), ("outside", outside), ("found", found), ("close", close), ("rowGroup", Group(body, "Goals")),
                ("rowPrefab", AssetDatabase.LoadAssetAtPath<GoalRow>(Parts + "GoalRow.prefab")),
                ("heads", new[] { Rarities.Uncommon, Rarities.Legendary, Rarities.Rare }.Select((r, i) => UiKit.Header(heads, r, i == 2 ? 336 : 45, 50, 256, on, "", true)).ToArray()),
                ("layout.leftX", 45), ("layout.rightX", 336), ("layout.top", 50), ("layout.headH", 15), ("layout.rowH", 20), ("layout.gap", 7));
        }

        static void Toast(Transform root)
        {
            const int x = 160, y = 4, w = 320, h = 40, on = ToastAt + 2;
            var panel = Group(root, "Panel");
            panel.position = Px.Mid(x, y, w, h);
            UiKit.WoodPanel(Group(panel, "Frame"), "Wood", x, y, w, h, ToastAt);
            var icon = Sprite(Group(panel, "Reward"), "Icon", "ember_coal", x + 22, y + 20, 1, on);
            var words = Group(panel, "Words");
            var title = Text(words, "Goal", Small, x + 42, y + 14, on, "", Kit.caption, shadow: true);
            var line = Text(words, "Unlocked", Medium, x + 42, y + 31, on, "", Kit.text, shadow: true);
            Set(root.GetComponent<GoalToast>(), ("panel", panel), ("icon", icon), ("title", title), ("line", line), ("click", Click(panel, x, y, w, h, ToastAt)),
                ("layout.x", (float)x), ("layout.y", (float)y), ("layout.width", (float)w), ("layout.height", (float)h));
            panel.gameObject.SetActive(false);
        }

        // ---------------------------------------------------------------- helpers

        /// <summary>The dark screen (its click is the "click outside") and the open book of wood and paper, which keeps clicks from going through.</summary>
        static Clickable Frame(Transform root, int at)
        {
            var frame = Group(root, "Frame");
            var shade = UiKit.Shade(frame, "Shade", 1, at - 1);
            var book = Sprite(frame, "Book", "goals", Px.W / 2, Px.H / 2, 1, at);
            Spawn.Click(book.gameObject, book.sprite.rect.size, at);
            return shade.GetComponent<Clickable>();
        }

        static Transform Group(Transform parent, string name) => Spawn.Root(name, parent);

        static SpriteRenderer Rect(Transform parent, string name, int x, int y, int w, int h, Color color, int order)
        {
            var r = Spawn.Rect(parent, x, y, w, h, color, order); r.name = name;
            return r;
        }

        /// <summary>A sprite centred on (x, y) at a whole scale.</summary>
        static SpriteRenderer Sprite(Transform parent, string name, string sprite, int x, int y, int scale, int order)
        {
            var r = Spawn.Sprite(parent, sprite, Px.At(x, y), order);
            r.name = name; r.transform.localScale = new Vector3(scale, scale, 1);
            return r;
        }

        /// <summary>A label; on paper unless it has a shadow.</summary>
        static Label Text(Transform parent, string name, UiKit.TextStyle style, int x, int baseline, int order, string key, Color color, Align align = Align.Left, bool shadow = false, int width = 0, int lineHeight = 0) =>
            UiKit.Text(parent, name, style, x, baseline, order, key, color, align, shadow, width, lineHeight);

        /// <summary>The kit's link in ink: its usual colours are for wood.</summary>
        static KitLink PaperLink(Transform parent, string name, int x, int baseline, int order, string key, Align side)
        {
            var link = UiKit.Link(parent, name, x, baseline, order, key, side);
            Set(link, ("normal", Kit.paperCaption), ("hover", C("#c8481c")));
            link.Text.shadow.gameObject.SetActive(false);
            return link;
        }

        static Clickable Click(Transform on, int x, int y, int w, int h, int order)
        {
            var c = on.TryGetComponent<Clickable>(out var old) ? old : on.gameObject.AddComponent<Clickable>();
            c.size = new Vector2(w, h); c.order = order;
            c.offset = Px.Mid(x, y, w, h) - on.position;
            return c;
        }

        static void Keep(Object o) => PrefabUtility.RecordPrefabInstancePropertyModifications(o);

        static void Set(Component c, params (string field, object value)[] values)
        {
            var so = new SerializedObject(c);
            foreach (var (field, value) in values)
            {
                var p = so.FindProperty(field) ?? throw new Exception(c.GetType().Name + " has no field " + field);
                if (value is Array list)
                {
                    p.arraySize = list.Length;
                    for (int i = 0; i < list.Length; i++) Put(p.GetArrayElementAtIndex(i), list.GetValue(i));
                }
                else Put(p, value);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Put(SerializedProperty p, object value)
        {
            switch (value)
            {
                case Color color: p.colorValue = color; break;
                case Rect rect: p.rectValue = rect; break;
                case int n: p.intValue = n; break;
                case float f: p.floatValue = f; break;
                default: p.objectReferenceValue = (Object)value; break;
            }
        }
    }
}
