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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:60-75`

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public RulesData rules` | 62 |  |
| field | `public MaterialData[] materials` | 63 |  |
| field | `public RecipeData[] recipes` | 64 |  |
| field | `public CatalystData[] catalysts` | 65 |  |
| field | `public int[] depthTargets` | 66 |  |
| field | `public string[] depthNames` | 67 |  |
| field | `public string ultimate` | 68 |  |
| field | `public GoalData[] goals` | 69 |  |
| field | `public AspectData[] aspects` | 70 |  |
| field | `public EventData[] events` | 71 |  |
| field | `public int noEventWeight` | 72 |  |
| field | `public int[] rarityWeights` | 74 | Optional draw weights for catalyst offers and event gifts, in the order Common, Uncommon, Rare, Legendary. Missing: all 1 (a uniform draw). |

## Uses
[[RulesData]]

## Used by
[[BalanceReports]], [[ContentAssets]], [[ContentDatabase]], [[ContentDb]], [[Lang]], [[Newcomer]], [[Sim]]

## Tested by
[[ContentTests]], [[JournalPagesTests]], [[LoreTests]], [[Phase3Tests]], [[RarityTests]], [[RulesTests]], [[RunStateTests]], [[TierThresholdTests]], [[TutorialTests]]
