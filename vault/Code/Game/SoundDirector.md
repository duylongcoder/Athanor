---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/SoundDirector.cs
tags: [code/game, kind/class]
aliases: []
---

# SoundDirector

`public sealed class SoundDirector` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/SoundDirector.cs:10-44`

> Feeds the screen state to the two loop layers: asks SoundPlan what each should do and calls Apply only when an input changed. The first pointer-down starts them (browser autoplay).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public void Bind(LoopPlayer musicLayer, LoopPlayer bedLayer)` | 20 | Sets the two layers (the builder and tests; the scene serializes them). |
| method | `public void SetVolumes(System.Func<int> musicVolume, System.Func<int> bedVolume)` | 23 | Hooks the volume settings (0..10) to the layers: music to Settings.music, the bed to Settings.ambience. |
| method | `public void Tick(FlowState state, int depth, bool inRun, bool paused, bool cutscene, int introScene = 0)` | 26 | Apply the plan for these inputs to both layers, unless they are the same as last time. |

## Uses
[[AmbienceSpots]], [[Bench]], [[FlowState]], [[GameManager]], [[LoopPlayer]], [[PointerInput]], [[SoundPlan]]

## Used by
[[GameManager]], [[SfxLibraryBuilder]]

## Tested by
[[LoopPlayerTests]], [[SoundBakeTests]]
