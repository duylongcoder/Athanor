---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/Kit/KitGauge.cs
tags: [code/game, kind/class]
aliases: []
---

# KitGauge

`public sealed class KitGauge` : `KitPart`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/Kit/KitGauge.cs:6-31`

> A bar that fills from the left in whole pixels and changes colour when it is full.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public float Value` | 14 | How full it is, 0 to 1. Move it with Motion.Custom(gauge, from, to, seconds, (g, v) => g.Value = v). |
| property | `public int FillEnd` | 17 | Where the fill ends, in pixels from the part's left edge: the place for a spark. |
| method | `public void Paint(Color color)` | 20 | One colour for the fill, full or not (a goal's rarity). |
| method | `public override void Layout()` | 22 |  |

## Uses
[[KitPart]]

## Used by
[[GoalRow]], [[HudView]], [[UiKit]], [[UiKitBuilder]], [[UiKitShots]]
