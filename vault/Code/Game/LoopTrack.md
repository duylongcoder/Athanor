---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/LoopPlayer.cs
tags: [code/game, kind/struct]
aliases: []
---

# LoopTrack

`public struct LoopTrack`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/LoopPlayer.cs:8-18`

> One music or bed track: the clip, its loudness relative to the others, and whether it loops (the intro and ending do not).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public string id` | 11 | The track id (Track). |
| field | `public AudioClip clip` | 13 | The clip under Audio/Music or Audio/Ambience. |
| field | `public float volume` | 15 | 0..1, multiplied into the level and the volume setting. |
| field | `public bool loop` | 17 | False for one-shots. |

## Used by
[[LoopPlayer]], [[SfxLibraryBuilder]]

## Tested by
[[LoopPlayerTests]], [[SoundBakeTests]]
