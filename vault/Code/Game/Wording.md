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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Wording.cs:8-184`

> The words and colours the Phase 3 screens share: rarities, aspects, event effects and goal rewards.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static Color RarityColor(string rarity)` | 10 |  |
| method | `public static Color RarityTone(string rarity)` | 24 | The dark tone of a rarity: the catalyst strip, the tooltip's tier word and the Journal page's tier word (SPEC 22). |
| method | `public static string RarityWord(string rarity)` | 38 | The tier word as the strip, tooltip and Journal show it: "RARE" / "HIẾM". |
| method | `public static Color AspectColor(string effect)` | 41 | The colour of an aspect's marker on its tile and of its link. |
| property | `public static Color Warm` | 61 |  |
| method | `public static string AspectRule(AspectInstance a, bool cost = true)` | 64 | An aspect's rule, with the kind an attuned tile drew written in. cost: false leaves the trade-off's price out. |
| method | `public static string AspectCost(AspectInstance a)` | 86 | "COST: this tile is shut for the run.", or null for an aspect that costs nothing. |
| method | `public static string Effect(EffectData fx, ContentDb db, bool brief = false)` | 94 | A few words for one event effect, as it is shown under an option before it is taken. |
| method | `public static string OptionSummary(EventOption o, ContentDb db)` | 127 | What an option costs and what it may give: "give up a discovery: +1 trial", "50% +1 trial / 50% lose a card". |
| method | `public static string GoalText(GoalData g)` | 146 | A goal's text in this language. |
| method | `public static string OptionLabel(EventData e, EventOption o)` | 149 | The label of an event option in this language. |
| method | `public static string OutcomeText(EventData e, EventOption o, string english)` | 153 | What came of an option, in this language: the outcome the core drew (English text) found among the option's outcomes. |
| method | `public static string NoteText(EventNote note)` | 161 | An event note (a key and its arguments from the core) in this language. |
| method | `public static string RewardLine(GoalData g)` | 168 | "New Rare catalyst": the kind and rarity of a goal's reward, never the item. Short, so it ends before the progress bar. |
| method | `public static string ItemName(ContentDb db, string id)` | 172 | The name of a starting material or catalyst won from a goal. |
| method | `public static string ItemSprite(ContentDb db, string id)` | 181 | The sprite of an item won from a goal: a material's icon, or a catalyst's. |
| method | `public static string Number(long n)` | 183 |  |

## Uses
[[Art]], [[AspectEffects]], [[AspectInstance]], [[ContentDb]], [[EventNote]], [[Kind]], [[Lang]], [[Loc]], [[Ops]], [[Palette]], [[Rarities]]

## Used by
[[BenchView]], [[CatalystChoiceView]], [[EventView]], [[GoalRow]], [[GoalToast]], [[GoalsView]], [[JournalShots]], [[JournalView]], [[KitCard]], [[RarityStars]], [[Tooltip]], [[UiKitShots]]

## Tested by
[[NoteTextTests]], [[PrefabBakeTests]], [[RarityStarsTests]]
