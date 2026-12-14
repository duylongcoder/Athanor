---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/HierarchyTool.cs
tags: [code/editor, kind/class]
aliases: []
---

# HierarchyTool

`public static class HierarchyTool`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/HierarchyTool.cs:20-307`

> Puts every object of Main.unity into named groups nested by function: Systems, World, Screens, Cutscenes, Tutorial, Effects (owner, 2026-12-13). Parts a script refers to are found and named by that field, the others by their old path. Nothing is moved on screen: Run throws, without saving, when a world matrix, layer, active state or sorting order changed. Idempotent. Batch: -executeMethod Athanor.EditorTools.HierarchyTool.Run, and .Report for the tree and the objects outside a group.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static void Run()` | 27 |  |
| method | `public static void Report()` | 42 |  |
| method | `public static void Apply(Scene scene)` | 48 | Groups the open scene in memory; Run saves it. |

## Uses
[[ContentManager]], [[DepthMood]], [[DepthRig]], [[GameManager]], [[Label]], [[ReactionCutscene]], [[Scene]], [[ScreenFx]], [[SimpleCutscene]], [[Sparks]], [[TutorialHole]], [[TutorialManager]], [[TutorialRegion]], [[WindowView]]
