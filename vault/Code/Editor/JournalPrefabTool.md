---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/JournalPrefabTool.cs
tags: [code/editor, kind/class]
aliases: []
---

# JournalPrefabTool

`public static class JournalPrefabTool`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/JournalPrefabTool.cs:12-156`

> Builds the Journal's title band and page buttons in Journal.prefab (the prefab stays the source of truth; this only edits it, once). The band title copies the "Close" label's look, the starter sub-title and the two page buttons copy the page label; the old page-label click goes. Idempotent: it stops when the view already has its buttons. Batch: -executeMethod Athanor.EditorTools.JournalPrefabTool.Run

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static void Rewire()` | 25 | Second pass: the starter sub-title is the grid's own "MATERIALS" header (it reads "STARTERS" over the starters), so the extra copy goes, and the band title sits a little higher to clear the page row. |
| method | `public static void AddSeedsButton()` | 90 | Task 5b: the Seeds / Back button in the top bar (a copy of the Next button: label, 64 x 14 click box), between the reactions count and Close. The view hides it until a seed is planted. Idempotent. Batch: -executeMethod Athanor.EditorTools.JournalPrefabTool.AddSeedsButton |
| method | `public static void Run()` | 111 |  |

## Uses
[[Clickable]], [[FontKind]], [[JournalView]], [[Label]]
