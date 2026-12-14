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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Content/GameRules.cs:27-72`

> The run's tuning numbers (was the "rules" block of the content assets) and the depth table.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public RiskData risk = new RiskData()` | 50 |  |
| field | `public RarityFloorRow[] rarityFloor = new RarityFloorRow[0]` | 53 |  |
| field | `public int[] rarityWeights = new int[0]` | 62 |  |
| method | `public RulesData ToData()` | 65 | The plain rules block, with its own copies of the arrays. |

## Uses
[[MaterialDefinition]], [[RarityFloorRow]], [[RiskData]], [[RulesData]], [[Tooltip]]

## Used by
[[ContentDatabase]], [[Reserialize]]

## Tested by
[[ContentDatabaseTests]]
