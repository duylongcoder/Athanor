---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/AmbienceSpots.cs
tags: [code/game, kind/class]
aliases: []
---

# AmbienceSpots

`public sealed class AmbienceSpots` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/AmbienceSpots.cs:23-56`

> The small one-shot sounds that go with a group of depths (a drip, a breath, a creak, a flicker). One timer per rule; a rule runs only while the run is in its group and active is true. Time does not pass while inactive, so nothing bursts on return, and one Tick plays at most one sound per rule.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public Func<float> Rng = ()` | 34 | The random source (0..1); tests replace it. |
| method | `public void Tick(float dt, int group, bool active)` | 40 | Advance by seconds in group . |

## Uses
[[Cue]], [[Rng]], [[Sfx]], [[SpotTimer]]

## Used by
[[SfxLibraryBuilder]], [[SoundDirector]]

## Tested by
[[AmbienceSpotsTests]]
