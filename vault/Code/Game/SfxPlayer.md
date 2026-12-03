---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/SfxPlayer.cs
tags: [code/game, kind/class]
aliases: []
---

# SfxPlayer

`public sealed class SfxPlayer` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/SfxPlayer.cs:29-82`

> Plays the cues Sfx lets through, on a pool of sources. Not affected by Time.timeScale; AudioMute silences it through AudioListener.pause. A cue asked for before the browser allows sound is simply played by the engine later or not at all.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public int Played` | 39 | How many cues got a voice (tests read it instead of listening). |
| method | `public void SetCues(SfxCueData[] table)` | 42 | Replaces the cue table (the builder and tests; the scene serializes cues). |
| method | `public void Handle(string cue, float gain, float pitch)` | 48 | The Sfx.Sink subscriber: find the cue, ask the gate for a voice, play. Unknown cues are ignored. |

## Uses
[[Sfx]], [[SfxCueData]], [[VoiceGate]]

## Used by
[[SfxLibraryBuilder]]

## Tested by
[[SfxBakeTests]], [[SfxPlayerTests]]
