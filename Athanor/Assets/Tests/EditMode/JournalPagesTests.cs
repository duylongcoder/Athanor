using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    public class JournalPagesTests
    {
        static ContentDb Real() => new ContentDb(TestContent.Load());

        [Test] public void Materials_RealContent_FitTheGridAndLeaveOutTheWorldSeeds()
        {
            var db = Real();
            var ids = JournalPages.Materials(db);
            var seeds = JournalPages.SeedIds(db);
            Assert.IsNotEmpty(seeds);
            CollectionAssert.IsNotSubsetOf(seeds, ids);
            Assert.AreEqual(db.Materials.Count - seeds.Length, ids.Length);
            CollectionAssert.AllItemsAreUnique(ids);
            Assert.That(ids.Length, Is.LessThanOrEqualTo(JournalPages.Capacity));
        }

        [Test] public void RecipeTotal_IsEightyFive_AndKnownSeedRecipesAreNotFound()
        {
            var db = Real();
            Assert.AreEqual(88, db.Recipes.Count);
            Assert.AreEqual(85, JournalPages.RecipeTotal(db));
            var seeds = JournalPages.SeedIds(db);
            var book = new Journal();
            var normal = db.Recipes.First(r => !seeds.Contains(r.result));
            book.Learn(normal.items);
            Assert.AreEqual(1, JournalPages.RecipesFound(db, book));
            foreach (var r in db.Recipes.Where(r => seeds.Contains(r.result))) book.Learn(r.items);
            Assert.AreEqual(1, JournalPages.RecipesFound(db, book), "three known seed recipes add nothing");
            Assert.AreEqual(85, JournalPages.RecipeTotal(db));
        }

        [Test] public void GoalStats_CountLikeTheJournal_SeedRecipesAddNothingAndEightyFiveComplete()
        {
            var db = Real();
            var seeds = JournalPages.SeedIds(db);
            var profile = new Profile();
            var book = new Journal();
            foreach (var r in db.Recipes.Where(r => seeds.Contains(r.result))) book.Learn(r.items);
            Assert.AreEqual(0, profile.Stat(StatIds.JournalEntries, db, book), "a known seed recipe adds nothing");
            foreach (var r in db.Recipes.Where(r => !seeds.Contains(r.result)).Skip(1)) book.Learn(r.items);
            Assert.AreEqual(84, profile.Stat(StatIds.JournalEntries, db, book));
            Assert.AreEqual(JournalPages.RecipesFound(db, book), profile.Stat(StatIds.JournalEntries, db, book));
            Assert.AreEqual(0, profile.Stat(StatIds.JournalComplete, db, book), "one non-seed recipe short");
            var all = new Journal();
            foreach (var r in db.Recipes.Where(r => !seeds.Contains(r.result))) all.Learn(r.items);
            Assert.AreEqual(JournalPages.RecipeTotal(db), profile.Stat(StatIds.JournalEntries, db, all));
            Assert.AreEqual(1, profile.Stat(StatIds.JournalComplete, db, all), "85 of 85 completes the journal without a seed");
            var done = profile.Evaluate(db, all).Select(g => g.Goal.id).ToList();
            CollectionAssert.IsSubsetOf(new[] { "g_journal10", "g_journal20", "g_journal30", "g_journalfull" }, done);
        }

        [Test] public void Materials_StartersFirst_ThenRarityThenTierThenOrdinalId()
        {
            var db = Real();
            var flat = JournalPages.Materials(db).Select(db.Material).ToArray();
            int starters = db.Materials.Count(m => m.starter);
            Assert.IsTrue(flat.Take(starters).All(m => m.starter) && flat.Skip(starters).All(m => !m.starter));
            for (int i = 1; i < flat.Length; i++)
            {
                var a = flat[i - 1]; var b = flat[i];
                int ra = Rarities.Rank(Rarities.RarityOf(a)), rb = Rarities.Rank(Rarities.RarityOf(b));
                Assert.LessOrEqual(ra, rb, a.id + " before " + b.id);
                if (ra == rb) { Assert.LessOrEqual(a.tier, b.tier, a.id + " before " + b.id); if (a.tier == b.tier) Assert.Less(string.CompareOrdinal(a.id, b.id), 0, a.id + " before " + b.id); }
            }
        }

        [Test] public void ReactionsOf_CountsWhatAMaterialMakesAndWhatMakesIt_ButNoSeedRecipe()
        {
            var db = Real();
            foreach (var id in JournalPages.Materials(db))
            {
                var found = JournalPages.ReactionsOf(db, id);
                Assert.AreEqual(db.Recipes.Count(r => !JournalPages.MakesSeed(db, r) && (r.result == id || r.items.Contains(id))), found.Length, id);
                Assert.IsTrue(found.All(r => !JournalPages.MakesSeed(db, r)), id);
            }
            var seedItem = db.Recipes.First(r => JournalPages.MakesSeed(db, r)).items[0];
            Assert.Greater(JournalPages.ReactionsOf(db, seedItem).Length, 0, "a Mythic is made from something");
        }
    }
}
