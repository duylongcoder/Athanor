---
generated: true
type: code
layer: Editor
kind: class
namespace: -
file: Athanor/Assets/Editor/Shared/EditorGlobals.cs
tags: [code/editor, kind/class]
aliases: []
---

# EditorGlobals

`public static class EditorGlobals`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/Shared/EditorGlobals.cs:10-21`

> Sets the globals GameManager and Sparks would set from their serialized fields at runtime (Art.Lib, Loc.Use, SparkMesh.BaseMaterial), loading the assets through the AssetDatabase. The batch tools (-executeMethod runs in a fresh domain with no scene) and the Game tests call it first. Lives in the small Athanor.EditorShared assembly so both can reference it.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static void Inject()` | 13 | Loads the art library, the language files and the particle material into the Game layer's statics. |

## Uses
[[Art]], [[ArtLibrary]], [[Loc]], [[Palette]], [[SparkMesh]]

## Used by
[[ChoicePrefabTool]], [[ChoiceShots]], [[FontSwapTool]], [[GoldenShots]], [[HudPrefabTool]], [[HudShots]], [[JournalPrefabTool]], [[JournalShots]], [[MenuPrefabTool]], [[MenuShots]], [[StarShots]], [[UiKit]], [[UiKitBuilder]], [[UiKitShots]]

## Tested by
[[FontsTests]], [[IntroPanelTests]], [[LocTests]], [[NoteTextTests]], [[PrefabBakeTests]], [[StaticResetTests]]
