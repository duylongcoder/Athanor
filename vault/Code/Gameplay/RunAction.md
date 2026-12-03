---
generated: true
type: code
layer: Gameplay
kind: struct
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/RunSave.cs
tags: [code/gameplay, kind/struct]
aliases: []
---

# RunAction

`public struct RunAction`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/RunSave.cs:12-17`

> One recorded move. a and b are its numbers (hand index and tile, option index, cheat), id its content id or the dealt ids.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public RunActionKind kind` | 14 |  |
| field | `public int a, b` | 15 |  |
| field | `public string id` | 16 |  |

## Uses
[[RunActionKind]]

## Used by
[[RunSave]], [[RunSaveData]], [[RunState]]

## Tested by
[[RunSaveTests]]
