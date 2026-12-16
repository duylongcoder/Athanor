using System;
using System.Linq;
using UnityEngine;

namespace Athanor.Gameplay
{
    /// <summary>One row of the recipe rarity floor as the Inspector shows it (RarityFloorData for the rules).</summary>
    [Serializable]
    public sealed class RarityFloorRow
    {
        [Tooltip("The rarity of the recipes' result this row is for.")] public RarityId result;
        [Tooltip("Every input at least this rarity (a starter counts below Common). Unset: no floor.")] public RarityId minInput;
        [Tooltip("No starting material may go in.")] public bool noStarter;
        [Tooltip("At least one input of this rarity or higher. Unset: none needed.")] public RarityId needOne;
        [Tooltip("At least this many inputs. 0: any.")] [Min(0)] public int minItems;

        /// <summary>The plain data the rules read.</summary>
        public RarityFloorData ToData() => new RarityFloorData
        {
            result = ContentNames.Rarity(result), minInput = ContentNames.Rarity(minInput), noStarter = noStarter,
            needOne = ContentNames.Rarity(needOne), minItems = minItems,
        };
    }

    /// <summary>The run's tuning numbers (was the "rules" block of the content assets) and the depth table.</summary>
    [CreateAssetMenu(menuName = "Athanor/Content/Game Rules", fileName = "GameRules")]
    public sealed class GameRules : ScriptableObject
    {
        [Header("Hand and trials")]
        [Tooltip("Smallest hand size.")] public int handMin;
        [Tooltip("Hand size a run starts with.")] public int handBase;
        [Tooltip("Trials per depth.")] public int trials;
        [Tooltip("Trials at the final depth.")] public int trialsFinalDepth;
        [Tooltip("Redraws per run.")] public int redraws;
        [Header("Deck, rack, offers")]
        [Tooltip("Copies of each starter material in the bench deck.")] public int starterCopies;
        [Tooltip("Catalyst cards offered after a depth.")] public int offerSize;
        [Tooltip("The most catalysts a run holds (hard rule H9). No more than the HUD's sockets.")] public int catalystSlots = 6;
        [Tooltip("Bench rack slots.")] public int rackSize;
        [Tooltip("Cards the pouch adds to the hand.")] public int pouchCards;
        [Header("Scoring")]
        [Tooltip("Ceiling of a material's Reaction Index on a tile.")] public int maxRi;
        [Tooltip("Multiplier on the first reaction of a trial.")] public int firstReactionMult;
        [Tooltip("Base potency by material tier; index is the tier.")] public long[] potencyByTier = new long[0];
        [Tooltip("Depths (1-based) at which the run offers an aspect.")] public int[] aspectDepths = new int[0];
        [Tooltip("2 or more: an event comes only at depths that are a multiple of this, and then always (noEventWeight is not used there). 0 or 1: every depth draws against noEventWeight.")]
        [Min(0)] public int eventEvery;
        [Header("Risk (Overheat, carrying the seed, the sealed card, ending chapters)")]
        [Tooltip("Chances are whole percents. Design: SecondBrain 01-Design/2026-12-11-risk-and-deep-endgame-design.md. What each number does: RiskData.")]
        public RiskData risk = new RiskData();
        [Header("Recipes")]
        [Tooltip("The recipe rarity floor, one row per result rarity (owner 2026-12-04). A row with nothing set allows anything.")]
        public RarityFloorRow[] rarityFloor = new RarityFloorRow[0];
        [Header("Depths")]
        [Tooltip("Potency to clear the first depths. Past these, each depth asks targetGrowth times the one before; the last depth has none.")] public int[] depthTargets = new int[0];
        [Tooltip("Growth of the target per depth past depthTargets (e.g. 1.2). Needed when depthTargets is shorter than depthNames - 1.")] public float targetGrowth;
        [Tooltip("One name per depth; the count is the final depth.")] public string[] depthNames = new string[0];
        [Tooltip("Making this material wins the run.")] public MaterialDefinition ultimate;
        [Header("Draws")]
        [Tooltip("Weight of 'no event' against the events' own weights.")] public int noEventWeight;
        [Tooltip("Empty = every rarity draws equally (owner decision 2026-11-15). Otherwise one weight per rarity, Common first.")]
        public int[] rarityWeights = new int[0];

        /// <summary>The plain rules block, with its own copies of the arrays.</summary>
        public RulesData ToData() => new RulesData
        {
            handMin = handMin, handBase = handBase, trials = trials, trialsFinalDepth = trialsFinalDepth, redraws = redraws,
            starterCopies = starterCopies, offerSize = offerSize, catalystSlots = catalystSlots, rackSize = rackSize, pouchCards = pouchCards, maxRi = maxRi,
            firstReactionMult = firstReactionMult, aspectDepths = (int[])aspectDepths.Clone(), eventEvery = eventEvery, potencyByTier = (long[])potencyByTier.Clone(),
            rarityFloor = rarityFloor.Select(f => f.ToData()).ToArray(), risk = risk.Copy(),
        };
    }
}
