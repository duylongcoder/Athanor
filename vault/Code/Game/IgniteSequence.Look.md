---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs
tags: [code/game, kind/struct]
aliases: []
---

# IgniteSequence.Look

`public struct IgniteSequence.Look`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs:54-78` · Nested in [[IgniteSequence]]

> Bursts, offsets, sizes and colours.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public BurstSpec fizzleBurst, sputterBurst, discoverBurst, pointsLand, rackLand` | 56 |  |
| field | `public Color fizzleFlash, sputterFlash` | 58 | Tile flash colours (alpha included): fizzle, sputter. |
| field | `public Color rackTrailTint` | 60 | Multiplied by the material's glow: the rack trail; rackLand.color too. |
| field | `public Color defaultGlow` | 62 | The glow of a material that has none. |
| field | `public Color hintText, spoiledText, lostText` | 64 | Texts: new hint, spoiled, lost. |
| field | `public Vector3 hubLift, hintTextLift, spoilTileLift, spoilTextLift, drawLift, rackLift, rackUp` | 66 | Where a reaction shows relative to its hub, and the offsets of the texts and streaks from it. |
| field | `public Vector2 lostAt` | 68 | Where the "lost" text floats. |
| field | `public float discoverShake` | 69 |  |
| field | `public float rackJitter, rackLife` | 71 | Trail sparks of a flight to the rack: jitter, life, sort order. |
| field | `public int rackTrailOrder` | 72 |  |
| field | `public float haloSize, haloAlpha, popScale, arcHeight` | 74 | The rack icon: halo size, halo alpha, pop scale, order of halo and icon, arc height. |
| field | `public int haloOrder, iconOrder` | 75 |  |
| field | `public int bigSize, bigChain` | 77 | The size and the link of the chain (from 0) that make a reaction big (see IsBig). |

## Uses
[[BurstSpec]]
