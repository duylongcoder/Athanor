---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Cutscene/Windows/WindowScenes.Lower.cs
tags: [code/game, kind/class]
aliases: []
---

# WindowScenes

`public static partial class WindowScenes`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Cutscene/Windows/WindowScenes.Lower.cs:7-303` (+ partial: `Athanor/Assets/Scripts/Game/Cutscene/Windows/WindowScenes.Upper.cs:7`, `Athanor/Assets/Scripts/Game/Cutscene/Windows/WindowScenes.cs:7`)

> The 25 scenes of the workshop window, one per depth name of depths 1 to 25 (DepthLook.Scene maps the deeper ones), ported line by line from the approved mock (SecondBrain, visual-2026-12/windows.js). Each moves all the time and has one rare event.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public delegate void Frame(WindowCanvas c, double t, double e)` | 10 | Draws one frame: t is the clock in seconds, e the seconds since the rare event began. |
| property | `public static readonly Scene[] All =` | 21 | Scene 1 is at index 0. |

## Uses
[[WindowCanvas]]

## Used by
[[DepthLook]], [[WindowView]]

## Tested by
[[WindowScenesTests]]
