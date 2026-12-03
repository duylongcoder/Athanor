---
generated: true
type: test
file: Athanor/Assets/Tests/EditMode/SeedCodeTests.cs
tags: [test]
count: 8
---

# SeedCodeTests
`Athanor/Assets/Tests/EditMode/SeedCodeTests.cs` — 8 tests

## Covers
[[Bench]], [[ContentDb]], [[DevCheat]], [[Journal]], [[Rng]], [[RunOptions]], [[RunPhase]], [[RunState]], [[SeedCode]], [[Unlocks]]

## Tests
- `Encode_ThenDecode_GivesTheSeedAndTheUnlocksBack`
- `Encode_AnyRun_IsGroupsOfFourFromTheAlphabet`
- `TryDecode_AnyOneCharacterChanged_IsRefused`
- `TryDecode_LowerCaseLookAlikesAndSpaces_IsTheSameCode`
- `TryDecode_NotACode_IsRefused`
- `TryDecode_ACodeOfOtherContent_IsRefused`
- `Of_ARunPlayedAgainFromItsCode_IsTheSameRun`
- `FromUrl_PageAddress_GivesTheSeedParameter`
