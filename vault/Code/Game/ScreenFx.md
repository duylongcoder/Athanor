---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Fx/ScreenFx.cs
tags: [code/game, kind/class]
aliases: []
---

# ScreenFx

`public sealed class ScreenFx` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Fx/ScreenFx.cs:9-89`

> Whole-screen effects: a flash, camera shake, and fading to and from black.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public void Bind(Camera camera, CameraSway worldSway = null, Settings playerSettings = null)` | 38 | camera is the camera the shake moves, unless a depth rig is given: then the shake moves the world only (owner gate G2 #6), except in a cutscene, which is flat and shakes with its camera. The player's settings are read every frame: no shake, softer flashes. |
| field | `public Vector2 Slide` | 47 | How far the camera is slid from home, whole pixels; the descent's UI slide. Written here because Tick puts the camera at home plus this every frame. |
| method | `public void Flash(float peak, float seconds, Color? color = null)` | 50 | A flash of the whole screen, white unless a colour is given. One that comes too soon after the last is left out. |
| method | `public void Shake(float pixels, float seconds)` | 56 |  |
| method | `public IEnumerator FadeOut(float seconds)` | 58 |  |
| method | `public IEnumerator FadeIn(float seconds)` | 59 |  |
| method | `public void SetBlack(float a)` | 60 |  |
| method | `public void Tick(float deltaTime)` | 65 | One frame of the screen effects. With no flash running the flash sprite is not written. |

## Uses
[[CameraSway]], [[DepthRig]], [[Fade]], [[Motion]], [[Settings]]

## Used by
[[ChoiceShots]], [[FxRefs]], [[FxShots]], [[GameManager]], [[GoldenShots]], [[HierarchyTool]], [[HudShots]], [[MenuShots]]

## Tested by
[[DescentTimelineTests]], [[HotPathTests]], [[LayoutPinTests]], [[SceneBakeTests]]
