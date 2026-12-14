---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/Sfx.cs
tags: [code/game, kind/class]
aliases: []
---

# Mix

`public static class Mix`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Sfx.cs:47-58`

> The volume curves: one for sound effects, one for beds and music.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static float Gain(int volume)` | 50 | Linear gain for a 0..10 volume setting: (v/10) squared, the setting clamped first. |
| method | `public static float LoopGain(int volume)` | 57 | Linear gain of the loops (music, beds) and the room's spot sounds: v/10, so the default settings leave the quiet tracks loud enough to hear. |

## Used by
[[LoopPlayer]], [[Sfx]]

## Tested by
[[SfxTests]]
