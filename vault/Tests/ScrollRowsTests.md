---
generated: true
type: test
file: Athanor/Assets/Tests/EditModeGame/ScrollRowsTests.cs
tags: [test]
count: 9
---

# ScrollRowsTests
`Athanor/Assets/Tests/EditModeGame/ScrollRowsTests.cs` — 9 tests

## Covers
[[ScrollDrag]], [[ScrollRows]]

## Tests
- `Max_IsTwentyEightPerRowPastThree`
- `Wheel_MovesHalfARow_ByTheSignOnly_AndStopsAtBothEnds`
- `Thumb_Height_ByRowCount`
- `Thumb_NeverShorterThanTheMinimum_AndTravelsTheTrack`
- `Drag_FollowsThePointer_FromThePress_AndClamps`
- `Drag_StaysADrag_OnceTheSlopIsPassed_EvenWhenThePointerComesBack`
- `Drag_ThreePx_IsStillATap`
- `Clip_IsTheCellInsideTheViewport_AndNothingWhenOutside`
- `Inside_PartialCell_OnlyForAWholeCell`
