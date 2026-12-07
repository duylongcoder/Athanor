---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.Tests
file: Athanor/Assets/Editor/Simulation/Sim.cs
tags: [code/editor, kind/class]
aliases: []
---

# Newcomer

`sealed class Newcomer`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/Simulation/Sim.cs:80-417` · Nested in [[Sim]]

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| ctor | `public Newcomer(ContentDb truth, Journal journal, bool casual = false)` | 89 |  |
| method | `public readonly List<(string a, string b)> targets = new List<(string, string)>()` | 143 |  |
| property | `public int TriedCount` | 144 |  |
| property | `public int ColdCount` | 145 |  |
| method | `public string Status(string a, string b)` | 146 |  |
| method | `public bool CanMakeNow(string m)` | 147 |  |
| method | `public bool Decide(RunState run)` | 190 | One decision. Returns true when the bench is laid and ready to ignite. |
| method | `public bool DecideCasual(RunState run, Random rng)` | 219 | The casual player: lays a recipe it already knows when it sees one, then drops cards on free tiles at random, never at that recipe's cost. No experiments, no hints followed; offers and events are taken at random. |
| method | `public void Learn(IgniteOutcome outcome, BenchRules rules)` | 405 | A pair that did nothing is crossed off, unless the journal says one of the two is waiting for more heat than there was round them: then it stays open, to be tried again in livelier company. |

## Uses
[[AutoMove]], [[AutoPlayer]], [[Bench]], [[BenchRules]], [[ChainPlanner]], [[ContentData]], [[ContentDb]], [[IgniteOutcome]], [[IgniteResolver]], [[Journal]], [[RunPhase]], [[RunState]]
