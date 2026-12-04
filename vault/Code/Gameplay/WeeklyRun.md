---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/WeeklyRun.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# WeeklyRun

`public static class WeeklyRun`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/WeeklyRun.cs:10-36`

> The run of the week, the game's rotating event (DECISIONS D08): every Monday 00:00 UTC a new run, the same for every player, offline (the week comes from the device's clock). It is a run code (SeedCode) of the week's seed with the unlocks everyone starts with, so it can be shared and replayed like any other code. The player is asked about it once a week.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public static readonly DateTime Epoch = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)` | 13 | Week 0 began on Monday 2024-01-01 00:00 UTC. |
| method | `public static int WeekOf(DateTime utc)` | 16 | The week a moment falls in (negative before the epoch). Pass UTC (DateTime.UtcNow). |
| method | `public static int SeedOf(int week)` | 19 | The week's seed: the week number scrambled (murmur3 finaliser), so next week's run is nothing like this one's. |
| method | `public static Unlocks UnlocksOf(ContentDb db)` | 29 | What the week's run may use: what every player has from the start, so no one meets an item they never unlocked. |
| method | `public static string CodeOf(ContentDb db, int week)` | 32 | The week's run code. |
| method | `public static bool ShouldAsk(int week, int lastAsked)` | 35 | Whether to offer the week's run: once a week (and again if the clock went back to another week). |

## Uses
[[ContentDb]], [[SeedCode]], [[Unlocks]]

## Used by
[[GameManager]]

## Tested by
[[WeeklyRunTests]]
