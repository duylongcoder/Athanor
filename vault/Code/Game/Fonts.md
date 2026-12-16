---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/Fonts.cs
tags: [code/game, kind/class]
aliases: []
---

# Fonts

`public static class Fonts`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Fonts.cs:10-30`

> Which font a FontKind uses, at what size, and how far it is moved; the same in every language.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static TMP_FontAsset FontFor(FontKind kind)` | 15 | The font of a kind. |
| method | `public static int SizeFor(FontKind kind, int size)` | 19 | The point size drawn for a label's size (its step of 16): a whole multiple of the font's native size. The logo keeps its size. |
| method | `public static int Bias(FontKind kind, int size)` | 25 | Whole pixels the text moves down (negative: up), so that its capitals stay centred where the fonts before Ark Pixel drew them and the labels keep the positions they were laid out with. |

## Uses
[[Art]], [[FontKind]]

## Used by
[[FontSwapTool]], [[KitPart]], [[Label]], [[Spawn]], [[UiKit]]

## Tested by
[[FontsTests]], [[PrefabBakeTests]]
