using System;
using System.Linq;

/// <summary>
/// The ending chapters (Risk.cs, design 5.4): how many won runs it takes to collect all 24. The bot always makes the cheapest seed, so this
/// is a trial of its own: each win plants at a depth drawn from where the bot planted, on a seed that still misses chapters.
/// </summary>
public static class Chapters
{
    static readonly int[] PerSeed = { 4, 3, 1 };   // ordinary, rare, legendary
    const int Seeds = 3;

    public static int Draws(int depth, int every = 40, int max = 3) => Math.Min(max, 1 + depth / every);

    public static (double rare, double legendary) Odds(int depth, int legendFrom) =>
        (Math.Min(.60, depth / 100.0), Math.Min(.20, Math.Max(0, depth - legendFrom) / 100.0));

    /// <summary>Won runs until every chapter is held, one number a trial; cap when it never comes. plantDepth: runs planted at depth 1, 2, 3...</summary>
    public static int[] WinsToAll(int[] plantDepth, int legendFrom, int trials = 500, int cap = 1000, int every = 40, int max = 3)
    {
        var rng = new Random(1);
        int total = plantDepth.Sum();
        var wins = new int[trials];
        for (int t = 0; t < trials; t++)
        {
            int seed = 0; var missing = (int[])PerSeed.Clone();
            while (seed < Seeds && wins[t] < cap)
            {
                wins[t]++;
                int roll = rng.Next(total), depth = 1;
                while ((roll -= plantDepth[depth - 1]) >= 0) depth++;
                var (rare, legendary) = Odds(depth, legendFrom);
                for (int n = Draws(depth, every, max); n > 0; n--)
                {
                    double u = rng.NextDouble();
                    int band = u < legendary ? 2 : u < legendary + rare ? 1 : 0;
                    if (missing[band] > 0) missing[band]--;   // a new chapter first; a full band gives one already held
                }
                if (missing.Sum() == 0) { seed++; missing = (int[])PerSeed.Clone(); }
            }
        }
        return wins;
    }
}
