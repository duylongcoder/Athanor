---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs
tags: [code/game, kind/struct]
aliases: []
---

# IgniteSequence.Timing

`public struct IgniteSequence.Timing`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs:25-50` · Nested in [[IgniteSequence]]

> Paces, waits and durations, in seconds unless the name says otherwise.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public float paceHurry, paceFloor, paceDecay` | 28 | Pace of a link: fixed when hurried or auto, else max(paceFloor, 1 - n * paceDecay). |
| field | `public float endPaceHurry, endPace` | 30 | Pace of the flights to the rack, hurried or auto, and not. |
| field | `public float discoverHurryBase, discoverHurryStep` | 32 | The discovery cutscene's hurry factor: base + step * min(discoveries so far, cap). |
| field | `public int discoverHurryCap` | 33 |  |
| field | `public float discoverBeat` | 35 | The held breath before the discovery cutscene. |
| field | `public float fizzleHintWait, fizzleWait, fizzleHintText` | 37 | Fizzle: wait with and without a hint, and how long the hint text floats. |
| field | `public float sputterWait, sputterText` | 39 | Sputter: wait and text duration. |
| field | `public float discoverShake` | 41 | The discovery's shake length. |
| field | `public float rackPop, rackFly, rackHold, rackStagger` | 43 | Rack flight: pop, fly, hold between them (each times the end pace), stagger between flights. |
| field | `public float rackWaitKept, rackWaitNone` | 45 | The wait after the flights: with something kept (times end pace), and without. |
| field | `public float lostText` | 47 | How long the "lost" text of a dropped item floats. |
| field | `public float rackTrailChance` | 49 | Chance per frame of a trail spark on a flying icon. |
