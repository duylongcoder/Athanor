"""collect-burst: the react burst (a reaction goes off at the cauldron). A white-gold flash disc and a cross of rays, a thin ring
snapping out ahead of a softer one, shards and glints thrown wide that brake, hang and wink out. 78x88, pivot (36,81),
42 frames at 30 fps, one-shot, side view; centre 40 px above the pivot like the shipped sheet. Peak (the flash disc) is
frame 1, light weight. Palette: tools/art painter.mjs gold + orange ramps, cold glass for two glints."""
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

NAME, W, H, PIVOT, FPS, N = "collect-burst", 78, 88, (36, 81), 30, 42
PEAK, WEIGHT, SEED, GLOW, CONTACT_N = 1, "light", 1, "medium", 12

# 0..4 gold (deep, dark, body, light, pale), 5 white, 6..7 orange, 8..9 cold glass
PAL = ["#4a2a0e", "#8c5a14", "#d49a22", "#f8d250", "#fff6b8", "#ffffff", "#e06a1c", "#ffa63a", "#9cc0d0", "#d8f0f4"]
LIGHT_RAMP = ["#4a2a0e", "#ffb84a", "#fff0b0", "#ffffff"]
C0 = (0.5, -39.5)  # a pixel centre, so the cross rays stay solid
RMAX = 31.0
X, Y = fl.grid(W, H, *PIVOT)
CV = SimpleNamespace(x=X, y=Y)
PEN = fl.Pen(*PIVOT)


def shards(seed):
    r = np.random.default_rng(seed + 3)
    return [dict(a=math.tau * (i + 0.5 * r.random()) / 12, V=r.uniform(20, 29), tau=r.uniform(3.0, 4.5), life=int(r.integers(9, 20)),
                 n=int(r.integers(2, 5))) for i in range(12)]


def glints(seed):
    r = np.random.default_rng(seed + 9)
    out = []
    for i in range(10):
        out.append(dict(a=math.tau * (i + 0.6 * r.random()) / 10 + 0.2, V=r.uniform(14, RMAX - 3), tau=r.uniform(4, 7), curve=r.uniform(-0.35, 0.35),
                        f0=int(r.integers(1, 5)), life=int(r.integers(16, 36)), big=bool(i % 3 == 0), cold=(i in (2, 7))))
    out[4]["life"] = 41  # one stays to the last frame as a single pixel
    out[4]["big"] = False
    return out


def render(f, seed=SEED, glow=GLOW):
    g = lt.GLOW[glow]
    m = fl.empty(W, H)
    L = lt.buffer(CV)
    cx, cy = C0
    d = np.hypot(X - cx, Y - cy)
    # rings: a thin one snapping out ahead, a softer pale one behind
    if f >= 1:
        s = f - 1
        r1 = 6 + 25 * (1 - math.exp(-s / 2.3))
        keep = max(0.0, 1 - s / 14)
        m[(np.abs(d - r1) < 0.62) & (fk.bayer(m) < keep)] = 3 if s < 7 else 2
        if f >= 3:
            r2 = 4 + 17 * (1 - math.exp(-(f - 3) / 3.8))
            keep2 = max(0.0, 1 - (f - 3) / 12)
            m[(np.abs(d - r2) < 0.62) & (fk.bayer(m) < keep2 * 0.8)] = 4 if f < 8 else 1
    # rays: a cross and four short diagonals, tapering, shortening after the flash
    if 0 <= f <= 7:
        life = [0.35, 1.0, 0.85, 0.6, 0.42, 0.28, 0.18, 0.1][f]
        for q in range(8):
            a = math.tau * q / 8
            Lr = (25 if q % 2 == 0 else 13) * life
            for k in range(2, int(Lr) + 1):
                tt = k / max(Lr, 1)
                if q % 2 == 1 and k % 3 == 2 and tt > 0.6:
                    continue
                s_ = 5 if tt < 0.55 else 4 if tt < 0.8 else 3
                PEN.put(m, cx + math.cos(a) * k, cy + math.sin(a) * k, s_)
                if q % 2 == 0 and tt < 0.35 and f < 4:
                    PEN.put(m, cx + math.cos(a) * k - math.sin(a), cy + math.sin(a) * k + math.cos(a), 4)
    # flash disc: white core, gold rim, shrinking fast after f1
    rd = [1.6, 8.5, 6.5, 4.5, 3.0, 1.8][f] if f < 6 else 0.0
    if rd:
        m[d < rd] = 3
        m[d < rd - 1.2] = 4
        m[d < rd - 2.4] = 5
    # shards: tapered dashes along the motion, braking
    for j, sh in enumerate(shards(seed)):
        s = f - 1
        if s < 0 or s >= sh["life"]:
            continue
        dist = lambda t: sh["V"] * (1 - math.exp(-t / sh["tau"]))  # noqa: E731
        k = 1 - s / sh["life"]
        d1, d0 = dist(s) + 5, dist(s) + 5 - max(1, sh["n"] * (0.4 + k))
        ca, sa = math.cos(sh["a"]), math.sin(sh["a"])
        n = max(1, int(round(d1 - d0)))
        for u in range(n + 1):
            dd = d0 + (d1 - d0) * u / n
            PEN.put(m, cx + ca * dd, cy + sa * dd, 5 if (u == n and k > 0.5) else 4 if k > 0.55 else 3 if k > 0.25 else 2)
    # glints: curving paths that brake and hang, then blink out
    for j, gl in enumerate(glints(seed)):
        s = f - gl["f0"]
        if s < 0 or s >= gl["life"]:
            continue
        t = s
        dist = gl["V"] * (1 - math.exp(-t / gl["tau"]))
        a = gl["a"] + gl["curve"] * (1 - math.exp(-t / 6))
        gx, gy = cx + math.cos(a) * dist, cy + math.sin(a) * dist * 0.95 + 0.012 * s * s
        left = gl["life"] - s
        keeper = gl["life"] == 41
        blink = left > 6 or (f + j) % 2 == 0 or keeper
        if not blink:
            continue
        hot, mid = (9, 8) if gl["cold"] else (5, 3)
        size = 2 if (gl["big"] and left > 5) else 1
        px, py = PEN.sheet(gx, gy)
        if left <= 2 or (keeper and left <= 8):
            fl.put(m, px, py, hot)
        elif size == 1:
            for dx, dy in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
                fl.put(m, px + dx, py + dy, hot if dx == dy == 0 else mid)
        else:
            fk.twinkle(m, px, py, 2, hot, mid)
        lt.glow(L, CV, gx, gy, 5, 0.3 * min(1, left / 5) * lt.flicker(j, f, seed))
    # light: the flash, tight core and a pool, a few frames
    lt.flash_at(L, CV, f, 0, cx, cy, 10, 0.7 * g["core"][1] / 0.7 * 0.7, 3)
    lt.flash_at(L, CV, f, 1, cx, cy, 11, 0.7, 6)
    lt.flash_at(L, CV, f, 1, cx, cy, 11 * g["pool_r"] * 0.9, 0.7 * g["pool_k"], 9)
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
