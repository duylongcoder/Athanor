using System.Collections;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Athanor.Tests
{
    /// <summary>
    /// The run of the week: in a week not yet asked, Begin offers it; Play it starts the week's seed with the open-by-default unlocks;
    /// the week is then marked asked, so the next Begin goes straight to a fresh run.
    /// </summary>
    public class WeeklyRunFlowTests
    {
        const float Speed = 8f, LimitSeconds = 300f;

        static IEnumerator WaitFor(System.Func<bool> done)
        {
            float elapsed = 0f;      // deterministic cap: accumulated unscaled frame time, not the wall clock
            while (!done() && elapsed < LimitSeconds) { yield return null; elapsed += Time.unscaledDeltaTime; }
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator Begin_AWeekNotYetAsked_OffersTheWeeksRunAndPlaysIt()
        {
            // Arrange
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: true, weeklyAsked: false);
            int week = WeeklyRun.WeekOf(PrefsSnapshot.Today);
            bool asked = false; int seed = 0, askedWeek = 0; string unlocks = null, expectedUnlocks = null;
            try
            {
                yield return MainScene.Load();
                var game = MainScene.Find<GameManager>();
                Time.timeScale = Speed;
                yield return WaitFor(() => game.State == FlowState.Title);
                var title = MainScene.Find<TitleView>();
                // Act
                title.RequestBegin();
                var dialog = title.transform.Find("Skip");
                yield return WaitFor(() => dialog.gameObject.activeSelf);
                asked = dialog.gameObject.activeSelf;
                dialog.Find("Button ui.title.skip_prompt_play").GetComponent<Clickable>().onClick();
                yield return WaitFor(() => game.Run != null && (game.State == FlowState.AspectChoice || game.State == FlowState.Bench));
                seed = game.Run.Seed;
                unlocks = string.Join(",", game.Run.OpenIds);
                askedWeek = Save.WeekAsked;
                expectedUnlocks = string.Join(",", WeeklyRun.UnlocksOf(ContentManager.Instance.Db).Ids);
            }
            finally { Time.timeScale = 1f; prefs.Dispose(); }
            LogAssert.ignoreFailingMessages = true;
            yield return MainScene.Unload();
            yield return null;
            LogAssert.ignoreFailingMessages = false;
            // Assert
            Assert.IsTrue(asked, "Begin did not offer the run of the week");
            Assert.AreEqual(WeeklyRun.SeedOf(week), seed);
            Assert.AreEqual(expectedUnlocks, unlocks);
            Assert.AreEqual(week, askedWeek, "the week was not marked asked");
        }
    }
}
