using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Athanor.Game;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Builds the title, the settings and the pause from the shared UI kit, at the numbers of the 2026-12 mock (screens.js: title, settings, pause).
    /// Settings.prefab is one prefab, nested in the other two. The root objects and their view components are kept, so Main.unity keeps its references;
    /// everything below them is built again. Batch: -executeMethod Athanor.EditorTools.MenuPrefabTool.Run
    /// </summary>
    public static class MenuPrefabTool
    {
        const string Dir = "Assets/Prefabs/Views/", ShadePath = "Assets/Art/UI/title_shade.png";
        public const string TitlePath = Dir + "Title.prefab", PausePath = Dir + "Pause.prefab", SettingsPath = Dir + "Settings.prefab";

        // Sorting orders. The journal opens over the title at 439 and the goals at 469; the pause and the settings cover everything but the fades' Dim.
        const int Back = 405, Wall = 412, Front = Wall + UiKit.Step, Question = 440, Pause = 800, Settings = 820;

        static KitColors C => Art.Palette.kit;
        static readonly Color Quiet = Px.Hex("#8a6c4c");

        [MenuItem("Athanor/UI Kit/Build Title, Settings, Pause")]
        public static void Run()
        {
            EditorGlobals.Inject();
            Loc.Set(Loc.English);
            WriteTitleShade();
            Build<SettingsView>(SettingsPath, BuildSettings);
            Build<TitleView>(TitlePath, BuildTitle);
            Build<PauseMenu>(PausePath, BuildPause);
            AssetDatabase.SaveAssets();
            Debug.Log("MenuPrefabTool: built " + SettingsPath + ", " + TitlePath + ", " + PausePath);
        }

        static void Build<T>(string path, Action<Transform, Fields> fill) where T : MonoBehaviour
        {
            bool isNew = !File.Exists(path);
            var root = isNew ? new GameObject(Path.GetFileNameWithoutExtension(path)) : PrefabUtility.LoadPrefabContents(path);
            try
            {
                var view = isNew ? root.AddComponent<T>() : root.GetComponent<T>();
                if (isNew) root.SetActive(false);
                while (root.transform.childCount > 0) Object.DestroyImmediate(root.transform.GetChild(0).gameObject);
                var fields = new Fields(view);
                fill(root.transform, fields);
                fields.Check();
                UiKit.Save(root, path);
            }
            finally { if (isNew) Object.DestroyImmediate(root); else PrefabUtility.UnloadPrefabContents(root); }
        }

        // ---------------------------------------------------------------- settings

        static void BuildSettings(Transform root, Fields f)
        {
            const int on = Settings + UiKit.Step, y = 62;
            f.Set("outside", UiKit.Shade(root, "Shade", 0.72f, Settings - 1).GetComponent<Clickable>());
            var window = Window(root, "Window", 60, y, 520, 236, Settings);
            f.Set("window", window);

            UiKit.Text(Group(window, "Header"), "Title", UiKit.TextStyle.Big, 320, y + 30, on, "ui.settings.title", C.title, Align.Centre);

            var sound = Group(window, "Sound");
            UiKit.Header(sound, "Caption", 80, y + 47, 230, on, "ui.settings.sound");
            string[] channels = { "Music", "Sfx", "Ambience" };
            for (int i = 0; i < channels.Length; i++)
            {
                int line = y + 78 + i * 24; string at = "volumes.Array.data[" + i + "].";
                var row = Group(sound, channels[i] + " Row");
                UiKit.Text(row, "Name", UiKit.TextStyle.Small, 80, line, on, "ui.settings." + channels[i].ToLowerInvariant(), C.text);
                f.Set(at + "number", UiKit.Text(row, "Level", UiKit.TextStyle.Small, 306, line, on, "", C.value, Align.Right));
                var steps = Group(row, "Steps");
                var hits = new List<Object>(); var bars = new List<Object>(); var shines = new List<Object>();
                for (int s = 1; s <= 10; s++)
                {
                    int x = 150 + s * 12, h = 4 + s;
                    var step = Group(steps, "Step " + s, x - 1, line - 14);
                    hits.Add(Hit(step, 12, 20, on));
                    bars.Add(Box(step, "Bar", x, line + 2 - h, 9, h, Color.white, on));
                    shines.Add(Box(step, "Shine", x, line + 2 - h, 9, 1, Px.Hex("#fff0a0"), on + 1));
                }
                f.SetAll(at + "steps", hits); f.SetAll(at + "bars", bars); f.SetAll(at + "shines", shines);
            }

            var language = Group(window, "Language");
            UiKit.Header(language, "Caption", 80, y + 145, 230, on, "ui.settings.language");
            f.Set("vietnamese", UiKit.SecondaryButton(language, "Vietnamese", 80, y + 166, 112, 22, on, "ui.settings.lang_vi"));
            f.Set("vietnameseChosen", UiKit.PrimaryButton(language, "Vietnamese Chosen", 80, y + 166, 112, 22, on, "ui.settings.lang_vi").gameObject);
            f.Set("english", UiKit.SecondaryButton(language, "English", 198, y + 166, 112, 22, on, "ui.settings.lang_en"));
            f.Set("englishChosen", UiKit.PrimaryButton(language, "English Chosen", 198, y + 166, 112, 22, on, "ui.settings.lang_en").gameObject);

            var picture = Group(window, "Picture");
            UiKit.Header(picture, "Caption", 330, y + 47, 230, on, "ui.settings.picture");
            const int first = 65, pitch = 24;
            string[] keys = { "shake", "sway", "effects", "less_flash", "full_screen", "vibration", "dev" };
            string[] names = { "Screen Shake", "Camera Sway", "Depth Effects", "Reduce Flashing", "Full Screen", "Vibration", "Dev Mode" };
            for (int i = 0; i < keys.Length; i++)
            {
                int top = y + first + i * pitch; string at = "switches.Array.data[" + i + "].";
                var row = Group(picture, names[i] + " Row", 330, top);
                f.Set(at + "hit", Hit(row, 232, 19, on));
                f.Set(at + "name", UiKit.Text(row, "Name", UiKit.TextStyle.Small, 332, top + 13, on, "ui.settings." + keys[i], C.text));
                var toggle = Group(row, "Switch");
                Box(toggle, "Edge", 530, top + 3, 30, 13, C.well, on);
                f.Set(at + "track", Box(toggle, "Track", 531, top + 4, 28, 11, Color.white, on + 1));
                f.Set(at + "knob", Box(toggle, "Knob", 532, top + 5, 12, 9, Color.white, on + 2));
            }

            var footer = Group(window, "Footer");
            f.Set("eraseLink", UiKit.Link(footer, "Erase Progress", 80, y + 218, on, "ui.title.reset"));
            f.Set("done", UiKit.PrimaryButton(footer, "Done", 456, y + 203, 106, 24, on, "ui.settings.done"));

            var question = Window(root, "Erase Question", 170, 110, 300, 130, Settings);
            f.Set("question", question.gameObject);
            var words = Group(question, "Words");
            UiKit.Text(words, "Title", UiKit.TextStyle.Medium, 320, 138, on, "ui.title.erase_title", C.title, Align.Centre);
            UiKit.Text(words, "What Goes", UiKit.TextStyle.Small, 320, 158, on, "ui.title.erase_body", C.text, Align.Centre, true, 280, 13);
            UiKit.Text(words, "What Stays", UiKit.TextStyle.Small, 320, 174, on, "ui.title.erase_keep", C.text, Align.Centre);
            var answers = Group(question, "Answers");
            f.Set("keep", UiKit.PrimaryButton(answers, "Keep", 190, 204, 120, 24, on, "ui.title.keep"));
            f.Set("erase", UiKit.SecondaryButton(answers, "Erase", 330, 204, 120, 24, on, "ui.title.erase"));
            question.gameObject.SetActive(false);

            f.Colors("look.", ("stepOn", "#ffc84a"), ("stepOff", "#3a2619"), ("trackOn", "#3f7a2a"), ("trackOff", "#3a2619"), ("knobOn", "#e8ffc0"), ("knobOff", "#8a7050"), ("nameOver", "#ffe9b0"));
            // the knob's centre from the switch group, which stands on the row's corner
            f.Numbers("look.", ("knobLeft", 202 + 6), ("knobRight", 216 + 6));
            f.Whole("look.", ("firstRow", first), ("pitch", pitch), ("tightPitch", 20));
        }

        // ---------------------------------------------------------------- title

        static void BuildTitle(Transform root, Fields f)
        {
            var backdrop = Group(root, "Backdrop");
            var shade = Spawn.Sprite(backdrop, "dot", Px.Mid(0, 0, 330, 360), Back);
            shade.name = "Left Shade"; shade.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ShadePath);
            shade.transform.localScale = new Vector3(1, 360, 1);
            f.Set("tableGlow", Glow(backdrop, "Table Glow", 320, 188, 90, "#ff8a3c", Back + 1));
            var runes = Group(backdrop, "Runes");
            var ring = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Fx/tile_ring_1.png").OfType<Sprite>().First();
            var rings = new List<Object>();
            foreach (var (x, y) in new[] { (321, 156), (242, 187), (320, 187), (397, 187), (320, 219) })
            {
                var r = Additive(runes, "Rune " + (rings.Count + 1), ring, Px.Mid(x - 22, y - 8, ring.rect.width, ring.rect.height), Color.white, Back + 2);
                rings.Add(r);
            }
            f.SetAll("runes", rings);

            var header = Group(root, "Header");
            f.Set("logoGlow", Glow(header, "Logo Glow", 140, 50, 130, "#ff7a2a", Wall));
            f.Set("logoShadow", Logo(header, "Logo Shadow", 30, 72, Wall + 1, Px.Hex("#2a0c06"), null));
            f.Set("logo", Logo(header, "Logo", 26, 68, Wall + 2, Color.white, ("#fff4d8", "#e0602a")));
            f.Set("sub", UiKit.Text(header, "Subtitle", UiKit.TextStyle.Small, 30, 88, Front, "ui.title.subtitle", Px.Hex("#e0b880")));

            var menu = Group(root, "Menu");
            f.Set("begin", UiKit.PrimaryButton(menu, "Begin", 30, 104, 176, 36, Wall, "ui.title.begin", true));
            f.Set("journal", UiKit.RowButton(menu, "Journal", 30, 150, 176, 24, Wall, "ui.title.journal"));
            f.Set("goals", UiKit.RowButton(menu, "Goals", 30, 180, 176, 24, Wall, "ui.title.goals"));
            f.Set("settingsRow", UiKit.RowButton(menu, "Settings", 30, 210, 176, 24, Wall, "ui.title.settings"));
            var links = Group(menu, "Links");
            f.Set("howTo", UiKit.Link(links, "How To Play", 30, 258, Front, "ui.title.how_to_play"));
            f.Set("watchIntro", UiKit.Link(links, "Watch Intro", 206, 258, Front, "ui.title.watch_intro", Align.Right));
            f.Set("quit", UiKit.Link(links, "Quit Game", 30, 280, Front, "ui.title.quit"));

            var footer = Group(root, "Footer");
            f.Set("progress", UiKit.Text(footer, "Progress", UiKit.TextStyle.Small, 30, 346, Front, "", Quiet));
            UiKit.Text(footer, "Font Credit", UiKit.TextStyle.Small, 624, 334, Front, "ui.title.fonts", Quiet, Align.Right, true, 200, 12);

            var note = Group(root, "Weekly Note");
            f.Set("weeklyNote", note.gameObject);
            UiKit.PaperPanel(note, "Paper", 470, 12, 154, 98, Wall);
            var pin = Group(note, "Pin");
            Box(pin, "Head", 543, 8, 7, 7, Px.Hex("#c02c2c"), Front);
            Box(pin, "Shine", 544, 9, 2, 2, Px.Hex("#ff9a7a"), Front + 1);
            UiKit.Text(note, "Title", UiKit.TextStyle.Medium, 547, 32, Front, "ui.title.weekly_title", Px.Hex("#5a2410"), Align.Centre, false);
            UiKit.Text(note, "Text", UiKit.TextStyle.Small, 547, 48, Front, "ui.title.weekly_body1", C.paperText, Align.Centre, false, 138, 12);
            f.Set("weekly", UiKit.SecondaryButton(note, "Play", 502, 78, 90, 22, Front, "ui.title.weekly_play"));

            const int on = Question + UiKit.Step;
            var skip = Group(root, "Skip Question");
            f.Set("skip", skip.gameObject);
            UiKit.Shade(skip, "Shade", 0.72f, Question - 1);
            var window = Window(skip, "Window", 170, 110, 300, 130, Question);
            var words = Group(window, "Words");
            UiKit.Text(words, "Title", UiKit.TextStyle.Medium, 320, 138, on, "ui.title.skip_prompt_title", C.title, Align.Centre);
            UiKit.Text(words, "Line 1", UiKit.TextStyle.Small, 320, 162, on, "ui.title.skip_prompt_body1", C.text, Align.Centre);
            UiKit.Text(words, "Line 2", UiKit.TextStyle.Small, 320, 176, on, "ui.title.skip_prompt_body2", C.text, Align.Centre);
            var answers = Group(window, "Answers");
            f.Set("skipTutorial", UiKit.SecondaryButton(answers, "Skip", 184, 204, 130, 24, on, "ui.title.skip_tutorial"));
            f.Set("skipPlay", UiKit.PrimaryButton(answers, "Play", 326, 204, 130, 24, on, "ui.title.skip_prompt_play"));
            skip.gameObject.SetActive(false);

            f.Set("settingsView", Nested<SettingsView>(SettingsPath, root));

            f.Numbers("timing.", ("fadeIn", 0.8f), ("subDelay", 0.4f), ("subFade", 0.6f), ("logoDrop", 14), ("logoGlow", 0.28f), ("logoFlicker", 0.05f), ("flickerSpeed", 9),
                ("pulseSpeed", 1.7f), ("tableGlow", 0.16f), ("tableSwing", 0.12f), ("runeGlow", 0.25f), ("runeSwing", 0.3f), ("emberRate", 4), ("emberY", 196), ("emberLife", 5));
            f.Whole("timing.", ("emberOrder", Back + 3));
            f.Vector("timing.emberX", 245, 395); f.Vector("timing.emberVx", -5, 5); f.Vector("timing.emberVy", 15, 33);
            f.Colour("timing.ember", new Color(2.2f, 1.2f, 0.4f, 0.8f));
        }

        static Label Logo(Transform parent, string name, int x, int baseline, int order, Color color, (string top, string bottom)? fade)
        {
            var label = Spawn.Text(parent, Loc.T("ui.title.logo"), x, 0, FontKind.Logo, 64, color, order);
            label.name = name;
            label.transform.position = Px.At(x, baseline - KitPart.Ascent(label));
            label.SetKey("ui.title.logo");
            if (fade.HasValue)
            {
                label.main.enableVertexGradient = true;
                label.main.colorGradient = new TMPro.VertexGradient(Px.Hex(fade.Value.top), Px.Hex(fade.Value.top), Px.Hex(fade.Value.bottom), Px.Hex(fade.Value.bottom));
            }
            return label;
        }

        // ---------------------------------------------------------------- pause

        static void BuildPause(Transform root, Fields f)
        {
            const int on = Pause + UiKit.Step, y = 44;
            var menu = Group(root, "Menu");
            f.Set("menu", menu.gameObject);
            f.Set("outside", UiKit.Shade(menu, "Shade", 0.7f, Pause - 1).GetComponent<Clickable>());
            var window = Window(menu, "Window", 50, y, 540, 272, Pause);
            f.Set("window", window);
            UiKit.Text(Group(window, "Header"), "Title", UiKit.TextStyle.Big, 70, y + 34, on, "ui.pause.title", C.title);

            var actions = Group(window, "Actions");
            f.Set("actions", actions.gameObject);
            f.Set("resume", UiKit.PrimaryButton(actions, "Resume", 70, y + 52, 150, 34, on, "ui.pause.resume"));
            f.Set("journal", UiKit.SecondaryButton(actions, "Journal", 70, y + 98, 150, 24, on, "ui.title.journal"));
            f.Set("settingsButton", UiKit.SecondaryButton(actions, "Settings", 70, y + 128, 150, 24, on, "ui.title.settings"));
            f.Set("leave", UiKit.SecondaryButton(actions, "Leave", 70, y + 158, 150, 24, on, "ui.pause.quit"));

            var question = Group(window, "Leave Question");
            f.Set("question", question.gameObject);
            UiKit.Text(question, "What Goes", UiKit.TextStyle.Small, 70, y + 66, on, "ui.pause.quit_body1", C.text);
            UiKit.Text(question, "What Stays", UiKit.TextStyle.Small, 70, y + 79, on, "ui.pause.quit_body2", C.text);
            f.Set("stay", UiKit.PrimaryButton(question, "Stay", 70, y + 104, 150, 30, on, "ui.pause.stay"));
            f.Set("leaveYes", UiKit.SecondaryButton(question, "Leave", 70, y + 144, 150, 24, on, "ui.pause.quit_confirm"));
            question.gameObject.SetActive(false);

            var code = Group(window, "Run Code");
            f.Set("codeLines", code.gameObject);
            UiKit.Text(code, "Caption", UiKit.TextStyle.Small, 70, y + 238, on, "ui.pause.code", Quiet);
            f.Set("code", UiKit.Text(code, "Code", UiKit.TextStyle.Small, 70, y + 252, on, "", C.muted));

            var run = Group(window, "Run");
            Box(run, "Board", 236, y + 14, 338, 244, Px.Hex("#150d0a"), on);
            var state = Group(run, "State");
            f.Set("depth", UiKit.Text(state, "Depth", UiKit.TextStyle.Medium, 248, y + 33, on + 2, "", Px.Hex("#f6e3c0")));
            f.Set("potency", UiKit.Text(state, "Potency", UiKit.TextStyle.Small, 562, y + 33, on + 2, "", Px.Hex("#ffcf8a"), Align.Right));
            UiKit.Divider(state, "Rule", 248, y + 40, 314, on + 1);
            var cards = Group(run, "Catalysts");
            for (int i = 0; i < 6; i++)
            {
                int top = y + 46 + i * 35; string at = "held.Array.data[" + i + "].";
                var row = Group(cards, "Catalyst " + i, 248, top);
                f.Set(at + "root", row.gameObject);
                f.Set(at + "slot", UiKit.Slot(row, "Slot", 248, top, 28, on + 1));
                f.Set(at + "name", UiKit.Text(row, "Name", UiKit.TextStyle.Small, 284, top + 10, on + 2, "", Px.Hex("#ffe0a0")));
                f.Set(at + "text", UiKit.Text(row, "Effect", UiKit.TextStyle.Small, 284, top + 22, on + 2, "", C.muted, Align.Left, true, 284, 11));
            }
            f.Set("free", UiKit.Text(run, "Free Slots", UiKit.TextStyle.Small, 248, y + 238, on + 2, "", Px.Hex("#7a6248")));
            menu.gameObject.SetActive(false);

            f.Set("settingsView", Nested<SettingsView>(SettingsPath, root));
        }

        // ---------------------------------------------------------------- parts

        static Transform Group(Component parent, string name) => Spawn.Root(name, parent.transform);

        /// <summary>A group whose origin is an art point, for one that is moved or clicked at run time.</summary>
        static Transform Group(Component parent, string name, int x, int y)
        {
            var group = Group(parent, name);
            group.position = Px.At(x, y);
            return group;
        }

        /// <summary>A wooden window that holds its contents (it drops in as a whole) and keeps clicks on it from the shade behind.</summary>
        static KitPart Window(Transform parent, string name, int x, int y, int w, int h, int order)
        {
            var window = UiKit.WoodPanel(parent, name, x, y, w, h, order);
            Hit(window.transform, w, h, order);
            return window;
        }

        static Clickable Hit(Transform at, int w, int h, int order)
        {
            var c = Spawn.Click(at.gameObject, new Vector2(w, h), order);
            c.offset = new Vector2(w / 2f, -h / 2f);
            return c;
        }

        static SpriteRenderer Box(Transform parent, string name, int x, int y, int w, int h, Color color, int order)
        {
            var r = Spawn.Rect(parent, x, y, w, h, color, order);
            r.name = name;
            return r;
        }

        static SpriteRenderer Additive(Transform parent, string name, Sprite sprite, Vector3 at, Color color, int order)
        {
            var r = Spawn.Sprite(parent, "dot", at, order, AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Shaders/Glow.mat"));
            r.name = name; r.sprite = sprite; r.color = color;
            return r;
        }

        static SpriteRenderer Glow(Transform parent, string name, int x, int y, int radius, string color, int order)
        {
            var r = Additive(parent, name, Art.Lib.Sprite("glow"), Px.At(x, y), Px.Hex(color), order);
            r.transform.localScale = Vector3.one * (2f * radius / r.sprite.rect.width);
            return r;
        }

        static T Nested<T>(string path, Transform parent) where T : Component =>
            ((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path), parent)).GetComponent<T>();

        /// <summary>The dark that fades out to the right behind the title's menu: one row of pixels, stretched down the screen.</summary>
        static void WriteTitleShade()
        {
            const int w = 330;
            var t = new Texture2D(w, 1, TextureFormat.RGBA32, false);
            for (int x = 0; x < w; x++)
            {
                float k = x / (float)w;
                t.SetPixel(x, 0, Px.Hex("#08040a", k < 0.6f ? Mathf.Lerp(0.93f, 0.8f, k / 0.6f) : Mathf.Lerp(0.8f, 0, (k - 0.6f) / 0.4f)));
            }
            var png = t.EncodeToPNG(); Object.DestroyImmediate(t);
            if (File.Exists(ShadePath) && File.ReadAllBytes(ShadePath).SequenceEqual(png)) return;
            File.WriteAllBytes(ShadePath, png);
            AssetDatabase.ImportAsset(ShadePath);
        }

        // ---------------------------------------------------------------- the view's serialized fields

        /// <summary>Writes a view's fields by path; a path that does not exist, or an object field left empty, stops the tool.</summary>
        sealed class Fields
        {
            readonly SerializedObject so;
            public Fields(Object view) => so = new SerializedObject(view);

            SerializedProperty Find(string path) => so.FindProperty(path) ?? Grown(path) ?? throw new Exception(so.targetObject.GetType().Name + " has no field " + path);

            // an array that is too short for data[i]: make it longer
            SerializedProperty Grown(string path)
            {
                int at = path.IndexOf(".Array.data[", StringComparison.Ordinal); if (at < 0) return null;
                var array = so.FindProperty(path.Substring(0, at)); if (array == null) return null;
                int open = at + ".Array.data[".Length;
                array.arraySize = Mathf.Max(array.arraySize, int.Parse(path.Substring(open, path.IndexOf(']', open) - open)) + 1);
                return so.FindProperty(path);
            }

            public void Set(string path, Object value) { Find(path).objectReferenceValue = value; if (Find(path).objectReferenceValue == null) throw new Exception(path + " does not take " + value); }
            public void SetAll(string path, List<Object> values)
            {
                Find(path).arraySize = values.Count;
                for (int i = 0; i < values.Count; i++) Set(path + ".Array.data[" + i + "]", values[i]);
            }
            public void Colors(string prefix, params (string name, string hex)[] values) { foreach (var v in values) Colour(prefix + v.name, Px.Hex(v.hex)); }
            public void Colour(string path, Color value) => Find(path).colorValue = value;
            public void Numbers(string prefix, params (string name, float value)[] values) { foreach (var v in values) Find(prefix + v.name).floatValue = v.value; }
            public void Whole(string prefix, params (string name, int value)[] values) { foreach (var v in values) Find(prefix + v.name).intValue = v.value; }
            public void Vector(string path, float x, float y) => Find(path).vector2Value = new Vector2(x, y);

            public void Check()
            {
                so.ApplyModifiedPropertiesWithoutUndo();
                var p = so.GetIterator();
                while (p.NextVisible(true))
                    if (p.propertyType == SerializedPropertyType.ObjectReference && p.objectReferenceValue == null) throw new Exception(so.targetObject.GetType().Name + "." + p.propertyPath + " is empty");
            }
        }
    }
}
