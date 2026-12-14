---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/Kit/KitCard.cs
tags: [code/game, kind/class]
aliases: []
---

# KitCard

`public sealed class KitCard` : `KitTouch`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/Kit/KitCard.cs:6-34`

> The face of a choice card: a lit window with the icon, name, what it does, and a strip with the rarity. The frame doubles when pointed at.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public void Show(string title, string text, string rarity, Sprite sprite)` | 14 | Writes the card; rarity is a Rarities name. Call it again when the language changes. |
| method | `public override void Layout()` | 24 | The text starts under the name, however many lines that takes. |
| method | `protected override void Look()` | 33 |  |

## Uses
[[Art]], [[KitTouch]], [[Label]], [[Palette]], [[Wording]]

## Used by
[[UiKit]], [[UiKitBuilder]], [[UiKitShots]]
