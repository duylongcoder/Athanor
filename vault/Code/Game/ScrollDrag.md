---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/ScrollRows.cs
tags: [code/game, kind/class]
aliases: []
---

# ScrollDrag

`public sealed class ScrollDrag`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/ScrollRows.cs:43-62`

> One press-and-move on a scroll list: the content follows the pointer 1:1 from where it was pressed, and once the pointer is slop art px away on either axis the press is a drag for good (a release then changes nothing).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public bool Held` | 46 |  |
| property | `public bool Dragging` | 48 | True from the move that passed the slop until the next press (a click handler asks it after the release). |
| method | `public void Press(float x, float y, int scroll)` | 51 | A press at art-space (x, y) while the list is at . |
| method | `public int Move(float x, float y, int slop, int max, int current)` | 54 | The pointer is at art-space (x, y): the new scroll (it stays at the press's value until the slop is passed). |
| method | `public void Release()` | 61 |  |

## Uses
[[ScrollRows]]

## Used by
[[TitleView]]

## Tested by
[[ScrollRowsTests]], [[SettingsScrollViewTests]]
