using System;
using Athanor.Game;
using Athanor.Gameplay;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using S = Athanor.EditorTools.UiKit.TextStyle;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Builds the event, the card choice, the seed choice and the run summary from the shared kit, at the numbers of the 2026-12 mock
    /// (screens.js eventView, cards, niche). Each prefab keeps its file and its root object, so what Main.unity points at stays;
    /// everything under the root is made anew. Idempotent. Batch: -executeMethod Athanor.EditorTools.ChoicePrefabTool.Run
    /// </summary>
    public static class ChoicePrefabTool
    {
        const string Views = "Assets/Prefabs/Views/";
        // Between the story cutscene (to 432), which stays up behind the catalyst choice, and the Goals page (from 469).
        const int Base = 433;
        static KitColors C => Art.Palette.kit;

        [MenuItem("Athanor/UI Kit/Build Choice Screens")]
        public static void Run()
        {
            EditorGlobals.Inject();
            Loc.Set(Loc.English);
            Build<EventView>("Event", Event);
            Build<CatalystChoiceView>("CatalystChoice", Cards);
            Build<SeedChoiceView>("SeedChoice", Seed);
            Build<RunOverView>("RunOver", Summary);
            AssetDatabase.SaveAssets();
            Debug.Log("ChoicePrefabTool: built Event, CatalystChoice, SeedChoice, RunOver");
        }

        static void Build<T>(string name, Action<Transform, SerializedObject> fill) where T : MonoBehaviour
        {
            string path = Views + name + ".prefab";
            bool old = AssetDatabase.LoadAssetAtPath<GameObject>(path) != null;
            var root = old ? PrefabUtility.LoadPrefabContents(path) : new GameObject(name);
            try
            {
                if (!old) { root.AddComponent<T>(); }
                for (int i = root.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(root.transform.GetChild(i).gameObject);
                var so = new SerializedObject(root.GetComponent<T>());
                fill(root.transform, so);
                so.ApplyModifiedPropertiesWithoutUndo();
                if (!old) root.SetActive(false);
                UiKit.Save(root, path);
            }
            finally { if (old) PrefabUtility.UnloadPrefabContents(root); else Object.DestroyImmediate(root); }
        }

        // ---------------------------------------------------------------- the event

        static void Event(Transform root, SerializedObject so)
        {
            const int X = 236, Y = 46, W = 332;
            Set(so, "shade", UiKit.Shade(root, "Shade", 0.72f, Base));
            var body = Group(root, "Body"); Set(so, "body", body);
            Set(so, "halo", Glow(body, "Halo", 320, 180, 280, Color.white.Alpha(0.1f), Base + 1));
            UiKit.WoodPanel(Group(body, "Frame"), "Panel", 60, Y, 520, 264, Base + 1);
            Set(so, "niche", Niche(body, 72, Y + 12, Base + 6));
            int on = Base + 8;
            var head = Group(body, "Header", 60, Y);
            Set(so, "kind", UiKit.Chip(head, "Type", X, Y + 14, on));
            Set(so, "depth", UiKit.Text(head, "Depth", S.Small, X + W, Y + 25, on, "", C.muted, Align.Right));
            Set(so, "heading", UiKit.Text(head, "Name", S.Big, X, Y + 56, on, "", C.title));
            var words = Group(body, "Text");
            Set(so, "text", UiKit.Text(words, "Story", S.Small, X, Y + 78, on, "", C.text, Align.Left, true, W, 16));
            Set(so, "outcome", UiKit.Text(words, "Outcome", S.Small, X, Y + 84, on, "", Px.Hex("#fff0c8"), Align.Left, true, W, 16));

            var options = Group(body, "Options", 60, Y);
            Size(so, "rows", 3);
            for (int i = 0; i < 3; i++)
            {
                string row = "rows.Array.data[" + i + "].";
                var b = UiKit.SecondaryButton(options, "Option " + i, X, Y + 252 - (3 - i) * 44, W, 40, on, "");
                b.Text.gameObject.SetActive(false);            // a centred line; an option's words start at the left, over its badges
                int top = Y + 252 - (3 - i) * 44;
                Set(so, row + "button", b);
                Set(so, row + "label", UiKit.Text(b.transform, "Words", S.Small, X + 12, top + 16, on + UiKit.Step, "", C.text));
                var chips = Group(b.transform, "Badges");
                Size(so, row + "chips", 4);
                for (int k = 0; k < 4; k++) Chip(so, row + "chips.Array.data[" + k + "].", chips, X + 12 + k * 60, top + 21, on + UiKit.Step);
            }
            var notes = Group(body, "Results");
            Size(so, "notes", 4);
            for (int i = 0; i < 4; i++) Chip(so, "notes.Array.data[" + i + "].", notes, X, Y + 128 + i * 22, on);
            Set(so, "proceed", UiKit.PrimaryButton(Group(body, "Footer"), "Continue", X, Y + 222, W, 30, on, "ui.common.continue"));

            Dialog(so, 0.72f);
            Set(so, "timing.noteFlash", new Vector2(0.12f, 0.25f)); Set(so, "timing.noteSlide", 0.25f); Set(so, "timing.noteStagger", 0.12f);
            foreach (var (n, v) in new[] { ("optionsBottom", 252), ("optionStep", 44), ("labelAlone", 24), ("labelOver", 16), ("chipX", 12), ("chipGap", 4), ("nameBig", 56), ("nameSmall", 50), ("nameWidth", W) })
                Set(so, "layout." + n, v);
            foreach (var (n, c) in new[] { ("goodFace", "#1f3a1c"), ("goodText", "#c8f0a0"), ("goodEdge", "#7fd05a"), ("badFace", "#4a1a16"), ("badText", "#ffb0a0"), ("badEdge", "#ff6a4a"), ("chanceFace", "#3a2c14") })
                Set(so, "chipColors." + n, Px.Hex(c));
            var types = new[] { ("Choice", "#e8a85a"), ("Gamble", "#f0e0b0"), ("Find", "#ffd35a"), ("Shrine", "#b08cff"), ("Hazard", "#ff6a3a"), ("Boon", "#6ee6c8"), ("Lore", "#d8c090") };
            Size(so, "typeColors", types.Length);
            for (int i = 0; i < types.Length; i++) { Set(so, "typeColors.Array.data[" + i + "].type", types[i].Item1); Set(so, "typeColors.Array.data[" + i + "].color", Px.Hex(types[i].Item2)); }
        }

        static void Chip(SerializedObject so, string at, Transform parent, int x, int y, int order)
        {
            var chip = UiKit.Chip(parent, "Badge", x, y, order);
            var edge = Spawn.Rect(chip.transform, x, y, 2, 14, Color.white, order + UiKit.Step);
            edge.name = "Edge";
            Set(so, at + "chip", chip); Set(so, at + "edge", edge);
        }

        /// <summary>How every dialog here comes in and goes.</summary>
        static void Dialog(SerializedObject so, float shade)
        {
            foreach (var (n, v) in new[] { ("fadeIn", 0.35f), ("fadeOut", 0.2f), ("slide", 0.35f), ("shadeAlpha", shade), ("slideFrom", -40f) })
                if (so.FindProperty("timing." + n) != null) Set(so, "timing." + n, v);
        }

        // ---------------------------------------------------------------- the niche

        /// <summary>The wall niche (150x240); takes 12 orders from order up.</summary>
        static WallNiche Niche(Transform parent, int x, int y, int order)
        {
            const int W = WallNiche.W, H = WallNiche.H; int cx = x + W / 2;
            var root = Group(parent, "Niche", x, y);
            var so = new SerializedObject(root.gameObject.AddComponent<WallNiche>());
            var wall = Group(root, "Wall");
            Rect(wall, "Border", x - 2, y - 2, W + 4, H + 4, "#6b4528", order);
            Rect(wall, "Mortar", x, y, W, H, "#120c12", order + 1);
            var bricks = Group(wall, "Bricks");
            for (int row = 0; row * 14 < H; row++)
                for (int col = -1; col * 28 < W; col++)
                {
                    int x0 = Mathf.Max(0, col * 28 + row % 2 * 14), x1 = Mathf.Min(W, col * 28 + row % 2 * 14 + 27), h = Mathf.Min(13, H - row * 14);
                    if (x1 > x0) Rect(bricks, "Brick", x + x0, y + row * 14, x1 - x0, h, (row * 7 + col * 3 + 30) % 5 == 0 ? "#2a2028" : "#241a22", order + 2);
                }
            // the arch, in rows of two pixels: half an ellipse of 52x46 over a straight hole
            var arch = Group(wall, "Arch"); int top = 70;
            for (int edge = 1; edge >= 0; edge--)
            {
                int rx = 52 + edge * 2, ry = 46 + edge * 2; string color = edge == 1 ? "#4a3a3c" : "#0c070c";
                for (int dy = -ry; dy < 0; dy += 2)
                {
                    int half = Mathf.RoundToInt(rx * Mathf.Sqrt(1 - (float)(dy + 1) * (dy + 1) / (ry * ry)));
                    Rect(arch, edge == 1 ? "Rim" : "Hole", cx - half, y + top + dy, half * 2, 2, color, order + 4 - edge);
                }
                Rect(arch, edge == 1 ? "Rim" : "Hole", cx - rx, y + top, rx * 2, H - 30 - top, color, order + 4 - edge);
            }
            var plinth = Group(wall, "Pedestal"); int floor = y + H - 30;
            Rect(plinth, "Base", cx - 42, floor - 8, 84, 8, "#3c3034", order + 5);
            Rect(plinth, "Block", cx - 32, floor - 34, 64, 26, "#5a4a4c", order + 5);
            Rect(plinth, "Top", cx - 36, floor - 38, 72, 4, "#8a7474", order + 5);
            Rect(wall, "Sill", x, floor, W, 30, "#3c3034", order + 5);
            Rect(wall, "Sill Edge", x, floor, W, 2, "#5a4a4c", order + 6);

            var lights = Group(root, "Lights");
            Set(so, "glow", Glow(lights, "Glow", x + WallNiche.LightX, y + WallNiche.LightY, 72, Color.white, order + 7));
            var rays = Group(lights, "Rays", x + WallNiche.LightX, y + WallNiche.LightY); Set(so, "rays", rays);
            Size(so, "beams", 5);
            for (int i = 0; i < 5; i++)
            {
                var beam = Spawn.Sprite(rays, "ray", rays.position, order + 7, GlowMaterial);
                beam.name = "Beam " + i; beam.transform.localRotation = Quaternion.Euler(0, 0, i * 36);
                Set(so, "beams.Array.data[" + i + "]", beam);
            }
            Size(so, "sides", 2);
            for (int i = 0; i < 2; i++) Set(so, "sides.Array.data[" + i + "]", Glow(lights, i == 0 ? "Left Light" : "Right Light", cx + (i == 0 ? -34 : 34), y + WallNiche.LightY, 34, Px.Hex(i == 0 ? "#6ee6c8" : "#ff9a3c"), order + 7));
            var candles = Group(root, "Candles"); Set(so, "candles", candles.gameObject);
            Size(so, "flames", 4); Size(so, "flameGlows", 4);
            for (int i = 0; i < 4; i++)
            {
                int px = cx + new[] { -46, -38, 38, 46 }[i], tall = i == 0 || i == 3 ? 14 : 10;
                var candle = Group(candles, "Candle " + i, px, floor);
                Rect(candle, "Wax", px - 2, floor - tall, 4, tall, "#d8c8a0", order + 8);
                var flame = Group(candle, "Flame", px, floor - tall + 9);
                var fire = Rect(flame, "Fire", px - 1, floor - tall - 5, 2, 4, "#ffd35a", order + 9); fire.transform.localPosition = new Vector3(0, 12, 0);
                Set(so, "flames.Array.data[" + i + "]", fire);
                Set(so, "flameGlows.Array.data[" + i + "]", Glow(candle, "Glow", px, floor - tall - 3, 14, Px.Hex("#ffb04a"), order + 7));
            }
            var thing = Group(root, "Thing");
            Rect(thing, "Shadow", cx - 18, floor - 39, 36, 2, "#060308", order + 8);
            var icon = Spawn.Sprite(thing, "evt_boon", Px.At(cx, y + WallNiche.LightY + 14), order + 10); icon.name = "Icon";
            icon.transform.localScale = new Vector3(3, 3, 1);
            Set(so, "icon", icon);
            var motes = Group(root, "Motes");
            Size(so, "motes", 24);
            for (int i = 0; i < 24; i++) Set(so, "motes.Array.data[" + i + "]", Rect(motes, "Mote", x + 4 + i * 6, y + 20 + i * 8, i % 3 == 0 ? 2 : 1, i % 3 == 0 ? 2 : 1, "#ffffff", order + 11));
            Set(so, "grit", Px.Hex("#a89088"));
            so.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<WallNiche>();
        }

        // ---------------------------------------------------------------- the card choice

        static void Cards(Transform root, SerializedObject so)
        {
            const int W = 126, H = 178, Y0 = 82, Step = 138, X0 = 50;
            Set(so, "shade", UiKit.Shade(root, "Shade", 0.76f, Base));
            var head = Group(root, "Header");
            Set(so, "over", UiKit.Text(head, "Cleared", S.Small, 320, 24, Base + 2, "", Px.Hex("#e0a860"), Align.Centre));
            Set(so, "heading", UiKit.Text(head, "Title", S.Big, 320, 52, Base + 2, "", C.title, Align.Centre));
            Set(so, "sub", UiKit.Text(head, "Line", S.Small, 320, 70, Base + 2, "", C.muted, Align.Centre));

            var strip = Group(root, "Held");
            Set(so, "heldGroup", strip.gameObject);
            UiKit.WoodPanel(strip, "Strip", 218, 296, 204, 46, Base + 1);
            Size(so, "held", 6);
            for (int i = 0; i < 6; i++) Set(so, "held.Array.data[" + i + "]", UiKit.Slot(strip, "Slot " + i, 229 + i * 31, 305, 26, Base + 6));
            Set(so, "keep", UiKit.SecondaryButton(strip, "Keep all", 432, 307, 124, 24, Base + 6, ""));
            var note = Group(strip, "Note"); Set(so, "noteGroup", note.gameObject);
            Set(so, "noteFace", Rect(note, "Face", 220, 277, 200, 16, "#120c12", Base + 12));
            Set(so, "note", UiKit.Text(note, "Words", S.Small, 320, 289, Base + 14, "", C.text, Align.Centre));

            int on = Base + 15;
            var cards = Group(root, "Cards");
            Size(so, "cards", 3);
            for (int i = 0; i < 3; i++)
            {
                string at = "cards.Array.data[" + i + "].";
                var face = UiKit.CardFace(cards, "Card " + i, X0 + i * Step, Y0, W, H, on);
                Set(so, at + "face", face);
                var bench = Group(face.transform, "Tile Bench"); Set(so, at + "bench", bench.gameObject);
                Size(so, at + "tiles", Bench.TileCount);
                for (int k = 0; k < Bench.TileCount; k++)
                {
                    var tile = Spawn.Sprite(bench, "mini_tile", Px.Mid(X0 + i * Step + 112 + k % 3 * 8, Y0 + 27 + k / 3 * 7, 6, 5), on + UiKit.Step);
                    tile.name = "Tile " + k;
                    Set(so, at + "tiles.Array.data[" + k + "]", tile);
                }
                bench.gameObject.SetActive(false);
            }
            int sx = X0 + 3 * Step;
            var seal = Group(cards, "Sealed Card", sx, Y0); Set(so, "sealedCard", seal);
            var turn = Group(seal, "Turn", sx + W / 2, Y0 + H / 2); Set(so, "sealedTurn", turn);
            Set(so, "sealedBack", UiKit.CardBack(turn, "Back", sx, Y0, W, H, on));
            Set(so, "sealedFace", UiKit.CardFace(turn, "Face", sx, Y0, W, H, on));
            var ash = Group(turn, "Ash"); Set(so, "sealedAsh", ash.gameObject);
            Rect(ash, "Edge", sx, Y0, W, H, "#5a504a", on);
            Rect(ash, "Face", sx + 2, Y0 + 2, W - 4, H - 4, "#1c1816", on + 1);
            var flakes = Group(ash, "Flakes", sx, Y0);
            Size(so, "ashes", 22);
            for (int i = 0; i < 22; i++) Set(so, "ashes.Array.data[" + i + "]", Rect(flakes, "Flake", sx + 8 + i * 47 % 108, Y0 + 20 + i * 37 % 130, 2, 2, "#8a7e76", on + 2));
            UiKit.Text(ash, "Title", S.Medium, sx + W / 2, Y0 + 84, on + 4, "ui.sealed.ash_title", Px.Hex("#c8b8a8"), Align.Centre);
            UiKit.Text(ash, "Line", S.Small, sx + W / 2, Y0 + 104, on + 4, "ui.sealed.ash_body", Px.Hex("#9a8a7c"), Align.Centre);
            Set(so, "sealedOdds", UiKit.Text(cards, "Sealed Odds", S.Small, sx + W, 275, Base + 2, "", C.muted, Align.Right));
            Set(so, "proceed", UiKit.PrimaryButton(Group(root, "Footer"), "Continue", 265, 264, 110, 26, on, "ui.common.continue"));

            Row(so, "cardRow", W, H, Step - W, Y0); Row(so, "aspectRow", 150, 196, 18, Y0);
            foreach (var (n, v) in new[] { ("shade", 0.2f), ("dealFly", 0.34f), ("stagger", 0.09f), ("away", 0.25f), ("centre", 0.35f), ("sealWait", 0.5f), ("turn", 0.4f), ("take", 0.35f), ("fadeOut", 0.2f) }) Set(so, "timing." + n, v);
            Set(so, "timing.pickFlash", new Vector2(0.22f, 0.35f));
            foreach (var (n, v) in new[] { ("dim", 0.76f), ("startDrop", -260f), ("fallDrop", -300f), ("hoverLift", 6f), ("liftSpeed", 80f), ("takeScale", 0.2f) }) Set(so, "layout." + n, v);
            Set(so, "layout.cost", Px.Hex("#ff8a6a")); Set(so, "layout.aspect", Px.Hex("#6ee6c8")); Set(so, "layout.tradeOff", Px.Hex("#ff8a4a"));
            Burst(so, "layout.pickBurst", 40, new Color(2.2f, 1.7f, 0.6f), 150, 0.8f, on + UiKit.Step + 2, 60);
        }

        static void Row(SerializedObject so, string name, int w, int h, int gap, int top)
        {
            Set(so, name + ".width", w); Set(so, name + ".height", h); Set(so, name + ".gap", gap); Set(so, name + ".top", top);
        }

        static void Burst(SerializedObject so, string at, int count, Color color, float speed, float life, int order, float gravity)
        {
            Set(so, at + ".count", count); Set(so, at + ".color", color); Set(so, at + ".speed", speed); Set(so, at + ".life", life); Set(so, at + ".order", order); Set(so, at + ".gravity", gravity);
        }

        // ---------------------------------------------------------------- plant or carry

        static void Seed(Transform root, SerializedObject so)
        {
            const int X = 236, Y = 46, W = 332, BoxW = 162, Right = X + W - BoxW;
            Set(so, "shade", UiKit.Shade(root, "Shade", 0.72f, Base));
            var body = Group(root, "Body"); Set(so, "body", body);
            UiKit.WoodPanel(Group(body, "Frame"), "Panel", 60, Y, 520, 264, Base + 1);
            Set(so, "niche", Niche(body, 72, Y + 12, Base + 6));
            int on = Base + 8;
            var head = Group(body, "Header");
            Set(so, "seedName", UiKit.Chip(head, "Seed", X, Y + 14, on));
            Set(so, "depth", UiKit.Text(head, "Depth", S.Small, X + W, Y + 25, on, "", C.muted, Align.Right));
            Set(so, "heading", UiKit.Text(head, "Title", S.Big, X, Y + 56, on, "", C.title));
            Set(so, "line", UiKit.Text(head, "Line", S.Small, X, Y + 74, on, "", C.text));
            var options = Group(body, "Options"); Set(so, "options", options.gameObject);
            var left = Box(options, "Plant Here", X, Y + 86, BoxW, 118, on);
            Set(so, "chapters", UiKit.Text(left, "Chapters", S.Medium, X + 8, Y + 112, on + 3, "", C.hover));
            Set(so, "plantHint", UiKit.Text(left, "What It Does", S.Small, X + 8, Y + 132, on + 3, "", C.text, Align.Left, true, BoxW - 14));
            var right = Box(options, "Carry On", Right, Y + 86, BoxW, 118, on);
            Set(so, "mult", UiKit.Text(right, "Multiplier", S.Medium, Right + 8, Y + 112, on + 3, "", C.hover));
            Set(so, "multHint", UiKit.Text(right, "What It Does", S.Small, Right + 8, Y + 132, on + 3, "", C.text, Align.Left, true, BoxW - 14));
            Set(so, "crack", UiKit.Text(right, "Crack", S.Small, Right + 8, Y + 164, on + 3, "", C.text, Align.Left, true, BoxW - 14));
            Set(so, "plant", UiKit.PrimaryButton(options, "Plant", X, Y + 212, BoxW, 30, on, "ui.seed.plant"));
            Set(so, "carry", UiKit.SecondaryButton(options, "Carry", Right, Y + 212, BoxW, 30, on, "ui.seed.carry"));
            Dialog(so, 0.72f);
            Set(so, "timing.roll", 1.1f); Set(so, "timing.shake", 5f); Set(so, "timing.after", 1.6f); Set(so, "timing.crackFlash", new Vector2(0.5f, 0.4f));
            Burst(so, "shards", 46, new Color(1.6f, 1.2f, 0.5f), 130, 0.9f, Base + 20, 160);
        }

        static Transform Box(Transform parent, string name, int x, int y, int w, int h, int order)
        {
            var box = Group(parent, name);
            Rect(box, "Edge", x, y, w, h, "#6b4528", order);
            Rect(box, "Well", x + 1, y + 1, w - 2, h - 2, "#140c0c", order + 1);
            return box;
        }

        // ---------------------------------------------------------------- the run summary

        static void Summary(Transform root, SerializedObject so)
        {
            const int X = 216, Y = 30, W = 372;
            Set(so, "shade", UiKit.Shade(root, "Shade", 0.72f, Base + 3));
            var body = Group(root, "Body"); Set(so, "body", body);
            UiKit.WoodPanel(Group(body, "Frame"), "Panel", 40, Y, 560, 300, Base + 4);
            Set(so, "niche", Niche(body, 52, Y + 12, Base + 9));
            int on = Base + 11;
            var head = Group(body, "Header");
            Set(so, "heading", UiKit.Text(head, "Title", S.Big, X, Y + 34, on, "", C.title));
            Set(so, "sub", UiKit.Text(head, "Line", S.Small, X, Y + 52, on, "", C.text));
            var numbers = Group(body, "Numbers", 40, Y);
            Size(so, "names", 4); Size(so, "values", 4);
            string[] keys = { "ui.runover.depth_reached", "ui.runover.discoveries", "ui.runover.journal", "ui.runover.goals" };
            for (int i = 0; i < 4; i++)
            {
                Set(so, "names.Array.data[" + i + "]", UiKit.Text(numbers, "Name " + i, S.Small, X, Y + 92 + i * 24, on, keys[i], C.muted));
                Set(so, "values.Array.data[" + i + "]", UiKit.Text(numbers, "Value " + i, S.Small, X + W, Y + 92 + i * 24, on, "", C.value, Align.Right));
            }
            Rows(so, "lostRows", X - 40, 92, 24, W, 1, 0); Rows(so, "wonRows", X - 40, 70, 14, 178, 2, 194);

            var chapters = Group(body, "Chapters"); Set(so, "chapterGroup", chapters.gameObject);
            UiKit.Header(chapters, "Header", X, Y + 92, W, on, "ui.runover.chapters");
            Set(so, "deepest", UiKit.Text(chapters, "Deepest", S.Small, X + W, Y + 101, on, "", C.muted, Align.Right));
            Size(so, "chapters", 3);
            for (int i = 0; i < 3; i++)
            {
                int y = Y + 112 + i * 44; string at = "chapters.Array.data[" + i + "].";
                var c = Group(chapters, "Chapter " + i); Set(so, at + "root", c.gameObject);
                Set(so, at + "title", UiKit.Text(c, "Title", S.Small, X, y + 10, on, "", C.hover));
                Set(so, at + "fresh", UiKit.Chip(c, "New", X + 70, y, on));
                Set(so, at + "rarity", UiKit.Chip(c, "Rarity", X + W, y, on, Align.Right));
                Set(so, at + "text", UiKit.Text(c, "Text", S.Small, X, y + 25, on, "", C.text, Align.Left, true, W + 4, 12));
            }

            var foot = Group(body, "Footer");
            var goals = UiKit.Text(foot, "Goals", S.Small, X, Y + 257, on, "", C.value);
            Set(so, "goalsLine", goals);
            var link = Spawn.Click(goals.gameObject, new Vector2(W, 14), on); link.offset = new Vector2(W / 2, -7);
            Set(so, "goalsClick", link);
            Set(so, "again", UiKit.PrimaryButton(foot, "Again", X, Y + 266, 182, 24, on, "ui.runover.again"));
            Set(so, "toTitle", UiKit.SecondaryButton(foot, "Title", X + 190, Y + 266, 182, 24, on, "ui.runover.title"));
            Set(so, "codeLine", UiKit.Text(foot, "Run code", S.Small, 52 + WallNiche.W / 2, Y + 280, on, "", C.muted, Align.Centre));
            Dialog(so, 0.72f);
            Set(so, "goalLineFits", 40);
        }

        static void Rows(SerializedObject so, string name, int x, int top, int step, int width, int columns, int columnStep)
        {
            Set(so, name + ".x", x); Set(so, name + ".top", top); Set(so, name + ".step", step); Set(so, name + ".width", width); Set(so, name + ".columns", columns); Set(so, name + ".columnStep", columnStep);
        }

        // ---------------------------------------------------------------- helpers

        static Material GlowMaterial => AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Shaders/Glow.mat");

        static Transform Group(Transform parent, string name) => Spawn.Root(name, parent);
        static Transform Group(Transform parent, string name, int x, int y) { var t = Spawn.Root(name, parent); t.position = Px.At(x, y); return t; }

        static SpriteRenderer Rect(Transform parent, string name, int x, int y, int w, int h, string color, int order)
        {
            var r = Spawn.Rect(parent, x, y, w, h, Px.Hex(color), order);
            r.name = name;
            return r;
        }

        static SpriteRenderer Glow(Transform parent, string name, int x, int y, float radius, Color color, int order)
        {
            var g = Spawn.Glow(parent, Px.At(x, y), radius, color, order);
            g.name = name; g.sharedMaterial = GlowMaterial;
            return g;
        }

        static SerializedProperty Find(SerializedObject so, string path) => so.FindProperty(path) ?? throw new Exception(so.targetObject.GetType().Name + " has no " + path);
        static void Size(SerializedObject so, string path, int n) => Find(so, path).arraySize = n;
        static void Set(SerializedObject so, string path, Object value) => Find(so, path).objectReferenceValue = value;
        static void Set(SerializedObject so, string path, Color value) => Find(so, path).colorValue = value;
        static void Set(SerializedObject so, string path, Vector2 value) => Find(so, path).vector2Value = value;
        static void Set(SerializedObject so, string path, string value) => Find(so, path).stringValue = value;
        static void Set(SerializedObject so, string path, int value) { var p = Find(so, path); if (p.propertyType == SerializedPropertyType.Float) p.floatValue = value; else p.intValue = value; }
        static void Set(SerializedObject so, string path, float value) => Find(so, path).floatValue = value;
    }
}
