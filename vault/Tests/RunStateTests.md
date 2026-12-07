---
generated: true
type: test
file: Athanor/Assets/Tests/EditMode/RunStateTests.cs
tags: [test]
count: 45
---

# RunStateTests
`Athanor/Assets/Tests/EditMode/RunStateTests.cs` — 45 tests

## Covers
[[AutoMove]], [[AutoPlayer]], [[Bench]], [[ContentData]], [[ContentDb]], [[DevCheat]], [[Effects]], [[IgniteOutcome]], [[Journal]], [[Profile]], [[ProfileData]], [[RunPhase]], [[RunState]], [[RunStats]], [[Sim]]

## Tests
- `ChooseCatalyst_AllSlotsHeld_LaterDepthsStillOfferAndSkipKeepsTheSet`
- `NewRun_Has5Cards_4Trials_2Redraws_Target300`
- `Cheat_ClearDepth_PutsPotencyAtTarget_AndTheNextIgniteIsTheNormalPath`
- `Cheat_AddTrialsAndRedraws_AddThree`
- `Place_Then_Unplace_ReturnsCard`
- `Place_OnOccupiedTile_False`
- `CanIgnite_False_WithoutAdjacentPair`
- `Ignite_SpendsTrial_ClearsBench_RefillsHand_KeepsUnplayedCards`
- `ReachingTarget_GivesDepthCleared_WithThreeDistinctOffers`
- `ChooseCatalyst_AdvancesDepth_ResetsPotencyAndTrials`
- `OutOfTrials_BelowTarget_IsLost`
- `Depth5_HasSixTrials_NoTarget_AndMakingUltimate_IsWon`
- `Depth5_PotencyAlone_DoesNotClear`
- `Redraw_ReplacesHand_AndDecrements_FalseAtZero`
- `ExtraHand_WhenChosenAsCatalyst_Gives6Cards`
- `SmallSatchel_WithFewerCardsThanTheHand_DrawsWhatExists`
- `Discovery_StaysInHand_WithoutTakingAStarterSlot`
- `Discovery_ThatReacts_IsUsedUp_ButStartersGoBackToTheSatchel`
- `PlacedDiscovery_NeverReacting_IsLost`
- `Unplace_BeforeIgnite_KeepsTheDiscovery`
- `PlacedStarters_AfterIgnite_AlwaysReturnToTheSatchel`
- `ChainSurvivor_GoesToRack_ConsumedIntermediateDoesNot`
- `Ultimate_MadeMidChain_Wins`
- `HasFired_BeforeAndAfterIgnitingTheRecipe_ReportsByRecipe`
- `Redraw_AfterMakingADiscovery_KeepsDiscoveries`
- `FullRack_SeveralResults_StaysAt12_AndDropsTheWeakest`
- `MakingTheUltimate_AtDepthOne_WinsAtAnyDepth`
- `MakingAnyWorldSeed_AtDepthOne_WinsTheRun`
- `RunState_MadeSeed_IsTheWorldSeedThatEndedTheRun`
- `RunState_MadeSeed_IsNullBeforeAWin_AndForALowTierNamedUltimate`
- `Profile_FirstWinBySeed_PlantsItOnce_AndUnlocksThePage`
- `Profile_Planted_KeepsTheOrderOfFirstPlanting`
- `Profile_ALostRun_OrALowTierWin_PlantsNothing`
- `Profile_Planted_RoundTripsThroughData_AndAnOldSaveLoadsEmpty`
- `Profile_FromData_KeepsOnlyWorldSeeds_Once`
- `MakingATierElevenResult_AtDepthOne_DoesNotWinTheRun`
- `ContentDb_IsUltimate_IsTheWorldSeedRarity_ElseTheNamedId`
- `Bot_KnowingOnlyTheWayToOneWorldSeed_Wins`
- `Bot_PlacesFiveItemCombo_WithTheLiveliestOnTheCentre`
- `Bot_WithARecipeAskingForCompany_GivesItTheCompanyItNeeds`
- `Bot_WithAMadeDiscoveryAskingForCompany_GivesItTheCompanyItNeeds`
- `Bot_WithTwoRecipes_PlansByTheOneThatNeedsNoStarterWonFromAGoal`
- `Bot_DoesNotThrowAwayADiscovery_WhenForcedToIgnite`
- `InformedPlayer_Over40Seeds_WinsMostSeeds`
- `InformedPlayer_Over40Seeds_RarelyFiresAFiveItemCombo`
