---
generated: true
type: code
layer: Gameplay
kind: struct
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/Risk.cs
tags: [code/gameplay, kind/struct]
aliases: []
---

# HeatMark

`public struct HeatMark`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Risk.cs:14-18`

> What the bench says about one tile before the Ignite. Hot: the heat there can overheat a reaction. Surge and Blast: its chances in percent, null when the player has not found the reaction yet (a "?"), whether or not there is one to find.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public bool Hot` | 16 |  |
| field | `public int? Surge, Blast` | 17 |  |

## Used by
[[BenchView]], [[OverheatMark]], [[RunState]]

## Tested by
[[OverheatMarkTests]], [[RiskRulesTests]]
