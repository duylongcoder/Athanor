using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Athanor.Game;
using Athanor.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Pictures of the bench screen in Main.unity for a look by eye, the world under the HUD as in the game, in English and Vietnamese, in
    /// results/shots (not golden files). The scene is changed in memory only. Batch: -executeMethod Athanor.EditorTools.HudShots.Run
    /// </summary>
    public static class HudShots
    {
        const BindingFlags NonPublic = BindingFlags.Instance | BindingFlags.NonPublic;
        static string Dir => Path.Combine(Directory.GetParent(Directory.GetParent(Application.dataPath).FullName).FullName, "results", "shots");
        static BenchView bench; static DepthStage stage; static ContentDb db;

        [MenuItem("Athanor/Write Bench Shots")]
        public static void Run()
        {
            EditorGlobals.Inject();
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);
            T One<T>() where T : Component => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).Single();
            bench = One<BenchView>(); stage = One<DepthStage>(); db = new ContentDb(ContentAssets.Data());
            foreach (Transform screen in bench.transform.parent) screen.gameObject.SetActive(screen == bench.transform);
            foreach (var hidden in new Component[] { One<ReactionCutscene>(), One<SimpleCutscene>(), One<TutorialManager>() }) hidden.gameObject.SetActive(false);
            One<GameManager>().cutsceneRoom.SetActive(false); One<GameManager>().workshop.SetActive(true);
            bench.Bind(db, new FxRefs(One<ScreenFx>(), One<Sparks>()));
            stage.window.Bind(); stage.PlaceTiles(bench, bench.TileCount);
            stage.rig.Flat = false; stage.rig.Apply(); stage.rig.SetView(Vector2.zero, Vector2.zero);
            Call(One<Dust>(), "Start");
            try
            {
                foreach (var lang in new[] { Loc.English, Loc.Vietnamese })
                {
                    Loc.Set(lang);
                    Shoot("bench-empty-d1", 1, (r, j) => { });
                    Shoot("bench-hot-known-d16", 16, (r, j) => { Lay(r, Hot); foreach (var x in db.Recipes) if (x.items.All(Hot.Contains)) j.Learn(x.items); Fill(r, "asp", 2); Fill(r, "cat", 5); });
                    Shoot("bench-hot-unknown-d16", 16, (r, j) => { Lay(r, Hot); Fill(r, "asp", 2); Fill(r, "cat", 5); });
                    Shoot("bench-hot-many-d16", 16, (r, j) => Lay(r, Full));
                    Shoot("bench-seed-d22", 22, (r, j) => { Seed(r, 20); Fill(r, "cat", 6); Lay(r, Hot); });
                    Shoot("bench-tip-seed-d22", 22, (r, j) => { Seed(r, 20); Lay(r, Full); }, "seedHit");
                    Shoot("bench-tip-overheat-d22", 22, (r, j) => { Seed(r, 20); Lay(r, Full); }, "overheatHit");
                    Shoot("bench-rack-d50", 50, (r, j) => { Rack(r); Seed(r, 12); Fill(r, "cat", 6); Set(r, "Potency", 1234567L); });
                    Shoot("bench-rack-d49", 49, (r, j) => { Rack(r); Fill(r, "cat", 6); Set(r, "Potency", 700000L); });
                    Shoot("bench-crowded-d16", 16, (r, j) =>
                    {
                        Fill(r, "asp", 3); Fill(r, "cat", 6); Hand(r, 8);
                        Field(r, "riShift").SetValue(r, 2); Field(r, "tripleFirst").SetValue(r, true);
                    });
                }
            }
            finally { Loc.Set(Loc.English); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); }
            Debug.Log("HudShots: wrote " + Dir);
        }

        /// <summary>The mock's hot bench (its tutorial step 9) with a discovery on it, and a bench with every tile taken.</summary>
        static readonly string[] Hot = { null, "iron_ore", null, "moondust", "ember_coal", "deep_tear", null, "steam_wisp", null };
        static readonly string[] Full = { "thunder_heart", "iron_ore", "storm_glass", "moondust", "sun_amalgam", "deep_tear", "ember_coal", "sulfur", "glowmoss" };

        static void Shoot(string name, int depth, Action<RunState, Journal> arrange, string hover = null)
        {
            var journal = new Journal();
            for (int i = 1; i < 7; i++) journal.Learn(db.Recipes[i * 10].items);
            var run = new RunState(db, journal, 5, depth);
            arrange(run, journal);
            typeof(RunState).GetMethod("RebuildRules", NonPublic).Invoke(run, null);
            stage.ShowMood(depth, true); stage.window.Show(depth);
            foreach (var gone in bench.GetComponentsInChildren<CardView>(true)) gone.gameObject.SetActive(false);      // Destroy waits for a frame that never comes here
            foreach (var l in bench.GetComponentsInChildren<Label>(true)) Call(l, "Relabel");
            bench.Bind(run, journal); bench.InputEnabled = true; bench.Refresh();
            var made = db.Recipes[0];
            bench.Hud.Note(new ReactionEvent { Items = made.items, Tiles = new int[made.items.Length], Result = made.result, Potency = 12840, Chain = 2 }, db);
            bench.Hud.Hint(new HintData { material = "nightshade_ink", partnerKind = "Plant" }, db);
            bench.Hud.Tick(0.016f);
            if (hover != null)      // the pointer rests on that area of the Hud: its tooltip comes up
            {
                var area = (Clickable)Field(bench.Hud, hover).GetValue(bench.Hud);
                area.onEnter(); bench.Tick(0.4f); bench.Tick(0.4f); area.onExit();
            }
            else ((Tooltip)Field(bench, "tip").GetValue(bench)).gameObject.SetActive(false);
            for (int i = 0; i < bench.TileCount; i++) bench.Tile(i).Tick(1);
            foreach (var b in bench.GetComponentsInChildren<UiButton>(true)) b.Tick(0);
            foreach (var p in bench.GetComponentsInChildren<KitPart>(true)) p.Layout();
            foreach (var f in bench.GetComponentsInChildren<KitFit>(true)) f.Fit();
            foreach (var c in bench.GetComponentsInChildren<CardView>(false)) { c.transform.position = c.home; c.Tick(0.016f); }
            foreach (var l in bench.GetComponentsInChildren<LinkView>(true)) Call(l, "Update");
            Call(stage.mood.dust, "LateUpdate");
            foreach (var t in bench.GetComponentsInChildren<TMPro.TMP_Text>(true)) t.ForceMeshUpdate();
            Overflows(name);

            var world = stage.rig.worldCamera; var ui = stage.rig.uiCamera;
            foreach (var m in ui.GetComponents<MonoBehaviour>()) if (m.GetType().Name == "PixelPerfectCamera") m.enabled = false;
            var rt = RenderTexture.GetTemporary(Px.W * 2, Px.H * 2, 24, RenderTextureFormat.ARGB32);
            var old = RenderTexture.active;
            try
            {
                world.Render(); world.Render();
                ui.rect = new Rect(0, 0, 1, 1); ui.orthographicSize = Px.H / 2f; ui.targetTexture = rt;
                ui.Render(); ui.Render(); ui.targetTexture = null;
                RenderTexture.active = rt;
                var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
                ViewCapture.Save(tex, Path.Combine(Dir, name + "." + Loc.Code + ".png"));
                Object.DestroyImmediate(tex);
            }
            finally { RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt); }
        }

        /// <summary>Logs every two texts of the bench that cover each other, and every one that leaves the screen.</summary>
        static void Overflows(string shot)
        {
            var texts = bench.GetComponentsInChildren<Label>(false).Where(l => l.Text != "" && l.main.color.a > 0 && l.GetComponentInParent<CardView>() == null)
                .Select(l => (l, b: l.main.renderer.bounds)).ToArray();
            for (int i = 0; i < texts.Length; i++)
            {
                var a = texts[i].b;
                if (a.min.x < -Px.W / 2f || a.max.x > Px.W / 2f || a.min.y < -Px.H / 2f || a.max.y > Px.H / 2f) Debug.Log("[overlap] " + shot + " " + Loc.Code + " off screen: " + texts[i].l.Text);
                for (int k = i + 1; k < texts.Length; k++)
                {
                    var b = texts[k].b;
                    float w = Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x), h = Mathf.Min(a.max.y, b.max.y) - Mathf.Max(a.min.y, b.min.y);
                    if (w > 1 && h > 3) Debug.Log("[overlap] " + shot + " " + Loc.Code + ": \"" + texts[i].l.Text + "\" and \"" + texts[k].l.Text + "\" " + w + "x" + h);
                }
            }
        }

        // ---- putting a run into a state (through its private fields: no rule leads there in a few moves) ------------------------

        static void Call(object owner, string method) => owner.GetType().GetMethod(method, NonPublic).Invoke(owner, null);
        static FieldInfo Field(object owner, string name) => owner.GetType().GetField(name, NonPublic) ?? throw new MissingFieldException(name);
        static void Set(RunState run, string property, object value) => typeof(RunState).GetProperty(property).SetValue(run, value);
        static List<T> List<T>(RunState run, string field) => (List<T>)Field(run, field).GetValue(run);

        static void Lay(RunState run, string[] tiles) { for (int i = 0; i < tiles.Length; i++) run.Bench.Tiles[i] = tiles[i]; }
        static void Seed(RunState run, int madeAt) { Set(run, "SeedHeld", db.Materials.First(m => db.IsUltimate(m.id)).id); Set(run, "SeedDepth", madeAt); }
        static void Rack(RunState run) { var hand = List<string>(run, "hand"); foreach (var m in db.Materials.Where(m => m.tier > 0 && !db.IsUltimate(m.id)).Take(db.Rules.rackSize)) hand.Add(m.id); }
        static void Hand(RunState run, int size) { var hand = List<string>(run, "hand"); foreach (var m in db.Starters.OrderByDescending(m => m.name.Length)) if (hand.Count < size) hand.Add(m.id); }

        static void Fill(RunState run, string what, int count)
        {
            if (what == "cat") { for (int i = 0; i < count; i++) List<CatalystData>(run, "catalysts").Add(db.Catalysts[i * 2]); return; }
            int[] at = { 0, 2, 6 };
            foreach (var a in db.Aspects.Where(a => a.scope != "Bench" && a.effect != AspectEffects.Cold && a.effect != AspectEffects.Bridge && a.effect != AspectEffects.Attuned).Take(count))
            {
                var aspects = List<AspectInstance>(run, "aspects");
                aspects.Add(new AspectInstance { Data = a, Tiles = new[] { at[aspects.Count] } });
            }
        }
    }
}
