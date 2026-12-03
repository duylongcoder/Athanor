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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:82-92`

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int version = 1, rewardSeed` | 84 |  |
| field | `public int runsStarted, runsWon, wonNoRedraw, depthReached, ignites, chainLongest, comboLargest` | 85 |  |
| field | `public long bestIgnite` | 86 |  |
| field | `public string[] completed, unlockedStarters, unlockedCatalysts` | 87 |  |
| field | `public RewardLogData[] rewards` | 88 |  |
| field | `public string lastLore` | 89 |  |
| field | `public string[] planted` | 91 | WorldSeed ids in the order they were first made (the seed page). Absent in older saves: JsonUtility leaves it null, which loads as empty. |

## Used by
[[Profile]], [[Save]], [[Sim]]

## Tested by
[[LoreTests]], [[Phase3Tests]], [[RulesTests]], [[RunStateTests]], [[SaveTests]], [[WeeklyRunTests]]
