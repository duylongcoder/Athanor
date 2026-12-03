# BUG-2: ManagerBootTests asserts 81 materials (now 83) and leaks Main.unity, turning 6 PlayMode tests red

- Build: working tree, 2026-11-27.
- Steps: `unity test Athanor --mode PlayMode`.
- Expected: green.
- Actual: `ManagerBootTests.Load_MainScene_EveryDataManagerIsUp` (Athanor/Assets/Tests/PlayMode/ManagerBootTests.cs:23) `Assert.AreEqual(81, ...Materials.Count)` fails with 83 (two WorldSeeds added in Task 2). `yield return MainScene.Unload()` (line 29) is outside the try/finally, so the failed assert leaves Main.unity loaded; later tests then log "A second ContentManager on Managers was removed" and "SaveManager is not in the scene" (GameManager.Update): ManagerBootTests x3 more, SingletonTests.ResetStatics_AfterAStop_ForgetsEveryInstance, TutorialTraceTests.Tutorial_AutoDriven_MatchesBaseline and the new WinReloadTests all go red in the full run, green alone (Tutorial trace re-recorded, WinReload passes with --filter).
- Seed: none. Repro: the full PlayMode run above; `--filter WinReloadTests` passes.
- Suspected owner: whoever owns Tests/PlayMode (rules-engineer / unity-gameplay-engineer): change 81 to 83 (or derive from content) and move the Unload into a finally. Not a game bug.
