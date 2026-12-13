using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>The pure music and bed rules (the "Mix rules" table) and the linear fade step.</summary>
    public class SoundPlanTests
    {
        const float D = 1e-5f;

        static void AssertCue(LoopCue c, string track, float level, float fade = -1)
        {
            Assert.AreEqual(track, c.Track);
            Assert.AreEqual(level, c.Level, D);
            if (fade >= 0) Assert.AreEqual(fade, c.Fade, D);
        }

        [Test]
        public void IntroMusic_ByScene_SilentOnlyInScene5()
        {
            foreach (int n in new[] { 0, 1, 4, 7 }) AssertCue(SoundPlan.Music(FlowState.Intro, 1, false, false, false, n), "music.intro", 1f);
            AssertCue(SoundPlan.Music(FlowState.Intro, 1, false, false, false, 5), "music.intro", 0f, 0.35f);      // the track stays: it returns in step
            AssertCue(SoundPlan.Music(FlowState.Intro, 1, false, false, false, 6), "music.intro", 1f, 1.8f);
            AssertCue(SoundPlan.Music(FlowState.Title, 1, false, false, false, 5), "music.title", 1f);              // the scene counts only in the intro
        }

        [Test]
        public void Music_ByState_FollowsTheMixTable()
        {
            AssertCue(SoundPlan.Music(FlowState.Boot, 1, false, false, false), null, 0);
            AssertCue(SoundPlan.Music(FlowState.Title, 1, false, false, false), "music.title", 1f, 2f);
            AssertCue(SoundPlan.Music(FlowState.Intro, 1, false, false, false), "music.intro", 1f);
            foreach (var s in new[] { FlowState.Bench, FlowState.Resolving, FlowState.CatalystChoice, FlowState.AspectChoice, FlowState.Event })
                AssertCue(SoundPlan.Music(s, 21, true, false, false), "music.depth3", 1f, 2f);
            AssertCue(SoundPlan.Music(FlowState.Ending, 5, true, false, false), "music.ending", 1f);
            AssertCue(SoundPlan.Music(FlowState.RunOver, 2, true, false, false), null, 0, 1.5f);
        }

        [Test]
        public void Bed_ByState_FollowsTheMixTable()
        {
            foreach (var s in new[] { FlowState.Boot, FlowState.Title, FlowState.Intro, FlowState.Ending, FlowState.RunOver })
                AssertCue(SoundPlan.Bed(s, 2, false, false, false), null, 0);
            foreach (var s in new[] { FlowState.Bench, FlowState.Resolving, FlowState.CatalystChoice, FlowState.AspectChoice, FlowState.Event })
                AssertCue(SoundPlan.Bed(s, 40, true, false, false), "amb.bed4", 1f, 3f);
        }

        [Test]
        public void Music_LastTenDepths_KeepTheFourthTrackOnTheirOwnBed()
        {
            foreach (int depth in new[] { 41, 50 })
            {
                Assert.AreEqual("music.depth4", SoundPlan.Music(FlowState.Bench, depth, true, false, false).Track, "music, depth " + depth);
                Assert.AreEqual("amb.bed5", SoundPlan.Bed(FlowState.Bench, depth, true, false, false).Track, "bed, depth " + depth);
            }
        }

        [TestCase(0, 1)] [TestCase(1, 1)] [TestCase(10, 1)] [TestCase(11, 2)] [TestCase(40, 4)] [TestCase(41, 5)] [TestCase(50, 5)] [TestCase(99, 5)]
        public void Group_IsTenDepths(int depth, int group) => Assert.AreEqual(group, SoundPlan.Group(depth));

        [Test]
        public void Journal_InAnyContext_KeepsIt()
        {
            AssertCue(SoundPlan.Music(FlowState.Journal, 12, true, false, false), "music.depth2", 0.6f);
            AssertCue(SoundPlan.Bed(FlowState.Journal, 12, true, false, false), "amb.bed2", 0.6f);
            AssertCue(SoundPlan.Music(FlowState.Journal, 2, false, false, false), "music.title", 0.6f);
            AssertCue(SoundPlan.Bed(FlowState.Journal, 2, false, false, false), null, 0);
            AssertCue(SoundPlan.Music(FlowState.Goals, 23, true, false, false), "music.depth3", 0.6f);
            AssertCue(SoundPlan.Music(FlowState.Goals, 3, false, false, false), "music.title", 0.6f);
        }

        [Test]
        public void Modifiers_PausedOrCutscene_DuckMusicAndBed()
        {
            AssertCue(SoundPlan.Music(FlowState.Bench, 1, true, true, false), "music.depth1", 0.35f);
            AssertCue(SoundPlan.Bed(FlowState.Bench, 1, true, true, false), "amb.bed1", 0.35f);
            AssertCue(SoundPlan.Music(FlowState.Bench, 1, true, false, true), "music.depth1", 0.25f);
            AssertCue(SoundPlan.Bed(FlowState.Bench, 1, true, false, true), "amb.bed1", 0.5f);
            AssertCue(SoundPlan.Music(FlowState.Bench, 1, true, true, true), "music.depth1", 0.35f * 0.25f);
            AssertCue(SoundPlan.Bed(FlowState.Bench, 1, true, true, true), "amb.bed1", 0.35f * 0.5f);
            AssertCue(SoundPlan.Music(FlowState.Journal, 1, true, true, false), "music.depth1", 0.6f * 0.35f);
        }

        [Test]
        public void Descent_AnyDepth_FadesMusicOutAndCrossfadesBed()
        {
            AssertCue(SoundPlan.Music(FlowState.Descent, 21, true, false, false), null, 0, 1f);
            AssertCue(SoundPlan.Bed(FlowState.Descent, 21, true, false, false), "amb.bed3", 1f, 3f);
        }

        [Test]
        public void Fade_AnyStep_NeverOvershoots()
        {
            Assert.AreEqual(0.25f, Fade.Step(0, 1, 2, 0.5f));
            Assert.AreEqual(1f, Fade.Step(0.9f, 1, 2, 5));
            Assert.AreEqual(0.5f, Fade.Step(1, 0, 2, 1));
            Assert.AreEqual(0f, Fade.Step(0.1f, 0, 2, 5));
        }

        [Test]
        public void Fade_ZeroSeconds_Snaps() => Assert.AreEqual(1f, Fade.Step(0, 1, 0, 0.016f));

        [Test]
        public void Track_All_MatchesMixTable()
        {
            Assert.AreEqual(12, Track.All.Length);
            CollectionAssert.AllItemsAreUnique(Track.All);
            Assert.AreEqual("music.depth4", Track.MusicDepth(4));
            Assert.AreEqual("amb.bed2", Track.Bed(2));
            CollectionAssert.Contains(Track.All, Track.MusicEnding);
        }
    }
}
