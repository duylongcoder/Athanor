using System;
using System.Collections.Generic;
using System.Linq;

namespace Athanor.Gameplay
{
    // The risks of a run (design 2026-12-11): Overheat on the bench, the sealed card beside a catalyst offer, and carrying a WorldSeed down.
    // Each has dice of its own, split from the run's seed, so the hands, offers and events of a seed are dealt as they were without them (H7).
    public sealed partial class RunState
    {
        readonly RiskData risk;
        readonly Rng heatRng, crackRng, sealRng;
        bool clearedWithSeed;                    // the open seed choice follows a cleared depth
        CatalystData under;                      // the card under the seal; null: ash
        List<CatalystData> sealedPool;           // null: no sealed card on offer

        /// <summary>The risk rules of this run; null for one begun without them (an old save, or content that has none).</summary>
        public RiskData Risk => risk;

        // ---- Overheat -----------------------------------------------------------------------------

        public OverheatMode Overheat { get; private set; }

        /// <summary>Changes how Overheat plays from here on (the tutorial's steps). It is kept in the save like a move.</summary>
        public void SetOverheat(OverheatMode mode)
        {
            if (mode == Overheat) return;
            Overheat = mode;
            Record(RunActionKind.SetOverheat, (int)mode);
        }

        /// <summary>
        /// What each of the nine tiles says before an Ignite, for this layout (the bench as it stands when null). Only what the player
        /// knows goes in: the heat, and the reactions in the journal. So a pair not found yet says the same whether or not it reacts.
        /// </summary>
        public HeatMark[] HeatPreview(string[] tiles = null)
        {
            tiles = tiles ?? Bench.Tiles;
            var marks = new HeatMark[Bench.TileCount];
            if (risk == null || Overheat == OverheatMode.Off) return marks;
            var known = ChainPlanner.Plan(tiles, db, Rules, false, journal).Steps;
            for (int t = 0; t < Bench.TileCount; t++)
            {
                if (tiles[t] == null || Rules.Kiln[t] || RiskRules.Over(risk, ChainPlanner.Heat(tiles, t, db, Rules), 0) == 0) continue;
                marks[t].Hot = Rules.Around(t).Any(n => tiles[n] != null && !journal.IsKnown(tiles[t], tiles[n])
                    && !known.Any(s => s.Tiles.Contains(t) && s.Tiles.Contains(n)));
            }
            foreach (var hub in known.GroupBy(s => s.Hub))
            {
                int over = hub.Max(s => RiskRules.Over(risk, s.Heat, s.Recipe.minReactivity));
                marks[hub.Key] = over == 0 ? default : new HeatMark { Hot = true, Surge = RiskRules.Surge(risk, over), Blast = RiskRules.Blast(risk, over) };
            }
            return marks;
        }

        // ---- carrying the seed --------------------------------------------------------------------

        /// <summary>The WorldSeed in the seed slot (it never goes on the rack), or null. A second one made meanwhile scores but is not kept.</summary>
        public string SeedHeld { get; private set; }
        /// <summary>The depth the held seed was made at; 0 when none was made.</summary>
        public int SeedDepth { get; private set; }
        /// <summary>The depth the seed was planted at, which won the run; 0 when it was not.</summary>
        public int PlantDepth { get; private set; }
        /// <summary>The seed cracked, which lost the run. MadeSeed still names it.</summary>
        public bool Cracked { get; private set; }
        /// <summary>Crack rolls taken so far.</summary>
        public int CrackRolls { get; private set; }

        /// <summary>What every reaction's score is multiplied by for carrying the seed; 1 with none.</summary>
        public double CarryMult => SeedHeld == null ? 1 : 1 + risk.carryPercent / 100.0 * (Depth - SeedDepth);

        /// <summary>At a seed choice: the depth is cleared, so carrying on leads down. False: the seed was made mid-depth and this depth goes on.</summary>
        public bool SeedChoiceDescends => Phase == RunPhase.SeedChoice && clearedWithSeed;

        /// <summary>At a seed choice: there is a way on. False when the seed came with the last trial of a depth not cleared: only planting is left.</summary>
        public bool CanCarry => Phase == RunPhase.SeedChoice && (clearedWithSeed || TrialsLeft > 0 || HasSecondChance);

        /// <summary>The depth after which the held seed is next rolled for; 0 when no roll is left before the last depth, or no seed is held.</summary>
        public int NextCrackDepth
        {
            get
            {
                if (SeedHeld == null || Phase == RunPhase.Won) return 0;
                int from = Phase == RunPhase.DepthCleared ? Depth + 1 : Depth;   // this depth's roll is behind it
                int next = (from + risk.crackEvery - 1) / risk.crackEvery * risk.crackEvery;
                return next < db.FinalDepth ? next : 0;
            }
        }
        /// <summary>The chance in percent that the next roll cracks the seed; 0 when none is left.</summary>
        public int NextCrack => NextCrackDepth == 0 ? 0 : RiskRules.Crack(risk, CrackRolls + 1);
        /// <summary>At a seed choice: carrying on rolls NextCrack at once.</summary>
        public bool CrackRollsNow => SeedChoiceDescends && NextCrackDepth == Depth;

        /// <summary>The seed choice: plants the seed, which wins the run.</summary>
        public void PlantSeed()
        {
            if (Phase != RunPhase.SeedChoice) throw new InvalidOperationException("no seed choice is open");
            Record(RunActionKind.PlantSeed);
            Plant();
        }

        /// <summary>
        /// The seed choice: carries the seed on. After a cleared depth that is a multiple of crackEvery it is rolled for first; a crack
        /// loses the run and gives false. Carried into the last depth, it is planted there.
        /// </summary>
        public bool CarrySeed()
        {
            if (!CanCarry) throw new InvalidOperationException("the seed cannot be carried on now");
            Record(RunActionKind.CarrySeed);
            if (CrackRollsNow)
            {
                CrackRolls++;
                if (RiskRules.Hits(RiskRules.Roll(crackRng), RiskRules.Crack(risk, CrackRolls)))
                {
                    SeedHeld = null; Cracked = true; Phase = RunPhase.Lost;
                    return false;
                }
            }
            if (clearedWithSeed && Depth + 1 == db.FinalDepth) { Depth++; Expire(); Plant(); }
            else GoOn(clearedWithSeed);
            return true;
        }

        void Plant() { PlantDepth = Depth; Phase = RunPhase.Won; }

        // ---- the sealed card ----------------------------------------------------------------------

        /// <summary>A fourth card lies face down beside this catalyst offer. FlipSealed takes it instead of the open ones.</summary>
        public bool HasSealed => sealedPool != null;

        void Seal()
        {
            if (risk == null) return;
            var pool = db.Catalysts.Where(c => IsOpen(c.id) && catalysts.All(h => h.id != c.id) && offer.All(o => o.id != c.id)).ToList();
            if (pool.Count == 0) return;
            string rarity = RiskRules.OneUp(db.PickCatalyst(pool, sealRng).rarity);
            if (RiskRules.Hits(RiskRules.Roll(sealRng), RiskRules.SealedLegendary(risk, Depth))) rarity = Rarities.Legendary;
            var cards = RiskRules.Nearest(pool, rarity);
            under = cards[sealRng.Range(cards.Count)];
            if (RiskRules.Hits(RiskRules.Roll(sealRng), risk.ash)) under = null;
            sealedPool = pool;
        }

        /// <summary>What may be under the seal and how likely, ash (Risk.ash percent) left out: the shares add up to 1. Never says which card it is.</summary>
        public List<(CatalystData card, double share)> SealedOdds()
        {
            var odds = new List<(CatalystData, double)>();
            if (!HasSealed) return odds;
            double legendary = RiskRules.SealedLegendary(risk, Depth) / 100.0, total = sealedPool.Sum(c => (double)db.RarityWeight(c.rarity));
            void Add(string rarity, double p)
            {
                var cards = RiskRules.Nearest(sealedPool, rarity);
                foreach (var c in cards) odds.Add((c, p / cards.Count));
            }
            Add(Rarities.Legendary, legendary);
            foreach (var c in sealedPool)
                Add(RiskRules.OneUp(c.rarity), (1 - legendary) * (total > 0 ? db.RarityWeight(c.rarity) / total : 1.0 / sealedPool.Count));
            return odds.GroupBy(o => o.Item1).Select(g => (g.Key, g.Sum(o => o.Item2))).ToList();
        }

        /// <summary>
        /// Turns the sealed card over in place of the open ones: it is then the whole offer, to settle with ChooseCatalyst as ever, or
        /// null for ash: nothing is on offer and ChooseCatalyst(null) goes on.
        /// </summary>
        public CatalystData FlipSealed()
        {
            if (Phase != RunPhase.DepthCleared || !HasSealed) throw new InvalidOperationException("no sealed card is on offer");
            Record(RunActionKind.FlipSealed);
            sealedPool = null;
            offer = new List<CatalystData>();
            if (under != null) offer.Add(under);
            return under;
        }
    }
}
