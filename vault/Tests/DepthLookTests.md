---
generated: true
type: test
file: Athanor/Assets/Tests/EditModeGame/DepthLookTests.cs
tags: [test]
count: 14
---

# DepthLookTests
`Athanor/Assets/Tests/EditModeGame/DepthLookTests.cs` — 14 tests

## Covers
[[DepthLook]], [[WindowView]]

## Tests
- `IntroKey_IsTheDepthsKey`
- `IntroKey_NoneOutsideTheAuthoredDepths`
- `View_EachDepthHasItsOwn`
- `View_DeeperThanFive_KeepsTheLast`
- `View_BelowOne_IsTheFirst`
- `WindowSprite_AnyDepth_NamesTheArtSprite`
- `ShowsRunIntro_OnlyDepthOneOfANormalRun_IsTrue`
- `ThemedWindow_OutsideANormalRun_IsFalse`
- `WindowView_SameSeedAndDepth_SamePicture`
- `WindowView_AnyDepthUpTo120_IsOneToFive`
- `WindowView_OneDepthAcrossSeeds_ShowsAllFivePictures`
- `WindowView_ConsecutiveDepths_MayShowTheSamePicture`
- `WindowView_DifferentSeeds_GiveDifferentTenDepthSequences`
- `WindowView_TutorialAndSandbox_KeepTheNightSky`
