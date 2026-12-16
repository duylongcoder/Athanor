---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Depth/DepthMood.cs
tags: [code/game, kind/class]
aliases: []
---

# DepthMood

`public sealed class DepthMood` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Depth/DepthMood.cs:14-72`

> The five depth presets of the HD-2D bench (HD-2D mockup SPEC, "Depth presets", with the URP conversions of "Mapping mockup values to Unity"): ambient light, moonbeam, bloom, vignette and the fog sheets. Deeper depths keep the last. In a run the window's scene colours the ambient light, the beam, the fog and the dust (DepthLook.Light). Depth 0 is today's look (the main scene's single setting).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public Preset[] presets` | 34 | Depth 1..5 (index 0..4), set in Main.unity: ambient, moon and accent of GameManager's old arrays, bloom threshold 1.0 + (bth - 0.80), bloom intensity 1.1 * bin / 0.55, vignette 0.34 * vi / 0.30 (HD-2D SPEC). |
| field | `public int depth` | 36 | The depth showing: 0 is today's look. |
| field | `public Light2D ambient, moon` | 37 |  |
| field | `public Volume volume` | 38 |  |
| field | `public SpriteRenderer backFog, frontFog` | 39 |  |
| field | `public Dust dust` | 41 | The dust in the moonbeam. |
| method | `public void Set(int d, bool window)` | 47 | Shows depth d (0: today's look). window: the window shows the depth's scene and its light fills the room; false keeps the moonlight (the title). |

## Uses
[[DepthLook]], [[Dust]]

## Used by
[[DepthStage]], [[HierarchyTool]], [[WindowSetupTool]]

## Tested by
[[MainDepthTests]]
