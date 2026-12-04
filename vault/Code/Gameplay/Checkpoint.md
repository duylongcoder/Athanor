---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/Checkpoint.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# Checkpoint

`public static class Checkpoint`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Checkpoint.cs:19-29`

> Release 2 checkpoints (handover D18): a run that comes down to one of rules.checkpointDepths is kept as a save of where that depth begins, and a later run may start there with the same catalysts, aspects and draws (hard rule H7 makes the replay exact).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static bool JustReached(RunState run, ContentDb db)` | 22 | Always false: the rules keep no checkpoint depths any more (rules.checkpointDepths is gone). |
| method | `public static bool Replaces(int depth, int keptDepth)` | 25 | Whether a checkpoint at this depth takes the place of the kept one (none kept: keptDepth 0): the deepest stays, a tie goes to the newer. |
| method | `public static CheckpointData Capture(RunState run)` | 28 | The checkpoint of this run as it stands now. |

## Uses
[[CheckpointData]], [[ContentDb]], [[RunSave]], [[RunState]]

## Used by
[[GameManager]], [[TitleChoice]]
