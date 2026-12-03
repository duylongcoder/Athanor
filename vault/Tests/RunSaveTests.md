---
generated: true
type: test
file: Athanor/Assets/Tests/EditMode/RunSaveTests.cs
tags: [test]
count: 6
---

# RunSaveTests
`Athanor/Assets/Tests/EditMode/RunSaveTests.cs` — 6 tests

## Covers
[[AutoPlayer]], [[Bench]], [[ContentDb]], [[DevCheat]], [[Journal]], [[Rng]], [[RunAction]], [[RunActionKind]], [[RunOptions]], [[RunPhase]], [[RunSave]], [[RunSaveData]], [[RunState]], [[Unlocks]]

## Tests
- `Restore_AtEveryMoveOfARandomRun_IsTheSameRun`
- `Restore_ThenPlayOn_GoesExactlyAsTheRunWouldHave`
- `Restore_TheRestoredRun_LearnsIntoTheJournalItIsGiven`
- `Capture_ThroughJson_RestoresTheSameRun`
- `Restore_AMoveTheContentNoLongerAllows_ReturnsNullWithAReason`
- `Restore_ASaveOfAnotherVersion_ReturnsNull`
