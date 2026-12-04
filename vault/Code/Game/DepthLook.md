---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Cutscene/DepthLook.cs
tags: [code/game, kind/class]
aliases: []
---

# DepthLook

`public static class DepthLook`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Cutscene/DepthLook.cs:9-46`

> What a depth looks like from the bench: the intro line under its name and the view through the window. Pure choices, no scene; the pictures and effects are drawn by WindowView.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int Authored = 5` | 12 | Depths that have their own line and view; deeper ones (Endless) keep the last view and show no line. |
| method | `public static string IntroKey(int depth)` | 15 | Lang key of the depth's intro line, or null when the depth has none (0, or beyond the authored five). |
| method | `public static int View(int depth)` | 18 | Which window view (1..5) a depth shows: the depth itself, clamped, so Endless keeps the deepest view. |
| method | `public static int WindowView(int runSeed, int depth)` | 25 | Which of the five window pictures (1..5) a run shows at a depth: a stable hash of the run seed and the depth, so the same run always shows the same picture and different runs differ. Two consecutive depths may show the same one; any depth counts. The lighting (View, DepthMood) still follows the depth number, so picture and light need not match. |
| method | `public static bool ShowsRunIntro(int depth, bool tutorial, bool sandbox)` | 39 | Whether a run starts with the depth 1 line (depth 1 never goes through the descent cutscene). Not in the first-run tutorial nor in How to play, whose scripted start must not be held up. |
| method | `public static bool ThemedWindow(bool inRun, bool tutorial, bool sandbox)` | 42 | Whether the window shows the depth's own view; the title, the tutorial and How to play keep the original night sky. |
| method | `public static string WindowSprite(int depth)` | 45 | Name of the window sprite in the art library for a depth. |

## Uses
[[WindowView]]

## Used by
[[GameManager]], [[SimpleCutscene]], [[SoundPlan]], [[WindowView]]

## Tested by
[[DepthLookTests]]
