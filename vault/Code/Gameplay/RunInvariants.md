---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/RunInvariants.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# RunInvariants

`public static class RunInvariants`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/RunInvariants.cs:10-99`

> The hard rules of a run. Catalysts, aspects and events may be mixed freely, in any number; what keeps the game sound is that these hold after every move, whatever was mixed. They are checked here (and fuzzed by RunInvariantsTests), not by tuning one item against another. Each method returns null when the rule holds, or a sentence naming the rule broken.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int MaxShutTiles = 3` | 13 | Shape: the most tiles shut at once (one Cold aspect plus two event blocks). |
| method | `public static string Check(RunState run, ContentDb db)` | 16 | The state rules: counters in range, the bench still playable, the satchel never thinned below a hand. |
| method | `public static string CheckTargets(ContentDb db)` | 60 | The depth targets (H10): every depth before the last asks more than the one before it and stays inside a long; the last asks none. |
| method | `public static string CheckIgnite(IgniteOutcome o, int placed)` | 72 | The rules of one Ignite: every reaction scores within range, the chain ends, nothing is made from nothing, an explosion leaves nothing. |

## Uses
[[Bench]], [[ContentDb]], [[IgniteOutcome]], [[IgniteResolver]], [[RunPhase]], [[RunState]]

## Tested by
[[CatalystSwapTests]], [[RiskRulesTests]], [[RunInvariantsTests]], [[TimedAspectTests]], [[TimedCatalystTests]]
