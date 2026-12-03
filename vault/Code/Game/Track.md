---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/SoundPlan.cs
tags: [code/game, kind/class]
aliases: []
---

# Track

`public static class Track`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/SoundPlan.cs:24-40`

> Music and bed track ids (the files in Audio/Music and Audio/Ambience).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const string MusicTitle = "music.title", MusicIntro = "music.intro", MusicEnding =` | 26 |  |
| method | `public static string MusicDepth(int v)` | 29 | Depth music for window view (1..4); null for view 5, which has none. |
| method | `public static string Bed(int v)` | 32 | Bed for window view . |
| property | `public static readonly string[] All =` | 35 | All 7 music and 5 bed ids. |

## Used by
[[LoopCue]], [[LoopPlayer]], [[Singleton]], [[Singletons]], [[SoundPlan]]

## Tested by
[[LoopPlayerTests]], [[SoundBakeTests]], [[SoundPlanTests]]
