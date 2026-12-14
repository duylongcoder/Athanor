---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/HudSceneTool.cs
tags: [code/editor, kind/class]
aliases: []
---

# HudSceneTool

`public static class HudSceneTool`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/HudSceneTool.cs:14-43`

> Fits Main.unity to the bench screen HudPrefabTool builds: the tutorial's lit regions that moved, the air of the room (14 motes of one strength, as the mock), and the overrides the Bench prefab no longer has a target for. Finds everything by component; idempotent. Batch: -executeMethod Athanor.EditorTools.HudSceneTool.Run

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static void Run()` | 25 |  |

## Uses
[[BenchView]], [[Dust]], [[TutorialHole]], [[TutorialRegion]]
