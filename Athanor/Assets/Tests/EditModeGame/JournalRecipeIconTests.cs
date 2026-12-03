using System.Collections.Generic;
using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>The journal's recipe lines (Release 1, Task 4c): an icon before every found material's name, one per name, kept with a wrapped name.</summary>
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

        static string[] Ids(JournalView v) => v.LineIcons.Select(i => i.id).ToArray();

        static int ActiveIcons(JournalView v) => v.GetComponentsInChildren<SpriteRenderer>().Count(r => r.name == "recipeIcon");

        static bool IsSeed(ContentDb db, string id) => JournalPages.SeedIds(db).Contains(id);

        static RecipeData TwoItem(ContentDb db) => db.Recipes.First(r => r.items.Length == 2 && !IsSeed(db, r.result) && r.items.All(i => db.Material(i).tier == 0));

        [Test]
        public void ReactionLine_HasOneIconPerMaterial_InOrder_OnOneLine()
        {
            var db0 = new ContentDb(ContentAssets.Data());
            var r = TwoItem(db0);
            var book = new Journal(); book.Learn(r.items);
            using (Open(book, out var view, out var db))
            {
                view.ShowMaterial(r.items[0]);

                Assert.AreEqual(new[] { r.items[1], r.result }, Ids(view));
                Assert.AreEqual(1, view.LineIcons.Select(i => i.line).Distinct().Count(), "both icons sit on the recipe's line");
                Assert.AreEqual(2, ActiveIcons(view));
            }
        }

        [Test]
        public void MadeFromLine_EveryIngredient_HasAnIcon()
        {
            var db0 = new ContentDb(ContentAssets.Data());
            var r = TwoItem(db0);
            var book = new Journal(); book.Learn(r.items);
            using (Open(book, out var view, out _))
            {
                view.ShowMaterial(r.result);

                Assert.AreEqual(r.items, Ids(view));
            }
        }

        [Test]
        public void LockedStarter_InALine_GetsNoIcon()
        {
            var db0 = new ContentDb(ContentAssets.Data());
            var r = TwoItem(db0);
            var book = new Journal(); book.Learn(r.items);
            using (Open(book, out var view, out _, id => false))      // no starter is open: the ingredients are not found
            {
                view.ShowMaterial(r.result);

                Assert.IsEmpty(Ids(view));
                Assert.AreEqual(0, ActiveIcons(view));
            }
        }

        [Test]
        public void MadeFromLine_WorldSeedRecipe_ShowsNeitherNameNorIcon()
        {
            var db0 = new ContentDb(ContentAssets.Data());
            var seeds = JournalPages.SeedIds(db0);
            var r = db0.Recipes.First(x => seeds.Contains(x.result));
            var book = new Journal(); book.Learn(r.items);
            using (Open(book, out var view, out var db))
            {
                view.ShowMaterial(r.items[0]);

                CollectionAssert.DoesNotContain(Ids(view), r.result);
                for (int k = 0; k < 15; k++) StringAssert.DoesNotContain(db.Material(r.result).name, view.LineText(k));
                Assert.IsEmpty(Ids(view), "the only known recipe of this material makes a seed");
            }
        }

        [Test]
        public void WrappedLine_KeepsAnIconPerMaterial_AndEachIconIsBesideItsName()
        {
            var db0 = new ContentDb(ContentAssets.Data());
            var r = db0.Recipes.Where(x => !IsSeed(db0, x.result) && x.items.All(i => db0.Material(i).tier == 0))     // starters: found from the start
                .OrderByDescending(x => x.items.Concat(new[] { x.result }).Sum(i => db0.Material(i).name.Length)).First();
            var book = new Journal(); book.Learn(r.items);
            using (Open(book, out var view, out var db, id => true))
            {
                var hub = r.items[0];
                view.ShowMaterial(hub);
                var rows = Enumerable.Range(0, 15).Select(view.LineText).Where(t => t.StartsWith("  +") || t.StartsWith("     ")).ToArray();
                var others = r.items.ToList(); others.Remove(hub);

                Assert.Greater(rows.Length, 1, "the longest recipe wraps");
                Assert.AreEqual(others.Count + 1, view.LineIcons.Count);
                Assert.AreEqual(others.Concat(new[] { r.result }).ToArray(), Ids(view));
                Assert.Greater(view.LineIcons.Select(i => i.line).Distinct().Count(), 1, "the icons spread over the wrapped lines");
            }
        }

        [Test]
        public void IconPool_ResetsOnANewSelection_AndOnAPageChange()
        {
            var db0 = new ContentDb(ContentAssets.Data());
            var r = TwoItem(db0);
            var book = new Journal(); book.Learn(r.items);
            using (Open(book, out var view, out _))
            {
                view.ShowMaterial(r.items[0]);
                Assert.AreEqual(2, ActiveIcons(view));
                int pool = view.GetComponentsInChildren<SpriteRenderer>(true).Count(x => x.name == "recipeIcon");

                view.NextClick.onClick();                   // the page changes: the selection moves to its first material, which has no found recipe

                Assert.IsEmpty(view.LineIcons);
                Assert.AreEqual(0, ActiveIcons(view));
                view.PrevClick.onClick(); view.ShowMaterial(r.items[0]);
                Assert.AreEqual(2, ActiveIcons(view));
                Assert.AreEqual(pool, view.GetComponentsInChildren<SpriteRenderer>(true).Count(x => x.name == "recipeIcon"), "the same sprites are reused");
            }
        }

        [Test]
        public void Icon_LinePitch_IconFitsIt()
        {
            using (Open(new Journal(), out var view, out _))
            {
                var so = new UnityEditor.SerializedObject(view);
                int icon = so.FindProperty("layout.iconSize").intValue;
                var l = so.FindProperty("lines");
                float pitch = Mathf.Abs(((Label)l.GetArrayElementAtIndex(1).objectReferenceValue).transform.position.y - ((Label)l.GetArrayElementAtIndex(0).objectReferenceValue).transform.position.y);
                Assert.LessOrEqual(icon + 1, pitch, "an icon leaves a pixel between neighbouring lines");
                Assert.AreEqual(0, icon % 2, "even, so it sits on whole pixels");
            }
        }
    }
}
