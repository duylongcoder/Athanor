using System.Collections;
using System.Reflection;
using Athanor.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace Athanor.Game.Tests.Title
{
    public static class TitleHarness
    {
        const string MainScene = "Main";
        const BindingFlags Anywhere = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        public static TitleView Title => Object.FindAnyObjectByType<TitleView>(FindObjectsInactive.Include);

        public static IEnumerator LoadTitle(bool tutorialDone, int journalEntries = 0, int runsStarted = 0)
        {
            var journal = new Journal();
            for (int i = 0; i < journalEntries; i++) journal.Learn("test-a" + i, "test-b" + i);
            Save.ResetProfile();
            Save.StoreProfile(new Profile { RunsStarted = runsStarted });
            Save.StoreJournal(journal);
            Save.SetIntroSeen(true);
            Save.SetTutorialDone(tutorialDone);
            yield return SceneManager.LoadSceneAsync(MainScene);
            yield return new WaitUntil(() => GameManager.Instance != null && GameManager.Instance.State == FlowState.Title);
        }

        public static IEnumerator PressBeginAndWaitFor(System.Func<bool> reached)
        {
            Title.RequestBegin();
            yield return new WaitUntil(reached);
        }

        public static T Part<T>(object owner, string field) where T : class =>
            (T)owner.GetType().GetField(field, Anywhere).GetValue(owner);

        public static T Value<T>(object owner, string field) where T : struct =>
            (T)owner.GetType().GetField(field, Anywhere).GetValue(owner);

        public static void Press(Component control) => control.GetComponentInChildren<Clickable>(true).onClick?.Invoke();

        public static T FindHidden<T>() where T : Object => Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);

        public static IEnumerator TapEscape()
        {
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.Escape));
            yield return null;
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            yield return null;
        }

        public static IEnumerator ClickAt(Vector2 screenPoint)
        {
            InputSystem.QueueStateEvent(Mouse.current, new MouseState { position = screenPoint }.WithButton(MouseButton.Left));
            yield return null;
            InputSystem.QueueStateEvent(Mouse.current, new MouseState { position = screenPoint });
            yield return null;
        }
    }
}
