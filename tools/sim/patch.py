"""Copies the game rules into obj/rules and adds the two what-if knobs the game itself does not have (PLAN-R3 § 12):
a chance for the WorldSeed reaction, and a cap on Descent. Both are off by default, so a default run plays like the game.
The game's own files are never changed. Run by sim.csproj before every build."""
import shutil
from pathlib import Path

HERE = Path(__file__).resolve().parent
SRC = HERE.parents[1] / "Athanor/Assets/Scripts/Gameplay"
DST = HERE / "obj/rules"


def sub(name, old, new):
    path = DST / name
    text = path.read_text(encoding="utf-8")
    # the game code moved under the patch: fail the build rather than simulate something else
    assert text.count(old) == 1, f"patch.py: expected exactly one `{old.strip()[:60]}` in {name}"
    path.write_text(text.replace(old, new), encoding="utf-8")


shutil.rmtree(DST, ignore_errors=True)
DST.mkdir(parents=True)
for f in SRC.glob("*.cs"):
    shutil.copy(f, DST / f.name)

sub("RunState.cs", """                if (db.IsUltimate(e.Result))
                {
                    madeUltimate = true;""", """                if (db.IsUltimate(e.Result))
                {
                    if (!WhatIf.SeedTakes(Seed, Depth, TrialsLeft, db.FinalDepth)) { failedSeeds.Add(e.Result); continue; }
                    madeUltimate = true;""")
sub("RunState.cs", "            var made = new List<string>();\n",
    "            var made = new List<string>(); var failedSeeds = new List<string>();\n")
sub("RunState.cs", "            var dropped = new List<string>();\n",
    "            foreach (var f in failedSeeds) made.Remove(f);   // a failed seed crumbles\n            var dropped = new List<string>();\n")
sub("Ignite.cs", "case Effects.DepthScale: p *= 1 + c.amount * (ctx.Depth - 1); break;",
    "case Effects.DepthScale: p *= 1 + c.amount * System.Math.Min(ctx.Depth - 1, WhatIf.DescentSteps); break;")

(DST / "WhatIf.cs").write_text("""namespace Athanor.Gameplay
{
    public static class WhatIf
    {
        public static bool Chance;
        public static double A = 0.02, B = 3;
        public static int DescentSteps = int.MaxValue;

        /// <summary>A at depth 1 rising to 100% at the last depth as x^B; the roll comes from the run's seed, so a run replays.</summary>
        public static bool SeedTakes(int seed, int depth, int trials, int final)
        {
            if (!Chance) return true;
            double p = A + (1 - A) * System.Math.Pow((depth - 1) / (double)(final - 1), B);
            uint h = (uint)(seed * 73856093) ^ (uint)(depth * 19349663) ^ (uint)(trials * 83492791);
            h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
            return h % 10000 / 10000.0 < p;
        }
    }
}
""", encoding="utf-8")
