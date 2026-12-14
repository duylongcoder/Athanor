---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/RunOverView.cs
tags: [code/game, kind/class]
aliases: []
---

# RunOverView

`public sealed class RunOverView` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/RunOverView.cs:10-179`

> The summary at the end of a run: planted (with the chapters just read), out of trials, or the seed cracked.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public bool Again` | 13 | True when the player chose to start another run rather than return to the title. |
| field | `public event System.Action GoalsClicked` | 15 | The line about goals was clicked: show the Goals page over this one. |
| property | `public struct Timing` | 19 | How the dialog comes in: fade and slide duration, the shade's alpha, where the body slides from. |
| property | `sealed class Chapter` | 33 | Letters of goal names that fit on one line before VIEW GOALS. One chapter drawn by the planting: its number, whether it is new, its rarity, its text. |
| property | `public struct Rows` | 39 | The four lines of numbers (art px from the dialog's top-left corner, y down): one column on a loss; two, closer together, over the chapters of a planting. |
| method | `public void Bind()` | 44 | Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab. |
| method | `public void Pick(bool again)` | 68 | Closes the summary with the given choice (also used by scripted play). |
| property | `public Label DepthName` | 71 | The depth row's name label (the first row). |
| property | `public Label DepthValue` | 73 | The depth row's value label (right-aligned, empty on a won run). |
| method | `public void ShowDepth(bool won, int depth, int finalDepth)` | 79 | Sets the depth row: "Depth reached n of 5" on a lost run, one line "Planted at depth n" on a won run (owner, phase-5-prep 2026-11-16: a win can come before depth 5). The view is reused between runs, so both paths set the name's key again. |
| method | `public void ShowCode(string code)` | 88 | Shows the run's code (SeedCode) in the dialog, so the run can be shared; null shows none (tutorial, sandbox). |
| method | `public void ShowChapters(System.Collections.Generic.IReadOnlyList<ChapterDraw> drawn, int bestDepth)` | 106 | The chapters a planting drew, and the deepest this seed was ever planted. |
| method | `public static string EndingSeed(string madeSeed, ContentDb db)` | 129 | The seed a win made, for the ending and this screen: the one the run recorded (Burning, Keeping, Flowing), else the content's ultimate (a fixture win). |
| method | `public static string ReactionsText(Journal journal, ContentDb db)` | 132 | The "reactions found of total" value, counted like the Journal (no WorldSeed recipes). |
| method | `public IEnumerator Show(bool won, RunState run, Journal journal, ContentDb db, Profile profile, System.Collections.Generic.IReadOnlyList<GoalReward> g` | 134 |  |

## Uses
[[Art]], [[ChapterDraw]], [[Clickable]], [[ContentDb]], [[Fade]], [[GoalReward]], [[Journal]], [[JournalPages]], [[KitChip]], [[KitPart]], [[Label]], [[Loc]], [[Motion]], [[Palette]], [[Profile]], [[Px]], [[RunState]], [[UiButton]], [[WallNiche]], [[Wording]]

## Used by
[[ChoicePrefabTool]], [[ChoiceShots]], [[GameManager]], [[GoldenShots]]

## Tested by
[[JournalSeedPageTests]], [[LayoutPinTests]], [[PrefabBakeTests]], [[RunOverDepthTests]]
