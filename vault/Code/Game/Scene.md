---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Cutscene/Windows/WindowScenes.cs
tags: [code/game, kind/struct]
aliases: []
---

# Scene

`public readonly struct Scene`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Cutscene/Windows/WindowScenes.cs:13-18` · Nested in [[WindowScenes]]

> A scene: the light it throws into the room (0xRRGGBB), the colour of the dust there, and its picture.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public readonly int Tint, Air` | 15 |  |
| field | `public readonly Frame Draw` | 16 |  |
| ctor | `public Scene(int tint, int air, Frame draw)` | 17 |  |

## Used by
[[DepthLook]], [[HierarchyTool]], [[ManagerSceneMigration]], [[SfxLibraryBuilder]], [[WindowView]]

## Tested by
[[DepthLookTests]]
