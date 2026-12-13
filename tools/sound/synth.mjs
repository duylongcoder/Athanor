// Music and beds (plan Task 7; SFX are tools/sound/make_sfx.py, D2). Reads tracks.json, writes
// Athanor/Assets/Audio/Music/<id>.wav and Ambience/<id>.wav: 16-bit mono, seeded (no Math.random), so a second run is
// byte-identical.  Run: node tools/sound/synth.mjs [id ...]
//
// Loops are made seamless by construction: every sustained tone and LFO has a whole number of cycles in the loop,
// events and filters wrap round the loop end (filters run two passes and keep the second), and the start is rotated
// (within "seam" seconds) to the quietest step so the first and last samples meet.
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";

const here = path.dirname(fileURLToPath(import.meta.url));
const audio = path.resolve(here, "../../Athanor/Assets/Audio");
const TAU = Math.PI * 2;

function mulberry32(a) {
  return () => {
    a |= 0; a = (a + 0x6d2b79f5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}
const hash = (s) => { let h = 2166136261; for (const c of s) h = Math.imul(h ^ c.charCodeAt(0), 16777619); return h >>> 0; };

/** One-pole low-pass; for a loop it runs the signal twice and keeps the second pass, so the wrap is continuous. */
function lowpass(x, fc, rate, loop) {
  const a = 1 - Math.exp((-TAU * fc) / rate), n = x.length, y = new Float64Array(n);
  let v = 0;
  for (let p = 0; p < (loop ? 2 : 1); p++) for (let i = 0; i < n; i++) { v += a * (x[i] - v); y[i] = v; }
  return y;
}
const highpass = (x, fc, rate, loop) => { const l = lowpass(x, fc, rate, loop); return x.map((v, i) => v - l[i]); };
const peakOf = (x) => { let m = 0; for (const v of x) { const a = Math.abs(v); if (a > m) m = a; } return m; };

/** Feedback echo; a loop wraps (the delay line is a circular buffer run twice). */
function echo(x, e, rate, loop) {
  const n = x.length, d = Math.round(e.time * rate), y = new Float64Array(n), line = new Float64Array(n);
  const a = 1 - Math.exp((-TAU * (e.lp || 3000)) / rate);
  let lpv = 0;
  for (let p = 0; p < (loop ? 2 : 1); p++)
    for (let i = 0; i < n; i++) {
      const back = loop ? line[(i - d + n * 4) % n] : i >= d ? line[i - d] : 0;
      lpv += a * (back - lpv);
      line[i] = x[i] + e.fb * lpv;
      y[i] = x[i] + e.mix * line[i];
    }
  return y;
}

/** Adds sample v at index i (wrapping in a loop, dropped past the end otherwise). */
function put(buf, i, v, loop) {
  if (loop) buf[((i % buf.length) + buf.length) % buf.length] += v;
  else if (i >= 0 && i < buf.length) buf[i] += v;
}

function lfoGain(l, t, T, extra = 0) {
  if (!l) return 1;
  return 1 - l.depth * (0.5 - 0.5 * Math.sin((TAU * l.cycles * t) / T + (l.phase || 0) + extra));
}

const WAVES = {
  sine: (p) => Math.sin(TAU * p),
  tri: (p) => 4 * Math.abs((p % 1) - 0.5) - 1,
  saw: (p) => 2 * (p % 1) - 1,
};

/** A struck note: glass (sine with a short bright partial), pluck (triangle, dry) or drop (a sine sweeping up, water). */
function note(buf, L, rate, loop) {
  const n0 = Math.round(L.t * rate), len = Math.round(Math.min((L.dur || L.decay * 6), buf.length / rate) * rate);
  const d = L.decay, voice = L.voice || "glass", f1 = L.f1 || L.f;
  let ph = 0;
  for (let k = 0; k < len; k++) {
    const t = k / rate, e = Math.min(1, t / 0.004) * Math.exp(-t / d);
    const f = voice === "drop" ? L.f + (f1 - L.f) * Math.min(1, t / 0.08) : L.f;
    ph += f / rate;
    let v;
    if (voice === "pluck") v = (WAVES.tri(ph) + 0.35 * Math.sin(TAU * 2 * ph) * Math.exp(-t / (d * 0.3))) * e;
    else if (voice === "drop") v = Math.sin(TAU * ph) * e;
    else v = (Math.sin(TAU * ph) + 0.28 * Math.sin(TAU * 2 * ph) * Math.exp(-t / (d * 0.5)) + 0.1 * Math.sin(TAU * 3.01 * ph) * Math.exp(-t / (d * 0.15))) * e;
    put(buf, n0 + k, L.amp * v, loop);
  }
}

/** A slow wooden creak: a low saw sweeping down, chopped by a fast amplitude wobble, over a swell. */
function creak(buf, L, rate, loop, rng) {
  const n0 = Math.round(L.t * rate), len = Math.round(L.dur * rate), raw = new Float64Array(len);
  let ph = 0;
  const am = L.am || 41, rp = rng() * TAU;
  for (let k = 0; k < len; k++) {
    const u = k / len, f = (L.f || 96) + ((L.f1 || 70) - (L.f || 96)) * u;
    ph += f / rate;
    raw[k] = WAVES.saw(ph) * (1 - 0.85 * (0.5 - 0.5 * Math.sin(TAU * am * (k / rate) + rp))) * Math.sin(Math.PI * u) ** 2;
  }
  const y = lowpass(raw, L.lp || 520, rate, false);
  for (let k = 0; k < len; k++) put(buf, n0 + k, L.amp * y[k], loop);
}

/** A tiny dry tick (wood settling). */
function tick(buf, L, rate, loop, rng) {
  const n0 = Math.round(L.t * rate), len = Math.round(0.03 * rate), raw = new Float64Array(len);
  for (let k = 0; k < len; k++) raw[k] = (rng() * 2 - 1) * Math.exp(-k / (0.004 * rate));
  const y = lowpass(raw, L.lp || 900, rate, false);
  for (let k = 0; k < len; k++) put(buf, n0 + k, L.amp * y[k], loop);
}

/** The piecewise-linear gain curve [[t, g], ...] of a one-shot, as multipliers. */
function curve(points, n, rate) {
  const g = new Float64Array(n);
  for (let i = 0; i < n; i++) {
    const t = i / rate;
    let j = 0;
    while (j < points.length - 1 && points[j + 1][0] <= t) j++;
    const a = points[j], b = points[Math.min(j + 1, points.length - 1)];
    g[i] = b[0] === a[0] ? b[1] : a[1] + (b[1] - a[1]) * Math.min(1, Math.max(0, (t - a[0]) / (b[0] - a[0])));
  }
  return g;
}

/**
 * Scales y to an RMS level (dBFS). Peaks past CEILING are turned down, not clipped: the gain is the least any sample within
 * 10 ms needs, averaged over the same window, so it moves smoothly and no peak gets through. A loop wraps round its end.
 */
const CEILING = 0.7; // -3.1 dBFS
function level(y, db, rate, loop) {
  const n = y.length, w = Math.round(rate * 0.01), at = (i) => (loop ? (i + n) % n : Math.max(0, Math.min(n - 1, i)));
  const rmsOf = (x) => Math.sqrt(x.reduce((a, v) => a + v * v, 0) / n), want = 10 ** (db / 20);
  let gain = want / rmsOf(y), out = y;
  for (let pass = 0; pass < 6; pass++) {
    const need = y.map((v) => Math.min(1, CEILING / (Math.abs(v * gain) || 1)));
    const least = need.map((_, i) => { let m = 1; for (let k = -w; k <= w; k++) m = Math.min(m, need[at(i + k)]); return m; });
    let sum = 0;
    for (let k = -w; k <= w; k++) sum += least[at(k)];
    out = y.map((v, i) => { const g = sum / (2 * w + 1); sum += least[at(i + w + 1)] - least[at(i - w)]; return v * gain * g; });
    gain *= want / rmsOf(out);
  }
  return out;
}

/** Renders one tracks.json entry to Float64 samples at its "rms" level. */
export function renderTrack(tr) {
  const rate = tr.rate, T = tr.length, n = Math.round(T * rate), loop = !!tr.loop;
  const rng = mulberry32(hash(tr.id) ^ (tr.seed || 0));
  const x = new Float64Array(n);
  const q = (f) => (loop ? Math.max(1, Math.round(f * T)) / T : f); // a loop holds whole cycles of every tone
  for (const L of tr.layers) {
    if (L.type === "tone") {
      const fs_ = [L.f, ...(L.detune ? [L.f + L.detune] : [])].map(q);
      const t0 = L.t0 ?? 0, t1 = L.t1 ?? T, fade = L.fade ?? 0;
      for (const f of fs_) {
        const phase = rng() * TAU;
        for (let i = 0; i < n; i++) {
          const t = i / rate;
          if (t < t0 || t > t1) continue;
          let g = lfoGain(L.lfo, t, T);
          if (fade) g *= Math.sin((Math.PI / 2) * Math.min(1, (t - t0) / fade, (t1 - t) / fade)) ** 2;
          let v = Math.sin(TAU * f * t + phase);
          for (const [m, a] of L.harm || []) v += a * Math.sin(TAU * q(f * m) * t + phase * m);
          x[i] += (L.amp * g * v) / fs_.length;
        }
      }
    } else if (L.type === "noise") {
      let y = new Float64Array(n);
      for (let i = 0; i < n; i++) y[i] = rng() * 2 - 1;
      if (L.hp) y = highpass(y, L.hp, rate, loop);
      y = lowpass(y, L.lp, rate, loop);
      let mod = null;
      if (L.mod) {
        mod = new Float64Array(n);
        for (let i = 0; i < n; i++) mod[i] = rng() * 2 - 1;
        mod = lowpass(mod, L.mod.lp, rate, loop);
        const m = peakOf(mod) || 1;
        for (let i = 0; i < n; i++) mod[i] /= m;
      }
      const m0 = peakOf(y) || 1;
      for (let i = 0; i < n; i++) {
        const t = i / rate;
        let g = lfoGain(L.lfo, t, T);
        if (mod) g *= 1 - L.mod.depth * (0.5 - 0.5 * mod[i]);
        x[i] += (L.amp * g * y[i]) / m0;
      }
    } else if (L.type === "note") note(x, L, rate, loop);
    else if (L.type === "seq") L.f.forEach((f, k) => note(x, { ...L, t: L.t + k * L.step, f, f1: undefined, voice: L.voice || "glass" }, rate, loop));
    else if (L.type === "creak") creak(x, L, rate, loop, rng);
    else if (L.type === "tick") tick(x, L, rate, loop, rng);
    else throw new Error(`${tr.id}: unknown layer type ${L.type}`);
  }
  let y = tr.echo ? echo(x, tr.echo, rate, loop) : x;
  if (tr.lp) y = lowpass(y, tr.lp, rate, loop);
  y = highpass(y, tr.hp || 25, rate, loop);
  if (!loop && tr.gains) { const g = curve(tr.gains, n, rate); y = y.map((v, i) => v * g[i]); }
  if (loop && tr.seam) { // rotate the start to the quietest step within "seam" seconds
    let best = 0, bs = Infinity;
    for (let k = 1; k < Math.min(n, Math.round(tr.seam * rate)); k++) { const s = Math.abs(y[k] - y[k - 1]); if (s < bs) { bs = s; best = k; } }
    y = Float64Array.from({ length: n }, (_, i) => y[(i + best) % n]);
  }
  return level(y, tr.rms, rate, loop);
}

export function wavBytes(x, rate) {
  const b = Buffer.alloc(44 + x.length * 2);
  b.write("RIFF", 0); b.writeUInt32LE(36 + x.length * 2, 4); b.write("WAVEfmt ", 8);
  b.writeUInt32LE(16, 16); b.writeUInt16LE(1, 20); b.writeUInt16LE(1, 22); b.writeUInt32LE(rate, 24);
  b.writeUInt32LE(rate * 2, 28); b.writeUInt16LE(2, 32); b.writeUInt16LE(16, 34);
  b.write("data", 36); b.writeUInt32LE(x.length * 2, 40);
  for (let i = 0; i < x.length; i++) b.writeInt16LE(Math.round(Math.max(-1, Math.min(1, x[i])) * 32767), 44 + i * 2);
  return b;
}

function main() {
  const spec = JSON.parse(fs.readFileSync(path.join(here, "tracks.json"), "utf8"));
  const only = process.argv.slice(2);
  for (const tr of spec.tracks) {
    if (only.length && !only.includes(tr.id)) continue;
    const dir = path.join(audio, tr.kind === "bed" ? "Ambience" : "Music");
    fs.mkdirSync(dir, { recursive: true });
    const x = renderTrack(tr);
    fs.writeFileSync(path.join(dir, `${tr.id}.wav`), wavBytes(x, tr.rate));
    console.log(`${tr.id.padEnd(14)} ${(x.length / tr.rate).toFixed(2)} s  ${tr.rate} Hz`);
  }
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) main();
