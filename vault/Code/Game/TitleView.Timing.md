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

# TitleView.Timing

`public struct TitleView.Timing`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/TitleView.cs:42-47` · Nested in [[TitleView]]

> The title's motion. The lettering fades in while it comes down by logoDrop; its glow flickers; the table's glow and the rune rings pulse (each base + swing) at pulseSpeed; embers (a second, x range, start height, speeds, colour, seconds, order) rise from the table.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public float fadeIn, subDelay, subFade, logoDrop, logoGlow, logoFlicker, flickerSpeed` | 44 |  |
| field | `public float pulseSpeed, tableGlow, tableSwing, runeGlow, runeSwing` | 45 |  |
| field | `public float emberRate, emberY, emberLife` | 46 |  |
