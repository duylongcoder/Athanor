---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/AmbienceSpots.cs
tags: [code/game, kind/class]
aliases: []
---

# SpotTimer

`public static class SpotTimer`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/AmbienceSpots.cs:7-11`

> The random wait before a spot sound: min + u x (max - min), u clamped to 0..1.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static float Next(float u, float min, float max)` | 10 | The wait for the draw (0..1) between and seconds. |

## Used by
[[AmbienceSpots]]

## Tested by
[[AmbienceSpotsTests]]
