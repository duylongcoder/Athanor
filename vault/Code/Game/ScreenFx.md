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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Fx/ScreenFx.cs:8-75`

> Whole-screen effects: a white flash, camera shake, and fading to and from black.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public void Bind(Camera camera, CameraSway worldSway = null)` | 31 | camera is the camera the shake moves, unless a depth rig is given: then the shake moves the world only (owner gate G2 #6), except in a cutscene, which is flat and shakes with its camera. |
| field | `public Vector2 Slide` | 39 | How far the camera is slid from home, whole pixels; the descent's UI slide. Written here because Tick puts the camera at home plus this every frame. |
| method | `public void Flash(float peak, float seconds)` | 41 |  |
| method | `public void Shake(float pixels, float seconds)` | 42 |  |
| method | `public IEnumerator FadeOut(float seconds)` | 44 |  |
| method | `public IEnumerator FadeIn(float seconds)` | 45 |  |
| method | `public void SetBlack(float a)` | 46 |  |
| method | `public void Tick(float deltaTime)` | 51 | One frame of the screen effects. With no flash running the flash sprite is not written. |

## Uses
[[CameraSway]], [[DepthRig]], [[Fade]], [[Motion]]

## Used by
[[FxRefs]], [[GameManager]], [[GoldenShots]], [[SettingsScrollTool]]

## Tested by
[[DescentTimelineTests]], [[HotPathTests]], [[LayoutPinTests]], [[SceneBakeTests]]
