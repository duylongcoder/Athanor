using System;
using System.Collections.Generic;
using System.Linq;

namespace Athanor.Gameplay
{
    /// <summary>How Overheat plays in a run. The tutorial turns it Off, then NoBlast (real odds shown, nothing explodes), then On.</summary>
    public enum OverheatMode { On, NoBlast, Off }

    /// <summary>
    /// What the bench says about one tile before the Ignite. Hot: the heat there can overheat a reaction. Surge and Blast: its chances in
    /// percent, null when the player has not found the reaction yet (a "?"), whether or not there is one to find.
    /// </summary>
    public struct HeatMark
    {
        public bool Hot;
        public int? Surge, Blast;
    }

    /// <summary>One ending chapter drawn by planting a seed. Number: 1 to 8, the story's order. New: not held before.</summary>
    public sealed class ChapterDraw
    {
        public string Seed, Rarity;
        public int Number;
        public bool New;
    }

    /// <summary>The sums of the risk rules (SecondBrain 01-Design/2026-12-11-risk-and-deep-endgame-design.md). All chances are whole percents.</summary>
    public static class RiskRules
    {
        /// <summary>Faces of the dice every risk roll uses: a hundredth of a percent each.</summary>
        const int Faces = 10000;

        /// <summary>One roll, as a number below 10000: it comes under a chance of p percent when it is below p * 100.</summary>
        public static int Roll(Rng dice) => dice.Range(Faces);
        public static bool Hits(int roll, int percent) => roll < percent * (Faces / 100);

        // ---- Overheat -----------------------------------------------------------------------------

        /// <summary>How far past the overheat line a reaction is (1: just on it); 0 when it is not overheated, or with no risk rules.</summary>
        public static int Over(RiskData r, int heat, int minReactivity) =>
            r == null ? 0 : Math.Max(0, heat - Math.Max(minReactivity, r.heatFloor) - r.heatOver + 1);
        public static int Surge(RiskData r, int over) => Math.Min(r.surgeCap, r.surgePer * over);
        public static int Blast(RiskData r, int over) => Math.Min(r.blastCap, r.blastPer * over);

        // ---- carrying the seed --------------------------------------------------------------------

        /// <summary>The chance that the n-th roll (from 1) cracks the seed.</summary>
        public static int Crack(RiskData r, int n) => Math.Min(r.crackCap, r.crackBase + r.crackStep * (n - 1));

        // ---- the sealed card ----------------------------------------------------------------------

        static readonly string[] CardRarities = { Rarities.Common, Rarities.Uncommon, Rarities.Rare, Rarities.Legendary };

        /// <summary>The chance that the sealed card is Legendary outright, likelier the deeper.</summary>
        public static int SealedLegendary(RiskData r, int depth) => Math.Min(r.sealedLegendaryCap, r.sealedLegendaryPer * depth);

        /// <summary>One rarity above an ordinary draw.</summary>
        public static string OneUp(string rarity) =>
            CardRarities[Math.Min(CardRarities.Length - 1, Array.IndexOf(CardRarities, Rarities.Of(rarity)) + 1)];

        /// <summary>The cards of that rarity in the pool; with none left, of the nearest rarity above that has some, then below.</summary>
        public static List<CatalystData> Nearest(List<CatalystData> pool, string rarity)
        {
            int at = Array.IndexOf(CardRarities, rarity);
            foreach (int k in Enumerable.Range(at, CardRarities.Length - at).Concat(Enumerable.Range(0, at).Reverse()))
            {
                var found = pool.FindAll(c => Rarities.Of(c.rarity) == CardRarities[k]);
                if (found.Count > 0) return found;
            }
            return pool;
        }

        // ---- ending chapters ----------------------------------------------------------------------

        /// <summary>How many chapters planting at this depth draws.</summary>
        public static int ChapterDraws(RiskData r, int depth) => Math.Min(r.chapterMax, 1 + depth / r.chapterEvery);
        /// <summary>The chance of a rare chapter, 1% a depth.</summary>
        public static int RareChapter(RiskData r, int depth) => Math.Min(r.chapterRareCap, depth);
        /// <summary>The chance of a legendary chapter, 1% for every depth past chapterLegendaryFrom.</summary>
        public static int LegendaryChapter(RiskData r, int depth) => Math.Min(r.chapterLegendaryCap, Math.Max(0, depth - r.chapterLegendaryFrom));

        /// <summary>The chapters of one seed, all rarities together (8). They are numbered from 1: the ordinary, then the rare, then the legendary.</summary>
        public static int ChapterCount(RiskData r) => r.chaptersCommon + r.chaptersRare + r.chaptersLegendary;
        public static string ChapterRarity(RiskData r, int number) =>
            number <= r.chaptersCommon ? Rarities.Common : number <= r.chaptersCommon + r.chaptersRare ? Rarities.Rare : Rarities.Legendary;

        /// <summary>
        /// Draws the chapters of a planting. held: the numbers already collected of this seed; a drawn rarity gives one not held first,
        /// and one held (nothing new) only when it has no other. Two rolls a chapter, whatever is held.
        /// </summary>
        public static List<ChapterDraw> DrawChapters(RiskData r, string seed, int depth, IEnumerable<int> held, Rng dice)
        {
            var have = new HashSet<int>(held);
            var drawn = new List<ChapterDraw>();
            int legendary = LegendaryChapter(r, depth), rare = RareChapter(r, depth);
            for (int k = ChapterDraws(r, depth); k > 0; k--)
            {
                int roll = Roll(dice);
                string rarity = Hits(roll, legendary) ? Rarities.Legendary : Hits(roll, legendary + rare) ? Rarities.Rare : Rarities.Common;
                var all = Enumerable.Range(1, ChapterCount(r)).Where(n => ChapterRarity(r, n) == rarity).ToList();
                var missing = all.Where(n => !have.Contains(n)).ToList();
                var from = missing.Count > 0 ? missing : all;
                int number = from[dice.Range(from.Count)];
                drawn.Add(new ChapterDraw { Seed = seed, Number = number, Rarity = rarity, New = have.Add(number) });
            }
            return drawn;
        }
    }
}
