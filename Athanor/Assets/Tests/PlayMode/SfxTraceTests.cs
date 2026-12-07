using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Athanor.Tests
{
    /// <summary>Main.unity played by the scripted player on a fixed seed: which cues the call sites request, and in what order.</summary>
    public class SfxTraceTests
    {
        const float Speed = 8f, LimitSeconds = 900f;

        sealed class Result { public bool Ended; public int Descents; public List<(string cue, float pitch)> Cues = new List<(string, float)>(); public List<int> Pulses = new List<int>(); }

        static IEnumerator Play(int seed, Result result)
        {
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: true);
            var trace = new TraceRecorder();
            var player = Sfx.Sink;                 // the SfxPlayer's subscription: put back afterwards
            Sfx.Sink = (cue, gain, pitch) => result.Cues.Add((cue, pitch));
            var (forced, pulseSink) = (Haptics.ForceSupported, Haptics.Sink);
            Haptics.ForceSupported = true; Haptics.Sink = ms => result.Pulses.Add(ms);
            try
            {
                yield return MainScene.Load();
                var game = MainScene.Find<GameManager>();
                RunManager.Instance.SeedOverride = seed;
                game.Auto = true;
                Time.timeScale = Speed;
                float elapsed = 0f;
                while (!trace.Has("[runover]") && elapsed < LimitSeconds) { yield return null; elapsed += Time.unscaledDeltaTime; }
                result.Ended = trace.Has("[runover]");
                result.Descents = trace.Lines.Count(l => l.StartsWith("[descent]"));
            }
            finally { Time.timeScale = 1f; Sfx.Sink = player; Haptics.ForceSupported = forced; Haptics.Sink = pulseSink; trace.Dispose(); prefs.Dispose(); }
            LogAssert.ignoreFailingMessages = true;
            yield return MainScene.Unload();
            yield return null;
            LogAssert.ignoreFailingMessages = false;
        }

        /// <summary>The react.pop pitches of each Ignite, split at bench.ignite.</summary>
        static List<List<float>> PopsPerIgnite(Result r)
        {
            var all = new List<List<float>>();
            foreach (var (cue, pitch) in r.Cues)
            {
                if (cue == Cue.BenchIgnite) all.Add(new List<float>());
                else if (cue == Cue.ReactPop && all.Count > 0) all[all.Count - 1].Add(pitch);
            }
            return all;
        }

        static int Count(Result r, string cue) => r.Cues.Count(c => c.cue == cue);

        [UnityTest, Timeout(1200000)]
        public IEnumerator Chain_OfReactions_EscalatesPitch()
        {
            var r = new Result();
            yield return Play(11, r);      // seed 11: the autoplayer's Ignites chain up to 4 reactions
            Assert.IsTrue(r.Ended, "the run did not reach its summary in time");
            var runs = PopsPerIgnite(r);
            Assert.IsTrue(runs.Any(p => p.Count >= 3), "no Ignite with 3 reactions on this seed");
            foreach (var pops in runs)
                for (int i = 0; i < pops.Count; i++) Assert.AreEqual(Sfx.ChainPitch(i), pops[i], 1e-5f, "link " + i);
        }

        [UnityTest, Timeout(1200000)]
        public IEnumerator Fizzle_PlaysFizzle_AndItsHintAfterIt()
        {
            var r = new Result();
            yield return Play(11, r);
            Assert.IsTrue(r.Ended);
            Assert.Greater(Count(r, Cue.ReactFizzle), 0);
            for (int i = 0; i < r.Cues.Count; i++)
                if (r.Cues[i].cue == Cue.ReactHint) Assert.AreEqual(Cue.ReactFizzle, r.Cues[i - 1].cue, "a hint plays right after its fizzle");
        }

        [UnityTest, Timeout(1200000)]
        public IEnumerator RunEnd_OnLoss_PlaysLoseOnce()
        {
            var r = new Result();
            yield return Play(24, r);     // seed 24: the autoplayer loses
            Assert.IsTrue(r.Ended);
            Assert.AreEqual(1, Count(r, Cue.RunLose));
            Assert.AreEqual(0, Count(r, Cue.RunWin));
        }

        [UnityTest, Timeout(1200000)]
        public IEnumerator Discover_StingerOncePerDiscovery() => DiscoverStingers(skip: false);

        [UnityTest, Timeout(1200000)]
        public IEnumerator Discover_Skipped_StillOneStinger() => DiscoverStingers(skip: true);

        [UnityTest, Timeout(1200000)]
        public IEnumerator Descend_EachDescent_PlaysOneCue()
        {
            var r = new Result();
            yield return Play(11, r);
            Assert.IsTrue(r.Ended);
            Assert.Greater(r.Descents, 0, "no descent on this seed");
            Assert.AreEqual(r.Descents, Count(r, Cue.RunDescend));
        }

        [UnityTest, Timeout(1200000)]
        public IEnumerator DepthCleared_PulsesOncePerDescent_AndNotAtRunStart()
        {
            var r = new Result();
            yield return Play(11, r);
            Assert.IsTrue(r.Ended);
            Assert.Greater(r.Descents, 0, "no descent on this seed");
            Assert.AreEqual(r.Descents, r.Pulses.Count(ms => ms == Haptics.DepthCleared), "one pulse per descent, none at the run's start");
        }

        /// <summary>One discovery cutscene; skipped every frame (as autoplay and the tutorial do) or played out. Either way exactly one stinger.</summary>
        static IEnumerator DiscoverStingers(bool skip)
        {
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: true);
            var cues = new List<string>();
            var player = Sfx.Sink;
            Sfx.Sink = (cue, gain, pitch) => cues.Add(cue);
            try
            {
                yield return MainScene.Load();
                var db = ContentManager.Instance.Db;
                var recipe = db.Recipes[0];
                var e = new ReactionEvent { Hub = 0, Tiles = new[] { 0, 1 }, Items = recipe.items, Result = recipe.result, Recipe = recipe, Discovery = true, Chain = 1, Potency = 10 };
                var reaction = MainScene.Find<ReactionCutscene>();
                reaction.Setup(e, db, 1);
                Time.timeScale = 8f;
                if (!skip) yield return reaction.Play();      // the burst, and with it the implosion sheet, happens
                else
                {
                    bool done = false;
                    reaction.StartCoroutine(Wrap(reaction.Play(), () => done = true));
                    while (!done) { reaction.RequestSkip(); yield return null; }
                }
                Assert.AreEqual(1, cues.Count(c => c == Cue.DiscoverStinger));
            }
            finally { Time.timeScale = 1f; Sfx.Sink = player; prefs.Dispose(); }
            LogAssert.ignoreFailingMessages = true;
            yield return MainScene.Unload();
            yield return null;
            LogAssert.ignoreFailingMessages = false;
        }

        static IEnumerator Wrap(IEnumerator inner, System.Action done) { yield return inner; done(); }
    }
}
