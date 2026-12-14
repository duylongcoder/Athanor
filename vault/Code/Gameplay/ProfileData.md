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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:135-147`

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int version = 1, rewardSeed` | 137 |  |
| field | `public int runsStarted, runsWon, wonNoRedraw, depthReached, ignites, chainLongest, comboLargest` | 138 |  |
| field | `public long bestIgnite` | 139 |  |
| field | `public string[] completed, unlockedStarters, unlockedCatalysts` | 140 |  |
| field | `public RewardLogData[] rewards` | 141 |  |
| field | `public string lastLore` | 142 |  |
| field | `public string[] planted` | 144 | WorldSeed ids in the order they were first made (the seed page). Absent in older saves: JsonUtility leaves it null, which loads as empty. |
| field | `public SeedLogData[] seeds` | 146 | What each planted seed gave (best depth, ending chapters). Absent in saves from before the chapters: loads as none. |

## Used by
[[JournalShots]], [[Profile]], [[Save]], [[Sim]]

## Tested by
[[JournalSeedPageTests]], [[LoreTests]], [[Phase3Tests]], [[RiskRulesTests]], [[RulesTests]], [[RunStateTests]], [[SaveTests]], [[WeeklyRunTests]]
