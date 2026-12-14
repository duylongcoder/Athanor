using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>The seeds page of the Journal: three cards, named once planted, their chapters and chapter text; the materials page's total leaves the seeds out.</summary>
    public class JournalSeedPageTests
    {
        const string Prefab = "Assets/Prefabs/Views/Journal.prefab";

        static PrefabFixture Open(Journal book, Profile profile, out JournalView view, out ContentDb db)
        {
            var f = new PrefabFixture(Prefab);
            db = new ContentDb(ContentAssets.Data());
            view = f.Get<JournalView>();
            view.Bind(db);
            view.Open(book, null, profile);
            return f;
        }

        static string[] Seeds() => JournalPages.SeedIds(new ContentDb(ContentAssets.Data()));

        static Profile Planted(string seed, int depth, params int[] chapters) => Profile.FromData(new ProfileData
        {
            planted = new[] { seed }, seeds = new[] { new SeedLogData { seed = seed, bestDepth = depth, chapters = chapters } },
        }, new ContentDb(ContentAssets.Data()));

        static void Press(KitTouch part) => part.GetComponent<Clickable>().onClick();

        [Test]
        public void NothingPlanted_NamesNoSeed_AndEveryChapterIsMissing()
        {
            using (Open(new Journal(), null, out var view, out _))
            {
                Press(view.SeedsTab);
                Assert.AreEqual(3, view.Seeds.Count);
                Assert.IsTrue(view.Seeds.All(s => s.title.Text == Loc.T("ui.journal.seed_unplanted") && s.depth.Text == ""));
                Assert.IsTrue(view.ChapterRows.All(c => c.text.Text == "…" && !c.click.enabled));
            }
        }

        [Test]
        public void PlantedSeed_IsNamedWithItsDepthAndChapters_AndTheOthersStayUnnamed()
        {
            var s = Seeds();
            using (Open(new Journal(), Planted(s[1], 31, 1, 5), out var view, out var db))
            {
                Press(view.SeedsTab);                                   // opens on the planted seed
                Assert.AreEqual(db.Material(s[1]).name, view.Seeds[1].title.Text);
                Assert.AreEqual(Loc.T("ui.runover.deepest_planting", ("n", 31)), view.Seeds[1].depth.Text);
                CollectionAssert.AreEqual(new[] { 1, 5 }, Enumerable.Range(1, 8).Where(n => view.Seeds[1].chapters[n - 1].click.enabled));
                CollectionAssert.AreEqual(new[] { 1, 5 }, Enumerable.Range(1, 8).Where(n => view.ChapterRows[n - 1].click.enabled));
                foreach (int other in new[] { 0, 2 }) Assert.AreEqual(Loc.T("ui.journal.seed_unplanted"), view.Seeds[other].title.Text);
            }
        }

        [Test]
        public void ClickOnAChapter_OpensItsWholeText_AndAnotherCardReturnsToTheList()
        {
            var s = Seeds();
            using (Open(new Journal(), Planted(s[0], 12, 2), out var view, out _))
            {
                Press(view.SeedsTab);
                Assert.IsNull(view.OpenChapterText);
                view.ChapterRows[1].click.onClick();
                Assert.AreEqual(Loc.T("story.chapter.2." + s[0]), view.OpenChapterText);
                view.Seeds[1].click.onClick();
                Assert.IsNull(view.OpenChapterText);
            }
        }

        [Test]
        public void JournalSeedPage_EveryChapter_HasTextInBothLanguages()
        {
            try
            {
                foreach (var lang in new[] { Loc.English, Loc.Vietnamese })
                {
                    Loc.Set(lang);
                    foreach (var s in Seeds()) for (int n = 1; n <= 8; n++) Assert.AreEqual(2, Loc.T("story.chapter." + n + "." + s).Split('\n').Length, lang + " " + s + " " + n);
                }
            }
            finally { Loc.Set(Loc.English); }
        }

        [Test]
        public void JournalSeedPage_Reopening_StartsOnMaterialsPage()
        {
            using (Open(new Journal(), Planted(Seeds()[0], 12, 2), out var view, out _))
            {
                Press(view.SeedsTab);
                view.Open(new Journal());
                Assert.IsTrue(view.MaterialsTab.Open);
                Assert.IsFalse(view.SeedsTab.Open);
            }
        }

        [Test]
        public void JournalSeedPage_FoundCount_NeverCountsSeedRecipes()
        {
            var db0 = new ContentDb(ContentAssets.Data());
            var book = new Journal();
            foreach (var r in db0.Recipes.Where(r => JournalPages.MakesSeed(db0, r))) book.Learn(r.items);      // the player knows all three seed recipes
            using (Open(book, null, out var view, out var db))
                Assert.AreEqual(Loc.T("ui.journal.found", ("known", 0), ("total", db.Recipes.Count - 3)), view.FoundText);
        }

        [Test]
        public void EndingSeed_IsTheMadeSeed_ElseTheContentsUltimate()
        {
            var db = new ContentDb(ContentAssets.Data());
            foreach (var id in Seeds()) Assert.AreEqual(id, RunOverView.EndingSeed(id, db));
            Assert.AreEqual(db.Ultimate, RunOverView.EndingSeed(null, db));
        }
    }
}
