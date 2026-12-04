---
generated: true
type: test
file: Athanor/Assets/Tests/EditModeGame/PauseTests.cs
tags: [test]
count: 12
---

# PauseTests
`Athanor/Assets/Tests/EditModeGame/PauseTests.cs` — 12 tests

## Covers
[[Clickable]], [[ContentAssets]], [[ContentDb]], [[Cue]], [[Haptics]], [[Journal]], [[PauseMenu]], [[Profile]], [[ProgressManager]], [[Px]], [[RunManager]], [[RunState]], [[Save]], [[Settings]], [[Sfx]], [[TutorialManager]], [[TutorialSequence]], [[UiButton]], [[Unlocks]]

## Tests
- `Open_StopsTime_AndEveryExitRestoresIt`
- `Back_PlaysOnAPlayerClose_NotOnDisableOrQuit`
- `Quit_RestoresTime_BeforeTheOwnerHearsOfIt`
- `Esc_Toggles_AndBacksOutOfTheQuitQuestion`
- `Abort_TutorialRun_DoesNotMarkItDone`
- `Open_NotAllowed_IsRefused`
- `VibrationButton_NoHaptics_IsHidden`
- `SoundAndMusicButtons_StepAndWrap_AndSayTheLevel`
- `TwoColumns_WithoutVibration_SitWhereTheSpecSaysAndNothingMoves`
- `AfterQuit_ProfileAndJournalAreWhatIsStored_AndStorageIsNotWritten`
- `Quit_AfterADiscovery_JournalInStorageHasIt`
- `SettleIgnite_Sandbox_StoresNothing`
