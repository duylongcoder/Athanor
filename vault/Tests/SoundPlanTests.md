---
generated: true
type: test
file: Athanor/Assets/Tests/EditModeGame/SoundPlanTests.cs
tags: [test]
count: 10
---

# SoundPlanTests
`Athanor/Assets/Tests/EditModeGame/SoundPlanTests.cs` — 10 tests

## Covers
[[Bench]], [[Fade]], [[FlowState]], [[Journal]], [[LoopCue]], [[SoundPlan]], [[Track]]

## Tests
- `IntroMusic_ByScene_SilentOnlyInScene5`
- `Music_ByState_FollowsTheMixTable`
- `Bed_ByState_FollowsTheMixTable`
- `Music_Depth5AndEndless_AreSilent`
- `Journal_InAnyContext_KeepsIt`
- `Modifiers_PausedOrCutscene_DuckMusicAndBed`
- `Descent_AnyDepth_FadesMusicOutAndCrossfadesBed`
- `Fade_AnyStep_NeverOvershoots`
- `Fade_ZeroSeconds_Snaps`
- `Track_All_MatchesMixTable`
