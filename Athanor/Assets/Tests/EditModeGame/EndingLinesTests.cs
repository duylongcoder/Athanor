using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>
    /// The ending (DECISIONS D09): lines 1 and 3 are shared, line 2 is the made WorldSeed's own, in every language; a seed with no
    /// line of its own (a test fixture's ultimate) reads the shared line 2.
    /// </summary>
    public class EndingLinesTests
    {
        static ContentDb Db() => new ContentDb(ContentAssets.Data());

        [Test]
        public void EndingLines_EveryWorldSeedInEveryLanguage_SharesLinesOneAndThreeAndHasItsOwnLineTwo()
        {
            // Arrange
            var db = Db();
            var seeds = db.Materials.Where(m => db.IsUltimate(m.id)).Select(m => m.id).ToList();
            Assert.That(seeds.Count, Is.GreaterThanOrEqualTo(3));
            try
            {
                foreach (var lang in new[] { Loc.English, Loc.Vietnamese })
                {
                    Loc.Set(lang);
                    // Act
                    var lines = seeds.Select(SimpleCutscene.EndingLines).ToList();
                    // Assert
                    foreach (var (id, l) in seeds.Zip(lines, (id, l) => (id, l)))
                    {
                        Assert.AreEqual(3, l.Length, id);
                        Assert.AreEqual(Loc.T("story.ending.1"), l[0], id + " (" + lang + ")");
                        Assert.AreEqual(Loc.T("story.ending.3"), l[2], id + " (" + lang + ")");
                        Assert.IsTrue(Loc.Has(SimpleCutscene.SeedLineKey(id)), id + " has no line 2 of its own (" + lang + ")");
                        Assert.AreNotEqual(Loc.T("story.ending.2"), l[1], id + " (" + lang + ")");
                    }
                    Assert.AreEqual(seeds.Count, lines.Select(l => l[1]).Distinct().Count(), "two seeds share a line 2 (" + lang + ")");
                }
            }
            finally { Loc.Set(Loc.English); }
        }

        [Test]
        public void EndingLines_ASeedWithNoLineOfItsOwn_ReadsTheSharedLineTwo()
        {
            // Arrange
            Loc.Set(Loc.English);
            // Act
            var lines = SimpleCutscene.EndingLines("fixture_ultimate");
            // Assert
            Assert.AreEqual(Loc.T("story.ending.2"), lines[1]);
        }
    }
}
