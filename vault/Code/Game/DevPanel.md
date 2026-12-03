---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/DevPanel.cs
tags: [code/game, kind/class]
aliases: []
---

# DevPanel

`public sealed class DevPanel` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/DevPanel.cs:12-97`

> The dev-mode cheat menu: a small bar under the HUD's Catalyst panel that slides a list of cheats open row by row. Built in code, only when Dev.Available, so the shipped prefabs and a release build do not contain it. It shows while CanShow says so (dev mode on, the bench is being played) and reports a pick through Picked.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public Func<bool> CanShow` | 26 | Whether the panel is on screen now. Null means always. |
| field | `public event Action<DevCheat> Picked` | 28 | A cheat row was clicked. |
| method | `public static DevPanel Create(Transform parent)` | 37 | Makes the panel under (the Hud, so it draws on the Hud's layer). |
| method | `public void OpenNow()` | 77 | Shows the panel with the menu open and every row out at once (the golden shot; no frame has to pass). |

## Uses
[[Align]], [[Art]], [[DevCheat]], [[FontKind]], [[Palette]], [[Spawn]]

## Used by
[[GameManager]], [[GoldenShots]]
