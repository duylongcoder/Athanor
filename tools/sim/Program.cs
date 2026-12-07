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
        File.WriteAllText(html, Page(result));
        File.WriteAllText(Path.ChangeExtension(html, ".json"), JsonSerializer.Serialize(result));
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
        try { Go(new Params { runs = 0 }); Check(false, "runs 0 is refused"); } catch (ArgumentException) { Check(true, "runs 0 is refused"); }
        return failed == 0 ? 0 : 1;
    }
}
