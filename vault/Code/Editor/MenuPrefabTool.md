---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/MenuPrefabTool.cs
tags: [code/editor, kind/class]
aliases: []
---

# MenuPrefabTool

`public static class MenuPrefabTool`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/MenuPrefabTool.cs:17-383`

> Builds the title, the settings and the pause from the shared UI kit, at the numbers of the 2026-12 mock (screens.js: title, settings, pause). Settings.prefab is one prefab, nested in the other two. The root objects and their view components are kept, so Main.unity keeps its references; everything below them is built again. Batch: -executeMethod Athanor.EditorTools.MenuPrefabTool.Run

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const string TitlePath = Dir + "Title.prefab", PausePath = Dir + "Pause.prefab", SettingsPath = Dir +` | 20 |  |
| method | `public static void Run()` | 29 |  |

## Uses
[[Align]], [[Art]], [[Clickable]], [[Colors]], [[EditorGlobals]], [[FontKind]], [[KitColors]], [[KitPart]], [[Label]], [[Loc]], [[Palette]], [[PauseMenu]], [[Px]], [[Save]], [[Settings]], [[SettingsView]], [[Spawn]], [[TextStyle]], [[TitleView]], [[UiKit]]
