using Athanor.Gameplay;
using Athanor.Game;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>The pause menu: time stops and comes back on every exit, Esc toggles, nothing opens in the tutorial, Quit leaves the stored run data alone.</summary>
    public class PauseTests
    {
        static readonly TutorialSequence Seq = AssetDatabase.LoadAssetAtPath<TutorialSequence>("Assets/Content/Tutorial/Tutorial.asset");
        PrefabFixture fixture;
        GameObject go;
        PauseMenu menu;
        readonly string[] keys = { Save.Key, Save.ProfileKey };
        readonly System.Collections.Generic.Dictionary<string, string> kept = new System.Collections.Generic.Dictionary<string, string>();

        [SetUp] public void Build()
        {
            foreach (var k in keys) kept[k] = PlayerPrefs.GetString(k, null);
            Haptics.ForceSupported = null;
            fixture = new PrefabFixture("Assets/Prefabs/Views/Pause.prefab");
            go = fixture.Root;
            menu = fixture.Get<PauseMenu>();
            menu.Bind(new Settings());
            Time.timeScale = 1f;
        }

        [TearDown] public void Restore()
        {
            Time.timeScale = 1f;
            fixture.Destroy();
            Haptics.ForceSupported = null;
            foreach (var k in keys) { if (kept[k] == null) PlayerPrefs.DeleteKey(k); else PlayerPrefs.SetString(k, kept[k]); }
        }

        [Test]
        public void Open_StopsTime_AndEveryExitRestoresIt()
        {
            Assert.IsTrue(menu.Open());
            Assert.AreEqual(0f, Time.timeScale);
            menu.Close();
            Assert.AreEqual(1f, Time.timeScale);

            menu.Open(); menu.Toggle();                                   // Esc
            Assert.AreEqual(1f, Time.timeScale); Assert.IsFalse(menu.IsOpen);

            menu.Open(); menu.Close();
            Assert.AreEqual(1f, Time.timeScale);
        }

        [Test]
        public void Back_PlaysOnAPlayerClose_NotOnDisableOrQuit()
        {
            var cues = new System.Collections.Generic.List<string>();
            Sfx.ResetStatics(); Sfx.Sink = (c, g, p) => cues.Add(c);
            try
            {
                menu.Open(); cues.Clear();
                menu.Close();
                Assert.AreEqual(new[] { Cue.UiBack }, cues.ToArray());
                menu.Open(); cues.Clear();
                menu.gameObject.SetActive(false);                       // OnDisable while open
                Assert.AreEqual(0, cues.Count);
                menu.gameObject.SetActive(true);
            }
            finally { Sfx.ResetStatics(); }
        }

        [Test]
        public void Quit_RestoresTime_BeforeTheOwnerHearsOfIt()
        {
            float seen = -1; menu.QuitConfirmed += () => seen = Time.timeScale;
            menu.Open();
            menu.Toggle(); menu.Open();                                   // closed, reopened
            // the confirm is reached through the Quit button; drive it as the button does
            var quit = go.transform.Find("Menu/Window/Actions/Leave").GetComponent<Clickable>();
            quit.onClick();
            Assert.IsTrue(menu.Confirming); Assert.AreEqual(0f, Time.timeScale);
            go.transform.Find("Menu/Window/Leave Question/Leave").GetComponent<Clickable>().onClick();
            Assert.AreEqual(1f, seen); Assert.AreEqual(1f, Time.timeScale); Assert.IsFalse(menu.IsOpen);
        }

        [Test]
        public void Esc_Toggles_AndBacksOutOfTheQuitQuestion()
        {
            Assert.IsFalse(menu.IsOpen);
            menu.Toggle(); Assert.IsTrue(menu.IsOpen);
            go.transform.Find("Menu/Window/Actions/Leave").GetComponent<Clickable>().onClick();
            Assert.IsTrue(menu.Confirming);
            menu.Toggle(); Assert.IsTrue(menu.IsOpen); Assert.IsFalse(menu.Confirming); Assert.AreEqual(0f, Time.timeScale);
            menu.Toggle(); Assert.IsFalse(menu.IsOpen); Assert.AreEqual(1f, Time.timeScale);
        }

        [Test]
        public void Abort_TutorialRun_DoesNotMarkItDone()
        {
            Save.SetTutorialDone(false);
            using (var main = new MainSceneFixture())
            {
                var t = main.FlowField<TutorialManager>("tutorial");
                t.Abort();
                Assert.IsFalse(Save.TutorialDone);
            }
        }

        [Test]
        public void Open_NotAllowed_IsRefused()
        {
            menu.CanOpen = () => false;
            Assert.IsFalse(menu.Open()); menu.Toggle();
            Assert.IsFalse(menu.IsOpen); Assert.AreEqual(1f, Time.timeScale);
        }

        [Test]
        public void Settings_OpenOnTop_AndEscComesBackToTheMenu_StillPaused()
        {
            int saved = 0; menu.SettingsChanged += () => saved++;
            menu.Open();
            go.transform.Find("Menu/Window/Actions/Settings").GetComponent<Clickable>().onClick();
            var settings = go.GetComponentInChildren<SettingsView>(true);
            Assert.IsTrue(settings.IsOpen); Assert.IsFalse(go.transform.Find("Menu").gameObject.activeSelf);
            settings.Flip(SettingsView.Option.Sway); Assert.AreEqual(1, saved);
            menu.Toggle();
            Assert.IsFalse(settings.IsOpen); Assert.IsTrue(go.transform.Find("Menu").gameObject.activeSelf);
            Assert.IsTrue(menu.IsOpen); Assert.AreEqual(0f, Time.timeScale);
        }

        [Test]
        public void Journal_StepsAside_TimeStaysStopped_AndEscIsTheJournals()
        {
            int asked = 0; menu.JournalClicked += () => { asked++; menu.StepAside(); };
            menu.Open();
            go.transform.Find("Menu/Window/Actions/Journal").GetComponent<Clickable>().onClick();
            Assert.AreEqual(1, asked);
            menu.Toggle();
            Assert.IsTrue(menu.IsOpen); Assert.AreEqual(0f, Time.timeScale);
            menu.Return();
            Assert.IsTrue(go.transform.Find("Menu").gameObject.activeSelf);
        }

        [Test]
        public void Journal_InTheTutorial_IsGreyed()
        {
            menu.CanRead = () => false; menu.Open();
            Assert.IsTrue(go.transform.Find("Menu/Window/Actions/Journal").GetComponent<UiButton>().Disabled);
        }

        [Test]
        public void Pause_Run_ShowsOneRowPerCatalystHeld()
        {
            var db = new ContentDb(ContentAssets.Data());
            var run = new RunState(db, new Journal(), 5);
            MainSceneFixture.Field<System.Collections.Generic.List<CatalystData>>(run, "catalysts").Add(db.Catalysts[0]);
            menu.Run = () => run; menu.Open();
            var rows = go.transform.Find("Menu/Window/Run/Catalysts");
            Assert.IsTrue(rows.GetChild(0).gameObject.activeSelf); Assert.IsFalse(rows.GetChild(1).gameObject.activeSelf);
            Assert.AreEqual(db.Catalysts[0].name, rows.Find("Catalyst 0/Name").GetComponent<Label>().Text);
            Assert.AreEqual(Loc.P("ui.pause.slots_free", db.Rules.catalystSlots - 1), go.transform.Find("Menu/Window/Run/Free Slots").GetComponent<Label>().Text);
        }

        [Test]
        public void AfterQuit_ProfileAndJournalAreWhatIsStored_AndStorageIsNotWritten()
        {
            var db = new ContentDb(ContentAssets.Data());
            var profile = new Profile(1); profile.RunStarted();
            Save.StoreProfile(profile);
            string before = PlayerPrefs.GetString(Save.ProfileKey), beforeJ = PlayerPrefs.GetString(Save.Key, "");
            // a run in memory that earned things the page would never have saved
            var live = Save.LoadProfile(db); live.RunStarted(); live.DepthBegan(4);
            var after = ProgressManager.ProfileAfterQuit(false, live, db);
            Assert.AreEqual(1, after.RunsStarted);
            Assert.AreEqual(before, JsonUtility.ToJson(after.ToData()));
            Assert.AreEqual(before, PlayerPrefs.GetString(Save.ProfileKey));
            Assert.AreEqual(beforeJ, PlayerPrefs.GetString(Save.Key, ""));
            Assert.AreSame(live, ProgressManager.ProfileAfterQuit(true, live, db), "a How-to-play sandbox keeps its throwaway");
        }

        [Test]
        public void Quit_AfterADiscovery_JournalInStorageHasIt()
        {
            var db = new ContentDb(ContentAssets.Data());
            Save.StoreJournal(new Journal());
            var journal = new Journal();
            var run = new RunState(db, journal, Seq.seed, 1, Seq.Options(Unlocks.Fresh(db)));
            var trial = Seq.Trial(0);
            Assert.IsTrue(run.Deal(trial.Hand));
            foreach (var l in trial.Lay) Assert.IsTrue(run.Place(System.Linq.Enumerable.ToList(run.Hand).IndexOf(l.Id), l.Tile));
            // the same call Resolve makes: the Ignite and the store are one step, before the chain plays or Quit can be pressed
            RunManager.SettleIgnite(run, journal, false);
            Assert.Greater(journal.KnownPairs.Count, 0, "the Ignite discovered something");
            // Quit to title: the page-close view of the world is what is stored
            var after = ProgressManager.JournalAfterQuit(false, journal);
            Assert.AreNotSame(journal, after, "read back from storage, not the live object");
            CollectionAssert.AreEquivalent(journal.KnownPairs, after.KnownPairs);
        }

        [Test]
        public void SettleIgnite_Sandbox_StoresNothing()
        {
            var db = new ContentDb(ContentAssets.Data());
            Save.StoreJournal(new Journal());
            string before = PlayerPrefs.GetString(Save.Key, "");
            var journal = new Journal();
            var run = new RunState(db, journal, Seq.seed, 1, Seq.Options(Unlocks.Fresh(db)));
            var trial = Seq.Trial(0);
            Assert.IsTrue(run.Deal(trial.Hand));
            foreach (var l in trial.Lay) Assert.IsTrue(run.Place(System.Linq.Enumerable.ToList(run.Hand).IndexOf(l.Id), l.Tile));
            RunManager.SettleIgnite(run, journal, true);
            Assert.Greater(journal.KnownPairs.Count, 0);
            Assert.AreEqual(before, PlayerPrefs.GetString(Save.Key, ""), "a How-to-play replay writes no journal");
        }
    }
}
