using System;
using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>
    /// The recipe rarity floor (owner 2026-12-04, PLAN-R3 § 7), checked by ContentDb from rules.rarityFloor: per result rarity the lowest
    /// input rarity, whether a starter may go in, a rarity at least one input must reach, and the fewest inputs.
    /// </summary>
    public class RarityFloorTests
    {
        static RarityFloorData Row(string result, string minInput = "", bool noStarter = false, string needOne = "", int minItems = 0) =>
            new RarityFloorData { result = result, minInput = minInput, noStarter = noStarter, needOne = needOne, minItems = minItems };

        /// <summary>The owner's full level: Legendary from Rare up and no starter; Mythic from Epic up with a Legendary; WorldSeed from three Mythics.</summary>
        static readonly RarityFloorData[] Strict =
        {
            Row(Rarities.Legendary, Rarities.Rare, noStarter: true),
            Row(Rarities.Mythic, Rarities.Epic, needOne: Rarities.Legendary),
            Row(Rarities.WorldSeed, Rarities.Mythic, minItems: 3),
        };

        /// <summary>One material per rarity band (s a starter, u Uncommon, r Rare, e Epic, l Legendary, m Mythic, w WorldSeed), these recipes and this floor.</summary>
        static ContentData Content(RarityFloorData[] floor, params RecipeData[] recipes)
        {
            var d = TestContent.Tiny();
            d.ultimate = "";
            d.materials = new[]
            {
                TestContent.Mat("s", "Ore", 0), TestContent.Mat("s2", "Plant", 0), TestContent.Mat("u", "Ore", 2), TestContent.Mat("r", "Metal", 4),
                TestContent.Mat("r2", "Metal", 5), TestContent.Mat("e", "Crystal", 6), TestContent.Mat("e2", "Crystal", 7), TestContent.Mat("l", "Potion", 8),
                TestContent.Mat("l2", "Potion", 9), TestContent.Mat("m", "Beast", 10), TestContent.Mat("m2", "Beast", 11), TestContent.Mat("m3", "Beast", 10),
                TestContent.Mat("w", "Plant", 12),
            };
            d.recipes = recipes;
            d.rules.potencyByTier = Enumerable.Range(0, Rarities.MaxTier + 1).Select(t => (long)(t + 1)).ToArray();
            d.rules.rarityFloor = floor;
            return d;
        }

        static RecipeData Rec(string result, params string[] items) => TestContent.Rec(items, 0, result);

        [Test]
        public void Strict_RecipesThatKeepTheFloor_Validate()
        {
            // Arrange
            var d = Content(Strict, Rec("l", "r", "r2"), Rec("m", "l", "e"), Rec("w", "m", "m2", "m3"), Rec("u", "s", "s2"));
            // Act + Assert
            Assert.DoesNotThrow(() => new ContentDb(d));
        }

        [Test]
        public void Strict_LegendaryFromAnUncommon_Throws()
        {
            var d = Content(Strict, Rec("l", "u", "r"));
            Assert.Throws<ArgumentException>(() => new ContentDb(d));
        }

        [Test]
        public void NoStarterRow_LegendaryFromAStarter_Throws()
        {
            // Arrange: no input floor, only "no starter"
            var d = Content(new[] { Row(Rarities.Legendary, noStarter: true) }, Rec("l", "s", "l2"));
            // Act + Assert
            Assert.Throws<ArgumentException>(() => new ContentDb(d));
        }

        [Test]
        public void Strict_MythicWithoutALegendary_Throws()
        {
            var d = Content(Strict, Rec("m", "e", "e2"));
            Assert.Throws<ArgumentException>(() => new ContentDb(d));
        }

        [Test]
        public void Strict_MythicFromARare_Throws()
        {
            var d = Content(Strict, Rec("m", "r", "l"));
            Assert.Throws<ArgumentException>(() => new ContentDb(d));
        }

        [Test]
        public void Strict_WorldSeedFromTwoMythics_Throws()
        {
            var d = Content(Strict, Rec("w", "m", "m2"));
            Assert.Throws<ArgumentException>(() => new ContentDb(d));
        }

        [Test]
        public void FloorRow_UnknownRarity_Throws()
        {
            var d = Content(new[] { Row("Shiny") }, Rec("l", "r", "r2"));
            Assert.Throws<ArgumentException>(() => new ContentDb(d));
        }

        [Test]
        public void FloorBreaks_StrictTableOnPermissiveContent_ListsEachRecipeThatBreaksIt()
        {
            // Arrange: content with no floor, two recipes the strict table refuses and one it keeps
            var db = new ContentDb(Content(new RarityFloorData[0], Rec("l", "s", "r"), Rec("w", "m", "m2"), Rec("m", "l", "e")));
            // Act
            var breaks = db.FloorBreaks(Strict);
            // Assert
            Assert.AreEqual(2, breaks.Count, string.Join("\n", breaks));
            Assert.IsTrue(breaks.Any(b => b.Contains("r+s")), string.Join("\n", breaks));
            Assert.IsTrue(breaks.Any(b => b.Contains("m+m2")), string.Join("\n", breaks));
        }

        [Test]
        public void Shipped_RarityFloor_HasThePermissiveRowsTheContentPasses()
        {
            // Arrange
            var db = new ContentDb(TestContent.Load());
            // Act
            var floor = db.Rules.rarityFloor;
            // Assert: wave 1 ships the rows with nothing set; the content-designer sets the owner's values with the new recipes
            CollectionAssert.AreEqual(new[] { Rarities.Legendary, Rarities.Mythic, Rarities.WorldSeed }, floor.Select(f => f.result).ToArray());
            Assert.AreEqual(0, db.FloorBreaks(floor).Count);
        }
    }
}
