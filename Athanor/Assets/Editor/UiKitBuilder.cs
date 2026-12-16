using System;
using System.IO;
using System.Linq;
using Athanor.Game;
using TMPro;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Makes the shared UI kit from the 2026-12 mock's drawing rules: the sprites in Assets/Art/UI/Kit, the kit colours in Palette.asset (only when they
    /// are not set yet) and one prefab per part in Assets/Prefabs/Parts/Kit. A prefab that exists is changed in place, so the screens built from it
    /// keep their links. Idempotent; run it again after a font or palette change. Batch: -executeMethod Athanor.EditorTools.UiKitBuilder.Run
    /// </summary>
    public static class UiKitBuilder
    {
        public const string ArtDir = "Assets/Art/UI/Kit", PrefabDir = "Assets/Prefabs/Parts/Kit";
        const string PalettePath = "Assets/Data/Palette.asset";

        [MenuItem("Athanor/UI Kit/Build")]
        public static void Run()
        {
            EditorGlobals.Inject();
            Loc.Set(Loc.English);
            Directory.CreateDirectory(ArtDir); Directory.CreateDirectory(PrefabDir);
            DrawSprites();
            SetColours();
            BuildPrefabs();
            AssetDatabase.SaveAssets();
            Debug.Log("UiKitBuilder: done");
        }

        // ---------------------------------------------------------------- sprites

        /// <summary>A picture drawn the way the mock's canvas draws: y down, whole pixels.</summary>
        sealed class Sheet
        {
            public readonly int W, H;
            readonly Color32[] px;
            public Sheet(int w, int h) { W = w; H = h; px = new Color32[w * h]; }

            public static Sheet Load(string path)
            {
                var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!t.LoadImage(File.ReadAllBytes(path))) throw new Exception("Cannot read " + path);
                var s = new Sheet(t.width, t.height);
                t.GetPixels32().CopyTo(s.px, 0);
                Object.DestroyImmediate(t);
                return s;
            }

            int At(int x, int y) => (H - 1 - y) * W + x;

            public void Box(int x, int y, int w, int h, string hex)
            {
                Color32 c = Px.Hex(hex);
                for (int j = y; j < y + h; j++) for (int i = x; i < x + w; i++) px[At(i, j)] = c;
            }

            /// <summary>A one-pixel outline just inside the rectangle.</summary>
            public void Outline(int x, int y, int w, int h, string hex)
            { Box(x, y, w, 1, hex); Box(x, y + h - 1, w, 1, hex); Box(x, y, 1, h, hex); Box(x + w - 1, y, 1, h, hex); }

            public void Copy(Sheet from, int sx, int sy, int w, int h, int x, int y)
            { for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) px[At(x + i, y + j)] = from.px[from.At(sx + i, sy + j)]; }

            /// <summary>Writes the PNG when it changed and sets its nine-slice borders (left, bottom, right, top). SpriteImportRules does the rest.</summary>
            public void Save(string name, Vector4 border)
            {
                string path = ArtDir + "/" + name + ".png";
                var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
                t.SetPixels32(px);
                var bytes = t.EncodeToPNG();
                Object.DestroyImmediate(t);
                if (!File.Exists(path) || !File.ReadAllBytes(path).SequenceEqual(bytes)) { File.WriteAllBytes(path, bytes); AssetDatabase.ImportAsset(path); }
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                if (importer.spriteBorder == border) return;
                importer.spriteBorder = border;
                importer.SaveAndReimport();
            }
        }

        static void DrawSprites()
        {
            // wood panel: the toast's wood tiled, a dark line outside, a brown one inside, four gold corners (mock: panel)
            const int tileW = 290, tileH = 30, edge = 3;
            var toast = Sheet.Load("Assets/Art/UI/toast.png");
            int w = tileW + 2 * edge, h = tileH + 2 * edge;
            var s = new Sheet(w + 2, h + 2);
            for (int b = 0; b < h; b += tileH) for (int a = 0; a < w; a += tileW) s.Copy(toast, 5, 4, Mathf.Min(tileW, w - a), Mathf.Min(tileH, h - b), 1 + a, 1 + b);
            s.Outline(0, 0, w + 2, h + 2, "#0c0706"); s.Outline(1, 1, w, h, "#6b4528");
            foreach (int x in new[] { 1, w - 2 }) foreach (int y in new[] { 1, h - 2 }) s.Box(x, y, 3, 3, "#f0b84a");
            s.Save("kit_wood", Vector4.one * (edge + 1));

            // paper: the four corners of the journal's right page (mock: paper)
            const int side = 128, half = side / 2, pageX = 324, pageY = 29, pageW = 260, pageH = 287;
            var page = Sheet.Load("Assets/Art/UI/journal.png");
            s = new Sheet(side, side);
            foreach (int i in new[] { 0, 1 }) foreach (int j in new[] { 0, 1 })
                s.Copy(page, pageX + i * (pageW - half), pageY + j * (pageH - half), half, half, i * half, j * half);
            s.Save("kit_paper", Vector4.one * 8);

            // buttons (mock: btn and button; the pressed state is ours: one pixel down, the lip gone, the light off the edge)
            foreach (var (name, body, light, lip, sunk) in new[] { ("red", "#c02c2c", "#e85a3a", "#6b1420", "#9c2226"), ("wood", "#3a2619", "#6b4528", "#1c110b", "#2c1c12") })
            {
                Button("kit_button_" + name, 1, "#0c0706", body, light, lip, 3);
                Button("kit_button_" + name + "_over", 0, "#ffd35a", body, light, lip, 3);
                Button("kit_button_" + name + "_down", 2, "#0c0706", sunk, lip, lip, 1);
            }

            // a white one-pixel frame, tinted where it is used (slots, cards, the sealed card)
            s = new Sheet(8, 8); s.Outline(0, 0, 8, 8, "#ffffff"); s.Save("kit_frame", Vector4.one * 2);

            // the sealed card's three dotted rings (mock: cardBack)
            s = new Sheet(79, 79);
            for (int i = 0; i < 3; i++) for (float a = 0; a < 6.28f; a += 0.13f)
                if ((a * 5 + i) % 2 < 1.3f) s.Box(39 + Mathf.RoundToInt(Mathf.Cos(a) * (18 + i * 10)), 39 + Mathf.RoundToInt(Mathf.Sin(a) * (18 + i * 10)), 1, 1, i == 1 ? "#ffd35a" : "#b08cff");
            s.Save("kit_seal", Vector4.zero);
        }

        /// <summary>One button state. The three states share one canvas (a pixel of room above and below), so a swap moves the face by a pixel and nothing else.</summary>
        static void Button(string name, int top, string ring, string body, string light, string lip, int lipH)
        {
            const int w = 12, h = 12;        // with the one-pixel ring
            var s = new Sheet(w, h + 2);
            s.Box(0, top, w, h, ring); s.Box(1, top + 1, w - 2, h - 2, body);
            s.Box(1, top + 1, w - 2, 1, light); s.Box(1, top + 1, 1, h - 2, light);
            s.Box(1, top + h - 1 - lipH, w - 2, lipH, lip);
            s.Save(name, new Vector4(3, 6, 3, 4));
        }

        // ---------------------------------------------------------------- colours

        static void SetColours()
        {
            var palette = AssetDatabase.LoadAssetAtPath<Palette>(PalettePath);
            if (palette.kit.text.a > 0) return;      // set before: the owner's edits stay
            palette.kit = new KitColors
            {
                title = Px.Hex("#ffd98a"), text = Px.Hex("#f0dcc0"), muted = Px.Hex("#b99b6e"), caption = Px.Hex("#c8903c"), line = Px.Hex("#5a3a24"), value = Px.Hex("#ffe27a"),
                hover = Px.Hex("#ffd35a"), well = Px.Hex("#0e0807"), shadow = Px.Hex("#150c08"),
                paperText = Px.Hex("#5a3c20"), paperCaption = Px.Hex("#8a6434"), paperLine = Px.Hex("#b08a50"), paperCell = Px.Hex("#c9ad78"),
                rarity = new RarityColors
                {
                    common = Px.Hex("#7d766a"), uncommon = Px.Hex("#3f8f3a"), rare = Px.Hex("#2f72b8"), epic = Px.Hex("#8a4ac0"), legendary = Px.Hex("#c87a1c"), mythic = Px.Hex("#c8384a"),
                },
                starter = Px.Hex("#8a6a44"),
            };
            EditorUtility.SetDirty(palette);
        }

        // ---------------------------------------------------------------- prefabs

        static Sprite Kit(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(ArtDir + "/" + name + ".png");
        static Sprite Dot => Art.Lib.Sprite("dot");
        // not Art.Lib.glow: that one is the particles' material, which does not read a SpriteRenderer's colour
        static Material Glow => AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Shaders/Glow.mat");
        static KitColors C => Art.Palette.kit;

        /// <summary>Opens the part's prefab (a new one when there is none), lets build fill it and saves it in place.</summary>
        static void Prefab(string name, int w, int h, Action<Part> build)
        {
            string path = PrefabDir + "/" + name + ".prefab";
            if (!File.Exists(path)) { var fresh = new GameObject(name); PrefabUtility.SaveAsPrefabAsset(fresh, path); Object.DestroyImmediate(fresh); }
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var part = new Part(root);
                build(part);
                part.Finish(w, h);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        /// <summary>A part being built: finds or makes its groups, sprites and labels by name, and collects the pieces KitPart lays out.</summary>
        sealed class Part
        {
            readonly GameObject root;
            readonly System.Collections.Generic.List<KitPart.Piece> pieces = new System.Collections.Generic.List<KitPart.Piece>();
            public Part(GameObject root) => this.root = root;

            public T Add<T>() where T : Component => root.TryGetComponent<T>(out var c) ? c : root.AddComponent<T>();

            /// <summary>A named group under the root, or under the group before the slash.</summary>
            public Transform Group(string path)
            {
                var t = root.transform;
                foreach (var n in path.Split('/')) t = t.Find(n) ?? Spawn.Root(n, t);
                return t;
            }

            /// <summary>A sprite that covers a rectangle of the part: from and to are shares of its size, then pixels.</summary>
            public SpriteRenderer Cover(string path, Sprite sprite, int order, Color color, Vector2 from, Vector2 to, Vector2Int fromPx, Vector2Int toPx, SpriteDrawMode mode = SpriteDrawMode.Simple)
            {
                var r = Picture(path, sprite, order, color);
                r.drawMode = mode; if (mode == SpriteDrawMode.Tiled) r.tileMode = SpriteTileMode.Continuous;
                pieces.Add(new KitPart.Piece { target = r.transform, from = from, to = to, fromPx = fromPx, toPx = toPx });
                return r;
            }

            /// <summary>Cover for the whole part, grown by some pixels on each side.</summary>
            public SpriteRenderer Cover(string path, Sprite sprite, int order, Color color, int grow = 0, SpriteDrawMode mode = SpriteDrawMode.Simple)
                => Cover(path, sprite, order, color, Vector2.zero, Vector2.one, new Vector2Int(-grow, -grow), new Vector2Int(grow, grow), mode);

            /// <summary>A sprite the component places itself.</summary>
            public SpriteRenderer Picture(string path, Sprite sprite, int order, Color color, Material material = null)
            {
                var go = Group(path).gameObject;
                if (!go.TryGetComponent<SpriteRenderer>(out var r)) r = go.AddComponent<SpriteRenderer>();
                r.sprite = sprite; r.sortingOrder = order; r.color = color; r.sharedMaterial = material != null ? material : Art.Lib.unlit;
                return r;
            }

            /// <summary>A label in its own group; the group's place is the text's baseline.</summary>
            public Label Text(string path, UiKit.TextStyle style, Align align, Color color, bool shadow, int order, Vector2 at, int dx, int baseline, int width = 0, int lineHeight = 0)
            {
                var group = Group(path);
                var label = group.GetComponentInChildren<Label>(true);
                if (label == null) label = UiKit.NewLabel(group, "Words", style, align, color, shadow, order, width, lineHeight);
                else UiKit.Style(label, style, align, color, shadow, order, width, lineHeight);
                label.transform.localPosition = Vector3.zero;
                pieces.Add(new KitPart.Piece { target = group, from = at, to = at, fromPx = new Vector2Int(dx, baseline), toPx = new Vector2Int(dx, baseline) });
                return label;
            }

            public void Finish(int w, int h)
            {
                var part = root.GetComponent<KitPart>();
                var so = new SerializedObject(part);
                var list = so.FindProperty("pieces");
                list.arraySize = pieces.Count;
                for (int i = 0; i < pieces.Count; i++)
                {
                    var e = list.GetArrayElementAtIndex(i);
                    e.FindPropertyRelative("target").objectReferenceValue = pieces[i].target;
                    e.FindPropertyRelative("from").vector2Value = pieces[i].from; e.FindPropertyRelative("to").vector2Value = pieces[i].to;
                    e.FindPropertyRelative("fromPx").vector2IntValue = pieces[i].fromPx; e.FindPropertyRelative("toPx").vector2IntValue = pieces[i].toPx;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                part.Resize(w, h);
            }
        }

        /// <summary>Writes a component's private serialized fields by name: objects, colours, numbers.</summary>
        static void Set(Component c, params (string field, object value)[] values)
        {
            var so = new SerializedObject(c);
            foreach (var (field, value) in values)
            {
                var p = so.FindProperty(field) ?? throw new Exception(c.GetType().Name + " has no field " + field);
                switch (value)
                {
                    case Color color: p.colorValue = color; break;
                    case Vector2 v: p.vector2Value = v; break;
                    case int n when p.propertyType == SerializedPropertyType.Enum: p.enumValueIndex = n; break;
                    case int n: p.intValue = n; break;
                    case float f: p.floatValue = f; break;
                    default: p.objectReferenceValue = (Object)value; break;
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static readonly Vector2 TopLeft = Vector2.zero, TopRight = Vector2.right, TopMiddle = new Vector2(0.5f, 0), Left = new Vector2(0, 0.5f), Middle = new Vector2(0.5f, 0.5f), Right = new Vector2(1, 0.5f);

        static void BuildPrefabs()
        {
            Prefab("WoodPanel", 200, 100, p => { p.Add<KitPart>(); p.Cover("Frame/Wood", Kit("kit_wood"), 0, Color.white, 1, SpriteDrawMode.Tiled); });
            Prefab("PaperPanel", 154, 98, p => { p.Add<KitPart>(); p.Cover("Frame/Paper", Kit("kit_paper"), 0, Color.white, 0, SpriteDrawMode.Tiled); });

            Prefab("PrimaryButton", 120, 24, p => BuildButton<KitPart>(p, "red", UiKit.TextStyle.Medium, false));
            Prefab("PrimaryButtonBig", 176, 36, p => BuildButton<KitPart>(p, "red", UiKit.TextStyle.Big, false));
            Prefab("SecondaryButton", 120, 24, p => BuildButton<KitPart>(p, "wood", UiKit.TextStyle.Medium, false));
            Prefab("RowButton", 176, 24, p =>
            {
                BuildButton<KitRow>(p, "wood", UiKit.TextStyle.Medium, true);
                var detail = p.Text("Detail", UiKit.TextStyle.Small, Align.Right, C.muted, true, 4, Right, -9, 4);
                Set(p.Add<KitRow>(), ("button", p.Add<UiButton>()), ("detail", detail));
            });

            Prefab("Tab", 90, 26, p =>
            {
                var open = p.Cover("Face/Open", Dot, 1, Px.Hex("#d8bd84"));
                var closed = p.Cover("Face/Closed", Dot, 0, Px.Hex("#3a2619"), Vector2.zero, Vector2.one, new Vector2Int(0, 4), new Vector2Int(0, -2));
                var label = p.Text("Label", UiKit.TextStyle.Small, Align.Centre, Color.white, true, 4, Middle, 0, 5);
                p.Add<Clickable>();
                Set(p.Add<KitTab>(), ("text", label), ("openFace", open), ("closedFace", closed), ("closedColor", Px.Hex("#3a2619")), ("hoverColor", C.line),
                    ("openText", Art.Palette.ink), ("closedText", Px.Hex("#c8a878")));
                p.Add<KitTab>().Open = false;
            });

            foreach (var (name, text, line, shadow) in new[] { ("Header", C.caption, C.line, true), ("PaperHeader", C.paperCaption, C.paperLine, false) })
                Prefab(name, 230, 14, p =>
                {
                    var label = p.Text("Label", UiKit.TextStyle.Small, Align.Left, text, shadow, 4, TopLeft, 0, 9);
                    p.Cover("Rule", Dot, 1, line, new Vector2(0, 1), Vector2.one, new Vector2Int(0, -1), Vector2Int.zero);
                    Set(p.Add<KitPart>(), ("text", label));
                });
            foreach (var (name, line) in new[] { ("Divider", C.line), ("PaperDivider", C.paperLine) })
                Prefab(name, 230, 1, p => { p.Add<KitPart>(); p.Cover("Rule", Dot, 1, line); });

            Prefab("Gauge", 148, 10, p =>
            {
                p.Cover("Track", Dot, 0, C.well);
                Set(p.Add<KitGauge>(), ("fill", p.Picture("Level/Fill", Dot, 1, Color.white)), ("shine", p.Picture("Level/Shine", Dot, 2, Color.white)), ("inset", 1),
                    ("fillColor", Px.Hex("#c8491f")), ("shineColor", Px.Hex("#ff9a4a")), ("fullColor", C.hover), ("fullShine", Px.Hex("#fff3b0")), ("value", 0.5f));
            });
            Prefab("ThinGauge", 242, 2, p =>
            {
                p.Cover("Track", Dot, 0, C.paperCell);
                Set(p.Add<KitGauge>(), ("fill", p.Picture("Level/Fill", Dot, 1, Color.white)), ("inset", 0), ("fillColor", C.rarity.uncommon), ("fullColor", C.rarity.uncommon), ("value", 0.5f));
            });

            Prefab("Slot", 26, 26, p =>
            {
                p.Cover("Well", Dot, 0, C.well);
                var frame = p.Cover("Frame", Kit("kit_frame"), 3, C.line, 0, SpriteDrawMode.Sliced);
                var icon = p.Picture("Icon", null, 2, Color.white);
                p.Add<Clickable>();
                Set(p.Add<KitSlot>(), ("icon", icon), ("frame", frame), ("emptyFrame", C.line), ("hoverFrame", Color.white), ("held", C.line));
                p.Add<KitSlot>().Clear();
            });

            Prefab("Chip", 40, 14, p =>
            {
                var face = p.Cover("Face", Dot, 1, C.rarity.rare);
                var label = p.Text("Label", UiKit.TextStyle.Small, Align.Left, Px.Hex("#fff4d8"), false, 4, TopLeft, 4, 10);
                Set(p.Add<KitChip>(), ("text", label), ("face", face));
                Set(p.Add<KitFit>(), ("padding", 8));
            });

            Prefab("Link", 60, 16, p =>
            {
                var label = p.Text("Label", UiKit.TextStyle.Small, Align.Left, Px.Hex("#c8a878"), true, 4, TopLeft, 3, 11);
                var rule = p.Cover("Underline", Dot, 4, C.value, new Vector2(0, 0), new Vector2(1, 0), new Vector2Int(3, 14), new Vector2Int(-3, 15));
                p.Add<Clickable>();
                Set(p.Add<KitLink>(), ("text", label), ("underline", rule), ("normal", Px.Hex("#c8a878")), ("hover", C.value));
                Set(p.Add<KitFit>(), ("padding", 6));
                rule.enabled = false;
            });

            Prefab("CardFace", 126, 178, p =>
            {
                p.Cover("Frame/Paper", Kit("kit_paper"), 0, Color.white, 0, SpriteDrawMode.Tiled);
                var hover = p.Cover("Frame/Hover edge", Kit("kit_frame"), 0, Color.white, 1, SpriteDrawMode.Sliced);
                var edge = p.Cover("Frame/Edge", Kit("kit_frame"), 1, Color.white, 0, SpriteDrawMode.Sliced);
                p.Cover("Window/Dark", Dot, 1, Px.Hex("#181018"), Vector2.zero, Vector2.right, new Vector2Int(7, 7), new Vector2Int(-7, 69));
                var glow = p.Cover("Window/Glow", Art.Lib.Sprite("glow"), 2, Color.white, TopMiddle, TopMiddle, new Vector2Int(-44, -6), new Vector2Int(44, 82));
                glow.sharedMaterial = Glow;
                var icon = p.Picture("Window/Icon", null, 3, Color.white);
                var name = p.Text("Name", UiKit.TextStyle.Medium, Align.Centre, Art.Palette.ink, false, 4, TopMiddle, 0, 86, 118, 13);
                var body = UiKit.NewOrStyled(p.Group("Text"), "Words", UiKit.TextStyle.Small, Align.Centre, C.paperText, false, 4, 112, 12);
                var strip = p.Cover("Rarity/Strip", Dot, 1, Color.white, new Vector2(0, 1), Vector2.one, new Vector2Int(4, -20), new Vector2Int(-4, -5));
                var rarity = p.Text("Rarity/Label", UiKit.TextStyle.Small, Align.Centre, Px.Hex("#fff4d8"), false, 4, new Vector2(0.5f, 1), 0, -9);
                p.Add<Clickable>();
                var card = p.Add<KitCard>();
                Set(card, ("text", name), ("body", body), ("strip", rarity), ("icon", icon), ("glow", glow), ("stripFace", strip), ("frame", edge), ("hoverFrame", hover),
                    ("iconY", 38), ("nameY", 88), ("nameStep", 13), ("bodyGap", 0), ("glowAlpha", new Vector2(0.4f, 0.7f)));
                card.ClickCue = null;
                card.Bind();
            });

            Prefab("CardBack", 126, 178, p =>
            {
                p.Cover("Frame/Night", Dot, 0, Px.Hex("#140c1c"));
                p.Cover("Frame/Edge", Kit("kit_frame"), 1, Px.Hex("#8a5ac0"), 0, SpriteDrawMode.Sliced);
                p.Cover("Frame/Inner edge", Kit("kit_frame"), 1, Px.Hex("#4a2c6a"), -4, SpriteDrawMode.Sliced);
                var glow = p.Cover("Seal/Glow", Art.Lib.Sprite("glow"), 1, Px.Hex("#a05aff"), TopMiddle, TopMiddle, new Vector2Int(-54, 6), new Vector2Int(54, 114));
                glow.sharedMaterial = Glow;
                p.Cover("Seal/Rings", Kit("kit_seal"), 2, Color.white, TopMiddle, TopMiddle, new Vector2Int(-39, 21), new Vector2Int(40, 100));
                p.Text("Seal/Mark", UiKit.TextStyle.Big, Align.Centre, Px.Hex("#f0e0ff"), true, 4, TopMiddle, 0, 68).Text = "?";
                var name = p.Text("Name", UiKit.TextStyle.Medium, Align.Centre, Px.Hex("#e8d8ff"), true, 4, TopMiddle, 0, 116);
                var promise = p.Text("Promise", UiKit.TextStyle.Small, Align.Centre, Px.Hex("#b8a0d8"), true, 4, TopMiddle, 0, 131, 112, 12);
                var warning = p.Text("Warning", UiKit.TextStyle.Small, Align.Centre, Px.Hex("#ff9a7a"), true, 4, TopMiddle, 0, 147, 112, 12);
                p.Add<Clickable>();
                var card = p.Add<KitCardBack>();
                Set(card, ("text", name), ("promise", promise), ("warning", warning), ("glow", glow), ("glowAlpha", new Vector2(0.3f, 0.55f)), ("lineStep", 12));
                card.Bind();
            });
        }

        static void BuildButton<T>(Part p, string look, UiKit.TextStyle style, bool left) where T : KitPart
        {
            bool red = look == "red";
            var face = p.Cover("Frame/Face", Kit("kit_button_" + look), 1, Color.white, Vector2.zero, Vector2.one, new Vector2Int(-1, -2), new Vector2Int(1, 2), SpriteDrawMode.Sliced);
            GameObject glow = null;
            if (red)
            {
                var g = p.Cover("Frame/Hover glow", Art.Lib.Sprite("glow"), 2, Px.Hex("#ff6a2a", 0.3f), Vector2.zero, Vector2.one, new Vector2Int(-20, -24), new Vector2Int(20, 24));
                g.sharedMaterial = Glow; glow = g.gameObject; glow.SetActive(false);
            }
            var text = red ? Px.Hex("#fff0c8") : C.text;
            var label = p.Text("Label", style, left ? Align.Left : Align.Centre, text, true, 4, left ? Left : Middle, left ? 10 : 0, style == UiKit.TextStyle.Big ? 8 : 4);
            p.Add<Clickable>();
            Set(p.Add<T>(), ("text", label));
            Set(p.Add<UiButton>(), ("body", face), ("label", label),
                ("look.disabledText", Px.Hex("#7a6248")), ("look.disabledTint", Color.white), ("look.overTint", Color.white), ("look.labelUp", 0f), ("look.labelDown", -1f),
                ("skin.normal", Kit("kit_button_" + look)), ("skin.hover", Kit("kit_button_" + look + "_over")), ("skin.pressed", Kit("kit_button_" + look + "_down")), ("skin.disabled", Kit("kit_button_wood")),
                ("skin.text", text), ("skin.hoverText", red ? text : Px.Hex("#ffe9b0")), ("skin.labelHover", 1f), ("skin.hoverGlow", glow));
        }
    }
}
