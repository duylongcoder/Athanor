using System.Collections;
using System.Linq;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Athanor.Game.Tests.Choice
{
    public sealed class CatalystCardTests
    {
        [UnityTest, Timeout(600000)]
        public IEnumerator CHO_HP_02_ClickCatalystCardAddsPermanentCatalyst()
        {
            yield return ChoiceHarness.LoadTitle(tutorialDone: true);
            yield return ChoiceHarness.BeginAndWaitForAspects();
            ChoiceHarness.PressCard(0);
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Bench);
            yield return ChoiceHarness.ClearDepthAndWaitForCatalystChoice();
            var offer = GameManager.Instance.Run.CatalystOffer;
            Assert.That(GameManager.Instance.Run.Catalysts.Count, Is.EqualTo(0));
            yield return ChoiceHarness.PickCatalystAndWaitForBench(0);
            var run = GameManager.Instance.Run;
            Assert.That(run.Catalysts.Count, Is.EqualTo(1));
            Assert.That(run.Catalysts[0].id, Is.EqualTo(offer[0].id));
            Assert.That(run.Depth, Is.EqualTo(2));
            Assert.That(run.TrialsLeft, Is.EqualTo(4));
        }

        [UnityTest, Timeout(900000)]
        public IEnumerator CHO_WR_02_SkipOfferNotAllowedWithFreeSlot()
        {
            yield return ChoiceHarness.LoadTitle(tutorialDone: true);
            yield return ChoiceHarness.BeginAndWaitForAspects();
            ChoiceHarness.PressCard(0);
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Bench);
            for (int k = 0; k < 2; k++)
            {
                yield return ChoiceHarness.ClearDepthAndWaitForCatalystChoice();
                yield return ChoiceHarness.PickCatalystAndWaitForBench(0);
            }
            yield return ChoiceHarness.ClearDepthAndWaitForCatalystChoice();
            var keep = ChoiceHarness.ChoiceView.Keep;
            Assert.That(keep.gameObject.activeInHierarchy, Is.False);
            ChoiceHarness.Press(keep);
            for (int i = 0; i < 30; i++) yield return null;
            Assert.That(GameManager.Instance.State, Is.EqualTo(FlowState.CatalystChoice));
            Assert.That(GameManager.Instance.Run.Catalysts.Count, Is.EqualTo(2));
        }

        [UnityTest, Timeout(1200000)]
        public IEnumerator CHO_ED_02_SkipOfferAllowedWhenAllSlotsHeld()
        {
            yield return ChoiceHarness.LoadTitle(tutorialDone: true);
            yield return ChoiceHarness.BeginAndWaitForAspects();
            ChoiceHarness.PressCard(0);
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Bench);
            yield return FillSlots();
            yield return ChoiceHarness.ClearDepthAndWaitForCatalystChoice();
            var before = GameManager.Instance.Run.Catalysts.Select(c => c.id).ToList();
            ChoiceHarness.Press(ChoiceHarness.ChoiceView.Keep);
            yield return new WaitUntil(() => GameManager.Instance.State != FlowState.CatalystChoice);
            var after = GameManager.Instance.Run.Catalysts.Select(c => c.id).ToList();
            Assert.That(after, Is.EqualTo(before));
            Assert.That(after.Count, Is.EqualTo(6));
        }

        [UnityTest, Timeout(1200000)]
        public IEnumerator CHO_ED_01_SwapScreenWhenAllSlotsHeld()
        {
            yield return ChoiceHarness.LoadTitle(tutorialDone: true);
            yield return ChoiceHarness.BeginAndWaitForAspects();
            ChoiceHarness.PressCard(0);
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Bench);
            yield return FillSlots();
            yield return ChoiceHarness.ClearDepthAndWaitForCatalystChoice();
            var run = GameManager.Instance.Run;
            var newId = run.CatalystOffer[1].id;
            var droppedId = run.Catalysts[3].id;
            ChoiceHarness.PressCard(1);
            yield return new WaitUntil(() => ChoiceHarness.ChoiceView.Keep.gameObject.activeInHierarchy);
            ChoiceHarness.Press(ChoiceHarness.ChoiceView.HeldSlot(3));
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Bench);
            var ids = GameManager.Instance.Run.Catalysts.Select(c => c.id).ToList();
            Assert.That(ids.Count, Is.EqualTo(6));
            Assert.That(ids, Does.Contain(newId));
            Assert.That(ids, Does.Not.Contain(droppedId));
        }

        static IEnumerator FillSlots()
        {
            for (int k = 0; k < 6; k++)
            {
                yield return ChoiceHarness.ClearDepthAndWaitForCatalystChoice();
                yield return ChoiceHarness.PickCatalystAndWaitForBench(0);
            }
        }
    }
}
