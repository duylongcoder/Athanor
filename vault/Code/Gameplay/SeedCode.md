---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/SeedCode.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# SeedCode

`public static class SeedCode`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/SeedCode.cs:14-147`

> A run named for anyone to play: its seed and what it may use (the lockable starters and catalysts that were open), written as groups of four characters (Crockford base 32, e.g. "7KQ2-M9XA-0C4T"). The same code is the same run for every player (hard rule H7: no draw depends on the player's journal). The last character is a CRC-5 over the code and the content's lockable ids, so any one mistyped character is refused, and a code of other content almost always is.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const string Alphabet =` | 17 | The 32 symbols, in value order: no I, L, O or U (I and L read as 1, O as 0). |
| method | `public static IReadOnlyList<string> Lockable(ContentDb db)` | 21 | The ids a code carries one bit each for: every locked starter and catalyst of the content, sorted. |
| method | `public static int Length(ContentDb db)` | 27 | How many characters a code of this content has, dashes left out. |
| method | `public static string Of(ContentDb db, RunState run)` | 32 | The code of a run: its seed and the unlocks it started with. |
| method | `public static string Encode(ContentDb db, int seed, Unlocks unlocks)` | 35 | The code of a run started with this seed and these unlocks. |
| method | `public static bool TryDecode(ContentDb db, string code, out int seed, out Unlocks unlocks)` | 54 | Reads a code typed or pasted by a player: case, dashes and spaces do not matter, O reads as 0 and I or L as 1. False when it is not a code of this content. |
| method | `public static string FromUrl(string url)` | 84 | The value of "seed=" in a page address's query (decoded), or null when there is none. |

## Uses
[[ContentDb]], [[RunState]], [[Unlocks]]

## Used by
[[GameManager]], [[MenuShots]], [[RunManager]], [[WeeklyRun]]

## Tested by
[[SeedCodeTests]], [[WeeklyRunTests]]
