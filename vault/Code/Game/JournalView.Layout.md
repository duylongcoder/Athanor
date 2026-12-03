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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/JournalView.cs:29-42` · Nested in [[JournalView]]

> The numbers of the book that are not its grid (art px, y down), stored in Journal.prefab.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public Rect indexRect, recipesRect, hintsRect` | 32 | What the tutorial lights: the page's reactivity line and pips, its recipe lines, the hints under the grid. |
| field | `public float titleTop, titleTopLong` | 34 | The title's top on the page for a short and a long name, the length that counts as long, and its two sizes. |
| field | `public Color hint, unknown` | 36 | Hint ink, and the tint of a silhouette (a material not found yet). |
| field | `public int bandSize, bandSizeVi` | 38 | The Prev/Next buttons as the game's red button is drawn (tools/art/ui.mjs): four tones from the lip up to the highlight, enabled and disabled, and the text colour of each. |
| field | `public int iconSize` | 40 | Side in px of the material icon drawn before each name in a recipe line (even, so it sits on whole pixels; the art is 24 px). |
| field | `public Color[] btnOn, btnOff` | 41 |  |
