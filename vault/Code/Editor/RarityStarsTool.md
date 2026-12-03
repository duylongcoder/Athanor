---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/RarityStarsTool.cs
tags: [code/editor, kind/class]
aliases: []
---

# RarityStarsTool

`public static class RarityStarsTool`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/RarityStarsTool.cs:11-65`

> Gives every stored RarityStars row in the prefabs the slots up to RarityStars.Max (Epic 4, Legendary 5, Mythic 6 stars, owner 2026-11-28). New slots are copies of slot 0 (same sprite, order, scale) set on the 8 px pitch. Idempotent. Batch: -executeMethod Athanor.EditorTools.RarityStarsTool.Run

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static void Run()` | 20 |  |

## Uses
[[RarityStars]]
