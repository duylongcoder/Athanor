---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/Risk.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# RiskRules

`public static class RiskRules`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Risk.cs:29-109`

> The sums of the risk rules (SecondBrain 01-Design/2026-12-11-risk-and-deep-endgame-design.md). All chances are whole percents.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static int Roll(Rng dice)` | 35 | One roll, as a number below 10000: it comes under a chance of p percent when it is below p * 100. |
| method | `public static bool Hits(int roll, int percent)` | 36 |  |
| method | `public static int Over(RiskData r, int heat, int minReactivity)` | 41 | How far past the overheat line a reaction is (1: just on it); 0 when it is not overheated, or with no risk rules. |
| method | `public static int Surge(RiskData r, int over)` | 43 |  |
| method | `public static int Blast(RiskData r, int over)` | 44 |  |
| method | `public static int Crack(RiskData r, int n)` | 49 | The chance that the n-th roll (from 1) cracks the seed. |
| method | `public static int SealedLegendary(RiskData r, int depth)` | 56 | The chance that the sealed card is Legendary outright, likelier the deeper. |
| method | `public static string OneUp(string rarity)` | 59 | One rarity above an ordinary draw. |
| method | `public static List<CatalystData> Nearest(List<CatalystData> pool, string rarity)` | 63 | The cards of that rarity in the pool; with none left, of the nearest rarity above that has some, then below. |
| method | `public static int ChapterDraws(RiskData r, int depth)` | 77 | How many chapters planting at this depth draws. |
| method | `public static int RareChapter(RiskData r, int depth)` | 79 | The chance of a rare chapter, 1% a depth. |
| method | `public static int LegendaryChapter(RiskData r, int depth)` | 81 | The chance of a legendary chapter, 1% for every depth past chapterLegendaryFrom. |
| method | `public static int ChapterCount(RiskData r)` | 84 | The chapters of one seed, all rarities together (8). They are numbered from 1: the ordinary, then the rare, then the legendary. |
| method | `public static string ChapterRarity(RiskData r, int number)` | 85 |  |
| method | `public static List<ChapterDraw> DrawChapters(RiskData r, string seed, int depth, IEnumerable<int> held, Rng dice)` | 92 | Draws the chapters of a planting. held: the numbers already collected of this seed; a drawn rarity gives one not held first, and one held (nothing new) only when it has no other. Two rolls a chapter, whatever is held. |

## Uses
[[ChapterDraw]], [[Rarities]], [[RiskData]], [[Rng]]

## Used by
[[AutoPlayer]], [[IgniteResolver]], [[JournalView]], [[Newcomer]], [[Profile]], [[RunState]], [[SeedChoiceView]], [[Sim]]

## Tested by
[[RiskRulesTests]]
