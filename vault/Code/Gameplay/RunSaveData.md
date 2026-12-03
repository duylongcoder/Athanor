---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/RunSave.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# RunSaveData

`public class RunSaveData`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/RunSave.cs:24-35`

> A run put down to be picked up later: its seed, its options, the journal as the run found it, and every move made. Plain fields only, so the Game layer can store it as JSON.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int version = RunSave.Version` | 26 |  |
| field | `public int seed` | 27 |  |
| field | `public bool aspects, events` | 28 |  |
| field | `public int quietBefore, pouchMode` | 29 |  |
| field | `public string lastLore` | 30 |  |
| field | `public string[] firstOffer = new string[0]` | 31 |  |
| field | `public string[] unlocks = new string[0]` | 32 |  |
| field | `public JournalData journal` | 33 |  |
| field | `public RunAction[] actions = new RunAction[0]` | 34 |  |

## Uses
[[RunAction]], [[RunSave]]

## Used by
[[CheckpointData]], [[RunManager]], [[RunSave]], [[Save]]

## Tested by
[[RunSaveStoreTests]], [[RunSaveTests]]
