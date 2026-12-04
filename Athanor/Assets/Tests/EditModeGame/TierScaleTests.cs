using System.Collections.Generic;
using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>
    /// The tier thresholds written into content follow the 12-tier scale of Release 1: a catalyst's card names the tier its rule
    /// uses, in every language, and an event that hands over a discovery always has something in its tier range to hand over.
    /// </summary>
    public class TierScaleTests
    {
        static ContentDb Db() => new ContentDb(ContentAssets.Data());

        [Test]
        public void TierDoubleCatalyst_CardInEveryLanguage_NamesTheTierOfItsRule()
        {
            // Arrange
            var db = Db();
            var seekers = db.Catalysts.Where(c => c.effect == Effects.TierDouble).ToList();
            Assert.That(seekers, Is.Not.Empty);
            try
            {
                foreach (var lang in new[] { Loc.English, Loc.Vietnamese })
                {
                    // Act
                    Loc.Set(lang);
                    foreach (var c in seekers)
                    {
                        string card = Loc.C("catalyst." + c.id + ".text", c.text);
                        // Assert
                        StringAssert.Contains(((int)c.amount).ToString(), card, c.id + " (" + lang + ")");
                        Assert.That((int)c.amount, Is.InRange(1, 11), c.id + ": a threshold on the 12-tier scale, below the WorldSeed");
                    }
                }
            }
            finally { Loc.Set(Loc.English); }
        }

        [Test]
        public void GiveDiscovery_EveryOptionAtEveryDepth_HasSomethingInItsTierRangeForANewPlayer()
        {
            // Arrange: what a player with nothing unlocked can make (the event draws from what the run can reach)
            var db = Db();
            var have = new HashSet<string>(Unlocks.Fresh(db).Ids.Where(id => db.Starters.Any(m => m.id == id)));
            for (bool grew = true; grew;)
            {
                grew = false;
                foreach (var r in db.Recipes)
                    if (!have.Contains(r.result) && r.items.All(have.Contains)) { have.Add(r.result); grew = true; }
            }
            var gives = db.Events.SelectMany(e => e.options.SelectMany(o => o.outcomes.SelectMany(x => (x.gain ?? new EffectData[0])
                .Where(g => g.op == Ops.GiveDiscovery).Select(g => (e, g))))).ToList();
            Assert.That(gives, Is.Not.Empty);
            foreach (var (e, g) in gives)
            {
                // Act
                int low = g.amount, high = System.Math.Max(g.amount, g.amount2);
                var pool = db.Materials.Where(m => m.tier >= low && m.tier <= high && !db.IsUltimate(m.id) && have.Contains(m.id)).ToList();
                // Assert
                Assert.That(low, Is.GreaterThanOrEqualTo(1), e.id);
                Assert.That(high, Is.LessThanOrEqualTo(11), e.id + ": no WorldSeed from an event");
                Assert.That(pool, Is.Not.Empty, e.id + " tiers " + low + "-" + high + " has nothing a new player's run can reach");
            }
        }
    }
}
