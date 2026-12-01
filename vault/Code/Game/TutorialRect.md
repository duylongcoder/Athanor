---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs
tags: [code/game, kind/class]
aliases: []
---

# TutorialRect

`public static class TutorialRect`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs:9-32`

> Pure rectangle math for tutorial areas (art pixels, top-left origin). No scene needed, so it is tested alone.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static Rect Grow(Rect r, Vector4 m)` | 14 | Grows r by margin = (left, top, right, bottom) pixels. |
| method | `public static int SlotOf(TutorialRegion r)` | 18 | The bench tile a Slot region stands for (0-8), or -1 for any other region. |
| method | `public static bool IsFixed(TutorialRegion r)` | 21 | True for a region whose rect is stored on its hole; false for the slots and the views, which follow the game. |
| method | `public static Rect ArtRect(Vector2 worldCentre, Vector2 size)` | 25 | The art-pixel rect (top-left, size) of an area whose world centre is given and whose size is in pixels. |

## Uses
[[JournalCell]], [[Px]], [[TutorialRegion]]

## Used by
[[TutorialManager]], [[TutorialSequenceEditor]]

## Tested by
[[TutorialAreaTests]], [[TutorialStepsBakeTests]]
