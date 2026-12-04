using System.Linq;
using Athanor.Game;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>The cue table baked into Main.unity by Athanor > Audio > Build Sound Library.</summary>
    public sealed class SfxBakeTests
    {
        [Test] public void Cue_Every_HasAClip()
        {
            using (var scene = new MainSceneFixture())
            {
                var players = scene.All<SfxPlayer>();
                Assert.AreEqual(1, players.Length, "one SfxPlayer in Main.unity");
                var cues = MainSceneFixture.Field<SfxCueData[]>(players[0], "cues");
                foreach (var id in Cue.All)
                {
                    var d = cues.SingleOrDefault(c => c.id == id);
                    Assert.IsNotNull(d.clip, "clip for " + id);
                    Assert.Greater(d.volume, 0f, id);
                    Assert.Greater(d.priority, 0, id);
                }
                Assert.AreEqual(Cue.All.Length, cues.Length);
            }
        }
    }
}
