using Athanor.Game;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>The pure sound-effect rules: chain pitch, volume curve, mute, and the voice gate. No clip is played.</summary>
    public class SfxTests
    {
        [SetUp] public void Fresh() { Sfx.ResetStatics(); AudioMute.ResetStatics(); AudioMute.Sink = _ => { }; }
        [TearDown] public void Restore() { Sfx.ResetStatics(); AudioMute.ResetStatics(); }

        [Test]
        public void ChainPitch_AlongAChain_Climbs()
        {
            Assert.AreEqual(1f, Sfx.ChainPitch(0));
            Assert.AreEqual(Mathf.Pow(2, 2 / 12f), Sfx.ChainPitch(1), 1e-5f);
            Assert.AreEqual(2f, Sfx.ChainPitch(5), 1e-5f);
            for (int i = 1; i <= 7; i++) Assert.Greater(Sfx.ChainPitch(i), Sfx.ChainPitch(i - 1), "link " + i);
        }

        [Test]
        public void ChainPitch_PastTheCap_IsCapped()
        {
            Assert.AreEqual(Sfx.ChainPitch(7), Sfx.ChainPitch(8));
            Assert.AreEqual(Sfx.ChainPitch(7), Sfx.ChainPitch(99));
            Assert.LessOrEqual(Sfx.ChainPitch(7), Mathf.Pow(2, 16 / 12f) + 1e-5f);
            Assert.AreEqual(1f, Sfx.ChainPitch(-3));
        }

        [Test]
        public void Mix_Gain_Curve()
        {
            Assert.AreEqual(0f, Mix.Gain(0));
            Assert.AreEqual(1f, Mix.Gain(10));
            Assert.AreEqual(0.25f, Mix.Gain(5));
            Assert.AreEqual(1f, Mix.Gain(99));
            Assert.AreEqual(0f, Mix.Gain(-4));
        }

        [Test]
        public void Play_WhenMuted_RespectsMute()
        {
            int calls = 0;
            Sfx.Sink = (_, _, _) => calls++;
            AudioMute.SetHidden(true);
            Sfx.Play(Cue.ReactPop);
            Assert.AreEqual(0, calls, "muted: nothing is played or queued");
            AudioMute.SetHidden(false);
            Assert.AreEqual(0, calls, "unmuting does not replay what was dropped");
            Sfx.Play(Cue.ReactPop);
            Assert.AreEqual(1, calls);
        }

        [Test]
        public void Play_AnyCue_PassesGainAndPitch()
        {
            string cue = null; float gain = -1, pitch = -1;
            Sfx.Sink = (c, g, p) => { cue = c; gain = g; pitch = p; };
            Sfx.Volume = 5;
            Sfx.Play(Cue.ReactPop, 1.5f);
            Assert.AreEqual("react.pop", cue);
            Assert.AreEqual(0.25f, gain);
            Assert.AreEqual(1.5f, pitch);
        }

        [Test]
        public void Play_ABlend_PlaysClipsOnly()
        {
            foreach (var blend in Cue.Blends)
            {
                var cues = new System.Collections.Generic.List<string>();
                Sfx.Sink = (c, g, p) => { cues.Add(c); Assert.Greater(g, 0, blend.Key); Assert.Greater(p, 0, blend.Key); };
                Sfx.Play(blend.Key);
                Assert.AreEqual(blend.Value.Length, cues.Count, blend.Key);
                CollectionAssert.IsSubsetOf(cues, Cue.All, blend.Key);
                CollectionAssert.DoesNotContain(Cue.All, blend.Key);
            }
        }

        [Test]
        public void Play_ARoomSound_FollowsTheAmbienceSetting()
        {
            float gain = -1;
            Sfx.Sink = (c, g, p) => gain = g;
            Sfx.Volume = 0; Sfx.Ambience = 3;
            Sfx.Play(Cue.AmbDrip);
            Assert.AreEqual(0.3f, gain, 1e-5f);
            gain = -1; Sfx.Volume = 8; Sfx.Ambience = 0;
            Sfx.Play(Cue.AmbDrip);
            Assert.AreEqual(-1f, gain);
        }

        [Test]
        public void Play_VolumeZero_IsSilent()
        {
            int calls = 0;
            Sfx.Sink = (_, _, _) => calls++;
            Sfx.Volume = 0;
            Sfx.Play(Cue.UiClick);
            Assert.AreEqual(0, calls);
        }

        [Test]
        public void ResetStatics_AfterChanges_RestoresVolumeAndSink()
        {
            Sfx.Volume = 2; Sfx.Sink = (_, _, _) => { };
            Sfx.ResetStatics();
            Assert.AreEqual(8, Sfx.Volume);
            Assert.IsNull(Sfx.Sink);
        }

        [Test]
        public void Cue_All_IsUnique()
        {
            CollectionAssert.AllItemsAreUnique(Cue.All);
            CollectionAssert.Contains(Cue.All, "react.pop");
            Assert.AreEqual(27, Cue.All.Length);
        }

        [Test]
        public void VoiceGate_WhenFull_CapsAndSteals()
        {
            var gate = new VoiceGate(8);
            int slot;
            for (int i = 0; i < 7; i++) Assert.IsTrue(gate.TryAcquire("react.pop", 4, 0, i, out slot), "voice " + i);
            Assert.IsTrue(gate.TryAcquire("react.pop", 2, 0, 7, out int low), "the eighth is free");
            Assert.IsTrue(gate.TryAcquire("react.pop", 4, 0, 8, out int stolen), "the ninth steals");
            Assert.AreEqual(low, stolen, "from the lowest priority");
            Assert.IsFalse(gate.TryAcquire("ui.click", 1, 0, 9, out _), "a priority-1 request cannot steal from priority 4");
            Assert.IsTrue(gate.TryAcquire("react.pop", 4, 0, 10, out int oldest), "equal priority steals");
            Assert.AreEqual(0, oldest, "the oldest of the equals");
        }

        [Test]
        public void VoiceGate_RefusesSameCueInsideMinGap_AndFreesOnRelease()
        {
            var gate = new VoiceGate(2);
            Assert.IsTrue(gate.TryAcquire("ui.click", 1, 0.04f, 1f, out int s));
            Assert.IsFalse(gate.TryAcquire("ui.click", 1, 0.04f, 1.02f, out _), "inside the gap");
            Assert.IsTrue(gate.TryAcquire("ui.click", 1, 0.04f, 1.05f, out _), "past the gap");
            gate.Release(s);
            Assert.IsTrue(gate.TryAcquire("ui.back", 1, 0, 1.06f, out int again));
            Assert.AreEqual(s, again, "the released voice is reused");
        }
    }
}
