# PROTOTYPE ONLY. Copies Athanor/Assets/Scripts/Gameplay into ./gen/Gameplay and patches the copy:
#  - the WorldSeed reaction succeeds with a chance (Proto.SeedTakes); on a failed roll the run goes on and the inputs are spent
#  - Descent (DepthScale) counts at most Proto.DescentCap depths (20 = at most x6)
import os, shutil, sys
here = os.path.dirname(os.path.abspath(__file__)); repo = os.path.abspath(os.path.join(here, '../../../../..'))
dst = os.path.join(here, 'gen', 'Gameplay')
if os.path.isdir(dst): shutil.rmtree(dst)
shutil.copytree(os.path.join(repo, 'Athanor/Assets/Scripts/Gameplay'), dst)
def sub(path, old, new):
    p = os.path.join(dst, path); s = open(p).read(); assert old in s, (path, old); open(p, 'w').write(s.replace(old, new))
sub('RunState.cs', '''                if (db.IsUltimate(e.Result))
                {
                    madeUltimate = true;''', '''                if (db.IsUltimate(e.Result))
                {
                    if (!Proto.SeedTakes(Seed, Depth, TrialsLeft, db.FinalDepth)) { System.Threading.Interlocked.Increment(ref Proto.Failed); failedSeeds.Add(e.Result); continue; }
                    madeUltimate = true;''')
sub('RunState.cs', '            var made = new List<string>();', '            var made = new List<string>(); var failedSeeds = new List<string>();   // PROTOTYPE')
sub('RunState.cs', '            var dropped = new List<string>();', '            foreach (var f in failedSeeds) made.Remove(f);   // PROTOTYPE: a failed seed crumbles\n            var dropped = new List<string>();')
sub('Ignite.cs', 'case Effects.DepthScale: p *= 1 + c.amount * (ctx.Depth - 1); break;',
    'case Effects.DepthScale: p *= 1 + c.amount * System.Math.Min(ctx.Depth - 1, Proto.DescentCap); break;')
open(os.path.join(dst, 'Proto.cs'), 'w').write('''namespace Athanor.Gameplay {
  /// PROTOTYPE ONLY: a chance for the WorldSeed reaction, and a cap on Descent.
  public static class Proto {
    public static string Mode = "none"; public static double A = 1, B = 1; public static int DescentCap = 1000; public static int Failed; public static System.Collections.Concurrent.ConcurrentBag<(int seed, int depth)> Rolls = new System.Collections.Concurrent.ConcurrentBag<(int, int)>();
    /// pow: A at depth 1 rising to 100% at the last depth as x^B; flat: always A.
    public static bool SeedTakes(int seed, int depth, int trials, int final) {
      double x = (depth - 1) / (double)(final - 1);
      double p = Mode == "pow" ? A + (1 - A) * System.Math.Pow(x, B) : Mode == "flat" ? A : 1;
      uint h = (uint)(seed * 73856093) ^ (uint)(depth * 19349663) ^ (uint)(trials * 83492791);
      h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
      Rolls.Add((seed, depth));
      return (h % 10000) / 10000.0 < p;
    }
  }
}
''')
print('patched', dst)
