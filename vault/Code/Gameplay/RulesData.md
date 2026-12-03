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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:33-61`

> The run's tuning numbers, read from the "rules" block of the content assets. Required: ContentDb throws without it.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int handMin, handBase` | 36 | Smallest hand size and the hand size a run starts with. |
| field | `public int trials, trialsFinalDepth` | 38 | Trials per depth, and at the final depth. |
| field | `public int redraws` | 40 | Redraws per run. |
| field | `public int starterCopies` | 42 | Copies of each starter material in the bench deck. |
| field | `public int offerSize` | 44 | Catalyst cards offered after a depth. |
| field | `public int catalystSlots` | 46 | The most catalysts a run holds (hard rule H9); with all held, a cleared depth offers none and a gift gives none. |
| field | `public int rackSize` | 48 | Bench rack slots. |
| field | `public int pouchCards` | 50 | Cards the pouch adds to the hand. |
| field | `public int maxRi` | 52 | Ceiling of a material's Reaction Index on a tile. |
| field | `public int firstReactionMult` | 54 | Multiplier on the first reaction of a trial. |
| field | `public int[] aspectDepths` | 56 | Depths (1-based) at which the run offers an aspect. |
| field | `public int[] checkpointDepths = new int[0]` | 58 | Depths whose start is kept as a checkpoint a later run may begin from (Release 2: 10, 30, 60). |
| field | `public long[] potencyByTier` | 60 | Base potency by material tier; index is the tier. |

## Used by
[[ContentData]], [[ContentDb]], [[GameRules]]

## Tested by
[[RulesTests]]
