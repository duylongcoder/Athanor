---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/TitleView.cs
tags: [code/game, kind/class]
aliases: []
---

# TitleView

`public sealed class TitleView` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/TitleView.cs:13-147`

> The title, over the living workshop (GameManager puts the deepest depth reached in the window). One red button, Begin; the journal and the goals tell their progress; the run of the week is a note pinned to the wall. Runs after PointerInput, so a press and a release are seen in their own frame.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public bool BeginPressed` | 15 |  |
| property | `public bool HowToPressed` | 17 | How to play, Watch intro or the run of the week was pressed (GameManager reads them while the title waits). |
| property | `public bool IntroPressed` | 18 |  |
| property | `public bool WeeklyPressed` | 19 |  |
| method | `public void ClearBegin()` | 21 | Forgets a Begin that was answered by the skip question. |
| method | `public void RequestBegin()` | 23 | Presses Begin as a click would (PlayMode tests). |
| field | `public event Action JournalClicked, GoalsClicked, ResetConfirmed, SettingsChanged` | 24 |  |
| property | `public bool Asking` | 26 | The settings or the "skip the tutorial?" question is up: the buttons under it do nothing. |
| method | `public void Bind(Settings playerSettings, FxRefs effects)` | 58 | Takes the player's settings (the settings screen edits them) and hooks every click. GameManager calls it once at start. |
| method | `public void AskSkip(Action<bool> answer)` | 92 | Asks "Skip the tutorial?"; answer(true) = play it, answer(false) = skip. |
| method | `public void ShowWeekly(bool offered)` | 97 | Pins the run of the week to the wall, or takes it down (a player who has not finished the tutorial is not offered it). |
| method | `public void Open(int known, int total, int goalsDone, int goalCount, int playerLevel = 1, int deepestDepth = 0, Func<string> depthName = null)` | 100 | Shows the title. The arguments are those of Progress. |
| method | `public void Progress(int known, int total, int goalsDone, int goalCount, int playerLevel = 1, int deepestDepth = 0, Func<string> depthName = null)` | 111 | How much of the journal and of the goals is done (on their buttons), the player's level and the deepest depth reached (0: none yet) with its name. |
| method | `public void Close()` | 128 |  |

## Uses
[[Anim]], [[Cue]], [[FxRefs]], [[KitLink]], [[KitRow]], [[Label]], [[Loc]], [[Px]], [[Settings]], [[SettingsView]], [[Sparks]], [[UiButton]]

## Used by
[[FontSwapTool]], [[FxShots]], [[GameManager]], [[GoldenShots]], [[MenuPrefabTool]], [[MenuShots]]

## Tested by
[[LayoutPinTests]], [[PrefabBakeTests]], [[TitleWeeklyTests]]
