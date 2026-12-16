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

# RiskData

`public class RiskData`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:81-108`

> The numbers of the risk rules (owner 2026-12-12). Every chance is a whole percent, so the editor and the web build roll the very same (H7). The values here are the approved ones; the game reads them from GameRules.asset.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int heatFloor = 10, heatOver = 8` | 84 | Overheat: a reaction is overheated when the heat round its hub is heatOver above what it needs, or above heatFloor when it needs less. |
| field | `public int surgePer = 4, surgeCap = 40, surgeMult = 3` | 86 | Surge: chance per point of heat past the line, its ceiling, and what it multiplies the reaction's score by. |
| field | `public int blastPer = 3, blastCap = 30` | 88 | Blast (the whole Ignite is lost): chance per point of heat past the line, and its ceiling. |
| field | `public int crackEvery = 5` | 91 | Carrying a seed: it is rolled for after every depth that is a multiple of crackEvery. |
| field | `public int crackBase = 5, crackStep = 7, crackCap = 60` | 93 | The first roll's chance to crack, what each later roll adds, and the ceiling. |
| field | `public int carryPercent = 50` | 95 | What each depth the seed was carried adds to every reaction's score. |
| field | `public int ash = 15, sealedLegendaryPer = 2, sealedLegendaryCap = 40` | 98 | The sealed card: the chance of ash, the chance of a Legendary per depth, and its ceiling. |
| field | `public int chapterEvery = 40, chapterMax = 3` | 101 | Ending chapters drawn by planting: one, and one more every chapterEvery depths, up to chapterMax. |
| field | `public int chapterRareCap = 60, chapterLegendaryFrom = 20, chapterLegendaryCap = 20` | 103 | A drawn chapter is rare at 1% a depth up to chapterRareCap, legendary at 1% a depth past chapterLegendaryFrom up to its cap. |
| field | `public int chaptersCommon = 4, chaptersRare = 3, chaptersLegendary = 1` | 105 | Chapters of each seed by rarity, numbered in this order. |
| method | `public RiskData Copy()` | 107 |  |

## Used by
[[ContentDb]], [[GameRules]], [[JournalView]], [[RiskRules]], [[RulesData]], [[RunState]], [[ScoreContext]]

## Tested by
[[RiskRulesTests]]
