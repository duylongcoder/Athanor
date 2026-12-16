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

# VoiceGate

`public sealed class VoiceGate`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Sfx.cs:105-141`

> Decides which of a fixed number of voices a cue may use: a free one, else the oldest of the lowest priority when that is no higher than the request; the same cue inside its minimum gap is refused. Allocation-free after warm-up.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| ctor | `public VoiceGate(int maxVoices)` | 113 | A gate with voices (at least 1). |
| method | `public bool TryAcquire(string cue, int priority, float minGap, float now, out int slot)` | 120 | Ask for a voice. True with the voice in ; false (slot -1) when refused. |
| method | `public void Release(int slot)` | 140 | The voice finished (or was cut); it is free again. |

## Used by
[[SfxPlayer]]

## Tested by
[[SfxTests]]
