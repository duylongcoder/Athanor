using System;
using Athanor.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Athanor.Game
{
    /// <summary>
    /// The title, over the living workshop (GameManager puts the deepest depth reached in the window). One red button, Begin; the journal and the goals tell
    /// their progress; the run of the week is a note pinned to the wall. Runs after PointerInput, so a press and a release are seen in their own frame.
    /// </summary>
    [DefaultExecutionOrder(10)]
    public sealed class TitleView : MonoBehaviour
    {
        public bool BeginPressed { get; private set; }
        /// <summary>How to play, Watch intro or the run of the week was pressed (GameManager reads them while the title waits).</summary>
        public bool HowToPressed { get; private set; }
        public bool IntroPressed { get; private set; }
        public bool WeeklyPressed { get; private set; }
        /// <summary>Forgets a Begin that was answered by the skip question.</summary>
        public void ClearBegin() => BeginPressed = false;
        /// <summary>Presses Begin as a click would (PlayMode tests).</summary>
        public void RequestBegin() => PressBegin();
        public event Action JournalClicked, GoalsClicked, ResetConfirmed, SettingsChanged;
        /// <summary>The settings or the "skip the tutorial?" question is up: the buttons under it do nothing.</summary>
        public bool Asking => skip.activeSelf || settingsView.IsOpen;

        [SerializeField] Label logo, logoShadow, sub, progress;
        [SerializeField] UiButton begin, weekly, skipTutorial, skipPlay;
        [SerializeField] KitRow journal, goals, settingsRow;
        [SerializeField] KitLink howTo, watchIntro, quit;
        [SerializeField] GameObject weeklyNote, skip;
        [SerializeField] SettingsView settingsView;
        [SerializeField] SpriteRenderer logoGlow, tableGlow;
        [SerializeField] SpriteRenderer[] runes = new SpriteRenderer[0];

        /// <summary>
        /// The title's motion. The lettering fades in while it comes down by logoDrop; its glow flickers; the table's glow and the rune rings pulse
        /// (each base + swing) at pulseSpeed; embers (a second, x range, start height, speeds, colour, seconds, order) rise from the table.
        /// </summary>
        [Serializable]
        public struct Timing
        {
            public float fadeIn, subDelay, subFade, logoDrop, logoGlow, logoFlicker, flickerSpeed;
            public float pulseSpeed, tableGlow, tableSwing, runeGlow, runeSwing;
            public float emberRate, emberY, emberLife; public int emberOrder; public Vector2 emberX, emberVx, emberVy; public Color ember;
        }
        [SerializeField] Timing timing;
        Vector3 logoRest, shadowRest;
        float age;
        bool wired;
        FxRefs fx;
        Action<bool> skipAnswer;
        // what the line at the foot says, written again when the language changes
        int level, deepest; Func<string> deepestName; bool played;

        /// <summary>Takes the player's settings (the settings screen edits them) and hooks every click. GameManager calls it once at start.</summary>
        public void Bind(Settings playerSettings, FxRefs effects)
        {
            if (effects == null) throw new ArgumentNullException(nameof(effects));
            fx = effects;
            settingsView.Bind(playerSettings);
            if (wired) return;
            wired = true;
            logoRest = logo.transform.localPosition; shadowRest = logoShadow.transform.localPosition;
            // their Awake runs only when a hidden group first shows
            foreach (var b in new[] { begin, weekly, skipTutorial, skipPlay, journal.Button, goals.Button, settingsRow.Button }) b.Bind();
            foreach (var l in new[] { howTo, watchIntro, quit }) l.Bind();
            journal.Button.ClickCue = goals.Button.ClickCue = null;      // those screens play ui.open
            settingsRow.Button.ClickCue = Cue.UiOpen;
            begin.Clicked += PressBegin;
            weekly.Clicked += () => { if (!Asking) WeeklyPressed = true; };
            journal.Button.Clicked += () => JournalClicked?.Invoke();
            goals.Button.Clicked += () => GoalsClicked?.Invoke();
            settingsRow.Button.Clicked += () => settingsView.Open(true);
            howTo.Clicked += () => { if (!Asking) HowToPressed = true; };
            watchIntro.Clicked += PressIntro;
            quit.Clicked += Application.Quit;
            skipTutorial.Clicked += () => AnswerSkip(false);
            skipPlay.Clicked += () => AnswerSkip(true);
            settingsView.Changed += () => SettingsChanged?.Invoke();
            settingsView.EraseConfirmed += () => ResetConfirmed?.Invoke();
            Loc.Changed += WriteProgress;
        }

        void OnDestroy() => Loc.Changed -= WriteProgress;

        void PressBegin() { if (!Asking) BeginPressed = true; }
        void PressIntro() { if (!Asking) IntroPressed = true; }

        /// <summary>Asks "Skip the tutorial?"; answer(true) = play it, answer(false) = skip.</summary>
        public void AskSkip(Action<bool> answer) { skipAnswer = answer; skip.SetActive(true); }

        void AnswerSkip(bool play) { skip.SetActive(false); var a = skipAnswer; skipAnswer = null; a?.Invoke(play); }

        /// <summary>Pins the run of the week to the wall, or takes it down (a player who has not finished the tutorial is not offered it).</summary>
        public void ShowWeekly(bool offered) => weeklyNote.SetActive(offered);

        /// <summary>Shows the title. The arguments are those of <see cref="Progress"/>.</summary>
        public void Open(int known, int total, int goalsDone, int goalCount, int playerLevel = 1, int deepestDepth = 0, Func<string> depthName = null)
        {
            BeginPressed = HowToPressed = IntroPressed = WeeklyPressed = false; age = 0;
            skip.SetActive(false); settingsView.Hide();
            quit.gameObject.SetActive(settingsView.Standalone);
            Progress(known, total, goalsDone, goalCount, playerLevel, deepestDepth, depthName);
            gameObject.SetActive(true);
            Update();
        }

        /// <summary>How much of the journal and of the goals is done (on their buttons), the player's level and the deepest depth reached (0: none yet) with its name.</summary>
        public void Progress(int known, int total, int goalsDone, int goalCount, int playerLevel = 1, int deepestDepth = 0, Func<string> depthName = null)
        {
            journal.Detail.Text = known + "/" + total;
            goals.Detail.Text = goalsDone + "/" + goalCount;
            level = playerLevel; deepest = deepestDepth; deepestName = depthName;
            played = known > 0 || goalsDone > 0;
            WriteProgress();
        }

        // bound to its key, so a language switch rewrites it; the depth's name is an argument and is asked for again
        void WriteProgress()
        {
            if (deepest > 0) progress.SetKey("ui.title.progress", ("level", level), ("n", deepest), ("name", deepestName?.Invoke()));
            else if (played) progress.SetKey("ui.title.level", ("level", level));
            else { progress.Bind(null); progress.Text = ""; }
        }

        public void Close() => gameObject.SetActive(false);

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame && settingsView.IsOpen) settingsView.Back();
            age += Time.deltaTime;
            float k = Mathf.Clamp01(age / timing.fadeIn), pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * timing.pulseSpeed);
            logo.Alpha = logoShadow.Alpha = k; sub.Alpha = Mathf.Clamp01((age - timing.subDelay) / timing.subFade);
            var drop = new Vector3(0, Mathf.Round((1 - Anim.OutCubic(k)) * timing.logoDrop), 0);
            logo.transform.localPosition = logoRest + drop; logoShadow.transform.localPosition = shadowRest + drop;
            logoGlow.color = logoGlow.color.Alpha(k * timing.logoGlow + timing.logoFlicker * Mathf.Sin(Time.time * timing.flickerSpeed));
            tableGlow.color = tableGlow.color.Alpha(timing.tableGlow + timing.tableSwing * pulse);
            foreach (var r in runes) r.color = r.color.Alpha(timing.runeGlow + timing.runeSwing * pulse);
            if (fx != null && UnityEngine.Random.value < timing.emberRate * Time.deltaTime)
                fx.Sparks.Emit(Px.At(Between(timing.emberX), timing.emberY), new Vector2(Between(timing.emberVx), Between(timing.emberVy)), timing.ember, timing.emberLife, timing.emberOrder);
        }

        static float Between(Vector2 range) => UnityEngine.Random.Range(range.x, range.y);
    }
}
