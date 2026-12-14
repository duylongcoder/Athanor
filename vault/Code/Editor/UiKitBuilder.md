---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/UiKitBuilder.cs
tags: [code/editor, kind/class]
aliases: []
---

# UiKitBuilder

`public static class UiKitBuilder`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/UiKitBuilder.cs:17-404`

> Makes the shared UI kit from the 2026-12 mock's drawing rules: the sprites in Assets/Art/UI/Kit, the kit colours in Palette.asset (only when they are not set yet) and one prefab per part in Assets/Prefabs/Parts/Kit. A prefab that exists is changed in place, so the screens built from it keep their links. Idempotent; run it again after a font or palette change. Batch: -executeMethod Athanor.EditorTools.UiKitBuilder.Run

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const string ArtDir = "Assets/Art/UI/Kit", PrefabDir =` | 19 |  |
| method | `public static void Run()` | 23 |  |

## Uses
[[Align]], [[Art]], [[Clickable]], [[EditorGlobals]], [[KitCard]], [[KitCardBack]], [[KitChip]], [[KitColors]], [[KitFit]], [[KitGauge]], [[KitLink]], [[KitPart]], [[KitRow]], [[KitSlot]], [[KitTab]], [[Label]], [[Loc]], [[Palette]], [[Px]], [[RarityColors]], [[Save]], [[Spawn]], [[TextStyle]], [[UiButton]], [[UiKit]]

## Used by
[[UiKit]]
