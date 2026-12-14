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

# JournalView.Layout

`public struct JournalView.Layout`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/JournalView.cs:19-28` · Nested in [[JournalView]]

> The numbers of the page that code needs (art px, y down), stored in Journal.prefab by JournalPrefabTool.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int gridX, gridY, pitch, cell` | 22 | The first cell of the grid, the step from cell to cell and a cell's side. |
| field | `public int rowX, rowStep, nameGap, pageRight, oneLine, upperLine, lowerLine` | 25 | Recipe lines: the first picture's centre, the step between pictures, the gap from the result to its name, where the page ends; and from a line's centre to the baseline of one text, or of the name over the heat and of the heat. |
| field | `public Rect indexRect, recipesRect, hintsRect` | 27 | What the tutorial lights: the reactivity line, the recipe lines, the latest hints. |
