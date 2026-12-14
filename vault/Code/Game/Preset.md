---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Depth/DepthMood.cs
tags: [code/game, kind/struct]
aliases: []
---

# Preset

`public struct Preset`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Depth/DepthMood.cs:18-31` · Nested in [[DepthMood]]

> One depth's look.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public string label` | 21 | For the inspector only; the player-facing depth names are Lang keys. |
| field | `public Color ambient` | 22 |  |
| field | `public float moon` | 23 |  |
| field | `public Color accent` | 24 |  |
| field | `public float bloomThreshold, bloomIntensity` | 26 | URP Bloom.threshold and Bloom.intensity. |
| field | `public float vignette` | 28 | URP Vignette.intensity. |
| field | `public float backFog, frontFog, fogMix` | 30 | Alpha of the back and the front fog sheet, and how far the fog's white is tinted toward the ambient colour. |

## Used by
[[DepthStage]]
