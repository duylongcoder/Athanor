using System.Collections;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Athanor.Game.Tests.Choice
{
    public sealed class AspectCardTests
    {
        [UnityTest, Timeout(300000)]
        public IEnumerator CHO_HP_01_ClickAspectCardAppliesIt()
        {
            yield return ChoiceHarness.LoadTitle(tutorialDone: true);
            yield return ChoiceHarness.BeginAndWaitForAspects();
            var offer = GameManager.Instance.Run.AspectOffer;
            ChoiceHarness.PressCard(1);
            yield return new WaitUntil(() => GameManager.Instance.State != FlowState.AspectChoice);
            var held = GameManager.Instance.Run.Aspects;
            Assert.That(held.Count, Is.EqualTo(1));
            Assert.That(held[0].Data, Is.SameAs(offer[1].Data));
            Assert.That(GameManager.Instance.Run.Depth, Is.EqualTo(1));
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator CHO_SP_01_DoubleClickAspectCardTakesOne()
        {
            yield return ChoiceHarness.LoadTitle(tutorialDone: true);
            yield return ChoiceHarness.BeginAndWaitForAspects();
            ChoiceHarness.PressCard(0);
            ChoiceHarness.PressCard(0);
            yield return new WaitUntil(() => GameManager.Instance.State != FlowState.AspectChoice);
            Assert.That(GameManager.Instance.Run.Aspects.Count, Is.EqualTo(1));
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator CHO_WR_01_ClickOutsideCardsKeepsOfferOpen()
        {
            yield return ChoiceHarness.LoadTitle(tutorialDone: true);
            yield return ChoiceHarness.BeginAndWaitForAspects();
            yield return ChoiceHarness.ClickAt(Vector2.zero);
            for (int i = 0; i < 60; i++) yield return null;
            Assert.That(GameManager.Instance.State, Is.EqualTo(FlowState.AspectChoice));
            Assert.That(GameManager.Instance.Run.Aspects.Count, Is.EqualTo(0));
        }
    }
}
