using System.Collections;
using System.Reflection;
using Athanor.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace Athanor.Game.Tests.Choice
{
    public static class ChoiceHarness
    {
        const string MainScene = "Main";
        const BindingFlags Anywhere = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        public static IEnumerator LoadTitle(bool tutorialDone)
        {
            Save.ResetProfile();
            Save.StoreJournal(new Journal());
            Save.SetIntroSeen(true);
            Save.SetTutorialDone(tutorialDone);
            yield return SceneManager.LoadSceneAsync(MainScene);
            yield return new WaitUntil(() => GameManager.Instance != null && GameManager.Instance.State == FlowState.Title);
        }

        public static IEnumerator BeginAndWaitForAspects()
        {
            Object.FindAnyObjectByType<TitleView>(FindObjectsInactive.Include).RequestBegin();
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.AspectChoice);
            yield return new WaitUntil(() => CardsReady(0) && CardsReady(1) && CardsReady(2));
            yield return new WaitForSeconds(1f);
        }

        public static bool CardsReady(int i)
        {
            var view = Object.FindAnyObjectByType<CatalystChoiceView>(FindObjectsInactive.Include);
            return view != null && view.CardFace(i).gameObject.activeInHierarchy && !string.IsNullOrEmpty(view.CardName(i).Text);
        }

        public static void PressCard(int i)
        {
            var face = Object.FindAnyObjectByType<CatalystChoiceView>(FindObjectsInactive.Include).CardFace(i);
            var click = face.GetComponentInChildren<Clickable>(true) ?? face.GetComponentInParent<Clickable>();
            click.onClick?.Invoke();
        }

        public static IEnumerator ClickAt(Vector2 screenPoint)
        {
            InputSystem.QueueStateEvent(Mouse.current, new MouseState { position = screenPoint }.WithButton(MouseButton.Left));
            yield return null;
            InputSystem.QueueStateEvent(Mouse.current, new MouseState { position = screenPoint });
            yield return null;
        }
        public static void ClearDepthCheat()
        {
            var clear = typeof(GameManager).GetMethod("OnCheat", BindingFlags.Instance | BindingFlags.NonPublic);
            clear.Invoke(GameManager.Instance, new object[] { DevCheat.ClearDepth });
        }

        public static IEnumerator ClearDepthAndWaitForCatalystChoice()
        {
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Bench);
            ClearDepthCheat();
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.CatalystChoice);
            yield return new WaitUntil(() => CardsReady(0) && CardsReady(1) && CardsReady(2));
            yield return new WaitForSeconds(1f);
        }

        public static IEnumerator PickCatalystAndWaitForBench(int index)
        {
            PressCard(index);
            yield return new WaitUntil(() => GameManager.Instance.State == FlowState.Bench);
        }

        public static void Press(Component control) => control.GetComponentInChildren<Clickable>(true).onClick?.Invoke();

        public static CatalystChoiceView ChoiceView => Object.FindAnyObjectByType<CatalystChoiceView>(FindObjectsInactive.Include);
    }
}
