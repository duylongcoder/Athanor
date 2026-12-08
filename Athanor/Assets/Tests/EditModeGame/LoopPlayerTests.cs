using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>LoopPlayer crossfades, unscaled-time fades, volume 0, idempotent Resume, and the director's change-only Apply (Review Focus 6, 7, 10).</summary>
    public sealed class LoopPlayerTests
    {
        GameObject host;
        LoopPlayer player;
        AudioClip clip;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("loop-test");
            player = host.AddComponent<LoopPlayer>();
            clip = AudioClip.Create("t", 441, 1, 44100, false);
            player.SetTracks(new[]
            {
                new LoopTrack { id = "a", clip = clip, volume = 1f, loop = true },
                new LoopTrack { id = "b", clip = clip, volume = 1f, loop = true },
            });
            player.Volume = () => 10;
        }

        [TearDown]
        public void TearDown() { Time.timeScale = 1f; Object.DestroyImmediate(host); Object.DestroyImmediate(clip); }

        [Test] public void Crossfade_AnyStep_NeverExceedsOne()
        {
            player.Resume();
            player.Apply(new LoopCue("a", 1f, 0f)); player.Tick(0.1f);
            Assert.AreEqual(1f, player.Output, 1e-5f);
            player.Apply(new LoopCue("b", 1f, 2f));
            for (int i = 0; i < 8; i++)
            {
                player.Tick(0.25f);
                Assert.LessOrEqual(player.Output, 1f + 1e-5f, "step " + i);
            }
            Assert.AreEqual(1f, player.Output, 1e-5f);
            Assert.AreEqual("b", player.Track);
            Assert.AreEqual(0f, player.GainOf("a"), 1e-5f);
            Assert.AreEqual(1f, player.GainOf("b"), 1e-5f);
        }

        [Test] public void Tick_TimeScaleZero_StillRuns()
        {
            Time.timeScale = 0f;
            player.Apply(new LoopCue("a", 1f, 2f));
            player.Tick(0.5f);
            Assert.AreEqual(0.25f, player.Output, 1e-5f);
        }

        [Test] public void Volume_Zero_KeepsTrackButOutputsZero()
        {
            player.Volume = () => 0;
            player.Apply(new LoopCue("a", 1f, 1f)); player.Tick(2f);
            Assert.AreEqual("a", player.Track);
            Assert.AreEqual(0f, player.Output);
        }

        [Test] public void Volume_RaisedAfterZero_StartsTheSourceAgain()
        {
            int volume = 10;
            player.Volume = () => volume;
            player.Resume();
            player.Apply(new LoopCue("a", 1f, 1f)); player.Tick(2f);
            Assert.AreEqual(1, player.Plays);
            volume = 0; player.Tick(2f);
            volume = 5; player.Tick(2f);
            Assert.AreEqual(2, player.Plays, "the source was stopped at 0 and must play again");
            player.Tick(2f);
            Assert.AreEqual(2, player.Plays, "and only once");
        }

        [Test] public void Resume_CalledTwice_IsIdempotent()
        {
            player.Apply(new LoopCue("a", 1f, 1f));
            Assert.AreEqual(0, player.Plays, "nothing starts before the first gesture");
            player.Resume(); player.Resume();
            Assert.AreEqual(1, player.Plays);
        }

        [Test] public void Apply_UnknownTrack_IsIgnored()
        {
            player.Apply(new LoopCue("a", 1f, 0f));
            Assert.DoesNotThrow(() => player.Apply(new LoopCue("nope", 1f, 1f)));
            Assert.AreEqual("a", player.Track);
        }

        [Test] public void Director_SameInputs_AppliesOnChangeOnly()
        {
            var music = host.AddComponent<LoopPlayer>(); var bed = host.AddComponent<LoopPlayer>();
            var director = host.AddComponent<SoundDirector>();
            director.Bind(music, bed);
            director.Tick(FlowState.Title, 1, false, false, false);
            director.Tick(FlowState.Title, 1, false, false, false);
            director.Tick(FlowState.Bench, 1, true, false, false);
            director.Tick(FlowState.Bench, 1, true, false, false);
            Assert.AreEqual(2, music.Applied);
            Assert.AreEqual(2, bed.Applied);
        }

        [Test] public void Director_IntroScene_AppliesOnChange()
        {
            var music = host.AddComponent<LoopPlayer>(); var bed = host.AddComponent<LoopPlayer>();
            var director = host.AddComponent<SoundDirector>();
            director.Bind(music, bed);
            director.Tick(FlowState.Intro, 1, false, false, true, 4);
            director.Tick(FlowState.Intro, 1, false, false, true, 4);
            director.Tick(FlowState.Intro, 1, false, false, true, 5);
            Assert.AreEqual(2, music.Applied);
        }
    }
}
