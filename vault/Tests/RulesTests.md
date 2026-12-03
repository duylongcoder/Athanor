---
generated: true
type: test
file: Athanor/Assets/Tests/EditMode/RulesTests.cs
tags: [test]
count: 21
---

# RulesTests
`Athanor/Assets/Tests/EditMode/RulesTests.cs` — 21 tests

## Covers
[[AspectEffects]], [[ContentData]], [[ContentDb]], [[Journal]], [[Ops]], [[Profile]], [[ProfileData]], [[RulesData]], [[RunOptions]], [[RunPhase]], [[RunState]], [[Unlocks]]

## Tests
- `Rules_ShippedContent_HasTodaysValues`
- `FinalDepth_ShippedContent_IsOneHundred`
- `Constructor_HeatedAspectWithoutAmount_Throws`
- `Constructor_SeedAspectWithoutAmount_Throws`
- `Constructor_HeatTileEffectWithoutAmount_Throws`
- `Satchel_PouchModeZero_PutsWonStartersInTheSatchel`
- `Constructor_NoRulesBlock_Throws`
- `Constructor_PotencyTableShorterThanTiers_Throws`
- `Constructor_AspectDepthOutsideTheRun_Throws`
- `Constructor_HandBaseBelowHandMin_Throws`
- `Constructor_DepthTargetsNotOneFewerThanDepths_Throws`
- `Constructor_CheckpointAtTheFirstDepth_Throws`
- `Constructor_NoCatalystSlot_Throws`
- `Constructor_ShortTargetsWithGrowthOfOneOrLess_Throws`
- `Constructor_MoreTargetsThanDepthsBeforeTheLast_Throws`
- `TargetFor_PastTheListedTargets_GrowsByTargetGrowthEachDepth`
- `TargetFor_GrowthThatWouldOverflow_SaturatesAndNeverFalls`
- `HandSize_HandBaseSeven_IsSeven`
- `TrialsLeft_TrialsSix_StartsDepthOneWithSix`
- `BasePotency_TableDoubled_IsDoubled`
- `Phase_AspectDepthsTwo_OffersAspectsAtDepthTwoOnly`
