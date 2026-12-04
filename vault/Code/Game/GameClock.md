---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/GameClock.cs
tags: [code/game, kind/class]
aliases: []
---

# GameClock

`public static class GameClock`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/GameClock.cs:9-18`

> The date the game reads (which week's run the title offers, WeeklyRun). The device's clock, UTC; a test sets a fixed one and calls Reset after.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public static Func<DateTime> UtcNow = Device` | 14 | Now, in UTC. |
| method | `public static void Reset()` | 17 | Back to the device's clock. |

## Used by
[[GameManager]]
