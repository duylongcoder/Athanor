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

# RulesData

`public class RulesData`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:41-74`

> The run's tuning numbers, read from the "rules" block of the content assets. Required: ContentDb throws without it.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int handMin, handBase` | 44 | Smallest hand size and the hand size a run starts with. |
| field | `public int trials, trialsFinalDepth` | 46 | Trials per depth, and at the final depth. |
| field | `public int redraws` | 48 | Redraws per run. |
| field | `public int starterCopies` | 50 | Copies of each starter material in the bench deck. |
| field | `public int offerSize` | 52 | Catalyst cards offered after a depth. |
| field | `public int catalystSlots` | 54 | The most catalysts a run holds (hard rule H9); with all held, an offer or a gift is a swap (take one, drop one, or skip). |
| field | `public int rackSize` | 56 | Bench rack slots. |
| field | `public int pouchCards` | 58 | Cards the pouch adds to the hand. |
| field | `public int maxRi` | 60 | Ceiling of a material's Reaction Index on a tile. |
| field | `public int firstReactionMult` | 62 | Multiplier on the first reaction of a trial. |
| field | `public int[] aspectDepths` | 64 | Depths (1-based) at which the run offers an aspect. |
| field | `public int eventEvery` | 67 | Event cadence (owner 2026-12-04): 2 or more, an event comes only at the depths that are a multiple of it, and then always one (noEventWeight does not apply there). 0 or 1: every depth draws against noEventWeight, as before. |
| field | `public long[] potencyByTier` | 69 | Base potency by material tier; index is the tier. |
| field | `public RarityFloorData[] rarityFloor = new RarityFloorData[0]` | 71 | The recipe rarity floor, one row per result rarity; ContentDb refuses a recipe that breaks it. |
| field | `public RiskData risk` | 73 | The risk rules; null: the content has none, and making the ultimate wins at once. |

## Uses
[[RiskData]]

## Used by
[[ContentData]], [[ContentDb]], [[GameRules]]

## Tested by
[[RulesTests]]
