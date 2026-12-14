using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Athanor.Game;
using Athanor.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Strips of frames of the bench's reactions, for a look by eye, in results/shots (not golden files): each tier, a Surge, a Blast and
    /// the target's moment, in English and Vietnamese. Plays IgniteSequence in Main.unity in play mode at a fixed 60 frames a second, on
    /// outcomes written by hand, so nothing is saved. Leaves the Editor when done.
    /// Batch: -executeMethod Athanor.EditorTools.FxShots.Run
    /// </summary>
    public static class FxShots
    {
        const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        const int Columns = 3;
        static string Dir => Path.Combine(Directory.GetParent(Directory.GetParent(Application.dataPath).FullName).FullName, "results", "shots");
        static IEnumerator script;
        static int lastFrame;
        static double giveUp;

        /// <summary>async void: the command line waits for it, so the Editor lives on through play mode.</summary>
        // lint-ignore: UL006 -executeMethod entry point: the command line must wait on this void method, not a Task
        public static async void Run()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            script = Script();
            giveUp = EditorApplication.timeSinceStartup + 420;
            EditorApplication.update += Step;
            EditorApplication.EnterPlaymode();
            while (script != null) await Task.Yield();
        }

        static void Step()
        {
            if (EditorApplication.timeSinceStartup > giveUp) { Debug.LogError("FxShots: gave up, play mode " + Application.isPlaying); Leave(1); return; }
            if (!Application.isPlaying || Time.frameCount == lastFrame) return;
            lastFrame = Time.frameCount;
            try { if (!script.MoveNext()) { Debug.Log("FxShots: wrote " + Dir); Leave(0); } }
            catch (Exception e) { Debug.LogException(e); Leave(1); }
        }

        static void Leave(int code)
        {
            script = null;
            EditorApplication.update -= Step;
            EditorApplication.Exit(code);
        }

        static T Get<T>(object owner, string field) => (T)owner.GetType().GetField(field, Hidden).GetValue(owner);

        static ReactionEvent Event(int hub, int[] tiles, string[] on, string result, long potency, int chain) =>
            new ReactionEvent { Hub = hub, Tiles = tiles, Items = Array.ConvertAll(tiles, t => on[t]), Result = result, Potency = potency, Chain = chain };

        static IEnumerator Script()
        {
            for (int i = 0; i < 5; i++) yield return null;
            Time.captureDeltaTime = 1 / 60f;
            var game = Object.FindAnyObjectByType<GameManager>();
            game.StopAllCoroutines();
            Get<TitleView>(game, "title").gameObject.SetActive(false);
            Get<ScreenFx>(game, "screenFx").SetBlack(0);
            var ignite = Get<IgniteSequence>(game, "ignite");
            ColourCheck();

            string[] pair = { "moondust", "ember_coal", "sunbloom", "glowmoss", "deep_tear", null, null, "iron_ore", null };
            var plays = new (string name, int depth, long before, int[] frames, Func<List<ReactionEvent>> events)[]
            {
                ("tier1", 1, 66, new[] { 6, 14, 17, 22, 32, 42 }, () => new List<ReactionEvent> { Event(4, new[] { 4, 3 }, pair, "steam_wisp", 66, 1) }),
                ("tier2", 12, 300, new[] { 12, 22, 24, 28, 40, 54 }, () => new List<ReactionEvent> { Event(4, new[] { 4, 1, 3 }, pair, "pixie_wing", 740, 1) }),
                ("tier3", 22, 300, new[] { 24, 33, 40, 46, 56, 74 }, () => new List<ReactionEvent> { Event(4, new[] { 4, 1, 3 }, pair, "sun_amalgam", TargetShare(22), 1) }),
                ("surge", 5, 600, new[] { 24, 33, 40, 46, 60, 80 }, () => { var e = Event(4, new[] { 4, 1, 3 }, pair, "sun_amalgam", 1250, 1); e.Surge = true; return new List<ReactionEvent> { e }; }),
                ("blast", 5, 600, new[] { 24, 35, 41, 50, 70, 105 }, () => { var e = Event(4, new[] { 4, 1 }, pair, "sulfur", 0, 1); e.Exploded = true; return new List<ReactionEvent> { e }; }),
                ("target", 3, 500, new[] { 44, 64, 68, 78, 96, 120 }, () => new List<ReactionEvent> { Event(4, new[] { 4, 3 }, pair, "steam_wisp", 320, 1) }),
            };
            foreach (var lang in new[] { Loc.English, Loc.Vietnamese })
            {
                Loc.Set(lang);
                foreach (var play in plays)
                {
                    var run = new RunState(game.Db, new Journal(), 5, play.depth, new RunOptions());
                    for (int i = 0; i < pair.Length; i++) run.Bench.Tiles[i] = pair[i];
                    typeof(RunState).GetProperty("Potency").SetValue(run, play.before);
                    game.depthStage.ShowMood(play.depth, true);
                    Get<WindowView>(game, "window").Show(play.depth);
                    game.Bench.gameObject.SetActive(true);
                    game.Bench.Bind(run, new Journal());
                    game.Bench.Refresh();
                    game.Bench.ClearLinks();
                    for (int i = 0; i < 45; i++) yield return null;
                    var events = play.events();
                    bool lost = events[events.Count - 1].Exploded;
                    var final = lost ? new string[9] : (string[])pair.Clone();
                    var made = new bool[9];
                    foreach (var e in events) if (!lost) { foreach (int t in e.Tiles) final[t] = null; final[e.Hub] = e.Result; made[e.Hub] = true; }
                    var outcome = new IgniteOutcome { Events = events, Final = final, Made = made, Exploded = lost };
                    var routine = ignite.StartCoroutine(ignite.Play(outcome, run, game.Db, play.before, null, false));
                    var frames = new List<Texture2D>();
                    for (int f = 0, next = 0; next < play.frames.Length; f++)
                    {
                        if (f == play.frames[next]) { frames.Add(Grab(game.depthStage.rig)); next++; }
                        yield return null;
                    }
                    Save(frames, "fx-" + play.name + "." + lang);
                    for (int i = 0; i < 150; i++) yield return null;
                    ignite.StopCoroutine(routine);
                }
            }
            Loc.Set(Loc.English);
        }

        static long TargetShare(int depth) => Object.FindAnyObjectByType<GameManager>().Db.TargetFor(depth) / 2;

        static Texture2D Grab(DepthRig rig)
        {
            rig.worldCamera.Render();
            var cam = rig.uiCamera;
            var rt = RenderTexture.GetTemporary(Px.W, Px.H, 24);
            var (was, active) = (cam.targetTexture, RenderTexture.active);
            cam.targetTexture = rt; cam.Render(); cam.targetTexture = was;
            RenderTexture.active = rt;
            var tex = new Texture2D(Px.W, Px.H, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, Px.W, Px.H), 0, 0); tex.Apply();
            RenderTexture.active = active; RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        static void Save(List<Texture2D> frames, string name)
        {
            int rows = (frames.Count + Columns - 1) / Columns;
            var strip = new Texture2D(Columns * Px.W, rows * Px.H, TextureFormat.RGBA32, false);
            for (int i = 0; i < frames.Count; i++)
            {
                strip.SetPixels32(i % Columns * Px.W, (rows - 1 - i / Columns) * Px.H, Px.W, Px.H, frames[i].GetPixels32());
                Object.Destroy(frames[i]);
            }
            ViewCapture.Save(strip, Path.Combine(Dir, name + ".png"));
            Object.Destroy(strip);
        }

        /// <summary>A pure red Spawn.Glow must come out red: logs what the library's material and the sparks' one draw.</summary>
        static void ColourCheck()
        {
            foreach (var path in new[] { "Assets/Resources/ParticleGlow.mat", AssetDatabase.GetAssetPath(Art.Lib.glow) })
            {
                var root = new GameObject("colour check");
                var glow = Spawn.Glow(root.transform, Vector3.zero, 64, Color.red, 30000);
                glow.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(path);
                foreach (var view in Object.FindObjectsByType<Camera>()) if (view.targetTexture != null) view.Render();
                var go = new GameObject("colour camera"); var cam = go.AddComponent<Camera>();
                cam.orthographic = true; cam.orthographicSize = 32; cam.transform.position = new Vector3(0, 0, -10);
                cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; root.layer = glow.gameObject.layer = 30; cam.cullingMask = 1 << 30;
                var rt = RenderTexture.GetTemporary(64, 64, 24); cam.targetTexture = rt; cam.Render(); cam.Render();
                RenderTexture.active = rt; var tex = new Texture2D(64, 64); tex.ReadPixels(new Rect(0, 0, 64, 64), 0, 0);
                Debug.Log("FxShots: a red glow through " + path + " draws " + tex.GetPixel(32, 32));
                RenderTexture.active = null; cam.targetTexture = null; RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(go); Object.DestroyImmediate(root); Object.Destroy(tex);
            }
        }
    }
}
