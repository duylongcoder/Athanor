---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/SettingsScrollTool.cs
tags: [code/editor, kind/class]
aliases: []
---

# SettingsScrollTool

`public static class SettingsScrollTool`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/SettingsScrollTool.cs:15-206`

> Builds the Settings scroll view in Title.prefab and the two-column pause in Pause.prefab (design/ux/settings-scroll.md section 3). The prefabs stay the source of truth; this edits them once and stops when the work is already there. Batch: -executeMethod Athanor.EditorTools.SettingsScrollTool.Run

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static void Run()` | 20 |  |
| method | `public static void Shots()` | 143 | Writes production/qa/evidence/sound-settings-{en,vi}[-scrolled].png and pause-sound-{en,vi}.png. Batch: -executeMethod Athanor.EditorTools.SettingsScrollTool.Shots |

## Uses
[[Clickable]], [[EditorGlobals]], [[FxRefs]], [[Haptics]], [[Label]], [[Loc]], [[PauseMenu]], [[Save]], [[ScreenFx]], [[Settings]], [[Sparks]], [[TitleView]], [[UiButton]], [[ViewCapture]]
