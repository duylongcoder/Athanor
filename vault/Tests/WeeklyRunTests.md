---
generated: true
type: test
file: Athanor/Assets/Tests/EditMode/WeeklyRunTests.cs
tags: [test]
count: 8
---

# WeeklyRunTests
`Athanor/Assets/Tests/EditMode/WeeklyRunTests.cs` — 8 tests

## Covers
[[ContentDb]], [[Journal]], [[Profile]], [[ProfileData]], [[SeedCode]], [[Unlocks]], [[WeeklyRun]]

## Tests
- `WeekOf_SundayLastSecondThenMondayMidnightUtc_TurnsTheWeek`
- `WeekOf_LocalTimeOfTheSameInstant_IsTheSameWeek`
- `WeekOf_TheEpochAndTheWeekBefore_AreZeroAndMinusOne`
- `CodeOf_ThreeYearsOfWeeks_EveryWeekItsOwnRun`
- `CodeOf_AnyWeek_IsTheWeeksSeedWithTheOpenByDefaultUnlocks`
- `ShouldAsk_ThisWeekAndTheWeekLastAsked_AsksOncePerWeek`
- `Level_FreshProfile_IsOne`
- `Level_EachGoalCompleted_IsOneLevelAndOneUnlock`
