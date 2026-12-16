---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/JournalRow.cs
tags: [code/game, kind/class]
aliases: []
---

# JournalRow

`public sealed class JournalRow` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/JournalRow.cs:6-12`

> One line of a material's page: a recipe in pictures (item + item = result, its name, the heat it needs), or a hint in words.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public JournalCell[] cells` | 9 | The pictures (the result is the one after the last item) and the signs between them. |
| field | `public Label[] signs` | 10 |  |
| field | `public Label result, heat, hint` | 11 |  |

## Uses
[[JournalCell]], [[Label]]

## Used by
[[JournalPrefabTool]], [[JournalView]]

## Tested by
[[JournalRecipeIconTests]]
