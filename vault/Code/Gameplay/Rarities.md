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

# Rarities

`public static class Rarities`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:111-129`

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const string Common = "Common", Uncommon = "Uncommon", Rare = "Rare", Epic = "Epic", Legendary = "Legendary", Mythic = "Mythic", WorldSeed =` | 113 |  |
| property | `public static readonly string[] All =` | 115 |  |
| method | `public static int Rank(string rarity)` | 116 |  |
| method | `public static string Of(string rarity)` | 117 |  |
| field | `public const int MaxTier = 12` | 120 | The highest material tier: the WorldSeed. |
| method | `public static string RarityOf(int tier)` | 122 | The rarity of a material tier (the one place the table lives): 0-1 Common, 2-3 Uncommon, 4-5 Rare, 6-7 Epic, 8-9 Legendary, 10-11 Mythic, 12 WorldSeed. |
| method | `public static string RarityOf(MaterialData m)` | 128 | The rarity of a material: "" for a starter (it has none), else by tier. |

## Used by
[[CardView]], [[CatalystChoiceView]], [[ContentDb]], [[GoalsView]], [[GoldenShots]], [[JournalPages]], [[JournalView]], [[Loc]], [[MaterialDefinition]], [[Profile]], [[RarityStars]], [[RunState]], [[Sim]], [[StarShots]], [[Unlocks]], [[Wording]]

## Tested by
[[ContentEnumTests]], [[ContentTests]], [[JournalPagesTests]], [[Phase3Tests]], [[PrefabBakeTests]], [[RarityFloorTests]], [[RarityReportTests]], [[RarityStarsTests]], [[RarityTests]], [[SaveTests]], [[TierThresholdTests]], [[TimedCatalystTests]]
