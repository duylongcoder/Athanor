using System;
using System.Linq;

namespace Athanor.Gameplay
{
    /// <summary>
    /// What the journal's pages list. WorldSeed materials and the recipes that make them are left out of the materials page and of every counter:
    /// they belong to the seeds page. The view only displays this.
    /// </summary>
    public static class JournalPages
    {
        /// <summary>Materials the one grid holds: 10 columns by 8 rows.</summary>
        public const int Capacity = 80;

        /// <summary>The ids of the materials page, in order: starters, then by rarity, tier and id (ordinal).</summary>
        public static string[] Materials(ContentDb db) =>
            db.Materials.Where(m => Rarities.RarityOf(m) != Rarities.WorldSeed)
                .OrderBy(m => Rarities.Rank(Rarities.RarityOf(m))).ThenBy(m => m.tier).ThenBy(m => m.id, StringComparer.Ordinal).Select(m => m.id).ToArray();

        /// <summary>Every reaction a material's page counts: the ones it goes into and the ones that make it, in content order.</summary>
        public static RecipeData[] ReactionsOf(ContentDb db, string material) =>
            db.Recipes.Where(r => !MakesSeed(db, r) && (r.result == material || r.items.Contains(material))).ToArray();

        /// <summary>The WorldSeed materials, by id: for the seeds page only, never the materials page.</summary>
        public static string[] SeedIds(ContentDb db) =>
            db.Materials.Where(m => Rarities.RarityOf(m) == Rarities.WorldSeed).Select(m => m.id).OrderBy(i => i, StringComparer.Ordinal).ToArray();

        /// <summary>How many recipes the player-visible reaction counters total: all but those that make a WorldSeed (never shown before the ending). 84 on the real content.</summary>
        public static int RecipeTotal(ContentDb db) => db.Recipes.Count(r => !MakesSeed(db, r));

        /// <summary>How many of those recipes the journal knows: a known seed recipe counts for the seed page only.</summary>
        public static int RecipesFound(ContentDb db, Journal journal) => journal.KnownPairs.Count - db.Recipes.Count(r => MakesSeed(db, r) && journal.IsKnown(r.items));

        /// <summary>True when the recipe's result is a WorldSeed: the recipe is not part of the journal counters or goals.</summary>
        public static bool MakesSeed(ContentDb db, RecipeData r) => Rarities.RarityOf(db.Material(r.result)) == Rarities.WorldSeed;
    }
}
