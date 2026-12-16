---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/WindowSetupTool.cs
tags: [code/editor, kind/class]
aliases: []
---

# WindowSetupTool

`public static class WindowSetupTool`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/WindowSetupTool.cs:14-42`

> Sets Main.unity up for the window scenes drawn in code: gives the room's mood its dust, puts the glow behind the pane and removes the sprites of the old window effects (motes, drips, the point) around the window's glow. Finds everything by component; idempotent. Batch: -executeMethod Athanor.EditorTools.WindowSetupTool.Run

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static void Run()` | 19 |  |

## Uses
[[DepthLayer]], [[DepthMood]], [[Dust]], [[WindowView]]
