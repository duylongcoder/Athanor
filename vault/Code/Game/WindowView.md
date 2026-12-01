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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Cutscene/WindowView.cs:12-242`

> The workshop window shows what the current depth "sees" and plays one tiny looping effect (docs/ATHANOR.md §8): 1 dust motes up a shaft, 2 drips down the glass, 3 a breathing amber glow, 4 roots creeping a row at a time, 5 a faint gold point that flickers. Effects are a fixed set of sprites moved from Time.time, so they stop with the pause and allocate nothing per frame.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public void Bind()` | 69 | Remembers the night sky and the pane's flat centre; the pane and the effect sprites are serialized (no pane: the view does nothing). |
| property | `public bool Soft` | 78 | The pre-blurred window pictures (depth effects on) instead of the sharp ones (off). Redraws the pane. |
| property | `public int Picture` | 91 | The picture now showing (1..5), or 0 for the night sky. |
| method | `public void Show(int picture)` | 94 | Swaps the picture and starts its effect; is 1..5, chosen by DepthLook.WindowView. |
| method | `public void ShowNight()` | 108 | Back to the original night sky with no effect (title screen, first-run tutorial, How to play). |

## Uses
[[Art]], [[DepthLayer]], [[DepthLook]], [[Dust]], [[Px]]

## Used by
[[DepthLook]], [[DepthMood]], [[DepthStage]], [[DepthSwitch]], [[GameManager]]

## Tested by
[[DepthLookTests]], [[LayoutPinTests]], [[SceneBakeTests]]
