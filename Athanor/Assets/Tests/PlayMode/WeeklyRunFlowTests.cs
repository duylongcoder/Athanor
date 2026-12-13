using System.Collections;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Athanor.Tests
{
    /// <summary>
    /// The run of the week: past the tutorial its note hangs on the title; Play starts the week's seed with the open-by-default unlocks.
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
        public IEnumerator WeeklyNote_PastTheTutorial_PlaysTheWeeksRun()
        {
            // Arrange
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: true, weeklyAsked: false);
            int week = WeeklyRun.WeekOf(PrefsSnapshot.Today);
            bool offered = false; int seed = 0; string unlocks = null, expectedUnlocks = null;
            try
            {
                yield return MainScene.Load();
                var game = MainScene.Find<GameManager>();
                Time.timeScale = Speed;
                yield return WaitFor(() => game.State == FlowState.Title);
                var title = MainScene.Find<TitleView>();
                // Act
                var note = title.transform.Find("Weekly Note");
                offered = note.gameObject.activeInHierarchy;
                note.Find("Play").GetComponent<Clickable>().onClick();
                yield return WaitFor(() => game.Run != null && (game.State == FlowState.AspectChoice || game.State == FlowState.Bench));
                seed = game.Run.Seed;
                unlocks = string.Join(",", game.Run.OpenIds);
                expectedUnlocks = string.Join(",", WeeklyRun.UnlocksOf(ContentManager.Instance.Db).Ids);
            }
            finally { Time.timeScale = 1f; prefs.Dispose(); }
            LogAssert.ignoreFailingMessages = true;
            yield return MainScene.Unload();
            yield return null;
            LogAssert.ignoreFailingMessages = false;
            // Assert
            Assert.IsTrue(offered, "the title did not offer the run of the week");
            Assert.AreEqual(WeeklyRun.SeedOf(week), seed);
            Assert.AreEqual(expectedUnlocks, unlocks);
        }
    }
}
