---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/RarityStars.cs
tags: [code/game, kind/class]
aliases: []
---

# RarityStars

`public sealed class RarityStars`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/RarityStars.cs:13-122`

> The rarity glyph (SPEC changes 21-24): up to six 7x7 stars on an 8 px pitch, tinted, each with a dark outline made of four offset dark copies. The root sits at the top-left of the row. Built once and reused; showing a rarity allocates nothing. Serializable so a prefab keeps its rows; the corner-pivot glyph is made at runtime and set when stars are shown.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int Size = 7, Pitch = 8, Max = 6` | 15 |  |
| property | `public Transform Root` | 23 | Where the row's top-left corner is (world position; the row hangs to the right and down). |
| ctor | `public RarityStars()` | 26 | For the serializer: a row stored in a prefab is filled in from it. |
| ctor | `public RarityStars(Transform parent, int order)` | 28 |  |
| property | `public static bool GlyphCached` | 48 | True while the cached corner-pivot star sprite exists. |
| method | `public static void ResetStatics()` | 52 | Destroys the cached star sprite before the first scene (domain reload off). |
| method | `public static int Count(string rarity)` | 75 | 1 Common, 2 Uncommon, 3 Rare, 4 Epic, 5 Legendary, 6 Mythic (owner 2026-11-28); none for the WorldSeed. A starter has no rarity: its caller shows 0. |
| method | `public static int WidthOf(int n)` | 78 | Width of n stars in pixels. |
| method | `public void Show(string rarity)` | 81 | The stars of a rarity in its colour. |
| method | `public void Show(int n, Color color)` | 84 | n stars (0 hides the row) in a colour. |
| method | `public void SetAlpha(float a)` | 91 | Fades the row with its card. |
| method | `public void SetOrder(int order)` | 98 | Outline at order, stars above it. |
| method | `public void SetActive(bool on)` | 104 |  |

## Uses
[[Art]], [[Palette]], [[Rarities]], [[Spawn]], [[Wording]]

## Used by
[[Card]], [[CardView]], [[CatalystChoiceView]], [[JournalView]], [[RarityStarsTool]], [[StarShots]], [[Tooltip]]

## Tested by
[[RarityStarsTests]], [[StaticResetTests]]
