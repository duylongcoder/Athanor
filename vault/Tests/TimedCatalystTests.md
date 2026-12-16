---
generated: true
type: test
file: Athanor/Assets/Tests/EditMode/TimedCatalystTests.cs
tags: [test]
count: 9
---

# TimedCatalystTests
`Athanor/Assets/Tests/EditMode/TimedCatalystTests.cs` — 9 tests

## Covers
[[AutoPlayer]], [[ContentData]], [[ContentDb]], [[Effects]], [[Journal]], [[Ops]], [[Option]], [[Rarities]], [[RunInvariants]], [[RunOptions]], [[RunPhase]], [[RunSave]], [[RunState]]

## Tests
- `TimedCatalyst_TakenAfterDepthOne_LastsItsDepthsThenIsRemoved`
- `CatalystDepthsLeft_WholeRunCatalyst_IsZero`
- `TimedCatalyst_Expired_FreesItsSlotForATakeWithoutADrop`
- `TimedGift_FromAnEvent_CountsTheEventDepth`
- `CatalystUpgrade_TimedCatalystHeld_IsNotOffered`
- `CatalystUpgrade_OnlyATimedOneAbove_IsNotOffered`
- `AutoPlayer_TimedAndWholeRunCardOfOneEffect_TakesTheWholeRunOne`
- `Depths_Negative_Throws`
- `RunSave_PastATimedCatalystsEnd_ReplaysToTheSameRun`
