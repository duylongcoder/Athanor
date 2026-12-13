using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>
    /// A seed code names a run for anyone: the seed and what the run may use. It reads back exactly, refuses any one mistyped
    /// character, forgives case, dashes, spaces and look-alike letters, and comes from a "?seed=" in the page address.
    /// </summary>
    public class SeedCodeTests
    {
        static ContentDb Db() => new ContentDb(TestContent.Load());

        /// <summary>The content's open-by-default items plus a random part of the lockable ones.</summary>
        static Unlocks RandomUnlocks(ContentDb db, Rng rng)
        {
            var ids = Unlocks.Fresh(db).Ids.ToList();
            foreach (var id in SeedCode.Lockable(db)) if (rng.Range(2) == 0) ids.Add(id);
            return Unlocks.Of(ids);
        }

        [Test]
        public void Encode_ThenDecode_GivesTheSeedAndTheUnlocksBack()
        {
            // Arrange
            var db = Db();
            var rng = new Rng(17);
            for (int c = 0; c < 500; c++)
            {
                int seed = (int)rng.Next();
                var unlocks = c == 0 ? Unlocks.Fresh(db) : c == 1 ? Unlocks.All(db) : RandomUnlocks(db, rng);
                // Act
                string code = SeedCode.Encode(db, seed, unlocks);
                bool ok = SeedCode.TryDecode(db, code, out int back, out var open);
                // Assert
                Assert.IsTrue(ok, "case " + c + ": " + code);
                Assert.AreEqual(seed, back, "case " + c);
                CollectionAssert.AreEqual(unlocks.Ids.ToArray(), open.Ids.ToArray(), "case " + c);
            }
        }

        [Test]
        public void Encode_AnyRun_IsGroupsOfFourFromTheAlphabet()
        {
            // Arrange
            var db = Db();
            var shape = new Regex("^([" + SeedCode.Alphabet + "]{4}-)*[" + SeedCode.Alphabet + "]{1,4}$");
            // Act
            string code = SeedCode.Encode(db, -123456789, Unlocks.All(db));
            // Assert
            StringAssert.IsMatch(shape.ToString(), code);
            Assert.AreEqual(SeedCode.Length(db), code.Replace("-", "").Length);
        }

        [Test]
        public void TryDecode_AnyOneCharacterChanged_IsRefused()
        {
            // Arrange
            var db = Db();
            var rng = new Rng(5);
            for (int c = 0; c < 20; c++)
            {
                string code = SeedCode.Encode(db, (int)rng.Next(), RandomUnlocks(db, rng)).Replace("-", "");
                for (int at = 0; at < code.Length; at++)
                    foreach (char typo in SeedCode.Alphabet)
                    {
                        if (typo == code[at]) continue;
                        string wrong = code.Substring(0, at) + typo + code.Substring(at + 1);
                        // Act + Assert
                        Assert.IsFalse(SeedCode.TryDecode(db, wrong, out _, out _), code + " with " + typo + " at " + at);
                    }
            }
        }

        [Test]
        public void TryDecode_LowerCaseLookAlikesAndSpaces_IsTheSameCode()
        {
            // Arrange
            var db = Db();
            var unlocks = Unlocks.Fresh(db);
            int seed = 0;
            string code = null;
            for (; code == null || !(code.Contains("0") && code.Contains("1")); seed++) code = SeedCode.Encode(db, seed, unlocks);
            string typed = " " + code.Replace("-", " ").ToLowerInvariant().Replace('0', 'o').Replace('1', 'l') + " ";
            // Act
            bool ok = SeedCode.TryDecode(db, typed, out int back, out _);
            // Assert
            Assert.IsTrue(ok, typed);
            Assert.AreEqual(seed - 1, back);
        }

        [Test]
        public void TryDecode_NotACode_IsRefused()
        {
            // Arrange
            var db = Db();
            string code = SeedCode.Encode(db, 42, Unlocks.Fresh(db));
            var bad = new List<string> { null, "", "   ", "HELLO", code + "0", code.Substring(0, code.Length - 1), code.Replace('-', 'U') };
            foreach (var text in bad)
                // Act + Assert
                Assert.IsFalse(SeedCode.TryDecode(db, text, out _, out _), text ?? "null");
        }

        [Test]
        public void TryDecode_ACodeOfOtherContent_IsRefused()
        {
            // Arrange
            var db = Db();
            string code = SeedCode.Encode(db, 42, Unlocks.All(db));
            // Act
            bool ok = SeedCode.TryDecode(new ContentDb(TestContent.Tiny()), code, out _, out _);
            // Assert
            Assert.IsFalse(ok);
        }

        [Test]
        public void Of_ARunPlayedAgainFromItsCode_IsTheSameRun()
        {
            var db = Db();
            var rng = new Rng(23);
            for (int c = 0; c < 20; c++)
            {
                // Arrange: one player's run, and the code they share
                var mine = new RunState(db, new Journal(), (int)rng.Next(), 1, RunOptions.Full(RandomUnlocks(db, rng)));
                string code = SeedCode.Of(db, mine);
                // Act: another player, another journal, starts the run of that code; both make the same choices
                Assert.IsTrue(SeedCode.TryDecode(db, code, out int seed, out var unlocks), code);
                var theirs = new RunState(db, new Journal(), seed, 1, RunOptions.Full(unlocks));
                var a = new Rng(c); var b = new Rng(c);
                for (int move = 0; move < 30; move++) { Choose(mine, a); Choose(theirs, b); }
                // Assert
                Assert.AreEqual(Look(mine), Look(theirs), code);
                Assert.AreEqual(code, SeedCode.Of(db, theirs));
            }
        }

        static string Look(RunState r) =>
            r.Phase + " d" + r.Depth + " hand[" + string.Join(",", r.Hand) + "] cat[" + string.Join(",", r.Catalysts.Select(x => x.id)) + "] asp["
            + string.Join(",", r.Aspects.Select(x => x.Data.id)) + "] ev " + (r.CurrentEvent?.id ?? "-") + " offer[" + string.Join(",", r.CatalystOffer.Select(x => x.id)) + "]";

        /// <summary>A choice that does not depend on what the player knows: offers and options by a roll, each depth cleared at once.</summary>
        static void Choose(RunState run, Rng rng)
        {
            switch (run.Phase)
            {
                case RunPhase.DepthCleared: case RunPhase.GiftOffer: TestContent.TakeAny(run, rng); break;
                case RunPhase.SeedChoice: TestContent.SeedMove(run, rng); break;
                case RunPhase.AspectOffer: run.ChooseAspect(run.AspectOffer[rng.Range(run.AspectOffer.Count)].Data.id); break;
                case RunPhase.EventOffer: run.ChooseEventOption(rng.Range(run.EventOptions.Count)); break;
                case RunPhase.Playing:
                    if (rng.Range(4) == 0 && run.Redraw()) break;
                    run.Cheat(DevCheat.ClearDepth);
                    for (int t = 0; t < Bench.TileCount && !run.CanIgnite; t++)
                        foreach (int n in run.Rules.Around(t))
                            if (!run.CanIgnite && run.Place(0, t)) { if (!run.Place(0, n)) run.Unplace(t); }
                    if (run.CanIgnite) run.Ignite();
                    break;
            }
        }

        [TestCase("https://example.com/athanor/?seed=ABCD-EFGH-JKMN", "ABCD-EFGH-JKMN")]
        [TestCase("https://example.com/?lang=vi&seed=abcd efgh&x=1", "abcd efgh")]
        [TestCase("https://example.com/?seed=ABCD#top", "ABCD")]
        [TestCase("https://example.com/?seed=ABCD%20EFGH", "ABCD EFGH")]
        [TestCase("https://example.com/?lang=vi", null)]
        [TestCase("https://example.com/?seed=", null)]
        [TestCase("https://example.com/?myseed=ABCD", null)]
        [TestCase("", null)]
        [TestCase(null, null)]
        public void FromUrl_PageAddress_GivesTheSeedParameter(string url, string expected)
        {
            // Act
            string code = SeedCode.FromUrl(url);
            // Assert
            Assert.AreEqual(expected, code);
        }
    }
}
