---
generated: true
type: test
file: Athanor/Assets/Tests/EditMode/RiskRulesTests.cs
tags: [test]
count: 30
---

# RiskRulesTests
`Athanor/Assets/Tests/EditMode/RiskRulesTests.cs` — 30 tests

## Covers
[[ContentData]], [[ContentDb]], [[Effects]], [[HeatMark]], [[IgniteOutcome]], [[IgniteResolver]], [[Journal]], [[OverheatMode]], [[Profile]], [[ProfileData]], [[Rarities]], [[RiskData]], [[RiskRules]], [[Rng]], [[RunInvariants]], [[RunOptions]], [[RunPhase]], [[RunSave]], [[RunSaveData]], [[RunState]], [[ScoreContext]]

## Tests
- `Over_HeatAgainstNeed_StartsEightAboveTheLargerOfNeedAndTen`
- `Chances_ApprovedNumbers_RiseAndStopAtTheirCeilings`
- `ShippedContent_RiskNumbers_AreTheApprovedOnes`
- `Ignite_Explodes_ScoresNothingLosesDiscoveriesKeepsStartersAndTheJournal`
- `Ignite_Surges_ScoresThreeTimes`
- `Score_SurgeAndCarriedSeed_MultiplyBeforeFlatBonuses`
- `Ignite_OverheatNoBlastOrOff_NeverExplodes`
- `Ignite_ExplosionAfterTheSeedInTheSameChain_KeepsTheSeedNotTheScore`
- `Ignite_TheSeedsOwnReactionExplodes_MakesNoSeedButLearnsTheRecipe`
- `HeatPreview_PairNotFoundYet_IsTheSameWhetherOrNotItReacts`
- `HeatPreview_PairInTheJournal_GivesTheChancesOnItsHub`
- `HeatPreview_OverheatOff_SaysNothing`
- `MakingTheSeed_OpensTheChoice_AndPlantingWins`
- `CarrySeed_MidDepth_GoesOnWithTheSameDepthAndAFullHand`
- `CarryMult_EachDepthCarried_AddsAHalf`
- `CarrySeed_AfterAFifthDepth_RollsAndACrackLosesTheRun`
- `CarrySeed_AfterAnotherDepth_DoesNotRoll_WhateverTrialsAreLeft`
- `CarrySeed_IntoTheLastDepth_PlantsThere`
- `MakingTheSeed_AtTheLastDepth_PlantsWithoutAsking`
- `MakingTheSeed_WithTheLastTrialShortOfTheTarget_CanOnlyBePlanted`
- `FlipSealed_ACard_IsTheWholeOfferAndWasNotAmongTheOpenOnes`
- `FlipSealed_Ash_GivesNothingAndTheRunGoesOn`
- `OneUp_ADrawnRarity_IsTheNextOne`
- `RiskDice_Seeded_DoesNotMoveHandsOrOffers`
- `RunSave_ARunWithEveryRiskMove_ReplaysToTheSameState`
- `RunSave_FromBeforeTheRiskRules_LoadsAndEndsByTheOldRules`
- `DrawChapters_ARarityWithOneMissing_GivesThatOneFirst`
- `ChapterRarity_EightChapters_AreFourThenThreeThenOne`
- `RunEnded_APlantedSeed_KeepsItsChaptersAndBestDepthThroughASave`
- `FromData_AProfileFromBeforeTheChapters_LoadsWithNone`
