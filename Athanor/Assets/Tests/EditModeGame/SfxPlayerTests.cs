using Athanor.Game;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>SfxPlayer: unknown cues, no output, timeScale 0 and a changed volume (sound plan Review Focus 2 and 5). No clip is heard.</summary>
    public sealed class SfxPlayerTests
    {
        GameObject host;
        SfxPlayer player;
        AudioClip clip;

        [SetUp]
        public void SetUp()
        {
            Sfx.ResetStatics(); AudioMute.Reset();
            host = new GameObject("sfx-test");
            player = host.AddComponent<SfxPlayer>();
            clip = AudioClip.Create("t", 441, 1, 44100, false);
            player.SetCues(new[] { new SfxCueData { id = Cue.UiClick, clip = clip, volume = 0.5f, pitchJitter = 0f, minGap = 0f, priority = 1 } });
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f; Sfx.ResetStatics(); AudioMute.Reset();
            Object.DestroyImmediate(host); Object.DestroyImmediate(clip);
        }

        [Test] public void Play_UnknownCue_IsIgnored()
        {
            Assert.DoesNotThrow(() => player.Handle("nope", 1f, 1f));
            Assert.AreEqual(0, player.Played);
        }

        [Test] public void Play_BeforeUnlock_DoesNotThrow()
        {
            UnityEngine.TestTools.LogAssert.NoUnexpectedReceived();
            Assert.DoesNotThrow(() => player.Handle(Cue.UiClick, 1f, 1f));
            Assert.DoesNotThrow(() => player.Handle(Cue.UiClick, 1f, 1f));
        }

        [Test] public void Play_TimeScaleZero_StillPlays()
        {
            Time.timeScale = 0f;
            Sfx.Sink = player.Handle;
            Sfx.Play(Cue.UiClick);
            Assert.AreEqual(1, player.Played);
        }

        [Test] public void Volume_Change_AppliesToTheNextPlay()
        {
            float seen = -1f;
            Sfx.Sink = (c, g, p) => seen = g;
            Sfx.Volume = 2; Sfx.Play(Cue.UiClick);
            Assert.AreEqual(0.04f, seen, 1e-6f);
            Sfx.Volume = 10; Sfx.Play(Cue.UiClick);
            Assert.AreEqual(1f, seen, 1e-6f);
        }

        [Test] public void Play_VolumeZero_AllocatesNoVoice()
        {
            Sfx.Sink = player.Handle; Sfx.Volume = 0;
            Sfx.Play(Cue.UiClick);
            Assert.AreEqual(0, player.Played);
        }
    }
}
