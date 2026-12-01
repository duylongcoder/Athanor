using System.Collections.Generic;
using System.IO;
using Athanor.Gameplay;
using Athanor.Game;
using UnityEditor;
using UnityEngine;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Builds the Settings scroll view in Title.prefab and the two-column pause in Pause.prefab (design/ux/settings-scroll.md section 3).
    /// The prefabs stay the source of truth; this edits them once and stops when the work is already there.
    /// Batch: -executeMethod Athanor.EditorTools.SettingsScrollTool.Run
    /// </summary>
    public static class SettingsScrollTool
    {
        const string TitlePath = "Assets/Prefabs/Views/Title.prefab", PausePath = "Assets/Prefabs/Views/Pause.prefab";

        [MenuItem("Athanor/Settings/Build Scroll View")]
        public static void Run() { Title(); Pause(); }

        static T Obj<T>(SerializedObject so, string name) where T : Object => (T)so.FindProperty(name).objectReferenceValue;

        static void SetFloats(SerializedObject so, string path, Dictionary<string, float> values)
        {
            foreach (var kv in values) so.FindProperty(path + "." + kv.Key).floatValue = kv.Value;
        }

        static void SetKey(Label l, string key)
        {
            var so = new SerializedObject(l); so.FindProperty("key").stringValue = key; so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Words(Label l, string text) { l.main.text = text; if (l.shadow != null) l.shadow.text = text; }

        static void Title()
        {
            var root = PrefabUtility.LoadPrefabContents(TitlePath);
            try
            {
                var view = root.GetComponent<TitleView>();
                var so = new SerializedObject(view);
                if (so.FindProperty("viewport").objectReferenceValue != null)
                {
                    // already built: only the authored English words of the two new labels (a run-time label is rewritten from its key)
                    Words(Obj<Label>(so, "sfxLabel"), "Sound effects"); Words(Obj<Label>(so, "musicLabel"), "Music");
                    PrefabUtility.SaveAsPrefabAsset(root, TitlePath);
                    return;
                }
                var panel = Obj<Transform>(so, "panel");
                var langLabel = Obj<Label>(so, "langLabel"); var langValue = Obj<Label>(so, "langValue");
                var swayFill = Obj<SpriteRenderer>(so, "swayFill");
                var cells = so.FindProperty("cell"); var edges = so.FindProperty("cellEdge"); var fills = so.FindProperty("cellFill"); var hits = so.FindProperty("cellHit");
                var langCell = (Transform)cells.GetArrayElementAtIndex(1).objectReferenceValue;

                // every row part moves under one Rows transform (world positions kept)
                var rows = new GameObject("Rows").transform; rows.SetParent(panel, false);
                foreach (var n in new[] { "langLabel", "langValue", "vibLabel", "vibValue", "swayLabel", "swayValue", "swayBox", "swayFill", "vibBox", "vibFill" })
                    ((Component)so.FindProperty(n).objectReferenceValue).transform.SetParent(rows, true);
                for (int i = 0; i < 3; i++) ((Transform)cells.GetArrayElementAtIndex(i).objectReferenceValue).SetParent(rows, true);

                // Sound effects and Music: a label, a cell (edge, fill, hit), a number and ten pips each
                int e = langCell.GetChild(0).GetSiblingIndex();
                var cellParts = new List<Transform>();
                for (int r = 0; r < 2; r++)
                {
                    string id = r == 0 ? "sfx" : "music";
                    var label = Object.Instantiate(langLabel, rows); label.name = "text " + id; SetKey(label, "ui.settings." + id); Words(label, id == "sfx" ? "Sound effects" : "Music");
                    var number = Object.Instantiate(langValue, rows); number.name = "text " + id + " number"; SetKey(number, ""); Words(number, "0");
                    var c = Object.Instantiate(langCell, rows); c.name = "cell " + id;
                    cellParts.Add(c);
                    so.FindProperty(id + "Label").objectReferenceValue = label; so.FindProperty(id + "Number").objectReferenceValue = number;
                }
                cells.arraySize = edges.arraySize = fills.arraySize = hits.arraySize = 5;
                for (int r = 0; r < 2; r++)
                {
                    var c = cellParts[r];
                    cells.GetArrayElementAtIndex(3 + r).objectReferenceValue = c;
                    edges.GetArrayElementAtIndex(3 + r).objectReferenceValue = c.GetChild(0).GetComponent<SpriteRenderer>();
                    fills.GetArrayElementAtIndex(3 + r).objectReferenceValue = c.GetChild(1).GetComponent<SpriteRenderer>();
                    hits.GetArrayElementAtIndex(3 + r).objectReferenceValue = c.GetChild(2).GetComponent<Clickable>();
                }
                var pips = so.FindProperty("pips"); pips.arraySize = 20;
                for (int i = 0; i < 20; i++)
                {
                    var p = Object.Instantiate(swayFill, rows); p.name = "pip " + (i < 10 ? "sfx " : "music ") + (i % 10);
                    p.gameObject.SetActive(true);
                    pips.GetArrayElementAtIndex(i).objectReferenceValue = p;
                }

                // the viewport mask (the 1 px sprite of swayFill, scaled at run time) and the scroll bar
                var vp = new GameObject("Viewport"); vp.transform.SetParent(panel, false);
                var mask = vp.AddComponent<SpriteMask>(); mask.sprite = swayFill.sprite;
                so.FindProperty("viewport").objectReferenceValue = mask;
                foreach (var sr in rows.GetComponentsInChildren<SpriteRenderer>(true)) sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                var track = Object.Instantiate(swayFill, panel); track.name = "bar track"; track.sortingOrder = 444;
                var thumb = Object.Instantiate(swayFill, panel); thumb.name = "bar thumb"; thumb.sortingOrder = 445;
                track.maskInteraction = thumb.maskInteraction = SpriteMaskInteraction.None;
                track.gameObject.SetActive(false); thumb.gameObject.SetActive(false);
                so.FindProperty("barTrack").objectReferenceValue = track; so.FindProperty("barThumb").objectReferenceValue = thumb;

                SetFloats(so, "layout", new Dictionary<string, float>
                {
                    { "viewX", 24 }, { "viewY", 52 }, { "viewW", 268 }, { "viewH", 86 }, { "barX", 295 }, { "barW", 3 }, { "barMin", 8 },
                    { "wheelStep", 14 }, { "dragSlop", 4 }, { "numberDx", 14 }, { "pipStep", 10 },
                });
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, TitlePath);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        static void Pause()
        {
            var root = PrefabUtility.LoadPrefabContents(PausePath);
            try
            {
                var so = new SerializedObject(root.GetComponent<PauseMenu>());
                if (so.FindProperty("sfx").objectReferenceValue != null) return;
                var vib = Obj<UiButton>(so, "vibration");
                foreach (var id in new[] { "sfx", "music" })
                {
                    var b = Object.Instantiate(vib, vib.transform.parent); b.name = "Button ui.pause." + id;
                    SetKey(b.Text, "ui.pause." + id);
                    so.FindProperty(id).objectReferenceValue = b;
                }
                SetFloats(so, "layout", new Dictionary<string, float>
                {
                    { "dialogTop", 75 }, { "buttonX", 184 }, { "settingsX", 336 }, { "howToDy", 80 }, { "quitDy", 122 }, { "hintX", 244 }, { "hintDy", 107 },
                    { "sfxDy", 50 }, { "musicDy", 80 }, { "vibDy", 110 },
                });
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, PausePath);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        // ---- evidence pictures (1x, the view alone as the golden shots draw it) ----------------------------

        static string Evidence(string name) => Path.Combine(Directory.GetParent(Directory.GetParent(Application.dataPath).FullName).FullName, "production", "qa", "evidence", name + ".png");

        /// <summary>Writes production/qa/evidence/sound-settings-{en,vi}[-scrolled].png and pause-sound-{en,vi}.png. Batch: -executeMethod Athanor.EditorTools.SettingsScrollTool.Shots</summary>
        public static void Shots()
        {
            EditorGlobals.Inject();
            try
            {
                foreach (var lang in new[] { Loc.English, Loc.Vietnamese })
                {
                    Loc.Set(lang);
                    string tag = lang == Loc.English ? "en" : "vi";
                    Haptics.ForceSupported = lang == Loc.Vietnamese;           // the phone case in Vietnamese: five rows
                    Shot("sound-settings-" + tag, TitleSettings(0));
                    if (lang == Loc.English) Shot("sound-settings-en-scrolled", TitleSettings(28));
                    Haptics.ForceSupported = true;
                    Shot("pause-sound-" + tag, PauseOpen());
                }
            }
            finally { Haptics.ForceSupported = null; Loc.Set(Loc.English); }
        }

        static void Shot(string name, GameObject root)
        {
            try
            {
                // Edit Mode never runs OnEnable, so a keyed label still has its authored text: rewrite them from their keys
                foreach (var l in root.GetComponentsInChildren<Label>(true)) typeof(Label).GetMethod("Relabel", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(l, null);
                DG.Tweening.DOTween.CompleteAll(); ViewCapture.Save(ViewCapture.RenderAsShown(root), Evidence(name));
            }
            finally
            {
                foreach (var m in root.GetComponentsInChildren<MonoBehaviour>(true))
                    m.GetType().GetMethod("OnDestroy", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly)?.Invoke(m, null);
                Object.DestroyImmediate(root);
            }
        }

        static GameObject TitleSettings(int scroll)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(TitlePath));
            var view = go.GetComponent<TitleView>();
            var fx = new GameObject("fx"); fx.transform.SetParent(go.transform, false);
            var screen = fx.AddComponent<ScreenFx>();
            var so = new SerializedObject(screen);
            foreach (var n in new[] { "flash", "black" })
            {
                var g = new GameObject(n); g.transform.SetParent(fx.transform, false);
                so.FindProperty(n).objectReferenceValue = g.AddComponent<SpriteRenderer>();
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            view.Bind(new Settings { sfx = 7, music = 5 }, new FxRefs(screen, fx.AddComponent<Sparks>()));
            view.Open(0, 0, 0, 0);
            go.transform.Find("Button ui.title.settings").GetComponent<Clickable>().onClick();
            view.ScrollTo(scroll);
            return go;
        }

        static GameObject PauseOpen()
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PausePath));
            var menu = go.GetComponent<PauseMenu>();
            menu.Bind(new Settings { sfx = 7, music = 5 });
            menu.Open();
            return go;
        }
    }
}
