---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/SfxPlayer.cs
tags: [code/game, kind/struct]
aliases: []
---

# SfxCueData

`public struct SfxCueData`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/SfxPlayer.cs:9-23`

> One row of the cue table: the clip and its runtime values (baked from tools/sound/cues.json).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public string id` | 12 | The cue id (Cue). |
| field | `public AudioClip clip` | 14 | The clip, Audio/Sfx/<id>.wav. |
| field | `public float volume` | 16 | Relative loudness 0..1 (every clip has the same peak). |
| field | `public float pitchJitter` | 18 | Random pitch spread, plus or minus this fraction. |
| field | `public float minGap` | 20 | Seconds before the same cue may play again. |
| field | `public int priority` | 22 | Higher is stolen last when all voices are busy. |

## Used by
[[SfxLibraryBuilder]], [[SfxPlayer]]

## Tested by
[[SfxBakeTests]], [[SfxPlayerTests]]
