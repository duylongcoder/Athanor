using Athanor.Gameplay;
using Athanor.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Athanor.Tests
{
    /// <summary>A put-down run survives PlayerPrefs, a damaged one is dropped, and the title asks Continue or New run with the skip dialog.</summary>
    public class RunSaveStoreTests
    {
        string before;

        [SetUp] public void Keep() { before = PlayerPrefs.GetString(Save.RunKey, null); PlayerPrefs.DeleteKey(Save.RunKey); }

        [TearDown]
        public void Restore()
        {
            if (before == null) PlayerPrefs.DeleteKey(Save.RunKey); else PlayerPrefs.SetString(Save.RunKey, before);
            PlayerPrefs.Save();
        }

        static RunSaveData SomeRun()
        {
            var db = new ContentDb(ContentAssets.Data());
            var run = new RunState(db, new Journal(), 4, 1, RunOptions.Full(Unlocks.Fresh(db)));
            new AutoPlayer(db).Step(run);
            return RunSave.Capture(run);
        }

        [Test]
        public void StoreRun_ThenLoadRun_GivesTheSameMoves()
        {
            // Arrange
            var save = SomeRun();
            // Act
            Save.StoreRun(save);
            var back = Save.LoadRun();
            // Assert
            Assert.IsTrue(Save.HasRun);
            Assert.AreEqual(save.seed, back.seed);
            Assert.AreEqual(save.actions.Length, back.actions.Length);
            Assert.AreEqual(save.actions[save.actions.Length - 1].kind, back.actions[back.actions.Length - 1].kind);
        }

        [Test]
        public void LoadRun_NothingSaved_IsNull()
        {
            // Act + Assert
            Assert.IsFalse(Save.HasRun);
            Assert.IsNull(Save.LoadRun());
        }

        [Test]
        public void LoadRun_Garbage_IsNullAndForgotten()
        {
            // Arrange
            PlayerPrefs.SetString(Save.RunKey, "{not json");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"\[save\] run unreadable"));
            // Act
            var back = Save.LoadRun();
            // Assert
            Assert.IsNull(back);
            Assert.IsFalse(Save.HasRun);
        }

        [Test]
        public void ClearRun_AfterStore_LeavesNoRun()
        {
            // Arrange
            Save.StoreRun(SomeRun());
            // Act
            Save.ClearRun();
            // Assert
            Assert.IsFalse(Save.HasRun);
        }

        const string TitlePrefab = "Assets/Prefabs/Views/Title.prefab";

        [Test]
        public void AskResume_TitlePrefab_ContinueAnswersTrueAndShowsTheDepth()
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
                view.AskResume(3, go => answer = go);
                var dialog = f.Root.transform.Find("Skip");
                var texts = string.Join("|", System.Array.ConvertAll(dialog.GetComponentsInChildren<Label>(true), l => l.Text));
                dialog.Find("Button ui.title.skip_prompt_play").GetComponent<Clickable>().onClick();
                // Assert
                StringAssert.Contains(Loc.T("ui.title.resume_body1", ("depth", 3)), texts);
                StringAssert.Contains(Loc.T("ui.title.continue"), texts);
                Assert.AreEqual(true, answer);
                Assert.IsFalse(dialog.gameObject.activeSelf);
            }
            finally { f.Destroy(); }
        }

        [Test]
        public void AskSkip_AfterAskResume_ShowsTheSkipWordsAgain()
        {
            var f = new PrefabFixture(TitlePrefab);
            try
            {
                // Arrange
                var view = f.Get<TitleView>();
                view.Bind(new Settings(), TestFx.Make(f.Root.transform));
                view.Open(0, 0, 0, 0);
                view.AskResume(2, _ => { });
                f.Root.transform.Find("Skip").Find("Button ui.title.skip_tutorial").GetComponent<Clickable>().onClick();
                // Act
                view.AskSkip(_ => { });
                var texts = string.Join("|", System.Array.ConvertAll(f.Root.transform.Find("Skip").GetComponentsInChildren<Label>(true), l => l.Text));
                // Assert
                StringAssert.Contains(Loc.T("ui.title.skip_prompt_title"), texts);
                StringAssert.Contains(Loc.T("ui.title.skip_prompt_play"), texts);
                StringAssert.DoesNotContain(Loc.T("ui.title.continue"), texts);
            }
            finally { f.Destroy(); }
        }
    }
}
