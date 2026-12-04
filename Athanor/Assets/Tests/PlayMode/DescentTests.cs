using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Athanor.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace Athanor.Tests
{
    /// <summary>
    /// One real descent of Main.unity (the scripted player clears depth 1): the window goes to night before the new picture,
    /// the run reaches the catalyst choice (no soft-lock) and every moved object is back at rest. With ATHANOR_SHOTS=dir set
    /// it also writes four frames of the descent there.
    /// </summary>
    public class DescentTests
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

        /// <summary>The UI camera's frame (it draws the world picture too) at 1280x720, as a PNG: the batch runner has no end-of-frame to read the screen.</summary>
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

        /// <summary>
        /// What the UI camera and the world picture quad were at when the camera RENDERED (beginCameraRendering runs after LateUpdate, so
        /// ScreenFx has had its say), the cutscene root too. The batch runner has no screen, so the UI camera itself is never rendered there; the
        /// world camera (a render texture) is, in the same render pass after LateUpdate, so its callback samples the state the UI camera is drawn with. A sample taken in a coroutine sees the state between Update and LateUpdate,
        /// which is never drawn. Not written during <see cref="Shot"/>, which renders by hand.
        /// </summary>
        sealed class RenderSampler : IDisposable
        {
            public readonly List<Vector3[]> Samples = new List<Vector3[]>();
            /// <summary>What the probe said at each sample (the bench and the HUD as they stood at that render).</summary>
            public readonly List<string> Probed = new List<string>();
            public bool On, Paused; public int Seen;
            readonly Camera cam, world; readonly Transform quad, root; readonly Func<string> probe;
            public RenderSampler(Camera c, Camera w, Transform q, Transform r, Func<string> p) { cam = c; world = w; quad = q; root = r; probe = p; RenderPipelineManager.beginCameraRendering += Begin; }
            void Begin(ScriptableRenderContext ctx, Camera c)
            {
                Seen++;
                if (!On || Paused || c != world) return;
                Samples.Add(new[] { cam.transform.position, quad.position, root.position }); Probed.Add(probe());
            }
            public void Dispose() => RenderPipelineManager.beginCameraRendering -= Begin;
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator Descent_NightBeforeNewPicture_AndEverythingBackAtRest()
        {
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: true);
            var trace = new TraceRecorder();
            var pictures = new List<string>();
            string shots = Environment.GetEnvironmentVariable("ATHANOR_SHOTS");
            RenderSampler sampler = null;
            try
            {
                yield return MainScene.Load();
                var game = MainScene.Find<GameManager>();
                var story = Field<SimpleCutscene>(game, "story");
                var window = Field<WindowView>(game, "window");
                var pane = Field<SpriteRenderer>(window, "pane");
                var rig = MainScene.Find<DepthRig>();
                var root = Field<Transform>(story, "root");
                var rest = new[] { rig.uiCamera.transform.position, rig.worldDisplay.transform.position, root.position };
                var bench = Field<BenchView>(game, "bench");
                var hudDepth = Field<Label>(bench.Hud, "depth");
                // the bench as the player sees it at a render: shown, every tile on, and the depth the HUD names
                string State() { int on = 0; for (int i = 0; i < 9; i++) if (bench.Tile(i).gameObject.activeSelf) on++; return (bench.gameObject.activeInHierarchy ? "bench" : "nobench") + "|" + on + "|" + hudDepth.Text; }
                sampler = new RenderSampler(rig.uiCamera, rig.worldCamera, rig.worldDisplay.transform, root, State);
                string night = pane.sprite != null ? pane.sprite.name : "";
                RunManager.Instance.SeedOverride = 11;
                game.Auto = true;
                Time.timeScale = 8f;
                float elapsed = 0f, cap = 300f;
                while (!trace.Has("[descent]") && elapsed < cap) { yield return null; elapsed += Time.unscaledDeltaTime; }
                Assert.IsTrue(trace.Has("[descent]"), "no descent reached");
                Time.timeScale = 1f;
                game.Auto = false;       // the scripted player clicks through the holds; this test wants the full length
                var t = story.Timeline(true);
                sampler.On = true;
                string nextDepth = Loc.T("ui.hud.depth", ("n", RunManager.Instance.Run.Depth + 1));
                float played = 0f;       // the scene clock at timeScale 1, summed from deltaTime
                var wanted = new[] { ("1-banner", 0.6f), ("2-leave-night", t.LeaveStart + 0.72f), ("3-name-new-picture", t.PictureAt + 1.0f), ("4-arriving", t.ArriveStart + 0.25f), ("5-arrived", t.Total - 0.05f) };
                int next = 0;
                while (!trace.Has("[choice]") && elapsed < cap)
                {
                    yield return null;
                    elapsed += Time.unscaledDeltaTime; played += Time.deltaTime;
                    string name = pane.sprite != null ? pane.sprite.name : "";
                    if (pictures.Count == 0 || pictures[pictures.Count - 1] != name) pictures.Add(name);
                    if (shots != null && next < wanted.Length && played >= wanted[next].Item2)
                    {
                        Field<FxRefs>(story, "fx").Screen.Tick(0f);     // LateUpdate's step (the test framework forbids WaitForEndOfFrame): the camera as drawn
                        sampler.Paused = true;
                        Directory.CreateDirectory(shots);
                        File.WriteAllBytes(Path.Combine(shots, wanted[next].Item1 + ".png"), Shot(rig.uiCamera));
                        sampler.Paused = false;
                        next++;
                    }
                }
                Assert.IsTrue(trace.Has("[choice]"), "the descent never reached the catalyst choice (soft-lock)");
                sampler.On = false;
                if (shots != null && next < wanted.Length)       // a shortened descent: the last frame still gets its shot
                {
                    Field<FxRefs>(story, "fx").Screen.Tick(0f); Directory.CreateDirectory(shots);
                    File.WriteAllBytes(Path.Combine(shots, wanted[wanted.Length - 1].Item1 + ".png"), Shot(rig.uiCamera));
                }
                var scroll = Field<float>(Field<object>(story, "descentLeave"), "scroll");
                Assert.Greater(sampler.Samples.Count, 10, "the UI camera rendered too few frames: " + sampler.Samples.Count + " (" + sampler.Seen + " camera renders seen, pipeline " + (GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.name : "none") + ")");
                float deepest = 0f;
                foreach (var s in sampler.Samples)
                {
                    float cam = rest[0].y - s[0].y, quad = rest[1].y - s[1].y, rt = rest[2].y - s[2].y;
                    deepest = Mathf.Max(deepest, cam);
                    Assert.AreEqual(cam, quad, 0.01f, "at render the world picture is not in step with the UI camera");
                    Assert.AreEqual(cam, rt, 0.01f, "at render the cutscene root is not in step with the UI camera");
                    Assert.AreEqual(rest[0].x, s[0].x, 0.01f);
                }
                Assert.AreEqual(scroll, deepest, scroll * 0.2f, "at render the UI camera must reach the leave's scroll");
                var last = sampler.Samples[sampler.Samples.Count - 1];
                Assert.AreEqual(rest[0], last[0]); Assert.AreEqual(rest[1], last[1]); Assert.AreEqual(rest[2], last[2]);
                Assert.AreEqual(3, pictures.Count, "the window pictures in order: " + string.Join(" > ", pictures));
                Assert.AreEqual(night, pictures[1], "the middle picture must be the night sky: " + string.Join(" > ", pictures));
                Assert.AreNotEqual(night, pictures[2]);
                Assert.AreEqual(rest[0], rig.uiCamera.transform.position);
                Assert.AreEqual(rest[1], rig.worldDisplay.transform.position);
                Assert.AreEqual(rest[2], root.position);
                for (int i = 0; i < 9; i++) Assert.IsTrue(bench.Tile(i).gameObject.activeSelf, "tile " + i);
                // one slide for everything: the last render shows the bench, all nine tiles and the next depth's HUD, the camera at rest
                Assert.AreEqual("bench|9|" + nextDepth, sampler.Probed[sampler.Probed.Count - 1], "the bench is not back, with the next depth, at the last render");
                // the arrival: the offset falls from the leave's scroll to 0 and never rises again
                var offsets = new List<float>();
                for (int i = 0; i < sampler.Samples.Count; i++) { offsets.Add(rest[0].y - sampler.Samples[i][0].y); }
                int arriveAt = -1;       // the last run of non-zero offsets is the arrival (the leave is the first)
                for (int i = offsets.Count - 1; i > 0; i--) if (offsets[i] > 0.01f && offsets[i - 1] <= 0.01f) { arriveAt = i; break; }
                Assert.GreaterOrEqual(arriveAt, 0, "no arrival slide rendered");
                Assert.Greater(offsets[arriveAt], scroll * 0.5f, "the arrival must start near the leave's scroll");
                for (int i = arriveAt + 1; i < offsets.Count; i++) Assert.LessOrEqual(offsets[i], offsets[i - 1] + 0.01f, "the arrival slide went backwards at render " + i);
                Assert.Greater(offsets.Count - arriveAt, 3, "the arrival slide was not rendered in steps");
                Assert.AreEqual(0f, offsets[offsets.Count - 1], 0.01f);
                for (int i = arriveAt; i < offsets.Count; i++) Assert.AreEqual("bench|9|" + nextDepth, sampler.Probed[i], "while it slides in, the bench is whole and names the next depth (render " + i + ")");
            }
            finally { Time.timeScale = 1f; sampler?.Dispose(); trace.Dispose(); prefs.Dispose(); }
            LogAssert.ignoreFailingMessages = true;
            yield return MainScene.Unload();
            yield return null;
            LogAssert.ignoreFailingMessages = false;
        }
    }
}
