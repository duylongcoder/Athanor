---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/Content/GameRules.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# GameRules

`public sealed class GameRules` : `ScriptableObject`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Content/GameRules.cs:27-69`

> The run's tuning numbers (was the "rules" block of the content assets) and the depth table.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public RarityFloorRow[] rarityFloor = new RarityFloorRow[0]` | 50 |  |
| field | `public int[] rarityWeights = new int[0]` | 59 |  |
| method | `public RulesData ToData()` | 62 | The plain rules block, with its own copies of the arrays. |

## Uses
[[MaterialDefinition]], [[RarityFloorRow]], [[RulesData]], [[Tooltip]]

## Used by
[[ContentDatabase]]

## Tested by
[[ContentDatabaseTests]]
