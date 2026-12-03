---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Cutscene/IntroTimeline.cs
tags: [code/game, kind/struct]
aliases: []
---

# IntroTimeline

`public readonly struct IntroTimeline`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Cutscene/IntroTimeline.cs:32-60`

> When each panel of the intro starts, in seconds from the first fade in, from the serialized SimpleCutscene.IntroPage and the length of each line (typed at typeRate letters a second). Clicks only shorten the waits, so this is the longest run.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public readonly float[] PanelStart` | 35 | Each panel: the page before fades its text out, the frames slide, the lines are typed with their holds. |
| field | `public readonly float PromptAt` | 37 | The last line is held; "click to begin" appears. |
| field | `public readonly float Total` | 39 | The prompt waited its longest, and the fade to black is done. |
| ctor | `public IntroTimeline(SimpleCutscene.IntroPage page, float typeRate, Func<string, int> letters)` | 41 |  |

## Uses
[[IntroPage]], [[IntroPanels]], [[SimpleCutscene]]

## Used by
[[SimpleCutscene]]
