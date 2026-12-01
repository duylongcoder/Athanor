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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Sfx.cs:8-27`

> Sound-effect cue ids (the cue table in the sound plan). Call sites name a cue by constant, never a clip.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const string UiClick = "ui.click", UiBack = "ui.back", UiToggle = "ui.toggle", UiOpen = "ui.open", BenchPlace = "bench.place", BenchRemove = "b` | 10 |  |
| property | `public static readonly string[] All =` | 20 | Every cue id, once each. |

## Uses
[[GoalToast]]

## Used by
[[AmbienceSpots]], [[BenchView]], [[CatalystChoiceView]], [[EventView]], [[GameManager]], [[GoalsView]], [[IgniteSequence]], [[JournalView]], [[PauseMenu]], [[ReactionCutscene]], [[SfxLibraryBuilder]], [[TitleView]], [[UiButton]]

## Tested by
[[AmbienceSpotsTests]], [[PauseTests]], [[SettingsSoundTests]], [[SfxBakeTests]], [[SfxPlayerTests]], [[SfxTests]]
