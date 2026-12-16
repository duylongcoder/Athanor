using System;

namespace Athanor.Gameplay
{
    /// <summary>
    /// The run of the week, the game's rotating event (DECISIONS D08): every Monday 00:00 UTC a new run, the same for every player,
    /// offline (the week comes from the device's clock). It is a run code (SeedCode) of the week's seed with the unlocks everyone
    /// starts with, so it can be shared and replayed like any other code. The player is asked about it once a week.
    /// </summary>
    public static class WeeklyRun
    {
        /// <summary>Week 0 began on Monday 2024-01-01 00:00 UTC.</summary>
        public static readonly DateTime Epoch = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>The week a moment falls in (negative before the epoch). Pass UTC (DateTime.UtcNow).</summary>
        public static int WeekOf(DateTime utc) => (int)Math.Floor((utc - Epoch).TotalDays / 7.0);

        /// <summary>The week's seed: the week number scrambled (murmur3 finaliser), so next week's run is nothing like this one's.</summary>
        public static int SeedOf(int week)
        {
            uint h = unchecked((uint)week * 0x9E3779B1u + 0x7F4A7C15u);
            h ^= h >> 16; h = unchecked(h * 0x85EBCA6Bu);
            h ^= h >> 13; h = unchecked(h * 0xC2B2AE35u);
            h ^= h >> 16;
            return unchecked((int)h);
        }

        /// <summary>What the week's run may use: what every player has from the start, so no one meets an item they never unlocked.</summary>
        public static Unlocks UnlocksOf(ContentDb db) => Unlocks.Fresh(db);

        /// <summary>The week's run code.</summary>
        public static string CodeOf(ContentDb db, int week) => SeedCode.Encode(db, SeedOf(week), UnlocksOf(db));

        /// <summary>Whether to offer the week's run: once a week (and again if the clock went back to another week).</summary>
        public static bool ShouldAsk(int week, int lastAsked) => week != lastAsked;
    }
}
