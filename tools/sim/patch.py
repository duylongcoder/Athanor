"""Copies the game rules into obj/rules and adds what the game itself does not have: two what-if knobs (PLAN-R3 § 12: a chance
for the WorldSeed reaction, and a cap on Descent) and the risk rules of Risk.cs. All are off by default, so a default run plays like the game.
The game's own files are never changed. Run by sim.csproj before every build."""
import shutil
from pathlib import Path

HERE = Path(__file__).resolve().parent
SRC = HERE.parents[1] / "Athanor/Assets/Scripts/Gameplay"
DST = HERE / "obj/rules"


def sub(name, old, new):
    path = DST / name
    text = path.read_text(encoding="utf-8")
    # the game code moved under the patch: fail the build rather than simulate something else
    assert text.count(old) == 1, f"patch.py: expected exactly one `{old.strip()[:60]}` in {name}"
    path.write_text(text.replace(old, new), encoding="utf-8")


shutil.rmtree(DST, ignore_errors=True)
DST.mkdir(parents=True)
for f in SRC.glob("*.cs"):
    shutil.copy(f, DST / f.name)
shutil.copy(HERE.parents[1] / "Athanor/Assets/Editor/Simulation/Sim.cs", DST / "Sim.cs")

sub("RunState.cs", """                if (db.IsUltimate(e.Result))
                {
                    madeUltimate = true;""", """                if (db.IsUltimate(e.Result))
                {
                    if (!WhatIf.SeedTakes(Seed, Depth, TrialsLeft, db.FinalDepth)) { failedSeeds.Add(e.Result); continue; }
                    madeUltimate = true;""")
sub("RunState.cs", "            var made = new List<string>();\n",
    "            var made = new List<string>(); var failedSeeds = new List<string>();\n")
sub("RunState.cs", "            var dropped = new List<string>();\n",
    "            foreach (var f in failedSeeds) made.Remove(f);   // a failed seed crumbles\n            var dropped = new List<string>();\n")
sub("Ignite.cs", "case Effects.DepthScale: p *= 1 + c.amount * (ctx.Depth - 1); break;",
    "case Effects.DepthScale: p *= 1 + c.amount * System.Math.Min(ctx.Depth - 1, WhatIf.DescentSteps); break;")

# ---- overheat (Risk.cs): a reaction with heat to spare may bang (x3) or explode (the whole Ignite is lost)
sub("Chain.cs", "        public bool Sputter;\n", "        public bool Sputter;\n        public int Heat;   // round the hub when it fired; 0 on a kiln\n")
sub("Chain.cs", "                for (int k = 1; k < step.Tiles.Length; k++) { now[step.Tiles[k]] = null;",
    "                if (Risk.P != null && !rules.Kiln[step.Hub]) step.Heat = Heat(now, step.Hub, db, rules);\n"
    "                for (int k = 1; k < step.Tiles.Length; k++) { now[step.Tiles[k]] = null;")
sub("BenchRules.cs", "        public Func<string, bool> IsStarter;\n", "        public Func<string, bool> IsStarter;\n        public Rng Risk;                   // null: nothing is rolled (a plan or a preview)\n")
sub("Ignite.cs", "        public HintData Hint;      // on a fizzle", "        public bool Bang, Exploded;\n        public HintData Hint;      // on a fizzle")
sub("Ignite.cs", "        public bool[] Made;        // true where a material made during this Ignite still stands\n",
    "        public bool[] Made;        // true where a material made during this Ignite still stands\n        public bool Exploded; public int Overheated;\n")
sub("Ignite.cs", "            IReadOnlyList<CatalystData> catalysts, ScoreContext ctx)\n", "            IReadOnlyList<CatalystData> catalysts, ScoreContext ctx, double bang = 1)\n")
sub("Ignite.cs", "            return Saturate(p, bonus);\n", "            p *= bang;\n            return Saturate(p, bonus);\n")
sub("Ignite.cs", "                    e.Potency = Score(db, step.Recipe, step.Tiles, e.FirstThisRun, e.Discovery, chain, catalysts, ctx);\n                }\n                result.Events.Add(e);\n",
    """                    int hot = ctx.Risk == null ? 0 : Risk.Over(step.Heat, step.Recipe.minReactivity);
                    if (hot > 0)
                    {
                        result.Overheated++;
                        double u = ctx.Risk.Range(10000) / 10000.0;
                        e.Exploded = u < Risk.Boom(hot);
                        e.Bang = !e.Exploded && u < Risk.Boom(hot) + Risk.Bang(hot);
                    }
                    e.Potency = Score(db, step.Recipe, step.Tiles, e.FirstThisRun, e.Discovery, chain, catalysts, ctx, e.Bang ? Risk.P.bangMult : 1);
                }
                result.Events.Add(e);
                if (e.Exploded)
                {
                    // the chain stops here and nothing on the bench is left; what was learnt stays learnt
                    foreach (var x in result.Events) x.Potency = 0;
                    result.Final = new string[Bench.TileCount]; result.Made = new bool[Bench.TileCount]; result.Exploded = true;
                    return result;
                }
""")
sub("RunState.cs", "        public RunPhase PhaseAfter;\n", "        public RunPhase PhaseAfter;\n        public bool Exploded; public int Overheated;\n        public int StartersLost, RackGained;                // over this Ignite, for the simulator's checks\n")
sub("RunState.cs", "            aspectRng = new Rng(seed ^ 0x2545F491);\n", "            aspectRng = new Rng(seed ^ 0x2545F491);\n            riskRng = new Rng(seed ^ 0x1B873593);\n")
sub("RunState.cs", "        readonly Rng rng;\n", "        readonly Rng rng, riskRng;\n")
sub("RunState.cs", "            var resolved = IgniteResolver.Resolve(Bench, db, journal, fired, catalysts, NewContext());\n",
    "            int deckWas = SatchelSize, rackWas = hand.Count(h => !IsStarter(h));\n"
    "            var dice = NewContext(); dice.Risk = riskRng;\n"
    "            var resolved = IgniteResolver.Resolve(Bench, db, journal, fired, catalysts, dice);\n")
sub("RunState.cs", "                if (e.Result == null) continue;\n                reacted = true;\n", "                if (e.Result == null) continue;\n                reacted = true;\n                if (e.Exploded) continue;   // it made nothing\n")
sub("RunState.cs", "if (HasAspectOn(AspectEffects.Volatile, t) &&", "if (!resolved.Exploded && HasAspectOn(AspectEffects.Volatile, t) &&")
sub("RunState.cs", "            foreach (var a in aspects)\n                if (a.Data.effect == AspectEffects.Fallow", "            if (resolved.Exploded) made.Clear();   // Echo, Anchor and Salvage save nothing\n            foreach (var a in aspects)\n                if (a.Data.effect == AspectEffects.Fallow")
sub("RunState.cs", "            if (discovered && Has(Effects.FreeDiscovery)", "            if (!resolved.Exploded && discovered && Has(Effects.FreeDiscovery)")
sub("RunState.cs", "Final = resolved.Final, Made = resolved.Made };",
    "Final = resolved.Final, Made = resolved.Made,\n                Exploded = resolved.Exploded, Overheated = resolved.Overheated, StartersLost = deckWas - SatchelSize, RackGained = hand.Count(h => !IsStarter(h)) - rackWas };")

# ---- carrying the seed (Risk.cs): a WorldSeed goes to its own slot; planted it wins the run, cracked the run is lost
sub("BenchRules.cs", "        public Rng Risk; ", "        public double Carry = 1;           // carrying a seed: every reaction is worth more\n        public Rng Risk; ")
sub("Ignite.cs", "            p *= bang;\n", "            p *= bang * ctx.Carry;\n")
sub("RunState.cs", "        public Bench Bench { get; } = new Bench();\n", """        public Bench Bench { get; } = new Bench();
        public string SeedHeld { get; private set; }
        /// <summary>Where the seed was made, and where it was planted (0: not).</summary>
        public int SeedDepth { get; private set; }
        public int PlantDepth { get; private set; }
        public bool Cracked { get; private set; }
        public int CrackRolls { get; private set; }

        void Plant() { PlantDepth = Depth; Phase = RunPhase.Won; }

        /// <summary>A depth cleared with the seed in hand: plant it, or carry it on through the crack roll. True when the run goes on.</summary>
        bool CarryOn()
        {
            if (!Risk.RollsAfter(Depth)) return true;
            double c = Risk.Crack(CrackRolls + 1, TrialsLeft);
            if (c > Risk.P.plantAt) { Plant(); return false; }
            CrackRolls++;
            if (crackRng.Range(10000) / 10000.0 >= c) return true;
            Cracked = true; Phase = RunPhase.Lost;
            return false;
        }
""")
sub("RunState.cs", "        readonly Rng rng, riskRng;\n", "        readonly Rng rng, riskRng, crackRng;\n")
sub("RunState.cs", "            riskRng = new Rng(seed ^ 0x1B873593);\n", "            riskRng = new Rng(seed ^ 0x1B873593);\n            crackRng = new Rng(seed ^ 0x38495AB5);\n")
sub("RunState.cs", "Rules = Rules, TripleFirst = tripleFirst };", "Rules = Rules, TripleFirst = tripleFirst,\n            Carry = SeedHeld != null ? 1 + Risk.P.carryMult * (Depth - SeedDepth) : 1 };")
sub("RunState.cs", "                    madeUltimate = true;\n", "                    madeUltimate = true;\n                    if (Risk.Carrying && SeedHeld == null) { SeedHeld = e.Result; SeedDepth = Depth; fresh = true; }\n")
sub("RunState.cs", "bool madeUltimate = false,", "bool fresh = false, madeUltimate = false,")
sub("RunState.cs", "            var dropped = new List<string>();\n            foreach (var id in made)", "            if (Risk.Carrying) made.RemoveAll(db.IsUltimate);   // the seed has its own slot\n            var dropped = new List<string>();\n            foreach (var id in made)")
sub("RunState.cs", """            if (madeUltimate) Phase = RunPhase.Won;
            else if (Depth < db.FinalDepth && Potency >= Target) { Phase = RunPhase.DepthCleared; BuildOffer(); }
""", """            if (Risk.Carrying ? SeedHeld != null && (Risk.P.plantAt <= 0 || Depth >= db.FinalDepth) : madeUltimate) Plant();
            else if (Depth < db.FinalDepth && Potency >= Target) { if (SeedHeld == null || CarryOn()) { Phase = RunPhase.DepthCleared; BuildOffer(); } }
""")
# no trial left right after making it: carrying on would lose the run, so it is planted (a bot told never to plant does not)
sub("RunState.cs", "                else Phase = RunPhase.Lost;\n", "                else if (fresh && Risk.P.plantAt < 1) Plant();\n                else Phase = RunPhase.Lost;\n")
sub("RunState.cs", "            Depth++;\n", "            Depth++;\n            if (SeedHeld != null && Depth == db.FinalDepth) { Plant(); return; }   // the bottom: nowhere left to carry it\n")
sub("AutoPlayer.cs", "            need.Clear(); demand.Clear();\n", "            need.Clear(); demand.Clear();\n            if (run.SeedHeld != null && !Risk.P.farm) return;\n")

# ---- the sealed card (Risk.cs): flipped first, then taken, swapped in or passed over with the game's own ChooseCatalyst
sub("RunState.cs", "            offer = db.DrawCatalysts(pool, db.Rules.offerSize, rng);\n", "            offer = db.DrawCatalysts(pool, db.Rules.offerSize, rng);\n            Seal();\n")
sub("RunState.cs", "        void BuildOffer()\n", """        CatalystData under;      // the card under the seal; null: ash
        List<CatalystData> sealedPool;
        int ashHeld = -1; bool flippedFull;
        public bool HasSealed => sealedPool != null;
        public int SealedOffered, SealedTaken, SealedAsh, SealedFull, SealedTakenFull, SealedSwapped, LostToAsh;   // counts, for the report

        void Seal()
        {
            if (Risk.P == null || !Risk.P.sealedCard) return;
            var pool = db.Catalysts.Where(c => IsOpen(c.id) && catalysts.All(o => o.id != c.id) && offer.All(o => o.id != c.id)).ToList();
            if (pool.Count == 0) return;
            string drawn = db.PickCatalyst(pool, sealRng).rarity;
            var cards = Risk.Nearest(pool, Risk.SealedRarity(drawn, Depth, sealRng.Range(10000) / 10000.0));
            under = cards[sealRng.Range(cards.Count)];
            if (sealRng.Range(10000) / 10000.0 < Risk.P.ash) under = null;
            sealedPool = pool;
            SealedOffered++; if (CatalystSlotsFull) SealedFull++;
        }

        /// <summary>What may be under the seal and how likely, ash left out (the shares add up to 1). The player is told the odds, never the card.</summary>
        public List<(CatalystData card, double share)> SealedOdds()
        {
            var odds = new List<(CatalystData, double)>();
            double legend = Risk.Legend(Depth), total = sealedPool.Sum(c => Weight(c));
            foreach (var r in sealedPool.GroupBy(c => c.rarity))
                foreach (var (u, p) in new[] { (0.0, legend), (1.0, 1 - legend) })
                {
                    var cards = p > 0 ? Risk.Nearest(sealedPool, Risk.SealedRarity(r.Key, Depth, u)) : null;
                    if (cards != null) foreach (var c in cards) odds.Add((c, r.Sum(x => Weight(x)) / total * p / cards.Count));
                }
            return odds;
        }
        double Weight(CatalystData c) => db.UniformRarity ? 1 : db.RarityWeight(c.rarity);

        /// <summary>Turns the sealed card over in place of the three shown: it is then the whole offer, or (ash, null) nothing is.</summary>
        public CatalystData FlipSealed()
        {
            if (Phase != RunPhase.DepthCleared || !HasSealed) throw new InvalidOperationException("no sealed card");
            sealedPool = null; SealedTaken++;
            flippedFull = CatalystSlotsFull; if (flippedFull) SealedTakenFull++;
            offer = new List<CatalystData>();
            if (under != null) offer.Add(under); else { SealedAsh++; ashHeld = catalysts.Count; }
            return under;
        }

        void BuildOffer()
""")
sub("RunState.cs", "            carried = TrialsLeft;\n", "            if (flippedFull && pick != null) SealedSwapped++;\n            if (ashHeld >= 0) LostToAsh += ashHeld - catalysts.Count;\n            sealedPool = null; flippedFull = false; ashHeld = -1;\n            carried = TrialsLeft;\n")
sub("RunState.cs", "        readonly Rng rng, riskRng, crackRng;\n", "        readonly Rng rng, riskRng, crackRng, sealRng;\n")
sub("RunState.cs", "            riskRng = new Rng(seed ^ 0x1B873593);\n", "            riskRng = new Rng(seed ^ 0x1B873593);\n            sealRng = new Rng(seed ^ 0x52DCE729);\n")
sub("AutoPlayer.cs", "            {\n                var pick = run.CatalystOffer.OrderByDescending(c => Worth(c, c.depths)).FirstOrDefault();\n",
    "            {\n                if (run.HasSealed && SealedWorth(run) > OpenWorth(run)) run.FlipSealed();   // what was under it is now the offer\n"
    "                var pick = run.CatalystOffer.OrderByDescending(c => Worth(c, c.depths)).FirstOrDefault();\n")
sub("AutoPlayer.cs", "        /// <summary>One whole decision, including pressing Ignite.</summary>\n", """        /// <summary>What a new card has to beat: the weakest held one when every slot is held, else nothing.</summary>
        static double Floor(RunState run) => run.CatalystSlotsFull ? run.Catalysts.Min(c => Worth(c, run.CatalystDepthsLeft(c))) : 0;
        static double OpenWorth(RunState run) { double f = Floor(run); return run.CatalystOffer.Select(c => System.Math.Max(0, Worth(c, c.depths) - f)).DefaultIfEmpty(0).Max(); }
        /// <summary>The sealed card on average, ash counted as nothing.</summary>
        public static double SealedWorth(RunState run) { double f = Floor(run); return (1 - Risk.P.ash) * run.SealedOdds().Sum(o => o.share * System.Math.Max(0, Worth(o.card, o.card.depths) - f)); }

        /// <summary>One whole decision, including pressing Ignite.</summary>
""")

# the bot weighs the same dice: what it makes and scores counts only as often as the bench holds
sub("AutoPlayer.cs", "            double score = 0;\n            firedLocal.Clear();", "            double score = 0, safe = 1; long hoped = 0;   // hoped: the gain with the bangs averaged in\n            firedLocal.Clear();")
sub("AutoPlayer.cs", "                gain += IgniteResolver.Score(db, step.Recipe, step.Tiles, first, false, chain, cats, ctx);\n",
    """                long points = IgniteResolver.Score(db, step.Recipe, step.Tiles, first, false, chain, cats, ctx);
                gain += points; hoped += points;
                int hot = Risk.Over(step.Heat, step.Recipe.minReactivity);
                if (hot > 0) { hoped += (long)(points * (Risk.P.bangMult - 1) * Risk.Bang(hot)); safe *= 1 - Risk.Boom(hot); }
""")
sub("AutoPlayer.cs", "            // every discovery laid down is spent, whatever happens to it\n", "            score *= safe;\n            // every discovery laid down is spent, whatever happens to it\n")
sub("AutoPlayer.cs", "if (won) score += 1e9;", "if (won && run.SeedHeld == null) score += 1e9 * safe;")
sub("AutoPlayer.cs", """                if (gain >= remaining) score += 6000;
                else if (trialsLeft <= 1) score += gain - 1e6;   // this would end the run
                else score += 2000.0 * gain / ((double)remaining / trialsLeft);
            }
""", """                if (gain >= remaining) score += 6000 * safe - (trialsLeft <= 1 ? 1e6 * (1 - safe) : 0);
                else if (trialsLeft <= 1) score += hoped * safe - 1e6;   // this would end the run
                else score += 2000.0 * hoped * safe / ((double)remaining / trialsLeft);
            }
            // too hot for this player, unless the run ends here anyway
            if (safe < 1 && 1 - safe > Risk.P.boomLimit && !(remaining > 0 && trialsLeft <= 1)) score -= 1e7;
""")
sub("Sim.cs", "                long gain = 0; int chain = 0;\n", "                long gain = 0; int chain = 0; double safe = 1;\n")
sub("Sim.cs", """                    gain += IgniteResolver.Score(belief, step.Recipe, step.Tiles, !run.HasFired(step.Recipe), false, ++chain, run.Catalysts, ctx);
                return gain;
""", """                {
                    gain += IgniteResolver.Score(belief, step.Recipe, step.Tiles, !run.HasFired(step.Recipe), false, ++chain, run.Catalysts, ctx);
                    int hot = Risk.Over(step.Heat, step.Recipe.minReactivity);
                    if (hot > 0) safe *= 1 - Risk.Boom(hot);
                }
                return safe < 1 ? (long)(gain * safe) : gain;
""")

(DST / "WhatIf.cs").write_text("""namespace Athanor.Gameplay
{
    public static class WhatIf
    {
        public static bool Chance;
        public static double A = 0.02, B = 3;
        public static int DescentSteps = int.MaxValue;

        /// <summary>A at depth 1 rising to 100% at the last depth as x^B; the roll comes from the run's seed, so a run replays.</summary>
        public static bool SeedTakes(int seed, int depth, int trials, int final)
        {
            if (!Chance) return true;
            double p = A + (1 - A) * System.Math.Pow((depth - 1) / (double)(final - 1), B);
            uint h = (uint)(seed * 73856093) ^ (uint)(depth * 19349663) ^ (uint)(trials * 83492791);
            h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
            return h % 10000 / 10000.0 < p;
        }
    }
}
""", encoding="utf-8")
