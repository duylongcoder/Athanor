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
| method | `public static string MusicDepth(int group)` | 29 | The music of a group of depths (1..5, SoundPlan.Group). Group 5 has no track of its own yet: it keeps the lowest drone, depth4. |
| method | `public static string Bed(int group)` | 32 | The bed of a group of depths. |
| property | `public static readonly string[] All =` | 35 | All 7 music and 5 bed ids. |

## Used by
[[LoopCue]], [[LoopPlayer]], [[Singleton]], [[Singletons]], [[SoundPlan]]

## Tested by
[[LoopPlayerTests]], [[SoundBakeTests]], [[SoundPlanTests]]
