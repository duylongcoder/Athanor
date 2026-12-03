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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/TitleView.cs:10-471`

> The title, shown over the candlelit workshop. Runs after PointerInput, so a press and a release are seen in their own frame.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public bool BeginPressed` | 13 |  |
| property | `public bool HowToPressed` | 15 | How to play or Watch intro was pressed (GameManager reads them while the title waits). |
| property | `public bool IntroPressed` | 16 |  |
| method | `public void ClearBegin()` | 18 | Forgets a Begin that was answered by the skip question. |
| method | `public void RequestBegin()` | 20 | Presses Begin as a click would (PlayMode tests). |
| field | `public event Action JournalClicked, GoalsClicked, ResetConfirmed, SettingsClosed` | 21 |  |
| property | `public bool Asking` | 23 | The Settings panel or the "erase progress?" question is up: the buttons under it do nothing. |
| method | `public void Bind(Settings playerSettings, FxRefs effects)` | 96 | Takes the player's settings (the title edits them and raises SettingsClosed when the panel closes) and hooks every click. GameManager calls it once at start. |
| method | `public void AskSkip(Action<bool> answer)` | 179 | Asks "Skip the tutorial?"; answer(true) = play it, answer(false) = skip. |
| property | `public struct PanelBox` | 200 | The panel's top-left corner and the value cells' left edge, width and height (art px), stored in Title.prefab. |
| method | `public void StepSfx()` | 353 | One press of the Sound effects row: +1, 10 wraps to 0. Applies at once and clicks at the new level; saved when the panel closes. |
| method | `public void StepMusic()` | 362 | One press of the Music row: +1, 10 wraps to 0. The music player reads Settings.music and fades to it; the click is the sound-effects level. |
| property | `public int Scroll` | 374 | How far the rows are scrolled (0..the most the rows allow). |
| method | `public void ScrollTo(int offset)` | 377 | Scrolls the rows to this offset (clamped), as the wheel or a drag does. |
| method | `public void Open(int known, int total, int goalsDone, int goals)` | 412 |  |
| method | `public void Progress(int known, int total, int goalsDone, int goals)` | 423 | The line under the buttons: how much of the journal and of the goals is done. |
| method | `public void Close()` | 430 |  |

## Uses
[[Anim]], [[Art]], [[Clickable]], [[Cue]], [[Dev]], [[FxRefs]], [[Haptics]], [[Label]], [[Loc]], [[Palette]], [[PointerInput]], [[Px]], [[ScrollDrag]], [[ScrollRows]], [[Settings]], [[Sfx]], [[Sparks]], [[UiButton]]

## Used by
[[GameManager]], [[GoldenShots]], [[SettingsScrollTool]]

## Tested by
[[LayoutPinTests]], [[PrefabBakeTests]], [[SettingsScrollViewTests]], [[SettingsSoundTests]]
