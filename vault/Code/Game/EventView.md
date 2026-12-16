---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/EventView.cs
tags: [code/game, kind/class]
aliases: []
---

# EventView

`public sealed class EventView` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/EventView.cs:13-180`

> The event at the start of a depth: the niche it was found in, the options that can be taken (each with what it costs in red and may give in green, a gamble with its chances), then what came of the one chosen.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `sealed class Chip` | 20 | A coloured badge and the bright line at its left end. |
| property | `sealed class Row` | 22 |  |
| property | `public struct TypeColor` | 26 | The colour of one event type: its light, its badge. |
| property | `public struct Timing` | 30 | How the dialog comes in and goes: fade and slide durations, the shade's alpha, where the body slides from, the flash after a result with notes, and how the notes come in one after another. |
| property | `public struct Layout` | 33 | Where things stand in the dialog (art px from its top-left corner, y down): the row under the last option and the height of one, a row's words with and without badges, the name's baseline by its size. |
| property | `public struct ChipColors` | 36 | The badges: face, words and edge of a gain, a cost and a chance. |
| method | `public Label OptionLabel(int i)` | 53 | The label of option row i (rows past the event's option count are hidden). |
| property | `public Label Outcome` | 55 | What came of the option taken. |
| property | `public WallNiche Niche` | 57 | The niche beside the words. |
| method | `public void Bind(FxRefs effects)` | 62 | Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab. |
| method | `public IEnumerator Show(RunState run, Action changed)` | 89 | Shows the run's current event, takes the option the player picks and shows what it did. Ends when Continue is pressed. |

## Uses
[[Art]], [[Cue]], [[Dev]], [[Fade]], [[FxRefs]], [[KitChip]], [[KitPart]], [[Label]], [[Lang]], [[Loc]], [[Motion]], [[Palette]], [[RunState]], [[Sfx]], [[UiButton]], [[WallNiche]], [[Wording]]

## Used by
[[ChoicePrefabTool]], [[ChoiceShots]], [[FontSwapTool]], [[GameManager]], [[GoldenShots]]

## Tested by
[[HotPathTests]], [[LayoutPinTests]], [[PrefabBakeTests]]
