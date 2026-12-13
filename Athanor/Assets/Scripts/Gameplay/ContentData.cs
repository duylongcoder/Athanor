using System;

namespace Athanor.Gameplay
{
    public enum Kind { Ore, Metal, Crystal, Powder, Potion, Plant, Beast }

    // Plain serializable shapes: read by JsonUtility in Unity and System.Text.Json in the dotnet tests.
    /// <summary>
    /// starter: tier 0, set by content (ContentDb sets it on every tier 0 material). Rarity follows tier (Rarities.RarityOf) and a starter has none.
    /// rarity is only the reward bucket ("Uncommon" | "Rare") of a locked starter, which a goal of that rewardRarity wins; empty on every other material.
    /// locked: must be won from a goal.
    /// </summary>
    [Serializable] public class MaterialData { public string id, name, kind, glow; public int tier, reactivity; public string rarity; public bool locked, starter; }
    /// <summary>items: 2 to 5 materials, unordered. The older two-material form (a, b) is still read.</summary>
    [Serializable] public class RecipeData { public string[] items; public int minReactivity; public string result; public string a, b; }
    /// <summary>rarity: "Common" | "Uncommon" | "Rare" | "Legendary" (missing reads as Common). A locked one must be won from a goal.
    /// depths: 0 lasts the whole run; n lasts n depths, the one it is taken in included (owner 2026-12-04).</summary>
    [Serializable] public class CatalystData { public string id, name, text, effect, kind; public float amount; public string rarity; public bool locked; public int depths; }

    /// <summary>A long-term goal: reach target on a stat, win one random locked item of rewardKind ("starter" | "catalyst") and rewardRarity.</summary>
    [Serializable] public class GoalData { public string id, text, stat, rewardKind, rewardRarity; public int target; }

    /// <summary>A run-long bench modifier. scope: "Tile" | "Link" | "Bench". group: "Cheap" | "Engine".</summary>
    [Serializable] public class AspectData { public string id, name, text, effect, scope, group; public float amount; public bool tradeOff; }

    [Serializable] public class EffectData { public string op, arg; public int amount, amount2; }
    [Serializable] public class EventOutcome { public int weight; public string text; public EffectData[] gain; }
    /// <summary>requires: "" | "Rack" | "Catalyst" | "Trial" | "Redraw". One of outcomes is drawn by weight when the option is taken.</summary>
    [Serializable] public class EventOption { public string label, requires; public EffectData[] cost; public EventOutcome[] outcomes; }
    [Serializable] public class EventData { public string id, name, text, type; public int minDepth, maxDepth, weight; public EventOption[] options; }

    /// <summary>
    /// One row of the recipe rarity floor (owner 2026-12-04, PLAN-R3 § 7), for recipes whose result has rarity <c>result</c>: every input
    /// at least <c>minInput</c> (a starter counts below Common), no starter when <c>noStarter</c>, at least one input reaching
    /// <c>needOne</c>, and at least <c>minItems</c> inputs. "" and 0 set nothing.
    /// </summary>
    [Serializable] public class RarityFloorData { public string result, minInput, needOne; public bool noStarter; public int minItems; }

    /// <summary>The run's tuning numbers, read from the "rules" block of the content assets. Required: ContentDb throws without it.</summary>
    [Serializable]
    public class RulesData
    {
        /// <summary>Smallest hand size and the hand size a run starts with.</summary>
        public int handMin, handBase;
        /// <summary>Trials per depth, and at the final depth.</summary>
        public int trials, trialsFinalDepth;
        /// <summary>Redraws per run.</summary>
        public int redraws;
        /// <summary>Copies of each starter material in the bench deck.</summary>
        public int starterCopies;
        /// <summary>Catalyst cards offered after a depth.</summary>
        public int offerSize;
        /// <summary>The most catalysts a run holds (hard rule H9); with all held, an offer or a gift is a swap (take one, drop one, or skip).</summary>
        public int catalystSlots;
        /// <summary>Bench rack slots.</summary>
        public int rackSize;
        /// <summary>Cards the pouch adds to the hand.</summary>
        public int pouchCards;
        /// <summary>Ceiling of a material's Reaction Index on a tile.</summary>
        public int maxRi;
        /// <summary>Multiplier on the first reaction of a trial.</summary>
        public int firstReactionMult;
        /// <summary>Depths (1-based) at which the run offers an aspect.</summary>
        public int[] aspectDepths;
        /// <summary>Event cadence (owner 2026-12-04): 2 or more, an event comes only at the depths that are a multiple of it, and
        /// then always one (noEventWeight does not apply there). 0 or 1: every depth draws against noEventWeight, as before.</summary>
        public int eventEvery;
        /// <summary>Base potency by material tier; index is the tier.</summary>
        public long[] potencyByTier;
        /// <summary>The recipe rarity floor, one row per result rarity; ContentDb refuses a recipe that breaks it.</summary>
        public RarityFloorData[] rarityFloor = new RarityFloorData[0];
        /// <summary>The risk rules; null: the content has none, and making the ultimate wins at once.</summary>
        public RiskData risk;
    }

    /// <summary>
    /// The numbers of the risk rules (owner 2026-12-12). Every chance is a whole percent, so the editor and the web build roll the very same
    /// (H7). The values here are the approved ones; the game reads them from GameRules.asset.
    /// </summary>
    [Serializable]
    public class RiskData
    {
        /// <summary>Overheat: a reaction is overheated when the heat round its hub is heatOver above what it needs, or above heatFloor when it needs less.</summary>
        public int heatFloor = 10, heatOver = 8;
        /// <summary>Surge: chance per point of heat past the line, its ceiling, and what it multiplies the reaction's score by.</summary>
        public int surgePer = 4, surgeCap = 40, surgeMult = 3;
        /// <summary>Blast (the whole Ignite is lost): chance per point of heat past the line, and its ceiling.</summary>
        public int blastPer = 3, blastCap = 30;

        /// <summary>Carrying a seed: it is rolled for after every depth that is a multiple of crackEvery.</summary>
        public int crackEvery = 5;
        /// <summary>The first roll's chance to crack, what each later roll adds, and the ceiling.</summary>
        public int crackBase = 5, crackStep = 7, crackCap = 60;
        /// <summary>What each depth the seed was carried adds to every reaction's score.</summary>
        public int carryPercent = 50;

        /// <summary>The sealed card: the chance of ash, the chance of a Legendary per depth, and its ceiling.</summary>
        public int ash = 15, sealedLegendaryPer = 2, sealedLegendaryCap = 40;

        /// <summary>Ending chapters drawn by planting: one, and one more every chapterEvery depths, up to chapterMax.</summary>
        public int chapterEvery = 40, chapterMax = 3;
        /// <summary>A drawn chapter is rare at 1% a depth up to chapterRareCap, legendary at 1% a depth past chapterLegendaryFrom up to its cap.</summary>
        public int chapterRareCap = 60, chapterLegendaryFrom = 20, chapterLegendaryCap = 20;
        /// <summary>Chapters of each seed by rarity, numbered in this order.</summary>
        public int chaptersCommon = 4, chaptersRare = 3, chaptersLegendary = 1;

        public RiskData Copy() => (RiskData)MemberwiseClone();
    }

    [Serializable]
    public class ContentData
    {
        public RulesData rules;
        public MaterialData[] materials;
        public RecipeData[] recipes;
        public CatalystData[] catalysts;
        public int[] depthTargets;
        /// <summary>Past the listed targets each depth asks this many times the one before (whole numbers). Needed only when depthTargets lists fewer than depthNames - 1.</summary>
        public float targetGrowth;
        public string[] depthNames;
        public string ultimate;
        public GoalData[] goals;
        public AspectData[] aspects;
        public EventData[] events;
        public int noEventWeight;
        /// <summary>Optional draw weights for catalyst offers and event gifts, in the order Common, Uncommon, Rare, Legendary. Missing: all 1 (a uniform draw).</summary>
        public int[] rarityWeights;
    }

    [Serializable] public class HintData { public string material, partnerKind; public int heat; }   // heat > 0: "needs this much heat", and no partnerKind
    [Serializable] public class JournalData { public string[] known; public HintData[] hints; }

    [Serializable] public class RewardLogData { public string goal, item; }
    [Serializable]
    public class ProfileData
    {
        public int version = 1, rewardSeed;
        public int runsStarted, runsWon, wonNoRedraw, depthReached, ignites, chainLongest, comboLargest;
        public long bestIgnite;
        public string[] completed, unlockedStarters, unlockedCatalysts;
        public RewardLogData[] rewards;
        public string lastLore;
        /// <summary>WorldSeed ids in the order they were first made (the seed page). Absent in older saves: JsonUtility leaves it null, which loads as empty.</summary>
        public string[] planted;
        /// <summary>What each planted seed gave (best depth, ending chapters). Absent in saves from before the chapters: loads as none.</summary>
        public SeedLogData[] seeds;
    }
    /// <summary>chapters: the numbers collected (1 to 8), ascending.</summary>
    [Serializable] public class SeedLogData { public string seed; public int bestDepth; public int[] chapters; }

    public static class Rarities
    {
        public const string Common = "Common", Uncommon = "Uncommon", Rare = "Rare",
            Epic = "Epic", Legendary = "Legendary", Mythic = "Mythic", WorldSeed = "WorldSeed";
        public static readonly string[] All = { Common, Uncommon, Rare, Epic, Legendary, Mythic, WorldSeed };
        public static int Rank(string rarity) => Math.Max(0, Array.IndexOf(All, string.IsNullOrEmpty(rarity) ? Common : rarity));
        public static string Of(string rarity) => string.IsNullOrEmpty(rarity) ? Common : rarity;

        /// <summary>The highest material tier: the WorldSeed.</summary>
        public const int MaxTier = 12;
        /// <summary>The rarity of a material tier (the one place the table lives): 0-1 Common, 2-3 Uncommon, 4-5 Rare, 6-7 Epic, 8-9 Legendary, 10-11 Mythic, 12 WorldSeed.</summary>
        public static string RarityOf(int tier)
        {
            if (tier < 0 || tier > MaxTier) throw new ArgumentOutOfRangeException(nameof(tier), tier, "tier must be 0 to " + MaxTier);
            return tier == MaxTier ? WorldSeed : All[tier / 2];
        }
        /// <summary>The rarity of a material: "" for a starter (it has none), else by tier.</summary>
        public static string RarityOf(MaterialData m) => m.starter ? "" : RarityOf(m.tier);
    }

    /// <summary>The catalyst effect names used in the content assets.</summary>
    public static class Effects
    {
        public const string KindDouble = "KindDouble", CentreTwice = "CentreTwice", FirstTriple = "FirstTriple",
            Diagonals = "Diagonals", ExtraTrial = "ExtraTrial", ExtraHand = "ExtraHand",
            DiscoveryTriple = "DiscoveryTriple", EmptyTileBonus = "EmptyTileBonus", ChainPlus = "ChainPlus",
            // Phase 3
            ComboBonus = "ComboBonus", PairBonus = "PairBonus", FlatPerReaction = "FlatPerReaction", TierDouble = "TierDouble",
            StarterDouble = "StarterDouble", ExtraRedraw = "ExtraRedraw", HeatPlus = "HeatPlus", Salvage = "Salvage",
            ChainFrom = "ChainFrom", DepthScale = "DepthScale", FreeDiscovery = "FreeDiscovery", AllScale = "AllScale",
            SecondChance = "SecondChance";
        public static readonly string[] All =
        {
            KindDouble, CentreTwice, FirstTriple, Diagonals, ExtraTrial, ExtraHand, DiscoveryTriple, EmptyTileBonus, ChainPlus,
            ComboBonus, PairBonus, FlatPerReaction, TierDouble, StarterDouble, ExtraRedraw, HeatPlus, Salvage, ChainFrom,
            DepthScale, FreeDiscovery, AllScale, SecondChance,
        };
    }

    /// <summary>The aspect effect names used in the content assets.</summary>
    public static class AspectEffects
    {
        public const string Doubled = "Doubled", Anchor = "Anchor", Heated = "Heated", Echo = "Echo", Attuned = "Attuned", Seed = "Seed",
            Fallow = "Fallow", Heavy = "Heavy", Cold = "Cold", Volatile = "Volatile", Greedy = "Greedy",
            Bridge = "Bridge", OpenBench = "OpenBench", Kiln = "Kiln", Crossroads = "Crossroads", Pivot = "Pivot";
        public static readonly string[] All =
        {
            Doubled, Anchor, Heated, Echo, Attuned, Seed, Fallow, Heavy, Cold, Volatile, Greedy, Bridge, OpenBench, Kiln, Crossroads, Pivot,
        };
    }

    /// <summary>The event effect names (EffectData.op) and option requirements used in the content assets.</summary>
    public static class Ops
    {
        public const string Trials = "Trials", Hand = "Hand", Redraws = "Redraws", RiShift = "RiShift", GiveDiscovery = "GiveDiscovery",
            LoseRack = "LoseRack", LoseCard = "LoseCard", FirstTriple = "FirstTriple", Hint = "Hint", BlockTile = "BlockTile",
            HeatTile = "HeatTile", CatalystUpgrade = "CatalystUpgrade", CatalystGift = "CatalystGift", Nothing = "Nothing",
            // 0.7.0: arg = aspect id, amount = depths it lasts, the event's depth included
            TempAspect = "TempAspect";
        public static readonly string[] All =
        {
            Trials, Hand, Redraws, RiShift, GiveDiscovery, LoseRack, LoseCard, FirstTriple, Hint, BlockTile, HeatTile,
            CatalystUpgrade, CatalystGift, Nothing, TempAspect,
        };
        public const string NeedRack = "Rack", NeedCatalyst = "Catalyst", NeedTrial = "Trial", NeedRedraw = "Redraw";
        public static readonly string[] Needs = { NeedRack, NeedCatalyst, NeedTrial, NeedRedraw };
        public static readonly string[] Types = { "Choice", "Gamble", "Find", "Shrine", "Hazard", "Boon", "Lore" };
    }

    /// <summary>The stats a goal can watch.</summary>
    public static class StatIds
    {
        public const string RunsStarted = "runsStarted", RunsWon = "runsWon", WonNoRedraw = "wonNoRedraw", DepthReached = "depthReached",
            Ignites = "ignites", ChainLongest = "chainLongest", ComboLargest = "comboLargest", BestIgnite = "bestIgnite",
            JournalEntries = "journalEntries", JournalComplete = "journalComplete";
        public static readonly string[] All =
        {
            RunsStarted, RunsWon, WonNoRedraw, DepthReached, Ignites, ChainLongest, ComboLargest, BestIgnite, JournalEntries, JournalComplete,
        };
    }
}
