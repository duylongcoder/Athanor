#!/usr/bin/env node
// Writes only the six NEW intro comic frames (Background/intro_*.png, 640x240) and an optional 2x contact sheet; no layout.json, no other PNG.
//   node tools/art/export-intro.mjs [contactSheetPath]
// Deterministic: every texture comes from hsh() with fixed seeds. Palette: painter.mjs ramps only (dark, stone, ash, wood, bone, red, gold, orange).
import { writeFileSync, mkdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Canvas, Spr, R, INK, hsh, mixc } from './painter.mjs';
const here = dirname(fileURLToPath(import.meta.url)), art = join(here, '../../Athanor/Assets/Art');
export const FW = 640, FH = 240;                       // upper two thirds of the 640x360 canvas; the band below is for the text
const clamp = (v, a = 0, b = 1) => Math.max(a, Math.min(b, v));
const B4 = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5], bay = (x, y) => (B4[(y & 3) * 4 + (x & 3)] + 0.5) / 16;
const vn = (x, y, sd, sc) => {                         // smooth value noise, cell size sc
  const gx = x / sc, gy = y / sc, xi = Math.floor(gx), yi = Math.floor(gy), fx = gx - xi, fy = gy - yi, sx = fx * fx * (3 - 2 * fx), sy = fy * fy * (3 - 2 * fy);
  const a = hsh(xi, yi, sd), b = hsh(xi + 1, yi, sd), c = hsh(xi, yi + 1, sd), d = hsh(xi + 1, yi + 1, sd);
  return (a * (1 - sx) + b * sx) * (1 - sy) + (c * (1 - sx) + d * sx) * sy;
};
/** Blend what is already painted toward col by a(x,y) in 0..1, in 4 ordered-dither steps (the project's Bayer look). */
function tone(s, f, col, x0 = 0, y0 = 0, x1 = s.w, y1 = s.h) {
  for (let y = Math.max(0, Math.floor(y0)); y < Math.min(s.h, y1); y++) for (let x = Math.max(0, Math.floor(x0)); x < Math.min(s.w, x1); x++) {
    const a = f(x, y); if (a <= 0) continue; const q = Math.floor(clamp(a) * 4 + bay(x, y)) / 4, c = s.get(x, y);
    if (q > 0 && c) s.px(x, y, mixc(c, col, Math.min(1, q)));
  }
}
const pool = (s, cx, cy, rx, ry, col, k = 1) => tone(s, (x, y) => { const d = Math.hypot((x - cx) / rx, (y - cy) / ry); return d >= 1 ? 0 : (1 - d) ** 1.4 * k; }, col, cx - rx, cy - ry, cx + rx + 1, cy + ry + 1);
/** Dithered rock: ramp indices lo..lo+2 from two octaves of noise. */
function rock(s, x0, y0, x1, y1, ramp, lo, sd, sc = 9, test) {
  for (let y = y0; y < y1; y++) for (let x = x0; x < x1; x++) {
    if (test && !test(x, y)) continue;
    const v = vn(x, y, sd, sc) * 0.62 + vn(x, y, sd + 5, sc / 3) * 0.38, i = clamp(Math.floor(v * 3 + (bay(x, y) - 0.5) * 0.8), 0, 2);
    s.px(x, y, hsh(x, y, sd + 9) > 0.965 ? ramp[Math.min(4, lo + 3)] : ramp[lo + i]);
  }
}
const blit = (dst, src, x, y) => { for (let j = 0; j < src.h; j++) for (let i = 0; i < src.w; i++) { const c = src.get(i, j); if (c) dst.px(x + i, y + j, c); } };
const ease = (u) => 1 - (1 - u) ** 1.8;
/** Stair rows: n bands from the near edge (y 240) to the far end, near ones tall. Returns y of each edge. */
const stairY = (n, far) => Array.from({ length: n + 1 }, (_, k) => FH - (FH - far) * ease(k / n));

/* ---- a Keeper: a faceless silhouette. kind: satchel | bench | book | none; back view or front; light from the side (+1 right, -1 left). ---- */
function keeper(h, kind, side = 1, o = {}) {
  const w = Math.ceil(h * 0.95), s = new Spr(w, h + 2), cx = w / 2, K = R.dark[0];
  const u = h / 40;                                    // everything is drawn for 40 px and scaled
  const hy = h * 0.14;                                 // hood centre
  s.poly([[cx - 7 * u, h], [cx - 5.5 * u, 15 * u], [cx - 2 * u, 8 * u], [cx + 2 * u, 8 * u], [cx + 5.5 * u, 15 * u], [cx + 7 * u, h]], K);               // cloak
  s.ell(cx, hy + 3 * u, 4.6 * u, 4.8 * u, K);          // hood
  s.ell(cx, 13 * u, 6.4 * u, 3.4 * u, K);              // shoulders
  s.rect(Math.round(cx - 6 * u), h - 1, Math.round(12 * u), 2, K);
  if (kind === 'satchel') {
    s.line(cx - 5 * u, 13 * u, cx + 6 * u, 26 * u, R.wood[1]); s.line(cx - 4 * u, 13 * u, cx + 7 * u, 26 * u, R.wood[1]);
    s.rect(Math.round(cx + 4 * u), Math.round(24 * u), Math.max(3, Math.round(7 * u)), Math.max(3, Math.round(7 * u)), R.wood[2]);
    s.rect(Math.round(cx + 4 * u), Math.round(24 * u), Math.max(3, Math.round(7 * u)), Math.max(1, Math.round(2 * u)), R.wood[3]);
  } else if (kind === 'bench') {                       // folded bench strapped on the back: slab with two legs
    const bx = Math.round(cx - 5 * u), by = Math.round(10 * u), bw = Math.round(10 * u), bh = Math.round(17 * u);
    s.rect(bx, by, bw, bh, R.wood[1]); s.rect(bx, by, bw, Math.max(1, Math.round(2 * u)), R.wood[3]); s.rect(bx + 1, by + bh - 1, 2, Math.round(7 * u), R.wood[2]); s.rect(bx + bw - 3, by + bh - 1, 2, Math.round(7 * u), R.wood[2]);
    s.rect(bx + Math.round(bw / 2), by + 1, 1, bh, R.wood[2]);
  } else if (kind === 'book') {                        // the Book under the arm: dark red cover, gold edge, an arm line across
    s.poly([[cx - 9 * u, 18 * u], [cx - 3 * u, 17 * u], [cx - 2 * u, 28 * u], [cx - 8 * u, 29.5 * u]], R.red[1]);
    s.line(cx - 9 * u, 18 * u, cx - 8 * u, 29 * u, R.gold[2]); s.line(cx - 3 * u, 17 * u, cx - 2 * u, 28 * u, R.bone[2]);
    s.line(cx - 6 * u, 13 * u, cx - 3 * u, 19 * u, K);
  }
  if (o.lantern) { s.line(cx + 7 * u, 22 * u, cx + 9 * u, 26 * u, K); s.rect(Math.round(cx + 8 * u), Math.round(26 * u), Math.max(3, Math.round(3 * u)), Math.max(4, Math.round(4 * u)), R.gold[3]); s.px(Math.round(cx + 9 * u), Math.round(27 * u), R.gold[4]); }
  // rim: the cloak edge that faces the light
  const add = [];
  for (let y = 0; y < s.h; y++) for (let x = 0; x < s.w; x++) if (s.get(x, y) === K && !s.get(x - side, y)) add.push([x, y]);
  for (const [x, y] of add) s.px(x, y, R.dark[3]);
  return s;
}

/* ---- 2. intro_grown: a cross-section of the cellar, rooms stacked and uneven, joined by shafts, thick roots, no tool marks ---- */
export function grown() {
  const s = new Spr(FW, FH);
  rock(s, 0, 0, FW, FH, R.stone, 0, 11, 11);
  const rooms = [[320, 52, 100, 20, 0.2], [185, 100, 105, 22, 1.1], [455, 106, 95, 22, 2.3], [312, 158, 135, 26, 0.7], [110, 208, 76, 18, 1.9], [505, 200, 95, 20, 2.8]];
  const mask = new Uint8Array(FW * FH), at = (x, y) => (x < 0 || y < 0 || x >= FW || y >= FH ? 0 : mask[y * FW + x]);
  const inside = (x, y, [cx, cy, rx, ry, ph]) => { const a = Math.atan2((y - cy) / ry, (x - cx) / rx), r = 1 + 0.16 * Math.sin(3 * a + ph) + 0.1 * Math.sin(5 * a + ph * 2) + 0.06 * Math.sin(9 * a + ph); return Math.hypot((x - cx) / rx, (y - cy) / ry) < r * (y > cy ? 0.9 : 1); };
  for (const rm of rooms) { const [cx, cy, rx, ry] = rm; for (let y = Math.max(0, cy - ry * 1.4 | 0); y < Math.min(FH, cy + ry * 1.4); y++) for (let x = Math.max(0, cx - rx * 1.4 | 0); x < Math.min(FW, cx + rx * 1.4); x++) if (inside(x, y, rm)) mask[y * FW + x] = 1; }
  const shaft = (x0, y0, x1, y1, w = 4.5) => { for (let i = 0; i <= 80; i++) { const q = i / 80, x = x0 + (x1 - x0) * q + 7 * Math.sin(q * 5 + x0 * 0.1) * Math.sin(q * Math.PI), y = y0 + (y1 - y0) * q, r = w + 1.3 * Math.sin(q * 9 + y0); for (let yy = Math.floor(y - r); yy <= y + r; yy++) for (let xx = Math.floor(x - r); xx <= x + r; xx++) if (xx >= 0 && yy >= 0 && xx < FW && yy < FH && Math.hypot(xx - x, yy - y) <= r) mask[yy * FW + xx] = 1; } };
  shaft(320, 14, 320, 40, 5); shaft(300, 66, 205, 90, 5); shaft(345, 68, 440, 94, 4.2); shaft(210, 118, 270, 140, 4.2); shaft(448, 124, 372, 138, 4.5); shaft(240, 178, 130, 198, 4); shaft(390, 176, 480, 186, 4.2); shaft(120, 110, 40, 160, 3.2); shaft(40, 160, 60, 226, 2.6);
  shaft(540, 124, 596, 90, 3); shaft(520, 112, 596, 90, 3); shaft(250, 56, 180, 28, 2.6); shaft(600, 90, 612, 60, 2.4);
  // chambers and shafts: dark, a little lighter toward each floor, and darker the deeper the cellar goes
  for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) if (at(x, y)) s.px(x, y, R.dark[0]);
  tone(s, (x, y) => { if (!at(x, y)) return 0; let best = 9, a = 0; for (const [cx, cy, rx, ry] of rooms) { const d = Math.hypot((x - cx) / rx, (y - cy) / ry); if (d < best) { best = d; a = clamp((y - cy) / ry); } } return a * 0.8; }, R.dark[3]);
  for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) {                       // wall rim: the left and top walls catch a pale edge, the others sink into shadow
    if (at(x, y)) continue;
    if (at(x + 1, y) || at(x, y + 1)) s.px(x, y, R.stone[3]); else if (at(x - 1, y) || at(x, y - 1)) s.px(x, y, R.dark[1]);
  }
  for (let x = 0; x < FW; x++) for (let y = 3; y < FH - 1; y++) if (at(x, y) && !at(x, y + 1) && at(x, y - 1)) { s.px(x, y, R.stone[4]); s.px(x, y - 1, R.stone[3]); }   // floors
  // the workshop floor on top
  s.rect(0, 0, FW, 14, (x, y) => (hsh(x, y, 3) > 0.9 ? R.stone[2] : R.stone[3])); s.rect(0, 14, FW, 1, R.stone[4]);
  for (let x = 0; x < FW; x++) if (!at(x, 14)) s.px(x, 15, R.dark[1]);
  // roots: thick, tapering, lit from the upper left, branching as they travel; they cross the rooms and hang from the ceilings
  const root = (x, y, ang, len, r, d) => {
    for (let i = 0; i < len; i++) {
      ang += (hsh(i, d * 13 + len | 0, 21) - 0.5) * 0.55; ang = ang * 0.93 + (Math.PI / 2) * 0.07 * (d ? 0 : 1); x += Math.cos(ang); y += Math.sin(ang);
      const rr = Math.max(1, r * (1 - i / len * 0.55));
      for (let yy = Math.floor(y - rr); yy <= y + rr; yy++) for (let xx = Math.floor(x - rr); xx <= x + rr; xx++) {
        const dx = xx - x, dy = yy - y, dd = Math.hypot(dx, dy); if (dd > rr) continue;
        s.px(xx, yy, dx + dy < -rr * 0.7 ? R.wood[2] : dd > rr - 0.6 && dx + dy > 0 ? R.wood[0] : R.wood[1]);
      }
      if (i % 36 === 18 + d * 4 && d < 2 && rr > 1.4) root(x, y, ang + (hsh(i, d, 7) > 0.5 ? 0.85 : -0.85), len * 0.6, r * 0.62, d + 1);
    }
  };
  [[40, 12, 1.7, 150, 4.2], [250, 12, 1.5, 110, 3.4], [388, 12, 1.5, 120, 3.8], [560, 12, 1.7, 160, 4.4]].forEach(([x, y, a, l, r], i) => root(x, y, a, l, r, i * 5 % 4 < 3 ? 0 : 0));
  for (const [cx, cy, rx, ry] of rooms) for (let k = 0; k < 3; k++) { let x = cx + (hsh(cx, k, 4) - 0.5) * rx * 1.3, y = cy - ry * 1.2 | 0; while (y < cy && !at(x | 0, y)) y++; root(x, y - 1, Math.PI / 2, 8 + hsh(cx, k, 8) * 16 | 0, 1.9, 3); }
  // depth: darker toward the bottom, and at the sides
  tone(s, (x, y) => 0.08 + 0.62 * (y / FH) ** 1.3, INK, 0, 16);
  tone(s, (x, y) => clamp((Math.abs(x - 320) - 240) / 100) * 0.6, INK);
  return s;
}

/* ---- the stair from above, used by 3 ---- */
function stairTop(far = 24, lanterns = [], slope = 1.35) {
  const s = new Spr(FW, FH), n = 13, ys = stairY(n, far), half = (y) => 28 + (y - far) * slope;
  rock(s, 0, 0, FW, FH, R.stone, 0, 31, 8);                                       // side walls
  tone(s, (x, y) => 0.25 + 0.4 * clamp(1 - Math.abs(x - 320) / 320), R.dark[0]);
  for (let k = 0; k < n; k++) {
    const y0 = Math.round(ys[n - k]), y1 = Math.round(ys[n - k - 1]);               // far band first
    for (let y = y0; y < y1; y++) { const hw = half(y); for (let x = Math.ceil(320 - hw); x < 320 + hw; x++) s.px(x, y, hsh(x, y, 5) > 0.93 ? R.stone[3] : (hsh(x >> 1, y, 6) > 0.8 ? R.stone[1] : R.stone[2])); }
    for (let x = Math.ceil(320 - half(y0)); x < 320 + half(y0); x++) { s.px(x, y0, R.stone[4]); s.px(x, y0 - 1, R.dark[0]); s.px(x, y0 - 2, R.dark[0]); if (bay(x, y0 + 1) > 0.5) s.px(x, y0 + 1, R.stone[3]); }
    for (let y = y0; y < y1; y++) { s.px(Math.round(320 - half(y)), y, R.dark[0]); s.px(Math.round(320 + half(y)), y, R.dark[0]); }
  }
  for (let y = 0; y < FH; y++) { const hw = half(y); for (let x = Math.max(0, Math.ceil(320 - hw)) - 1; x >= 0 && x > 320 - hw - 14; x--) s.px(x, y, R.dark[1]); }
  tone(s, (x, y) => clamp(1.25 - (y - far) / 115), INK);                         // the dark below swallows the far steps
  for (const [lx, ly, rx, ry] of lanterns) pool(s, lx, ly, rx, ry, R.orange[2], 0.85);
  return s;
}

/* ---- 3. intro_descent: three Keepers, backs to us, staggered down the stair, told apart by the load ---- */
export function descent() {
  const s = stairTop(24, [[400, 110, 60, 14], [236, 162, 80, 20], [372, 230, 110, 22]]);
  const spots = [[400, 112, 28, 'book', false], [236, 166, 46, 'bench', false], [372, 236, 70, 'satchel', true]];     // far to near
  for (const [x, base, h, kind, lan] of spots) { const k = keeper(h, kind, 1, { lantern: lan }); s.ell(x + 1, base, h * 0.28, 2, R.dark[0]); blit(s, k, Math.round(x - k.w / 2), base - h); }
  tone(s, (x, y) => (y < 60 ? 0.2 : 0), INK);
  return s;
}

/* ---- 1. cellar_stair (panel 1 and the Descent): looking DOWN a narrow stair from the top; the steps converge into black; a thin shaft of cold grey light from above falls across the near steps. No lantern, no figure. ---- */
export function cellarStair() {
  const s = stairTop(40, [], 1.0);
  const sh = (x, y) => x - y * 0.55;                                              // the shaft leans down and to the right
  tone(s, (x, y) => { const u = sh(x, y); return u > 170 && u < 215 ? clamp(0.85 - (y - 40) / 330) * (1 - Math.abs(u - 192) / 30 * 0.45) : 0; }, R.ash[3], 0, 30);
  tone(s, (x, y) => { const u = sh(x, y); return u > 183 && u < 200 ? clamp(0.7 - (y - 40) / 380) : 0; }, R.ash[4], 0, 30);
  tone(s, (x, y) => (y < 22 ? clamp(1 - y / 22) * 0.75 : 0), R.ash[3], 0, 0, FW, 22);         // the cold edge of the opening above
  s.rect(0, 0, FW, 2, R.ash[3]);
  tone(s, (x, y) => clamp((Math.abs(x - 320) - 200) / 130) * 0.55, INK);
  return s;
}

/* ---- 4. intro_planting: a lone Keeper kneeling, seen from behind and above, at a patch of bare earth. Only a hole and a hand's shadow. ---- */
export function planting() {
  const s = new Spr(FW, FH);
  rock(s, 0, 0, FW, FH, R.stone, 1, 41, 10);                                      // the cellar floor, from above
  tone(s, () => 0.5, R.dark[0]);
  const ex = 350, ey = 104;                                                       // the patch of bare earth
  const earth = (nx, ny, x, y) => (hsh(x, y, 8) > 0.88 ? R.wood[2] : hsh(x >> 1, y, 4) > 0.65 ? R.wood[0] : R.wood[1]);
  s.ell(ex, ey, 118, 56, earth);
  s.ell(ex, ey, 118, 56, (nx, ny, x, y) => (Math.hypot(nx, ny) > 0.9 && bay(x, y) > 0.45 ? R.dark[1] : null));
  s.ell(ex, ey + 8, 32, 15, R.dark[0]); s.ell(ex, ey + 6, 29, 12, INK);             // the hole: only dark, nothing in it
  s.ell(ex, ey + 22, 29, 2, (nx, ny, x, y) => (bay(x, y) > 0.5 ? R.wood[3] : R.wood[2]));   // its near lip, lit
  // the bench and the open flasks beside, at the right
  s.poly([[452, 138], [540, 138], [556, 166], [436, 166]], R.wood[2]); s.rect(436, 166, 120, 5, R.wood[1]); s.rect(443, 171, 5, 26, R.wood[0]); s.rect(544, 171, 5, 26, R.wood[0]);
  s.line(454, 139, 538, 139, R.wood[4]);
  [[470, 4, R.teal], [494, 5, R.pink], [518, 4, R.blue]].forEach(([x, r, ramp], i) => {
    s.ell(x + 3, 152, r + 3, 2.5, R.dark[0]);
    s.ell(x, 148, r + 1, r, (nx) => ramp[nx < 0 ? 3 : 1]); s.rect(x - 2, 138 - i % 2 * 2, 4, 8, '#5a7890'); s.rect(x - 3, 137 - i % 2 * 2, 6, 2, '#9cc0d0'); s.px(x - 1, 140, '#d8f0f4');   // open mouths
  });
  pool(s, 250, 120, 190, 100, R.gold[2], 0.38); pool(s, 250, 140, 90, 50, R.gold[3], 0.3);   // a lantern off to the left, on the earth and stone only
  // the Keeper: kneeling, back and hood to us, one arm reaching over the hole; hand = silhouette, its shadow lies across the hole
  const K = R.dark[0], kx = 292;
  const body = new Spr(FW, FH);
  body.poly([[kx - 82, 240], [kx - 68, 196], [kx - 40, 178], [kx + 20, 178], [kx + 50, 198], [kx + 70, 240]], K);
  body.ell(kx - 10, 182, 44, 18, K); body.ell(kx - 10, 160, 20, 19, K);
  body.tube((t) => [kx + 16 + t * (ex - 16 - kx), 182 - t * (182 - ey + 26)], (t) => 9 - t * 3, () => K, 28);
  body.ell(ex - 10, ey - 14, 13, 9, K);
  for (const fx of [-8, -3, 2, 7]) { body.line(ex - 10 + fx, ey - 10, ex - 10 + fx * 1.3, ey + 2 - Math.abs(fx) * 0.3, K); }
  tone(s, (x, y) => { const d = Math.hypot((x - (ex + 4)) / 44, (y - (ey + 6)) / 20); return d < 1 ? 0.75 : 0; }, INK, ex - 60, ey - 20, ex + 80, ey + 60);   // the hand's shadow, thrown past the hand
  const rim = [];
  for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) if (body.get(x, y) && !body.get(x - 1, y) && body.get(x + 1, y)) rim.push([x, y]);
  blit(s, body, 0, 0);
  for (const [x, y] of rim) s.px(x, y, R.dark[4]);                                // lantern rim on the left edge of the cloak, never a face
  s.ell(kx - 10, 168, 11, 9, R.dark[1]);                                          // the hood's fold seen from behind
  
  tone(s, (x, y) => clamp((Math.hypot((x - 320) / 380, (y - 110) / 200) - 0.7) * 2.2), INK);
  return s;
}

/* ---- 5. intro_last_keeper: the stair from below, up toward a shaft of grey light; one far Keeper going down past us ---- */
export function lastKeeper() {
  const s = new Spr(FW, FH), n = 14, far = 56, ys = stairY(n, far), half = (y) => 26 + (y - far) * 1.15;
  rock(s, 0, 0, FW, FH, R.stone, 0, 51, 9); tone(s, () => 0.45, R.dark[0]);
  for (let k = 0; k < n; k++) {                                                   // risers, near ones tall at the bottom
    const yb = Math.round(ys[k]), yt = Math.round(ys[k + 1]), br = k / n;
    for (let y = yt; y < yb; y++) { const hw = half(y); for (let x = Math.ceil(320 - hw); x < 320 + hw; x++) s.px(x, y, hsh(x, y, 5 + k) > 0.94 ? R.stone[3] : (y > yb - 3 ? R.stone[0] : R.stone[1 + (hsh(x >> 2, y, 8) > 0.75 ? 1 : 0)])); }
    for (let x = Math.ceil(320 - half(yt)); x < 320 + half(yt); x++) { s.px(x, yt, R.stone[4]); if (bay(x, yt + 1) > 0.5) s.px(x, yt + 1, R.stone[3]); }       // the tread edge above catches the light
    for (let y = yt; y < yb; y++) { s.px(Math.round(320 - half(y)), y, R.dark[0]); s.px(Math.round(320 + half(y)), y, R.dark[0]); }
  }
  // the opening far up and its pale light: dithered grey cone falling down the stair
  s.rect(320 - 24, 14, 48, far - 12, R.ash[3]); s.rect(320 - 24, 14, 48, 2, R.ash[4]); s.rect(320 - 18, 18, 36, far - 20, R.ash[4]);
  s.rect(320 - 24, 10, 48, 4, R.dark[1]);
  tone(s, (x, y) => (y > far - 6 ? clamp(0.85 - (y - far) / 200 - Math.abs(x - 320) / 480) : 0), R.ash[3], 0, far - 6, FW, FH);
  tone(s, (x, y) => (y < far - 6 ? clamp(1 - (far - y) / 80) * 0.3 : 0), R.ash[3], 0, 0, FW, far);
  tone(s, (x, y) => clamp(Math.hypot((x - 320) / 380, (y - 150) / 190) - 0.5) * 1.8, INK);
  // the last Keeper: small, far, a step or two left of the middle, a lantern at the hip. Silhouette only.
  const k = keeper(26, 'none', 1, { lantern: true }), kx = 262, kb = 156;
  pool(s, kx + 6, kb - 6, 34, 14, R.orange[2], 0.8);
  blit(s, k, kx - (k.w >> 1), kb - 26);
  return s;
}

/* ---- wall, bench ---- */
function wall(s, sd, glx, gly) {
  rock(s, 0, 0, FW, FH, R.stone, 0, sd, 10); tone(s, () => 0.5, R.dark[0]);
  for (let y = 0; y < FH; y += 26) for (let x = 0; x < FW; x++) if (hsh(x >> 3, y, sd) > 0.3) s.px(x, y + Math.floor(hsh(x >> 4, y, 9) * 3), R.dark[0]);   // coarse block seams
  pool(s, glx, gly, 330, 190, R.orange[1], 0.75);
}
function bookOpen(s, x, y, w, h, tilt = 0) {                                       // open Book, front-above view: curved blank pages, a page block under them, a red cover
  const mid = x + w / 2, lift = (xx) => 6 * Math.max(0, 1 - Math.abs(xx - mid) / (w / 2)) ** 0.8;
  s.rect(x - 4, y + h - 3, w + 8, 7, R.red[1]); s.rect(x - 4, y + h + 3, w + 8, 1, R.red[0]); s.rect(x - 4, y + h - 3, w + 8, 1, R.gold[2]);   // cover edge under the pages
  for (let xx = x; xx < x + w; xx++) {
    const top = Math.round(y - lift(xx)), bot = Math.round(y + h - lift(xx) * 0.5), g = Math.abs(xx - mid) < 10 ? 2 : 3;
    s.rect(xx, top, 1, bot - top, R.bone[xx < mid ? g : Math.max(1, g)]); s.px(xx, top, R.bone[4]);
    for (let k = 0; k < 3; k++) s.px(xx, bot + k, k % 2 ? R.bone[2] : R.bone[1]);                                                          // the stacked page edge
  }
  for (let yy = y - 6; yy < y + h; yy++) { s.px(mid, yy, R.bone[1]); s.px(mid - 1, yy, R.bone[2]); }
  s.rect(x - 4, y - 5, 4, h + 6, R.red[1]); s.rect(x + w, y - 5, 4, h + 6, R.red[1]);
}

/* ---- 6. intro_bench: an empty bench at the foot of the stair, satchel on its edge, an open blank Book, warm light from one side ---- */
export function bench() {
  const s = new Spr(FW, FH);
  wall(s, 61, 560, 70);
  const top = [[110, 150], [530, 150], [590, 200], [50, 200]];
  s.rect(0, 214, FW, 26, R.dark[1]); rock(s, 0, 214, FW, FH, R.stone, 0, 62, 8); tone(s, () => 0.4, R.dark[0], 0, 214);
  s.rect(66, 200, 10, 38, R.wood[1]); s.rect(566, 200, 10, 38, R.wood[1]); s.rect(66, 200, 4, 38, R.wood[2]); s.rect(566, 200, 4, 38, R.wood[2]);
  s.rect(48, 200, 546, 12, R.wood[2]); s.rect(48, 200, 546, 2, R.wood[4]); s.rect(48, 210, 546, 2, R.wood[0]);
  s.poly(top, (x, y) => (hsh(x >> 1, y, 3) > 0.84 ? R.wood[2] : R.wood[3 - (x > 400 ? 0 : 1)]));
  for (let y = 152; y < 200; y += 6) s.line(110 - (y - 150) * 1.2, y, 530 + (y - 150) * 1.2, y, R.wood[2]);                     // plank seams
  s.line(110, 150, 530, 150, R.wood[4]);
  s.ell(330, 190, 120, 5, R.wood[1]);                                                                                         // book's shadow on the bench
  bookOpen(s, 252, 150, 150, 38, 1);
  // satchel hanging on the left edge of the bench
  s.poly([[78, 206], [128, 206], [134, 238], [74, 238]], R.cork[1]); s.poly([[78, 206], [128, 206], [131, 222], [76, 222]], R.cork[3]); s.line(76, 222, 131, 222, R.cork[0]);
  s.rect(98, 218, 10, 8, R.gold[3]); s.rect(100, 220, 6, 4, R.gold[1]); s.rect(78, 206, 50, 2, R.cork[4]);
  s.line(84, 206, 70, 184, R.cork[2]); s.line(85, 206, 72, 184, R.cork[2]); s.line(70, 184, 66, 200, R.cork[2]);
  // the warm light from the right: lit edges and long shadows to the left
  pool(s, 566, 160, 260, 140, R.gold[2], 0.25); pool(s, 566, 160, 90, 60, R.gold[3], 0.4);
  s.rect(558, 150, 16, 22, R.dark[0]); s.rect(560, 153, 12, 16, R.gold[3]); s.rect(562, 156, 8, 9, R.gold[4]); s.rect(557, 146, 18, 4, R.dark[0]); s.rect(562, 142, 8, 4, R.dark[0]); s.rect(556, 172, 20, 3, R.dark[0]); s.ell(566, 176, 18, 2.5, R.wood[0]);   // the lantern on the bench corner
  s.rect(0, 238, FW, 2, R.dark[0]);
  tone(s, (x, y) => clamp((Math.hypot((x - 400) / 380, (y - 120) / 180) - 0.65) * 2), INK);
  return s;
}

/* ---- 7. intro_brew: close on the bench: blank flasks and jars, the open Book with a pen across it, one lit candle ---- */
export function brew() {
  const s = new Spr(FW, FH);
  rock(s, 0, 0, FW, FH, R.stone, 0, 71, 11); tone(s, () => 0.55, R.dark[0]);
  s.rect(0, 176, FW, 64, R.wood[2]); s.rect(0, 176, FW, 3, R.wood[4]); s.rect(0, 179, FW, 61, (x, y) => (hsh(x >> 2, y >> 1, 3) > 0.82 ? R.wood[1] : R.wood[2 - (y > 205 ? 1 : 0)]));
  for (let y = 190; y < FH; y += 18) s.line(0, y, FW, y, R.wood[1]);
  const cx = 508, cy = 92;
  glass(s, 70, 176, 34, 70, R.teal, 'tube'); glass(s, 118, 176, 40, 44, R.pink, 'round'); glass(s, 176, 176, 30, 80, R.blue, 'tube'); glass(s, 222, 176, 44, 36, R.green, 'jar'); glass(s, 282, 176, 36, 54, R.violet, 'round');
  bookOpen(s, 240, 190, 200, 38, 1);
  s.line(272, 204, 396, 192, R.dark[0]); s.line(272, 205, 396, 193, R.gold[2]); s.line(272, 206, 396, 194, R.dark[0]);       // the pen across the pages
  s.px(397, 192, R.bone[4]); s.px(271, 205, R.dark[0]);
  // the candle
  s.rect(cx - 9, 160, 18, 4, R.stone[1]); s.rect(cx - 7, 130, 14, 31, (x) => R.bone[x < cx - 2 ? 3 : 2]); s.rect(cx - 7, 130, 14, 2, R.bone[4]); s.rect(cx - 1, 120, 2, 10, INK);
  pool(s, cx, 124, 250, 150, R.orange[2], 0.7); pool(s, cx, 124, 110, 80, R.gold[3], 0.6);
  s.ell(cx, 112, 5, 11, (nx, ny) => (Math.abs(nx) < 0.35 && ny > -0.1 ? R.gold[4] : ny > 0.4 ? R.orange[2] : R.gold[3])); s.px(cx, 100, R.orange[2]);
  s.ell(cx + 36, 232, 70, 4, R.wood[0]);
  tone(s, (x, y) => clamp((Math.hypot((x - 400) / 380, (y - 130) / 190) - 0.6) * 2), INK);
  return s;
}
function glass(s, x, base, w, h, tint, kind) {                                    // blank vessel with liquid, no label, light from the right (the candle)
  const G = ['#3a5068', '#5a7890', '#9cc0d0', '#d8f0f4'], by = base - h;
  if (kind === 'round') { const r = w / 2; s.ell(x + r, base - r, r + 1, r + 1, (nx) => G[nx > 0.35 ? 3 : nx > -0.2 ? 2 : 0]); s.rect(x + r - 4, base - 2 * r - 12, 8, 14, (px) => G[px > x + r + 1 ? 2 : 1]); s.ell(x + r, base - r + 3, r - 1, r - 3, (nx, ny) => tint[nx > 0.3 ? 3 : nx > -0.3 ? 2 : 1]); s.rect(x + r - 5, base - 2 * r - 14, 10, 3, R.cork[3]); }
  else if (kind === 'jar') { s.rect(x, by, w, h, (px) => G[px > x + w * 0.7 ? 3 : px > x + w * 0.25 ? 2 : 1]); s.rect(x + 2, by + 8, w - 4, h - 10, (px, py) => tint[px > x + w * 0.65 ? 3 : px > x + w * 0.3 ? 2 : 1]); s.rect(x - 1, by - 5, w + 2, 6, R.cork[2]); s.rect(x - 1, by - 5, w + 2, 1, R.cork[4]); }
  else { s.rect(x, by + 12, w, h - 12, (px) => G[px > x + w * 0.7 ? 3 : px > x + w * 0.25 ? 2 : 1]); s.rect(x + w / 2 - 5, by, 10, 14, (px) => G[px > x + w / 2 + 1 ? 2 : 1]); s.rect(x + 2, by + 26, w - 4, h - 28, (px) => tint[px > x + w * 0.65 ? 3 : px > x + w * 0.3 ? 2 : 1]); s.rect(x + w / 2 - 6, by - 3, 12, 4, R.cork[3]); }
  s.ell(x + w / 2 + 3, base + 2, w * 0.7, 3, R.wood[0]);
}

export const FRAMES = { cellar_stair: cellarStair, intro_grown: grown, intro_descent: descent, intro_planting: planting, intro_last_keeper: lastKeeper, intro_bench: bench, intro_brew: brew };
const names = Object.keys(FRAMES), cvs = names.map((n) => FRAMES[n]().canvas());
for (const [i, n] of names.entries()) { const f = join(art, `Background/${n}.png`); mkdirSync(dirname(f), { recursive: true }); writeFileSync(f, cvs[i].png()); console.log(n, cvs[i].w + 'x' + cvs[i].h); }
if (process.argv[2]) {
  const k = 2, sheet = new Canvas(FW * k * names.length, FH * k);
  cvs.forEach((c, i) => sheet.drawImage(c, i * FW * k, 0, FW * k, FH * k));
  mkdirSync(dirname(process.argv[2]), { recursive: true }); writeFileSync(process.argv[2], sheet.png());
}
