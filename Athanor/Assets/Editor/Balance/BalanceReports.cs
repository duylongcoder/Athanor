using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Athanor.Gameplay;
using Athanor.Tests;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The balance reports (Athanor > Balance, or BalanceReports.RunBatch). They print numbers and assert nothing.
///   dotnet run --project tools/CoreReports -- balance-matrix | events | roles | newcomer | balance | trace
/// Settings come from the same ATHANOR_* environment variables the old Explicit tests read.
/// </summary>
public static class BalanceReports
{
    const string Usage = "usage: CoreReports balance-matrix | events | roles | newcomer | balance | trace";

    static TextWriter Out = TextWriter.Null;

    /// <summary>Writes one report to output; returns 0, or 2 for an unknown report name.</summary>
    public static int Run(string report, TextWriter output)
    {
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Out = output;
        try
        {
            switch (report)
            {
                case "balance-matrix": BalanceMatrix(); return 0;
                case "events": EventReport(); return 0;
                case "roles": RoleReport(); return 0;
                case "newcomer": NewcomerTrace(); return 0;
                case "balance": BalanceReport(); return 0;
                case "trace": TraceRun(); return 0;
                case "depths": DepthReport(); return 0;
                default: Debug.LogError(Usage); return 2;
            }
        }
        finally { Out = TextWriter.Null; CultureInfo.CurrentCulture = culture; }
    }

    /// <summary>unity run Athanor -- -executeMethod BalanceReports.RunBatch -report balance-matrix -out /tmp/m.txt</summary>
    public static void RunBatch()
    {
        var args = Environment.GetCommandLineArgs();
        string Arg(string name) { int i = Array.IndexOf(args, name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
        string report = Arg("-report"), outPath = Arg("-out");
        int code;
        if (outPath != null) using (var w = new StreamWriter(outPath) { NewLine = "\n" }) code = Run(report, w);
        else { var w = new StringWriter { NewLine = "\n" }; code = Run(report, w); Debug.Log(w.ToString()); }
        EditorApplication.Exit(code);
    }

    static void Menu(string report)
    {
        var w = new StringWriter { NewLine = "\n" };
        Run(report, w);
        var path = Path.GetFullPath("Temp/balance-" + report + ".txt");
        File.WriteAllText(path, w.ToString());
        Debug.Log("[balance] " + report + " written to " + path + "\n" + w);
        EditorUtility.RevealInFinder(path);
    }

    [MenuItem("Athanor/Balance/Balance Matrix")] static void MenuMatrix() => Menu("balance-matrix");
    [MenuItem("Athanor/Balance/Events")] static void MenuEvents() => Menu("events");
    [MenuItem("Athanor/Balance/Roles")] static void MenuRoles() => Menu("roles");
    [MenuItem("Athanor/Balance/Newcomer Trace")] static void MenuNewcomer() => Menu("newcomer");
    [MenuItem("Athanor/Balance/Balance")] static void MenuBalance() => Menu("balance");
    [MenuItem("Athanor/Balance/Trace One Run")] static void MenuTrace() => Menu("trace");
    [MenuItem("Athanor/Balance/Depths (long run)")] static void MenuDepths() => Menu("depths");

    static ContentData Content() => ContentAssets.Data();

    /// <summary>
    /// Release 2 (handover D18): how deep the informed player gets on the 100-depth curve. The recipes that make a WorldSeed are taken
    /// out, so no run ends early by winning and the depth measures the build against the targets. One line per targetGrowth tried
    /// (ATHANOR_GROWTH="1.15,1.2", default the shipped value), for a fresh profile and a full one, aspects and events on.
    /// </summary>
    static void DepthReport()
    {
        Action<string> w = Out.WriteLine;
        int seeds = int.TryParse(Environment.GetEnvironmentVariable("ATHANOR_SEEDS"), out int n) ? n : 200;
        var shipped = Content();
        var growths = (Environment.GetEnvironmentVariable("ATHANOR_GROWTH") ?? shipped.targetGrowth.ToString(System.Globalization.CultureInfo.InvariantCulture))
            .Split(',').Select(g => float.Parse(g, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        int[] marks = { 5, 10, 20, 30, 40, 60, 100 };
        var listed = Environment.GetEnvironmentVariable("ATHANOR_TARGETS");   // e.g. "300,1500,7500": the listed targets to try
        foreach (var g in growths)
        {
            var data = Content();
            if (listed != null) data.depthTargets = listed.Split(',').Select(int.Parse).ToArray();
            var seedsOnly = new ContentDb(shipped);
            data.recipes = data.recipes.Where(r => !seedsOnly.IsUltimate(r.result)).ToArray();
            data.targetGrowth = g;
            var db = new ContentDb(data);
            foreach (var (label, unlocks) in new[] { ("fresh", (Func<int, Unlocks>)(s => Unlocks.Fresh(db))), ("full", s => Unlocks.All(db)) })
            {
                var reached = new int[db.FinalDepth + 1]; double sum = 0;
                for (int seed = 1; seed <= seeds; seed++)
                {
                    var run = Sim.Autoplay(db, seed, new RunOptions { Unlocks = unlocks(seed), Aspects = true, Events = true, PouchMode = 2 });
                    reached[run.Depth]++; sum += run.Depth;
                }
                string Share(int m) { int k = 0; for (int d = m; d <= db.FinalDepth; d++) k += reached[d]; return m + ":" + (100 * k / seeds) + "%"; }
                w("DEPTHS targets " + string.Join(",", data.depthTargets) + " growth " + g.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " " + label.PadRight(6) + " avg depth "
                    + (sum / seeds).ToString("0.0") + ", reached " + string.Join(" ", marks.Select(Share)) + ", deepest " + Array.FindLastIndex(reached, k => k > 0));
            }
            // the same curve with the WorldSeed recipes in: the owner's target is 60 to 70% wins for a fresh profile (Phase3Tests, RunStateTests)
            var whole = Content(); whole.depthTargets = data.depthTargets; whole.targetGrowth = g;
            var played = new ContentDb(whole);
            int Wins(Func<int, RunState> play) { int k = 0; for (int seed = 1; seed <= seeds; seed++) if (play(seed).Phase == RunPhase.Won) k++; return k; }
            w("DEPTHS targets " + string.Join(",", data.depthTargets) + " growth " + g.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " with seeds: fresh+aspects+events wins "
                + (100 * Wins(s => Sim.Autoplay(played, s, RunOptions.Full(Unlocks.Fresh(played)))) / seeds) + "%, no profile wins "
                + (100 * Wins(s => Sim.Autoplay(played, s)) / seeds) + "%");
        }
    }

    /// <summary>"1..n: a b c", a count per depth (index 0 unused) up to the deepest one that is not 0: a run has 100 depths.</summary>
    static string ByDepth(int[] perDepth)
    {
        int last = Math.Max(1, Array.FindLastIndex(perDepth, k => k > 0));
        return "1.." + last + ": " + string.Join(" ", perDepth.Skip(1).Take(last));
    }

    static void BalanceMatrix()
    {
        var db = new ContentDb(Content());
        Action<string> w = Out.WriteLine;
        int seeds = int.TryParse(Environment.GetEnvironmentVariable("ATHANOR_SEEDS"), out int n) ? n : 200;
        int pouch = int.TryParse(Environment.GetEnvironmentVariable("ATHANOR_POUCH"), out int mode) ? mode : 2;
        w("MATRIX pouch mode " + pouch);
        foreach (bool mods in new[] { false, true })
        {
            string tag = mods ? " +aspects+events" : "";
            w("MATRIX " + Sim.Line(db, "fresh" + tag, s => new RunOptions { Unlocks = Unlocks.Fresh(db), Aspects = mods, Events = mods, PouchMode = pouch }, seeds));
            w("MATRIX " + Sim.Line(db, "fresh + all catalysts" + tag, s => new RunOptions { Unlocks = Sim.With(db, false, true), Aspects = mods, Events = mods, PouchMode = pouch }, seeds));
            w("MATRIX " + Sim.Line(db, "fresh + all starters" + tag, s => new RunOptions { Unlocks = Sim.With(db, true, false), Aspects = mods, Events = mods, PouchMode = pouch }, seeds));
            w("MATRIX " + Sim.Line(db, "half" + tag, s => new RunOptions { Unlocks = Unlocks.Half(db, s), Aspects = mods, Events = mods, PouchMode = pouch }, seeds));
            w("MATRIX " + Sim.Line(db, "full" + tag, s => new RunOptions { Unlocks = Unlocks.All(db), Aspects = mods, Events = mods, PouchMode = pouch }, seeds));
        }
        w("MATRIX " + Sim.Line(db, "fresh, aspects only", s => new RunOptions { Unlocks = Unlocks.Fresh(db), Aspects = true, PouchMode = pouch }, seeds));
        w("MATRIX " + Sim.Line(db, "fresh, events only", s => new RunOptions { Unlocks = Unlocks.Fresh(db), Events = true, PouchMode = pouch }, seeds));
    }

    /// <summary>
    /// The spec's rule for events (8.4): none may make a depth impossible. Each event in turn is put in the informed
    /// player's way and the wins are set against the same runs with no event at all (the percentage): a hazard or a
    /// gamble once at each depth it may come to, which must keep 70%, and every event at all its depths in one run.
    /// Then the player who knows nothing, who must stay near no wins whatever is unlocked.
    /// </summary>
    static void EventReport()
    {
        var db = new ContentDb(Content());
        Action<string> w = Out.WriteLine;
        int seeds = int.TryParse(Environment.GetEnvironmentVariable("ATHANOR_SEEDS"), out int n) ? n : 200;
        int reach = 0;      // the deepest depth a run without events comes down to
        int Wins(string force, int at = 0)
        {
            int wins = 0;
            for (int seed = 1; seed <= seeds; seed++)
            {
                var run = Sim.Autoplay(db, seed, new RunOptions { Unlocks = Unlocks.Fresh(db), Aspects = true, Events = force != null, ForceEvent = force, ForceEventAt = at });
                if (run.Phase == RunPhase.Won) wins++;
                if (force == null) reach = Math.Max(reach, run.Depth);
            }
            return wins;
        }
        int plain = Wins(null);
        // an event met once at depth d acts only on runs that come down to d: past the deepest depth a run without events
        // reaches (and one more, worked out to show it), the line would be the plain wins again
        int lastWorked = reach + 1;
        string Of(int wins) => wins + "/" + seeds + " (" + (100 * wins / Math.Max(1, plain)) + "%)";
        w("EVENT " + "no event".PadRight(18) + " wins " + plain + "/" + seeds);
        string only = Environment.GetEnvironmentVariable("ATHANOR_EVENT");      // one event's line, by id
        foreach (var e in db.Events)
        {
            if (!string.IsNullOrEmpty(only) && e.id != only) continue;
            // met once, at each depth it may come to (the spec's measure), then at all of them in one run (the worst a run can draw)
            var once = new List<string>();
            if (e.type == "Hazard" || e.type == "Gamble" || Environment.GetEnvironmentVariable("ATHANOR_EVERY_EVENT") == "1")
            {
                for (int d = e.minDepth; d <= Math.Min(e.maxDepth, lastWorked); d++) once.Add("d" + d + " " + Of(Wins(e.id, d)));
                if (e.maxDepth > lastWorked) once.Add("d" + Math.Max(e.minDepth, lastWorked + 1) + "-" + e.maxDepth + " no run reaches them");
            }
            w("EVENT " + e.id.PadRight(18) + " " + e.type.PadRight(7) + " at every depth " + e.minDepth + " to " + e.maxDepth + ": " + Of(Wins(e.id))
                + (once.Count > 0 ? "; once, at " + string.Join(", ", once) : ""));
        }
        if (!string.IsNullOrEmpty(only)) return;
        foreach (bool full in new[] { false, true })
        {
            int wins = 0; var endedAt = new int[db.FinalDepth + 1];
            for (int seed = 1; seed <= seeds; seed++)
            {
                var run = Sim.RandomPlay(db, seed, RunOptions.Full(full ? Unlocks.All(db) : Unlocks.Fresh(db)));
                if (run.Phase == RunPhase.Won) wins++;
                endedAt[run.Depth]++;
            }
            w("RANDOM " + (full ? "full" : "fresh").PadRight(6) + " wins " + wins + "/" + seeds + ", ended at depth " + ByDepth(endedAt));
        }
    }

    static void RoleReport()
    {
        var db = new ContentDb(Content());
        Action<string> w = Out.WriteLine;
        int players = int.TryParse(Environment.GetEnvironmentVariable("ATHANOR_PLAYERS"), out int p) ? p : 40;
        int adminRuns = 60, newRuns = int.TryParse(Environment.GetEnvironmentVariable("ATHANOR_RUNS"), out int r) ? r : 200;
        var admins = Enumerable.Range(1, players).Select(i => Sim.Play(db, true, i, adminRuns)).ToList();
        Sim.Describe("ADMIN", admins, adminRuns, w, db.FinalDepth);
        var newcomers = Enumerable.Range(1, players).Select(i => Sim.Play(db, false, i, newRuns)).ToList();
        Sim.Describe("NEWCOMER", newcomers, newRuns, w, db.FinalDepth);
        if (int.TryParse(Environment.GetEnvironmentVariable("ATHANOR_TAUGHT"), out int taught))
        {
            var told = Enumerable.Range(1, players).Select(i => Sim.Play(db, false, i, newRuns, true, true, null, 0, taught)).ToList();
            Sim.Describe("NEWCOMER TOLD TIER<=" + taught, told, newRuns, w, db.FinalDepth);
        }
        // the same two players with no aspects and no events, to see what Phase 3's run modifiers do
        var plainAdmins = Enumerable.Range(1, players).Select(i => Sim.Play(db, true, i, adminRuns, false, false)).ToList();
        Sim.Describe("ADMIN (no aspects, no events)", plainAdmins, adminRuns, w, db.FinalDepth);
    }

    static void NewcomerTrace()
    {
        var db = new ContentDb(Content());
        var log = new List<string>();
        int from = int.TryParse(Environment.GetEnvironmentVariable("ATHANOR_FROM"), out int f) ? f : 100;
        Sim.Play(db, false, 1, from + 2, true, true, log, from);
        foreach (var line in log) Out.WriteLine("TRACE " + line);
    }

    static void BalanceReport()
    {
        var db = new ContentDb(Content());
        const int Seeds = 200;
        int wins = 0, spare = 0, byCombo = 0, firstTrial = 0, ignites = 0, sputters = 0, runsWith5 = 0; var lost = new List<string>();
        var combos = new SortedDictionary<string, int>(); var comboRuns = new SortedDictionary<string, int>();
        var clearedTrials = new int[db.FinalDepth + 1]; var cleared = new int[db.FinalDepth + 1];
        var bySize = new int[ContentDb.MaxItems + 1]; var lostAt = new int[db.FinalDepth + 1]; var chains = new List<int>();
        for (int seed = 1; seed <= Seeds; seed++)
        {
            var st = new Sim.RunStats();
            var run = Sim.Autoplay(db, seed, null, st);
            if (run.Phase == RunPhase.Won) { wins++; spare += run.TrialsLeft; if (st.UltimateByCombo) byCombo++; }
            else { lost.Add(run.Depth + ":" + run.Potency); lostAt[run.Depth]++; }
            for (int k = 2; k <= ContentDb.MaxItems; k++) bySize[k] += st.BySize[k];
            if (st.BySize[5] > 0) runsWith5++;
            foreach (var c in st.Combos)
            {
                combos[c.Key] = (combos.TryGetValue(c.Key, out int n) ? n : 0) + c.Value;
                comboRuns[c.Key] = (comboRuns.TryGetValue(c.Key, out int m) ? m : 0) + 1;
            }
            foreach (var c in st.ClearedIn) { var p = c.Split(':'); int d = int.Parse(p[0]); cleared[d]++; clearedTrials[d] += int.Parse(p[1]); }
            firstTrial += st.FirstTrialClears; ignites += st.Ignites; sputters += st.Sputters; chains.Add(st.LongestChain);
        }
        int randomWins = 0; var randomDepth = new int[db.FinalDepth + 1];
        for (int seed = 1; seed <= Seeds; seed++)
        {
            var run = Sim.RandomPlay(db, seed);
            if (run.Phase == RunPhase.Won) randomWins++;
            randomDepth[run.Depth]++;
        }
        // the same player on the same content with no catalysts on offer: no depth may depend on one
        // (goals go too: the content will not load with a goal that has no locked catalyst left to pay out)
        var bare = Content(); bare.catalysts = new CatalystData[0]; bare.goals = new GoalData[0];
        var bareDb = new ContentDb(bare);
        int bareWins = 0; var bareLostAt = new int[db.FinalDepth + 1];
        for (int seed = 1; seed <= Seeds; seed++)
        {
            var run = Sim.Autoplay(bareDb, seed);
            if (run.Phase == RunPhase.Won) bareWins++; else bareLostAt[run.Depth]++;
        }
        // and with each catalyst taken out of the game in turn: the win rate must not hang on any one of them
        var without = new List<string>();
        foreach (var c in db.Catalysts)
        {
            var less = Content(); less.catalysts = less.catalysts.Where(x => x.id != c.id).ToArray(); less.goals = new GoalData[0];
            var lessDb = new ContentDb(less);
            int n = 0;
            for (int seed = 1; seed <= Seeds; seed++) if (Sim.Autoplay(lessDb, seed).Phase == RunPhase.Won) n++;
            without.Add(c.id + " " + n);
        }
        var w = Out;
        w.WriteLine("informed, one catalyst removed: wins of " + Seeds + ": " + string.Join(", ", without));
        w.WriteLine("informed: wins " + wins + "/" + Seeds + ", trials to spare " + (spare / Math.Max(1, wins)) + ", won through a combo-made ingredient " + byCombo);
        w.WriteLine("informed: lost at depth " + ByDepth(lostAt) + "; depth 1 cleared on the first trial " + firstTrial + "/" + Seeds);
        w.WriteLine("informed: reactions per run by size 2/3/4/5: " + string.Join(" / ", bySize.Skip(2).Select(n => (n / (double)Seeds).ToString("0.00")))
            + "; runs with a 5-item combo " + runsWith5 + "/" + Seeds + "; ignites per run " + (ignites / (double)Seeds).ToString("0.0")
            + "; longest chain avg " + chains.Average().ToString("0.0") + " max " + chains.Max() + "; sputters per run " + (sputters / (double)Seeds).ToString("0.00"));
        w.WriteLine("informed: trials used to clear depth 1..4 (avg): " + string.Join(" ", Enumerable.Range(1, 4).Select(d => (clearedTrials[d] / (double)Math.Max(1, cleared[d])).ToString("0.0"))));
        w.WriteLine("informed: combos, fired total (runs): " + string.Join("; ", combos.Select(c => c.Key + " " + c.Value + " (" + comboRuns[c.Key] + ")")));
        w.WriteLine("informed, no catalysts: wins " + bareWins + "/" + Seeds + ", lost at depth " + ByDepth(bareLostAt));
        w.WriteLine("uninformed: wins " + randomWins + "/" + Seeds + ", ended at depth " + ByDepth(randomDepth));
        w.WriteLine("lost at " + string.Join(" ", lost));
        int shown = 0;
        for (int seed = 1; seed <= Seeds && shown < 3; seed++)
        {
            var log = new List<string>();
            var r1 = Sim.Autoplay(bareDb, seed, log);
            if (r1.Phase == RunPhase.Won || r1.Depth != 3) continue;
            shown++;
            w.WriteLine("TRACE no catalysts, seed " + seed + ": " + r1.Phase + " at depth " + r1.Depth + "\n" + string.Join("\n", log));
        }
    }

    /// <summary>Prints one scripted run trial by trial: ATHANOR_SEED=17 dotnet run --project tools/CoreReports -- trace.</summary>
    static void TraceRun()
    {
        var db = new ContentDb(Content());
        int seed = int.TryParse(Environment.GetEnvironmentVariable("ATHANOR_SEED"), out int n) ? n : 1;
        var log = new List<string>();
        var run = Sim.Autoplay(db, seed, log);
        Out.WriteLine("TRACE seed " + seed + ": " + run.Phase + " at depth " + run.Depth + ", catalysts "
            + string.Join(",", run.Catalysts.Select(c => c.id)) + "\n" + string.Join("\n", log));
    }
}
