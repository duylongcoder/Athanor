---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/SettingsView.cs
tags: [code/game, kind/class]
aliases: []
---

# SettingsView

`public sealed class SettingsView` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/SettingsView.cs:11-237`

> The settings screen (Prefabs/Views/Settings.prefab), the same one over the title and over the pause menu: three volumes, the language, the switches and the "erase progress?" question, all in view. Every click applies at once and raises Changed.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public event Action Changed` | 45 | A setting changed: the owner saves them. |
| field | `public event Action Closed` | 47 | The player closed the screen. |
| field | `public event Action EraseConfirmed` | 49 | The player confirmed "Erase progress?". |
| property | `public bool IsOpen` | 51 |  |
| property | `public bool Standalone` | 54 | The game runs in a window of its own (a standalone build): only there are full screen and quitting the game's business. |
| method | `public void Bind(Settings playerSettings)` | 62 | Takes the player's settings (they are edited in place) and hooks the clicks. |
| method | `public void Open(bool canErase)` | 94 | Shows the screen. canErase: offer to erase the progress (the title only: a run in play still writes to it). |
| method | `public void Back()` | 106 | Esc, or a click outside: leaves the question, else the screen. |
| method | `public void Hide()` | 121 | Takes the screen away without a sound or an event (the menu under it closes). |
| method | `public void Press(Channel channel, int step)` | 135 | A click on a step sets that level; the first step, when it is the level already, turns the sound off. The click is heard at the new effects level. |
| method | `public void Flip(Option option)` | 175 | Turns a switch over. The game reads most of them every frame, so they show at once. |

## Uses
[[Art]], [[Clickable]], [[Cue]], [[Dev]], [[Effects]], [[Haptics]], [[KitLink]], [[KitPart]], [[Label]], [[Loc]], [[Palette]], [[Settings]], [[Sfx]], [[UiButton]]

## Used by
[[MenuPrefabTool]], [[MenuShots]], [[PauseMenu]], [[TitleView]]

## Tested by
[[LayoutPinTests]], [[PauseTests]], [[SettingsViewTests]]
