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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/BenchRules.cs:84-91`

> What one reaction's score depends on beyond the recipe and the catalysts.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int Depth = 1, EmptyTiles` | 86 |  |
| field | `public BenchRules Rules = BenchRules.None` | 87 |  |
| field | `public bool[] EmptyAtIgnite` | 88 |  |
| field | `public bool TripleFirst` | 89 |  |
| field | `public Func<string, bool> IsStarter` | 90 |  |

## Uses
[[BenchRules]]

## Used by
[[AutoPlayer]], [[IgniteResolver]], [[RunState]]

## Tested by
[[Phase3Tests]], [[RunInvariantsTests]]
