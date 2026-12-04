---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/TitleView.cs
tags: [code/game, kind/struct]
aliases: []
---

# TitleView.Layout

`public struct TitleView.Layout`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/TitleView.cs:64-79` · Nested in [[TitleView]]

> The title's positions and colours (art px, y down), stored in Title.prefab.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public float centerX, logoY, logoRise, outlineSpread` | 67 | The screen's centre line, the logo's rest height and how far it rises from, and how far the four outline copies sit from it. |
| field | `public float progressY, progressYVi, creditY, creditYVi` | 69 | The line under the buttons and the credit line, English and Vietnamese (the 12 px rows leave 2 px at the 360 px edge). |
| field | `public Color resetRest, resetOver, cellRest, cellOver` | 71 | The erase link's colour at rest and pointed at; the settings cells' fill at rest and pointed at, and how far the fill is inset. |
| field | `public float pitch, firstRow, dividerX, dividerW, dividerH, dividerY, resetY` | 73 | The settings rows: pitch and first row's drop, the lower divider's left, width and height and its drop, the erase link's drop. |
| field | `public float labelX, labelDy, valueDy, valueDx, boxInset, boxSize, fillInset, fillSize` | 75 | Inside a row: label left, label and value drops, value left, check box inset and size, its fill's inset and size. |
| field | `public float viewX, viewY, viewW, viewH, barX, barW, barMin, wheelStep, dragSlop, numberDx, pipStep` | 78 | The scroll viewport (left and top from the panel, width, height), the bar's left from the panel and its width, the thumb's least height, the wheel step, the drag slop (all art px), a volume number's centre from the cell's left, and the pips' pitch. |
