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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentData.cs:151-169`

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const string Common = "Common", Uncommon = "Uncommon", Rare = "Rare", Epic = "Epic", Legendary = "Legendary", Mythic = "Mythic", WorldSeed =` | 153 |  |
| property | `public static readonly string[] All =` | 155 |  |
| method | `public static int Rank(string rarity)` | 156 |  |
| method | `public static string Of(string rarity)` | 157 |  |
| field | `public const int MaxTier = 12` | 160 | The highest material tier: the WorldSeed. |
| method | `public static string RarityOf(int tier)` | 162 | The rarity of a material tier (the one place the table lives): 0-1 Common, 2-3 Uncommon, 4-5 Rare, 6-7 Epic, 8-9 Legendary, 10-11 Mythic, 12 WorldSeed. |
| method | `public static string RarityOf(MaterialData m)` | 168 | The rarity of a material: "" for a starter (it has none), else by tier. |

## Used by
[[CardView]], [[CatalystChoiceView]], [[ChoiceShots]], [[ContentDb]], [[GoalsView]], [[GoldenShots]], [[JournalPages]], [[JournalPrefabTool]], [[JournalView]], [[KitColors]], [[Loc]], [[MaterialDefinition]], [[Profile]], [[RarityStars]], [[RiskRules]], [[RunState]], [[SeedChoiceView]], [[Sim]], [[StarShots]], [[Unlocks]], [[Wording]]

## Tested by
[[ContentEnumTests]], [[ContentTests]], [[JournalPagesTests]], [[Phase3Tests]], [[PrefabBakeTests]], [[RarityFloorTests]], [[RarityReportTests]], [[RarityStarsTests]], [[RarityTests]], [[RiskRulesTests]], [[SaveTests]], [[TierThresholdTests]], [[TimedCatalystTests]]
