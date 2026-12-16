---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/Kit/KitTouch.cs
tags: [code/game, kind/class]
aliases: []
---

# KitTouch

`public abstract class KitTouch` : `KitPart`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/Kit/KitTouch.cs:7-37`

> A kit part that can be pointed at and clicked (tab, link, slot, card). Buttons are UiButton.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public string ClickCue` | 10 | The cue a click plays (null or empty: none). |
| field | `public event Action Clicked` | 12 | Raised on a click. |
| field | `public event Action<bool> Hovered` | 14 | Raised with true when the pointer comes onto the part and false when it leaves (tooltips). |
| property | `protected bool Lit` | 17 | The pointer is on it and a click would do something: only then does it light up. |
| method | `public void Bind()` | 22 | Hooks the part's Clickable to it. Safe to call more than once; a view under a hidden root calls it from its own Bind. |
| method | `protected override void OnDisable()` | 33 |  |
| method | `protected abstract void Look()` | 36 | Shows the part's state: pointed at or not, chosen or not. |

## Uses
[[Clickable]], [[Cue]], [[KitPart]], [[Sfx]]

## Used by
[[CatalystChoiceView]], [[JournalShots]], [[JournalView]], [[KitCard]], [[KitCardBack]], [[KitLink]], [[KitSlot]], [[KitTab]], [[UiKitShots]]

## Tested by
[[JournalSeedPageTests]]
