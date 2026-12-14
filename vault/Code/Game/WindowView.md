---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Cutscene/WindowView.cs
tags: [code/game, kind/class]
aliases: []
---

# WindowView

`public sealed class WindowView` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Cutscene/WindowView.cs:11-123`

> The workshop window: the moving scene of the current depth (WindowScenes), drawn in code into one texture, and the glow it throws around itself. The clock is the game's, so the scene stands still while the game is paused. Nothing allocates per frame.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public void Bind()` | 32 | Remembers the night sky and the pane's flat centre (no pane: the view does nothing). |
| property | `public bool Soft` | 41 | The softened picture (depth effects on) instead of the sharp one (off). |
| property | `public int Picture` | 53 | The scene now showing (1..25), or 0 for the night sky. |
| method | `public void Show(int depth)` | 56 | Shows the scene of a depth. |
| method | `public void ShowNight()` | 71 | Back to the night sky (the title and the middle of a descent). |
| method | `public void PlayEvent()` | 80 | Starts the scene's rare event now. |

## Uses
[[DepthLayer]], [[DepthLook]], [[HueShift]], [[Scene]], [[WindowCanvas]], [[WindowScenes]]

## Used by
[[DepthStage]], [[DepthSwitch]], [[FxShots]], [[GameManager]], [[HierarchyTool]], [[IgniteSequence]], [[MenuShots]], [[WindowSetupTool]]

## Tested by
[[SceneBakeTests]]
