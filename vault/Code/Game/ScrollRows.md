---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/ScrollRows.cs
tags: [code/game, kind/class]
aliases: []
---

# ScrollRows

`public static class ScrollRows`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/ScrollRows.cs:10-37`

> The numbers of a hand-built scroll list (the Settings rows): how far it scrolls, the wheel step, the bar's thumb and how a row is clipped to the viewport. Plain maths on whole art px, no scene, so a test can drive it. Rows are cells of one height on a fixed pitch; y runs down.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static int Max(int rows, int pitch, int pad, int viewH)` | 13 | The farthest the list scrolls: its height (rows on the pitch plus the pad above the first row) less the viewport; 0 when it fits. |
| method | `public static int Clamp(int scroll, int max)` | 15 |  |
| method | `public static int Wheel(int scroll, float wheelY, int step, int max)` | 18 | One wheel frame: is the input's scroll.y (below 0 = wheel down = content moves up). Only the sign counts, so a trackpad burst is one step. |
| method | `public static int ThumbH(int track, int viewH, int content, int min)` | 22 | The thumb's height on a track: the viewport's share of the content, at least . |
| method | `public static int ThumbTop(int track, int thumb, int scroll, int max)` | 25 | The thumb's top below the track's top for this scroll (0 at the top, track - thumb at the end). |
| method | `public static bool Clip(float top, float h, float viewTop, float viewH, out float clipTop, out float clipH)` | 28 | The part of a cell (top, height) that is inside the viewport; false when none of it is. |
| method | `public static bool Inside(float top, float h, float viewTop, float viewH)` | 36 | True when the whole cell is inside the viewport. |

## Used by
[[ScrollDrag]], [[TitleView]]

## Tested by
[[ScrollRowsTests]]
