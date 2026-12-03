---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/ContentData.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# ProfileData

`public class ProfileData`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:88-98`

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int version = 1, rewardSeed` | 90 |  |
| field | `public int runsStarted, runsWon, wonNoRedraw, depthReached, ignites, chainLongest, comboLargest` | 91 |  |
| field | `public long bestIgnite` | 92 |  |
| field | `public string[] completed, unlockedStarters, unlockedCatalysts` | 93 |  |
| field | `public RewardLogData[] rewards` | 94 |  |
| field | `public string lastLore` | 95 |  |
| field | `public string[] planted` | 97 | WorldSeed ids in the order they were first made (the seed page). Absent in older saves: JsonUtility leaves it null, which loads as empty. |

## Used by
[[Profile]], [[Save]], [[Sim]]

## Tested by
[[LoreTests]], [[Phase3Tests]], [[RulesTests]], [[RunStateTests]], [[SaveTests]], [[WeeklyRunTests]]
