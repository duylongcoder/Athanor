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
    /// Release 1 sign-off (written after the code): a real run is won by the scripted player through GameManager (Resolve, Profile.RunEnded,
    /// Save.StoreProfile), the profile is read back from PlayerPrefs the way a restart reads it, and the Journal of the reloaded profile names the seed.
    /// Not covered: a real process restart (PlayerPrefs lives on in the editor process), the ending cutscene.
    /// </summary>
    public class WinReloadTests
    {
        const float Speed = 8f, LimitSeconds = 900f;

        /// <summary>Opens the seeds page and counts the cards that name their seed.</summary>
        static int CardsNamed(JournalView view, ContentDb db)
        {
            view.SeedsTab.GetComponent<Clickable>().onClick();
            return view.Seeds.Count(s => JournalPages.SeedIds(db).Any(id => db.Material(id).name == s.title.Text));
        }

        [UnityTest, Timeout(1200000)]
        public IEnumerator WinByAWorldSeed_Reload_PlantedHoldsTheSeed_AndTheJournalNamesIt()
        {
            // Arrange
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: true);
            var trace = new TraceRecorder();
            ContentDb db = null; string[] plantedLive = null, plantedReloaded = null; int cardBefore = 0, cardAfter = 0; bool ended = false;
            try
            {
                yield return MainScene.Load();
                var game = MainScene.Find<GameManager>();
                db = ContentManager.Instance.Db;
                // a fresh profile has no seed, and the seeds page names none
                var fresh = Save.LoadProfile(db);
                game.JournalView.Bind(db);
                game.JournalView.Open(new Journal(), null, fresh);
                cardBefore = CardsNamed(game.JournalView, db);
                RunManager.Instance.SeedOverride = 11;       // the seed of AutoplayTraceTests: a run that wins at depth 4
                game.Auto = true;
                Time.timeScale = Speed;
                float elapsed = 0f;
                // Act
                while (!trace.Has("[runover]") && elapsed < LimitSeconds) { yield return null; elapsed += Time.unscaledDeltaTime; }
                ended = trace.Has("[runover] won");
                plantedLive = ProgressManager.Instance.Profile.Planted.ToArray();
                plantedReloaded = Save.LoadProfile(db).Planted.ToArray();     // what the next start reads back from PlayerPrefs
                var reloaded = Save.LoadProfile(db);
                game.JournalView.Open(ProgressManager.Instance.Journal, null, reloaded);
                cardAfter = CardsNamed(game.JournalView, db);
            }
            finally { Time.timeScale = 1f; trace.Dispose(); prefs.Dispose(); }
            LogAssert.ignoreFailingMessages = true;       // RunOverView.OnDestroy stops nested tweens on unload (as AutoplayTraceTests)
            yield return MainScene.Unload();
            yield return null;
            LogAssert.ignoreFailingMessages = false;
            // Assert
            Assert.IsTrue(ended, "the scripted run did not end in a win in time");
            var seeds = JournalPages.SeedIds(db);
            Assert.AreEqual(0, cardBefore, "no seed is named before any planting");
            Assert.AreEqual(1, plantedLive.Length, "the win planted one seed");
            CollectionAssert.Contains(seeds, plantedLive[0]);
            CollectionAssert.AreEqual(plantedLive, plantedReloaded, "the stored profile holds the planted seed after a reload");
            Assert.IsTrue(trace.Lines.Any(l => l.StartsWith("[ignite]") && l.Contains("Won") && l.Contains(plantedLive[0])), "the winning Ignite made the planted seed");
            Assert.AreEqual(1, cardAfter, "the Journal of the reloaded profile names the planted seed");
        }
    }
}
