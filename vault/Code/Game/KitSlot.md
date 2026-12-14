---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/Kit/KitSlot.cs
tags: [code/game, kind/class]
aliases: []
---

# KitSlot

`public sealed class KitSlot` : `KitTouch`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/Kit/KitSlot.cs:6-26`

> A dark square that holds one icon, with a one-pixel frame in the colour of what it holds (catalysts, aspects, materials).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public void Show(Sprite sprite, Color frameColor, int iconScale = 1)` | 14 | Puts an icon in, framed in a colour (Art.Palette.kit.Rarity(..)). |
| method | `public void Clear()` | 21 | Takes the icon out. |
| method | `public override void Layout()` | 23 |  |
| method | `protected override void Look()` | 25 |  |

## Uses
[[KitTouch]]

## Used by
[[CatalystChoiceView]], [[HudView]], [[PauseMenu]], [[UiKit]], [[UiKitBuilder]]

## Tested by
[[PrefabBakeTests]]
