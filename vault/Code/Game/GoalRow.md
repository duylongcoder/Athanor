---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/GoalRow.cs
tags: [code/game, kind/class]
aliases: []
---

# GoalRow

`public sealed class GoalRow` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/GoalRow.cs:10-31`

> One line of the Goals page: a box that is ticked when done, the goal, what it gives (a chip naming the kind, or the item once it is won), its count and a thin bar, all in the rarity's colour.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public Label text, count, reward` | 12 |  |
| method | `public void Show(GoalData goal, long progress, bool done, string item, Color color)` | 20 | Writes the line; item is the name of what the goal gave, used only when it is done. |

## Uses
[[Art]], [[KitChip]], [[KitGauge]], [[Label]], [[Loc]], [[Palette]], [[Wording]]

## Used by
[[GoalsView]], [[JournalPrefabTool]], [[JournalShots]]

## Tested by
[[PrefabBakeTests]]
