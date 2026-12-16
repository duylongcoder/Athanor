---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/RunStart.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# AspectInstance

`public sealed class AspectInstance`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/RunStart.cs:8-15`

> An aspect as held by a run (or as offered): where it sits and, for an attuned tile, which kind it favours.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public AspectData Data` | 10 |  |
| field | `public int[] Tiles = new int[0]` | 11 |  |
| field | `public string Kind` | 12 |  |
| field | `public int LastDepth` | 14 | The last depth a timed aspect (event op TempAspect) acts in; 0 for one held the whole run. |

## Uses
[[Kind]]

## Used by
[[CatalystChoiceView]], [[ChoiceShots]], [[GoldenShots]], [[HudShots]], [[RunState]], [[Wording]]
