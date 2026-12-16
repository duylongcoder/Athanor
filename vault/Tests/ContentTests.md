---
generated: true
type: test
file: Athanor/Assets/Tests/EditMode/ContentTests.cs
tags: [test]
count: 44
---

# ContentTests
`Athanor/Assets/Tests/EditMode/ContentTests.cs` — 44 tests

## Covers
[[Bench]], [[ChainPlanner]], [[ContentData]], [[ContentDb]], [[JournalPages]], [[Ops]], [[Profile]], [[Rarities]]

## Tests
- `Starters_InTheLoadedContent_Number13With8OfThemOpen`
- `Kinds_AcrossAllMaterials_Number7AndEachIsUsed`
- `Discoveries_43FromPhase2_24FromPhase3`
- `EveryMaterialFitsTheJournalGrid`
- `ComboRecipes_ByItemCount_FallInTheExpectedRanges`
- `Ultimate_TracedBackThroughRecipes_IsReachableViaAtLeastOneCombo`
- `EveryDiscovery_ExceptKnownDeadEnds_IsUsedOrIsAWorldSeed`
- `Catalysts_InTheLoadedContent_Number34With17OfThemOpen`
- `DepthTargets_InTheLoadedContent_Are300To19893ThenGrowByTenPercentToTheLastDepth`
- `Events_EveryDepthOfTheRun_HasAnEventWithAnEffectThatCanCome`
- `DepthNames_InTheLoadedContent_AreOnePerDepthAndAllDifferent`
- `Profile_FromTheHundredDepthGame_KeepsItsDeepestDepth`
- `EveryRecipe_InTheLoadedContent_UsesItemsForm`
- `EveryRecipe_CanFire_WithStartersForCompany`
- `RequiredTotals_Bite_FromTierTwoUp`
- `Company_ForARecipeAskingMoreThanItsOwnHeat_IsWhatItLacksOnItsOwn`
- `Constructor_Throws_WhenNoCompanyCouldEverBeEnough`
- `BasePotency_ForAllTiers_MatchesTheTable`
- `TryReact_WithThePairInEitherOrder_GivesTheSameResult`
- `TryReact_False_ForUnknownPair`
- `EveryRecipe_ResultTier_IsAboveEveryInputTier`
- `EveryWorldSeed_AndItsRecipes_IsTier12AboveEveryInput`
- `EveryMaterial_FollowingRecipesFromStarters_IsReachable`
- `EveryStarter_CountingPartners_HasAtLeast3`
- `Constructor_Throws_OnUnknownMaterialInRecipe`
- `Constructor_Throws_OnDuplicatePair`
- `Recipe_ThreeItems_LookedUpUnordered`
- `Legacy_AB_Recipe_FoldedIntoItems`
- `RecipesContaining_AnItemInSeveralRecipes_ListsLargestFirst`
- `Reactivity_OfAnItemAndAThreeItemCombo_GivesItemAndTotalValues`
- `PartnersOf_AnItemInCombos_CoversComboMembers`
- `Constructor_Throws_On6Items`
- `Constructor_Throws_On1Item`
- `Constructor_Throws_OnThreeCopies`
- `Constructor_Allows_TwoCopies`
- `Constructor_Throws_OnDuplicateItemSet`
- `Constructor_Throws_OnReactivityMissingOrOutOf1To10`
- `Constructor_Throws_OnNegativeMinReactivity`
- `Reactivity_OfMaterialsInEachRarity_HasBothLowAndHighValues`
- `Reactivity_OfBestStarterAndWorstTier4_IsNotMonotonicInTier`
- `ComboKey_IsOrderIndependent`
- `PairKey_IsOrderIndependent`
- `EventTexts_OfEveryEvent_FitTheEventWindow`
- `LoreEvents_DoNothing_AndTellTheStoryInOrder`
