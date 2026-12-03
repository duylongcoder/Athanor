using System;
using System.Collections.Generic;
using System.Linq;

namespace Athanor.Gameplay
{
    /// <summary>One journal page: a rarity band (or a slice of one) of material ids, in display order.</summary>
    public sealed class JournalPage
    {
        /// <summary>The rarity band: Common to Mythic (never WorldSeed).</summary>
        public string Rarity;
        /// <summary>Lang key of the page title; a continuation page repeats it.</summary>
        public string TitleKey;
        /// <summary>0 for the first page of the band, 1.. for continuations.</summary>
        public int Part;
        /// <summary>Material ids in display order.</summary>
        public string[] Cells;
        /// <summary>How many leading cells are starters (the Common band only, else 0); the cells before this index form the starter sub-group.</summary>
        public int StarterCount;
        /// <summary>Lang key of the starter sub-title, or null when the page has no starters.</summary>
        public string StarterKey => StarterCount > 0 ? JournalPages.StarterKey : null;
    }

    /// <summary>
    /// The journal's page model: materials grouped by rarity band, ordered tier then id (ordinal), starters first in Common.
    /// WorldSeed materials are left out (the Worldseed is never shown before the ending). The view only displays this.
    /// </summary>
    public sealed class JournalPages
    {
        /// <summary>Cells per page: the journal grid is 10 columns by 6 rows.</summary>
        public const int PerPage = 60;
        public const string StarterKey = "ui.journal.band.starter";
        /// <summary>The Lang key of a band title: ui.journal.band.common ... ui.journal.band.mythic.</summary>
        public static string TitleKeyOf(string rarity) => "ui.journal.band." + rarity.ToLowerInvariant();

        public IReadOnlyList<JournalPage> Pages { get; }
        readonly Dictionary<string, (int page, int index)> where = new Dictionary<string, (int, int)>();

        JournalPages(List<JournalPage> pages)
        {
            Pages = pages;
            for (int p = 0; p < pages.Count; p++)
                for (int i = 0; i < pages[p].Cells.Length; i++) where[pages[p].Cells[i]] = (p, i);
        }

        /// <summary>Build the pages. A band bigger than perPage splits into continuation pages (same title, Part 1..).</summary>
        public static JournalPages Build(ContentDb db, int perPage = PerPage)
        {
            if (perPage < 1) throw new ArgumentOutOfRangeException(nameof(perPage));
            var pages = new List<JournalPage>();
            foreach (var band in Journalled(db).GroupBy(BandOf).OrderBy(g => Rarities.Rank(g.Key)))
            {
                var ordered = band.OrderBy(m => m.tier).ThenBy(m => m.id, StringComparer.Ordinal).ToArray();
                for (int at = 0, part = 0; at < ordered.Length; at += perPage, part++)
                {
                    var slice = ordered.Skip(at).Take(perPage).ToArray();
                    pages.Add(new JournalPage
                    {
                        Rarity = band.Key, TitleKey = TitleKeyOf(band.Key), Part = part,
                        Cells = slice.Select(m => m.id).ToArray(), StarterCount = slice.Count(m => m.starter),
                    });
                }
            }
            return new JournalPages(pages);
        }

        /// <summary>The WorldSeed materials, by id: for the seed page only, never the main journal.</summary>
        public static string[] SeedIds(ContentDb db) =>
            db.Materials.Where(m => Rarities.RarityOf(m) == Rarities.WorldSeed).Select(m => m.id).OrderBy(i => i, StringComparer.Ordinal).ToArray();

        /// <summary>How many recipes the player-visible reaction counters total: all but those that make a WorldSeed (never shown before the ending). 84 on the real content.</summary>
        public static int RecipeTotal(ContentDb db) => db.Recipes.Count(r => !MakesSeed(db, r));

        /// <summary>How many of those recipes the journal knows: a known seed recipe counts for the seed page only.</summary>
        public static int RecipesFound(ContentDb db, Journal journal) => journal.KnownPairs.Count - db.Recipes.Count(r => MakesSeed(db, r) && journal.IsKnown(r.items));

        /// <summary>True when the recipe's result is a WorldSeed: the recipe is not part of the journal counters or goals.</summary>
        public static bool MakesSeed(ContentDb db, RecipeData r) => Rarities.RarityOf(db.Material(r.result)) == Rarities.WorldSeed;

        /// <summary>Page index of a material, or -1 when it is not in the journal (unknown, or a WorldSeed).</summary>
        public int PageOf(string materialId) => materialId != null && where.TryGetValue(materialId, out var w) ? w.page : -1;
        /// <summary>Cell index of a material inside its page, or -1.</summary>
        public int IndexInPage(string materialId) => materialId != null && where.TryGetValue(materialId, out var w) ? w.index : -1;
        /// <summary>How many materials the journal lists (the "found" total).</summary>
        public int Count => where.Count;

        static IEnumerable<MaterialData> Journalled(ContentDb db) => db.Materials.Where(m => Rarities.RarityOf(m) != Rarities.WorldSeed);
        static string BandOf(MaterialData m) => Rarities.Of(Rarities.RarityOf(m));
    }
}
