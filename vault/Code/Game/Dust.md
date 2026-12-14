---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Bench/Dust.cs
tags: [code/game, kind/class]
aliases: []
---

# Dust

`public sealed class Dust` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Bench/Dust.cs:9-41`

> The air of the room in the colour of the window's scene: motes rising, or ash or drops of water falling. A loop, each mote's position a pure function of time, all of them drawn as one SparkMesh (one renderer) at order 8.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int count = 14` | 11 |  |
| field | `public Material material` | 13 | Not used since the motes became one mesh (it has its own material); kept so the built scene still loads it. |
| field | `public Sprite sprite` | 14 |  |
| field | `public Color tint` | 16 | The motes' colour, and their alpha: base + swing * sin^2 of their own phase. |
| field | `public float alphaBase, alphaSwing` | 17 |  |

## Uses
[[Px]], [[SparkMesh]]

## Used by
[[DepthLook]], [[DepthMood]], [[HudSceneTool]], [[HudShots]], [[WindowSetupTool]]

## Tested by
[[HotPathTests]], [[LayoutPinTests]], [[SceneBakeTests]]
