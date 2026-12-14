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

# Cue

`public static class Cue`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Sfx.cs:8-44`

> Sound-effect cue ids (the cue table in the sound plan). Call sites name a cue by constant, never a clip.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const string UiClick = "ui.click", UiBack = "ui.back", UiToggle = "ui.toggle", UiOpen = "ui.open", BenchPlace = "bench.place", BenchRemove = "b` | 10 |  |
| field | `public const string Surge = "surge", Blast = "blast", TargetMet = "target.met", ScoreTick = "score.tick", SeedCrack = "seed.crack", SeedPlant = "seed.` | 20 | Cues without a clip of their own: several clips played together (Blends), so they cost no download. |
| method | `public static readonly IReadOnlyDictionary<string, (string cue, float gain, float pitch)[]> Blends = new Dictionary<string, (string, float, float)[]>` | 24 | What each of those plays: the clip's cue, its gain and its pitch. |
| property | `public static readonly string[] All =` | 37 | Every cue id with a clip, once each. |

## Uses
[[GoalToast]]

## Used by
[[AmbienceSpots]], [[BenchView]], [[CatalystChoiceView]], [[EventView]], [[GameManager]], [[GoalsView]], [[IgniteSequence]], [[JournalView]], [[KitTouch]], [[PauseMenu]], [[ReactionCutscene]], [[SeedChoiceView]], [[SettingsView]], [[Sfx]], [[SfxLibraryBuilder]], [[TitleView]], [[UiButton]]

## Tested by
[[AmbienceSpotsTests]], [[PauseTests]], [[SfxBakeTests]], [[SfxPlayerTests]], [[SfxTests]]
