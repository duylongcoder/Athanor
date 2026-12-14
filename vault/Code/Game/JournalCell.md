---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/JournalCell.cs
tags: [code/game, kind/class]
aliases: []
---

# JournalCell

`public sealed class JournalCell` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/JournalCell.cs:8-26`

> A material's picture that opens its page: a cell of the journal's grid, or one picture of a recipe (no face until pointed at, no band).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public SpriteRenderer face, band, icon` | 10 |  |
| field | `public Clickable click` | 11 |  |
| method | `public void Show(string id, bool known, Color silhouette, Color rarity)` | 15 | Shows a material: its picture (a silhouette until it is found) and, under it, its rarity's colour (clear: no band). |
| method | `public void Point(bool on)` | 25 | Lights the cell while the pointer is on it. |

## Uses
[[Art]], [[Clickable]]

## Used by
[[JournalPrefabTool]], [[JournalRow]], [[JournalView]], [[TutorialManager]], [[TutorialRect]], [[TutorialRegion]]

## Tested by
[[JournalGridTests]], [[PrefabBakeTests]]
