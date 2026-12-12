using System;

namespace Athanor.Gameplay
{
    /// <summary>The risk rules under trial (SecondBrain: 01-Design/2026-12-11-risk-and-deep-endgame-design.md). The values are the ones the owner approved to start from.</summary>
    public sealed class RiskParams
    {
        public bool overheat { get; set; } = true;
        public int heatFloor { get; set; } = 10;
        public int heatOver { get; set; } = 8;
        public double bangPer { get; set; } = .04;
        public double bangCap { get; set; } = .40;
        public double bangMult { get; set; } = 3;
        public double boomPer { get; set; } = .03;
        public double boomCap { get; set; } = .30;
        /// <summary>The bot does not press Ignite on a bench more likely than this to explode.</summary>
        public double boomLimit { get; set; } = .15;

        /// <summary>A WorldSeed made is carried down, not won at once.</summary>
        public bool carry { get; set; } = true;
        public int crackEvery { get; set; } = 5;
        public double crackA { get; set; } = .05;
        public double crackB { get; set; } = .07;
        public double crackCap { get; set; } = .60;
        public double skillCut { get; set; } = .125;
        public double skillMax { get; set; } = .50;
        public double carryMult { get; set; } = .5;
        /// <summary>The bot plants when the next crack roll is likelier than this. 0: plants at once; 1: never plants by itself.</summary>
        public double plantAt { get; set; } = .25;
        /// <summary>While carrying, the bot goes on building toward high materials (true) or only plays for score (false).</summary>
        public bool farm { get; set; } = true;

        /// <summary>A fourth catalyst, face down, beside every offer after a cleared depth.</summary>
        public bool sealedCard { get; set; } = true;
        public double ash { get; set; } = .15;
        public double legendPer { get; set; } = .02;
        public double legendCap { get; set; } = .40;

        /// <summary>The legendary ending chapter drops only below this depth.</summary>
        public int legendFrom { get; set; } = 20;
        /// <summary>One ending chapter, and one more every so many depths, up to a most.</summary>
        public int chapterEvery { get; set; } = 15;
        public int chapterMax { get; set; } = 5;
    }

    public static class Risk
    {
        /// <summary>Null: every risk rule is off and the game plays as it does today.</summary>
        public static RiskParams P;

        /// <summary>How far past the overheat line a reaction is (1: just on it), 0 when it is not overheated.</summary>
        public static int Over(int heat, int minReactivity) =>
            P == null || !P.overheat ? 0 : Math.Max(0, heat - Math.Max(minReactivity, P.heatFloor) - P.heatOver + 1);

        public static double Bang(int x) => Math.Min(P.bangCap, P.bangPer * x);
        public static double Boom(int x) => Math.Min(P.boomCap, P.boomPer * x);

        /// <summary>The rarity under the seal: one above an ordinary draw, or Legendary outright, likelier the deeper (u: a roll in 0..1).</summary>
        public static string SealedRarity(string drawn, int depth, double u) =>
            u < Legend(depth) ? Rarity[Rarity.Length - 1] : Rarity[Math.Min(Rarity.Length - 1, Array.IndexOf(Rarity, drawn) + 1)];
        public static double Legend(int depth) => Math.Min(P.legendCap, P.legendPer * depth);
        static readonly string[] Rarity = { "Common", "Uncommon", "Rare", "Legendary" };

        /// <summary>The cards of that rarity in the pool; with none left, of the nearest rarity above that has some, then below.</summary>
        public static System.Collections.Generic.List<CatalystData> Nearest(System.Collections.Generic.List<CatalystData> pool, string rarity)
        {
            int at = Array.IndexOf(Rarity, rarity);
            for (int k = at; k < Rarity.Length; k++) { var found = pool.FindAll(c => c.rarity == Rarity[k]); if (found.Count > 0) return found; }
            for (int k = at - 1; k >= 0; k--) { var found = pool.FindAll(c => c.rarity == Rarity[k]); if (found.Count > 0) return found; }
            return pool;
        }

        public static bool Carrying => P != null && P.carry;
        public static bool RollsAfter(int depth) => depth % P.crackEvery == 0;
        /// <summary>The chance that the n-th roll (from 1) cracks the seed, with so many trials unspent at the depth just cleared.</summary>
        public static double Crack(int n, int trialsLeft) =>
            Math.Min(P.crackCap, P.crackA + P.crackB * (n - 1)) * (1 - Math.Min(P.skillMax, P.skillCut * trialsLeft));
    }
}
