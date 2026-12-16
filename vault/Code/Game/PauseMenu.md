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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/PauseMenu.cs:13-152`

> The in-run pause: Resume, Journal, Settings (SettingsView, the title's own screen) and Leave run, which asks first; on the right, where the run stands and what each catalyst held does. Time.timeScale is 0 from Open until every way out (Resume, Esc, a click outside, Leave, disable, destroy). Its own animation uses nothing that reads scaled time, and it never touches AudioListener (AudioMute owns that).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public event Action QuitConfirmed` | 16 | The player confirmed "Leave run". The owner discards the run; the menu has already restored time. |
| field | `public event Action SettingsChanged` | 18 | A setting changed, so the owner can save it. |
| field | `public event Action JournalClicked` | 20 | The player asked for the journal. The owner opens it, calls StepAside, and Return when it closes. |
| field | `public event Action Opened, Closed` | 22 | Raised when the menu opens and when it closes, so the owner can lock and unlock the bench under it. |
| field | `public Func<bool> CanOpen` | 24 | Whether a pause may open now (the bench is the player's, no cutscene; the tutorial can be paused and left). Null means yes. |
| field | `public Func<bool> CanRead` | 26 | Whether the journal may be read from the pause (not in the tutorial, whose steps wait for it to open). Null means yes. |
| field | `public Func<string> RunCode` | 28 | The run's code (SeedCode), or null to show none (tutorial, sandbox). Asked each time the menu shows. |
| field | `public Func<RunState> Run` | 30 | The run the menu tells about. Asked each time the menu shows; null: the right side stays empty. |
| property | `public bool IsOpen` | 33 | The game is paused: the menu is up, or the settings or the journal opened from it. |
| property | `public bool Confirming` | 34 |  |
| method | `public void Bind(Settings playerSettings)` | 49 | Takes the player's settings and hooks the clicks. GameManager calls it once at start. |
| method | `public bool Open()` | 70 | Opens the menu and stops time. False when a pause is not allowed now or one is already open. |
| method | `public void Close()` | 83 | The player closes the menu (button, click outside, Esc): puts time back and plays ui.back. |
| method | `public void StepAside()` | 97 | Hides the menu, still paused, while the journal is read. |
| method | `public void Return()` | 100 | The journal closed: the menu is back. |
| method | `public void Toggle()` | 103 | Esc: opens the menu, or goes one step back. While the journal is up, Esc is the journal's. |

## Uses
[[Art]], [[Clickable]], [[Cue]], [[KitPart]], [[KitSlot]], [[Label]], [[Loc]], [[Palette]], [[RunState]], [[Settings]], [[SettingsView]], [[Sfx]], [[UiButton]]

## Used by
[[GameManager]], [[GoldenShots]], [[MenuPrefabTool]], [[MenuShots]]

## Tested by
[[PauseTests]], [[PrefabBakeTests]]
