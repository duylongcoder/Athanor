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

`public sealed class JournalPages`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/JournalPages.cs:28-89`

> The journal's page model: materials grouped by rarity band, ordered tier then id (ordinal), starters first in Common. WorldSeed materials are left out (the Worldseed is never shown before the ending). The view only displays this.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int PerPage = 60` | 31 | Cells per page: the journal grid is 10 columns by 6 rows. |
| field | `public const string StarterKey =` | 32 |  |
| method | `public static string TitleKeyOf(string rarity)` | 34 | The Lang key of a band title: ui.journal.band.common ... ui.journal.band.mythic. |
| property | `public IReadOnlyList<JournalPage> Pages` | 36 |  |
| method | `public static JournalPages Build(ContentDb db, int perPage = PerPage)` | 47 | Build the pages. A band bigger than perPage splits into continuation pages (same title, Part 1..). |
| method | `public static string[] SeedIds(ContentDb db)` | 68 | The WorldSeed materials, by id: for the seed page only, never the main journal. |
| method | `public static int RecipeTotal(ContentDb db)` | 72 | How many recipes the player-visible reaction counters total: all but those that make a WorldSeed (never shown before the ending). 84 on the real content. |
| method | `public static int RecipesFound(ContentDb db, Journal journal)` | 75 | How many of those recipes the journal knows: a known seed recipe counts for the seed page only. |
| method | `public static bool MakesSeed(ContentDb db, RecipeData r)` | 78 | True when the recipe's result is a WorldSeed: the recipe is not part of the journal counters or goals. |
| method | `public int PageOf(string materialId)` | 81 | Page index of a material, or -1 when it is not in the journal (unknown, or a WorldSeed). |
| method | `public int IndexInPage(string materialId)` | 83 | Cell index of a material inside its page, or -1. |
| property | `public int Count` | 85 | How many materials the journal lists (the "found" total). |

## Uses
[[ContentDb]], [[Journal]], [[JournalPage]], [[Rarities]]

## Used by
[[GameManager]], [[HudView]], [[JournalPage]], [[JournalShots]], [[JournalView]], [[Profile]], [[RunOverView]]

## Tested by
[[JournalPagesTests]], [[JournalRecipeIconTests]], [[JournalSeedPageTests]], [[JournalViewPagingTests]], [[PrefabBakeTests]]
