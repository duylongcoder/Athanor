---
generated: true
type: test
file: Athanor/Assets/Tests/EditModeGame/PauseTests.cs
tags: [test]
count: 13
---

# PauseTests
`Athanor/Assets/Tests/EditModeGame/PauseTests.cs` — 13 tests

## Covers
[[Clickable]], [[ContentAssets]], [[ContentDb]], [[Cue]], [[Haptics]], [[Journal]], [[Label]], [[Loc]], [[Option]], [[PauseMenu]], [[Profile]], [[ProgressManager]], [[RunManager]], [[RunState]], [[Save]], [[Settings]], [[SettingsView]], [[Sfx]], [[TutorialManager]], [[TutorialSequence]], [[UiButton]], [[Unlocks]]

## Tests
- `Open_StopsTime_AndEveryExitRestoresIt`
- `Back_PlaysOnAPlayerClose_NotOnDisableOrQuit`
- `Quit_RestoresTime_BeforeTheOwnerHearsOfIt`
- `Esc_Toggles_AndBacksOutOfTheQuitQuestion`
- `Abort_TutorialRun_DoesNotMarkItDone`
- `Open_NotAllowed_IsRefused`
- `Settings_OpenOnTop_AndEscComesBackToTheMenu_StillPaused`
- `Journal_StepsAside_TimeStaysStopped_AndEscIsTheJournals`
- `Journal_InTheTutorial_IsGreyed`
- `Pause_Run_ShowsOneRowPerCatalystHeld`
- `AfterQuit_ProfileAndJournalAreWhatIsStored_AndStorageIsNotWritten`
- `Quit_AfterADiscovery_JournalInStorageHasIt`
- `SettleIgnite_Sandbox_StoresNothing`
