---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/ContentData.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# ContentData

`public class ContentData`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:64-81`

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public RulesData rules` | 66 |  |
| field | `public MaterialData[] materials` | 67 |  |
| field | `public RecipeData[] recipes` | 68 |  |
| field | `public CatalystData[] catalysts` | 69 |  |
| field | `public int[] depthTargets` | 70 |  |
| field | `public float targetGrowth` | 72 | Past the listed targets each depth asks this many times the one before (whole numbers). Needed only when depthTargets lists fewer than depthNames - 1. |
| field | `public string[] depthNames` | 73 |  |
| field | `public string ultimate` | 74 |  |
| field | `public GoalData[] goals` | 75 |  |
| field | `public AspectData[] aspects` | 76 |  |
| field | `public EventData[] events` | 77 |  |
| field | `public int noEventWeight` | 78 |  |
| field | `public int[] rarityWeights` | 80 | Optional draw weights for catalyst offers and event gifts, in the order Common, Uncommon, Rare, Legendary. Missing: all 1 (a uniform draw). |

## Uses
[[RulesData]]

## Used by
[[BalanceReports]], [[ContentAssets]], [[ContentDatabase]], [[ContentDb]], [[Lang]], [[Newcomer]], [[Sim]]

## Tested by
[[ContentTests]], [[JournalPagesTests]], [[LoreTests]], [[Phase3Tests]], [[RarityTests]], [[RulesTests]], [[RunStateTests]], [[TierThresholdTests]], [[TutorialTests]]
