using System;
using Athanor.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Athanor.Game
{
    /// <summary>
    /// The in-run pause: Resume, Journal, Settings (<see cref="SettingsView"/>, the title's own screen) and Leave run, which asks first; on the right, where the
    /// run stands and what each catalyst held does. Time.timeScale is 0 from Open until every way out (Resume, Esc, a click outside, Leave, disable,
    /// destroy). Its own animation uses nothing that reads scaled time, and it never touches AudioListener (AudioMute owns that).
    /// </summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        /// <summary>The player confirmed "Leave run". The owner discards the run; the menu has already restored time.</summary>
        public event Action QuitConfirmed;
        /// <summary>A setting changed, so the owner can save it.</summary>
        public event Action SettingsChanged;
        /// <summary>The player asked for the journal. The owner opens it, calls <see cref="StepAside"/>, and <see cref="Return"/> when it closes.</summary>
        public event Action JournalClicked;
        /// <summary>Raised when the menu opens and when it closes, so the owner can lock and unlock the bench under it.</summary>
        public event Action Opened, Closed;
        /// <summary>Whether a pause may open now (the bench is the player's, no cutscene; the tutorial can be paused and left). Null means yes.</summary>
        public Func<bool> CanOpen;
        /// <summary>Whether the journal may be read from the pause (not in the tutorial, whose steps wait for it to open). Null means yes.</summary>
        public Func<bool> CanRead;
        /// <summary>The run's code (SeedCode), or null to show none (tutorial, sandbox). Asked each time the menu shows.</summary>
        public Func<string> RunCode;
        /// <summary>The run the menu tells about. Asked each time the menu shows; null: the right side stays empty.</summary>
        public Func<RunState> Run;

        /// <summary>The game is paused: the menu is up, or the settings or the journal opened from it.</summary>
        public bool IsOpen { get; private set; }
        public bool Confirming => IsOpen && question.activeSelf;

        [Serializable] sealed class HeldRow { public GameObject root; public KitSlot slot; public Label name, text; }

        [SerializeField] GameObject menu, actions, question, codeLines;
        [SerializeField] KitPart window;
        [SerializeField] Clickable outside;
        [SerializeField] UiButton resume, journal, settingsButton, leave, stay, leaveYes;
        [SerializeField] Label code, depth, potency, free;
        [SerializeField] HeldRow[] held = new HeldRow[6];
        [SerializeField] SettingsView settingsView;
        int shownFrame = -1;      // the frame the journal gave the screen back: the Esc that closed it must not close the menu too
        bool wired;

        /// <summary>Takes the player's settings and hooks the clicks. GameManager calls it once at start.</summary>
        public void Bind(Settings playerSettings)
        {
            settingsView.Bind(playerSettings);
            if (wired) return;
            wired = true;
            foreach (var b in new[] { resume, journal, settingsButton, leave, stay, leaveYes }) b.Bind();      // their Awake runs only when the menu first opens
            outside.onClick = Close;                          // a click outside resumes
            resume.ClickCue = stay.ClickCue = null;           // Close and BackToMenu play ui.back
            journal.ClickCue = null;                          // the journal plays ui.open
            settingsButton.ClickCue = Cue.UiOpen;
            resume.Clicked += Close;
            journal.Clicked += () => JournalClicked?.Invoke();
            settingsButton.Clicked += () => { menu.SetActive(false); settingsView.Open(false); };
            leave.Clicked += () => Ask(true);
            stay.Clicked += BackToMenu;
            leaveYes.Clicked += () => { Shut(); QuitConfirmed?.Invoke(); };
            settingsView.Changed += () => SettingsChanged?.Invoke();
            settingsView.Closed += Show;
        }

        /// <summary>Opens the menu and stops time. False when a pause is not allowed now or one is already open.</summary>
        public bool Open()
        {
            if (IsOpen || (CanOpen != null && !CanOpen())) return false;
            IsOpen = true;
            Show();
            window.DropIn();
            Time.timeScale = 0f;
            Sfx.Play(Cue.UiOpen);       // after the timeScale change: the cue must play while paused
            Opened?.Invoke();
            return true;
        }

        /// <summary>The player closes the menu (button, click outside, Esc): puts time back and plays ui.back.</summary>
        public void Close() { if (Shut()) Sfx.Play(Cue.UiBack); }

        /// <summary>Closes without a cue (Leave confirmed, the object disabled). True when the menu was open.</summary>
        bool Shut()
        {
            if (!IsOpen) return false;
            IsOpen = false;
            menu.SetActive(false); settingsView.Hide();
            Time.timeScale = 1f;
            Closed?.Invoke();
            return true;
        }

        /// <summary>Hides the menu, still paused, while the journal is read.</summary>
        public void StepAside() => menu.SetActive(false);

        /// <summary>The journal closed: the menu is back.</summary>
        public void Return() { shownFrame = Time.frameCount; Show(); }

        /// <summary>Esc: opens the menu, or goes one step back. While the journal is up, Esc is the journal's.</summary>
        public void Toggle()
        {
            if (!IsOpen) Open();
            else if (settingsView.IsOpen) settingsView.Back();
            else if (Confirming) BackToMenu();
            else if (menu.activeSelf) Close();
        }

        void Ask(bool leaving) { question.SetActive(leaving); actions.SetActive(!leaving); }

        void BackToMenu() { Ask(false); Sfx.Play(Cue.UiBack); }

        /// <summary>Writes the run's state in today's language and shows the menu.</summary>
        void Show()
        {
            Ask(false);
            journal.Disabled = CanRead != null && !CanRead();
            string runCode = RunCode?.Invoke();
            codeLines.SetActive(runCode != null);
            if (runCode != null) code.Text = runCode;
            var run = Run?.Invoke();
            int count = run == null ? 0 : run.Catalysts.Count;
            for (int i = 0; i < held.Length; i++)
            {
                held[i].root.SetActive(i < count);
                if (i >= count) continue;
                var c = run.Catalysts[i];
                held[i].slot.Show(Art.Lib.Sprite("cat_" + c.id), Art.Palette.kit.Rarity(c.rarity));
                held[i].name.Text = c.name;
                held[i].text.Text = Loc.C("catalyst." + c.id + ".text", c.text);
            }
            if (run != null)
            {
                depth.SetKey("ui.pause.depth", ("n", run.Depth), ("name", Loc.DepthName(run.Db, run.Depth)));
                potency.Text = Loc.Number(run.Potency) + (run.Target > 0 ? " / " + Loc.Number(run.Target) : "");
                int slots = run.Db.Rules.catalystSlots - count;
                free.Text = slots > 0 ? Loc.P("ui.pause.slots_free", slots) : "";
            }
            menu.SetActive(true);
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame && Time.frameCount != shownFrame) Toggle();
        }

        void OnDisable() { if (!Shut() && Time.timeScale == 0f) Time.timeScale = 1f; }
        void OnDestroy() { if (IsOpen) Time.timeScale = 1f; }
    }
}
