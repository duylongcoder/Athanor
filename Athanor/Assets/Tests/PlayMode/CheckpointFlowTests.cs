using System.Collections;
using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Athanor.Tests
{
    /// <summary>Release 2 (handover D18): a kept checkpoint is offered on Begin, and "From depth n" starts the run there.</summary>
    public class CheckpointFlowTests
    {
        const float Speed = 8f, LimitSeconds = 300f;

        static IEnumerator WaitFor(System.Func<bool> done)
        {
            float elapsed = 0f;      // deterministic cap: accumulated unscaled frame time, not the wall clock
            while (!done() && elapsed < LimitSeconds) { yield return null; elapsed += Time.unscaledDeltaTime; }
        }

        /// <summary>A real run walked down to a depth: each depth cleared at once (dev cheat), the first offer and option taken.</summary>
        static RunState WalkTo(ContentDb db, int depth)
        {
            var run = new RunState(db, new Journal(), 77, 1, RunOptions.Full(Unlocks.Fresh(db)));
            for (int guard = 0; guard < 2000 && run.Depth < depth; guard++)
            {
                switch (run.Phase)
                {
                    case RunPhase.AspectOffer: run.ChooseAspect(run.AspectOffer[0].Data.id); break;
                    case RunPhase.EventOffer: run.ChooseEventOption(0); break;
                    case RunPhase.DepthCleared: run.ChooseCatalyst(run.CatalystOffer.Count > 0 ? run.CatalystOffer[0].id : null); break;
                    case RunPhase.Playing:
                        run.Cheat(DevCheat.ClearDepth);
                        var open = Enumerable.Range(0, Bench.TileCount).Where(t => !run.Rules.Blocked[t]).ToArray();
                        int a = open.First(t => open.Any(b => b != t && run.Rules.Touch(t, b)));
                        run.Place(0, a); run.Place(0, open.First(b => b != a && run.Rules.Touch(a, b)));
                        run.Ignite();
                        break;
                    default: Assert.Fail("the walk ended at depth " + run.Depth + ": " + run.Phase); break;
                }
            }
            return run;
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator Begin_ACheckpointKept_OffersItAndFromDepthStartsThere()
        {
            // Arrange
            var prefs = new PrefsSnapshot(introSeen: true, tutorialDone: true);
            bool asked = false; int depth = 0, catalysts = -1, expectedCatalysts = 0;
            try
            {
                yield return MainScene.Load();
                var game = MainScene.Find<GameManager>();
                var kept = WalkTo(ContentManager.Instance.Db, 10);
                expectedCatalysts = kept.Catalysts.Count;
                Save.StoreCheckpoint(Checkpoint.Capture(kept));
                Time.timeScale = Speed;
                yield return WaitFor(() => game.State == FlowState.Title);
                var title = MainScene.Find<TitleView>();
                // Act
                title.RequestBegin();
                var dialog = title.transform.Find("Skip");
                yield return WaitFor(() => dialog.gameObject.activeSelf);
                asked = dialog.gameObject.activeSelf;
                dialog.Find("Button ui.title.skip_prompt_play").GetComponent<Clickable>().onClick();
                yield return WaitFor(() => game.Run != null && game.State != FlowState.Title);
                depth = game.Run.Depth;
                catalysts = game.Run.Catalysts.Count;
            }
            finally { Time.timeScale = 1f; prefs.Dispose(); }
            LogAssert.ignoreFailingMessages = true;
            yield return MainScene.Unload();
            yield return null;
            LogAssert.ignoreFailingMessages = false;
            // Assert
            Assert.IsTrue(asked, "Begin did not offer the checkpoint");
            Assert.AreEqual(10, depth);
            Assert.AreEqual(expectedCatalysts, catalysts);
        }
    }
}
