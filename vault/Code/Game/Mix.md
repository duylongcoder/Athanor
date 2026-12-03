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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Sfx.cs:30-38`

> The volume curve shared by sound effects, beds and music.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static float Gain(int volume)` | 33 | Linear gain for a 0..10 volume setting: (v/10) squared, the setting clamped first. |

## Used by
[[LoopPlayer]], [[Sfx]]

## Tested by
[[SfxTests]]
