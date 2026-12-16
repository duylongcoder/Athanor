"""Renders every cue of cues.json to Athanor/Assets/Audio/Sfx/<id>.wav with the vendored beanfx kit (sfx.py).

    tools/sound/.venv/bin/python tools/sound/make_sfx.py        (python3 works too: it re-runs itself in the venv)

22,050 Hz mono 16-bit, each file normalised to the same peak (loudness lives in cues.json "volume"), seeded per cue id,
so a second run is byte-identical. Prints length, peak and the energy split per file: a bell (most energy above
500 Hz in a few long tones) and a drum (a pitched low thud, most energy under 300 Hz) are the two known misses of
the kit, so each is flagged for a listen.
"""
import json
import os
import re
import sys
import wave
import zlib
from pathlib import Path

HERE = Path(__file__).resolve().parent
try:
    import numpy as np
except ImportError:
    venv = HERE / ".venv" / "bin" / "python"
    if venv.exists() and Path(sys.executable).resolve() != venv.resolve():
        os.execv(str(venv), [str(venv)] + sys.argv)
    raise

sys.path.insert(0, str(HERE))
import sfx  # noqa: E402  (the vendored kit)

ROOT = HERE.parents[1]
OUT = ROOT / "Athanor/Assets/Audio/Sfx"
PEAK = 0.8       # -1.9 dBFS; the check wants <= -1 dBFS
OUT_RATE = 22050
KIT = ("hit", "whoosh", "charge", "tail", "boom", "hum", "fall")


def n_(s):
    return max(1, int(round(s * sfx.RATE)))


def hit_time(spec):
    """A time (s) tied to an effect sheet: the value at spec["path"] (meta.beanfx.act.hits[0].t) of its JSON, else the
    default. The default is also used while the JSON is still an old pixelfx one without meta.beanfx."""
    if not spec:
        return 0.0, "-"
    if spec.get("json") and (ROOT / spec["json"]).exists():
        try:
            node = json.loads((ROOT / spec["json"]).read_text())
            for part in re.findall(r"[^.\[\]]+", spec["path"]):
                node = node[int(part)] if part.isdigit() else node[part]
            return round(float(node), 4), "sheet " + spec["json"]  # 4 decimals: 1/30 and 0.0333 give the same clip
        except (KeyError, IndexError, TypeError):
            pass
    return float(spec["default"]), "default"


def val(v, hit, tail=0.0):
    """A number, or an expression with the names 'hit' and 'tail' (our own json, so eval with no builtins is fine)."""
    return float(eval(v, {"__builtins__": {}}, {"hit": hit, "tail": tail})) if isinstance(v, str) else float(v)


def custom(L, rng, dur):
    """tone and noise layers: small shapes the kit has no kind for (pings, drops, breath, creak, puffs)."""
    n = n_(dur)
    t = np.arange(n) / sfx.RATE
    if L["kind"] == "tone":
        x = sfx.osc(L["f0"], L["f1"], dur, L.get("wave", "sine"))
    else:
        x = sfx.noise(dur, rng)
        if L.get("hp"):
            x = sfx.highpass(x, L["hp"])
    if L.get("lp"):
        x = sfx.lowpass(x, L["lp"])
    if L.get("shape") == "sin2":
        x = x * np.sin(np.pi * np.arange(n) / n) ** 2
    else:
        x = x * sfx.env(n, L.get("attack", 0.005), L.get("decay", dur * 0.3))
    if L.get("am"):
        x = x * (1 - L["am"]["depth"] * (0.5 + 0.5 * np.sin(2 * np.pi * L["am"]["hz"] * t + rng.uniform(0, 6.28))))
    return x


def layer_audio(L, seed, index, recipe, hit, tail):
    """One layer, normalised to 1.0 peak and ready to place (rate, cut, gain applied; t is applied by the caller)."""
    dur = val(L.get("dur", 0.2), hit, tail)
    if dur <= 0.02 and L["kind"] != "hit":
        return None
    voice = L.get("voice", recipe.get("voice", "soft"))
    element = L.get("element", recipe.get("element"))
    if L["kind"] in KIT:
        lay = dict(kind=L["kind"], dur=dur, weight=L.get("weight"), t=0.0)
        x = sfx.render(lay, seed, voice, element, 1.0, index)
    else:
        x = custom(L, np.random.default_rng([seed, index, 99]), dur)
    if L.get("rate", 1) != 1:
        x = sfx.resample(x, L["rate"])
    if L.get("cut"):
        x = sfx.fade(x[:n_(L["cut"])], 6)
    m = np.abs(x).max()
    x = x / m if m > 0 else x
    return x * L.get("gain", sfx.GAIN.get(L["kind"], 1.0))


def render_cue(c):
    seed = zlib.crc32(c["id"].encode())
    hit, src = hit_time(c.get("hit"))
    tail, tsrc = hit_time(c.get("tail"))
    rec = c["recipe"]
    parts = []
    for i, L in enumerate(rec["layers"]):
        rep = L.get("repeat", {"n": 1, "every": 0, "jitter": 0, "gainVar": 0})
        rng = np.random.default_rng([seed, i, 7])
        for k in range(rep["n"]):
            x = layer_audio(L, seed + k, i, rec, hit, tail)
            if x is None:
                continue
            t = val(L.get("t", 0), hit, tail) + k * rep["every"] + rng.uniform(-1, 1) * rep["jitter"]
            parts.append((max(0.0, t), x * (1 - rep["gainVar"] * rng.uniform(0, 1))))
    mix = np.zeros(max(n_(t) + len(x) for t, x in parts))
    for t, x in parts:
        mix[n_(t) if t > 0 else 0:][:len(x)] += x[:len(mix) - (n_(t) if t > 0 else 0)]
    mix = sfx.fade(mix[:n_(c["length"])], 12)
    return mix, (hit, tail if c.get("tail") else None), src + (" + " + tsrc if c.get("tail") else "")


def to_wav_rate(x):
    """44.1 kHz floats to 22.05 kHz: a windowed-sinc low-pass at 9.5 kHz, then every second sample."""
    k = np.arange(-32, 33)
    h = np.sinc(2 * 9500 / sfx.RATE * k) * np.hamming(len(k))
    y = np.convolve(x, h / h.sum(), "same")[::2]
    return y * (PEAK / np.abs(y).max())


def write(path, x):
    q = np.round(np.clip(x, -1, 1) * 32767).astype("<i2")
    with wave.open(str(path), "wb") as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(OUT_RATE)
        f.writeframes(q.tobytes())
    return q


def report(x):
    """Length, peak, the share of energy under 300 Hz and over 500 Hz, and the bell/drum flags."""
    p = np.abs(np.fft.rfft(x, 1 << 17)) ** 2
    f = np.fft.rfftfreq(1 << 17, 1 / OUT_RATE)
    lo, hi = p[f < 300].sum() / p.sum(), p[f > 500].sum() / p.sum()
    q = p.copy()
    top = 0.0
    for _ in range(3):  # energy in the three strongest tones (+-25 Hz): high means a few pure tones
        i = int(q.argmax())
        m = (f > f[i] - 25) & (f < f[i] + 25)
        top += q[m].sum()
        q[m] = 0
    tonal = top / p.sum()
    a = np.abs(x)
    ring = (len(x) - np.nonzero(a > 0.05 * a.max())[0][0] - (a[::-1] <= 0.05 * a.max()).argmax()) / OUT_RATE
    attack = a.argmax() / OUT_RATE
    flags = ("BELL? " if hi >= 0.7 and tonal >= 0.5 and ring >= 0.4 else "") + ("DRUM?" if lo >= 0.6 and attack <= 0.04 else "")
    return len(x) / OUT_RATE, np.abs(x).max(), lo, hi, tonal, flags


def main():
    spec = json.loads((HERE / "cues.json").read_text())
    OUT.mkdir(parents=True, exist_ok=True)
    print(f"{'cue':18s} {'len s':>6s} {'peak dB':>8s} {'<300Hz':>7s} {'>500Hz':>7s} {'3 tones':>8s}  flags / hit time")
    for c in spec["cues"]:
        x, hit, src = render_cue(c)
        q = write(OUT / f"{c['id']}.wav", to_wav_rate(x))
        sec, pk, lo, hi, tonal, flags = report(q / 32767)
        extra = f"hit {hit[0]:.4f} s" + (f", tail {hit[1]:.4f} s" if hit[1] is not None else "") + f" ({src})" if c.get("hit") else ""
        print(f"{c['id']:18s} {sec:6.3f} {20 * np.log10(pk):8.2f} {lo:7.0%} {hi:7.0%} {tonal:8.0%}  {flags}{extra}")


if __name__ == "__main__":
    main()
