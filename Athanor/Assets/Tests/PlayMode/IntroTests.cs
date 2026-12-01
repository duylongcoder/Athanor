using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Athanor.Tests
{
    /// <summary>
    /// "Watch intro" of Main.unity played from the title to its end: the seven panels come and go, the click on "click to begin"
    /// ends it, and the flow is back on the title (no soft-lock). With ATHANOR_SHOTS=dir set it also writes frames of the panels there
    /// (the UI camera rendered to a texture at 1280x720, so they are live frames of the running scene, not posed).
    /// </summary>
    public class IntroTests
    {
        // Runs after every test, passed or failed: a failed assert must not leave Main.unity loaded for the next test.
        // The unload alone runs with failing log messages ignored (RunOverView.OnDestroy, see AutoplayTraceTests).
        [UnityTearDown]
        public IEnumerator UnloadMain()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return MainScene.Unload();
            yield return null;
            LogAssert.ignoreFailingMessages = false;
        }

        static T Field<T>(object o, string n) => (T)o.GetType().GetField(n, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(o);

        static byte[] Shot(Camera cam)
        {
            var rt = RenderTexture.GetTemporary(1280, 720, 24);
            var was = cam.targetTexture; var active = RenderTexture.active;
            cam.targetTexture = rt; cam.Render(); cam.targetTexture = was;
            RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
            RenderTexture.active = active; RenderTexture.ReleaseTemporary(rt);
            var png = tex.EncodeToPNG(); UnityEngine.Object.Destroy(tex);
            return png;
        }

        [UnityTest, Timeout(900000)] public IEnumerator WatchIntro_English_PlaysToTheEnd_AndBackToTheTitle() { yield return AssertIntroPlaysToTheTitle(Loc.English, 1f); }
        [UnityTest, Timeout(900000)] public IEnumerator WatchIntro_Vietnamese_PlaysToTheEnd_AndBackToTheTitle() { yield return AssertIntroPlaysToTheTitle(Loc.Vietnamese, 3f); }

        IEnumerator AssertIntroPlaysToTheTitle(string lang, float speed)
        {
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: true);
            string shots = Environment.GetEnvironmentVariable("ATHANOR_SHOTS");
            bool vi = lang == Loc.Vietnamese;
            if (shots != null && !vi) speed = 1f;
            try
            {
                yield return MainScene.Load();
                var game = MainScene.Find<GameManager>();
                var story = Field<SimpleCutscene>(game, "story");
                var title = Field<TitleView>(game, "title");
                var rig = MainScene.Find<DepthRig>();
                var frames = Field<SpriteRenderer[]>(story, "frames");
                var band = Field<Label[]>(story, "bandLines");
                var prompt = Field<Label>(story, "prompt");
                float elapsed = 0;
                while (game.State != FlowState.Title && elapsed < 60) { yield return null; elapsed += Time.unscaledDeltaTime; }
                Assert.AreEqual(FlowState.Title, game.State, "the title never came up");
                Loc.Set(lang);
                typeof(TitleView).GetMethod("PressIntro", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(title, null);
                Time.timeScale = speed;
                elapsed = 0;
                var seen = new System.Collections.Generic.HashSet<int>();
                var shot = new System.Collections.Generic.HashSet<string>();
                bool clicked = false;
                float restWorldY = Px.At(320, 0).y - 120;
                while (!(seen.Count > 0 && game.State != FlowState.Intro) && elapsed < 240)
                {
                    yield return null;
                    elapsed += Time.unscaledDeltaTime;
                    if (game.State != FlowState.Intro) continue;
                    foreach (var f in frames)
                    {
                        if (!f.enabled || f.sprite == null) continue;
                        int p = Array.FindIndex(IntroPanels.All, x => x.Frame == f.sprite.name);
                        Assert.GreaterOrEqual(p, 0, "unknown frame " + f.sprite.name);
                        seen.Add(p);
                        float y = f.transform.position.y;
                        Assert.AreEqual(0, f.transform.position.x, "frame x");
                        Assert.AreEqual(y, Mathf.Round(y), "frame y is a whole pixel");
                        string name = "panel" + (p + 1) + (vi ? ".vi" : "");
                        var keys = IntroPanels.All[p].Keys;
                        bool typed = keys.Select((k, i) => band[i].Text == Loc.T(k) && band[i].main.maxVisibleCharacters >= 99999).All(b => b);
                        if (shots != null && !shot.Contains(name + "-slide") && !vi && (p == 0 || p == 2 || p == 5) && y < restWorldY - 60 && y > restWorldY - 200)
                        { Save(shots, name + "-slide", rig); shot.Add(name + "-slide"); }
                        if (shots != null && !shot.Contains(name) && typed && Mathf.Approximately(y, restWorldY) && (!vi || p == 2 || p == 6))
                        { Save(shots, name, rig); shot.Add(name); }
                    }
                    if (!clicked && prompt.Text.Length > 0) { clicked = true; story.RequestSkip(); }      // "click to begin"
                }
                Assert.AreEqual(Enumerable.Range(0, 7).ToList(), seen.OrderBy(x => x).ToList(), "every panel was shown");
                Assert.IsTrue(clicked, "the prompt never appeared");
                Assert.AreEqual(FlowState.Title, game.State, "the intro never ended (soft-lock)");
            }
            finally { Time.timeScale = 1f; Loc.Set(Loc.English); prefs.Dispose(); }
            LogAssert.ignoreFailingMessages = true;
            yield return MainScene.Unload();
            yield return null;
            LogAssert.ignoreFailingMessages = false;
        }

        static void Save(string dir, string name, DepthRig rig)
        {
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(Path.Combine(dir, name + ".png"), Shot(rig.uiCamera));
        }
    }
}
