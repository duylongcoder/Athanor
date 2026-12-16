---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/Kit/KitRow.cs
tags: [code/game, kind/class]
aliases: []
---

# KitRow

`public sealed class KitRow` : `KitPart`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/Kit/KitRow.cs:6-15`

> A wide wood button with its words on the left and an optional quiet detail on the right ("Journal 17/88", an event's option).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public UiButton Button` | 12 | The button itself: Clicked, Disabled, ClickCue, Text. |
| property | `public Label Detail` | 14 | The quiet text at the right end; empty by default. |

## Uses
[[KitPart]], [[Label]], [[UiButton]]

## Used by
[[TitleView]], [[UiKit]], [[UiKitBuilder]]
