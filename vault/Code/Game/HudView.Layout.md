---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Bench/HudView.cs
tags: [code/game, kind/struct]
aliases: []
---

# HudView.Layout

`public struct HudView.Layout`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Bench/HudView.cs:28-43` · Nested in [[HudView]]

> The HUD's layout numbers (art pixels, y down), stored in Hud.prefab. Everything that never moves has its place in the prefab.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public float potencyRight, potencyGap` | 31 | The potency number ends where the target begins, this far from it; the right edge both end at; the word's right neighbour keeps the same gap. |
| field | `public Vector2 potencyAnchor` | 33 | Where light flying to the potency bar lands. |
| field | `public int noteTopAspects, noteTop, noteHead, noteRow, notePad` | 35 | The depth notes' sheet: its top with and without held aspects, its height without a row, the pitch of a row, what it adds to the longest row's width. |
| field | `public Color pulseColor, tipColor, catalystFrame, aspectFrame` | 37 | The Ignite button's glow, the bar's bright tip and the frame of a held catalyst and aspect. |
| field | `public Vector2 pulseAlpha` | 39 | The Ignite glow's alpha (min, swing), and the share of the target from which the bar's tip pulses. |
| field | `public float nearTarget` | 40 |  |
| field | `public Color potencyColor, metColor, bumpColor` | 42 | The potency number's colour below the target, with it met, and for a moment after points landed. |
