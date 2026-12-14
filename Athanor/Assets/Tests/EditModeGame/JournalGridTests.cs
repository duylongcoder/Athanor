using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>The Journal's one page of materials: every cell in view, inside the page, and the selection.</summary>
    public class JournalGridTests
    {
        const string Prefab = "Assets/Prefabs/Views/Journal.prefab";

        static PrefabFixture Open(out JournalView view, out ContentDb db)
        {
            var f = new PrefabFixture(Prefab);
            db = new ContentDb(ContentAssets.Data());
            view = f.Get<JournalView>();
            view.Bind(db);
            view.Open(new Journal());
            return f;
        }

        [Test]
        public void Cells_OnePerMaterial_AllShownTogether_NoneOverAnother()
        {
            using (Open(out var view, out var db))
            {
                var ids = JournalPages.Materials(db);
                var rects = ids.Select(view.CellRect).ToArray();
                Assert.AreEqual(ids.Length, rects.Distinct().Count());
                foreach (var id in ids) Assert.IsTrue(view.GetComponentsInChildren<JournalCell>().Any(c => c.icon.name == id), id + " is drawn");
                Assert.LessOrEqual(rects.Max(r => r.yMax), view.HintsRect.yMin, "the grid ends above the hints");
            }
        }

        [Test]
        public void JournalGrid_CellRect_IsWhereShowMaterialPutsPick()
        {
            using (Open(out var view, out var db))
            {
                string last = JournalPages.Materials(db).Last();
                Assert.AreEqual(view.CellRect(last), view.ShowMaterial(last));
                Assert.AreNotEqual(view.CellRect(last), view.CellRect(JournalPages.Materials(db)[0]));
                Assert.AreEqual(Loc.T("ui.journal.unknown"), view.Title.Text, "not made yet: not named");
            }
        }

        [Test]
        public void LockedStarter_SaysItIsLocked_AndNotWhatItIs()
        {
            using (Open(out var view, out var db))
            {
                view.Open(new Journal(), id => !db.Material(id).locked);
                view.ShowMaterial(db.Starters.First(m => m.locked).id);
                Assert.AreEqual(Loc.T("ui.journal.locked"), view.Title.Text);
                Assert.AreEqual(0, view.UnknownCells, "nothing about its reactions");
            }
        }
    }
}
