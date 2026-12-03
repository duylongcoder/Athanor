using System.Collections;
using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Athanor.Tests
{
    /// <summary>
    /// Pause at any moment and lose nothing: a run played a little, the page closed (the scene unloaded), the game started again,
    /// Begin answered Continue: the same run is on the bench, laid tiles and all. Not covered: a real process restart.
    /// </summary>
    public class ResumeRunTests
    {
        const float Speed = 8f, LimitSeconds = 300f;

        static string Look(RunState r) =>
            "d" + r.Depth + " p" + r.Potency + " t" + r.TrialsLeft + " r" + r.RedrawsLeft + " hand[" + string.Join(",", r.Hand) + "] bench["
            + string.Join(",", r.Bench.Tiles.Select(t => t ?? "-")) + "] cat[" + string.Join(",", r.Catalysts.Select(c => c.id)) + "]";

        static IEnumerator WaitFor(System.Func<bool> done)
        {
            float elapsed = 0f;      // deterministic cap: accumulated unscaled frame time, not the wall clock
            while (!done() && elapsed < LimitSeconds) { yield return null; elapsed += Time.unscaledDeltaTime; }
        }

        [UnityTest, Timeout(900000)]
        public IEnumerator CloseThePage_ThenContinue_TheSameRunIsOnTheBench()
        {
            // Arrange
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: true);
            string before = null, after = null; bool saved = false, asked = false;
            try
            {
                yield return MainScene.Load();
                var game = MainScene.Find<GameManager>();
                RunManager.Instance.SeedOverride = 22;
                Time.timeScale = Speed;
                yield return WaitFor(() => game.State == FlowState.Title);
                MainScene.Find<TitleView>().RequestBegin();
                var bot = RunManager.Instance.AutoPlayer;
                // through the aspect offer and any event (the scripted player decides), then one Ignite, then lay the next bench out
                yield return WaitFor(() => game.State == FlowState.AspectChoice || game.State == FlowState.Bench);
                while (game.Run.Phase == RunPhase.AspectOffer || game.Run.Phase == RunPhase.EventOffer) { bot.Decide(game.Run); yield return null; }
                yield return WaitFor(() => game.State == FlowState.Bench && game.Bench.InputEnabled);
                if (bot.Decide(game.Run) == AutoMove.ReadyToIgnite) game.Ignite();
                yield return WaitFor(() => game.State == FlowState.Bench && game.Bench.InputEnabled);
                bot.Decide(game.Run);
                yield return null;                                      // GameManager.Update puts the run down
                before = Look(game.Run);
                saved = Save.HasRun;
                // Act: close the page
                LogAssert.ignoreFailingMessages = true;
                yield return MainScene.Unload();
                yield return null;
                LogAssert.ignoreFailingMessages = false;
                // ... and open it again: Begin asks, Continue picks the run up
                yield return MainScene.Load();
                game = MainScene.Find<GameManager>();
                yield return WaitFor(() => game.State == FlowState.Title);
                var title = MainScene.Find<TitleView>();
                title.RequestBegin();
                var dialog = title.transform.Find("Skip");
                yield return WaitFor(() => dialog.gameObject.activeSelf);
                asked = dialog.gameObject.activeSelf;
                dialog.Find("Button ui.title.skip_prompt_play").GetComponent<Clickable>().onClick();
                yield return WaitFor(() => game.State == FlowState.Bench && game.Bench.InputEnabled);
                after = Look(game.Run);
            }
            finally { Time.timeScale = 1f; prefs.Dispose(); }
            LogAssert.ignoreFailingMessages = true;
            yield return MainScene.Unload();
            yield return null;
            LogAssert.ignoreFailingMessages = false;
            // Assert
            Assert.IsTrue(saved, "the run was not put down");
            Assert.IsTrue(asked, "Begin did not ask to continue");
            Assert.AreEqual(before, after);
        }
    }
}
