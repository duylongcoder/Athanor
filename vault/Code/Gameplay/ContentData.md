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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:75-92`

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public RulesData rules` | 77 |  |
| field | `public MaterialData[] materials` | 78 |  |
| field | `public RecipeData[] recipes` | 79 |  |
| field | `public CatalystData[] catalysts` | 80 |  |
| field | `public int[] depthTargets` | 81 |  |
| field | `public float targetGrowth` | 83 | Past the listed targets each depth asks this many times the one before (whole numbers). Needed only when depthTargets lists fewer than depthNames - 1. |
| field | `public string[] depthNames` | 84 |  |
| field | `public string ultimate` | 85 |  |
| field | `public GoalData[] goals` | 86 |  |
| field | `public AspectData[] aspects` | 87 |  |
| field | `public EventData[] events` | 88 |  |
| field | `public int noEventWeight` | 89 |  |
| field | `public int[] rarityWeights` | 91 | Optional draw weights for catalyst offers and event gifts, in the order Common, Uncommon, Rare, Legendary. Missing: all 1 (a uniform draw). |

## Uses
[[RulesData]]

## Used by
[[BalanceReports]], [[ContentAssets]], [[ContentDatabase]], [[ContentDb]], [[Lang]], [[Newcomer]], [[Sim]]

## Tested by
[[CatalystSwapTests]], [[ContentTests]], [[EventCadenceTests]], [[JournalPagesTests]], [[LoreTests]], [[Phase3Tests]], [[RarityFloorTests]], [[RarityTests]], [[RulesTests]], [[RunStateTests]], [[TierThresholdTests]], [[TimedAspectTests]], [[TimedCatalystTests]], [[TutorialTests]]
