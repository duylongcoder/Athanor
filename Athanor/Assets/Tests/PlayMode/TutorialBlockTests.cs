using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Athanor.Tests
{
    /// <summary>
    /// Every tutorial step that blocks: real mouse clicks all over its dark (inverse-mask) area must change nothing in the game
    /// and must not move the tutorial on. A read step's designed "click the dark to continue" is held off while probing.
    /// </summary>
    public class TutorialBlockTests
    {
        const int Grid = 20;                 // art pixels between clicks: finer than a card or a tile
        const float Speed = 8f;
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        static object Get(object o, string field) => o.GetType().GetField(field, Private | BindingFlags.Public).GetValue(o);
        static void Set(object o, string field, object v) => o.GetType().GetField(field, Private).SetValue(o, v);

        Mouse mouse;
        GameManager game;
        TutorialManager tutorial;
        BenchView bench;
        string step;
        int shownCount;

        IEnumerator Click(Vector2 world)
        {
            float scale = Mathf.Max(1, Mathf.Floor(Mathf.Min(Screen.width / (float)Px.W, Screen.height / (float)Px.H)));
            var screen = (world + new Vector2(Px.W, Px.H) / 2f) * scale + new Vector2(Screen.width - Px.W * scale, Screen.height - Px.H * scale) / 2f;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = screen }.WithButton(MouseButton.Left));
            yield return null;
            Assert.Less(Vector2.Distance(world, PointerInput.World), 1f, "the virtual mouse does not reach PointerInput");
            InputSystem.QueueStateEvent(mouse, new MouseState { position = screen });
            yield return null;
        }

        string Snapshot() => game.Run == null ? game.State.ToString() :
            $"state {game.State}; bench [{string.Join(",", game.Run.Bench.Tiles.Select(t => t ?? "-"))}]; hand [{string.Join(",", game.Run.Hand)}]; redraws {game.Run.RedrawsLeft}; selected {Get(Get(bench, "selected"), "from")}; paused {MainScene.Find<PauseMenu>().IsOpen}";

        /// <summary>What a leaked click did, for the grouped report.</summary>
        static string Kind(string before, string after, string top, bool moved)
        {
            if (moved) return "tutorial moved on";
            string Part(string s, string key) => s.Split(';').FirstOrDefault(x => x.Trim().StartsWith(key))?.Trim();
            var changed = new[] { "state", "bench", "hand", "redraws", "selected", "paused" }.Where(k => Part(before, k) != Part(after, k)).ToArray();
            return changed.Length == 0 ? "no game change, top=" + top : "changed " + string.Join("+", changed);
        }

        [UnityTest, Timeout(1800000)]
        public IEnumerator Tutorial_ClickEverywhereOutsideTheHoles_IsBlocked()
        {
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: false);
            var settings = InputSystem.settings;
            var background = settings.backgroundBehavior;
            var editorInput = settings.editorInputBehaviorInPlayMode;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            mouse = InputSystem.AddDevice<Mouse>();
            var failures = new List<string>();
            var report = new List<string>();
            Application.LogCallback onLog = (message, stack, type) =>
            {
                if (!message.StartsWith("[tut] ")) return;
                step = message.Substring(6); shownCount++; tutorial.AutoDrive = false;
            };
            try
            {
                yield return MainScene.Load();
                game = MainScene.Find<GameManager>();
                tutorial = MainScene.Find<TutorialManager>();
                bench = MainScene.Find<BenchView>();
                Application.logMessageReceived += onLog;
                Time.timeScale = Speed;
                while (game.State != FlowState.Title) yield return null;
                MainScene.Find<TitleView>().RequestBegin();
                var lockPad = (Clickable)Get(tutorial, "lockPad");
                int probed = 0, handled = 0;
                while (!tutorial.Finished)
                {
                    for (float wait = 0; shownCount == handled && !tutorial.Finished; wait += Time.unscaledDeltaTime)
                    {
                        Assert.Less(wait, 60f, "no new step after: " + step);
                        yield return null;
                    }
                    if (tutorial.Finished) break;
                    int seen = handled = shownCount;
                    string name = $"#{seen} \"{step}\"";
                    yield return null;
                    bool readStep = (bool)Get(tutorial, "advanceOnClick");
                    if (!lockPad.isActiveAndEnabled) report.Add(name + ": not a blocking step, skipped");
                    else
                    {
                        probed++;
                        Set(tutorial, "advanceOnClick", false);
                        int clicks = 0, leaks = 0;
                        var kinds = new SortedDictionary<string, int>();
                        for (int y = -Px.H / 2 + Grid / 2; y < Px.H / 2 && shownCount == seen; y += Grid)
                            for (int x = -Px.W / 2 + Grid / 2; x < Px.W / 2 && shownCount == seen; x += Grid)
                            {
                                var p = new Vector2(x, y);
                                if (!lockPad.Contains(p)) continue;               // a lit window: not part of the dark
                                var before = Snapshot();
                                var tiles = game.Run?.Bench.Tiles.ToArray();
                                Set(tutorial, "bump", 0f);
                                yield return Click(p);
                                clicks++;
                                var after = Snapshot();
                                var top = PointerInput.Hover;
                                bool moved = shownCount != seen;
                                if (before == after && !moved && top == lockPad) continue;
                                leaks++;
                                var kind = Kind(before, after, top == null ? "none" : top.name, moved);
                                kinds[kind] = kinds.TryGetValue(kind, out var k) ? k + 1 : 1;
                                if (kinds[kind] == 1) failures.Add($"{name} click {p}: {kind}\n  before {before}\n  after  {after}");
                                // a selection alone is kept, so a later dark click can try to place it
                                if (tiles == null || moved || tiles.SequenceEqual(game.Run.Bench.Tiles)) continue;
                                // put the bench back so the tutorial can go on
                                for (int i = 0; i < tiles.Length; i++) game.Run.Unplace(i);
                                for (int i = 0; i < tiles.Length; i++)
                                    if (tiles[i] != null) game.Run.Place(game.Run.Hand.ToList().IndexOf(tiles[i]), i);
                                Set(bench, "selected", System.Activator.CreateInstance(bench.GetType().GetField("selected", Private).FieldType));
                                bench.Refresh();
                            }
                        report.Add($"{name}: {clicks} dark clicks, {leaks} leaked {string.Join("; ", kinds.Select(k => k.Key + " x" + k.Value))}");
                        Set(bench, "selected", System.Activator.CreateInstance(bench.GetType().GetField("selected", Private).FieldType));
                        if (shownCount == seen) Set(tutorial, "advanceOnClick", readStep);
                    }
                    if (shownCount != seen) continue;
                    // move on as the player would: read steps take a click on the dark, the others the scripted move
                    tutorial.AutoDrive = true;
                    if (readStep)
                    {
                        yield return new WaitForSecondsRealtime(0.3f);        // the click guard
                        var dark = new Vector2(-Px.W / 2 + 2, Px.H / 2 - 2);
                        yield return Click(lockPad.isActiveAndEnabled ? dark : Vector2.zero);
                    }
                    for (float wait = 0; shownCount == seen && !tutorial.Finished && ((Transform)Get(tutorial, "root")).gameObject.activeSelf; wait += Time.unscaledDeltaTime)
                    {
                        // the catalyst offer wants a real pick: click the middle of its lit window
                        if (wait > 5f && lockPad.holes.Count > 0) { yield return Click(lockPad.holes[0].center); wait = 0; }
                        Assert.Less(wait, 60f, "stuck on " + name);
                        yield return null;
                    }
                }
                Debug.Log("[block] " + probed + " blocking steps probed\n" + string.Join("\n", report) + "\n[block] leaks:\n" + string.Join("\n", failures));
            }
            finally
            {
                Application.logMessageReceived -= onLog;
                Time.timeScale = 1f;
                InputSystem.RemoveDevice(mouse);
                settings.backgroundBehavior = background;
                settings.editorInputBehaviorInPlayMode = editorInput;
                prefs.Dispose();
            }
            // known game defect (RunOverView.OnDestroy, see AutoplayTraceTests): the unload alone ignores failing log messages
            LogAssert.ignoreFailingMessages = true;
            try { yield return MainScene.Unload(); yield return null; }
            finally { LogAssert.ignoreFailingMessages = false; }
            Assert.IsEmpty(failures, string.Join("\n", failures));
        }
    }
}
