---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/SoundPlan.cs
tags: [code/game, kind/class]
aliases: []
---

# SoundPlan

`public static class SoundPlan`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/SoundPlan.cs:43-101`

> The music and bed rules (the "Mix rules" table of the sound plan). Pure: state in, LoopCue out.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static int Group(int depth)` | 51 | Which of the five groups of ten depths (1..5) a depth belongs to: each has its own music, bed and spot sounds. |
| method | `public static LoopCue Music(FlowState state, int depth, bool inRun, bool paused, bool cutscene, int introScene = 0)` | 57 | The music for a screen. is the current (on Descent, the new) depth. (1..7, 0 before the first) matters only in the Intro: scene 5 is silent, scene 6 brings the music back. |
| method | `public static LoopCue Bed(FlowState state, int depth, bool inRun, bool paused, bool cutscene)` | 83 | The bed for a screen; only in a run (the Journal and Goals opened from Title have none). |

## Uses
[[Bench]], [[DepthLook]], [[Fade]], [[FlowState]], [[Journal]], [[LoopCue]], [[Track]]

## Used by
[[SoundDirector]]

## Tested by
[[SoundPlanTests]]
