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

# Fade

`public static class Fade`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/SoundPlan.cs:104-109`

> The fade step used by both loop layers; runs on unscaled time at the call site.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static float Step(float current, float target, float seconds, float dt)` | 107 | Move linearly toward by dt/seconds, never past it; seconds <= 0 snaps. |

## Used by
[[BenchView]], [[CatalystChoiceView]], [[EventView]], [[IgniteSequence]], [[LoopCue]], [[LoopPlayer]], [[Motion]], [[RunOverView]], [[ScreenFx]], [[SeedChoiceView]], [[SimpleCutscene]], [[SoundPlan]], [[TileView]]

## Tested by
[[MotionTests]], [[SoundPlanTests]]
