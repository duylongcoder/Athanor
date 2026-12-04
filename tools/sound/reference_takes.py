"""The owner's six approved test cues (2026-11-30): the reference for the vibe of make_sfx.py. Writes tools/sound/out/ (gitignored)."""
import sys
from pathlib import Path

import numpy as np

sys.path.insert(0, str(Path(__file__).parent))  # the vendored sfx.py
import sfx

OUT = Path(__file__).parent / "out"
OUT.mkdir(exist_ok=True)  # gitignored
FPS = 30


def js(frames, loop=False):
    return {"meta": {"beanfx": {"fps": FPS, "frames": frames, "loop": loop, "glow": "medium"}}}


def hit(t, w, **k):
    return dict(kind="hit", t=t, weight=w, dur=sfx.WEIGHT_SOUND[w]["dur"], **k)


def span(kind, t, dur, **k):
    return dict(kind=kind, t=t, dur=dur, **k)


# name: (frames, voice, element, layers)
TAKES = {
    "place_tile_retro": (8, "retro", None, [hit(0, "light")]),
    "place_tile_soft": (8, "soft", None, [hit(0, "light")]),
    "ignite_retro_fire": (36, "retro", "fire", [span("charge", 0, 0.6), hit(0.6, "heavy")]),
    "chain_arcane_retro": (40, "retro", "arcane", [hit(0, "light"), hit(0.12, "light"), hit(0.24, "heavy"),
                                                   span("tail", 0.3, 0.9)]),
    "ingot_clink_real": (12, "real", "metal", [hit(0, "light")]),
    "athanor_hum_loop": (60, "soft", "fire", [span("hum", 0, 2.0)]),
}

for name, (frames, voice, el, ls) in TAKES.items():
    x, _ = sfx.track(js(frames, loop=name.endswith("loop")), seed=1, voice=voice, element=el, layers_=ls)
    sfx.save(OUT / f"{name}.wav", x)
    # rule out the two known misses (SKILL.md): bell = energy mostly above 500 Hz; drum = mostly under 300 Hz
    p = np.abs(np.fft.rfft(x)) ** 2
    f = np.fft.rfftfreq(len(x), 1 / sfx.RATE)
    lo, hi = p[f < 300].sum() / p.sum(), p[f > 500].sum() / p.sum()
    print(f"{name:22s} {len(x) / sfx.RATE:4.2f}s  peak {np.abs(x).max():.2f}  <300Hz {lo:4.0%}  >500Hz {hi:4.0%}")
