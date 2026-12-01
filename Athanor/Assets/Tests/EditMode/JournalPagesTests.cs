using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    public class JournalPagesTests
    {
        static ContentDb Real() => new ContentDb(TestContent.Load());
        static JournalPages Pages() => JournalPages.Build(Real());

        [Test] public void Build_RealContent_OneEnglishPagePerBandButNoWorldSeed()
        {
            var p = Pages();
            CollectionAssert.AreEqual(new[] { "Common", "Uncommon", "Rare", "Epic", "Legendary", "Mythic" }, p.Pages.Select(x => x.Rarity).ToArray());
            CollectionAssert.AreEqual(Enumerable.Repeat(0, 6).ToArray(), p.Pages.Select(x => x.Part).ToArray());
            Assert.AreEqual("ui.journal.band.mythic", p.Pages[5].TitleKey);
        }

        [Test] public void Build_WorldSeeds_AreNotListed()
        {
            var db = Real();
            var p = JournalPages.Build(db);
            var seeds = JournalPages.SeedIds(db);
            Assert.IsNotEmpty(seeds);
            foreach (var s in seeds) { Assert.AreEqual(-1, p.PageOf(s), s); Assert.AreEqual(-1, p.IndexInPage(s), s); }
            Assert.AreEqual(db.Materials.Count - seeds.Length, p.Pages.Sum(x => x.Cells.Length));
            Assert.AreEqual(p.Pages.Sum(x => x.Cells.Length), p.Count);
        }

        [Test] public void RecipeTotal_IsEightyFour_AndKnownSeedRecipesAreNotFound()
        {
            var db = Real();
            Assert.AreEqual(87, db.Recipes.Count);
            Assert.AreEqual(84, JournalPages.RecipeTotal(db));
            var seeds = JournalPages.SeedIds(db);
            var book = new Journal();
            var normal = db.Recipes.First(r => !seeds.Contains(r.result));
            book.Learn(normal.items);
            Assert.AreEqual(1, JournalPages.RecipesFound(db, book));
            foreach (var r in db.Recipes.Where(r => seeds.Contains(r.result))) book.Learn(r.items);
            Assert.AreEqual(1, JournalPages.RecipesFound(db, book), "three known seed recipes add nothing");
            Assert.AreEqual(84, JournalPages.RecipeTotal(db));
        }

        [Test] public void GoalStats_CountLikeTheJournal_SeedRecipesAddNothingAndEightyFourComplete()
        {
            var db = Real();
            var seeds = JournalPages.SeedIds(db);
            var profile = new Profile();
            var book = new Journal();
            foreach (var r in db.Recipes.Where(r => seeds.Contains(r.result))) book.Learn(r.items);
            Assert.AreEqual(0, profile.Stat(StatIds.JournalEntries, db, book), "a known seed recipe adds nothing");
            foreach (var r in db.Recipes.Where(r => !seeds.Contains(r.result)).Skip(1)) book.Learn(r.items);
            Assert.AreEqual(83, profile.Stat(StatIds.JournalEntries, db, book));
            Assert.AreEqual(JournalPages.RecipesFound(db, book), profile.Stat(StatIds.JournalEntries, db, book));
            Assert.AreEqual(0, profile.Stat(StatIds.JournalComplete, db, book), "one non-seed recipe short");
            var all = new Journal();
            foreach (var r in db.Recipes.Where(r => !seeds.Contains(r.result))) all.Learn(r.items);
            Assert.AreEqual(JournalPages.RecipeTotal(db), profile.Stat(StatIds.JournalEntries, db, all));
            Assert.AreEqual(1, profile.Stat(StatIds.JournalComplete, db, all), "84 of 84 completes the journal without a seed");
            var done = profile.Evaluate(db, all).Select(g => g.Goal.id).ToList();
            CollectionAssert.IsSubsetOf(new[] { "g_journal10", "g_journal20", "g_journal30", "g_journalfull" }, done);
        }

        [Test] public void Build_CommonBand_ListsStartersFirstThenTierOneAndNoStarterHasARarity()
        {
            var db = Real();
            var common = Pages().Pages[0];
            var starters = db.Materials.Where(m => m.starter).Select(m => m.id).OrderBy(i => i, System.StringComparer.Ordinal).ToArray();
            Assert.AreEqual(starters.Length, common.StarterCount);
            CollectionAssert.AreEqual(starters, common.Cells.Take(common.StarterCount).ToArray());
            Assert.AreEqual("ui.journal.band.starter", common.StarterKey);
            Assert.IsTrue(common.Cells.Skip(common.StarterCount).All(id => db.Material(id).tier == 1));
            Assert.IsTrue(Pages().Pages.Skip(1).All(x => x.StarterCount == 0 && x.StarterKey == null));
        }

        [Test] public void Build_AllPages_OrderIsRarityThenTierThenOrdinalId()
        {
            var db = Real();
            var flat = Pages().Pages.SelectMany(x => x.Cells).Select(db.Material).ToArray();
            for (int i = 1; i < flat.Length; i++)
            {
                var a = flat[i - 1]; var b = flat[i];
                int ra = Rarities.Rank(Rarities.RarityOf(a)), rb = Rarities.Rank(Rarities.RarityOf(b));
                Assert.LessOrEqual(ra, rb, a.id + " before " + b.id);
                if (ra == rb) { Assert.LessOrEqual(a.tier, b.tier, a.id + " before " + b.id); if (a.tier == b.tier) Assert.Less(string.CompareOrdinal(a.id, b.id), 0, a.id + " before " + b.id); }
            }
        }

        [Test] public void PageOf_RealMaterials_AndIndexInPageFindThem()
        {
            var db = Real(); var p = JournalPages.Build(db);
            var top = db.Materials.Where(m => m.tier == 10).OrderBy(m => m.id, System.StringComparer.Ordinal).First();
            Assert.AreEqual(5, p.PageOf(top.id)); Assert.AreEqual(0, p.IndexInPage(top.id));
            var t1 = db.Materials.Where(m => m.tier == 1).OrderBy(m => m.id, System.StringComparer.Ordinal).First();
            Assert.AreEqual(0, p.PageOf(t1.id)); Assert.AreEqual(p.Pages[0].StarterCount, p.IndexInPage(t1.id));
            Assert.AreEqual(-1, p.PageOf("nope")); Assert.AreEqual(-1, p.PageOf(null));
            foreach (var m in db.Materials.Where(m => m.tier < 12))
                Assert.AreEqual(m.id, p.Pages[p.PageOf(m.id)].Cells[p.IndexInPage(m.id)]);
        }

        [Test] public void Build_BandOverCapacity_SplitsIntoContinuationPagesWithTheSameTitle()
        {
            var mats = Enumerable.Range(0, 5).Select(i => TestContent.Mat("s" + i, "Ore", 0))
                .Concat(Enumerable.Range(0, 70).Select(i => TestContent.Mat("c" + i.ToString("D2"), "Ore", 1))).ToArray();
            var db = new ContentDb(new ContentData { materials = mats, recipes = new RecipeData[0], catalysts = new CatalystData[0], rules = TestContent.Today, depthTargets = new[] { 1, 2, 3, 4 }, depthNames = new[] { "1", "2", "3", "4", "5" }, ultimate = "c00" });
            var p = JournalPages.Build(db);
            CollectionAssert.AreEqual(new[] { 60, 15 }, p.Pages.Select(x => x.Cells.Length).ToArray());
            CollectionAssert.AreEqual(new[] { 0, 1 }, p.Pages.Select(x => x.Part).ToArray());
            Assert.AreEqual(p.Pages[0].TitleKey, p.Pages[1].TitleKey);
            Assert.AreEqual(5, p.Pages[0].StarterCount); Assert.AreEqual(0, p.Pages[1].StarterCount);
            Assert.AreEqual(0, p.PageOf("c54")); Assert.AreEqual(59, p.IndexInPage("c54"));   // s0-s4 and c00-c54 fill page 0
            Assert.AreEqual(1, p.PageOf("c55")); Assert.AreEqual(0, p.IndexInPage("c55"));
        }

        [Test] public void Build_TwiceOnTheSameContent_GivesSamePages()
        {
            string Dump(JournalPages p) => string.Join("|", p.Pages.Select(x => x.TitleKey + x.Part + ":" + string.Join(",", x.Cells)));
            Assert.AreEqual(Dump(Pages()), Dump(Pages()));
        }
    }
}
