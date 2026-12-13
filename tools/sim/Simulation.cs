using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Athanor.Gameplay;
using Athanor.Tests;

/// <summary>What one simulation is asked to do. A null value means "as the content has it".</summary>
public sealed class Params
{
    public int players { get; set; } = 30;
    public int runs { get; set; } = 200;
    public int seed { get; set; }
    public int[] profiles { get; set; } = { 0, 50, 100 };
    public string[] types { get; set; } = { "random", "free", "hardcore" };

    public int[] targets { get; set; }
    public double? targetGrowth { get; set; }
    public int? trials { get; set; }
    public int? trialsFinalDepth { get; set; }
    public int? redraws { get; set; }
    public int? handBase { get; set; }
    public int? catalystSlots { get; set; }
    public int? offerSize { get; set; }
    public int? eventEvery { get; set; }
    public int? firstReactionMult { get; set; }
    public long[] potencyByTier { get; set; }

    public bool chance { get; set; }
    public double chanceA { get; set; } = 0.02;
    public double chanceB { get; set; } = 3;
    /// <summary>Descent counts at most this many depths below the first; 0: no cap (the game today).</summary>
    public int descentCap { get; set; }
    /// <summary>The risk rules (Risk.cs); null: the approved values, as the game has them.</summary>
    public RiskParams risk { get; set; }
}

public static class Simulation
{
    public static readonly int[] Marks = { 5, 10, 30, 60, 100 };

    public static string SnapshotPath;

    static ContentData Load()
    {
        var d = JsonSerializer.Deserialize<ContentData>(File.ReadAllText(SnapshotPath), new JsonSerializerOptions { IncludeFields = true });
        if (d.rarityWeights != null && d.rarityWeights.Length == 0) d.rarityWeights = null;
        return d;
    }

    static void Range(string name, double v, double lo, double hi)
    {
        if (double.IsNaN(v) || v < lo || v > hi) throw new ArgumentException(name + " must be " + lo + ".." + hi + ", got " + v);
    }

    /// <summary>The content with the asked values written over it. Fills the nulls in p, so the report shows what ran.</summary>
    static ContentDb Build(Params p)
    {
        var d = Load(); var r = d.rules;
        p.targets ??= d.depthTargets; p.potencyByTier ??= r.potencyByTier;
        p.targetGrowth ??= Math.Round(d.targetGrowth, 4);
        p.trials ??= r.trials; p.trialsFinalDepth ??= r.trialsFinalDepth; p.redraws ??= r.redraws; p.handBase ??= r.handBase;
        p.catalystSlots ??= r.catalystSlots; p.offerSize ??= r.offerSize; p.eventEvery ??= r.eventEvery; p.firstReactionMult ??= r.firstReactionMult;

        Range("players", p.players, 1, 500); Range("runs", p.runs, 1, 1000); Range("seed", p.seed, 0, 1_000_000);
        if (p.profiles == null || p.profiles.Length == 0 || p.profiles.Length > 5) throw new ArgumentException("profiles: 1 to 5 values");
        foreach (int pct in p.profiles) Range("profile", pct, 0, 100);
        if (p.types == null || p.types.Length == 0 || p.types.Any(t => t != "random" && t != "free" && t != "hardcore")) throw new ArgumentException("types: random, free, hardcore");
        if (p.targets.Length < 1 || p.targets.Length >= d.depthNames.Length || p.targets.Any(t => t < 1)) throw new ArgumentException("targets: 1 to 99 positive values");
        if (p.potencyByTier.Length != r.potencyByTier.Length || p.potencyByTier.Any(v => v < 0)) throw new ArgumentException("potencyByTier: " + r.potencyByTier.Length + " values, none negative");
        Range("targetGrowth", p.targetGrowth.Value, 1, 3);
        Range("trials", p.trials.Value, 1, 20); Range("trialsFinalDepth", p.trialsFinalDepth.Value, 1, 30); Range("redraws", p.redraws.Value, 0, 20);
        Range("handBase", p.handBase.Value, r.handMin, 12); Range("catalystSlots", p.catalystSlots.Value, 1, 12); Range("offerSize", p.offerSize.Value, 1, 6);
        Range("eventEvery", p.eventEvery.Value, 0, 100); Range("firstReactionMult", p.firstReactionMult.Value, 1, 10);
        Range("chanceA", p.chanceA, 0, 1); Range("chanceB", p.chanceB, 0.1, 20); Range("descentCap", p.descentCap, 0, 100);
        var k = p.risk ??= new RiskParams();
        {
            Range("heatFloor", k.heatFloor, 0, 100); Range("heatOver", k.heatOver, 0, 100); Range("bangMult", k.bangMult, 1, 20);
            Range("bangPer", k.bangPer, 0, 1); Range("bangCap", k.bangCap, 0, 1); Range("boomPer", k.boomPer, 0, 1); Range("boomCap", k.boomCap, 0, 1); Range("boomLimit", k.boomLimit, 0, 1);
            Range("crackEvery", k.crackEvery, 1, 100); Range("carryMult", k.carryMult, 0, 10);
            Range("crackA", k.crackA, 0, 1); Range("crackB", k.crackB, 0, 1); Range("crackCap", k.crackCap, 0, 1);
            Range("plantAt", k.plantAt, 0, 1);
            Range("ash", k.ash, 0, 1); Range("legendPer", k.legendPer, 0, 1); Range("legendCap", k.legendCap, 0, 1); Range("legendFrom", k.legendFrom, 0, 100); Range("chapterEvery", k.chapterEvery, 1, 100); Range("chapterMax", k.chapterMax, 1, 8);
        }
        r.risk = k.ToData();

        d.depthTargets = p.targets; d.targetGrowth = (float)p.targetGrowth.Value; r.potencyByTier = p.potencyByTier;
        r.trials = p.trials.Value; r.trialsFinalDepth = p.trialsFinalDepth.Value; r.redraws = p.redraws.Value; r.handBase = p.handBase.Value;
        r.catalystSlots = p.catalystSlots.Value; r.offerSize = p.offerSize.Value; r.eventEvery = p.eventEvery.Value; r.firstReactionMult = p.firstReactionMult.Value;
        return new ContentDb(d);
    }

    public static ContentDb Content() => Build(new Params());

    /// <summary>The content's own values, to fill the form with.</summary>
    public static Params Defaults() { var p = new Params(); Build(p); return p; }

    /// <summary>
    /// A profile that has already done pct% of the goals (in content order, each with a reward drawn from its bucket) and knows
    /// pct% of the recipes (lowest result tier first). 100% also has every locked item open.
    /// </summary>
    public static (Profile profile, Journal journal) StartAt(ContentDb db, int pct, int rewardSeed)
    {
        var journal = new Journal();
        foreach (var r in db.Recipes.OrderBy(r => db.Material(r.result).tier).ThenBy(r => db.KeyOf(r), StringComparer.Ordinal)
                     .Take((int)Math.Round(db.Recipes.Count() * pct / 100.0)))
            journal.Learn(r.items);

        var done = db.Goals.Take((int)Math.Round(db.Goals.Count() * pct / 100.0)).ToList();
        var rng = new Random(rewardSeed);
        var starters = new HashSet<string>(); var catalysts = new HashSet<string>();
        var log = new List<RewardLogData>();
        foreach (var g in done)
        {
            var into = g.rewardKind == RewardKinds.Starter ? starters : catalysts;
            var pool = db.LockedIn(g.rewardKind, g.rewardRarity).Where(i => !into.Contains(i)).ToList();
            string item = pool.Count > 0 ? pool[rng.Next(pool.Count)] : null;
            if (item != null) into.Add(item);
            log.Add(new RewardLogData { goal = g.id, item = item });
        }
        if (pct >= 100)
        {
            starters.UnionWith(db.Starters.Where(m => m.locked).Select(m => m.id));
            catalysts.UnionWith(db.Catalysts.Where(c => c.locked).Select(c => c.id));
        }
        int Stat(string id) => (int)done.Where(g => g.stat == id).Select(g => (long)g.target).DefaultIfEmpty(0).Max();
        var data = new ProfileData
        {
            rewardSeed = rewardSeed, runsStarted = Stat(StatIds.RunsStarted), runsWon = Stat(StatIds.RunsWon), wonNoRedraw = Stat(StatIds.WonNoRedraw),
            depthReached = Stat(StatIds.DepthReached), ignites = Stat(StatIds.Ignites), chainLongest = Stat(StatIds.ChainLongest),
            comboLargest = Stat(StatIds.ComboLargest), bestIgnite = Stat(StatIds.BestIgnite),
            completed = done.Select(g => g.id).ToArray(), unlockedStarters = starters.ToArray(), unlockedCatalysts = catalysts.ToArray(),
            rewards = log.ToArray(),
        };
        return (Profile.FromData(data, db, rewardSeed), journal);
    }

    sealed class Run
    {
        public int Depth, Journal, Goals, Ignites; public bool Seed; public string[] Catalysts;
        public int SeedDepth, SeedIgnites, Plant, CrackRolls; public bool Cracked;
        public int SealedOffered, SealedTaken, SealedAsh, SealedFull, SealedTakenFull, SealedSwapped, LostToAsh;
        public int Hot, Bangs, Booms, KeptAfterBoom, StartersLost;
        public readonly Dictionary<int, long> Potency = new Dictionary<int, long>();   // depth -> potency when the run left it
    }

    static double Pct(int k, int n) => n == 0 ? 0 : Math.Round(100.0 * k / n, 2);
    static double? Median(IEnumerable<int> v) { var s = v.OrderBy(x => x).ToList(); return s.Count == 0 ? null : s[s.Count / 2]; }
    static long At(List<long> sorted, double q) => sorted[(int)Math.Min(sorted.Count - 1, q * sorted.Count)];

    /// <summary>Of every run, and of every player: how many got there, and the run of a player's first time.</summary>
    static object Reach(Run[][] careers, Func<Run, bool> got)
    {
        var all = careers.SelectMany(c => c).ToList();
        var firsts = careers.Select(c => Array.FindIndex(c, x => got(x)) + 1).Where(k => k > 0).ToList();
        return new { runs = Pct(all.Count(got), all.Count), players = Pct(firsts.Count, careers.Length), firstRun = Median(firsts) };
    }

    /// <summary>What became of the seeds made: shares of every run, but crackOfSeeds of the runs that made one.</summary>
    static object Carried(List<Run> all, int final)
    {
        var seeds = all.Where(x => x.Seed).ToList();
        var plants = seeds.Where(x => x.Plant > 0).Select(x => (long)x.Plant).OrderBy(d => d).ToList();
        long? Q(double q) => plants.Count == 0 ? null : At(plants, q);
        int cracked = seeds.Count(x => x.Cracked);
        return new
        {
            made = Pct(seeds.Count, all.Count), planted = Pct(plants.Count, all.Count), cracked = Pct(cracked, all.Count),
            starved = Pct(seeds.Count - plants.Count - cracked, all.Count), crackOfSeeds = Pct(cracked, seeds.Count),
            madeRuns = seeds.Count, plantedRuns = plants.Count, crackedRuns = cracked, starvedRuns = seeds.Count - plants.Count - cracked,
            plantDepth = Enumerable.Range(1, final).Select(d => plants.Count(x => x == d)).ToArray(),
            plantP10 = Q(.1), plantP50 = Q(.5), plantP90 = Q(.9), held = Median(seeds.Select(x => x.Depth - x.SeedDepth)),
            // the n-th roll: how many runs took it, and how many it ended
            rolled = Enumerable.Range(1, 20).Select(n => seeds.Count(x => x.CrackRolls >= n)).ToArray(),
            crackedAt = Enumerable.Range(1, 20).Select(n => seeds.Count(x => x.Cracked && x.CrackRolls == n)).ToArray(),
            starvedHeld = Median(seeds.Where(x => x.Plant == 0 && !x.Cracked).Select(x => x.Depth - x.SeedDepth)),
        };
    }

    /// <summary>Won runs to collect every ending chapter, planting where these runs planted; null when none did.</summary>
    static object ChapterRuns(List<Run> all, int final, RiskParams k)
    {
        var depths = Enumerable.Range(1, final).Select(d => all.Count(x => x.Seed && x.Plant == d)).ToArray();
        if (depths.Sum() == 0) return null;
        const int cap = 1000;
        var wins = Chapters.WinsToAll(depths, k.legendFrom, cap: cap, every: k.chapterEvery, max: k.chapterMax).Select(n => (long)n).OrderBy(n => n).ToList();
        return new { p25 = At(wins, .25), p50 = At(wins, .5), p75 = At(wins, .75), never = Pct(wins.Count(n => n >= cap), wins.Count) };
    }

    static object Config(ContentDb db, Params p, string type, int pct, ref long totalIgnites)
    {
        var careers = new Run[p.players][];
        var starts = new object[p.players];
        long ignites = 0; int stuck = 0;
        var clock = Stopwatch.StartNew();
        Parallel.For(0, p.players, i =>
        {
            int player = p.seed + i + 1;
            var (profile, journal) = StartAt(db, pct, player * 977 + 13);
            if (i == 0)
                starts[0] = new
                {
                    goals = profile.Completed.Count, goalsOf = db.Goals.Count(), recipes = journal.KnownPairs.Count, recipesOf = db.Recipes.Count(),
                    unlocked = profile.UnlockedStarters.Count + profile.UnlockedCatalysts.Count,
                    unlockedOf = db.Starters.Count(m => m.locked) + db.Catalysts.Count(c => c.locked),
                };
            var list = new List<Run>(); var current = new Run();
            var career = Sim.Play(db, false, player, p.runs, random: type == "random", casual: type == "free", start: journal, who: profile,
                ignited: (run, o) => { current.Potency[run.Depth] = run.Potency; current.Ignites++; if (run.MadeSeed != null && current.SeedIgnites == 0) current.SeedIgnites = current.Ignites;
                    Interlocked.Increment(ref ignites);
                    if (o.Events.Any(e => e.Over > 0)) current.Hot++;
                    current.Bangs += o.Events.Count(e => e.Surge);
                    if (o.Exploded) { current.Booms++; current.StartersLost += o.StartersLost; if (o.Gained != 0 || o.RackGained != 0) current.KeptAfterBoom++; }
                },
                ended: run =>
                {
                    current.Depth = run.Depth; current.Seed = run.MadeSeed != null;
                    current.SeedDepth = run.MadeSeed != null ? run.SeedDepth : run.Depth;   // where it was made, not where the run ended
                    current.Plant = run.PlantDepth; current.Cracked = run.Cracked; current.CrackRolls = run.CrackRolls;
                    current.SealedOffered = run.SealedOffered; current.SealedTaken = run.SealedTaken; current.SealedAsh = run.SealedAsh; current.SealedFull = run.SealedFull;
                    current.SealedTakenFull = run.SealedTakenFull; current.SealedSwapped = run.SealedSwapped; current.LostToAsh = run.LostToAsh;
                    current.Journal = journal.KnownPairs.Count; current.Goals = profile.Completed.Count;
                    current.Catalysts = run.Catalysts.Select(c => c.id).ToArray();
                    list.Add(current); current = new Run();
                });
            Interlocked.Add(ref stuck, career.Stuck);
            careers[i] = list.ToArray();
        });
        double seconds = clock.Elapsed.TotalSeconds;
        totalIgnites += ignites;

        var all = careers.SelectMany(c => c).ToList();
        int deepest = all.Max(x => x.Depth);
        var score = Enumerable.Range(1, deepest).Select(d =>
        {
            var v = all.Where(x => x.Potency.ContainsKey(d)).Select(x => x.Potency[d]).OrderBy(x => x).ToList();
            return v.Count == 0 ? null : new { depth = d, n = v.Count, p25 = At(v, 0.25), p50 = At(v, 0.5), p75 = At(v, 0.75), target = db.TargetFor(d) };
        }).Where(x => x != null).ToList();

        int block = Math.Max(1, p.runs / 20);
        var progress = Enumerable.Range(0, (p.runs + block - 1) / block).Select(b =>
        {
            var slice = careers.SelectMany(c => c.Skip(b * block).Take(block)).ToList();
            var last = careers.Select(c => c[Math.Min(p.runs, (b + 1) * block) - 1]).ToList();
            return new
            {
                run = Math.Min(p.runs, (b + 1) * block), depth = Math.Round(slice.Average(x => x.Depth), 2),
                journal = Math.Round(last.Average(x => x.Journal), 1), goals = Math.Round(last.Average(x => x.Goals), 1),
                seed = Pct(slice.Count(x => x.Seed), slice.Count),
            };
        }).ToList();

        var deep = all.Where(x => x.Depth >= 10).ToList();
        var catalysts = db.Catalysts.Select(c => new
        {
            id = c.id, name = c.name,
            all = Pct(all.Count(x => x.Catalysts.Contains(c.id)), all.Count),
            deep = Pct(deep.Count(x => x.Catalysts.Contains(c.id)), deep.Count),
        }).Where(c => c.all > 0).OrderByDescending(c => c.deep).ThenByDescending(c => c.all).Take(12).ToList();

        var seeds = all.Where(x => x.Seed).Select(x => x.SeedDepth).ToList();
        return new
        {
            type, pct, start = starts[0], runs = all.Count, seconds = Math.Round(seconds, 2), runsPerSecond = Math.Round(all.Count / seconds, 1),
            ignites, stuck, avgDepth = Math.Round(all.Average(x => x.Depth), 2), maxDepth = deepest,
            reach = Marks.ToDictionary(m => m.ToString(), m => Reach(careers, x => x.Depth >= m)),
            seed = Reach(careers, x => x.Seed), seedDepth = Median(seeds),
            // per player: how often, and how long until the first WorldSeed (ignites counted over every run up to it)
            seedAt = Enumerable.Range(1, db.FinalDepth).Select(d => all.Count(x => x.Seed && x.SeedDepth == d)).ToArray(),
            seedPlayers = careers.Select(c =>
            {
                int first = Array.FindIndex(c, x => x.Seed);
                return new
                {
                    rate = Pct(c.Count(x => x.Seed), c.Length), firstRun = first + 1,
                    firstDepth = first >= 0 ? c[first].SeedDepth : 0,
                    ignitesToFirst = first >= 0 ? c.Take(first).Sum(x => x.Ignites) + c[first].SeedIgnites : 0,
                };
            }).ToArray(),
            endDepth = Enumerable.Range(1, db.FinalDepth).Select(d => all.Count(x => x.Depth == d)).ToArray(),
            score, progress, catalysts,
            carry = !p.risk.carry ? null : Carried(all, db.FinalDepth),
            chapters = !p.risk.carry ? null : ChapterRuns(all, db.FinalDepth, p.risk),
            sealedCard = !p.risk.sealedCard ? null : new
            {
                offered = all.Sum(x => x.SealedOffered), taken = all.Sum(x => x.SealedTaken), ashes = all.Sum(x => x.SealedAsh), offeredFull = all.Sum(x => x.SealedFull),
                takenRate = Pct(all.Sum(x => x.SealedTaken), all.Sum(x => x.SealedOffered)), ashRate = Pct(all.Sum(x => x.SealedAsh), all.Sum(x => x.SealedTaken)),
                takenFullRate = Pct(all.Sum(x => x.SealedTakenFull), all.Sum(x => x.SealedFull)), swapRate = Pct(all.Sum(x => x.SealedSwapped), all.Sum(x => x.SealedTakenFull)),
                lostToAsh = all.Sum(x => x.LostToAsh),
            },
            overheat = !p.risk.overheat ? null : new
            {
                ignitesHot = Pct(all.Sum(x => x.Hot), (int)ignites), bangs = all.Sum(x => x.Bangs), booms = all.Sum(x => x.Booms),
                boomRate = Pct(all.Sum(x => x.Booms), (int)ignites), firstRunMet = Pct(careers.Count(c => c[0].Hot > 0), careers.Length),
                keptAfterBoom = all.Sum(x => x.KeptAfterBoom), startersLost = all.Sum(x => x.StartersLost),
            },
        };
    }

    // the what-if knobs are static, so one simulation at a time
    static readonly object Gate = new object();

    public static object Execute(Params p, Action<string> progress = null)
    {
        lock (Gate)
        {
            var db = Build(p);
            WhatIf.Chance = p.chance; WhatIf.A = p.chanceA; WhatIf.B = p.chanceB;
            WhatIf.PlantAt = p.risk.carry ? (int)Math.Round(p.risk.plantAt * 100) : 0; WhatIf.BlastLimit = (int)Math.Round(p.risk.boomLimit * 100);
            WhatIf.Farm = p.risk.farm; WhatIf.Sealed = p.risk.sealedCard;
            WhatIf.DescentSteps = p.descentCap > 0 ? p.descentCap : int.MaxValue;
            var clock = Stopwatch.StartNew();
            var configs = new List<object>(); long ignites = 0; int runs = 0;
            foreach (var type in p.types)
                foreach (var pct in p.profiles)
                {
                    progress?.Invoke(type + " " + pct + "% ...");
                    configs.Add(Config(db, p, type, pct, ref ignites));
                    runs += p.players * p.runs;
                }
            double seconds = clock.Elapsed.TotalSeconds;
            return new
            {
                speed = new
                {
                    seconds = Math.Round(seconds, 2), runs, ignites, runsPerSecond = Math.Round(runs / seconds, 1),
                    ignitesPerSecond = Math.Round(ignites / seconds), cores = Environment.ProcessorCount,
                },
                @params = p, marks = Marks,
                targets = Enumerable.Range(1, db.FinalDepth - 1).Select(d => db.TargetFor(d)).ToArray(),
                configs,
            };
        }
    }
}
