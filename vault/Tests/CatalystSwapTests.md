---
generated: true
type: test
file: Athanor/Assets/Tests/EditMode/CatalystSwapTests.cs
tags: [test]
count: 11
---

# CatalystSwapTests
`Athanor/Assets/Tests/EditMode/CatalystSwapTests.cs` — 11 tests

## Covers
[[ContentData]], [[ContentDb]], [[Effects]], [[Journal]], [[Ops]], [[RunInvariants]], [[RunOptions]], [[RunPhase]], [[RunSave]], [[RunState]]

## Tests
- `ClearedDepth_EverySlotHeld_StillOffersCatalystsNotHeld`
- `ChooseCatalyst_SwapNamingAHeldOne_PutsTheNewOneInThatSlot`
- `ChooseCatalyst_SkipWithEverySlotHeld_KeepsTheCatalystsAndDescends`
- `ChooseCatalyst_EverySlotHeldAndNoDrop_Throws`
- `ChooseCatalyst_DropNotHeld_Throws`
- `ChooseCatalyst_DropWithASlotFree_Throws`
- `RunSave_ARunWithASwap_ReplaysToTheSameCatalysts`
- `CatalystGift_EverySlotHeld_OffersTheGiftAsASwap`
- `ChooseCatalyst_GiftSwapped_ReplacesTheDroppedOneAndOpensTheBench`
- `ChooseCatalyst_GiftDeclined_KeepsTheCatalystsAndOpensTheBench`
- `RunSave_AGiftSwap_ReplaysToTheSameCatalysts`
