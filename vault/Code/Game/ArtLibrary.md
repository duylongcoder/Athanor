---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/ArtLibrary.cs
tags: [code/game, kind/class]
aliases: []
---

# ArtLibrary

`public sealed class ArtLibrary` : `ScriptableObject`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/ArtLibrary.cs:8-41`

> Every sprite, effect sheet, font and material the game looks up by name. Built by Athanor > Refresh Art Library.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public Sprite[] sprites` | 10 |  |
| field | `public FlipbookSheet[] sheets` | 11 |  |
| field | `public TMP_FontAsset title, head, text` | 13 | title: Alagard 16, the logo only. head: Ark Pixel 12 (titles, buttons, big numbers). text: Ark Pixel 10 (everything else). |
| field | `public Material lit, unlit, glow` | 14 |  |
| method | `public Sprite Sprite(string name)` | 19 |  |
| method | `public FlipbookSheet Sheet(string name)` | 32 | An exported effect sheet, or null when that effect has not been exported. |

## Uses
[[FlipbookSheet]], [[Sheet]]

## Used by
[[Art]], [[ArtLibraryBuilder]], [[EditorGlobals]], [[GameManager]]

## Tested by
[[DepthLayerTests]], [[IntroPanelTests]]
