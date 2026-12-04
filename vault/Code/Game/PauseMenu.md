---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/PauseMenu.cs
tags: [code/game, kind/class]
aliases: []
---

# PauseMenu

`public sealed class PauseMenu` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/PauseMenu.cs:13-181`

> The in-run pause, two columns: Resume, How to play (greyed: title only) and Quit to title with a confirm on the left; Sound, Music and Vibration (only where the device can) on the right. Time.timeScale is 0 while it is open; it is put back on every way out (Resume, Esc, a click outside, Quit, disable, destroy). Its own animation uses nothing that reads scaled time, and it never touches AudioListener (AudioMute owns that).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public event Action QuitConfirmed` | 16 | The player confirmed "Quit this run?". The owner discards the run; the menu has already restored time. |
| field | `public event Action SettingsChanged` | 18 | Raised when the Sound, Music or Vibration button changes its setting, so the owner can save it. |
| field | `public event Action Opened, Closed` | 20 | Raised when the menu opens and when it closes, so the owner can lock and unlock the bench under it. |
| field | `public Func<bool> CanOpen` | 22 | Whether a pause may open now (the bench is the player's, no cutscene; the tutorial can be paused and left). Null means yes. |
| field | `public Func<string> RunCode` | 24 | The run's code to show under the settings (SeedCode), or null to show none (tutorial, sandbox). Asked each time the menu opens. |
| property | `public bool IsOpen` | 26 |  |
| property | `public bool Confirming` | 27 |  |
| property | `public struct Layout` | 32 | Where the buttons sit (art px, y down): the dialog's top edge, the left column's and the right column's left edge, the tops below the dialog's top (Resume shares Sound's), the hint's centre and top. |
| method | `public void Bind(Settings playerSettings)` | 43 | Takes the player's settings (Vibration writes to them) and hooks the clicks. GameManager calls it once at start. |
| method | `public bool Open()` | 89 | Opens the menu and stops time. False when a pause is not allowed now or one is already open. |
| method | `public void Close()` | 101 | The player closes whatever is up (button, click outside, Esc): puts time back and plays ui.back. |
| method | `public void Toggle()` | 115 | Esc: opens; closes the menu; or backs out of the quit question to the menu. |

## Uses
[[Clickable]], [[Cue]], [[Haptics]], [[Label]], [[Loc]], [[Px]], [[Settings]], [[Sfx]], [[UiButton]]

## Used by
[[GameManager]], [[GoldenShots]], [[SettingsScrollTool]]

## Tested by
[[LayoutPinTests]], [[PauseTests]], [[PrefabBakeTests]]
