---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/ChoicePrefabTool.cs
tags: [code/editor, kind/class]
aliases: []
---

# ChoicePrefabTool

`public static class ChoicePrefabTool`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/ChoicePrefabTool.cs:16-386`

> Builds the event, the card choice, the seed choice and the run summary from the shared kit, at the numbers of the 2026-12 mock (screens.js eventView, cards, niche). Each prefab keeps its file and its root object, so what Main.unity points at stays; everything under the root is made anew. Idempotent. Batch: -executeMethod Athanor.EditorTools.ChoicePrefabTool.Run

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static void Run()` | 24 |  |

## Uses
[[Align]], [[Art]], [[Bench]], [[CatalystChoiceView]], [[EditorGlobals]], [[EventView]], [[KitColors]], [[Loc]], [[Palette]], [[Px]], [[RunOverView]], [[Save]], [[SeedChoiceView]], [[Spawn]], [[UiKit]], [[WallNiche]]
