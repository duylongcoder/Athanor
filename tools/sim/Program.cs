// Athanor balance simulator. From the repo root:
//   dotnet run -c Release --project tools/sim                    -> tools/sim/out/report.html
//   dotnet run -c Release --project tools/sim -- serve           -> http://127.0.0.1:5078 on the last report; change values, run again
//   dotnet run -c Release --project tools/sim -- test            -> self-check
// Options of the first two: --players 30 --runs 200 --seed 0 --port 5078 --params file.json --out file.html
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using Athanor.Gameplay;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
string Arg(string name) { int i = Array.IndexOf(args, "--" + name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }

var root = new DirectoryInfo(Directory.GetCurrentDirectory());
while (root != null && !File.Exists(Path.Combine(root.FullName, "tools/content/snapshot.json"))) root = root.Parent;
if (root == null) { Console.Error.WriteLine("run this from inside the repository"); return 2; }
Simulation.SnapshotPath = Path.Combine(root.FullName, "tools/content/snapshot.json");
string here = Path.Combine(root.FullName, "tools/sim");

var json = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
Params Asked()
{
    var p = Arg("params") != null ? JsonSerializer.Deserialize<Params>(File.ReadAllText(Arg("params")), json) : new Params();
    if (Arg("players") != null) p.players = int.Parse(Arg("players"));
    if (Arg("runs") != null) p.runs = int.Parse(Arg("runs"));
    if (Arg("seed") != null) p.seed = int.Parse(Arg("seed"));
    return p;
}

// "</" cannot end the script block the data sits in
string Page(object result) => File.ReadAllText(Path.Combine(here, "report.html"))
    .Replace("/*DEFAULTS*/null", JsonSerializer.Serialize(Simulation.Defaults()).Replace("</", "<\\/"))
    .Replace("/*DATA*/null", result == null ? "null" : JsonSerializer.Serialize(result).Replace("</", "<\\/"));

if (args.FirstOrDefault() == "test") return SelfCheck.Run();

string outPath = Path.GetFullPath(Arg("out") ?? Path.Combine(here, "out/report.html"));
string dataPath = Path.ChangeExtension(outPath, ".json");

var writing = new object();
void Save(object result, string html)
{
    lock (writing)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(html));
        File.WriteAllText(Path.ChangeExtension(html, ".json"), JsonSerializer.Serialize(result));
        // the page template can be missing (it is not in the repo now): the JSON is still kept
        if (File.Exists(Path.Combine(here, "report.html"))) File.WriteAllText(html, Page(result));
        else Console.WriteLine("no tools/sim/report.html template: wrote the JSON only");
    }
}

// serve opens at once on the last report; without one (or with options asking for a run) it simulates first
bool serve = args.FirstOrDefault() == "serve";
bool asked = new[] { "players", "runs", "seed", "params" }.Any(n => Arg(n) != null);
object last;
if (serve && !asked && File.Exists(dataPath)) last = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(dataPath));
else
{
    last = Simulation.Execute(Asked(), s => Console.WriteLine("  " + s));
    Save(last, outPath);
}
SelfCheck.Print(last);
Console.WriteLine("report: " + outPath);
if (!serve) return 0;

var builder = WebApplication.CreateBuilder();
builder.Logging.ClearProviders();
int port = int.Parse(Arg("port") ?? "5078");
builder.WebHost.UseUrls("http://127.0.0.1:" + port);   // this machine only
var app = builder.Build();
app.MapGet("/", () => Results.Content(Page(last), "text/html; charset=utf-8"));
app.MapPost("/run", async (HttpRequest req) =>
{
    // JSON only: another site in the browser cannot post it here without a preflight, which this server never grants
    if (!req.HasJsonContentType()) return Results.BadRequest(new { error = "send application/json" });
    try
    {
        var p = await req.ReadFromJsonAsync<Params>(json);
        if ((long)p.players * p.runs > 100_000) return Results.BadRequest(new { error = "players x runs is capped at 100000 from the web" });
        last = await System.Threading.Tasks.Task.Run(() => { var result = Simulation.Execute(p); Save(result, Path.Combine(here, "out/web.html")); return result; });
        return Results.Content(JsonSerializer.Serialize(last), "application/json");
    }
    catch (Exception e) when (e is ArgumentException || e is JsonException) { return Results.BadRequest(new { error = e.Message }); }
});
Console.WriteLine("open http://127.0.0.1:" + port + "  (Ctrl+C stops)");
app.Run();
return 0;

static class SelfCheck
{
    public static void Print(object result)
    {
        var r = JsonSerializer.SerializeToElement(result);
        Console.WriteLine($"{"player",-9}{"profile",8}" + string.Concat(Simulation.Marks.Select(m => ("d" + m).PadLeft(8))) + $"{"seed",8}{"avg d",8}{"runs/s",9}");
        foreach (var c in r.GetProperty("configs").EnumerateArray())
            Console.WriteLine($"{c.GetProperty("type").GetString(),-9}{c.GetProperty("pct").GetInt32() + "%",8}"
                + string.Concat(Simulation.Marks.Select(m => (c.GetProperty("reach").GetProperty(m.ToString()).GetProperty("runs").GetDouble() + "%").PadLeft(8)))
                + $"{c.GetProperty("seed").GetProperty("runs").GetDouble() + "%",8}{c.GetProperty("avgDepth").GetDouble(),8}{c.GetProperty("runsPerSecond").GetDouble(),9}");
        var s = r.GetProperty("speed");
        Console.WriteLine($"{s.GetProperty("runs")} runs, {s.GetProperty("ignites")} ignites in {s.GetProperty("seconds")} s ({s.GetProperty("runsPerSecond")} runs/s, {s.GetProperty("cores")} cores)");
    }

    public static int Run()
    {
        int failed = 0;
        void Check(bool ok, string what) { Console.WriteLine((ok ? "ok   " : "FAIL ") + what); if (!ok) failed++; }
        JsonElement Go(Params p) => JsonSerializer.SerializeToElement(Simulation.Execute(p));
        Params Small() => new Params { players = 4, runs = 5 };

        var a = Go(Small()); var b = Go(Small());
        var configs = a.GetProperty("configs").EnumerateArray().ToList();
        Check(configs.Count == 9, "3 player types x 3 profiles");
        string Stable(JsonElement r) => string.Join("|", r.GetProperty("configs").EnumerateArray().Select(c => c.GetProperty("endDepth").ToString() + c.GetProperty("score")));
        Check(Stable(a) == Stable(b), "the same seed gives the same result");
        Check(configs.All(c => c.GetProperty("runs").GetInt32() == 20), "every player plays every run");
        var zero = configs[0].GetProperty("start"); var full = configs[2].GetProperty("start");
        double Depth(string type) => configs.Where(c => c.GetProperty("type").GetString() == type).Average(c => c.GetProperty("avgDepth").GetDouble());
        Check(Depth("random") < Depth("free") && Depth("free") < Depth("hardcore"), "random < free < hardcore in average depth");
        Check(zero.GetProperty("goals").GetInt32() == 0 && zero.GetProperty("recipes").GetInt32() == 0 && zero.GetProperty("unlocked").GetInt32() == 0, "profile 0% starts empty");
        Check(full.GetProperty("goals").GetInt32() == full.GetProperty("goalsOf").GetInt32()
              && full.GetProperty("recipes").GetInt32() == full.GetProperty("recipesOf").GetInt32()
              && full.GetProperty("unlocked").GetInt32() == full.GetProperty("unlockedOf").GetInt32(), "profile 100% starts with everything");

        var hard = Small(); hard.targets = new[] { 2_000_000_000 };
        Check(Go(hard).GetProperty("configs").EnumerateArray().All(c => c.GetProperty("maxDepth").GetInt32() == 1), "an impossible first target keeps every run at depth 1");
        var never = Small(); never.chance = true; never.chanceA = 0; never.chanceB = 20; never.types = new[] { "hardcore" }; never.profiles = new[] { 100 };
        var seeded = Small(); seeded.types = never.types; seeded.profiles = never.profiles;
        double Seeds(Params p) => Go(p).GetProperty("configs")[0].GetProperty("seed").GetProperty("runs").GetDouble();
        double with = Seeds(seeded), without = Seeds(never);
        Check(with > 0 && without < with, $"the WorldSeed chance takes seeds away ({with}% -> {without}%)");

        // ---- overheat
        Risk.P = new RiskParams();
        Check(Risk.Over(17, 0) == 0 && Risk.Over(18, 0) == 1 && Risk.Over(37, 30) == 0 && Risk.Over(38, 30) == 1, "overheat starts 8 above max(need, 10)");
        Check(Risk.Bang(1) == .04 && Risk.Bang(99) == .40 && Risk.Boom(1) == .03 && Risk.Boom(99) == .30, "bang and boom rates, capped");
        Risk.P = null;
        Check(Risk.Over(99, 0) == 0, "no risk asked: nothing overheats");

        var boom = Small(); boom.types = new[] { "hardcore" }; boom.risk = new RiskParams { boomPer = 1, boomCap = 1, boomLimit = 1 };
        var b1 = Go(boom); var b2 = Go(boom);
        Check(Stable(b1) == Stable(b2), "explosions replay from the seed");
        var heat = b1.GetProperty("configs")[0].GetProperty("overheat");
        Check(heat.GetProperty("booms").GetInt32() > 0, "explosions happen");
        Check(heat.GetProperty("keptAfterBoom").GetInt32() == 0, "an exploded Ignite scores 0 and leaves nothing");
        Check(heat.GetProperty("startersLost").GetInt32() == 0, "an explosion never takes a starter out of the run");
        Check(b1.GetProperty("configs").EnumerateArray().All(c => c.GetProperty("stuck").GetInt32() == 0), "no run gets stuck");

        try { Go(new Params { risk = new RiskParams { boomPer = 2 } }); Check(false, "a chance above 100% is refused"); } catch (ArgumentException) { Check(true, "a chance above 100% is refused"); }
        // ---- carrying the seed
        Risk.P = new RiskParams();
        Check(Math.Abs(Risk.Crack(1, 0) - .05) < 1e-9 && Math.Abs(Risk.Crack(4, 0) - .26) < 1e-9 && Risk.Crack(50, 0) == .60, "crack: 5%, 12%, 19%, 26%..., capped at 60%");
        Check(Math.Abs(Risk.Crack(1, 2) - .0375) < 1e-9 && Risk.Crack(50, 9) == .30, "unused trials cut the crack, by half at most");
        Check(Risk.RollsAfter(15) && !Risk.RollsAfter(14), "the crack rolls only after depths 5, 10, 15...");
        Risk.P = null;

        JsonElement Carry(Action<RiskParams> set) { var p = Small(); p.players = 10; p.types = new[] { "hardcore" }; p.profiles = new[] { 100 }; p.risk = new RiskParams { overheat = false }; set(p.risk); return Go(p).GetProperty("configs")[0].GetProperty("carry"); }
        double Of(JsonElement e, string name) => e.GetProperty(name).GetDouble();
        var now = Carry(r => r.plantAt = 0);
        Check(Of(now, "made") > 0 && Of(now, "cracked") == 0 && Of(now, "planted") == Of(now, "made"), "planting at once never loses a seed");
        var all = Carry(r => { r.plantAt = 1; r.crackA = 1; r.crackCap = 1; r.skillMax = 0; });
        Check(Of(all, "planted") == 0 && Of(all, "cracked") > 0, "a certain crack ends every carried run at its first roll");
        var safe = Carry(r => { r.plantAt = 1; r.crackA = 0; r.crackB = 0; });
        Check(Of(safe, "cracked") == 0 && safe.GetProperty("plantDepth").EnumerateArray().Select((n, d) => (n: n.GetInt32(), d)).All(x => x.n == 0 || x.d + 1 == 100), "no crack and never planting: only the last depth plants");
        var boomed = Carry(r => { r.plantAt = 0; r.overheat = true; r.boomPer = 1; r.boomCap = 1; r.boomLimit = 1; });
        Check(Of(boomed, "made") == Of(boomed, "planted"), "a later explosion does not take a seed already made");

        // one bench laid by hand: azoth in the middle, on a heated tile of a warm bench, makes the seed; moondust + glowmoss beside it react after
        var db = Simulation.Content();
        (RunState run, IgniteOutcome o, Journal journal) Lay(int depth, RiskParams risk)
        {
            Risk.P = risk;
            var journal = new Journal(); var run = new RunState(db, journal, 1, depth);
            var hand = (System.Collections.Generic.List<string>)typeof(RunState).GetField("hand", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(run);
            run.Rules.RiBonus[4] += 20; run.Rules.HeatPlus = 2;
            foreach (var (id, t) in new[] { ("azoth", 4), ("living_gold", 1), ("heaven_s_ash", 3), ("moondust", 7), ("glowmoss", 8) }) { hand.Insert(0, id); run.Place(0, t); }
            var o = run.Ignite(); Risk.P = null;
            return (run, o, journal);
        }
        var cool = Lay(5, new RiskParams { overheat = false });
        Check(cool.run.SeedHeld == "worldseed_flowing" && cool.run.SeedDepth == 5 && !cool.run.Hand.Any(db.IsUltimate), "a seed goes to its own slot, not the rack");
        Check(cool.run.Potency >= cool.run.Target && cool.run.CrackRolls == 1 && cool.run.PlantDepth == 0, "a seed made on the Ignite that clears depth 5 is carried and rolls once");
        var asked = Lay(5, new RiskParams { overheat = false, plantAt = .01 });
        Check(asked.run.CrackRolls == 0 && asked.run.PlantDepth == 5 && asked.run.Phase == RunPhase.Won, "a crack above the player's limit: planted, not rolled");
        var after = Lay(5, new RiskParams { heatOver = 10, boomPer = 1, boomCap = 1 });
        Check(after.o.Exploded && after.o.Events.Count(e => e.Result != null) == 2 && after.run.SeedHeld != null && after.run.Potency == 0, "a seed made before the explosion in the same Ignite is kept, the score is not");
        var self = Lay(5, new RiskParams { heatOver = 0, boomPer = 1, boomCap = 1 });
        Check(self.o.Exploded && self.run.SeedHeld == null && self.run.MadeSeed == null && self.journal.IsKnown(new[] { "azoth", "living_gold", "heaven_s_ash" }), "a seed whose own reaction explodes is not made, but its recipe is learnt");

        // ---- the sealed card
        Risk.P = new RiskParams();
        Check(Risk.SealedRarity("Common", 1, .5) == "Uncommon" && Risk.SealedRarity("Rare", 1, .5) == "Legendary" && Risk.SealedRarity("Legendary", 1, .5) == "Legendary", "the sealed card is one rarity up");
        Check(Risk.SealedRarity("Common", 10, .19) == "Legendary" && Risk.SealedRarity("Common", 90, .41) == "Uncommon", "+2% Legendary a depth, capped at 40%");
        Risk.P = null;

        JsonElement Sealed(int pct, Action<RiskParams> set) { var p = Small(); p.runs = 20; p.types = new[] { "hardcore" }; p.profiles = new[] { pct }; p.risk = new RiskParams { overheat = false, carry = false }; set(p.risk); return Go(p).GetProperty("configs")[0].GetProperty("sealedCard"); }
        Check(Of(Sealed(0, r => r.ash = 0), "offered") > 0, "a fresh profile is offered sealed cards without running out");
        Check(Of(Sealed(100, r => r.ash = 1), "taken") == 0, "nobody takes a card that is always ash");
        var six = Sealed(100, r => r.ash = .5);
        Check(Of(six, "offeredFull") > 0, "six catalysts held: the sealed card is still offered");
        Check(Of(six, "ashes") > 0 && Of(six, "lostToAsh") == 0, "ash never costs a held catalyst");

        // the odds told (and weighed by the bot) are the odds dealt
        Risk.P = new RiskParams { overheat = false };
        int flips = 0, ashes = 0, legends = 0; double told = 0;
        for (int i = 1; i <= 3000; i++)
        {
            var run = new RunState(db, new Journal(), i * 7919, 4);
            run.Cheat(DevCheat.ClearDepth); run.Place(0, 0); run.Place(0, 1); run.Ignite();
            if (!run.HasSealed) continue;
            var odds = run.SealedOdds();
            if (Math.Abs(odds.Sum(x => x.share) - 1) > 1e-9) { flips = -1; break; }
            told += odds.Where(x => x.card.rarity == "Legendary").Sum(x => x.share);
            var card = run.FlipSealed(); flips++;
            if (card == null) ashes++; else if (card.rarity == "Legendary") legends++;
        }
        Risk.P = null;
        Check(flips > 2500 && Math.Abs(ashes / (double)flips - .15) < .02 && Math.Abs(legends / (double)(flips - ashes) - told / flips) < .03,
            $"sealed cards come at the odds told ({legends / (double)(flips - ashes):0.000} legendary, told {told / flips:0.000}; ash {ashes / (double)flips:0.000})");

        // ---- the ending chapters
        Check(Chapters.Draws(1) == 1 && Chapters.Draws(14) == 1 && Chapters.Draws(15) == 2 && Chapters.Draws(60) == 5 && Chapters.Draws(100) == 5, "1 chapter before depth 15, 5 from depth 60");
        Check(Chapters.Draws(39, 40, 3) == 1 && Chapters.Draws(40, 40, 3) == 2 && Chapters.Draws(100, 40, 3) == 3, "the pace of chapters can be set");
        bool Odds(int depth, double rare, double legendary) { var o = Chapters.Odds(depth, 20); return Math.Abs(o.rare - rare) < 1e-9 && Math.Abs(o.legendary - legendary) < 1e-9; }
        Check(Odds(20, .20, 0) && Odds(30, .30, .10) && Odds(80, .60, .20), "chapter odds by depth");
        int[] At(int d) { var x = new int[100]; x[d - 1] = 1; return x; }
        Check(Chapters.WinsToAll(At(20), 20).All(n => n == 1000), "planted at 20 or above, the legendary chapter never comes");
        Check(Chapters.WinsToAll(At(30), 20).OrderBy(n => n).ElementAt(250) is > 8 and < 25, "about 15 wins at depth 30");

        try { Go(new Params { runs = 0 }); Check(false, "runs 0 is refused"); } catch (ArgumentException) { Check(true, "runs 0 is refused"); }
        return failed == 0 ? 0 : 1;
    }
}
