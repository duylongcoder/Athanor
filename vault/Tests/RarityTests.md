---
generated: true
type: test
file: Athanor/Assets/Tests/EditMode/RarityTests.cs
tags: [test]
count: 20
---

# RarityTests
`Athanor/Assets/Tests/EditMode/RarityTests.cs` — 20 tests

## Covers
[[ContentData]], [[ContentDb]], [[Effects]], [[Journal]], [[Ops]], [[Rarities]], [[RunOptions]], [[RunPhase]], [[RunState]]

## Tests
- `NoField_Equals_AllEqualWeights_Equals_Today`
- `Offer_IsDeterministicPerSeed_AndStaysDistinct`
- `Offer_HeavierRarityWeight_FavoursThatRarity`
- `Offer_ZeroWeights_ExcludeARarityWhileOthersRemain`
- `FirstOffer_AnyWeights_IsUntouched`
- `Gift_NoField_Equals_Uniform_Today`
- `Gift_FollowsTheWeights_AndIsDeterministic`
- `Validation_BadWeights_AreRejected`
- `RealContent_RarityWeights_AbsentIsUniformOrPresentIsValid`
- `Rarities_All_HasSevenEntries`
- `RarityOf_Tier_FollowsTheTable`
- `RarityOf_TierOutsideZeroToTwelve_Throws`
- `RarityOf_Starter_IsEmptyWhateverTheTier`
- `Constructor_TierZeroMaterials_AreFlaggedAsStarters`
- `Validation_StarterAboveTierZero_IsRejected`
- `Validation_UnlockedStarterWithARarity_IsRejected`
- `Validation_TierOutsideZeroToTwelve_IsRejected`
- `Validation_WorldSeedTier_OnlyTwelveIsWorldSeed`
- `RealContent_TierZeroAndStarterFlag_GoTogether`
- `RealContent_ThreeWorldSeeds_AtTierTwelve_EachMadeByExactlyOneRecipe`
