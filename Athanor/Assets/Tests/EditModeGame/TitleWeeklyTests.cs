using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>The title offers the run of the week with the two-answer dialog, and its progress line names the player's level.</summary>
    public class TitleWeeklyTests
    {
        const string TitlePrefab = "Assets/Prefabs/Views/Title.prefab";

        static string Texts(UnityEngine.Transform t) => string.Join("|", System.Array.ConvertAll(t.GetComponentsInChildren<Label>(true), l => l.Text));

        [Test]
        public void AskWeekly_TitlePrefab_ShowsTheCodeAndPlayItAnswersTrue()
        {
            var f = new PrefabFixture(TitlePrefab);
            try
            {
                // Arrange
                var view = f.Get<TitleView>();
                view.Bind(new Settings(), TestFx.Make(f.Root.transform));
                view.Open(0, 0, 0, 0);
                bool? answer = null;
                // Act
                view.AskWeekly("7KQ2-M9XA-0C4T", go => answer = go);
                var dialog = f.Root.transform.Find("Skip");
                string texts = Texts(dialog);
                dialog.Find("Button ui.title.skip_prompt_play").GetComponent<Clickable>().onClick();
                // Assert
                StringAssert.Contains(Loc.T("ui.title.weekly_title"), texts);
                StringAssert.Contains(Loc.T("ui.run.code", ("code", "7KQ2-M9XA-0C4T")), texts);
                StringAssert.Contains(Loc.T("ui.title.weekly_play"), texts);
                Assert.AreEqual(true, answer);
            }
            finally { f.Destroy(); }
        }

        [Test]
        public void AskWeekly_NewRun_AnswersFalse()
        {
            var f = new PrefabFixture(TitlePrefab);
            try
            {
                // Arrange
                var view = f.Get<TitleView>();
                view.Bind(new Settings(), TestFx.Make(f.Root.transform));
                view.Open(0, 0, 0, 0);
                bool? answer = null;
                view.AskWeekly("7KQ2-M9XA-0C4T", go => answer = go);
                // Act
                f.Root.transform.Find("Skip").Find("Button ui.title.skip_tutorial").GetComponent<Clickable>().onClick();
                // Assert
                Assert.AreEqual(false, answer);
            }
            finally { f.Destroy(); }
        }

        [Test]
        public void AskCheckpoint_TitlePrefab_NamesTheDepthAndFromDepthAnswersTrue()
        {
            var f = new PrefabFixture(TitlePrefab);
            try
            {
                // Arrange
                var view = f.Get<TitleView>();
                view.Bind(new Settings(), TestFx.Make(f.Root.transform));
                view.Open(0, 0, 0, 0);
                bool? answer = null;
                // Act
                view.AskCheckpoint(30, go => answer = go);
                var dialog = f.Root.transform.Find("Skip");
                string texts = Texts(dialog);
                dialog.Find("Button ui.title.skip_prompt_play").GetComponent<Clickable>().onClick();
                // Assert
                StringAssert.Contains(Loc.T("ui.title.checkpoint_title"), texts);
                StringAssert.Contains(Loc.T("ui.title.checkpoint_body1", ("depth", 30)), texts);
                StringAssert.Contains(Loc.T("ui.title.from_depth", ("depth", 30)), texts);
                StringAssert.Contains(Loc.T("ui.title.from_top"), texts);
                Assert.AreEqual(true, answer);
            }
            finally { f.Destroy(); }
        }

        [Test]
        public void Open_SomeGoalsDone_TheProgressLineNamesTheLevel()
        {
            var f = new PrefabFixture(TitlePrefab);
            try
            {
                // Arrange
                var view = f.Get<TitleView>();
                view.Bind(new Settings(), TestFx.Make(f.Root.transform));
                // Act
                view.Open(12, 80, 4, 22, 5);
                // Assert
                StringAssert.Contains(Loc.T("ui.title.progress", ("level", 5), ("known", 12), ("total", 80), ("done", 4), ("goals", 22)), Texts(f.Root.transform));
            }
            finally { f.Destroy(); }
        }
    }
}
