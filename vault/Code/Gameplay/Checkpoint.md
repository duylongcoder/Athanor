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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Checkpoint.cs:17-31`

> Release 2 checkpoints (handover D18): a run that comes down to one of rules.checkpointDepths is kept as a save of where that depth begins, and a later run may start there with the same catalysts, aspects and draws (hard rule H7 makes the replay exact).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static bool JustReached(RunState run, ContentDb db)` | 20 | The run has just come down to a checkpoint depth: its last move was the catalyst choice that led there. |
| method | `public static bool Replaces(int depth, int keptDepth)` | 27 | Whether a checkpoint at this depth takes the place of the kept one (none kept: keptDepth 0): the deepest stays, a tie goes to the newer. |
| method | `public static CheckpointData Capture(RunState run)` | 30 | The checkpoint of this run as it stands now. |

## Uses
[[CheckpointData]], [[ContentDb]], [[RunActionKind]], [[RunSave]], [[RunState]]

## Used by
[[GameManager]], [[TitleChoice]]

## Tested by
[[CheckpointTests]]
