using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>The seed page of the Journal (Release 1, Task 5b): locked until a WorldSeed is planted, then only the planted seeds; the main journal's total; the ending's seed.</summary>
    public class JournalSeedPageTests
    {
        const string Prefab = "Assets/Prefabs/Views/Journal.prefab";

        static PrefabFixture Open(Journal book, string[] planted, out JournalView view, out ContentDb db)
        {
            var f = new PrefabFixture(Prefab);
            db = new ContentDb(ContentAssets.Data());
            view = f.Get<JournalView>();
            view.Bind(db);
            view.Open(book, null, planted);
            return f;
        }

        static string[] Seeds() => JournalPages.SeedIds(new ContentDb(ContentAssets.Data()));

        static string AllText(JournalView v) => string.Join("\n", Enumerable.Range(0, 15).Select(v.LineText));

        [Test]
        public void Locked_NoPlantedSeed_HasNoSeedsButton()
        {
            using (Open(new Journal(), new string[0], out var view, out _))
            {
                Assert.IsFalse(view.SeedsTabShown);
                Assert.IsFalse(view.SeedsClick.gameObject.activeInHierarchy);
                Assert.IsEmpty(view.GetComponentsInChildren<JournalCell>(true).Where(c => Seeds().Contains(c.icon.name)), "no object for any seed while locked");
            }
            using (Open(new Journal(), null, out var view, out _)) Assert.IsFalse(view.SeedsTabShown);      // an old caller passes nothing
        }

        [Test]
        public void Unlocked_FirstPlanting_ShowsTheButton_AndOpeningPageListsOnlyThatSeed()
        {
            var s = Seeds();
            using (Open(new Journal(), new[] { s[1] }, out var view, out var db))
            {
                Assert.IsTrue(view.SeedsTabShown);
                view.SeedsClick.onClick();
                Assert.IsTrue(view.SeedPage);
                CollectionAssert.AreEqual(new[] { s[1] }, view.SeedsListed);
                CollectionAssert.AreEqual(new[] { s[1] }, view.SeedIconsDrawn);
                StringAssert.Contains(db.Material(s[1]).name, AllText(view));
                foreach (var other in s.Where(x => x != s[1]))
                {
                    StringAssert.DoesNotContain(db.Material(other).name, AllText(view));
                    Assert.IsFalse(view.LineIcons.Any(i => i.id == other));
                }
            }
        }

        [Test]
        public void SeedPage_ListsPlantedSeedsInPlantingOrder_EachWithItsRecipeIcons()
        {
            var s = Seeds();
            var order = new[] { s[2], s[0], s[1] };
            using (Open(new Journal(), order, out var view, out var db))
            {
                view.SeedsClick.onClick();
                CollectionAssert.AreEqual(order, view.SeedsListed);
                var named = view.LineIcons.Where(i => order.Contains(i.id)).Select(i => i.id).ToArray();
                CollectionAssert.AreEqual(order, named);                                            // the seeds' own icons, in planting order
                foreach (var id in order)
                {
                    var recipe = db.Recipes.First(r => r.result == id);
                    foreach (var m in recipe.items) Assert.IsTrue(view.LineIcons.Any(i => i.id == m), id + " recipe icon " + m);
                }
            }
        }

        [Test]
        public void SeedPage_NeverNamesOrDrawsAnUnplantedSeed_AndIgnoresUnknownIds()
        {
            var s = Seeds();
            using (Open(new Journal(), new[] { s[0], "nope", "iron_ore", s[0] }, out var view, out var db))
            {
                view.SeedsClick.onClick();
                CollectionAssert.AreEqual(new[] { s[0] }, view.SeedsListed);          // a duplicate, an unknown id and a non-seed are dropped
                Assert.IsEmpty(view.GetComponentsInChildren<JournalCell>(true).Where(c => s.Skip(1).Contains(c.icon.name)), "an unplanted seed has no cell, drawn or not");
                foreach (var other in s.Skip(1)) { StringAssert.DoesNotContain(db.Material(other).name, AllText(view)); CollectionAssert.DoesNotContain(view.SeedIconsDrawn, other); }
            }
        }

        [Test]
        public void SeedPage_ClosesBackToTheMainJournal_AndAReopenStartsThere()
        {
            var s = Seeds();
            using (Open(new Journal(), new[] { s[0] }, out var view, out var db))
            {
                var count = view.MaterialsCountText;
                StringAssert.Contains(" / ", count);
                view.SeedsClick.onClick();
                view.SeedsClick.onClick();                                              // the same button, now Back
                Assert.IsFalse(view.SeedPage);
                Assert.AreEqual(count, view.MaterialsCountText, "the materials count comes back after Seeds then Back");
                Assert.IsEmpty(view.SeedIconsDrawn);
                Assert.IsTrue(view.PrevClick.gameObject.activeSelf && view.NextClick.gameObject.activeSelf);
                StringAssert.DoesNotContain(db.Material(s[0]).name, AllText(view));
                view.SeedsClick.onClick();
                view.Open(new Journal(), null, new[] { s[0] });
                Assert.IsFalse(view.SeedPage);
            }
        }

        [Test]
        public void SeedPage_CountsAndIconsOfTheMainJournal_NeverMentionSeeds()
        {
            var s = Seeds();
            var db0 = new ContentDb(ContentAssets.Data());
            var book = new Journal();
            foreach (var r in db0.Recipes.Where(r => s.Contains(r.result))) book.Learn(r.items);      // the player knows all three seed recipes
            using (Open(book, new string[0], out var view, out var db))
            {
                int total = db.Recipes.Count(r => !s.Contains(r.result));
                Assert.AreEqual(db.Recipes.Count - 3, total);
                Assert.AreEqual(Loc.T("ui.journal.found", ("known", 0), ("total", total)), FoundText(view));    // 84, and the 3 known seed recipes are not counted
            }
        }

        static string FoundText(JournalView v) => ((Label)new UnityEditor.SerializedObject(v).FindProperty("found").objectReferenceValue).Text;

        [Test]
        public void EndingSeed_IsTheMadeSeed_ElseTheContentsUltimate()
        {
            var db = new ContentDb(ContentAssets.Data());
            foreach (var id in Seeds()) Assert.AreEqual(id, RunOverView.EndingSeed(id, db));
            Assert.AreEqual(db.Ultimate, RunOverView.EndingSeed(null, db));
        }
    }
}
