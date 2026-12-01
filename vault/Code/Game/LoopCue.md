---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/SoundPlan.cs
tags: [code/game, kind/struct]
aliases: []
---

# LoopCue

`public readonly struct LoopCue`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/SoundPlan.cs:7-21`

> What one loop layer (music or bed) should do: which track, how loud (before the volume setting), fade length.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public readonly string Track` | 10 | Track id, or null for silence. |
| field | `public readonly float Level` | 12 | 0..1, multiplied by the volume setting at play time. |
| field | `public readonly float Fade` | 14 | Seconds to fade to this cue. |
| ctor | `public LoopCue(string track, float level, float fade)` | 17 | A cue for at , reached over seconds. |
| field | `public static readonly LoopCue None = new LoopCue(null, 0f, 0f)` | 20 | Silence with no fade. |

## Uses
[[Fade]], [[Track]]

## Used by
[[LoopPlayer]], [[SoundPlan]]

## Tested by
[[LoopPlayerTests]], [[SoundPlanTests]]
