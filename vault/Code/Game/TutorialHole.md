---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Tutorial/TutorialHole.cs
tags: [code/game, kind/class]
aliases: []
---

# TutorialHole

`public sealed class TutorialHole` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Tutorial/TutorialHole.cs:10-49`

> One lit window of the tutorial overlay: a SpriteMask that cuts a hole in the dim (the dim draws "visible outside mask"), and the four gold rim pieces round it. TutorialManager keeps a few of these in the scene and opens as many as a step needs.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public TutorialRegion Region` | 22 | The region this hole lights. |
| property | `public Rect FixedRect` | 25 | The fixed rect (art pixels) of a fixed region; ignored for the regions that follow the game. |
| method | `public void Open(Rect r, bool showRim)` | 28 | Lights this rectangle (art space, top-left corner and size) and shows the rim round it when asked. |
| method | `public void Close()` | 40 |  |
| method | `public void SetRimAlpha(float a)` | 43 | The rim's opacity (the pulse); its colour is the one set in the scene. |

## Uses
[[Px]], [[TutorialRegion]]

## Used by
[[HierarchyTool]], [[HudSceneTool]], [[TutorialManager]]

## Tested by
[[LayoutPinTests]], [[SceneBakeTests]]
