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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/RunSave.cs:13-19`

> One recorded move. a and b are its numbers (hand index and tile, option index, cheat, overheat mode), id its content id or the dealt ids, drop the held catalyst a swap gave up (null: none).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public RunActionKind kind` | 15 |  |
| field | `public int a, b` | 16 |  |
| field | `public string id` | 17 |  |
| field | `public string drop` | 18 |  |

## Uses
[[RunActionKind]]

## Used by
[[RunSave]], [[RunSaveData]], [[RunState]]

## Tested by
[[RunSaveTests]]
