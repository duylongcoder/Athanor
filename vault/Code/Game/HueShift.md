---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Cutscene/Windows/HueShift.cs
tags: [code/game, kind/struct]
aliases: []
---

# HueShift

`public readonly struct HueShift`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Cutscene/Windows/HueShift.cs:6-25`

> Turns colours around the colour wheel and keeps their brightness: the CSS hue-rotate the mock gives depths 26 to 50.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public readonly bool On` | 9 | False for a turn of 0: nothing to do. |
| ctor | `public HueShift(float degrees)` | 12 |  |
| method | `public Color32 Apply(Color32 p)` | 21 |  |

## Uses
[[Channel]]

## Used by
[[DepthLook]], [[WindowCanvas]], [[WindowView]]

## Tested by
[[WindowScenesTests]]
