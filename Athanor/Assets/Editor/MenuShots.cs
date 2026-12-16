using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Athanor.Game;
using Athanor.Gameplay;
using DG.Tweening;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Draws the title, the settings and the pause over the real workshop (Main.unity, opened and never saved), in both languages, to results/shots/.
    /// Batch: -executeMethod Athanor.EditorTools.MenuShots.Run
    /// </summary>
    public static class MenuShots
    {
        static string Dir => Path.Combine(Directory.GetParent(Directory.GetParent(Application.dataPath).FullName).FullName, "results", "shots");
        static GameManager game; static ContentDb db; static TitleView title; static PauseMenu pause; static BenchView bench; static DepthRig rig;

        static readonly MethodInfo Relabel = typeof(Label).GetMethod("Relabel", BindingFlags.Instance | BindingFlags.NonPublic);

        static T Part<T>(object owner, string field) => (T)owner.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(owner);

        [MenuItem("Athanor/UI Kit/Write Title, Settings, Pause Shots")]
        public static void Run()
        {
            EditorGlobals.Inject();
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);
            game = scene.GetRootGameObjects().Select(g => g.GetComponentInChildren<GameManager>(true)).First(g => g != null);
            title = Part<TitleView>(game, "title"); pause = Part<PauseMenu>(game, "pause"); bench = Part<BenchView>(game, "bench");
            rig = Object.FindAnyObjectByType<DepthRig>(FindObjectsInactive.Include);
            db = new ContentDb(ContentAssets.Data());
            var fx = new FxRefs(Part<ScreenFx>(game, "screenFx"), Part<Sparks>(game, "sparks"));
            fx.Screen.SetBlack(0);
            Part<WindowView>(game, "window").Bind();
            bench.Bind(db, fx); title.Bind(new Settings(), fx); pause.Bind(new Settings());
            pause.RunCode = () => SeedCode.Encode(db, 20261213, Unlocks.Fresh(db));
            var settings = Part<SettingsView>(title, "settingsView");
            try
            {
                foreach (var lang in new[] { Loc.English, Loc.Vietnamese })
                {
                    Loc.Set(lang);
                    bench.gameObject.SetActive(false);
                    Title(0); Shoot("title-new");
                    title.AskSkip(_ => { }); Shoot("title-skip-question");
                    Title(12); Shoot("title-deep");
                    settings.Standalone = true; Title(25); Shoot("title-standalone");
                    settings.Open(true); Shoot("settings-title-standalone");
                    settings.Standalone = false; Title(25); settings.Open(true); Shoot("settings-title");
                    Part<KitLink>(settings, "eraseLink").GetComponent<Clickable>().onClick(); Shoot("settings-erase-question");
                    title.Close();
                    bench.gameObject.SetActive(true);
                    Pause(0); Shoot("pause-0");
                    Pause(3); Shoot("pause-3");
                    Pause(6); Shoot("pause-6");
                    Part<UiButton>(pause, "leave").GetComponent<Clickable>().onClick(); Shoot("pause-leave-question");
                    Part<UiButton>(pause, "stay").GetComponent<Clickable>().onClick();
                    Part<UiButton>(pause, "settingsButton").GetComponent<Clickable>().onClick(); Shoot("settings-pause");
                    pause.Close();
                }
            }
            finally { Time.timeScale = 1; Loc.Set(Loc.English); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); }
        }

        static void Title(int deepest)
        {
            typeof(GameManager).GetMethod("Mood", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(game, new object[] { Mathf.Max(1, deepest), deepest > 0 });
            title.Open(deepest * 4, JournalPages.RecipeTotal(db), deepest, db.Goals.Count, 1 + deepest / 2, deepest, () => Loc.DepthName(db, deepest));
            title.ShowWeekly(deepest > 0);
            Part<Label>(title, "logo").Alpha = Part<Label>(title, "logoShadow").Alpha = Part<Label>(title, "sub").Alpha = 1;
            foreach (var l in new[] { "logo", "logoShadow" }) Part<Label>(title, l).transform.localPosition = Part<Vector3>(title, l == "logo" ? "logoRest" : "shadowRest");
            var glow = Part<SpriteRenderer>(title, "logoGlow"); glow.color = glow.color.Alpha(0.28f);
        }

        static void Pause(int held)
        {
            if (pause.IsOpen) pause.Close();
            var run = new RunState(db, new Journal(), 5);
            // the longest texts first: they are what can leave their frame
            foreach (var c in db.Catalysts.OrderByDescending(c => Loc.C("catalyst." + c.id + ".text", c.text).Length).Take(held)) Part<List<CatalystData>>(run, "catalysts").Add(c);
            var cards = Part<List<CardView>>(bench, "cards");
            foreach (var c in cards) Object.DestroyImmediate(c.gameObject);       // Refresh's own Destroy does nothing outside play mode
            cards.Clear();
            bench.Bind(run, new Journal()); bench.Refresh();
            pause.Run = () => run;
            pause.Open();
        }

        /// <summary>What the player sees: the world camera's picture of the workshop with everything the UI camera draws on top.</summary>
        static void Shoot(string name)
        {
            DOTween.CompleteAll();
            var roots = rig.gameObject.scene.GetRootGameObjects();
            foreach (var r in roots)
            {
                foreach (var l in r.GetComponentsInChildren<Label>()) Relabel.Invoke(l, null);      // a label follows the language only in play mode
                foreach (var b in r.GetComponentsInChildren<UiButton>()) b.Tick(0);
                foreach (var p in r.GetComponentsInChildren<KitPart>()) p.Layout();
                foreach (var f in r.GetComponentsInChildren<KitFit>()) f.Fit();
                foreach (var t in r.GetComponentsInChildren<TMPro.TMP_Text>()) t.ForceMeshUpdate();
            }
            rig.Apply();
            var rt = RenderTexture.GetTemporary(Px.W * 2, Px.H * 2, 24, RenderTextureFormat.ARGB32);
            var before = RenderTexture.active; var target = rig.uiCamera.targetTexture;
            rig.uiCamera.targetTexture = rt;
            for (int i = 0; i < 2; i++) { rig.worldCamera.Render(); rig.uiCamera.Render(); }       // the first draw uploads textures and shaders
            rig.uiCamera.targetTexture = target;
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
            RenderTexture.active = before; RenderTexture.ReleaseTemporary(rt);
            ViewCapture.Save(tex, Path.Combine(Dir, name + "." + Loc.Code + ".png"));
            Object.DestroyImmediate(tex);
        }
    }
}
