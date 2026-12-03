using System.Linq;
using System.Reflection;
using Athanor.Gameplay;
using Athanor.Game;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>
    /// The run-over depth row (owner, phase-5-prep 2026-11-16): a won run says "Planted at depth n" on one line with no value;
    /// a lost run says "Depth reached" with "n of 5". The view is reused, so each path must undo the other, and the bound key must
    /// follow a language change.
    /// </summary>
    public class RunOverDepthTests
    {
        PrefabFixture fixture;
        RunOverView view;

        [Test] public void ReactionsText_CountsLikeTheJournal_NoSeedRecipes()
        {
            var db = new ContentDb(ContentAssets.Data());
            var book = new Journal();
            foreach (var r in db.Recipes) book.Learn(r.items);                       // everything known, seed recipes included
            Assert.AreEqual(Loc.T("ui.common.of", ("a", 84), ("b", 84)), RunOverView.ReactionsText(book, db));
        }

        [SetUp] public void Build()
        {
            Loc.Set(Loc.English);
            fixture = new PrefabFixture("Assets/Prefabs/Views/RunOver.prefab");
            view = fixture.Get<RunOverView>();
            view.Bind();
        }

        [TearDown] public void Restore()
        {
            fixture.Destroy();
            Loc.Set(Loc.English);
        }

        // labels under a hidden view do not hear Loc.Changed in edit mode; run the same rewrite the label runs on a language change
        static void Relabel(Label l) => typeof(Label).GetMethod("Relabel", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(l, null);

        static readonly int Final = new ContentDb(ContentAssets.Data()).FinalDepth;

        static string Of(int n) => Loc.T("ui.common.of", ("a", n), ("b", Final));

        // Under the dialog there is no free row: the bench candles' flames (art rows 285-289) on a win and the hand's cards (from row 291)
        // on a loss show through the dim. The free rows are inside the frame, between the buttons (last row 270) and its edge (row 283).
        // Measured on the web build (B32 autoplay q1_end, win and loss); the line is 8 rows tall from its anchor.
        const float ButtonsBottomRow = 270, FrameEdgeRow = 283, LineRows = 8;

        [Test]
        public void RunCode_SitsInsideTheFrame_BetweenTheButtonsAndTheEdge()
        {
            // Arrange
            view.ShowCode("ABCD-EFGH-JKLM");
            var code = fixture.Root.GetComponentsInChildren<Label>(true).First(l => l.name == "Run code");
            // Act
            float top = Px.H / 2f - code.transform.position.y;                       // the line's anchor, in art rows from the top
            // Assert
            Assert.IsTrue(code.gameObject.activeSelf);
            Assert.Greater(top, ButtonsBottomRow, "the run code must sit below the buttons");
            Assert.Less(top + LineRows, FrameEdgeRow, "and above the frame's edge, off the candles and the hand");
        }

        [Test]
        public void Won_ShowsPlantedAtDepth_OnOneLine_WithNoValue()
        {
            view.ShowDepth(true, 4, Final);
            Assert.AreEqual("Planted at depth 4", view.DepthName.Text);
            Assert.AreEqual("", view.DepthValue.Text);
        }

        [Test]
        public void Lost_ShowsDepthReached_AndNOfFive()
        {
            view.ShowDepth(false, 3, Final);
            Assert.AreEqual("Depth reached", view.DepthName.Text);
            Assert.AreEqual(Of(3), view.DepthValue.Text);
        }

        [Test]
        public void WonThenLost_OnTheSameView_RestoresTheLostRow()
        {
            view.ShowDepth(true, 4, Final);
            view.ShowDepth(false, 2, Final);
            Assert.AreEqual("Depth reached", view.DepthName.Text);
            Assert.AreEqual(Of(2), view.DepthValue.Text);
            view.ShowDepth(true, 5, Final);
            Assert.AreEqual("Planted at depth 5", view.DepthName.Text);
            Assert.AreEqual("", view.DepthValue.Text);
        }

        [Test]
        public void Relabel_AfterLanguageChange_KeepsEachPathsText()
        {
            view.ShowDepth(true, 4, Final);
            Loc.Set(Loc.Vietnamese);
            Relabel(view.DepthName);
            Assert.AreEqual(Loc.T("ui.runover.planted_at", ("n", 4)), view.DepthName.Text);
            Assert.AreNotEqual(Loc.T("ui.runover.depth_reached"), view.DepthName.Text);

            view.ShowDepth(false, 3, Final);
            Loc.Set(Loc.English);
            Relabel(view.DepthName);
            Assert.AreEqual("Depth reached", view.DepthName.Text);
        }
    }
}
