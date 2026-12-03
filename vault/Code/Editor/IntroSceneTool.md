---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/IntroSceneTool.cs
tags: [code/editor, kind/class]
aliases: []
---

# IntroSceneTool

`public static class IntroSceneTool`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/IntroSceneTool.cs:15-74`

> Adds the intro's two frame renderers and its three text-band labels to the Story Cutscene of Main.unity and sets the new intro numbers (the scene stays the source of truth; this edits it once). Idempotent: stops when the frames exist. Batch: -executeMethod Athanor.EditorTools.IntroSceneTool.Run

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static void Run()` | 22 |  |

## Uses
[[Label]], [[SimpleCutscene]]
