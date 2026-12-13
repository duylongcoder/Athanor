using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>The reactions on a material's page: pictures that open other pages, and "?" cells that count what is left without saying which.</summary>
    public class JournalRecipeIconTests
    {
        const string Prefab = "Assets/Prefabs/Views/Journal.prefab";

        static PrefabFixture Open(Journal book, out JournalView view, out ContentDb db, System.Func<string, bool> openStarters = null)
        {
            var f = new PrefabFixture(Prefab);
            db = new ContentDb(ContentAssets.Data());
            view = f.Get<JournalView>();
            view.Bind(db);
            view.Open(book, openStarters);
            return f;
        }

        static string[] Pictures(JournalRow row) => row.cells.Where(c => c.gameObject.activeSelf).Select(c => c.icon.name).ToArray();
        static JournalRow[] Shown(JournalView v) => v.Rows.Where(r => r.gameObject.activeSelf).ToArray();
        static RecipeData TwoItem(ContentDb db) => db.Recipes.First(r => r.items.Length == 2 && !JournalPages.MakesSeed(db, r) && r.items.All(i => db.Material(i).tier == 0));
        static ContentDb Db() => new ContentDb(ContentAssets.Data());

        [Test]
        public void KnownReaction_ShowsItemsThenResult_OnTheItemsPageAndOnTheResultsPage()
        {
            var r = TwoItem(Db());
            var book = new Journal(); book.Learn(r.items);
            using (Open(book, out var view, out _))
            {
                foreach (var id in new[] { r.items[0], r.items[1], r.result })
                {
                    view.ShowMaterial(id);
                    Assert.AreEqual(1, Shown(view).Length, id);
                    CollectionAssert.AreEqual(r.items.Append(r.result), Pictures(Shown(view)[0]), id);
                    Assert.AreEqual("+=", string.Concat(Shown(view)[0].signs.Select(s => s.Text)), id);
                }
            }
        }

        [Test]
        public void Click_OnAPicture_OpensThatMaterialsPage()
        {
            var r = TwoItem(Db());
            var book = new Journal(); book.Learn(r.items);
            using (Open(book, out var view, out var db))
            {
                view.ShowMaterial(r.items[0]);
                Shown(view)[0].cells[2].click.onClick();
                Assert.AreEqual(db.Material(r.result).name, view.Title.Text);
            }
        }

        [Test]
        public void UnknownCells_CountWhatIsLeft_AndNoPictureGivesOneAway()
        {
            using (Open(new Journal(), out var view, out var db))
            {
                foreach (var m in db.Starters)
                {
                    int left = JournalPages.ReactionsOf(db, m.id).Length;
                    view.ShowMaterial(m.id);
                    Assert.AreEqual(System.Math.Min(8, left), view.UnknownCells, m.id);
                    Assert.AreEqual(left == 0 ? "" : Loc.T("ui.journal.left", ("n", left)), view.UnknownText, m.id);
                    Assert.IsEmpty(Shown(view), m.id);
                }
            }
        }

        [Test]
        public void EverythingFound_HasNoUnknownCells_AndThePagerReachesEveryReaction()
        {
            var book = new Journal(); foreach (var r in Db().Recipes) book.Learn(r.items);
            using (Open(book, out var view, out var db))
            {
                foreach (var id in JournalPages.Materials(db))
                {
                    var all = JournalPages.ReactionsOf(db, id);
                    view.ShowMaterial(id);
                    Assert.AreEqual(0, view.UnknownCells, id);
                    int seen = 0;
                    for (int p = 0; p < (all.Length + view.Rows.Count - 1) / view.Rows.Count; p++)
                    {
                        seen += Shown(view).Length;
                        Assert.IsFalse(Shown(view).SelectMany(Pictures).Any(i => JournalPages.SeedIds(db).Contains(i)), id + ": no WorldSeed on the materials page");
                        if (view.Pager.gameObject.activeSelf) view.Pager.GetComponent<Clickable>().onClick();
                    }
                    Assert.AreEqual(all.Length, seen, id);
                }
            }
        }

        [Test]
        public void OpenHints_FollowTheReactions_OnTheMaterialsPage()
        {
            var db0 = Db(); string id = db0.Starters[0].id;
            var book = new Journal(); book.AddHint(id, Kind.Beast); book.AddHeatHint(id, 14);
            using (Open(book, out var view, out _))
            {
                view.ShowMaterial(id);
                Assert.AreEqual(2, Shown(view).Length);
                Assert.IsTrue(Shown(view).All(r => r.hint.Text != "" && Pictures(r).Length == 0));
            }
        }
    }
}
