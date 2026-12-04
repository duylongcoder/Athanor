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
            var quit = go.transform.Find("Pause menu").Find("Button ui.pause.quit").GetComponent<Clickable>();
            quit.onClick();
            Assert.IsTrue(menu.Confirming); Assert.AreEqual(0f, Time.timeScale);
            go.transform.Find("Quit confirm").Find("Button ui.pause.quit_confirm").GetComponent<Clickable>().onClick();
            Assert.AreEqual(1f, seen); Assert.AreEqual(1f, Time.timeScale); Assert.IsFalse(menu.IsOpen);
        }

        [Test]
        public void Esc_Toggles_AndBacksOutOfTheQuitQuestion()
        {
            Assert.IsFalse(menu.IsOpen);
            menu.Toggle(); Assert.IsTrue(menu.IsOpen);
            go.transform.Find("Pause menu").Find("Button ui.pause.quit").GetComponent<Clickable>().onClick();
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
        public void VibrationButton_NoHaptics_IsHidden()
        {
            var b = go.transform.Find("Pause menu").Find("Button ui.pause.vibration").gameObject;
            Haptics.ForceSupported = false; menu.Open(); Assert.IsFalse(b.activeSelf); menu.Close();
            Haptics.ForceSupported = true; menu.Open(); Assert.IsTrue(b.activeSelf); menu.Close();
        }

        [Test]
        public void SoundAndMusicButtons_StepAndWrap_AndSayTheLevel()
        {
            var s = new Settings { sfx = 9, music = 10 };
            menu.Bind(s);
            int saved = 0; menu.SettingsChanged += () => saved++;
            menu.Open();
            var sfx = go.transform.Find("Pause menu").Find("Button ui.pause.sfx").GetComponent<Clickable>();
            var music = go.transform.Find("Pause menu").Find("Button ui.pause.music").GetComponent<Clickable>();
            sfx.onClick(); Assert.AreEqual(10, s.sfx); Assert.AreEqual(10, Sfx.Volume);
            Assert.AreEqual("Sound: 10", sfx.GetComponent<UiButton>().Text.Text);
            sfx.onClick(); Assert.AreEqual(0, s.sfx); Assert.AreEqual("Sound: 0", sfx.GetComponent<UiButton>().Text.Text);
            music.onClick(); Assert.AreEqual(0, s.music); Assert.AreEqual("Music: 0", music.GetComponent<UiButton>().Text.Text);
            Assert.AreEqual(3, saved, "each press asks the owner to save");
            Sfx.ResetStatics();
        }

        [Test]
        public void TwoColumns_WithoutVibration_SitWhereTheSpecSaysAndNothingMoves()
        {
            var menuRoot = go.transform.Find("Pause menu");
            System.Func<string, Vector3> at = n => menuRoot.Find(n).position;
            Haptics.ForceSupported = true; menu.Open(); menu.Close();
            Assert.AreEqual(Px.Mid(184, 125, 120, 26), at("Button ui.pause.resume"));
            Assert.AreEqual(Px.Mid(184, 155, 120, 26), at("Button ui.title.how_to_play"));
            Assert.AreEqual(Px.Mid(184, 197, 120, 26), at("Button ui.pause.quit"));
            Assert.AreEqual(Px.Mid(336, 125, 120, 26), at("Button ui.pause.sfx"));
            Assert.AreEqual(Px.Mid(336, 155, 120, 26), at("Button ui.pause.music"));
            Assert.AreEqual(Px.Mid(336, 185, 120, 26), at("Button ui.pause.vibration"));
            var before = at("Button ui.pause.quit");
            Haptics.ForceSupported = false; menu.Open();
            Assert.IsFalse(menuRoot.Find("Button ui.pause.vibration").gameObject.activeSelf);
            Assert.AreEqual(before, at("Button ui.pause.quit"), "Vibration hides without moving the others");
            Assert.AreEqual(Px.Mid(336, 155, 120, 26), at("Button ui.pause.music"));
            menu.Close();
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
