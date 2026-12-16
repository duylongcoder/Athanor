---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs
tags: [code/game, kind/class]
aliases: []
---

# IgniteSequence

`public sealed class IgniteSequence` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs:18-491`

> The choreography of one Ignite: the chain of reactions (pull in, squeeze, hold, burst, light into the potency bar, the number runs up; in three sizes, Tier), the moment the target is met, the discovery beat and cutscene, the flight of what was made to the rack, the spent tiles and the final potency. The Ignite is settled before this plays (RunManager.SettleIgnite); nothing here decides a rule. All pace, wait and look numbers are fields of Timing, Look and Beat.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static int TierOf(ReactionEvent e, int chain, long target, float hugeShare, int bigSize, int bigChain)` | 133 | How big a reaction plays, 1 to 3: a Surge, a Blast and one worth hugeShare of the target are 3; three tiles or more, or the third link of a chain, are 2 (IsBig). |
| method | `public static bool IsBig(int size, int chain, int bigSize, int bigChain)` | 137 | A reaction that earns the bigger look: bigSize tiles or more, or the link of the chain numbered bigChain (from 0) or later. |
| method | `public static bool CrossedTarget(long before, long after, long target, bool finalDepth)` | 140 | The points that just landed took the potency over the target for the first time. The final depth has no target. |
| property | `public bool Hurry` | 159 | True once the player pressed during the Ignite: what is left of it, the wait now running too, plays fast. GameManager sets it. |
| method | `public void Bind(BenchView bench, ReactionCutscene reaction, FxRefs fx, ScreenFlow flow, WindowView window)` | 162 | Hands the sequence what it plays on. |
| method | `public IEnumerator Play(IgniteOutcome outcome, RunState run, ContentDb db, long potencyBefore, TutorialManager tutorial, bool auto)` | 178 | Plays an Ignite that is already settled: the chain, the flights to the rack, the dropped items and the final potency, then the tutorial's lines. potencyBefore is the counter's value before the Ignite. |

## Uses
[[Align]], [[Anim]], [[Bench]], [[BenchView]], [[BurstSpec]], [[ContentDb]], [[Cue]], [[Fade]], [[Flame]], [[FontKind]], [[Fx]], [[FxRefs]], [[Haptics]], [[HudView]], [[IgniteOutcome]], [[Loc]], [[Motion]], [[Px]], [[ReactionCutscene]], [[ReactionEvent]], [[RunState]], [[ScreenFlow]], [[Sfx]], [[Sparks]], [[Spawn]], [[TutorialManager]], [[WindowView]]

## Used by
[[FxShots]], [[GameManager]]

## Tested by
[[IgniteSequenceTests]], [[LayoutPinTests]]
