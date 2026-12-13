using System.Linq;

namespace Athanor.Gameplay
{
    /// <summary>
    /// The hard rules of a run. Catalysts, aspects and events may be mixed freely, in any number; what keeps the game sound is
    /// that these hold after every move, whatever was mixed. They are checked here (and fuzzed by RunInvariantsTests), not by
    /// tuning one item against another. Each method returns null when the rule holds, or a sentence naming the rule broken.
    /// </summary>
    public static class RunInvariants
    {
        /// <summary>Shape: the most tiles shut at once (one Cold aspect plus two event blocks).</summary>
        public const int MaxShutTiles = 3;

        /// <summary>The state rules: counters in range, the bench still playable, the satchel never thinned below a hand.</summary>
        public static string Check(RunState run, ContentDb db)
        {
            if (run.TrialsLeft < 0) return "H4 trials left is negative: " + run.TrialsLeft;
            if (run.Catalysts.Count > db.Rules.catalystSlots) return "H9 the run holds " + run.Catalysts.Count + " catalysts, more than " + db.Rules.catalystSlots;
            if (run.Catalysts.Select(c => c.id).Distinct().Count() != run.Catalysts.Count) return "H9 a catalyst is held twice";
            foreach (var c in run.Catalysts)
            {
                int left = run.CatalystDepthsLeft(c);
                if (c.depths > 0 && (left < 1 || left > c.depths)) return "H9 timed catalyst " + c.id + " has " + left + " depths left of " + c.depths;
            }
            if (run.Aspects.Select(a => a.Data.id).Distinct().Count() != run.Aspects.Count) return "H4 an aspect is held twice";
            var held = run.Aspects.SelectMany(a => a.Tiles).ToList();
            if (held.Distinct().Count() != held.Count) return "H4 two aspects share a tile";
            foreach (var a in run.Aspects)
                if (a.LastDepth > 0 && run.AspectDepthsLeft(a) < 1) return "H4 timed aspect " + a.Data.id + " outlived its last depth " + a.LastDepth;
            if (run.RedrawsLeft < 0) return "H4 redraws left is negative: " + run.RedrawsLeft;
            if (run.Potency < 0) return "H1 run potency is negative: " + run.Potency;
            if (run.HandSize < db.Rules.handMin) return "H4 hand size " + run.HandSize + " is under the minimum " + db.Rules.handMin;
            int rack = run.Hand.Count(id => db.Material(id).tier > 0);
            if (run.Phase == RunPhase.Playing && rack > db.Rules.rackSize) return "H4 the rack holds " + rack + ", more than " + db.Rules.rackSize;
            int shut = run.Rules.Blocked.Count(b => b);
            if (shut > MaxShutTiles) return "H4 " + shut + " tiles are shut, more than " + MaxShutTiles;
            if (run.Rules.Blocked[Bench.Centre]) return "H4 the centre tile is shut (the 5-item recipes need it)";
            if (run.SatchelSize < db.Rules.handMin + 2) return "H5 the satchel holds " + run.SatchelSize + ", under a hand and two";
            string seed = CheckSeed(run, db);
            if (seed != null) return seed;
            if (run.Phase == RunPhase.Playing && !Playable(run)) return "H8 the bench cannot be ignited with this hand";
            return null;
        }

        /// <summary>The seed slot (H11): a seed is there, never in the hand, from the depth it was made until it is planted or cracks.</summary>
        static string CheckSeed(RunState run, ContentDb db)
        {
            if (run.Risk == null) return run.SeedHeld == null ? null : "H11 a run without the risk rules holds a seed";
            if (run.Hand.Any(db.IsUltimate)) return "H11 a seed is in the hand, not in its slot";
            if (run.SeedHeld != null && (!db.IsUltimate(run.SeedHeld) || run.SeedDepth < 1 || run.SeedDepth > run.Depth)) return "H11 the seed slot holds " + run.SeedHeld + " from depth " + run.SeedDepth;
            if (run.SeedHeld == null && (run.Phase == RunPhase.SeedChoice || run.Phase == RunPhase.Won)) return "H11 " + run.Phase + " without a seed";
            if (run.SeedHeld != null && run.Phase == RunPhase.Playing && run.Depth == db.FinalDepth) return "H11 a seed is carried past its planting at the last depth";
            if (run.Cracked && (run.Phase != RunPhase.Lost || run.SeedHeld != null)) return "H11 the seed cracked and the run goes on";
            if ((run.Phase == RunPhase.Won) != (run.PlantDepth > 0)) return "H11 planted at " + run.PlantDepth + " in phase " + run.Phase;
            return null;
        }

        /// <summary>The depth targets (H10): every depth before the last asks more than the one before it and stays inside a long; the last asks none.</summary>
        public static string CheckTargets(ContentDb db)
        {
            for (int d = 1; d < db.FinalDepth; d++)
            {
                long t = db.TargetFor(d);
                if (t < 1 || t == long.MaxValue) return "H10 depth " + d + " asks " + t;
                if (d > 1 && t <= db.TargetFor(d - 1)) return "H10 depth " + d + " asks " + t + ", no more than depth " + (d - 1);
            }
            return db.TargetFor(db.FinalDepth) == 0 ? null : "H10 the last depth asks " + db.TargetFor(db.FinalDepth);
        }

        /// <summary>The rules of one Ignite: every reaction scores within range, the chain ends, nothing is made from nothing, an explosion leaves nothing.</summary>
        public static string CheckIgnite(IgniteOutcome o, int placed)
        {
            int reactions = 0, consumed = 0; long sum = 0;
            foreach (var e in o.Events)
            {
                if (e.Potency < 0 || e.Potency > IgniteResolver.MaxReactionPotency) return "H1 a reaction scored " + e.Potency;
                sum += e.Potency;
                if (e.Result == null) continue;
                reactions++; consumed += e.Tiles.Length - 1;
            }
            if (sum != o.Gained) return "H1 the Ignite gained " + o.Gained + " but its reactions add up to " + sum;
            if (reactions > Bench.TileCount - 1) return "H2 the chain ran " + reactions + " reactions";
            int standing = o.Final.Count(t => t != null);
            if (o.Exploded) return o.Gained == 0 && standing == 0 ? null : "H12 an exploded Ignite scored " + o.Gained + " and left " + standing + " materials";
            if (standing != placed - consumed) return "H3 " + standing + " materials stand after the chain, expected " + (placed - consumed);
            return null;
        }

        /// <summary>The hand (with what is already laid) can put two materials on two touching open tiles, so Ignite is always possible.</summary>
        static bool Playable(RunState run)
        {
            if (run.Hand.Count + run.Bench.Count < 2) return false;
            for (int a = 0; a < Bench.TileCount; a++)
                for (int b = a + 1; b < Bench.TileCount; b++)
                    if (!run.Rules.Blocked[a] && !run.Rules.Blocked[b] && run.Rules.Touch(a, b)) return true;
            return false;
        }
    }
}
