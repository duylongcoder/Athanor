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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:33-57`

> The run's tuning numbers, read from the "rules" block of the content assets. Required: ContentDb throws without it.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int handMin, handBase` | 36 | Smallest hand size and the hand size a run starts with. |
| field | `public int trials, trialsFinalDepth` | 38 | Trials per depth, and at the final depth. |
| field | `public int redraws` | 40 | Redraws per run. |
| field | `public int starterCopies` | 42 | Copies of each starter material in the bench deck. |
| field | `public int offerSize` | 44 | Catalyst cards offered after a depth. |
| field | `public int rackSize` | 46 | Bench rack slots. |
| field | `public int pouchCards` | 48 | Cards the pouch adds to the hand. |
| field | `public int maxRi` | 50 | Ceiling of a material's Reaction Index on a tile. |
| field | `public int firstReactionMult` | 52 | Multiplier on the first reaction of a trial. |
| field | `public int[] aspectDepths` | 54 | Depths (1-based) at which the run offers an aspect. |
| field | `public long[] potencyByTier` | 56 | Base potency by material tier; index is the tier. |

## Used by
[[ContentData]], [[ContentDb]], [[GameRules]]

## Tested by
[[RulesTests]]
