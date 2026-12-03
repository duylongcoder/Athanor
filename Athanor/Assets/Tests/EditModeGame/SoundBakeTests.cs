using System.Linq;
using Athanor.Game;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>The loop tables baked into Main.unity by Athanor > Audio > Build Sound Library.</summary>
    public sealed class SoundBakeTests
    {
        [Test] public void Track_Every_HasAClip()
        {
            using (var scene = new MainSceneFixture())
            {
                var director = scene.All<SoundDirector>().Single();
                var music = MainSceneFixture.Field<LoopPlayer>(director, "music");
                var bed = MainSceneFixture.Field<LoopPlayer>(director, "bed");
                Assert.AreNotSame(music, bed);
                var all = MainSceneFixture.Field<LoopTrack[]>(music, "tracks").Concat(MainSceneFixture.Field<LoopTrack[]>(bed, "tracks")).ToArray();
                foreach (var id in Track.All)
                {
                    var t = all.Single(x => x.id == id);
                    Assert.IsNotNull(t.clip, id);
                    Assert.Greater(t.volume, 0f, id);
                    bool oneShot = id == Track.MusicEnding;
                    Assert.AreEqual(!oneShot, t.loop, id + " loop");
                }
                Assert.AreEqual(Track.All.Length, all.Length);
                Assert.IsTrue(MainSceneFixture.Field<LoopTrack[]>(music, "tracks").All(x => x.id.StartsWith("music.")));
                Assert.IsTrue(MainSceneFixture.Field<LoopTrack[]>(bed, "tracks").All(x => x.id.StartsWith("amb.bed")));
            }
        }
    }
}
