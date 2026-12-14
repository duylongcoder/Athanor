---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/LoopPlayer.cs
tags: [code/game, kind/class]
aliases: []
---

# LoopPlayer

`public sealed class LoopPlayer` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/LoopPlayer.cs:25-114`

> One loop layer (music or bed) on two sources: the active one fades toward the cue's level, the outgoing one toward 0, so a change is always a crossfade. Fades run on the dt it is given (unscaled time in Update), so pausing ducks instead of freezing. Nothing starts before the first gesture (Resume): the browser would refuse it anyway.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public Func<int> Volume` | 30 | The volume setting, 0..10 (Settings.music or Settings.ambience); null counts as 10. |
| property | `public string Track` | 42 | The target track, null when silent. |
| property | `public float Output` | 44 | Sum of both sources' gains right now. |
| property | `public int Plays` | 46 | How many times a source was started (tests read it). |
| property | `public int Applied` | 48 | How many cues were applied (tests read it). |
| method | `public void SetTracks(LoopTrack[] table)` | 51 | Replaces the track table (the builder and tests). |
| method | `public float GainOf(string trackId)` | 54 | Gain of the source playing , 0 when none does. |
| method | `public void Apply(LoopCue cue)` | 57 | Go to a cue: a new track crossfades in over cue.Fade, the same track only changes level, null fades to silence. An unknown id changes nothing. |
| method | `public void Tick(float dt)` | 78 | Move the fades by seconds (the caller passes unscaled time). |
| method | `public void Resume()` | 93 | The first gesture arrived: start the active source if it should be playing. Safe to call every click. |

## Uses
[[Fade]], [[LoopCue]], [[LoopTrack]], [[Mix]], [[Track]]

## Used by
[[SfxLibraryBuilder]], [[SoundDirector]]

## Tested by
[[LoopPlayerTests]], [[SoundBakeTests]]
