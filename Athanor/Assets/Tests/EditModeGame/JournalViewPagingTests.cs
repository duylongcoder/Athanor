using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>The Journal's pager and title bands (Release 1, Task 4): one page per rarity band, Prev and Next with no wrap, no star on a starter.</summary>
    public class JournalViewPagingTests
    {
        const string Prefab = "Assets/Prefabs/Views/Journal.prefab";

        static ContentDb Db() => new ContentDb(ContentAssets.Data());

        static PrefabFixture Open(out JournalView view, out ContentDb db)
        {
            var f = new PrefabFixture(Prefab);
            db = Db();
            view = f.Get<JournalView>();
            view.Bind(db);
            view.Open(new Journal());
            return f;
        }

        [Test]
        public void Pager_FirstPage_PrevIsOffAndNextIsOn()
        {
            using (Open(out var view, out _))
            {
                Assert.AreEqual(0, view.Page);
                Assert.IsFalse(view.PrevClick.enabled);
                Assert.IsTrue(view.NextClick.enabled);
            }
        }

        [Test]
        public void Pager_LastPage_NextIsOffAndPrevIsOn_AndNextDoesNotWrap()
        {
            using (Open(out var view, out _))
            {
                for (int i = 0; i < view.PageCount - 1; i++) view.NextClick.onClick();
                Assert.AreEqual(view.PageCount - 1, view.Page);
                Assert.IsFalse(view.NextClick.enabled);
                Assert.IsTrue(view.PrevClick.enabled);

                view.NextClick.onClick();       // a click on the off button changes nothing

                Assert.AreEqual(view.PageCount - 1, view.Page);
            }
        }

        [Test]
        public void Pager_ButtonFace_DiffersBetweenOnAndOff_AndKeepsTextReadable()
        {
            using (Open(out var view, out _))
            {
                Color Body(Clickable c) => c.GetComponentsInChildren<SpriteRenderer>()[2].color;      // edge, rim, body, highlight, lip
                var off = Body(view.PrevClick); var on = Body(view.NextClick);         // page 0: Prev off, Next on
                Assert.AreNotEqual(on, off);
                Assert.Greater(Mathf.Abs(on.r - off.r) + Mathf.Abs(on.g - off.g) + Mathf.Abs(on.b - off.b), 0.5f, "plainly another colour, not a tint");
                Assert.AreNotEqual(view.PrevClick.GetComponent<Label>().Color, view.NextClick.GetComponent<Label>().Color, "text colour follows the state");
            }
        }

        [Test]
        public void Pager_NextThenPrev_ReturnsToTheSamePage()
        {
            using (Open(out var view, out _))
            {
                view.NextClick.onClick();
                Assert.AreEqual(1, view.Page);

                view.PrevClick.onClick();

                Assert.AreEqual(0, view.Page);
                Assert.IsFalse(view.PrevClick.enabled);
            }
        }

        [Test]
        public void Band_EachPage_NamesItsRarityInItsTone()
        {
            using (Open(out var view, out var db))
            {
                var pages = JournalPages.Build(db);
                for (int p = 0; p < pages.Pages.Count; p++)
                {
                    Assert.AreEqual(Loc.T(pages.Pages[p].TitleKey), view.BandTitle.Text, "page " + p);
                    Assert.AreEqual(Wording.RarityTone(pages.Pages[p].Rarity), view.BandTitle.Color, "page " + p);
                    view.NextClick.onClick();
                    if (p == pages.Pages.Count - 1) break;
                }
            }
        }

        [Test]
        public void Band_CommonPage_HasTheStarterSubTitle_AndOtherPagesNone()
        {
            using (Open(out var view, out _))
            {
                Assert.AreEqual(Loc.Upper(Loc.T(JournalPages.StarterKey)), view.GroupLabel.Text);
                view.NextClick.onClick();
                Assert.AreEqual(Loc.Upper(Loc.T("ui.journal.materials")), view.GroupLabel.Text);
            }
        }

        [Test]
        public void Starter_Cell_ShowsNoStarAndNoRarityWord()
        {
            using (Open(out var view, out var db))
            {
                Assert.IsEmpty(view.GetComponentsInChildren<Transform>(true).Where(t => t.name == "star" && t.GetComponentInParent<JournalCell>() != null), "no corner star on any cell");
                foreach (var s in db.Starters)
                {
                    view.GetComponentsInChildren<JournalCell>(true).First(c => c.icon.name == s.id).click.onClick();
                    Assert.AreEqual("", view.PageTier.Text, s.id);
                }
            }
        }

        [Test]
        public void CellRect_ById_IsOnTheMaterialsPage_AndShowMaterialOpensThatPage()
        {
            using (Open(out var view, out var db))
            {
                var pages = JournalPages.Build(db);
                string last = pages.Pages[pages.Pages.Count - 1].Cells[0];

                var rect = view.CellRect(last);
                var shown = view.ShowMaterial(last);

                Assert.AreEqual(pages.Pages.Count - 1, view.Page);
                Assert.AreEqual(rect, shown);
                Assert.Greater(rect.width, 0);
            }
        }

        [Test]
        public void Cells_StartersFillWholeRows_AndTheRestOfCommonStartsOnTheNextRow()
        {
            using (Open(out var view, out var db))
            {
                var common = JournalPages.Build(db).Pages[0];
                Assume.That(common.StarterCount % 10, Is.Not.EqualTo(0));
                float starterRow = view.CellRect(common.Cells[common.StarterCount - 1]).y;
                float firstRest = view.CellRect(common.Cells[common.StarterCount]).y;
                Assert.Greater(firstRest, starterRow, "the first non-starter sits on a row below the last starter");
                Assert.AreEqual(view.CellRect(common.Cells[0]).x, view.CellRect(common.Cells[common.StarterCount]).x, "and in column 0");
            }
        }

        [Test]
        public void Cells_OnePerJournalledMaterial_NoWorldSeed()
        {
            using (Open(out var view, out var db))
            {
                var total = JournalPages.Build(db).Count;
                Assert.Less(total, db.Materials.Count, "content has WorldSeeds");
                Assert.That(view.GetComponentsInChildren<JournalCell>(true).Length, Is.EqualTo(total));
            }
        }
    }
}
