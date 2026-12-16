using System; using System.IO; using System.Linq; using System.Text.Json; using System.Threading.Tasks; using System.Collections.Generic; using Athanor.Gameplay; using Athanor.Tests;
static class P {
  public static ContentData Load() {
    var d = JsonSerializer.Deserialize<ContentData>(File.ReadAllText(Environment.GetEnvironmentVariable("ATHANOR_SNAPSHOT") ?? "tools/content/snapshot.json"), new JsonSerializerOptions{IncludeFields=true});
    if (d.rarityWeights != null && d.rarityWeights.Length == 0) d.rarityWeights = null;
    return d;
  }
  // head: targets of depths 1..head.Length; then x g a depth up to 10; then x late
  public static int K = 10; public static double G2 = 0;
  static ContentDb Make(long[] head, double g, double late, bool seeds) {
    var d = Load(); var t = new List<int>(); double v = 0;
    for (int k = 1; k < d.depthNames.Length; k++) { v = k <= head.Length ? head[k-1] : v * (k <= K ? g : k <= 10 ? G2 : late); t.Add((int)Math.Min(v, int.MaxValue)); }
    d.depthTargets = t.ToArray();
    if (!seeds) { var full = new ContentDb(Load()); d.recipes = d.recipes.Where(r => !full.IsUltimate(r.result)).ToArray(); }
    return new ContentDb(d);
  }
  static string Pc(int k, int n) => (100.0 * k / n).ToString("0") + "%";
  static bool R10(RunState r) => r.Depth >= 10;
  static void Report(string name, long[] head, double g, double late, bool careers) {
    var db = Make(head, g, late, true);
    var t = string.Join("/", Enumerable.Range(1, 12).Select(k => db.TargetFor(k)));
    Console.WriteLine($"=== {name}: head {string.Join(",",head)} g={g} late={late}; targets 1..12 {t}");
    const int N = 200;
    var rnd = new RunState[N]; Parallel.For(0, N, i => rnd[i] = Sim.RandomPlay(db, i + 1, RunOptions.Full(Unlocks.Fresh(db))));
    Console.WriteLine($"  FREE    (random, fresh)  reach>=3 {Pc(rnd.Count(r=>r.Depth>=3),N)} >=5 {Pc(rnd.Count(r=>r.Depth>=5),N)} >=6 {Pc(rnd.Count(r=>r.Depth>=6),N)} >=7 {Pc(rnd.Count(r=>r.Depth>=7),N)} >=10 {Pc(rnd.Count(r=>r.Depth>=10),N)} avg {rnd.Average(r=>r.Depth):0.0}");
    foreach (var (label, un) in new (string, Func<Unlocks>)[]{("fresh", ()=>Unlocks.Fresh(db)), ("full", ()=>Unlocks.All(db))}) {
      var e = new RunState[N]; Parallel.For(0, N, i => e[i] = Sim.Autoplay(db, i + 1, RunOptions.Full(un())));
      var won = e.Where(r => r.Phase == RunPhase.Won).ToList();
      Console.WriteLine($"  EXPERT {label,-5} reach>=10 {Pc(e.Count(R10),N)} >=15 {Pc(e.Count(r=>r.Depth>=15),N)} >=20 {Pc(e.Count(r=>r.Depth>=20),N)} avg {e.Average(r=>r.Depth):0.0}; seed {Pc(won.Count,N)} (<10 {Pc(won.Count(r=>r.Depth<10),N)}, =10 {Pc(won.Count(r=>r.Depth==10),N)}, >10 {Pc(won.Count(r=>r.Depth>10),N)})");
    }
    if (!careers) return;
    const int PL = 60, RU = 30;
    var c = new Sim.Career[PL]; Parallel.For(0, PL, i => c[i] = Sim.Play(db, false, i + 1, RU));
    string Once(int n) => Pc(c.Count(x => x.Depth.Take(n).Any(d => d >= 10)), PL);
    string Rate(int lo, int hi) { var d = c.SelectMany(x => x.Depth.Skip(lo-1).Take(hi-lo+1)).ToList(); return $"avg {d.Average():0.0} r10 {Pc(d.Count(v=>v>=10), d.Count)}"; }
    var firsts = c.Select(x => x.Depth.FindIndex(d => d >= 10)).Where(k => k >= 0).Select(k => k + 1).OrderBy(k => k).ToList();
    Console.WriteLine($"  LEARNER (60 x 30) reached 10 once by run 10: {Once(10)}, 20: {Once(20)}, 30: {Once(30)}; first fastest {(firsts.Count>0?firsts[0]:0)} median {(firsts.Count>0?firsts[firsts.Count/2]:0)}");
    var early = c.SelectMany(x => x.Depth.Take(3)).ToList();
    Console.WriteLine($"          first reach 10 quartiles {(firsts.Count>3?firsts[firsts.Count/4]+"/"+firsts[firsts.Count/2]+"/"+firsts[firsts.Count*3/4]:"-")}, never {PL-firsts.Count}; runs 1-3 avg depth {early.Average():0.0}, >=6 {Pc(early.Count(v=>v>=6),early.Count)}, >=8 {Pc(early.Count(v=>v>=8),early.Count)}");
    Console.WriteLine($"          runs 1-10 {Rate(1,10)} | 11-20 {Rate(11,20)} | 21-30 {Rate(21,30)}; seed in {Pc(c.Sum(x=>x.Won.Count(w=>w)), PL*RU)} of runs");
  }
  static int Q(List<int> v, double q) { v.Sort(); return v.Count == 0 ? 0 : v[(int)Math.Min(v.Count - 1, q * v.Count)]; }
  static void Late(double g1, int k, double g2, double late, int N) {
    K = k; G2 = g2; var head = new long[]{300};
    var ns = Make(head, g1, late, false); var ws = Make(head, g1, late, true);
    int[] marks = {10,15,20,30,40,50,60,75,90,100};
    var line = $"late x{late}: d20 {ns.TargetFor(20)} d30 {ns.TargetFor(30)} d50 {ns.TargetFor(50)} d75 {ns.TargetFor(75)} d99 {ns.TargetFor(99)}";
    foreach (var (label, full) in new[]{("fresh", false), ("full", true)}) {
      var e = new RunState[N]; Parallel.For(0, N, i => e[i] = Sim.Autoplay(ns, i + 1, RunOptions.Full(full ? Unlocks.All(ns) : Unlocks.Fresh(ns))));
      var d = e.Select(r => r.Depth).ToList();
      var w = new RunState[N]; Parallel.For(0, N, i => w[i] = Sim.Autoplay(ws, i + 1, RunOptions.Full(full ? Unlocks.All(ws) : Unlocks.Fresh(ws))));
      var sd = w.Where(r => r.Phase == RunPhase.Won).Select(r => r.Depth).ToList();
      line += $"\n  {label,-5} NO SEED: median {Q(d.ToList(),0.5)}, reach " + string.Join(" ", marks.Select(m => m + ":" + Pc(e.Count(r => r.Depth >= m || r.Phase == RunPhase.Won), N)))
        + $" | WITH SEED: made {Pc(sd.Count,N)}, depth q25/50/75 {Q(sd.ToList(),0.25)}/{Q(sd.ToList(),0.5)}/{Q(sd.ToList(),0.75)}, by 10 {Pc(sd.Count(x=>x<=10),N)} by 20 {Pc(sd.Count(x=>x<=20),N)} by 50 {Pc(sd.Count(x=>x<=50),N)}";
    }
    Console.WriteLine(line);
  }
  static void Main(string[] a) {
    bool car = a.Contains("careers");
    if (a.Length > 0 && a[0] == "who") { K = 5; G2 = 1.55; var ns = Make(new long[]{300}, 1.65, double.Parse(a[1]), false); var e = new RunState[200];
      Parallel.For(0, 200, i => e[i] = Sim.Autoplay(ns, i + 1, RunOptions.Full(Unlocks.All(ns))));
      var deep = e.Where(r => r.Depth >= 30).ToList(); var shallow = e.Where(r => r.Depth < 30).ToList();
      string Held(List<RunState> rs) => string.Join(", ", rs.SelectMany(r => r.Catalysts.Select(c => c.id)).GroupBy(x => x).OrderByDescending(g => g.Count()).Take(10).Select(g => g.Key + " " + Pc(g.Count(), Math.Max(1, rs.Count))));
      Console.WriteLine($"deep (>=30) {deep.Count}: {Held(deep)}"); Console.WriteLine($"shallow {shallow.Count}: {Held(shallow)}"); return; }
    if (a.Length > 0 && a[0] == "late") { Late(1.65, 5, 1.55, double.Parse(a[1]), 200); return; }
    if (a.Length > 0 && a[0] == "two") { K = int.Parse(a[3]); G2 = double.Parse(a[4]); Report("two", a[1].Split(',').Select(long.Parse).ToArray(), double.Parse(a[2]), double.Parse(a[5]), car); return; }
    if (a.Length > 0 && a[0] == "one") { Report("custom", a[1].Split(',').Select(long.Parse).ToArray(), double.Parse(a[2]), double.Parse(a[3]), car); return; }
    if (a.Length > 0 && a[0] == "parity") { var db0 = new ContentDb(Load());
      Console.WriteLine(Sim.Line(db0, "fresh", s => new RunOptions{Unlocks=Unlocks.Fresh(db0), PouchMode=2}, 200));
      Console.WriteLine(Sim.Line(db0, "full +a+e", s => new RunOptions{Unlocks=Unlocks.All(db0), Aspects=true, Events=true, PouchMode=2}, 200)); return; }
    Report("current", new long[]{300,1500,7500,37500}, 1.05, 1.05, false);
  }
}
