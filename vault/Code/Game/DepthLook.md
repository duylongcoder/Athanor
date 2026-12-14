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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Cutscene/DepthLook.cs:9-58`

> What a depth looks like from the bench: the intro line under its name, the scene through the window and the light it throws. Pure choices, no scene; the window is drawn by WindowView, the room is lit by DepthMood.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int Authored = 5` | 12 | Depths that have their own line, sound and mood; deeper ones keep the last sound and mood and show no line. |
| method | `public static string IntroKey(int depth)` | 15 | Lang key of the depth's intro line, or null when the depth has none (0, or beyond the authored five). |
| method | `public static int View(int depth)` | 18 | Which sound and mood (1..5) a depth has: the depth itself, clamped. |
| field | `public const int Depths = 50, Scenes = 25` | 21 | The last depth; Scenes have a scene of their own, the rest show one of those that suits their name, in a second colour. |
| method | `public static int Scene(int depth)` | 27 | Which of the 25 window scenes (1..25) a depth shows. |
| method | `public static HueShift Hue(int depth)` | 34 | The turn of hue of a depth's scene; depth 50 keeps the colours of the seed. |
| method | `public static Color Light(int depth)` | 41 | The colour of the light the window throws into the room, and of the dust in it. |
| method | `public static Color Dust(int depth)` | 42 |  |
| method | `public static bool DripsWater(int depth)` | 45 | The air of a depth falls instead of rising: drops of water in the scenes of the waterfall and the black lake, ash at the ash door. |
| method | `public static bool AirFalls(int depth)` | 46 |  |
| method | `public static float Deep(int depth)` | 51 | How far down a depth is: 0 at depth 1, 1 at the last. |
| method | `public static bool ShowsRunIntro(int depth, bool tutorial, bool sandbox)` | 57 | Whether a run starts with the depth 1 line (depth 1 never goes through the descent cutscene). Not in the first-run tutorial nor in How to play, whose scripted start must not be held up. |

## Uses
[[Dust]], [[HueShift]], [[Scene]], [[WindowScenes]]

## Used by
[[DepthMood]], [[GameManager]], [[SimpleCutscene]], [[SoundPlan]], [[WindowView]]

## Tested by
[[DepthLookTests]], [[SceneBakeTests]]
