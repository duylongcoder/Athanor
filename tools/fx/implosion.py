"""implosion: the discovery burst. A dark void rimmed in cold glass contracts, cold glass streaks and grit pour into it, an amber
point burns in its middle and brightens, a held beat, then the pop: a white-gold flash, a ring of amber and a ring of glass
racing out, glass shards and embers thrown wide, glints that hang and wink out. 169x168, pivot (86,86), 51 frames at 30 fps,
one-shot. Peak (the pop after the contraction) is frame 30, heavy. Palette: tools/art painter.mjs gold/orange ramps and GLASS."""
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

NAME, W, H, PIVOT, FPS, N = "implosion", 169, 168, (86, 86), 30, 51
PEAK, WEIGHT, SEED, GLOW, CONTACT_N = 30, "heavy", 1, "medium", 10

# 0 void (darker than the ground), 12 hollow band inside the rim, 1..4 glass (dark, body, light, pale), 5 white, 6..9 gold (dark, body, light, pale), 10..11 orange
PAL = ["#04020a", "#3a5068", "#5a7890", "#9cc0d0", "#d8f0f4", "#ffffff", "#8c5a14", "#d49a22", "#f8d250", "#fff6b8", "#e06a1c", "#ffa63a", "#1e2838"]
LIGHT_RAMP = ["#3a2410", "#ffb040", "#fff0c0", "#ffffff"]
C0 = (0.5, 0.5)  # a pixel centre, so lines and rays stay solid
POP = 30  # the pop frame
X, Y = fl.grid(W, H, *PIVOT)
CV = SimpleNamespace(x=X, y=Y)
PEN = fl.Pen(*PIVOT)
R0, RMIN = 73.0, 3.0


def rim_r(f):
    """The void's radius: slow at first, then falling faster, flat at the held beat."""
    u = min(f, POP - 1) / (POP - 1)
    return RMIN + (R0 - RMIN) * (1 - u ** 2.2)


def streaks(seed):
    r = np.random.default_rng(seed + 21)
    return [dict(a=r.uniform(0, math.tau), born=int(r.integers(0, 26)), gap=r.uniform(4, 44), ln=int(r.integers(3, 11)),
                 v0=r.uniform(1.1, 1.8), acc=r.uniform(0.12, 0.22), grit=(i % 3 == 0)) for i in range(150)]


def shards(seed):
    r = np.random.default_rng(seed + 31)
    return [dict(a=math.tau * (i + 0.6 * r.random()) / 20, V=r.uniform(30, 56), tau=r.uniform(4, 7), life=int(r.integers(12, 22)),
                 ln=int(r.integers(3, 7)), glass=(i % 3 != 0), g=r.uniform(0.0, 0.01)) for i in range(20)]


def glints(seed):
    r = np.random.default_rng(seed + 41)
    out = [dict(a=math.tau * (i + 0.5 * r.random()) / 9, V=r.uniform(24, 60), tau=r.uniform(5, 8), life=int(r.integers(12, 20)),
                cold=(i % 2 == 0)) for i in range(9)]
    out[3]["life"] = N - 1 - POP  # one lasts to the last frame
    return out


def render(f, seed=SEED, glow=GLOW):
    g = lt.GLOW[glow]
    m = fl.empty(W, H)
    L = lt.buffer(CV)
    cx, cy = C0
    d = np.hypot(X - cx, Y - cy)
    if f < POP:
        Rr = rim_r(f)
        u = f / (POP - 1)
        # the void: a filled volume darker than the ground from frame 0, a hollow band inside a hot glass rim
        m[d < Rr - 1.0] = 0
        m[(d < Rr - 1.0) & (d >= Rr - 4.0)] = 12
        m[(d >= Rr - 2.0) & (d < Rr)] = 2
        m[(d >= Rr - 1.0) & (d < Rr)] = 3
        # the rim heats toward amber as the point burns brighter
        m[(d >= Rr - 2.0) & (d < Rr) & (fk.bayer(m) < 0.55 * u ** 1.2)] = 11
        m[(d >= Rr - 1.0) & (d < Rr) & (fk.bayer(m) < 0.3 * u ** 1.2)] = 9
        if Rr > 12:  # an inner ring pulled in with it
            r2 = Rr * 0.62
            m[(np.abs(d - r2) < 0.6) & (fk.bayer(m) < 0.5)] = 1
        # inflow: glass streaks and grit pouring in
        for j, s in enumerate(streaks(seed)):
            age = f - s["born"]
            if age < 0:
                continue
            born_r = min(rim_r(s["born"]) + s["gap"] - 18.0, 66.0)
            rho = born_r - (s["v0"] * age + s["acc"] * age * age) * 2.0
            if rho <= 5:
                continue
            ca, sa = math.cos(s["a"]), math.sin(s["a"])
            ln = 1 if s["grit"] else s["ln"] + int(age * 0.25)
            for k in range(ln):
                tone = 4 if k == 0 else 3 if k < ln * 0.6 else 2
                if s["grit"]:
                    tone = 3
                PEN.put(m, cx + ca * (rho + k), cy + sa * (rho + k), tone)
        # the amber point, from frame 0, small and dim, brightening as the inflow arrives
        cr = 1.6 + 3.0 * u ** 2 if f < POP - 2 else 2.0
        cd = np.hypot(X - cx, Y - cy)
        m[cd < cr + 0.6] = 11
        m[cd < cr] = 8
        m[cd < cr - 1.0] = 9
        if cr > 2.6:
            m[cd < cr - 1.8] = 5
        kcore = 0.12 + 0.6 * u ** 1.6
        if f >= POP - 2:
            kcore = 0.75
            for q in range(4):  # the crushed point gets a tiny cross
                for k in range(3, 7):
                    a = q * math.pi / 2
                    PEN.put(m, cx + math.cos(a) * k, cy + math.sin(a) * k, 8 if k < 5 else 6)
        lt.glow_ring(L, CV, cx, cy, Rr - 1, 6, 0.16 * (0.4 + u), 1.0)  # the rim catches the point's light
        lt.glow(L, CV, cx, cy, 7, kcore * g["core"][1] / 0.7)
        lt.glow(L, CV, cx, cy, 7 * g["pool_r"] + 4 * u * 3, kcore * g["pool_k"])
    else:
        s = f - POP
        # the pop: flash disc, long rays
        if s < 5:
            rd = [17, 13, 9.5, 6, 3.5][s]
            m[d < rd] = 8
            m[d < rd - 1.6] = 9
            m[d < rd - 3.4] = 5
            life = [1.0, 0.8, 0.55, 0.35, 0.2][s]
            for q in range(8):
                a = math.tau * q / 8
                Lr = (62 if q % 2 == 0 else 38) * life
                for k in range(int(rd) - 1, int(Lr)):
                    tt = k / max(Lr, 1)
                    if q % 2 == 1 and tt > 0.5 and k % 3 == 0:
                        continue
                    PEN.put(m, cx + math.cos(a) * k, cy + math.sin(a) * k, 5 if tt < 0.35 else 9 if tt < 0.6 else 8 if tt < 0.85 else 7)
        # rings: amber out front, glass behind
        r1 = 12 + 60 * (1 - math.exp(-s / 5.0))
        w1 = 1.1 if s > 4 else 1.6
        keep1 = float(np.clip(1.15 - s / 19, 0, 1))
        m[(np.abs(d - r1) < w1) & (fk.bayer(m) < keep1)] = 9 if s < 3 else 8 if s < 8 else 7 if s < 13 else 6
        if s >= 1:
            r2 = 7 + 50 * (1 - math.exp(-(s - 1) / 6.0))
            keep2 = float(np.clip(1.1 - (s - 1) / 17, 0, 1))
            m[(np.abs(d - r2) < 0.6) & (fk.bayer(m) < keep2 * 0.9)] = 4 if s < 6 else 3 if s < 12 else 2
        # shards: tapered dashes along the motion; glass and amber
        for j, sh in enumerate(shards(seed)):
            if s >= sh["life"]:
                continue
            dist = lambda t: 7 + sh["V"] * (1 - math.exp(-t / sh["tau"]))  # noqa: E731
            k = 1 - s / sh["life"]
            ca, sa = math.cos(sh["a"]), math.sin(sh["a"])
            fall = sh["g"] * s * s * 3
            n = max(1, int(sh["ln"] * (0.4 + 0.6 * k)))
            for u_ in range(n):
                dd = dist(s) - u_
                tone = (4 if u_ == 0 else 3 if u_ < n * 0.6 else 2) if sh["glass"] else (9 if u_ == 0 else 8 if u_ < n * 0.6 else 6)
                if k < 0.25 and sh["glass"]:
                    tone = 1
                PEN.put(m, cx + ca * dd, cy + sa * dd + fall, tone)
        # glints: crosses that hang then blink out
        for j, gl in enumerate(glints(seed)):
            if s < 1 or s >= gl["life"]:
                continue
            dist = 12 + gl["V"] * (1 - math.exp(-s / gl["tau"]))
            gx, gy = cx + math.cos(gl["a"]) * dist, cy + math.sin(gl["a"]) * dist + 0.01 * s * s
            left = gl["life"] - s
            keeper = gl["life"] == N - 1 - POP
            if left <= 6 and (f + j) % 2 and not keeper:
                continue
            px, py = PEN.sheet(gx, gy)
            hot, mid = (4, 3) if gl["cold"] else (9, 8)
            if left <= 3 or (keeper and left <= 8):
                fl.put(m, px, py, hot)
            else:
                fk.twinkle(m, px, py, 2 if left > 5 else 1, hot, mid)
            lt.glow(L, CV, gx, gy, 6, 0.3 * min(1, left / 5) * lt.flicker(j, f, seed))
        # light: the pop, heavy; a tight core and a wide pool that fall away over a dozen frames
        lt.flash_at(L, CV, f, POP, cx, cy, 24, 0.7, 9)
        lt.flash_at(L, CV, f, POP, cx, cy, 24 * g["pool_r"] * 1.15, 0.7 * g["pool_k"], 13)
        # the amber ring carries a little light with it
        if s < 14:
            lt.glow_ring(L, CV, cx, cy, r1, 6, 0.22 * (1 - s / 14))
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
