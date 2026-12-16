---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Cutscene/DescentTimeline.cs
tags: [code/game, kind/struct]
aliases: []
---

# DescentTimeline

`public readonly struct DescentTimeline`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Cutscene/DescentTimeline.cs:10-36`

> When each beat of the descent happens, in seconds from its start, worked out from the serialized timing structs of SimpleCutscene (nothing here is a new number except NightFraction). The coroutine and the tests read the same figures, so the total is pinned in one place. Clicks only shorten the holds, so this is the longest run.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const float NightFraction = 0.5f` | 13 | Where in the leave the window goes to night: halfway; the rest of the leave is the beat of night before the new picture. |
| field | `public readonly float LeaveStart` | 16 | The banner is in place and held; the UI starts to slide out. |
| field | `public readonly float NightAt` | 18 | The window goes to the night sky. |
| field | `public readonly float PictureAt` | 20 | The UI is out of frame; the new depth's picture is shown (the flow's midway call) and the name begins. |
| field | `public readonly float ArriveStart` | 22 | The name and its line are fully in, held; the arrival begins. |
| field | `public readonly float Total` | 24 | The descent is over. |
| ctor | `public DescentTimeline(SimpleCutscene.DescentBanner banner, SimpleCutscene.DescentLeave leave, SimpleCutscene.DescentName name, SimpleCutscene.Descent` | 26 |  |

## Uses
[[DescentBanner]], [[SimpleCutscene]]

## Used by
[[SimpleCutscene]]
