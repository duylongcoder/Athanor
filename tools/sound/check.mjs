// Sound checks (plan Task 2 step 1 and Task 7 step 2). Reads cues.json, tracks.json (when present) and the WAVs, and
// compares the ids with Sfx.cs / SoundPlan.cs when those exist. Exit 1 on any failure.  Run: node tools/sound/check.mjs
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, "../..");
const audio = path.join(root, "Athanor/Assets/Audio");
const support = path.join(root, "Athanor/Assets/Scripts/Game/Support");
const fails = [], notes = [];
const fail = (m) => fails.push(m);
const dB = (v) => (v > 0 ? 20 * Math.log10(v) : -Infinity);

function readWav(p) {
  const b = fs.readFileSync(p);
  if (b.toString("ascii", 0, 4) !== "RIFF" || b.toString("ascii", 8, 12) !== "WAVE") throw new Error("not a WAV");
  let o = 12, fmt = null, data = null;
  while (o + 8 <= b.length) {
    const id = b.toString("ascii", o, o + 4), n = b.readUInt32LE(o + 4);
    if (id === "fmt ") fmt = { ch: b.readUInt16LE(o + 10), rate: b.readUInt32LE(o + 12), bits: b.readUInt16LE(o + 22) };
    if (id === "data") data = b.subarray(o + 8, o + 8 + n);
    o += 8 + n + (n & 1);
  }
  if (!fmt || !data) throw new Error("no fmt/data chunk");
  const s = new Int16Array(data.length >> 1);
  for (let i = 0; i < s.length; i++) s[i] = data.readInt16LE(i * 2);
  return { ...fmt, s, bytes: b.length };
}

/** ids of the `const string` fields of one static class in a C# file, or null when the file is not there yet. */
function csIds(file, cls) {
  const p = path.join(support, file);
  if (!fs.existsSync(p)) return null;
  const t = fs.readFileSync(p, "utf8");
  const at = t.search(new RegExp(`static class ${cls}\\b`));
  if (at < 0) return null;
  const rest = t.slice(at), end = rest.slice(1).search(/\n\s*(public\s+)?(static|sealed)?\s*class\s/);
  const body = end < 0 ? rest : rest.slice(0, end + 1);
  // one statement may declare several constants: const string A = "a", B = "b";
  const named = {};
  for (const m of body.matchAll(/const\s+string\s+([^;]+);/g)) for (const x of m[1].matchAll(/(\w+)\s*=\s*"([^"]+)"/g)) named[x[1]] = x[2];
  // the class's `All` array is the list the game uses: resolve its names and string literals
  const all = body.match(/\bAll\s*=\s*(?:new\s+string\[\]\s*)?\{([^}]*)\}/);
  if (!all) return Object.values(named);
  return all[1].split(",").map((e) => e.trim()).filter(Boolean).map((e) => (e.startsWith('"') ? e.slice(1, -1) : named[e] ?? `?${e}`));
}

function sameIds(label, mine, theirs, file) {
  if (theirs === null) { notes.push(`${file} not found yet: ${label} id comparison skipped`); return; }
  const a = new Set(mine), b = new Set(theirs);
  for (const id of a) if (!b.has(id)) fail(`${label}: "${id}" is in the json but not in ${file}`);
  for (const id of b) if (!a.has(id)) fail(`${label}: "${id}" is in ${file} but not in the json`);
}

const PEAK_MAX = Math.round(32767 * 10 ** (-1 / 20)); // -1 dBFS
const rows = [];

/** Shared per-file rules. kind "cue" | "music" | "bed"; returns the decoded WAV or null. */
function checkFile(dir, e, kind) {
  const p = path.join(dir, `${e.id}.wav`);
  if (!fs.existsSync(p)) { fail(`${e.id}: ${path.relative(root, p)} is missing`); return null; }
  let w;
  try { w = readWav(p); } catch (x) { fail(`${e.id}: ${x.message}`); return null; }
  if (w.ch !== 1 || w.bits !== 16) fail(`${e.id}: must be 16-bit mono (is ${w.bits}-bit, ${w.ch} ch)`);
  if (w.rate !== e.rate) fail(`${e.id}: rate ${w.rate} Hz, expected ${e.rate}`);
  const sec = w.s.length / w.rate;
  let pk = 0, clip = 0;
  for (const v of w.s) { const a = Math.abs(v); if (a > pk) pk = a; if (a >= 32767) clip++; }
  const limit = kind === "cue" ? PEAK_MAX : Math.round(32767 * 10 ** (-3 / 20)); // music and beds keep -3 dBFS for the mix
  if (clip) fail(`${e.id}: ${clip} clipped samples`);
  if (pk > limit) fail(`${e.id}: peak ${dB(pk / 32767).toFixed(2)} dBFS above ${kind === "cue" ? -1 : -3} dBFS`);
  if (pk < 32767 * 10 ** (-30 / 20)) fail(`${e.id}: silent (peak ${dB(pk / 32767).toFixed(1)} dBFS)`);
  if (sec > e.length * 1.1 + 0.001) fail(`${e.id}: ${sec.toFixed(3)} s is longer than ${e.length} s + 10 %`);
  rows.push([e.id, kind, sec.toFixed(3), e.length, dB(pk / 32767).toFixed(2), w.bytes]);
  return w;
}

// An estimate: compressed KiB = WAV bytes / factor, the factor calibrated on the 2026-12-01 build (see _budget in the json).
function budget(label, bytes, kib, factor) {
  const cap = Math.round(kib * 1024 * factor);
  const ok = bytes <= cap;
  console.log(`${label}: ${bytes} B WAV, est. ${(bytes / factor / 1024).toFixed(1)} KiB vs ${kib} KiB budget (cap ${cap} B WAV at x${factor}, ${((bytes / cap) * 100).toFixed(0)} %)${ok ? "" : "  OVER"}`);
  if (!ok) fail(`${label}: ${bytes} B WAV is over the budget ${kib} KiB x ${factor} (${cap} B)`);
}

// ---- SFX (cues.json) ----------------------------------------------------------------------------------------
const cues = JSON.parse(fs.readFileSync(path.join(here, "cues.json"), "utf8"));
const ids = cues.cues.map((c) => c.id);
if (new Set(ids).size !== ids.length) fail("cues.json has duplicate ids");
let sfxBytes = 0;
for (const c of cues.cues) { const w = checkFile(path.join(audio, "Sfx"), { ...c, rate: cues.rate }, "cue"); if (w) sfxBytes += w.bytes; }
const sfxDir = path.join(audio, "Sfx");
if (fs.existsSync(sfxDir)) for (const f of fs.readdirSync(sfxDir)) if (f.endsWith(".wav") && !ids.includes(f.slice(0, -4))) fail(`Sfx/${f} is not in cues.json`);
sameIds("cues", ids, csIds("Sfx.cs", "Cue"), "Sfx.cs (Cue)");
budget("SFX", sfxBytes, cues.budgetKiB.sfx, cues.wavFactor.sfx);

// ---- music and beds (tracks.json, Task 7) -------------------------------------------------------------------
const tp = path.join(here, "tracks.json");
if (fs.existsSync(tp)) trackChecks(JSON.parse(fs.readFileSync(tp, "utf8")));
else notes.push("tracks.json not written yet: music and bed checks skipped");

function rms(s, a, b) { let t = 0; for (let i = a; i < b; i++) t += s[i] * s[i]; return Math.sqrt(t / Math.max(1, b - a)) / 32767; }

function trackChecks(t) {
  const all = t.tracks;
  const names = all.map((x) => x.id);
  if (new Set(names).size !== names.length) fail("tracks.json has duplicate ids");
  sameIds("tracks", names, csIds("SoundPlan.cs", "Track"), "SoundPlan.cs (Track)");
  const sum = { music: 0, bed: 0 }, bedRms = {};
  for (const e of all) {
    const dir = path.join(audio, e.kind === "bed" ? "Ambience" : "Music");
    const w = checkFile(dir, e, e.kind);
    if (!w) continue;
    sum[e.kind] += w.bytes;
    if (e.kind === "bed") bedRms[e.id] = rms(w.s, 0, w.s.length);
    const n = w.s.length, rate = w.rate;
    if (e.loop) {
      if (Math.abs(w.s[0] - w.s[n - 1]) / 32767 > 0.01) fail(`${e.id}: loop seam, first and last samples differ by ${(Math.abs(w.s[0] - w.s[n - 1]) / 32767).toFixed(4)} (max 0.01)`);
      const k = Math.min(Math.round(rate * 0.05), n >> 1);
      const a = rms(w.s, 0, k), b = rms(w.s, n - k, n), d = Math.abs(dB(a) - dB(b));
      if (d > 3) fail(`${e.id}: loop RMS of the first and last 50 ms differs by ${d.toFixed(2)} dB (max 3)`);
      // the true seam: the step across the join must be no bigger than the loudest step inside the loop
      const join = Math.abs(w.s[0] - w.s[n - 1]);
      let step = 0; for (let i = 1; i < n; i++) step = Math.max(step, Math.abs(w.s[i] - w.s[i - 1]));
      if (join > step) fail(`${e.id}: the loop join steps ${join}, more than any step inside (${step})`);
      if (Math.abs(n / rate - e.length) > 0.5 / rate) fail(`${e.id}: loop is ${n / rate} s, tracks.json says ${e.length} s`);
    } else if (Math.abs(n / rate - e.length) > e.length * 0.1) fail(`${e.id}: one-shot is ${(n / rate).toFixed(2)} s, stated ${e.length} s`);
  }
  const quiet = bedRms["amb.bed5"]; // plan: bed 5 is near silence, the quietest of the five
  for (const [id, r] of Object.entries(bedRms)) if (id !== "amb.bed5" && quiet >= r) fail(`amb.bed5 must be the quietest bed (RMS ${dB(quiet).toFixed(1)} dB vs ${id} ${dB(r).toFixed(1)} dB)`);
  for (const [kind, dir] of [["music", "Music"], ["bed", "Ambience"]]) {
    const d = path.join(audio, dir);
    if (fs.existsSync(d)) for (const f of fs.readdirSync(d)) if (f.endsWith(".wav") && !all.some((x) => x.kind === kind && `${x.id}.wav` === f)) fail(`${dir}/${f} is not in tracks.json`);
  }
  const mSec = all.filter((x) => x.kind === "music").reduce((a, x) => a + x.length, 0);
  const bSec = all.filter((x) => x.kind === "bed").reduce((a, x) => a + x.length, 0);
  console.log(`music ${mSec.toFixed(1)} s, beds ${bSec.toFixed(1)} s`);
  budget("Music", sum.music, t.budgetKiB.music, t.wavFactor.music);
  budget("Beds", sum.bed, t.budgetKiB.bed, t.wavFactor.bed);
  const est = (sfxBytes / cues.wavFactor.sfx + sum.music / t.wavFactor.music + sum.bed / t.wavFactor.bed) / 1024;
  console.log(`Estimated compressed total ${est.toFixed(1)} KiB vs ${t.totalKiB} KiB cap (2.4 MiB; estimate calibrated on the 2026-12-01 build)`);
  if (est > t.totalKiB) fail(`estimated compressed audio ${est.toFixed(1)} KiB exceeds ${t.totalKiB} KiB`);
}

for (const r of rows) console.log(`${r[0].padEnd(18)} ${r[1].padEnd(5)} ${r[2].padStart(7)} s (max ${String(r[3]).padStart(5)})  peak ${r[4].padStart(6)} dBFS  ${String(r[5]).padStart(8)} B`);
for (const n of notes) console.log(`NOTE ${n}`);
if (fails.length) { console.log(`\nFAIL (${fails.length})`); for (const f of fails) console.log(`  - ${f}`); process.exit(1); }
console.log(`\nPASS: ${rows.length} files`);
