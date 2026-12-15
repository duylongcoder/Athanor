using System.Collections;
using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Athanor.Game.Tests.Title
{
    public sealed class TitleFlowTests
    {
        [UnityTest]
        public IEnumerator TTL_HP_01_BeginOnFreshProfileStartsTutorial()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: false);
            yield return TitleHarness.PressBeginAndWaitFor(() => GameManager.Instance.State == FlowState.Bench && GameManager.Instance.Run != null);
            Assert.That(GameManager.Instance.Run.Depth, Is.EqualTo(1));
            Assert.That(GameManager.Instance.State, Is.Not.EqualTo(FlowState.AspectChoice));
            Assert.That(TutorialManager.Instance.Finished, Is.False);
        }

        [UnityTest]
        public IEnumerator TTL_HP_02_BeginAfterTutorialOffersThreeAspects()
        {
            yield return TitleHarness.LoadTitle(tutorialDone: true);
            yield return TitleHarness.PressBeginAndWaitFor(() => GameManager.Instance.State == FlowState.AspectChoice);
            var offer = GameManager.Instance.Run.AspectOffer;
            Assert.That(offer.Count, Is.EqualTo(3));
            Assert.That(offer.Distinct().Count(), Is.EqualTo(3));
            Assert.That(GameManager.Instance.Run.Depth, Is.EqualTo(1));
        }
    }
}
