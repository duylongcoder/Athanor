using System.Collections.Generic;
using Athanor.Game;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    public class AmbienceSpotsTests
    {
        GameObject host;
        List<string> cues;
        AmbienceSpots spots;

        [SetUp]
        public void SetUp()
        {
            cues = new List<string>();
            Sfx.Volume = 8; Sfx.Sink = (cue, gain, pitch) => cues.Add(cue);
            host = new GameObject("spots");
            spots = host.AddComponent<AmbienceSpots>();
            spots.Rng = () => 0f;
        }

        [TearDown]
        public void TearDown() { Sfx.Sink = null; Object.DestroyImmediate(host); }

        void Run(int view, bool active, float seconds)
        {
            for (float t = 0; t < seconds; t += 0.5f) spots.Tick(0.5f, view, active);
        }

        [Test]
        public void SpotTimer_Next_InterpolatesAndClamps()
        {
            Assert.AreEqual(2f, SpotTimer.Next(0, 2, 6));
            Assert.AreEqual(6f, SpotTimer.Next(1, 2, 6));
            Assert.AreEqual(4f, SpotTimer.Next(0.5f, 2, 6));
            Assert.AreEqual(6f, SpotTimer.Next(9, 2, 6));
            Assert.AreEqual(2f, SpotTimer.Next(-3, 2, 6));
        }

        [Test]
        public void Spots_ByView_OnlyTheCurrentViewPlays()
        {
            Run(2, true, 10);
            Assert.IsNotEmpty(cues);
            Assert.That(cues, Has.All.EqualTo(Cue.AmbDrip));
        }

        [Test]
        public void Spots_SilentWhenNotActive_AndNoBurstOnReturn()
        {
            Run(2, false, 60);
            Assert.IsEmpty(cues);
            spots.Tick(0.5f, 2, true);      // time did not pass meanwhile: the first drip is still 3 s away
            Assert.IsEmpty(cues);
        }

        [Test]
        public void Spots_NightOrUnruledView_HaveNone()
        {
            Run(0, true, 100);
            Run(1, true, 100);
            Assert.IsEmpty(cues);
        }

        [Test]
        public void Spots_OneBigTick_PlaysAtMostOnce()
        {
            spots.Tick(0.1f, 4, true);
            spots.Tick(500f, 4, true);
            Assert.AreEqual(new[] { Cue.AmbRoot }, cues);
        }
    }
}
