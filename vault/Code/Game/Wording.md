---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/Wording.cs
tags: [code/game, kind/class]
aliases: []
---

# Wording

`public static class Wording`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Wording.cs:9-211`

> The words and colours the Phase 3 screens share: rarities, aspects, event effects and goal rewards.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static Color RarityColor(string rarity)` | 11 |  |
| method | `public static Color RarityTone(string rarity)` | 25 | The dark tone of a rarity: the catalyst strip, the tooltip's tier word and the Journal page's tier word (SPEC 22). |
| method | `public static string RarityWord(string rarity)` | 39 | The tier word as the strip, tooltip and Journal show it: "RARE" / "HIẾM". |
| method | `public static Color AspectColor(string effect)` | 42 | The colour of an aspect's marker on its tile and of its link. |
| property | `public static Color Warm` | 62 |  |
| method | `public static string AspectRule(AspectInstance a, bool cost = true)` | 65 | An aspect's rule, with the kind an attuned tile drew written in. cost: false leaves the trade-off's price out. |
| method | `public static string AspectCost(AspectInstance a)` | 87 | "COST: this tile is shut for the run.", or null for an aspect that costs nothing. |
| method | `public static string Effect(EffectData fx, ContentDb db, bool brief = false)` | 95 | A few words for one event effect, as it is shown under an option before it is taken. |
| property | `public struct EffectChip` | 121 | One piece of what an option costs or gives: its words, whether it is a good thing, and its chance in percent in a gamble (0: certain). |
| method | `public static List<EffectChip> OptionChips(EventOption o, ContentDb db)` | 124 | An option in pieces: what it costs first, then what it gives; in a gamble every outcome with its chance. |
| method | `public static bool Good(EventNote note, ContentDb db)` | 161 | Whether what an event did helped the player. |
| method | `public static string GoalText(GoalData g)` | 173 | A goal's text in this language. |
| method | `public static string OptionLabel(EventData e, EventOption o)` | 176 | The label of an event option in this language. |
| method | `public static string OutcomeText(EventData e, EventOption o, string english)` | 180 | What came of an option, in this language: the outcome the core drew (English text) found among the option's outcomes. |
| method | `public static string NoteText(EventNote note)` | 188 | An event note (a key and its arguments from the core) in this language. |
| method | `public static string RewardLine(GoalData g)` | 195 | "New Rare catalyst": the kind and rarity of a goal's reward, never the item. Short, so it ends before the progress bar. |
| method | `public static string ItemName(ContentDb db, string id)` | 199 | The name of a starting material or catalyst won from a goal. |
| method | `public static string ItemSprite(ContentDb db, string id)` | 208 | The sprite of an item won from a goal: a material's icon, or a catalyst's. |
| method | `public static string Number(long n)` | 210 |  |

## Uses
[[Art]], [[AspectEffects]], [[AspectInstance]], [[ContentDb]], [[EventNote]], [[Kind]], [[Lang]], [[Loc]], [[Ops]], [[Palette]], [[Rarities]]

## Used by
[[BenchView]], [[CatalystChoiceView]], [[EventView]], [[GoalRow]], [[GoalToast]], [[GoalsView]], [[JournalShots]], [[JournalView]], [[KitCard]], [[RarityStars]], [[RunOverView]], [[Tooltip]], [[UiKitShots]]

## Tested by
[[NoteTextTests]], [[PrefabBakeTests]], [[RarityStarsTests]]
