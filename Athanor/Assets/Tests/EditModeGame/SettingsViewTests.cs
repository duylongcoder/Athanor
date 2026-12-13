using System.Collections.Generic;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>The settings screen: a click on a step sets that level, every change is told at once, the switches pack when some are hidden, Esc leaves the question first.</summary>
    public class SettingsViewTests
    {
        readonly List<string> cues = new List<string>();
        PrefabFixture f; SettingsView v; Settings s;
        int changed, closed, erased;

        [SetUp] public void Open()
        {
            cues.Clear(); Sfx.ResetStatics(); Sfx.Sink = (c, g, p) => cues.Add(c);
            Haptics.ForceSupported = false;
            changed = closed = erased = 0;
            f = new PrefabFixture("Assets/Prefabs/Views/Settings.prefab");
            s = new Settings { sfx = 7, music = 5 };
            v = f.Get<SettingsView>(); v.Bind(s);
            v.Changed += () => changed++; v.Closed += () => closed++; v.EraseConfirmed += () => erased++;
            v.Open(true); cues.Clear();
        }

        [TearDown] public void Close() { f.Destroy(); Sfx.ResetStatics(); Haptics.ForceSupported = null; Loc.Set(Loc.English); }

        Transform At(string path) => f.Root.transform.Find(path);
        void Click(string path) => At(path).GetComponent<Clickable>().onClick();

        [TestCase("Music Row", 9)]
        [TestCase("Sfx Row", 3)]
        [TestCase("Ambience Row", 10)]
        public void Step_AClick_SetsThatLevelAndSaysIt(string row, int step)
        {
            Click("Window/Sound/" + row + "/Steps/Step " + step);

            Assert.AreEqual(step, row == "Music Row" ? s.music : row == "Sfx Row" ? s.sfx : s.ambience);
            Assert.AreEqual(step.ToString(), At("Window/Sound/" + row + "/Level").GetComponent<Label>().Text);
            Assert.AreEqual(1, changed);
        }

        [Test]
        public void FirstStep_WhenItIsTheLevel_TurnsTheSoundOffSilently()
        {
            v.Press(SettingsView.Channel.Sfx, 1); Assert.AreEqual(1, s.sfx);
            cues.Clear();
            v.Press(SettingsView.Channel.Sfx, 1);
            Assert.AreEqual(0, s.sfx); Assert.AreEqual(0, Sfx.Volume);
            Assert.AreEqual(0, cues.Count, "the click is heard at the new level");
        }

        [Test]
        public void Switches_Flip_WriteTheirOwnSetting()
        {
            bool shake = s.shake, sway = s.sway, effects = s.effects, less = s.lessFlash;
            Click("Window/Picture/Screen Shake Row"); Click("Window/Picture/Camera Sway Row"); Click("Window/Picture/Depth Effects Row"); Click("Window/Picture/Reduce Flashing Row");
            Assert.AreEqual((!shake, !sway, !effects, !less), (s.shake, s.sway, s.effects, s.lessFlash));
            Assert.AreEqual(4, changed);
        }

        [Test]
        public void HiddenSwitches_LeaveNoGap_AndAllFitTheWindow()
        {
            float Y(string row) => At("Window/Picture/" + row).position.y;
            Assert.IsFalse(At("Window/Picture/Vibration Row").gameObject.activeSelf);
            Assert.IsFalse(At("Window/Picture/Full Screen Row").gameObject.activeSelf, "only a standalone build has a window to fill");
            Assert.AreEqual(Y("Reduce Flashing Row") - 24, Y("Dev Mode Row"), 1e-3f, "the editor shows Dev mode right under the last switch");

            Haptics.ForceSupported = true; v.Standalone = true; v.Open(true);
            Assert.Greater(Y("Dev Mode Row") - 19, At("Window/Footer/Done").position.y, "seven rows end above the Done button");
        }

        [Test]
        public void Language_AClick_SwitchesAndShowsTheChosenOneRed()
        {
            Click("Window/Language/Vietnamese");
            Assert.IsTrue(Loc.Vi); Assert.AreEqual(Loc.Vietnamese, s.language);
            Assert.IsTrue(At("Window/Language/Vietnamese Chosen").gameObject.activeSelf);
            Assert.IsFalse(At("Window/Language/English Chosen").gameObject.activeSelf);
        }

        [Test]
        public void Erase_AsksFirst_AndEscLeavesOnlyTheQuestion()
        {
            Click("Window/Footer/Erase Progress");
            Assert.IsTrue(At("Erase Question").gameObject.activeSelf); Assert.AreEqual(0, erased);
            v.Back();
            Assert.IsFalse(At("Erase Question").gameObject.activeSelf); Assert.IsTrue(v.IsOpen);
            Click("Window/Footer/Erase Progress"); Click("Erase Question/Answers/Erase");
            Assert.AreEqual(1, erased); Assert.IsTrue(v.IsOpen);
            v.Back();
            Assert.AreEqual(1, closed); Assert.IsFalse(v.IsOpen);
        }

        [Test]
        public void Open_FromThePause_OffersNoErase()
        {
            v.Open(false);
            Assert.IsFalse(At("Window/Footer/Erase Progress").gameObject.activeSelf);
        }
    }
}
