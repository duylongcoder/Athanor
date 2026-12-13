using System;
using System.Collections;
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
    /// Every catalyst slot held (hard rule H9): the offer after a cleared depth and an event's catalyst gift must not stop the run.
    /// Main.unity plays a seed whose run meets the case. The seed is found by playing GameManager's scripted flow (F9) on a bare
    /// RunState, so a content change moves the seed, not the test; the scan starts at the seed found last.
    /// </summary>
    public class FullSlotsTests
    {
        const float Speed = 8f, LimitSeconds = 300f;
        const int SeedsToTry = 600;

        [UnityTearDown]
        public IEnumerator UnloadMain()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return MainScene.Unload();
            yield return null;
            LogAssert.ignoreFailingMessages = false;
        }

        /// <summary>
        /// Every error and exception logged while it is alive, but a missing catalyst icon: check_repo ICONS holds the icons, and a
        /// card drawn without one must not hide whether the flow went on. Any other error fails the test.
        /// </summary>
        sealed class ErrorLog : IDisposable
        {
            public readonly System.Collections.Generic.List<string> Errors = new System.Collections.Generic.List<string>();
            public ErrorLog() { LogAssert.ignoreFailingMessages = true; Application.logMessageReceived += OnLog; }
            void OnLog(string text, string stack, LogType type)
            {
                if (type == LogType.Log || type == LogType.Warning) return;
                if (type == LogType.Error && text.StartsWith("ArtLibrary has no sprite named cat_", StringComparison.Ordinal)) return;
                Errors.Add(type + ": " + text);
            }
            public void Dispose() { Application.logMessageReceived -= OnLog; LogAssert.ignoreFailingMessages = false; }
        }

        static IEnumerator WaitFor(Func<bool> done)
        {
            float elapsed = 0f;      // deterministic cap: accumulated unscaled frame time, not the wall clock
            while (!done() && elapsed < LimitSeconds) { yield return null; elapsed += Time.unscaledDeltaTime; }
        }

        /// <summary>The option of the open event that gives a catalyst; -1 when none is open.</summary>
        static int GiftOption(RunState run) => run.Phase != RunPhase.EventOffer ? -1 : run.EventOptions.ToList()
            .FindIndex(o => o.outcomes.Any(x => (x.gain ?? new EffectData[0]).Any(g => g.op == Ops.CatalystGift)));

        /// <summary>
        /// GameManager's scripted play (F9) on a bare run: the catalyst offer takes the first card, or nothing with every slot held;
        /// the bot decides the rest. Returns the first depth cleared with every slot held when the run goes on to the bench of the
        /// depth after the next one, or 0 when it ends first.
        /// </summary>
        static int FullDescentDepth(ContentDb db, Unlocks unlocks, int seed)
        {
            var run = new RunState(db, new Journal(), seed, 1, RunOptions.Full(unlocks));
            var bot = new AutoPlayer(db);
            bool ready = false;
            int at = 0;
            for (int step = 0; step < 20000; step++)
            {
                if (at > 0 && run.Depth > at + 1 && run.Phase == RunPhase.Playing) return at;
                if (run.Phase == RunPhase.Won || run.Phase == RunPhase.Lost) return 0;
                if (run.Phase == RunPhase.DepthCleared)
                {
                    if (run.CatalystSlotsFull && at == 0) at = run.Depth;
                    run.ChooseCatalyst(run.CatalystSlotsFull || run.CatalystOffer.Count == 0 ? null : run.CatalystOffer[0].id);
                }
                else if (run.Phase == RunPhase.Playing)
                {
                    if (ready && run.CanIgnite) { ready = false; run.Ignite(); }
                    else ready = bot.Decide(run) == AutoMove.ReadyToIgnite;
                }
                else bot.Decide(run);
            }
            return 0;
        }

        static T Field<T>(object o, string name) => (T)o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(o);

        static bool PassedWithEverySlotHeld(RunState run, RunActionKind before) =>
            Enumerable.Range(1, run.Log.Count - 1).Any(i => run.Log[i].kind == RunActionKind.ChooseCatalyst && run.Log[i].id == null && run.Log[i - 1].kind == before);

        [UnityTest, Timeout(900000)]
        public IEnumerator Autoplay_OfferAfterADepthWithEverySlotHeld_PassesItAndGoesOn()
        {
            // Arrange
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: true);
            var log = new ErrorLog();
            int seed = 0, depth = 0;
            RunState run = null;
            try
            {
                yield return MainScene.Load();
                var game = MainScene.Find<GameManager>();
                yield return WaitFor(() => game.State == FlowState.Title);
                var unlocks = ProgressManager.Instance.RefreshUnlocks();
                for (int s = 1; s <= SeedsToTry && depth == 0; s++) { seed = s; depth = FullDescentDepth(game.Db, unlocks, s); }
                Assert.That(depth, Is.GreaterThan(0), "no seed in " + SeedsToTry + " clears a depth with every slot held");
                Debug.Log("[fullslots] seed " + seed + " full at depth " + depth);
                RunManager.Instance.SeedOverride = seed;
                Time.timeScale = Speed;
                // Act: the scripted player begins from the title and plays past the depth cleared with every slot held
                game.Auto = true;
                yield return WaitFor(() => game.Run != null && game.Run.Depth > depth + 1 && game.State == FlowState.Bench && game.Bench.InputEnabled);
                game.Auto = false;
                run = game.Run;
            }
            finally { Time.timeScale = 1f; prefs.Dispose(); log.Dispose(); }
            // Assert
            Assert.IsEmpty(log.Errors, "seed " + seed);
            Assert.IsNotNull(run, "the run never started");
            Assert.That(run.Depth, Is.GreaterThan(depth + 1), "seed " + seed + ": the run stopped at depth " + run.Depth + " in " + run.Phase);
            Assert.IsTrue(PassedWithEverySlotHeld(run, RunActionKind.Ignite), "seed " + seed + ": no offer was passed with every slot held");
        }

        // ---- the player's side: every choice is a click, each depth is cleared with the dev cheat ----------------------------

        const int PlayerDepths = 30, MovesToLayOut = 50;

        /// <summary>The option the test's player takes: the catalyst gift with every slot held, else the first.</summary>
        static int PlayerOption(RunState run) => run.CatalystSlotsFull && GiftOption(run) >= 0 ? GiftOption(run) : 0;

        /// <summary>The test's player at the bench: the dev cheat clears the depth, the bot lays the bench out. False: it cannot Ignite.</summary>
        static bool LayOut(RunState run, AutoPlayer bot)
        {
            if (run.Potency < run.Target) run.Cheat(DevCheat.ClearDepth);
            for (int k = 0; k < MovesToLayOut; k++) if (bot.Decide(run) == AutoMove.ReadyToIgnite) return true;
            return false;
        }

        /// <summary>
        /// The test's player on a bare run: the first card of every offer (nothing with every slot held), PlayerOption at events.
        /// Returns the depth of the first catalyst gift that waits as a swap (every slot held), or 0 when there is none to PlayerDepths.
        /// </summary>
        static int PlayerGiftDepth(ContentDb db, Unlocks unlocks, int seed)
        {
            var run = new RunState(db, new Journal(), seed, 1, RunOptions.Full(unlocks));
            var bot = new AutoPlayer(db);
            while (run.Depth <= PlayerDepths)
                switch (run.Phase)
                {
                    case RunPhase.DepthCleared: run.ChooseCatalyst(run.CatalystSlotsFull || run.CatalystOffer.Count == 0 ? null : run.CatalystOffer[0].id); break;
                    case RunPhase.AspectOffer: run.ChooseAspect(run.AspectOffer[0].Data.id); break;
                    case RunPhase.EventOffer: run.ChooseEventOption(PlayerOption(run)); if (run.Phase == RunPhase.GiftOffer) return run.Depth; break;
                    case RunPhase.Playing: if (!LayOut(run, bot)) return 0; run.Ignite(); break;
                    default: return 0;
                }
            return 0;
        }

        [UnityTest, Timeout(1200000)]
        public IEnumerator Player_EventGiftWithEverySlotHeld_OpensTheBench()
        {
            // Arrange
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: true);
            var log = new ErrorLog();
            int seed = 0, depth = 0;
            RunState run = null;
            bool gotGift = false;
            try
            {
                yield return MainScene.Load();
                var game = MainScene.Find<GameManager>();
                yield return WaitFor(() => game.State == FlowState.Title);
                var unlocks = ProgressManager.Instance.RefreshUnlocks();
                for (int s = 1; s <= SeedsToTry && depth == 0; s++) { seed = s; depth = PlayerGiftDepth(game.Db, unlocks, s); }
                Assert.That(depth, Is.GreaterThan(0), "no seed in " + SeedsToTry + " meets an event gift with every slot held");
                Debug.Log("[fullslots] seed " + seed + " gift at depth " + depth);
                RunManager.Instance.SeedOverride = seed;
                Time.timeScale = Speed;
                var bot = new AutoPlayer(game.Db);
                var choice = MainScene.Find<CatalystChoiceView>();
                var card = choice.CardFace(0).GetComponent<Clickable>();
                var keep = choice.Keep.GetComponent<Clickable>();
                var view = MainScene.Find<EventView>();
                var rows = (Array)Field<object>(view, "rows");
                var proceed = Field<UiButton>(view, "proceed").GetComponent<Clickable>();
                // Act: the player begins and plays every screen with a click, to the bench of the gift's depth
                MainScene.Find<TitleView>().RequestBegin();
                float elapsed = 0f;
                while (elapsed < 2 * LimitSeconds)
                {
                    yield return null; elapsed += Time.unscaledDeltaTime;
                    var r = game.Run;
                    if (r == null) continue;
                    gotGift |= r.Phase == RunPhase.GiftOffer;      // the event's own coroutine settles the option a frame after the click
                    if (game.State == FlowState.Bench && game.Bench.InputEnabled)
                    {
                        if (r.Depth >= depth) break;
                        if (r.Phase != RunPhase.Playing || !LayOut(r, bot)) break;
                        game.Ignite();
                    }
                    else if (game.State == FlowState.CatalystChoice || game.State == FlowState.AspectChoice) (keep.isActiveAndEnabled ? keep : card).onClick();
                    else if (game.State == FlowState.Event && r.Phase == RunPhase.EventOffer && view.gameObject.activeSelf)
                        Field<UiButton>(rows.GetValue(PlayerOption(r)), "button").GetComponent<Clickable>().onClick();
                    else if (game.State == FlowState.Event && proceed.gameObject.activeInHierarchy) proceed.onClick();
                }
                run = game.Run;
            }
            finally { Time.timeScale = 1f; prefs.Dispose(); log.Dispose(); }
            // Assert
            Assert.IsEmpty(log.Errors, "seed " + seed);
            Assert.IsTrue(gotGift, "seed " + seed + ": no gift waited as a swap at depth " + depth + " (the scan and the game differ); the run is at depth "
                + run.Depth + " in " + run.Phase);
            Assert.AreEqual(depth, run.Depth, "seed " + seed);
            Assert.AreEqual(RunPhase.Playing, run.Phase, "seed " + seed + ": the bench opened on a run in " + run.Phase);
            Assert.IsTrue(PassedWithEverySlotHeld(run, RunActionKind.ChooseEvent), "seed " + seed + ": the gift was not settled");
        }
    }
}
