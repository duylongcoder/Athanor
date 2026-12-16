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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:111-128`

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public RulesData rules` | 113 |  |
| field | `public MaterialData[] materials` | 114 |  |
| field | `public RecipeData[] recipes` | 115 |  |
| field | `public CatalystData[] catalysts` | 116 |  |
| field | `public int[] depthTargets` | 117 |  |
| field | `public float targetGrowth` | 119 | Past the listed targets each depth asks this many times the one before (whole numbers). Needed only when depthTargets lists fewer than depthNames - 1. |
| field | `public string[] depthNames` | 120 |  |
| field | `public string ultimate` | 121 |  |
| field | `public GoalData[] goals` | 122 |  |
| field | `public AspectData[] aspects` | 123 |  |
| field | `public EventData[] events` | 124 |  |
| field | `public int noEventWeight` | 125 |  |
| field | `public int[] rarityWeights` | 127 | Optional draw weights for catalyst offers and event gifts, in the order Common, Uncommon, Rare, Legendary. Missing: all 1 (a uniform draw). |

## Uses
[[RulesData]]

## Used by
[[BalanceReports]], [[ContentAssets]], [[ContentDatabase]], [[ContentDb]], [[Lang]], [[Newcomer]], [[Sim]]

## Tested by
[[CatalystSwapTests]], [[ContentTests]], [[EventCadenceTests]], [[LoreTests]], [[Phase3Tests]], [[RarityFloorTests]], [[RarityTests]], [[RiskRulesTests]], [[RulesTests]], [[RunStateTests]], [[TierThresholdTests]], [[TimedAspectTests]], [[TimedCatalystTests]], [[TutorialTests]]
