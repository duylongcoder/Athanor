---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/JournalView.cs
tags: [code/game, kind/struct]
aliases: []
---

# Colors

`public struct Colors`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/JournalView.cs:33-42` · Nested in [[JournalView]]

> The colours only this screen uses.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public Color silhouette, wellSilhouette, wellUnknown, well` | 36 | The tint of a material not found yet in the grid and in a dark well; that well's colour then, and normally. |
| field | `public Color chipText, kindChip, result, pipOn, pipHot, seedRest, seedOpen` | 37 |  |
| field | `public Color[] kinds` | 39 | Chip text by Kind. |
| field | `public int hotFrom` | 41 | Pips from this one on are hot. |

## Used by
[[Fields]], [[MenuPrefabTool]]
