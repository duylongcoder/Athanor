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

# RunSave

`public static class RunSave`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/RunSave.cs:43-120`

> Puts a run down and picks it up again by replaying its moves on the same seed (hard rule H7: the same seed and the same moves make the same run). Nothing of the run's inner state is stored, so a save stays small and cannot hold an impossible state.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int Version = 2` | 46 | Shape: bump when RunSaveData or the meaning of a move changes; an older save is then not restored. |
| method | `public static RunSaveData Capture(RunState run)` | 48 |  |
| method | `public static RunState Restore(ContentDb db, RunSaveData save, Journal live, out string why)` | 64 | The run of a save, replayed move by move. Discoveries made from here on go into (the player's journal). Null, with the reason, when the save is of another version or a move no longer fits (the content changed). |

## Uses
[[ContentDb]], [[DevCheat]], [[Journal]], [[RunAction]], [[RunActionKind]], [[RunOptions]], [[RunPhase]], [[RunSaveData]], [[RunState]], [[Unlocks]]

## Used by
[[Checkpoint]], [[GameManager]], [[RunManager]], [[RunSaveData]]

## Tested by
[[CatalystSwapTests]], [[RunSaveStoreTests]], [[RunSaveTests]], [[TimedAspectTests]], [[TimedCatalystTests]]
