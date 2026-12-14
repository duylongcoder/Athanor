using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Athanor.Game.Tests
{
    /// <summary>The 25 window scenes drawn in code: each moves, shows its rare event and allocates nothing.</summary>
    public class WindowScenesTests
    {
        static Color32[] Frame(int scene, double t, double e)
        {
            var c = new WindowCanvas();
            WindowScenes.All[scene - 1].Draw(c, t, e); c.Finish(default);
            return c.Pixels;
        }

        [Test]
        public void EveryScene_Moves_AndItsEventShows([NUnit.Framework.Range(1, 25)] int scene)
        {
            var still = Frame(scene, 20, 99);
            CollectionAssert.AreEqual(still, Frame(scene, 20, 99), "a frame is a pure function of its time");
            CollectionAssert.AreNotEqual(still, Frame(scene, 21, 99), "it moves");
            CollectionAssert.AreEqual(still, Frame(scene, 20, double.PositiveInfinity), "no event yet");
            Assert.IsTrue(new[] { 0.5, 1, 1.5, 2 }.Any(e => !still.SequenceEqual(Frame(scene, 20, e))), "its rare event shows");
        }

        [Test]
        public void WindowScenes_EveryScene_AllocatesNothing([NUnit.Framework.Range(1, 25)] int scene)
        {
            var c = new WindowCanvas(); var texture = new Color32[WindowCanvas.TexW * WindowCanvas.TexH]; var hue = new HueShift(-38); var draw = WindowScenes.All[scene - 1].Draw;
            TestDelegate frame = () => { draw(c, 20, 1); c.Finish(hue); c.CopyTo(texture, true); };
            frame();
            Assert.That(frame, Is.Not.AllocatingGCMemory());
        }
    }
}
