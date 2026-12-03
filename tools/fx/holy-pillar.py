"""holy-pillar: the discovery's column of light. A gold sigil lights on the floor, a column of pale gold light climbs out of it to
full height, holds and pulses, then is snuffed from the top down like a candle while motes lift away and the sigil dims to
embers. 192x230, pivot (96,204) at the sigil, 48 frames at 15 fps (3.2 s), one-shot, side view. Peak (the column at full height)
is frame 28 (1.87 s), heavy. Palette: tools/art painter.mjs gold + orange ramps, GLASS for the cold motes."""
import math
import sys
from pathlib import Path
from types import SimpleNamespace

import numpy as np

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE / "kit"))
import export as ex  # noqa: E402
import facing as fc  # noqa: E402
import fxkit as fk  # noqa: E402
import fxlib as fl  # noqa: E402
import light as lt  # noqa: E402
import pfx  # noqa: E402

NAME, W, H, PIVOT, FPS, N = "holy-pillar", 192, 230, (96, 204), 15, 48
N30 = 96  # the drawing runs at 30 fps; the sheet keeps every second frame (WebGL texture memory, same budget as the old sheet)
PEAK, WEIGHT, SEED, GLOW, CONTACT_N = 28, "heavy", 1, "medium", 10

# 0..4 gold (deep, dark, body, light, pale), 5 white, 6..7 orange, 8..10 cold glass (dark, body, pale)
PAL = ["#4a2a0e", "#8c5a14", "#d49a22", "#f8d250", "#fff6b8", "#ffffff", "#e06a1c", "#ffa63a", "#5a7890", "#9cc0d0", "#d8f0f4"]
LIGHT_RAMP = ["#4a2a0e", "#ffb84a", "#fff0c0", "#ffffff"]
CX, CY = 0.5, 3.5  # the sigil's centre (a pixel centre)
RX, RY = 36.0, 10.0
TOPMAX = 192.0
RISE0, FULL0, FULL1, GONE = 10, 52, 66, 88
X, Y = fl.grid(W, H, *PIVOT)
CV = SimpleNamespace(x=X, y=Y)
PEN = fl.Pen(*PIVOT)
HT = -Y  # height above the pivot


def height(f):
    """The column's top (px above the pivot) and its width scale."""
    if f < RISE0:
        return 0.0, 1.0
    if f < FULL0:
        e = (f - RISE0) / (FULL0 - RISE0)
        return TOPMAX * (1 - (1 - e) ** 3), 1.0
    if f < FULL1:
        return TOPMAX, 1.0 + 0.09 * math.sin((f - FULL0) * 0.8)
    c = min(1.0, (f - FULL1) / (GONE - FULL1))
    return TOPMAX * (1 - c ** 1.8), 1.0 - 0.75 * c


def motes(seed):
    r = np.random.default_rng(seed + 51)
    out = []
    for i in range(46):
        out.append(dict(x0=r.uniform(-11, 11), f0=int(r.integers(14, 72)), v=r.uniform(0.9, 2.1), sway=r.uniform(1.5, 5), ph=r.uniform(0, 6.3),
                        life=int(r.integers(26, 62)), cold=(i % 4 == 1), star=(i % 7 == 0)))
    for o in out:
        o["life"] = min(o["life"], 90 - o["f0"])
    out[5].update(f0=60, life=N30 - 1 - 60, v=0.35, x0=2.0, star=False, cold=False)  # the last mote stays to the final frame
    return out


def render(f, seed=SEED, glow=GLOW):
    return render30(2 * f, seed, glow)


def render30(f, seed=SEED, glow=GLOW):
    g = lt.GLOW[glow]
    m = fl.empty(W, H)
    L = lt.buffer(CV)
    top, ws = height(f)
    bright = 1.0 if f < 74 else max(0.0, 1 - (f - 74) / 16)
    # floor rings thrown out when the sigil lights and when the column reaches full height
    dn = np.hypot(X - CX, (Y - CY) * RX / RY)
    for f0, r0, span in ((RISE0, 12, 44), (FULL0, 30, 26)):
        s = f - f0
        if 0 <= s < 16:
            rr = r0 + span * (1 - math.exp(-s / 6.0))
            m[(np.abs(dn - rr) < 0.9) & (fk.bayer(m) < 1 - s / 16)] = 3 if s < 6 else 2
    # sigil: a gold ring drawn round in the first 14 frames, an inner dashed ring, twelve ticks, an ember at its heart
    sweep = min(1.0, (f + 1) / 14) * math.tau
    ang = np.arctan2((Y - CY) * RX / RY, X - CX) + math.pi
    tone = 4 if 12 <= f < 70 else 3 if f < 12 or f < 82 else 2 if f < 90 else 1
    keep = (ang <= sweep)
    if f >= 90:
        keep = keep & (fk.bayer(m) < 0.3)
    elif f >= 80:
        keep = keep & (fk.bayer(m) < 0.85)
    m[(np.abs(dn - RX) < 0.8) & keep] = tone
    m[(np.abs(dn - RX) < 1.6) & (np.abs(dn - RX) >= 0.8) & keep & (fk.bayer(m) < 0.45)] = 2 if f < 82 else 1
    m[(np.abs(dn - 23) < 0.6) & keep & (np.floor(ang * 12 / math.tau + 0.5) % 2 == 0)] = 3 if f < 82 else 1
    for q in range(12):
        a = math.tau * q / 12 + 0.26
        if a + 0.0 <= sweep + 0.26:
            for k in (RX + 3, RX + 4, RX + 5):
                PEN.put(m, CX + math.cos(a) * k, CY + math.sin(a) * k * RY / RX, tone if k < RX + 5 else 2)
    ec = np.hypot(X - CX, (Y - CY) * 1.6)
    if f < 92:
        m[ec < 2.6] = 3
        m[ec < 1.6] = 4
        m[ec < 0.9] = 5
    else:
        m[ec < 1.0] = 3
    # the column
    if top > 2:
        hw = ws * (1 + 0.55 * np.exp(-np.maximum(HT, 0) / 38))
        nz = fl.noise(X * 4.0, Y + f * 2.6, 13.0, 7)
        q = np.abs(X - CX) / np.maximum(hw * 10.5, 0.01) + 0.28 * (nz - 0.5)
        tip = np.sqrt(np.clip((top - HT) / 12.0, 0, 1)) if f < FULL0 else 1.0
        q = q / np.maximum(tip, 0.05) if f < FULL0 else q
        inb = (HT >= -1) & (HT <= top) & (q < 1.18)
        fade = fk.bayer(m) < np.clip((top - HT) / 26.0, 0, 1) if f >= FULL0 else np.ones_like(inb)
        col = np.full(m.shape, -1, np.int8)
        col[q < 1.18] = 1
        col[q < 1.0] = 2
        col[q < 0.7] = 3
        col[q < 0.5] = 4
        col[q < 0.24] = 5
        edge_d = (q >= 0.82) & (q < 1.0)
        col[edge_d & (fk.bayer(m) < 0.5)] = 1
        col[(q >= 1.0) & (q < 1.18) & (fk.bayer(m) > 0.22)] = -1
        sel = inb & fade & (col >= 0)
        m[sel] = col[sel]
        # a pale cap on the climbing head
        if f < FULL0:
            capm = (np.abs(HT - top) < 1.2) & (np.abs(X - CX) < 2.2 * ws)
            m[capm] = 5
        elif f < FULL1 + 4 and top > 150:
            px, py = PEN.sheet(0.0, -(top - 3))
            fk.twinkle(m, px, py, 5, 5, 4)
    # thin shafts either side of the column, standing up from the sigil while it burns
    if top > 60:
        for i, (sx, sh_, ph_) in enumerate(((-30, 90, 0.0), (-21, 130, 1.3), (-13, 70, 2.1), (14, 80, 0.7), (22, 125, 1.9), (31, 85, 2.8))):
            hh = min(top, sh_) * (0.85 + 0.15 * math.sin(f * 0.35 + ph_)) * min(1.0, ws + 0.1)
            on = (np.abs(X - (CX + sx * (0.7 + 0.3 * ws))) < 0.5) & (HT > 2) & (HT < hh) & (fk.bayer(m) < np.clip((hh - HT) / 40.0, 0, 1))
            m[on & (m < 0)] = 3 if (HT > hh * 0.5).any() and i % 2 else 2
    # motes
    for j, mo in enumerate(motes(seed)):
        age = f - mo["f0"]
        if age < 0 or age >= mo["life"]:
            continue
        y = -3 - mo["v"] * age * (1 + 0.004 * age)
        if -y > TOPMAX + 2:
            continue
        x = mo["x0"] + mo["sway"] * math.sin(mo["ph"] + age * 0.16)
        left = mo["life"] - age
        if left <= 6 and (f + j) % 2 and mo["life"] != N30 - 1 - 60:
            continue
        px, py = PEN.sheet(x, y)
        hot, mid = (10, 9) if mo["cold"] else (4, 3)
        if mo["star"] and left > 8:
            fk.twinkle(m, px, py, 2, hot, mid)
        else:
            fl.put(m, px, py, hot if left > 4 else mid)
            if left > 12 and age % 3:
                fl.put(m, px, py + 1, mid)
        lt.glow(L, CV, x, y, 5, 0.28 * min(1, left / 6) * lt.flicker(j, f, seed))
    # light: the column's axis and its head, a pool at the base, the sigil's ring
    ph = 1.0 + 0.1 * math.sin((f - FULL0) * 0.8) if FULL0 <= f < FULL1 else 1.0
    if top > 2:
        tl = min(top, 186.0)
        lt.glow_line(L, CV, (CX, 0), (CX, -tl), 8 * ws, 0.10 * ph * g["core"][1] / 0.7)
        lt.glow_line(L, CV, (CX, 0), (CX, -min(top, 176.0)), 14 * ws, 0.05 * ph)
        if f < FULL0:
            lt.glow(L, CV, CX, -tl, 10, 0.4)
        lt.glow(L, CV, CX, 1, 18, 0.2 * ph * min(1, top / 30))
    lt.glow_ring(L, CV, CX, CY, RX, 5, 0.16 * bright, RY / RX)
    lt.flash_at(L, CV, f, FULL0, CX, -2, 26, 0.35, 8)
    lt.flash_at(L, CV, f, RISE0 - 2, CX, 0, 22, 0.4, 8)
    lt.glow(L, CV, CX, CY, 6, 0.3 * bright)
    return pfx.paint(m, PAL), L


# ---- shared tail: tint the light, check, measure, export, preview (same in every Athanor fx draft) ----
OUT = HERE / "out"


def finish(col, L):
    li = pfx.tint(np.repeat(np.clip(L, 0, 1)[..., None], 3, -1), LIGHT_RAMP)
    return li, pfx.composite(col, li)


def build(seed=SEED, glow=GLOW):
    cols, lights, finals = [], [], []
    for f in range(N):
        col, L = render(f, seed, glow)
        li, fin = finish(col, L)
        cols.append(col), lights.append(li), finals.append(fin)
    return cols, lights, finals


def measure(cols, lights):
    """Cover (share of the colour box with light > 0.03) and mean light there, median over frames."""
    cov, mean = [], []
    for c, li in zip(cols, lights):
        ys, xs = np.nonzero(c[..., 3])
        if not len(ys):
            continue
        box = np.clip(li.max(axis=-1)[ys.min():ys.max() + 1, xs.min():xs.max() + 1], 0, 1)
        lit = box > 0.03
        cov.append(lit.mean())
        if lit.any():
            mean.append(box[lit].mean())
    return float(np.median(cov)), float(np.median(mean))


def px_counts(cols):
    return [int((c[..., 3] > 0).sum()) for c in cols]


if __name__ == "__main__":
    import json
    cols, lights, finals = build()
    problems = ex.check(finals, lights, loop=False, src=__file__)
    problems += ex.check_seeds(lambda f, sd: render(f, sd, GLOW)[0], N)
    hit = ex.hit(PEAK, FPS, weight=WEIGHT)
    problems += ex.check_act(ex.act([hit]), N, FPS)
    cover, mean = measure(cols, lights)
    g = lt.GLOW[GLOW]
    print(f"light measure ({GLOW}/clear): cover {cover * 100:.1f} % (clear 5-20 %), mean {mean:.3f} {g['mean']} ")
    meta = ex.write(OUT / "sheets", NAME, finals, FPS, PIVOT, False, light=lights, color=cols, hits=[hit],
                    extra=dict(fc.meta("side", W, H, PIVOT, 1), glow=GLOW))
    # FlipbookImporter reads meta.pixelfx.{pivot,loop}; keep that block so the importer works until it reads beanfx
    p = OUT / "sheets" / f"{NAME}.json"
    js = json.loads(p.read_text())
    js["meta"]["pixelfx"] = dict(id=f"athanor/{NAME}", name=NAME, fps=FPS, loop=False, frames=N,
                                 frameSize=[W, H], pivot=list(PIVOT), columns=js["meta"]["beanfx"]["columns"])
    p.write_text(json.dumps(js, indent=1))
    fc.check(js["meta"]["beanfx"])
    pfx.gif(finals, OUT / "preview.gif", FPS, scale=4)
    pfx.strip(finals[::max(1, N // 12)], OUT / "strip.png")
    pfx.contact(OUT / "contact.png", finals, FPS, n=CONTACT_N, scale=4)
    page = ex.page(OUT / "sheets" / f"{NAME}.json")
    pk = js["meta"]["beanfx"]["act"]["hits"][0]
    cnt = px_counts(cols)
    print(f"{NAME}: {N} frames @ {FPS} fps = {N / FPS:.2f} s; peak frame {pk['frame']} t {pk['t']} s; "
          f"colour px peak {max(cnt)} last {cnt[-1]} ({100 * cnt[-1] / max(cnt):.1f} %)")
    if page:
        print("page", page)
    print("problems:", len(problems))
    for q in problems:
        print(" ", q)
    sys.exit(1 if problems else 0)
