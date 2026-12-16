---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/UiButton.cs
tags: [code/game, kind/class]
aliases: []
---

# UiButton

`public sealed class UiButton` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/UiButton.cs:7-84`

> A button with a label: brightens under the pointer, sinks when pressed. Without a Skin it is the 120x26 red one.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int W = 120, H = 26` | 9 |  |
| property | `public string ClickCue` | 38 | The cue a click plays (null or empty: none, when the handler's own action already has one). |
| field | `public event Action Clicked` | 40 | Raised on a click while the button is enabled. |
| field | `public event Action<bool> Hovered` | 42 | Raised with true when the pointer comes onto the button and false when it leaves, disabled or not (tooltips). |
| property | `public Label Text` | 44 | The button's label, for text that carries an argument. |
| property | `public bool Disabled` | 46 | A greyed button: no hover, no press, and a click does nothing. |
| method | `public void Bind()` | 51 | Hooks this button's Clickable to it. Safe to call more than once: it assigns, it does not add. |
| method | `public void Tick(float deltaTime)` | 66 | One frame of the button: the sprite, tint and label height are written only when the button's look (pressed, disabled, pointed at) changes. |

## Uses
[[Art]], [[Clickable]], [[Cue]], [[Label]], [[Palette]], [[Sfx]]

## Used by
[[CatalystChoiceView]], [[ChoiceShots]], [[EventView]], [[HudShots]], [[HudView]], [[KitRow]], [[MenuShots]], [[PauseMenu]], [[RunOverView]], [[SeedChoiceView]], [[SettingsView]], [[TitleView]], [[UiKit]], [[UiKitBuilder]], [[UiKitShots]]

## Tested by
[[FontsTests]], [[HotPathTests]], [[LayoutPinTests]], [[PauseTests]], [[PrefabBakeTests]]
