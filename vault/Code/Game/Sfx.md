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

# Sfx

`public static class Sfx`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Sfx.cs:64-99`

> Pure sound-effect plan, same shape as Haptics: Play decides, Sink receives. The player subscribes through Sink too, so there is one path and tests read it without playing a clip.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public static int Volume = 8` | 69 | The player's SFX setting, 0..10 (from Settings.sfx). |
| field | `public static int Ambience = 6` | 71 | The player's ambience setting, 0..10 (from Settings.ambience): the level of the room's spot sounds, the "amb." cues. |
| field | `public static Action<string, float, float> Sink` | 73 | Receives (cue, gain, pitch) for every cue that passes the plan. |
| method | `public static void ResetStatics()` | 77 | Back to the declared defaults before the first scene (domain reload off). |
| method | `public static float ChainPitch(int chain)` | 80 | Pitch multiplier of the n-th link of a chain: one pentatonic step per link, capped at 16 semitones; a negative chain counts as 0. |
| method | `public static bool Plan(bool muted, int volume)` | 88 | Whether a cue plays at all: not while muted, not at volume 0. |
| method | `public static void Play(string cue, float pitch = 1f)` | 91 | Request a cue. Dropped silently while muted or at volume 0; a cue never waits to play later. |

## Uses
[[AudioMute]], [[Cue]], [[Mix]]

## Used by
[[AmbienceSpots]], [[BenchView]], [[CatalystChoiceView]], [[Channel]], [[EventView]], [[GameManager]], [[GoalsView]], [[IgniteSequence]], [[JournalView]], [[KitTouch]], [[PauseMenu]], [[ReactionCutscene]], [[SeedChoiceView]], [[SettingsView]], [[SfxPlayer]], [[UiButton]]

## Tested by
[[AmbienceSpotsTests]], [[PauseTests]], [[SettingsViewTests]], [[SfxPlayerTests]], [[SfxTests]], [[StaticResetTests]]
