---
generated: true
type: test
file: Athanor/Assets/Tests/EditModeGame/LoopPlayerTests.cs
tags: [test]
count: 8
---

# LoopPlayerTests
`Athanor/Assets/Tests/EditModeGame/LoopPlayerTests.cs` — 8 tests

## Covers
[[Bench]], [[FlowState]], [[LoopCue]], [[LoopPlayer]], [[LoopTrack]], [[SoundDirector]], [[Track]]

## Tests
- `Crossfade_AnyStep_NeverExceedsOne`
- `Tick_TimeScaleZero_StillRuns`
- `Volume_Zero_KeepsTrackButOutputsZero`
- `Volume_RaisedAfterZero_StartsTheSourceAgain`
- `Resume_CalledTwice_IsIdempotent`
- `Apply_UnknownTrack_IsIgnored`
- `Director_SameInputs_AppliesOnChangeOnly`
- `Director_IntroScene_AppliesOnChange`
