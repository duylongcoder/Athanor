using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Athanor.Gameplay;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace Athanor.Game
{
    /// <summary>Owns the run and moves the game between its screens.</summary>
    public sealed class GameManager : Singleton<GameManager>
    {
        /// <summary>The art library (sprites and effect sheets); GameManager publishes it as <see cref="Art.Lib"/>.</summary>
        public ArtLibrary library;
        /// <summary>The colours files share (Assets/Data/Palette.asset); GameManager publishes it as <see cref="Art.Palette"/>.</summary>
        [SerializeField] Palette palette;
        public GameObject workshop, cutsceneRoom;
        public Camera mainCamera;
        /// <summary>The HD-2D bench rig (null in a scene without it: the flat game).</summary>
        public DepthStage depthStage;

        public ContentDb Db => ContentManager.Instance.Db;
        public Journal Journal => ProgressManager.Instance.Journal;
        static ProgressManager Progress => ProgressManager.Instance;
        /// <summary>What the player keeps between runs besides the journal: stats, goals done, items won.</summary>
        public Profile Profile => ProgressManager.Instance.Profile;
        public RunState Run => RunManager.Instance.Run;
        static RunManager Runs => RunManager.Instance;
        /// <summary>The bench (Prefabs/Views/Bench.prefab in Main.unity): tiles, hand, rack and the Hud.</summary>
        public BenchView Bench => bench;
        /// <summary>The screen now up (read-only; <see cref="Flow"/> moves it).</summary>
        public FlowState State => flow.State;
        /// <summary>The screen state machine GameManager drives.</summary>
        public ScreenFlow Flow => flow;
        /// <summary>True while the pause menu is open (the sound ducks).</summary>
        public bool Paused => pause != null && pause.IsOpen;
        /// <summary>The depth the sound follows: on a descent the new depth, which the run only reaches at the catalyst choice.</summary>
        public int SoundDepth => descentTo > 0 ? descentTo : Run != null ? Run.Depth : 1;
        /// <summary>Whether the Journal or Goals screen now up was opened in a run (they keep the depth music) and not from the Title or the run summary.</summary>
        public bool SoundInRun => State == FlowState.Journal ? flow.JournalFrom != FlowState.Title : State != FlowState.Goals && Run != null;
        /// <summary>The intro panel on screen (1..7; 0 before the first and outside the intro): the intro music follows it.</summary>
        public int IntroScene => story != null ? story.IntroScene : 0;
        /// <summary>The window picture now showing (1..5; 0 the night sky): the ambience spots follow it.</summary>
        public int WindowPicture => window != null ? window.Picture : 0;
        int descentTo;
        readonly ScreenFlow flow = new ScreenFlow();
        /// <summary>The run summary (a prefab in Main.unity).</summary>
        [SerializeField] RunOverView runOver;
        public RunOverView RunOver => runOver;
        /// <summary>Debug: the scripted player plays and cutscenes skip themselves. F9 toggles it in the editor and in development builds.</summary>
        public bool Auto;

        /// <summary>The development-build log line of the F9 toggle, followed by "on" or "off" (tools/web/descents.mjs reads it).</summary>
        public const string AutoHook = "[auto] ";

        /// <summary>Turns the scripted player on or off (F9) and logs its new state in development builds.</summary>
        public void ToggleAuto()
        {
            Auto = !Auto;
            Dev.Hook(AutoHook + (Auto ? "on" : "off"));
        }

        // ---- development keys (tools/web/mainhd2d.mjs): F6 mood, F7 shake, F8 effects, F10 tile faces, F11 clears the depth (cheat); editor and development builds only

        /// <summary>The depth mood after <paramref name="mood"/> in the F6 cycle 1..5.</summary>
        public static int NextMood(int mood) => mood % 5 + 1;
        public static string MoodLine(int mood) => "[dev] mood " + mood;
        public static string EffectsLine(bool on) => "[dev] effects " + (on ? "on" : "off");
        int devMood;
        DevPanel devPanel;

        /// <summary>A dev-mode cheat (the panel under the Catalysts, or F11): the run applies it, the bench shows the result.</summary>
        void OnCheat(DevCheat cheat)
        {
            if (Run == null || Bench == null || !Run.Cheat(cheat)) return;
            Bench.Refresh();
            Bench.Hud.SetPotency(Run.Potency);
            Dev.Hook("[dev] cheat " + cheat + " " + Run.Potency + "/" + Run.Target + " trials " + Run.TrialsLeft + " redraws " + Run.RedrawsLeft);
        }

        /// <summary>The cheat panel shows while dev mode is on and the bench is the player's.</summary>
        bool DevPanelShown() => Dev.Available && Settings.devMode && State == FlowState.Bench && Run != null && Run.Phase == RunPhase.Playing && Bench.InputEnabled && !pause.IsOpen;

        void DevKeys(Keyboard kb)
        {
            if (!(Application.isEditor || Debug.isDebugBuild) || depthStage == null) return;
            if (kb.f6Key.wasPressedThisFrame) { devMood = NextMood(devMood); Mood(devMood); Dev.Hook(MoodLine(devMood)); }
            if (kb.f7Key.wasPressedThisFrame) depthStage.sway.Shake(3, 4f);
            if (kb.f8Key.wasPressedThisFrame && depthStage.effects != null)
            {
                Settings.effects = !Settings.effects;            // Update applies it, as the Settings row does
                Dev.Hook(EffectsLine(Settings.effects));
            }
            if (kb.f11Key.wasPressedThisFrame) OnCheat(DevCheat.ClearDepth);
            if (kb.f10Key.wasPressedThisFrame && Bench != null)
                for (int i = 0; i < Athanor.Gameplay.Bench.TileCount; i++)
                {
                    var t = Bench.Tile(i);
                    var pts = DepthMath.DrawnFace(t.FaceCentre, t.FaceSize, Px.H / 2f - t.centre.y, depthStage.rig.CamOffset, depthStage.rig.ImageShift, 3f, depthStage.rig.distance, depthStage.rig.table.Shape);
                    Dev.Hook("[dev] tile " + i + " " + string.Join(" ", System.Array.ConvertAll(pts, p => p.x.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "," + p.y.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture))));
                }
        }

        /// <summary>Waits and shake of the descent and the end of a run, in seconds.</summary>
        [System.Serializable]
        public struct RunTiming
        {
            /// <summary>Wait before the descent cutscene (the potency counter finishes) and before the ending.</summary>
            public float descendWait, endingWait;
            /// <summary>A lost run: shake strength, shake length, wait.</summary>
            public float lossShake, lossShakeSeconds, lossWait;
            /// <summary>The title fades in and out; a run fades in and out (black to the first depth, the summary to black).</summary>
            public float titleFadeIn, titleFadeOut, runFadeIn, runFadeOut;
            /// <summary>Autoplay: how long it waits on a catalyst choice, and the pause between its moves.</summary>
            public float autoChoiceWait, autoPace;
        }
        [SerializeField] RunTiming runTiming;

        /// <summary>The discovery sequence (the Reaction Cutscene object of Main.unity).</summary>
        [SerializeField] ReactionCutscene reaction;
        /// <summary>The intro, descent and ending (the Story Cutscene object of Main.unity).</summary>
        [SerializeField] SimpleCutscene story;
        /// <summary>The camera shake and the flash and fade of the whole screen (the Screen Fx object of Main.unity).</summary>
        [SerializeField] ScreenFx screenFx;
        [SerializeField] Sparks sparks;
        FxRefs fx;
        /// <summary>The Ignite choreography (on the GameManager object of Main.unity).</summary>
        [SerializeField] IgniteSequence ignite;
        /// <summary>The workshop window's effects (the Window object of Main.unity).</summary>
        [SerializeField] WindowView window;
        /// <summary>The tutorial overlay (the Tutorial object of Main.unity).</summary>
        [SerializeField] TutorialManager tutorial;
        /// <summary>The title screen (a prefab in Main.unity).</summary>
        [SerializeField] TitleView title;
        /// <summary>The journal (a prefab in Main.unity; its cells come from the JournalCell part).</summary>
        [SerializeField] JournalView journalView;
        /// <summary>The Goals page (a prefab in Main.unity; its rows come from the GoalRow part).</summary>
        [SerializeField] GoalsView goalsView;
        /// <summary>The three-card chooser for catalysts and aspects (a prefab in Main.unity).</summary>
        [SerializeField] CatalystChoiceView choice;
        /// <summary>The event dialog at the start of a depth (a prefab in Main.unity).</summary>
        [SerializeField] EventView eventView;
        /// <summary>The goal-complete toasts (a prefab in Main.unity).</summary>
        [SerializeField] GoalToast toast;
        readonly List<GoalReward> goalsThisRun = new List<GoalReward>();
        Settings Settings => SaveManager.Instance.Settings;
        /// <summary>The journal screen, for the tutorial to point at parts of a page.</summary>
        public JournalView JournalView => journalView;
        /// <summary>The in-run pause menu (a prefab in Main.unity).</summary>
        [SerializeField] PauseMenu pause;
        [SerializeField] BenchView bench;
        Coroutine tutRoutine;
        int escGuardFrame = -1;
        bool runEnded, autoReady, abandoned;
        float autoClock;
        TutorialManager tut;
        /// <summary>A replay of the tutorial: a throwaway journal and profile, nothing written to storage.</summary>
        bool sandbox => flow.Sandbox;
        enum TitleChoice { Begin, HowToPlay, Intro, Continue, Weekly, Checkpoint }
        int weeklyWeek;          // the week whose run the title offered and the player took
        /// <summary>How many moves of the current run are saved (-1: none yet). The run is put down after every move (Save.StoreRun).</summary>
        int savedMoves = -1;
        TitleChoice titleChoice;
        readonly List<GoalReward> heldGoals = new List<GoalReward>();

        void StoreJournal() => Progress.StoreJournal();
        void StoreProfile() => Progress.StoreProfile();
        /// <summary>Goal toasts wait while the tutorial plays (and are dropped in a replay).</summary>
        void ToastGoals(List<GoalReward> done)
        {
            if (tut != null) { if (!sandbox) heldGoals.AddRange(done); return; }
            if (done.Count > 0) Sfx.Play(Cue.GoalToast);
            toast.Add(done, Db);
        }

        protected override void OnAwake()
        {
            if (library == null) throw new System.InvalidOperationException("GameManager: library is not set in the scene");
            if (palette == null) throw new System.InvalidOperationException("GameManager: palette is not set in the scene");
            if (runOver == null) throw new System.InvalidOperationException("GameManager: runOver is not set in the scene");
            if (toast == null) throw new System.InvalidOperationException("GameManager: toast is not set in the scene");
            if (eventView == null) throw new System.InvalidOperationException("GameManager: eventView is not set in the scene");
            if (choice == null) throw new System.InvalidOperationException("GameManager: choice is not set in the scene");
            if (pause == null) throw new System.InvalidOperationException("GameManager: pause is not set in the scene");
            if (screenFx == null) throw new System.InvalidOperationException("GameManager: screenFx is not set in the scene");
            if (sparks == null) throw new System.InvalidOperationException("GameManager: sparks is not set in the scene");
            if (ignite == null) throw new System.InvalidOperationException("GameManager: ignite is not set in the scene");
            if (reaction == null) throw new System.InvalidOperationException("GameManager: reaction is not set in the scene");
            if (story == null) throw new System.InvalidOperationException("GameManager: story is not set in the scene");
            if (window == null) throw new System.InvalidOperationException("GameManager: window is not set in the scene");
            if (tutorial == null) throw new System.InvalidOperationException("GameManager: tutorial is not set in the scene");
            if (title == null) throw new System.InvalidOperationException("GameManager: title is not set in the scene");
            if (goalsView == null) throw new System.InvalidOperationException("GameManager: goalsView is not set in the scene");
            if (journalView == null) throw new System.InvalidOperationException("GameManager: journalView is not set in the scene");
            Art.Lib = library;
            Art.Palette = palette;
            RenderSettings.skybox = null;                  // a 2D game: no skybox material to keep in the build
            gameObject.AddComponent<AudioMuteHook>();
            // Main.unity has no AudioListener: without one Unity plays no sound at all (Editor log: "There are no audio listeners")
            if (mainCamera != null && FindFirstObjectByType<AudioListener>() == null) mainCamera.gameObject.AddComponent<AudioListener>();
            Sfx.Volume = Settings.sfx;
            var sound = GetComponent<SoundDirector>();
            if (sound != null) sound.SetVolumes(() => Settings.music, () => Settings.sfx);       // the bed follows the SFX setting (decision D6)
#if UNITY_WEBGL && !UNITY_EDITOR
            Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0;      // the browser paces frames
#else
            Application.targetFrameRate = 60;
#endif
            DOTween.Init(false, true, LogBehaviour.ErrorsOnly);
            DOTween.SetTweensCapacity(200, 50);   // a long chain runs many FloatTexts, Consumes and rack flights at once

            fx = new FxRefs(screenFx, sparks);
            screenFx.Bind(mainCamera, depthStage != null ? depthStage.sway : null);
            PointerInput.Use(depthStage != null ? depthStage.rig : null);
            if (bench == null) throw new System.InvalidOperationException("GameManager.bench is not set: put Prefabs/Views/Bench.prefab in Main.unity and assign it");
            bench.Bind(Db, fx);
            if (depthStage != null) depthStage.PlaceTiles(Bench, Bench.TileCount);
            Bench.IgniteRequested += Ignite;
            Bench.RedrawRequested += OnRedraw;
            Bench.JournalRequested += OpenJournal;

            reaction.Bind(new[] { workshop, Bench.gameObject }, fx);
            ignite.Bind(Bench, reaction, fx, flow);
            story.Bind(fx);
            story.BindRig(depthStage != null ? depthStage.rig : null);
            window.Bind();
            if (depthStage != null) { depthStage.window = window; if (depthStage.effects != null) depthStage.effects.window = window; window.Soft = depthStage.effects == null || depthStage.effects.effectsOn; }
            title.Bind(Settings, fx);
            title.SettingsClosed += SaveSettings;
            title.JournalClicked += OpenJournal;
            title.GoalsClicked += OpenGoals;
            title.ResetConfirmed += ResetProgress;
            tut = null;
            tutorial.Bind(this);
            journalView.Bind(Db);
            journalView.Closed += CloseJournal;
            choice.Bind(fx);
            runOver.Bind();
            runOver.GoalsClicked += OpenGoals;
            eventView.Bind(fx);
            goalsView.Bind(Db);
            goalsView.Closed += CloseGoals;
            toast.Bind(fx);
            pause.Bind(Settings);
            pause.CanOpen = CanPause;
            pause.RunCode = RunCode;
            pause.Opened += OnPauseOpened;
            pause.Closed += OnPauseClosed;
            pause.QuitConfirmed += AbandonRun;
            pause.SettingsChanged += SaveSettings;
            Bench.Hud.PauseClicked += OpenPause;
            if (Dev.Available)
            {
                devPanel = DevPanel.Create(Bench.Hud.transform);
                devPanel.CanShow = DevPanelShown;
                devPanel.Picked += OnCheat;
            }
            Bench.gameObject.SetActive(false);
            fx.Screen.SetBlack(1);
        }

        void SaveSettings() => SaveManager.Instance.StoreSettings();

        void OnRedraw() { if (State == FlowState.Bench && Run.Redraw()) { Sfx.Play(Cue.BenchRedraw); Bench.Refresh(true); } }

        void OnPauseOpened() => Bench.InputEnabled = false;
        void OnPauseClosed() { if (State == FlowState.Bench) Bench.InputEnabled = true; }
        void OpenPause() => pause.Open();

        /// <summary>Opens the Journal as the bench's Journal button would (the tutorial's auto-drive).</summary>
        public void RequestJournal() => OpenJournal();

        protected override void OnDestroy()
        {
            base.OnDestroy();
            StopAllCoroutines(); Motion.StopOn(this);
            PointerInput.Use(null);
            if (runOver != null) runOver.GoalsClicked -= OpenGoals;
            if (goalsView != null) goalsView.Closed -= CloseGoals;
            if (journalView != null) journalView.Closed -= CloseJournal;
            if (title != null) { title.SettingsClosed -= SaveSettings; title.JournalClicked -= OpenJournal; title.GoalsClicked -= OpenGoals; title.ResetConfirmed -= ResetProgress; }
            if (pause != null) { pause.Opened -= OnPauseOpened; pause.Closed -= OnPauseClosed; pause.QuitConfirmed -= AbandonRun; pause.SettingsChanged -= SaveSettings; }
            if (Bench != null && Bench.Hud != null) Bench.Hud.PauseClicked -= OpenPause;
            if (devPanel != null) devPanel.Picked -= OnCheat;
            if (Bench != null) { Bench.IgniteRequested -= Ignite; Bench.RedrawRequested -= OnRedraw; Bench.JournalRequested -= OpenJournal; }
            Time.timeScale = 1f;
        }

        void Start() => StartCoroutine(Main());

        IEnumerator Main()
        {
            while (true)
            {
                yield return ShowTitle();
                if (titleChoice == TitleChoice.Intro)
                {
                    flow.Enter(FlowState.Intro);
                    flow.InCutscene = true; yield return story.Intro(); flow.InCutscene = false;
                    story.Close(); fx.Sparks.Clear();
                    continue;
                }
                if (titleChoice == TitleChoice.HowToPlay) { yield return PlayTutorialReplay(); continue; }
                if (!SaveManager.Instance.IntroSeen)
                {
                    flow.Enter(FlowState.Intro);
                    flow.InCutscene = true; yield return story.Intro(); flow.InCutscene = false;
                    SaveManager.Instance.SetIntroSeen(true);
                }
                // the first run is the tutorial when the save has never finished it and the journal is empty
                bool resume = titleChoice == TitleChoice.Continue, weekly = titleChoice == TitleChoice.Weekly, landing = titleChoice == TitleChoice.Checkpoint;
                bool first = !resume && !landing && !Auto && TutorialGate.Plan(SaveManager.Instance.TutorialDone, Journal.KnownPairs.Count) == TutorialPlan.Run;
                do { yield return PlayRun(first, resume, weekly, landing); first = false; resume = false; weekly = false; landing = false; } while (!abandoned && RunOver.Again);
            }
        }

        /// <summary>How to play, and "Play it" of the skip question: the tutorial on a throwaway journal and profile, then the title.</summary>
        IEnumerator PlayTutorialReplay()
        {
            flow.BeginSandbox(); Progress.BeginSandbox();
            yield return PlayRun(true);
            Progress.EndSandbox(); flow.EndSandbox();
            heldGoals.Clear();
        }

        // ---- screens -----------------------------------------------------------------------------

        IEnumerator ShowTitle()
        {
            flow.Enter(FlowState.Title);
            Bench.gameObject.SetActive(false);
            Mood(1, false);
            title.Open(JournalPages.RecipesFound(Db, Journal), JournalPages.RecipeTotal(Db), Profile.Completed.Count, Db.Goals.Count, Profile.Level);
            // a journal kept from before there were goals pays out the journal goals at once
            CheckGoals(false);
            yield return fx.Screen.FadeIn(runTiming.titleFadeIn);
            titleChoice = TitleChoice.Begin;
            while (true)
            {
                if (Auto && State == FlowState.Title) break;
                if (State == FlowState.Title && title.IntroPressed) { titleChoice = TitleChoice.Intro; break; }
                if (State == FlowState.Title && title.HowToPressed) { titleChoice = TitleChoice.HowToPlay; break; }
                if (State == FlowState.Title && title.BeginPressed)
                {
                    // a run put down earlier: continue it, or put it away and begin a new one
                    if (!Auto && Save.HasRun)
                    {
                        var probe = RunSave.Restore(Db, Save.LoadRun(), new Journal(), out var why);
                        if (probe == null) { Debug.LogWarning("[save] the saved run cannot be continued, forgetting it: " + why); Save.ClearRun(); }
                        else
                        {
                            Dev.Hook("[title] ask resume d" + probe.Depth);
                            int answer = 0; title.AskResume(probe.Depth, go => answer = go ? 1 : 2);
                            while (answer == 0) yield return null;
                            title.ClearBegin();
                            if (answer == 1) { titleChoice = TitleChoice.Continue; break; }
                            Save.ClearRun();
                            break;
                        }
                    }
                    // a journal with entries and a tutorial never finished: ask once
                    if (!Auto && TutorialGate.Plan(SaveManager.Instance.TutorialDone, Journal.KnownPairs.Count) == TutorialPlan.AskSkip)
                    {
                        int answer = 0; title.AskSkip(play => answer = play ? 1 : 2);
                        while (answer == 0) yield return null;
                        title.ClearBegin();
                        // Skip starts the run now (owner Q3); Play it is the sandbox replay (Q4)
                        titleChoice = TutorialRules.AnswerSkipQuestion(answer == 1) ? TitleChoice.HowToPlay : TitleChoice.Begin;
                        break;
                    }
                    // the run of the week (the rotating event), offered once a week to a player past the tutorial
                    int week = WeeklyRun.WeekOf(GameClock.UtcNow());
                    if (!Auto && TutorialGate.Plan(SaveManager.Instance.TutorialDone, Journal.KnownPairs.Count) == TutorialPlan.None && WeeklyRun.ShouldAsk(week, Save.WeekAsked))
                    {
                        Save.WeekAsked = week;
                        Dev.Hook("[title] ask weekly " + week);
                        int answer = 0; title.AskWeekly(WeeklyRun.CodeOf(Db, week), play => answer = play ? 1 : 2);
                        while (answer == 0) yield return null;
                        title.ClearBegin();
                        if (answer == 1) { titleChoice = TitleChoice.Weekly; weeklyWeek = week; break; }
                    }
                    // a checkpoint kept from an earlier run (Release 2): start there, or from the top
                    var landing = !Auto && TutorialGate.Plan(SaveManager.Instance.TutorialDone, Journal.KnownPairs.Count) == TutorialPlan.None ? Save.LoadCheckpoint() : null;
                    if (landing != null)
                    {
                        var probe = RunSave.Restore(Db, landing.run, new Journal(), out var why);
                        if (probe == null) { Debug.LogWarning("[save] the checkpoint cannot be replayed, forgetting it: " + why); Save.ClearCheckpoint(); }
                        else
                        {
                            Dev.Hook("[title] ask checkpoint d" + probe.Depth);
                            int answer = 0; title.AskCheckpoint(probe.Depth, go => answer = go ? 1 : 2);
                            while (answer == 0) yield return null;
                            title.ClearBegin();
                            if (answer == 1) titleChoice = TitleChoice.Checkpoint;
                        }
                    }
                    break;
                }
                yield return null;
            }
            yield return fx.Screen.FadeOut(runTiming.titleFadeOut);
            title.Close();
            fx.Sparks.Clear();
        }

        /// <summary>One run from the first trial to its summary, or (resume) the put-down run from where it was left, or (weekly) the run of the week. Starts and ends on a black screen.</summary>
        IEnumerator PlayRun(bool tutorialRun = false, bool resume = false, bool weekly = false, bool landing = false)
        {
            savedMoves = -1;
            descentTo = 0;
            if (resume && Runs.Resume(Save.LoadRun(), out var why) == null)
            {
                Debug.LogWarning("[save] the saved run cannot be continued, starting a new one: " + why);
                Save.ClearRun();
                resume = false;
            }
            if (landing && Runs.Resume(Save.LoadCheckpoint()?.run, out var whyNot) == null)
            {
                Debug.LogWarning("[save] the checkpoint cannot be replayed, starting a new run: " + whyNot);
                Save.ClearCheckpoint();
                landing = false;
            }
            if (resume || landing)
            {
                Progress.RefreshUnlocks();
                tut = null;
                Dev.Hook((landing ? "[checkpoint] start d" : "[resume] d") + Run.Depth + " moves " + Run.Log.Count);
                savedMoves = Run.Log.Count;
                if (landing) Profile.RunStarted();      // a new attempt from the landing; the put-down run it replaces was already asked about
            }
            else
            {
                // what the profile has unlocked is fixed when the run starts: an item won during it joins the next one
                var unlocks = Progress.RefreshUnlocks();
                int seed = tutorialRun ? tutorial.Sequence.seed : Runs.NextSeed();
                // a "?seed=" code in the address: the run it names, with the unlocks it carries (the same run for every player)
                if (weekly) { seed = WeeklyRun.SeedOf(weeklyWeek); unlocks = WeeklyRun.UnlocksOf(Db); Dev.Hook("[seed] week " + weeklyWeek); }
                else if (!tutorialRun && Runs.TakePageCode(out int codeSeed, out var codeUnlocks)) { seed = codeSeed; unlocks = codeUnlocks; Dev.Hook("[seed] page code " + seed); }
                var options = tutorialRun ? tutorial.Sequence.Options(unlocks) : RunOptions.Full(unlocks);
                options.LastLore = Profile.LastLore;
                Runs.Begin(options, seed);
                if (tutorialRun) { Run.Deal(tutorial.Sequence.Trial(0).Hand); tut = tutorial; } else tut = null;
                Profile.RunStarted();
            }
            runEnded = false; abandoned = false;
            goalsThisRun.Clear();
            Profile.DepthBegan(Run.Depth);
            CheckGoals();
            Mood(Run.Depth);
            Bench.gameObject.SetActive(true);
            Bench.Bind(Run, Journal);
            Bench.Refresh(true);
            Bench.InputEnabled = false;
            flow.Enter(FlowState.Descent);
            yield return fx.Screen.FadeIn(runTiming.runFadeIn);
            if (!resume && DepthLook.ShowsRunIntro(Run.Depth, tut != null, sandbox))
            {
                Dev.Hook("[intro] " + Run.Depth);
                flow.InCutscene = true; yield return story.DepthIntro(DepthLook.IntroKey(Run.Depth)); flow.InCutscene = false;
            }
            // a run put down between a cleared depth and its catalyst choice picks up at the descent
            if (Run.Phase == RunPhase.DepthCleared) yield return Descend();
            else yield return StartOfDepth();
            if (tut != null) tutRoutine = StartCoroutine(RunTutorial());
            while (!runEnded) yield return null;
            yield return fx.Screen.FadeOut(runTiming.runFadeOut);
            story.Close();
            fx.Sparks.Clear();
            Bench.InputEnabled = false;
        }

        /// <summary>The tutorial's lessons; a replay ends at 5.5 and goes back to the title, the first run goes on as a normal run.</summary>
        IEnumerator RunTutorial()
        {
            yield return tut.Drive();
            var pending = heldGoals.ToArray(); heldGoals.Clear();
            bool replay = sandbox;
            tut = null;
            if (pending.Length > 0) toast.Add(new List<GoalReward>(pending), Db);
            if (replay) runEnded = true;
        }

        /// <summary>
        /// The start of a depth, after the descent (or the title, for depth 1): the aspect offer where there is one,
        /// then the event if one was drawn, then the bench is handed to the player.
        /// </summary>
        IEnumerator StartOfDepth()
        {
            Bench.InputEnabled = false;
            while (Run.Phase == RunPhase.AspectOffer || Run.Phase == RunPhase.EventOffer || Run.Phase == RunPhase.GiftOffer)
            {
                if (Auto) { Runs.AutoPlayer.Decide(Run); Bench.Refresh(); continue; }       // the scripted player needs no screen
                // shortcut: an event's catalyst gift with every slot held is passed (as in 0.6.0), until the swap screen is built
                if (Run.Phase == RunPhase.GiftOffer) Run.ChooseCatalyst(null);
                else if (Run.Phase == RunPhase.AspectOffer)
                {
                    flow.Enter(FlowState.AspectChoice);
                    string picked = null;
                    Dev.Hook("[start] aspects");       // development builds only: tools/web/webtest.mjs waits for [start] aspects / ready
                    yield return choice.Choose(Run.AspectOffer, id => picked = id);
                    Run.ChooseAspect(picked);
                }
                else
                {
                    flow.Enter(FlowState.Event);
                    Profile.EventShown(Run.CurrentEvent);
                    StoreProfile();
                    yield return eventView.Show(Run, () => { StoreJournal(); Bench.Refresh(); });
                }
                Bench.Refresh();
            }
            Bench.Refresh(true);
            flow.Enter(FlowState.Bench);
            Bench.InputEnabled = true;
            Dev.Hook("[start] ready");
        }

        /// <summary>
        /// Completes the goals whose targets have been reached, draws their rewards and saves the profile.
        /// announce: false keeps them off the run summary (goals paid outside a run).
        /// </summary>
        void CheckGoals(bool inRun = true)
        {
            var done = Progress.EvaluateGoals();
            if (done.Count == 0) return;
            if (inRun) goalsThisRun.AddRange(done);
            ToastGoals(done);
            if (State == FlowState.Title) title.Progress(JournalPages.RecipesFound(Db, Journal), JournalPages.RecipeTotal(Db), Profile.Completed.Count, Db.Goals.Count, Profile.Level);
        }

        void OpenJournal()
        {
            if (!flow.OpenJournal(title.Asking)) return;
            if (flow.JournalFrom == FlowState.Bench) Bench.InputEnabled = false;
            // on the title what counts is what the profile has now; in a run, what the run was started with
            journalView.Open(Journal, flow.JournalFrom == FlowState.Title ? Unlocks.For(Db, Profile).IsOpen : (System.Func<string, bool>)Progress.RunUnlocks.IsOpen, Profile.Planted);
        }

        void OpenGoals()
        {
            if (!flow.OpenGoals(title.Asking)) return;
            goalsView.Open(Profile, Journal);
        }

        void CloseGoals()
        {
            escGuardFrame = Time.frameCount;
            flow.CloseGoals();
        }

        /// <summary>Erases goals, unlocks and stats (the title's Reset progress, once confirmed). The journal is kept.</summary>
        void ResetProgress()
        {
            if (!flow.CanResetProgress) return;
            Progress.ResetProgress();
            toast.Clear();
            CheckGoals(false);           // the journal still counts toward the journal goals
            title.Progress(JournalPages.RecipesFound(Db, Journal), JournalPages.RecipeTotal(Db), Profile.Completed.Count, Db.Goals.Count, Profile.Level);
        }

        /// <summary>A pause may open only while the bench is the player's: not in a cutscene, an offer, the descent or the same frame Esc closed a screen.</summary>
        /// <summary>
        /// The code that names this run for anyone (SeedCode); null in the tutorial and the sandbox, and for the run the tutorial
        /// hands over (its first hand was dealt by script, which a code cannot carry). Asked when the pause opens and at the run's end.
        /// </summary>
        string RunCode() => Run != null && tut == null && !sandbox && !Run.Log.Any(a => a.kind == RunActionKind.Deal) ? SeedCode.Of(Db, Run) : null;

        bool CanPause() => flow.CanPause(Bench != null && Bench.InputEnabled, Run != null && Run.Phase == RunPhase.Playing)
            && Time.frameCount != escGuardFrame;

        /// <summary>Leave to title, confirmed: the run stays put down (it is saved after every move; Continue on the title picks it up) and Main goes back to the title.</summary>
        void AbandonRun()
        {
            if (!flow.CanAbandon(runEnded)) return;
            Time.timeScale = 1f;
            abandoned = true;
            Bench.InputEnabled = false;
            Progress.ReloadAfterQuit();
            goalsThisRun.Clear(); heldGoals.Clear(); toast.Clear();
            if (tut != null) { if (tutRoutine != null) StopCoroutine(tutRoutine); tutRoutine = null; tutorial.Abort(); tut = null; }
            Dev.Hook("[pause] quit");
            runEnded = true;
        }

        void CloseJournal()
        {
            escGuardFrame = Time.frameCount;
            if (!flow.CloseJournal()) return;
            if (State == FlowState.Bench) Bench.InputEnabled = true;
        }

        /// <summary>Lighting for a depth, read from the scene's presets (<see cref="DepthStage.Look"/>): the deeper, the stranger the colour and the weaker the moon.</summary>
        void Mood(int depth, bool inRun = true)
        {
            if (window == null) return;
            if (depthStage != null) depthStage.ShowMood(depth, DepthLook.ThemedWindow(inRun, tut != null, sandbox));
            // the picture through the window is drawn per run and depth (the light follows the depth), inside a normal run only; the title and the tutorials keep the night sky
            if (DepthLook.ThemedWindow(inRun, tut != null, sandbox)) window.Show(DepthLook.WindowView(Runs.LastSeed, depth)); else window.ShowNight();
        }

        // ---- Ignite ------------------------------------------------------------------------------

        /// <summary>Spends a trial and plays out what happened. Ignored unless the bench is waiting for the player.</summary>
        public void Ignite()
        {
            if (!flow.StartIgnite(Run != null && Run.CanIgnite)) return;
            Sfx.Play(Cue.BenchIgnite);
            StartCoroutine(Resolve());
        }

        IEnumerator Resolve()
        {
            Bench.InputEnabled = false;
            long potencyBefore = Run.Potency;
            // the run is settled first: whatever is skipped from here on, nothing can be lost
            var outcome = Runs.Settle();
            Profile.IgniteResolved(outcome);
            Dev.Hook("[ignite] d" + Run.Depth + " +" + outcome.Gained + " =" + Run.Potency + " " + outcome.PhaseAfter + " "
                + string.Join(",", outcome.Events.Where(e => e.Result != null).Select(e => e.Result)));
            // the end of a run is counted with the Ignite that ended it: closing the page during the ending cannot lose a win
            bool ended = outcome.PhaseAfter == RunPhase.Won || outcome.PhaseAfter == RunPhase.Lost;
            if (ended) Profile.RunEnded(Run);
            var earned = Progress.EvaluateGoals();
            Bench.ClearLinks();
            // the run is settled already: keep the Redraw button as it was until the chain has played (Bench.Refresh below updates it)
            Bench.Hud.Show(Run, Db, Journal, false, keepRedraw: true);

            yield return ignite.Play(outcome, Run, Db, potencyBefore, tut, Auto);
            Bench.Refresh(true);
            // goals this Ignite completed are announced now that it has played out, so they never interrupt it
            // (those of a run's last Ignite wait for the summary, after the ending)
            goalsThisRun.AddRange(earned);
            if (!ended) ToastGoals(earned);

            switch (outcome.PhaseAfter)
            {
                case RunPhase.DepthCleared: yield return Descend(); break;
                case RunPhase.Lost: yield return EndRun(false, earned); break;
                case RunPhase.Won: yield return EndRun(true, earned); break;
                default: flow.Enter(FlowState.Bench); Bench.InputEnabled = true; break;
            }
        }

        // ---- between depths, and the end ------------------------------------------------------------

        IEnumerator Descend()
        {
            flow.Enter(FlowState.Descent);
            yield return Anim.Wait(runTiming.descendWait);   // let the potency counter finish
            int next = Run.Depth + 1;
            descentTo = next;
            flow.InCutscene = true;
            Sfx.Play(Cue.RunDescend); Haptics.Pulse(Haptics.DepthCleared);
            Dev.Hook("[descent] " + next);       // development builds only: tools/web/descents.mjs waits for it
            yield return story.Descent(next, Loc.DepthName(Db, next), depthStage != null ? depthStage.Look(next).accent : Color.white,
                () => { if (window != null) window.ShowNight(); }, () => Mood(next),
                () => Bench.Hud.Show(Run, Db, Journal, false, atDepth: next));       // the run advances at the catalyst choice; the HUD shows the arrival already
            flow.InCutscene = false;
            flow.Enter(FlowState.CatalystChoice);
            Dev.Hook("[choice] " + Run.Depth);      // development builds only: tools/web evidence scripts wait for it
            // shortcut: with every slot held the offer is passed unseen (as in 0.6.0), until the swap screen (ATHANOR.md § 4, 2026-12-04) is built
            if (Run.CatalystSlotsFull) Run.ChooseCatalyst(null);
            else
            {
                string picked = null;
                if (tut != null) yield return tut.OnOffer();
                var offer = (IReadOnlyList<CatalystData>)Run.CatalystOffer;
                bool autoPick = Auto || (tut != null && tut.AutoDrive);
                yield return choice.Choose(offer, id => picked = id, autoPick ? runTiming.autoChoiceWait : -1);
                string pickedName = offer.First(c => c.id == picked).name;
                Run.ChooseCatalyst(picked);
                if (tut != null) { tut.OfferTaken(); tut.AfterChoose(picked, pickedName); }
            }
            descentTo = 0;
            Profile.DepthBegan(Run.Depth);
            CheckGoals();
            Bench.gameObject.SetActive(true);
            Bench.Hud.SetPotency(0, true);
            Bench.Refresh();
            yield return StartOfDepth();
        }

        /// <summary>The ending or the loss, then the summary. earned: the goals the last Ignite completed, already saved.</summary>
        IEnumerator EndRun(bool won, List<GoalReward> earned)
        {
            if (won)
            {
                flow.Enter(FlowState.Ending);
                yield return Anim.Wait(runTiming.endingWait);
                flow.InCutscene = true;
                yield return story.Ending(Db.Material(RunOverView.EndingSeed(Run.MadeSeed, Db)));
                flow.InCutscene = false;
            }
            else
            {
                fx.Screen.Shake(runTiming.lossShake, runTiming.lossShakeSeconds);
                yield return Anim.Wait(runTiming.lossWait);
            }
            Haptics.Pulse(Haptics.RunEnded);
            Sfx.Play(won ? Cue.RunWin : Cue.RunLose);
            ToastGoals(earned);
            flow.Enter(FlowState.RunOver);
            Dev.Hook("[runover] " + (won ? "won" : "lost"));
            RunOver.ShowCode(RunCode());
            yield return RunOver.Show(won, Run, Journal, Db, goalsThisRun);
            runEnded = true;
        }

        // ---- debug autoplay ------------------------------------------------------------------------

        /// <summary>
        /// Puts the run down when a move was made since the last time: after every move, so a closed page or a pause of any length
        /// loses nothing. An ended run is forgotten. The sandbox and the scripted tutorial lessons are never saved.
        /// </summary>
        void KeepRunSaved()
        {
            if (Run == null || sandbox || tut != null || Run.Log.Count == savedMoves) return;
            savedMoves = Run.Log.Count;
            if (Run.Phase == RunPhase.Won || Run.Phase == RunPhase.Lost) { Save.ClearRun(); return; }
            Save.StoreRun(RunSave.Capture(Run));
            // Release 2: the start of a checkpoint depth is kept (the deepest one reached) for a later run to begin from
            if (Checkpoint.JustReached(Run, Db))
            {
                var kept = Save.LoadCheckpoint();
                if (kept == null || Checkpoint.Replaces(Run.Depth, kept.depth)) { Save.StoreCheckpoint(Checkpoint.Capture(Run)); Dev.Hook("[checkpoint] kept d" + Run.Depth); }
            }
        }

        void Update()
        {
            KeepRunSaved();
            Sfx.Volume = Settings.sfx;       // the next cue uses the setting as it is now (also while Time.timeScale is 0)
            if (depthStage != null)
            {
                depthStage.SwayOn = Settings.sway;
                // the Effects setting (reduced effects when off): applied when it differs, so a frame at rest does nothing
                if (depthStage.effects != null && depthStage.effects.effectsOn != Settings.effects)
                {
                    depthStage.effects.Set(Settings.effects);
                    if (window != null) window.Soft = Settings.effects;
                }
                if (depthStage.rig.Flat != cutsceneRoom.activeSelf) depthStage.SetFlat(cutsceneRoom.activeSelf);
            }
            var kb = Keyboard.current;
            if (kb != null) DevKeys(kb);
            if (kb != null && kb.f9Key.wasPressedThisFrame && (Application.isEditor || Debug.isDebugBuild)) ToggleAuto();
            if (State == FlowState.Resolving && !flow.InCutscene && PointerInput.Down) ignite.Hurry = true;
            if (Bench != null && Bench.Hud != null) Bench.Hud.SetPauseShown(!pause.IsOpen && CanPause());
            if (tut != null && tut.AutoDrive) { reaction.RequestSkip(); story.RequestSkip(); }
            if (!Auto) return;
            autoClock -= Time.deltaTime;
            if (autoClock > 0) return;
            autoClock = runTiming.autoPace;
            reaction.RequestSkip(); story.RequestSkip();
            if (State != FlowState.Bench || Run == null || Run.Phase != RunPhase.Playing || !Bench.InputEnabled) return;
            if (autoReady && Run.CanIgnite) { autoReady = false; Ignite(); return; }
            var move = Runs.AutoPlayer.Decide(Run);
            autoReady = move == AutoMove.ReadyToIgnite;
            Bench.Refresh(move == AutoMove.Redrew);
        }
    }
}
