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

# Beat

`public sealed class Beat`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs:95-127` · Nested in [[IgniteSequence]]

> The numbers of the approved mock (visual-2026-12, linkNew and met).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public Tier[] tiers =` | 97 |  |
| property | `public Tier blast = new Tier` | 103 |  |
| field | `public float hugeShare = 0.4f` | 105 | A reaction worth this share of the depth's target is a very large one. |
| field | `public float chargeStep = 0.02f, chargeFloor = 0.16f, waitStep = 0.05f, waitFloor = 0.2f` | 107 | Each link of a chain charges this much faster, down to chargeFloor, and waits this much less at its end. |
| field | `public float scoreWait = 0.42f, linkWait = 0.42f, blastWait = 1.5f, metBefore = 0.3f, metWait = 1` | 109 | From the burst to the counter, from there to the next link, after a Blast, before and after the target's moment. |
| field | `public float shakeFade = 14, flashSeconds = 0.25f, wordSeconds = 1, bigWordSeconds = 1.3f, tick = 0.07f` | 110 |  |
| field | `public float metShake = 4, metFlash = 0.25f, metHeat = 1.6f` | 112 | The target's moment: shake, flash and candle flare. |
| field | `public Color points = Hex(0xffe27a), combo = Hex(0xff9a5a), surge = Hex(0xffb04a), blastWord = Hex(0xff6a3a), blastFlash = Hex(0xffb070), gold = Hex(0` | 113 |  |
| property | `public Color[] chain =` | 116 | The chain's word, warmer with each link (the last one stays). |
| field | `public float sparkGlow = 2.2f` | 118 | Past 1, so sparks bloom. |
| property | `public Vector2[] candles =` | 120 | The wicks of the four candles on the bench and the wall (art pixels), and where the target's word stands. |
| field | `public Vector2 metWord = new Vector2(320, 108)` | 121 |  |
| field | `public Vector2 wordSpan = new Vector2(176, 464)` | 123 | The words keep between the HUD's two panels (art x). |
| field | `public int dimOrder = 60, orbOrder = 140, sparkOrder = 150, wordOrder = 170, lightOrder = 172` | 124 |  |

## Uses
[[Tier]]
