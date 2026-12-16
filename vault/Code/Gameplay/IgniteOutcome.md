---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/RunState.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# IgniteOutcome

`public sealed class IgniteOutcome`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/RunState.cs:12-22`

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public List<ReactionEvent> Events` | 14 |  |
| field | `public long Gained` | 15 |  |
| field | `public List<string> Dropped = new List<string>()` | 16 |  |
| field | `public string[] Final` | 17 |  |
| field | `public bool[] Made` | 18 |  |
| field | `public bool Exploded` | 19 |  |
| field | `public string SeedMade` | 20 |  |
| field | `public RunPhase PhaseAfter` | 21 |  |

## Uses
[[ReactionEvent]], [[RunPhase]]

## Used by
[[FxShots]], [[IgniteSequence]], [[Newcomer]], [[Profile]], [[RunInvariants]], [[RunManager]], [[RunState]], [[Sim]]

## Tested by
[[Phase3Tests]], [[RiskRulesTests]], [[RunInvariantsTests]], [[RunStateTests]], [[TutorialTests]]
