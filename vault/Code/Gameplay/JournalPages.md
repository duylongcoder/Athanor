---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/JournalPages.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# JournalPages

`public static class JournalPages`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/JournalPages.cs:10-36`

> What the journal's pages list. WorldSeed materials and the recipes that make them are left out of the materials page and of every counter: they belong to the seeds page. The view only displays this.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int Capacity = 80` | 13 | Materials the one grid holds: 10 columns by 8 rows. |
| method | `public static string[] Materials(ContentDb db)` | 16 | The ids of the materials page, in order: starters, then by rarity, tier and id (ordinal). |
| method | `public static RecipeData[] ReactionsOf(ContentDb db, string material)` | 21 | Every reaction a material's page counts: the ones it goes into and the ones that make it, in content order. |
| method | `public static string[] SeedIds(ContentDb db)` | 25 | The WorldSeed materials, by id: for the seeds page only, never the materials page. |
| method | `public static int RecipeTotal(ContentDb db)` | 29 | How many recipes the player-visible reaction counters total: all but those that make a WorldSeed (never shown before the ending). 84 on the real content. |
| method | `public static int RecipesFound(ContentDb db, Journal journal)` | 32 | How many of those recipes the journal knows: a known seed recipe counts for the seed page only. |
| method | `public static bool MakesSeed(ContentDb db, RecipeData r)` | 35 | True when the recipe's result is a WorldSeed: the recipe is not part of the journal counters or goals. |

## Uses
[[ContentDb]], [[Journal]], [[Rarities]]

## Used by
[[GameManager]], [[HudView]], [[JournalShots]], [[JournalView]], [[MenuShots]], [[Profile]], [[RunOverView]]

## Tested by
[[ContentTests]], [[JournalGridTests]], [[JournalPagesTests]], [[JournalRecipeIconTests]], [[JournalSeedPageTests]], [[PrefabBakeTests]]
