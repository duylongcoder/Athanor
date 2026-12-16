---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/BenchRules.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# ScoreContext

`public sealed class ScoreContext`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/BenchRules.cs:84-95`

> What one reaction's score depends on beyond the recipe and the catalysts.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int Depth = 1, EmptyTiles` | 86 |  |
| field | `public BenchRules Rules = BenchRules.None` | 87 |  |
| field | `public bool[] EmptyAtIgnite` | 88 |  |
| field | `public bool TripleFirst` | 89 |  |
| field | `public Func<string, bool> IsStarter` | 90 |  |
| field | `public RiskData Overheat` | 91 |  |
| field | `public bool NoBlast` | 92 |  |
| field | `public Rng Dice` | 93 |  |
| field | `public double Carry = 1` | 94 |  |

## Uses
[[BenchRules]], [[RiskData]], [[Rng]]

## Used by
[[AutoPlayer]], [[IgniteResolver]], [[RunState]]

## Tested by
[[Phase3Tests]], [[RiskRulesTests]], [[RunInvariantsTests]]
