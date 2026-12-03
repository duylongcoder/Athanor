using System.Collections.Generic;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>The Sound effects and Music rows of the Settings panel: +1 a press, 10 wraps to 0, the click plays at the new level; and one ui.back per player close of the pause menu.</summary>
    public class SettingsSoundTests
    {
        readonly List<string> cues = new List<string>();

        [SetUp] public void Hear() { cues.Clear(); Sfx.ResetStatics(); Sfx.Sink = (c, g, p) => cues.Add(c); }
        [TearDown] public void Quiet() => Sfx.ResetStatics();

        [Test]
        public void Settings_SfxRow_StepsAndClamps()
        {
            var f = new PrefabFixture("Assets/Prefabs/Views/Title.prefab");
            try
            {
                var s = new Settings { sfx = 9 };
                var v = f.Get<TitleView>(); v.Bind(s, TestFx.Make(f.Root.transform));
                v.StepSfx(); Assert.AreEqual(10, s.sfx); Assert.AreEqual(10, Sfx.Volume);
                v.StepSfx(); Assert.AreEqual(0, s.sfx); Assert.AreEqual(0, Sfx.Volume);
                v.StepSfx(); Assert.AreEqual(1, s.sfx);
                Assert.AreEqual(1, Sfx.Volume);
                Assert.AreEqual(new[] { Cue.UiClick, Cue.UiClick }, cues.ToArray(), "the click is silent at 0, so two of three presses sound");
            }
            finally { f.Destroy(); }
        }

        [Test]
        public void Settings_MusicRow_StepsAndClamps()
        {
            var f = new PrefabFixture("Assets/Prefabs/Views/Title.prefab");
            try
            {
                var s = new Settings { music = 9 };
                var v = f.Get<TitleView>(); v.Bind(s, TestFx.Make(f.Root.transform));
                v.StepMusic(); Assert.AreEqual(10, s.music);
                v.StepMusic(); Assert.AreEqual(0, s.music);
                v.StepMusic(); Assert.AreEqual(1, s.music);
                Assert.AreEqual(3, cues.Count); Assert.IsTrue(cues.TrueForAll(c => c == Cue.UiClick));
                Assert.AreEqual(8, Sfx.Volume, "the music row leaves the effects level alone");
            }
            finally { f.Destroy(); }
        }
    }
}
