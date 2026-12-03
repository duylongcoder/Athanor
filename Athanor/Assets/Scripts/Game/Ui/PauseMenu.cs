using System;
using Athanor.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Athanor.Game
{
    /// <summary>
    /// The in-run pause, two columns: Resume, How to play (greyed: title only) and Quit to title with a confirm on the left; Sound, Music and
    /// Vibration (only where the device can) on the right. Time.timeScale is 0 while it is open; it is put back on every way out (Resume, Esc, a click outside, Quit, disable,
    /// destroy). Its own animation uses nothing that reads scaled time, and it never touches AudioListener (AudioMute owns that).
    /// </summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        /// <summary>The player confirmed "Quit this run?". The owner discards the run; the menu has already restored time.</summary>
        public event Action QuitConfirmed;
        /// <summary>Raised when the Sound, Music or Vibration button changes its setting, so the owner can save it.</summary>
        public event Action SettingsChanged;
        /// <summary>Raised when the menu opens and when it closes, so the owner can lock and unlock the bench under it.</summary>
        public event Action Opened, Closed;
        /// <summary>Whether a pause may open now (the bench is the player's, no cutscene; the tutorial can be paused and left). Null means yes.</summary>
        public Func<bool> CanOpen;
        /// <summary>The run's code to show under the settings (SeedCode), or null to show none (tutorial, sandbox). Asked each time the menu opens.</summary>
        public Func<string> RunCode;

        public bool IsOpen => menu != null && (menu.gameObject.activeSelf || confirm.gameObject.activeSelf);
        public bool Confirming => confirm != null && confirm.gameObject.activeSelf;

        /// <summary>Where the buttons sit (art px, y down): the dialog's top edge, the left column's and the right column's left edge, the tops below the dialog's top
        /// (Resume shares Sound's), the hint's centre and top.</summary>
        [Serializable]
        public struct Layout { public float dialogTop, buttonX, settingsX, howToDy, quitDy, hintX, hintDy, sfxDy, musicDy, vibDy; }
        [SerializeField] Layout layout;
        [SerializeField] Transform menu, confirm;
        [SerializeField] UiButton resume, sfx, music, vibration, howTo, quit, quitYes, quitNo;
        [SerializeField] Label howToHint;
        [SerializeField] Clickable outside;
        Label codeLine;          // a copy of the hint, made in Bind: the run's code, at the dialog's foot
        Settings settings;
        bool wired;

        /// <summary>Takes the player's settings (Vibration writes to them) and hooks the clicks. GameManager calls it once at start.</summary>
        public void Bind(Settings playerSettings)
        {
            settings = playerSettings;
            if (wired) return;
            wired = true;
            outside.onClick = Close;                        // a click outside resumes
            resume.Bind(); sfx.Bind(); music.Bind(); vibration.Bind(); howTo.Bind(); quit.Bind(); quitYes.Bind(); quitNo.Bind();   // their Awake runs only when the menu first opens
            codeLine = Instantiate(howToHint, howToHint.transform.parent);
            codeLine.name = "Run code";
            resume.ClickCue = null;                          // Close plays ui.back
            vibration.ClickCue = Cue.UiToggle;
            sfx.ClickCue = music.ClickCue = null;            // the step plays ui.click itself, at the new level
            resume.Clicked += Close;
            sfx.Clicked += StepSfx;
            music.Clicked += StepMusic;
            vibration.Clicked += ToggleVibration;
            quit.Clicked += AskQuit;
            quitNo.Clicked += BackToMenu;
            quitYes.Clicked += ConfirmQuit;
        }

        /// <summary>Lays the two columns out and writes the buttons' words; Vibration hides where the device cannot, and nothing moves for it.</summary>
        void PlaceButtons()
        {
            bool vib = Haptics.Supported;
            vibration.gameObject.SetActive(vib);
            if (vib) vibration.Text.SetKey("ui.pause.vibration", ("state", Loc.T(settings.haptics ? "ui.settings.on" : "ui.settings.off")));
            sfx.Text.SetKey("ui.pause.sfx", ("level", settings.sfx.ToString()));
            music.Text.SetKey("ui.pause.music", ("level", settings.music.ToString()));
            float top = layout.dialogTop;
            resume.transform.position = Px.Mid(layout.buttonX, top + layout.sfxDy, UiButton.W, UiButton.H);
            howTo.transform.position = Px.Mid(layout.buttonX, top + layout.howToDy, UiButton.W, UiButton.H);
            howToHint.transform.position = Px.At(layout.hintX, top + layout.hintDy);
            quit.transform.position = Px.Mid(layout.buttonX, top + layout.quitDy, UiButton.W, UiButton.H);
            sfx.transform.position = Px.Mid(layout.settingsX, top + layout.sfxDy, UiButton.W, UiButton.H);
            music.transform.position = Px.Mid(layout.settingsX, top + layout.musicDy, UiButton.W, UiButton.H);
            vibration.transform.position = Px.Mid(layout.settingsX, top + layout.vibDy, UiButton.W, UiButton.H);
            // the code is the dialog's foot: centred between the columns, below Quit by twice the hint's drop under How to play
            string code = RunCode?.Invoke();
            codeLine.gameObject.SetActive(code != null);
            if (code == null) return;
            codeLine.SetKey("ui.run.code", ("code", code));
            codeLine.transform.position = Px.At((layout.buttonX + layout.settingsX + UiButton.W) / 2f, top + layout.quitDy + 2 * (layout.hintDy - layout.howToDy));
        }

        /// <summary>Opens the menu and stops time. False when a pause is not allowed now or one is already open.</summary>
        public bool Open()
        {
            if (IsOpen || (CanOpen != null && !CanOpen())) return false;
            PlaceButtons();
            menu.gameObject.SetActive(true);
            Time.timeScale = 0f;
            Sfx.Play(Cue.UiOpen);       // after the timeScale change: the cue must play while paused
            Opened?.Invoke();
            return true;
        }

        /// <summary>The player closes whatever is up (button, click outside, Esc): puts time back and plays ui.back.</summary>
        public void Close() { if (Shut()) Sfx.Play(Cue.UiBack); }

        /// <summary>Closes without a cue (quit confirmed, the object disabled). True when the menu was open.</summary>
        bool Shut()
        {
            if (menu == null) return false;
            bool was = IsOpen;
            menu.gameObject.SetActive(false); confirm.gameObject.SetActive(false);
            Time.timeScale = 1f;
            if (was) Closed?.Invoke();
            return was;
        }

        /// <summary>Esc: opens; closes the menu; or backs out of the quit question to the menu.</summary>
        public void Toggle()
        {
            if (Confirming) BackToMenu();
            else if (IsOpen) Close();
            else Open();
        }

        void AskQuit() { menu.gameObject.SetActive(false); confirm.gameObject.SetActive(true); }

        void BackToMenu() { confirm.gameObject.SetActive(false); PlaceButtons(); menu.gameObject.SetActive(true); }

        static int Next(int volume) => volume + 1 > Settings.MaxVolume ? 0 : volume + 1;

        /// <summary>Sound: +1, 10 wraps to 0. Applies at once (the click plays at the new level) and is saved by the owner.</summary>
        void StepSfx()
        {
            settings.sfx = Next(settings.sfx);
            Sfx.Volume = settings.sfx;
            Sfx.Play(Cue.UiClick);
            PlaceButtons();
            SettingsChanged?.Invoke();
        }

        /// <summary>Music: +1, 10 wraps to 0. The music player reads Settings.music and fades to it.</summary>
        void StepMusic()
        {
            settings.music = Next(settings.music);
            Sfx.Play(Cue.UiClick);
            PlaceButtons();
            SettingsChanged?.Invoke();
        }

        void ToggleVibration()
        {
            settings.haptics = !settings.haptics;
            Haptics.Enabled = settings.haptics;
            if (settings.haptics) Haptics.Pulse(Haptics.Discovery);
            PlaceButtons();
            SettingsChanged?.Invoke();
        }

        void ConfirmQuit()
        {
            Shut();
            QuitConfirmed?.Invoke();
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Toggle();
        }

        void OnDisable() { if (IsOpen) Shut(); else if (Time.timeScale == 0f) Time.timeScale = 1f; }
        void OnDestroy()
        {
            if (Time.timeScale == 0f && menu != null) Time.timeScale = 1f;
            if (!wired) return;
            resume.Clicked -= Close;
            sfx.Clicked -= StepSfx;
            music.Clicked -= StepMusic;
            vibration.Clicked -= ToggleVibration;
            quit.Clicked -= AskQuit;
            quitNo.Clicked -= BackToMenu;
            quitYes.Clicked -= ConfirmQuit;
        }
    }
}
