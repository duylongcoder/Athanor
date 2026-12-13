using System;

namespace Athanor.Gameplay
{
    /// <summary>
    /// The risk rules as a params file names them (SecondBrain: 01-Design/2026-12-11-risk-and-deep-endgame-design.md). The rules themselves
    /// are the game's own (RiskRules, RunRisk.cs); this only carries the numbers to RulesData.risk and to the bot. Defaults: the approved values.
    /// </summary>
    public sealed class RiskParams
    {
        public bool overheat { get; set; } = true;
        public int heatFloor { get; set; } = 10;
        public int heatOver { get; set; } = 8;
        public double bangPer { get; set; } = .04;
        public double bangCap { get; set; } = .40;
        public int bangMult { get; set; } = 3;
        public double boomPer { get; set; } = .03;
        public double boomCap { get; set; } = .30;
        /// <summary>The bot does not press Ignite on a bench more likely than this to explode.</summary>
        public double boomLimit { get; set; } = .15;

        /// <summary>False: the bot plants every WorldSeed at once.</summary>
        public bool carry { get; set; } = true;
        public int crackEvery { get; set; } = 5;
        public double crackA { get; set; } = .05;
        public double crackB { get; set; } = .07;
        public double crackCap { get; set; } = .60;
        public double carryMult { get; set; } = .5;
        /// <summary>The bot plants when the next crack roll is likelier than this. 0: plants at once; 1: only when it cannot carry on.</summary>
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
        public int chapterEvery { get; set; } = 40;
        public int chapterMax { get; set; } = 3;

        /// <summary>The game rolls whole percents (H7): a finer chance is rounded.</summary>
        static int Percent(double share) => (int)Math.Round(share * 100);

        public RiskData ToData() => new RiskData
        {
            heatFloor = heatFloor, heatOver = overheat ? heatOver : 100_000,   // off: a line no bench reaches
            surgePer = Percent(bangPer), surgeCap = Percent(bangCap), surgeMult = bangMult, blastPer = Percent(boomPer), blastCap = Percent(boomCap),
            crackEvery = crackEvery, crackBase = Percent(crackA), crackStep = Percent(crackB), crackCap = Percent(crackCap), carryPercent = Percent(carryMult),
            ash = Percent(ash), sealedLegendaryPer = Percent(legendPer), sealedLegendaryCap = Percent(legendCap),
            chapterLegendaryFrom = legendFrom, chapterEvery = chapterEvery, chapterMax = chapterMax,
        };
    }
}
