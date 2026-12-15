using System.Collections;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Athanor.Game.Tests.Title
{
    public sealed class TitleScreenTests
    {
        [UnityTest]
        public IEnumerator TTL_HP_03_SkipPromptForSaveWithJournal()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: false, journalEntries: 1);
            yield return TitleHarness.PressBeginAndWaitFor(() => TitleHarness.Title.Asking);
            Assert.That(TitleHarness.Title.Asking, Is.True);
            TitleHarness.Press(TitleHarness.Part<UiButton>(TitleHarness.Title, "skipTutorial"));
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.AspectChoice);
            Assert.That(TitleHarness.Title.Asking, Is.False);
            Assert.That(GameManager.Instance.Run.Depth, Is.EqualTo(1));
            Assert.That(SaveManager.Instance.TutorialDone, Is.True);
        }

        [UnityTest]
        public IEnumerator TTL_HP_04_PlayItRunsTutorial()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: false, journalEntries: 1);
            yield return TitleHarness.PressBeginAndWaitFor(() => TitleHarness.Title.Asking);
            TitleHarness.Press(TitleHarness.Part<UiButton>(TitleHarness.Title, "skipPlay"));
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Bench && GameManager.Instance.Run != null);
            Assert.That(GameManager.Instance.Run.Depth, Is.EqualTo(1));
            Assert.That(TutorialManager.Instance.Finished, Is.False);
            Assert.That(SaveManager.Instance.TutorialDone, Is.False);
        }

        [UnityTest]
        public IEnumerator TTL_HP_05_JournalButtonOpensAndClosesToTitle()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: true);
            var button = TitleHarness.Part<KitRow>(TitleHarness.Title, "journal").Button;
            var restAt = button.transform.position;
            TitleHarness.Press(button);
            var journal = TitleHarness.FindHidden<JournalView>();
            yield return new WaitUntil(() => journal.IsOpen);
            TitleHarness.Press(journal.CloseClick);
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Title);
            Assert.That(journal.IsOpen, Is.False);
            Assert.That(button.transform.position, Is.EqualTo(restAt));
        }

        [UnityTest]
        public IEnumerator TTL_HP_06_GoalsButtonOpensAndClosesToTitle()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: true);
            TitleHarness.Press(TitleHarness.Part<KitRow>(TitleHarness.Title, "goals").Button);
            var goals = TitleHarness.FindHidden<GoalsView>();
            yield return new WaitUntil(() => goals.IsOpen);
            TitleHarness.Press(goals.CloseClick);
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Title);
            Assert.That(goals.IsOpen, Is.False);
        }

        [UnityTest]
        public IEnumerator TTL_HP_09_SettingsButtonOpensSettings()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: true);
            var beginAt = TitleHarness.Part<UiButton>(TitleHarness.Title, "begin").transform.position;
            var journalAt = TitleHarness.Part<KitRow>(TitleHarness.Title, "journal").Button.transform.position;
            TitleHarness.Press(TitleHarness.Part<KitRow>(TitleHarness.Title, "settingsRow").Button);
            var settings = TitleHarness.Part<SettingsView>(TitleHarness.Title, "settingsView");
            yield return new WaitUntil(() => settings.IsOpen);
            Assert.That(TitleHarness.Part<UiButton>(TitleHarness.Title, "begin").transform.position, Is.EqualTo(beginAt));
            Assert.That(TitleHarness.Part<KitRow>(TitleHarness.Title, "journal").Button.transform.position, Is.EqualTo(journalAt));
        }

        [UnityTest]
        public IEnumerator TTL_SP_01_DoubleClickBeginStartsOneRun()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: true);
            TitleHarness.Title.RequestBegin();
            TitleHarness.Title.RequestBegin();
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.AspectChoice);
            Assert.That(GameManager.Instance.Run.AspectOffer.Count, Is.EqualTo(3));
            Assert.That(GameManager.Instance.Run.Depth, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator TTL_LC_01_EscOnTitleDoesNothing()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: true);
            yield return TitleHarness.TapEscape();
            var pause = TitleHarness.FindHidden<PauseMenu>();
            Assert.That(pause.IsOpen, Is.False);
            Assert.That(GameManager.Instance.State, Is.EqualTo(FlowState.Title));
        }

        [UnityTest]
        public IEnumerator TTL_SL_01_EveryScreenHasWayBackToTitle()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: true);

            TitleHarness.Press(TitleHarness.Part<KitRow>(TitleHarness.Title, "journal").Button);
            var journal = TitleHarness.FindHidden<JournalView>();
            yield return new WaitUntil(() => journal.IsOpen);
            TitleHarness.Press(journal.CloseClick);
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Title);

            TitleHarness.Press(TitleHarness.Part<KitRow>(TitleHarness.Title, "goals").Button);
            var goals = TitleHarness.FindHidden<GoalsView>();
            yield return new WaitUntil(() => goals.IsOpen);
            TitleHarness.Press(goals.CloseClick);
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Title);

            TitleHarness.Press(TitleHarness.Part<KitRow>(TitleHarness.Title, "settingsRow").Button);
            var settings = TitleHarness.Part<SettingsView>(TitleHarness.Title, "settingsView");
            yield return new WaitUntil(() => settings.IsOpen);
            settings.Back();
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Title && !settings.IsOpen);

            TitleHarness.Press(TitleHarness.Part<KitLink>(TitleHarness.Title, "watchIntro"));
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Intro);
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Title);
            Assert.That(GameManager.Instance.State, Is.EqualTo(FlowState.Title));
        }
    }
}
