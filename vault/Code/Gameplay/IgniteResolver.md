---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/Ignite.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# IgniteResolver

`public static class IgniteResolver`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Ignite.cs:47-233`

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const long MaxReactionPotency = 1_000_000_000_000_000L` | 50 | Hard rule H1: one reaction never scores more than this, however many catalysts and tile multipliers stack. |
| method | `public static List<(int a, int b)> Pairs(Bench bench, bool diagonals)` | 53 | Occupied neighbouring pairs in reading order (a < b). |
| method | `public static List<(int a, int b)> Pairs(Bench bench, BenchRules rules)` | 55 |  |
| method | `public static bool HasAnyPair(Bench bench, bool diagonals)` | 68 |  |
| method | `public static bool HasAnyPair(Bench bench, BenchRules rules)` | 69 |  |
| method | `public static bool Has(IReadOnlyList<CatalystData> catalysts, string effect)` | 71 |  |
| method | `public static ResolveResult Resolve(Bench bench, ContentDb db, Journal journal, ISet<string> firedThisRun, IReadOnlyList<CatalystData> catalysts, Scor` | 78 | Plays the bench out: the chain of reactions, then a fizzle for every pair of neighbours left over. Updates the journal and the set of recipes fired this run; the bench itself is not changed. |
| method | `public static long Score(ContentDb db, RecipeData recipe, int[] tiles, bool firstThisRun, bool discovery, int chain, int emptyTiles, IReadOnlyList<Cat` | 139 | Potency of one reaction: the result's base, times one less than the number of materials used, doubled the first time this run, times its place in the chain, then the catalysts and the hub's tile, then the surge of an overheated reaction and the carried seed. Flat bonuses come after all of these. |
| method | `public static long Score(ContentDb db, RecipeData recipe, int[] tiles, bool firstThisRun, bool discovery, int chain, IReadOnlyList<CatalystData> catal` | 143 |  |
| method | `public static long Saturate(double p, long bonus)` | 187 | Hard rule H1: a score is never negative and never above MaxReactionPotency, whatever was stacked (no overflow wraps round). |

## Uses
[[Bench]], [[BenchRules]], [[ChainPlanner]], [[ContentDb]], [[Effects]], [[Journal]], [[ReactionEvent]], [[ResolveResult]], [[RiskRules]], [[ScoreContext]]

## Used by
[[AutoPlayer]], [[Newcomer]], [[RunInvariants]], [[RunState]], [[Sim]]

## Tested by
[[IgniteTests]], [[Phase3Tests]], [[RiskRulesTests]], [[RunInvariantsTests]]
