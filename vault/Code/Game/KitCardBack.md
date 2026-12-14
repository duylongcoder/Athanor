---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/Kit/KitCardBack.cs
tags: [code/game, kind/class]
aliases: []
---

# KitCardBack

`public sealed class KitCardBack` : `KitTouch`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/Kit/KitCardBack.cs:6-26`

> The back of a choice card: the sealed one, with its seal, name, promise and warning.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public void Show(string title, string promiseText, string warningText)` | 14 | Writes the back. Call it again when the language changes. |
| method | `public override void Layout()` | 17 | The warning goes down by a row for every line the promise takes past the first. |
| method | `protected override void Look()` | 25 |  |

## Uses
[[KitTouch]], [[Label]]

## Used by
[[CatalystChoiceView]], [[UiKit]], [[UiKitBuilder]], [[UiKitShots]]
