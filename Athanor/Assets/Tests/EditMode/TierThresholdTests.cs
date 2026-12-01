using System.Collections.Generic;
using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>
    /// Release 1 re-tiered the 67 made materials from old tiers 1-4 to tiers 1-11. Content written as a tier number
    /// (the tier_seeker catalyst, the GiveDiscovery events) must match the same materials it matched before.
    /// OldTiers is the table from before the re-tier (git HEAD at Task 13); the tests compare old rule vs new rule on it.
    /// </summary>
    public class TierThresholdTests
    {
        static readonly Dictionary<int, string> OldTiers = new Dictionary<int, string>
        {
            { 1, "brine carapace dragon_blood dragon_scale dusk_cap forge_slag frost_salt hearth_glass mandrake marrow moonpetal pixie_wing primal_bloom quicksilver sky_iron spark_quartz static_dust steam_wisp sulfur verdant_tonic verdigris wyrm_ichor" },
            { 2, "basilisk_eye blue_vitriol bronze chimera_hide cinnabar gold_ingot humstone lifewater lye nightshade_ink ossuary_dust quickfire scarab_amulet starmetal_ore storm_glass tempest_glass thunder_ingot thunderstone unicorn_horn witch_salve" },
            { 3, "aurora_dust ball_lightning dream_spore grave_lantern green_bronze phoenix_feather red_tincture reliquary_bone salt_of_ages seer_s_orb star_shard stormcaller_rod sun_amalgam titan_alloy void_pearl" },
            { 4, "azoth chrysopoeia copper_sun everflame heaven_s_ash living_gold ossuary_crown philosopher_s_salt storm_philter thunder_heart" },
        };

        static Dictionary<string, int> Old() =>
            OldTiers.SelectMany(kv => kv.Value.Split(' ').Select(id => (id, tier: kv.Key))).ToDictionary(x => x.id, x => x.tier);

        ContentData data;
        [SetUp] public void Load() => data = TestContent.Load();

        static string[] Ids(IEnumerable<string> ids) => ids.OrderBy(i => i, System.StringComparer.Ordinal).ToArray();

        [Test] public void OldTierTable_CoversEveryMadeMaterial_ExceptTheWorldSeeds()
        {
            var made = data.materials.Where(m => m.tier > 0 && m.tier < Rarities.MaxTier).Select(m => m.id);
            CollectionAssert.AreEqual(Ids(made), Ids(Old().Keys));
        }

        [Test] public void Retier_IsMonotone_EachOldTierSitsBelowTheNext()
        {
            var old = Old(); var nt = data.materials.ToDictionary(m => m.id, m => m.tier);
            for (int t = 1; t < 4; t++)
                Assert.Less(old.Where(kv => kv.Value == t).Max(kv => nt[kv.Key]), old.Where(kv => kv.Value == t + 1).Min(kv => nt[kv.Key]), "old tier " + t);
        }

        [Test] public void TierSeeker_AfterRetier_MatchesTheMaterialsOfOldTierThreeOrHigher()
        {
            var amount = (int)data.catalysts.First(c => c.id == "tier_seeker").amount;
            var before = Ids(Old().Where(kv => kv.Value >= 3).Select(kv => kv.Key));
            var after = Ids(data.materials.Where(m => m.tier > 0 && m.tier < Rarities.MaxTier && m.tier >= amount).Select(m => m.id));
            CollectionAssert.AreEqual(before, after);
            Assert.IsTrue(data.materials.Where(m => m.tier == Rarities.MaxTier).All(m => m.tier >= amount), "the WorldSeeds (old top tier) still match");
        }

        [TestCase("smugglers_crate", 1, 3)]
        [TestCase("forgotten_satchel", 1, 2)]
        [TestCase("glinting_seam", 2, 3)]
        public void GiveDiscoveryEvent_AfterRetier_DrawsFromTheMaterialsOfItsOldTierRange(string eventId, int oldLo, int oldHi)
        {
            var fx = data.events.First(e => e.id == eventId).options.SelectMany(o => o.outcomes).SelectMany(o => o.gain).Single(g => g.op == Ops.GiveDiscovery);
            int lo = fx.amount, hi = System.Math.Max(lo, fx.amount2);   // RunStart: tier >= amount && tier <= max(amount, amount2)
            var before = Ids(Old().Where(kv => kv.Value >= oldLo && kv.Value <= oldHi).Select(kv => kv.Key));
            var after = Ids(data.materials.Where(m => m.tier > 0 && m.tier < Rarities.MaxTier && m.tier >= lo && m.tier <= hi).Select(m => m.id));
            CollectionAssert.AreEqual(before, after);
        }
    }
}
