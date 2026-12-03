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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/AmbienceSpots.cs:22-55`

> The small one-shot sounds that go with the window picture (a drip, a breath, a creak, a flicker). One timer per rule; a rule runs only while its picture is the one showing and active is true. Time does not pass while inactive, so nothing bursts on return, and one Tick plays at most one sound per rule. The picture's period is not read: the timers free-run (see sound-direction.md).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public Func<float> Rng = ()` | 33 | The random source (0..1); tests replace it. |
| method | `public void Tick(float dt, int view, bool active)` | 39 | Advance by seconds with window picture (0: the night sky, none). |

## Uses
[[Cue]], [[Rng]], [[Sfx]], [[SpotTimer]]

## Used by
[[SfxLibraryBuilder]], [[SoundDirector]]

## Tested by
[[AmbienceSpotsTests]]
