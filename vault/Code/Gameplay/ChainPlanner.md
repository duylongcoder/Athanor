---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/Chain.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# ChainPlanner

`public static class ChainPlanner`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Chain.cs:33-159`

> Works out what a bench does, with no side effects. Each round the liveliest tile (highest Reaction Index, earlier tile on a tie) that has a recipe around it becomes the hub; the largest recipe it can complete with its neighbours fires; the result takes the hub's tile and joins the next round.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int SputterSize = 3` | 36 | Sputters are only reported for combos of this many materials or more. |
| method | `public static IEnumerable<int> Neighbours(int tile, bool diagonals)` | 38 |  |
| method | `public static int[] Neighbours(int tile, BenchRules rules)` | 39 |  |
| method | `public static int Heat(string[] tiles, int hub, ContentDb db, bool diagonals)` | 46 | The Reaction Index of the material on a tile plus that of everything touching it. A recipe fires only when the heat round its hub reaches the recipe's required total, so materials that are not part of the recipe (company) can lift it over, and dull company can leave it short. |
| method | `public static int Heat(string[] tiles, int hub, ContentDb db, BenchRules rules)` | 48 |  |
| method | `public static ChainStep MatchAt(string[] tiles, int hub, ContentDb db, bool diagonals)` | 57 | The best recipe the material on this tile can complete as a hub, or null. |
| method | `public static ChainStep MatchAt(string[] tiles, int hub, ContentDb db, BenchRules rules)` | 58 |  |
| method | `public static RecipeData ShortAt(string[] tiles, int hub, ContentDb db, bool diagonals)` | 64 | The largest recipe laid out round this tile that does not fire only because the heat there is below its required total, or null. Used to tell the player what a dull bench was missing. |
| method | `public static RecipeData ShortAt(string[] tiles, int hub, ContentDb db, BenchRules rules)` | 65 |  |
| method | `public static ChainPlan Plan(string[] tiles, ContentDb db, bool diagonals, bool sputters = true)` | 111 | sputters: false skips looking for spoiled combos (the scripted player does not need them). |
| method | `public static ChainPlan Plan(string[] tiles, ContentDb db, BenchRules rules, bool sputters = true, Journal only = null)` | 115 | only: plans with the recipes of this journal alone, as the player would; null: with all there are. |

## Uses
[[BenchRules]], [[ChainPlan]], [[ChainStep]], [[ContentDb]], [[Journal]]

## Used by
[[AutoPlayer]], [[BenchView]], [[IgniteResolver]], [[Newcomer]], [[RunState]], [[Sim]]

## Tested by
[[ChainTests]], [[ContentTests]], [[Phase3Tests]]
