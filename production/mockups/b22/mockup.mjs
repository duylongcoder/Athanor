#!/usr/bin/env node
// B22 mockups: the 5x5 bench, 640x360, saved at 2x. Writes nothing into Assets.
//   node production/mockups/b22/mockup.mjs
import { writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { R, hsh, Canvas } from '../../../tools/art/painter.mjs';
import { ICONS } from '../../../tools/art/icons.mjs';
import * as S from '../../../tools/art/scene.mjs';
import { uiSprites } from '../../../tools/art/ui.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const ui = uiSprites();
const N = 5;
// what lies on the bench in every mockup: tile index -> material
const LAID = { 6: 'ember_coal', 7: 'deep_tear', 12: 'iron_ore', 13: 'moondust', 18: 'glowmoss', 3: 'bone_ash', 21: 'steam_wisp' };
const HAND = ['sunbloom', 'wyrm_fang', 'salt_crystal', 'hollow_bone', 'sky_iron'];
// the five columns/rows of the 3x3 bench sit in the middle of the 5x5 one: (r, c) -> (r + 1, c + 1)
const isCore = (i) => { const c = i % N, r = (i / N) | 0; return c >= 1 && c <= 3 && r >= 1 && r <= 3; };

/** A slab in perspective: y0..y0+hy back to front, half width h0 at the back, h0+dh at the front. */
function slab(g, { y0, hy, h0, dh, lift }) {
  const proj = (u, v) => [320 + u * (h0 + dh * v), y0 + hy * v];
  const quad = (u0, v0, u1, v1, up, col) => {
    const yA = Math.round(proj(0, v0)[1]), yB = Math.round(proj(0, v1)[1]);
    for (let y = yA; y < yB; y++) {
      const v = (y + 0.5 - y0) / hy, a = proj(u0, v)[0], b = proj(u1, v)[0];
      for (let x = Math.round(a); x < Math.round(b); x++) { g.fillStyle = col(x, y, (x - a) / (b - a), (y - yA) / (yB - yA)); g.fillRect(x, y - up, 1, 1); }
    }
  };
  quad(-1.1, -0.07, 1.1, 1.07, -4, () => '#160d0a');
  quad(-1.1, -0.07, 1.1, 1.07, 0, (x, y, a, b) => (a < 0.012 || b < 0.025 ? R.gold[3] : a > 0.988 || b > 0.97 ? R.gold[1] : (a < 0.025 || a > 0.975 || b < 0.045 || b > 0.95) ? R.gold[2] : hsh(x, y, 5) > 0.85 ? '#2e2a3a' : '#25212f'));
  const centres = [];
  for (let i = 0; i < N * N; i++) {
    const c = i % N, r = (i / N) | 0, w = 2 / N;
    const u0 = -1 + c * w + 0.018, u1 = -1 + (c + 1) * w - 0.018, v0 = r / N + 0.022, v1 = (r + 1) / N - 0.022;
    const mid = proj((u0 + u1) / 2, (v0 + v1) / 2), tw = (h0 + dh * (v0 + v1) / 2) * (u1 - u0);
    const cx = mid[0], cy = mid[1] - lift, rx = tw * 0.32, ry = rx * (hy * (v1 - v0) / tw) * 0.8;
    quad(u0, v1 - 0.006, u1, v1 + 0.03, 0, (x, y, a, b) => (b < 0.2 ? '#565064' : '#2a2634'));
    quad(u0, v0, u1, v1, lift, (x, y, a, b) => {
      const e = Math.hypot((x + 0.5 - cx) / rx, (y - lift + 0.5 - cy) / ry), n = hsh(x, y, 21 + i);
      if (Math.abs(e - 1) < 0.12) return '#3c384a';
      if (b < 0.08 || a < 0.03) return isCore(i) ? '#a09aac' : '#8a8496';
      return n > 0.88 ? '#7a7488' : n < 0.1 ? '#5c566a' : isCore(i) ? '#6a6478' : '#5a5468';
    });
    centres.push({ x: Math.round(cx), y: Math.round(cy), w: tw });
  }
  return centres;
}

function table(g, y0, y1, h0, h1) {
  for (let y = y0; y <= y1; y++) {
    const t = (y - y0) / (y1 - y0), half = h0 + (h1 - h0) * t;
    for (let x = Math.max(0, Math.round(320 - half)); x < Math.min(640, 320 + half); x++) {
      const u = (x + 0.5 - 320) / half, pl = (u + 1) * 5, fr = pl - Math.floor(pl), n = hsh(Math.floor(u * 90), (y / 3) | 0, Math.floor(pl));
      g.fillStyle = fr < 0.035 ? '#2a150c' : n > 0.8 ? '#7e4c26' : n < 0.14 ? '#583018' : Math.floor(pl) % 2 ? '#6a3c1e' : '#72421f';
      g.fillRect(x, y, 1, 1);
    }
  }
}

function items(g, centres, size, raise) {
  for (const [i, id] of Object.entries(LAID)) {
    const c = centres[i];
    g.drawImage(ICONS[id]().canvas(), Math.round(c.x - size / 2), Math.round(c.y - size / 2 - raise), size, size);
  }
}

function hand(g, top) {
  HAND.forEach((id, i) => {
    const x = 131 + i * 76;
    g.drawImage(ui.card, x, top);
    g.drawImage(ICONS[id]().canvas(), x + 24, top + 8, 24, 24);
  });
}

function chrome(g) {
  g.drawImage(ui.hud_left, 8, 8); g.drawImage(ui.hud_right, 480, 8);
  g.drawImage(ui.note, 4, 262); g.drawImage(ui.corner, 514, 284); g.drawImage(ui.ignite_up, 519, 310);
}

function room() {
  const g = new Canvas(640, 360);
  g.drawImage(S.benchWall(), 0, 0); g.drawImage(S.windowPane(), 0, 0);
  return g;
}

function candles(g, at) { for (const [x, y] of at) { g.drawImage(S.candle(), x, y); g.drawImage(S.flame(false, 0, 0), x, y - 8); } }

function save(name, g) {
  const big = new Canvas(1280, 720);
  big.drawImage(g, 0, 0, 1280, 720);
  writeFileSync(join(here, name), big.png());
  console.log(name);
}

// A: the camera and the slab as they are now, cut into 25 tiles
{
  const g = room();
  table(g, 132, 256, 172, 218);
  const c = slab(g, { y0: 146, hy: 94, h0: 98, dh: 34, lift: 4 });
  items(g, c, 18, 5);
  candles(g, [[150, 232], [498, 226], [208, 93], [420, 93]]);
  chrome(g); g.drawImage(ui.rack, 130, 256); hand(g, 290);
  save('a-same-slab.png', g);
}

// B: a wider slab in the same perspective; the rack and the hand sit lower
{
  const g = room();
  table(g, 124, 274, 200, 262);
  const c = slab(g, { y0: 134, hy: 128, h0: 112, dh: 54, lift: 4 });
  items(g, c, 24, 7);
  candles(g, [[112, 240], [522, 236], [208, 93], [420, 93]]);
  chrome(g); g.drawImage(ui.rack, 130, 274); hand(g, 308);
  save('b-wide-slab.png', g);
}

// C: choosing a material: the camera looks straight down, square tiles, back to B or A when Ignite runs
{
  const g = new Canvas(640, 360);
  table(g, 0, 359, 330, 330);
  g.fillStyle = R.gold[2]; g.fillRect(209, 15, 222, 222);
  g.fillStyle = R.gold[3]; g.fillRect(209, 15, 222, 2);
  g.fillStyle = '#25212f'; g.fillRect(213, 19, 214, 214);
  const c = [];
  for (let i = 0; i < N * N; i++) {
    const x = 215 + (i % N) * 42, y = 21 + ((i / N) | 0) * 42;
    g.fillStyle = isCore(i) ? '#6a6478' : '#5a5468'; g.fillRect(x, y, 40, 40);
    g.fillStyle = isCore(i) ? '#a09aac' : '#8a8496'; g.fillRect(x, y, 40, 1); g.fillRect(x, y, 1, 40);
    g.fillStyle = '#2a2634'; g.fillRect(x, y + 39, 40, 1); g.fillRect(x + 39, y, 1, 40);
    for (let k = 0; k < 360; k += 4) { g.fillStyle = '#3c384a'; g.fillRect(Math.round(x + 20 + Math.cos(k * Math.PI / 180) * 14), Math.round(y + 20 + Math.sin(k * Math.PI / 180) * 14), 1, 1); }
    c.push({ x: x + 20, y: y + 20, w: 40 });
  }
  items(g, c, 24, 0);
  chrome(g); g.drawImage(ui.rack, 130, 256); hand(g, 290);
  save('c-top-down.png', g);
}
