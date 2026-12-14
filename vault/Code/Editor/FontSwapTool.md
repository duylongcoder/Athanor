---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/FontSwapTool.cs
tags: [code/editor, kind/class]
aliases: []
---

# FontSwapTool

`public static class FontSwapTool`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/FontSwapTool.cs:16-119`

> Gives every Label stored in the prefabs and in Main.unity the font, size and bias of its kind (Fonts), then applies Fits. Labels are found by component, so it does not matter how the hierarchy is grouped. A text without a Label stops it: nothing says which font it wants. Idempotent: only what differs is written. Batch: -executeMethod Athanor.EditorTools.FontSwapTool.Run

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static void Run()` | 48 |  |

## Uses
[[CatalystChoiceView]], [[EditorGlobals]], [[EventView]], [[Fonts]], [[HudView]], [[Label]], [[TitleView]], [[Tooltip]]
