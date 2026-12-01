"""poof: the fizzle puff (a pair with no recipe). Old candle snuffed: a failed amber spark, then a ring of grey ash puffs
opens, lifts, thins and leaves one curl of smoke. 91x76, pivot (43,65), 49 frames at 30 fps, one-shot, side view.
Peak (the puff opening) is frame 3, light weight. Palette: tools/art painter.mjs ash + gold/orange ramps."""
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

NAME, W, H, PIVOT, FPS, N = "poof", 91, 76, (43, 65), 30, 49
PEAK, WEIGHT, SEED, GLOW, CONTACT_N = 3, "light", 1, "medium", 12

# 0..4 ash (shadow, body, light, warm pale, hot pale), 5..9 ember, 10 white
PAL = ["#3a3440", "#6c6572", "#a39ba0", "#d9d0c8", "#fff3d8", "#9a3414", "#e06a1c", "#ffa63a", "#f8d250", "#fff6b8", "#ffffff"]
LIGHT_RAMP = ["#3a1408", "#ff8a2a", "#ffd890", "#ffffff"]
C0 = (0.5, -20.5)  # where the puff sits above the pivot (the old sheet's centre)
X, Y = fl.grid(W, H, *PIVOT)
CV = SimpleNamespace(x=X, y=Y)
PEN = fl.Pen(*PIVOT)


def ease(t):
    return 1 - math.exp(-t)


def puffs(seed):
    r = np.random.default_rng(seed + 11)
    out = []
    for i in range(9):
        a = math.tau * (i + 0.3 * r.random()) / 9
        out.append(dict(a=a, D=r.uniform(9, 18), R=r.uniform(7, 10.5), up=r.uniform(0.3, 0.7), dl=r.uniform(0, 1.5)))
    return out


def embers(seed):
    r = np.random.default_rng(seed + 5)
    return [dict(a=math.tau * (i + r.random() * 0.6) / 7 - 0.3, v=r.uniform(2.6, 4.2), life=int(r.integers(7, 16))) for i in range(7)]


def render(f, seed=SEED, glow=GLOW):
    g = lt.GLOW[glow]
    m = fl.empty(W, H)
    L = lt.buffer(CV)
    cx, cy = C0
    # failed spark: a hot amber disc and a short cross, f0 to 4
    if f < 5:
        r = [3.0, 5.5, 7.5, 5.5, 3.0][f]
        d = np.hypot(X - cx, Y - cy)
        m[d < r] = 7
        m[d < r - 1.4] = 9
        m[d < r - 3] = 10
        if f < 4:
            for k in range(-int(r) - 3, int(r) + 4):
                if abs(k) > r:
                    PEN.put(m, cx + k, cy, 7 if abs(k) < r + 2 else 5)
                    PEN.put(m, cx, cy + k, 7 if abs(k) < r + 2 else 5)
    # ash puffs, back (small y) to front
    t = f - 1.0
    order = sorted(puffs(seed), key=lambda p: math.sin(p["a"]))
    core_r = 0.0 if f < 2 else 9.0 * min(1.0, ease((f - 1) / 2.0)) * (1 - 0.65 * float(np.clip((f - 12) / 30, 0, 1)) ** 1.4)
    items = [("core", None)] + [("p", p) for p in order]
    for kind, p in items:
        if kind == "core":
            if core_r < 1.5:
                continue
            px, py, r = cx, cy - 0.3 * max(0, f - 6) * 0.6, core_r
            brk = 0.35 * np.clip((f - 14) / 34, 0, 1)
        else:
            s = t - p["dl"]
            if s <= 0:
                continue
            gr = ease(s / 2.2)
            px = cx + math.cos(p["a"]) * p["D"] * gr * 1.2
            py = cy + math.sin(p["a"]) * p["D"] * gr * 0.9 - p["up"] * 26 * (1 - math.exp(-max(0, s - 2) / 16))
            sh = float(np.clip((f - 16) / 28, 0, 1))
            r = p["R"] * (0.4 + 0.6 * min(1, gr * 1.3)) * (1 - 1.0 * sh ** 1.2)
            brk = 0.35 * np.clip((f - 14) / 32, 0, 1)
        if r < 1.2:
            continue
        fk.puff(m, X, Y, px, py, r, (0, 1, 2) if (kind == "p" and py > cy + 1) else (1, 2, 3), brk=float(brk), seed=float(px) * 0.37, ph=0.0)
    # a warm rim on the lit top-left of the freshly opened puffs
    if 2 <= f <= 9:
        body = m >= 0
        top = np.zeros_like(body)
        top[1:, 1:] = body[1:, 1:] & ~body[:-1, 1:] & ~body[1:, :-1]
        m[top & ((m == 3) | (m == 2))] = 4
    # the snap: a thin ring and four short speed lines, f1 to 5
    if 1 <= f <= 5:
        d = np.hypot(X - cx, (Y - cy) / 0.85)
        rr = 8 + 5.0 * (f - 1)
        ring = (np.abs(d - rr) < 0.7) & (fk.bayer(m) < (0.9 - 0.16 * f))
        m[ring & (m < 0)] = 3
        for q in range(8):
            a = math.tau * (q + 0.5) / 8
            for k in range(int(rr * 0.55), int(rr * 0.55) + 4 + (q % 2) * 2):
                PEN.put(m, cx + math.cos(a) * k * 1.2, cy + math.sin(a) * k, 3 if f < 4 else 2)
    # embers
    for j, e in enumerate(embers(seed)):
        a = f
        if a >= e["life"]:
            continue
        dist = e["v"] * (1 - 0.82 ** (a + 1)) / (1 - 0.82)
        ex_, ey_ = cx + math.cos(e["a"]) * dist, cy + math.sin(e["a"]) * dist * 0.8 + 0.07 * a * a
        k = 1 - a / e["life"]
        PEN.put(m, ex_, ey_, 9 if k > 0.7 else 8 if k > 0.45 else 7 if k > 0.2 else 6)
        if k > 0.5:
            PEN.put(m, ex_ - math.cos(e["a"]), ey_ - math.sin(e["a"]) * 0.8, 6)
        lt.glow(L, CV, ex_, ey_, 5, 0.3 * k * lt.flicker(j, f, seed))
    # the last curl of smoke, f20 to the end: dots on a lazy S, rising and thinning
    if f >= 20:
        u = (f - 20) / 28
        n = int(11 * (1 - u ** 1.5)) + 2
        for k in range(n):
            yy = cy + 1 - k * 1.8 - 6 * u
            xx = cx + 3.2 * math.sin(k * 0.55 + f * 0.22) * (0.4 + k / 14)
            if (k + f) % 2 == 0 or k < 3:
                PEN.put(m, xx, yy, 1 if k % 3 else 2)
    # light: a dying coal in the middle of the cloud (the candle going out), and the spark's flash
    cool = math.exp(-f / 13.0) * float(np.clip((40 - f) / 12, 0, 1))
    lt.glow(L, CV, cx, cy - 2, 14, 0.62 * cool * g["core"][1] / 0.7)
    lt.glow(L, CV, cx, cy - 2, 14 * g["pool_r"], 0.62 * cool * g["pool_k"])
    if f < 7:
        k = [0.55, 0.7, 0.7, 0.55, 0.35, 0.2, 0.1][f]
        lt.glow(L, CV, cx, cy, 8, k * 0.9)
        lt.glow(L, CV, cx, cy, 8 * g["pool_r"], k * g["pool_k"])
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
