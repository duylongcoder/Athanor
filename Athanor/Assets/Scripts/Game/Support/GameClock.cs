using System;

namespace Athanor.Game
{
    /// <summary>
    /// The date the game reads (which week's run the title offers, WeeklyRun). The device's clock, UTC; a test sets a fixed one
    /// and calls Reset after.
    /// </summary>
    public static class GameClock
    {
        static readonly Func<DateTime> Device = () => DateTime.UtcNow;

        /// <summary>Now, in UTC.</summary>
        public static Func<DateTime> UtcNow = Device;

        /// <summary>Back to the device's clock.</summary>
        public static void Reset() => UtcNow = Device;
    }
}
