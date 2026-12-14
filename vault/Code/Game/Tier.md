---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs
tags: [code/game, kind/struct]
aliases: []
---

# Tier

`public struct Tier`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs:82-91` · Nested in [[IgniteSequence]]

> One size of reaction. Seconds are at pace 1; shake is in pixels and dies away at shakeFade pixels a second.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public float charge, hold` | 85 | How long the neighbours are pulled in, and how long everything stands still before the burst. |
| field | `public float shake, flash` | 86 |  |
| field | `public float dim, heat` | 88 | How dark the room gets while it charges (0..1) and how much the candles flare. |
| field | `public int sparks` | 90 | The burst's sparks and their speed, and the lights that fly into the potency bar. |

## Used by
[[Beat]]
