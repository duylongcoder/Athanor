using System;
using System.Collections;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Athanor.Game.Tests.Title
{
    public sealed class TitleRemainingTests
    {
        [UnityTest, Timeout(600000)]
        public IEnumerator TTL_HP_07_HowToPlayLeavesRealProgressUntouched()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: true, journalEntries: 5, runsStarted: 3);
            TutorialManager.Instance.AutoDrive = true;
            TitleHarness.Press(TitleHarness.Part<KitLink>(TitleHarness.Title, "howTo"));
            yield return new WaitUntil(() => GameManager.Instance.State != FlowState.Title);
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Title);
            Assert.That(Save.LoadJournal().KnownPairs.Count, Is.EqualTo(5));
            Assert.That(ProgressManager.Instance.Journal.KnownPairs.Count, Is.EqualTo(5));
            Assert.That(ProgressManager.Instance.Profile.RunsStarted, Is.EqualTo(3));
            Assert.That(SaveManager.Instance.TutorialDone, Is.True);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TTL_HP_08_WatchIntroPlaysSevenScenesThenTitle()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: true);
            var story = TitleHarness.Part<SimpleCutscene>(GameManager.Instance, "story");
            TitleHarness.Press(TitleHarness.Part<KitLink>(TitleHarness.Title, "watchIntro"));
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Intro);
            int lastScene = 0;
            while (GameManager.Instance.State != FlowState.Title)
            {
                lastScene = Math.Max(lastScene, TitleHarness.Value<int>(story, "introScene"));
                yield return null;
            }
            Assert.That(lastScene, Is.EqualTo(7));
            Assert.That(GameManager.Instance.State, Is.EqualTo(FlowState.Title));
        }

        [UnityTest]
        public IEnumerator TTL_WR_01_ClickOnEmptyTitleAreaDoesNothing()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: true);
            yield return TitleHarness.ClickAt(Vector2.zero);
            for (int i = 0; i < 30; i++) yield return null;
            Assert.That(GameManager.Instance.State, Is.EqualTo(FlowState.Title));
            Assert.That(TitleHarness.Title.Asking, Is.False);
            Assert.That(TitleHarness.FindHidden<PauseMenu>().IsOpen, Is.False);
            Assert.That(TitleHarness.FindHidden<SettingsView>().IsOpen, Is.False);
        }
    }
}
