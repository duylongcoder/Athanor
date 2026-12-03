// Sound sign-off checks in headless Chrome (no dependencies; Node 22+). Two modes:
//   node tools/web/soundcheck.mjs audio    <url> <outDir>   release build: the AudioContext waits for the first click, a hidden tab
//                                                           stops the playing sources and a shown tab starts them again
//   node tools/web/soundcheck.mjs evidence <url> <outDir>   development build (WebBuild.BuildDev): Title Settings top and scrolled and
//                                                           the pause menu, en and vi; then the scripted player (F9) plays and every
//                                                           Ignite is filmed (raw/ign<k>_<frame>.png) for the effect peaks
// Chrome runs with the real autoplay policy (user gesture required). Writes <outDir>/console.txt and report.json; exit 1 on a failed check.
import { spawn } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const [mode, url, outDir] = process.argv.slice(2);
if (!['audio', 'evidence'].includes(mode) || !url || !outDir) { console.log('usage: node tools/web/soundcheck.mjs audio|evidence <url> <outDir>'); process.exit(2); }
const W = 1280, H = 720, scale = 2;
mkdirSync(join(outDir, 'raw'), { recursive: true });
const chromeBin = process.env.CHROME_BIN
  || ['/Applications/Google Chrome.app/Contents/MacOS/Google Chrome', '/usr/bin/google-chrome', '/usr/bin/google-chrome-stable', '/usr/bin/chromium']
    .find((p) => existsSync(p)) || 'google-chrome';
const port = 9800 + Math.floor(Math.random() * 150), profile = mkdtempSync(join(tmpdir(), 'athanor-sound-'));
const chrome = spawn(chromeBin, ['--headless=new', `--remote-debugging-port=${port}`, `--user-data-dir=${profile}`, `--window-size=${W},${H + 120}`,
  '--no-first-run', '--mute-audio', '--autoplay-policy=user-gesture-required', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist', 'about:blank'], { stdio: 'ignore' });
const sleep = (ms) => new Promise((r) => setTimeout(r, ms));
const logs = [], checks = [];
let ws, id = 0;
const pending = new Map();
const send = (method, params = {}) => new Promise((res, rej) => {
  const i = ++id;
  const timer = setTimeout(() => { pending.delete(i); rej(new Error(`no answer to ${method} in 60s`)); }, 60000);
  pending.set(i, { res: (v) => { clearTimeout(timer); res(v); }, rej: (e) => { clearTimeout(timer); rej(e); } });
  ws.send(JSON.stringify({ id: i, method, params }));
});
const watchdog = setTimeout(() => { console.log('hard deadline'); chrome.kill(); process.exit(1); }, 40 * 60 * 1000);
const check = (name, ok, detail = '') => { checks.push({ name, ok: !!ok, detail }); console.log(`${ok ? 'ok  ' : 'FAIL'} ${name} ${detail}`); };

// Counts Web Audio sources Unity starts and stops, and keeps the contexts, before the page's own scripts run.
const AUDIO_PROBE = `(() => {
  const a = window.__audio = { ctx: [], started: 0, stopped: 0, live: new Set() };
  const Ctx = window.AudioContext;
  window.AudioContext = window.webkitAudioContext = class extends Ctx { constructor(...x) { super(...x); a.ctx.push(this); } };
  // AudioBufferSourceNode has a start of its own, so each prototype that defines one is wrapped
  for (const P of [AudioScheduledSourceNode.prototype, AudioBufferSourceNode.prototype]) {
    const start = P.start, stop = P.stop;
    if (Object.hasOwn(P, 'start')) P.start = function (...x) { a.started++; a.live.add(this); this.addEventListener('ended', () => a.live.delete(this)); return start.apply(this, x); };
    if (Object.hasOwn(P, 'stop')) P.stop = function (...x) { if (a.live.delete(this)) a.stopped++; return stop.apply(this, x); };
  }
})();`;

try {
  let target;
  for (let i = 0; i < 50 && !target; i++) {
    await sleep(200);
    try { target = (await (await fetch(`http://127.0.0.1:${port}/json`)).json()).find((t) => t.type === 'page'); } catch { /* not up yet */ }
  }
  if (!target) throw new Error('Chrome did not start');
  ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise((r) => (ws.onopen = r));
  ws.onmessage = (m) => {
    const d = JSON.parse(m.data);
    if (d.id && pending.has(d.id)) { const p = pending.get(d.id); pending.delete(d.id); d.error ? p.rej(new Error(d.error.message)) : p.res(d.result); return; }
    if (d.method === 'Runtime.consoleAPICalled') logs.push(`[${d.params.type}] ` + d.params.args.map((a) => a.value ?? a.description ?? '').join(' ').slice(0, 600));
    if (d.method === 'Runtime.exceptionThrown') logs.push('[exception] ' + (d.params.exceptionDetails.exception?.description ?? d.params.exceptionDetails.text).slice(0, 400));
    if (d.method === 'Log.entryAdded') logs.push(`[log:${d.params.entry.level}] ` + d.params.entry.text.slice(0, 300) + ' ' + (d.params.entry.url ?? ''));
  };
  await send('Runtime.enable'); await send('Log.enable'); await send('Page.enable');
  await send('Emulation.setDeviceMetricsOverride', { width: W, height: H, deviceScaleFactor: 1, mobile: false });
  await send('Page.addScriptToEvaluateOnNewDocument', { source: AUDIO_PROBE });
  const ev = async (expression) => (await send('Runtime.evaluate', { expression, returnByValue: true, awaitPromise: true })).result.value;
  const frame = () => send('Page.captureScreenshot', { format: 'jpeg', quality: 15 });   // headless Chrome runs a game frame per picture
  const pump = async (ms) => { for (const t0 = Date.now(); Date.now() - t0 < ms;) { await sleep(60); await frame(); } };
  const png = async () => Buffer.from((await send('Page.captureScreenshot', { format: 'png' })).data, 'base64');
  const shot = async (name) => { writeFileSync(join(outDir, name + '.png'), await png()); console.log('shot', name); };
  const toScreen = (ax, ay) => [(W - 640 * scale) / 2 + ax * scale, (H - 360 * scale) / 2 + ay * scale];
  const mouse = async (type, ax, ay) => { const [x, y] = toScreen(ax, ay); await send('Input.dispatchMouseEvent', { type, x, y, button: 'left', clickCount: 1 }); };
  const click = async (ax, ay, wait = 350) => {
    await mouse('mouseMoved', ax, ay); await pump(120);
    await mouse('mousePressed', ax, ay); await pump(120);
    await mouse('mouseReleased', ax, ay); await pump(wait);
  };
  const wheel = async (steps) => {                      // one 14 px step per event (settings-scroll.md 1.5); negative = up
    for (let k = 0; k < Math.abs(steps); k++) { const [x, y] = toScreen(320, 170); await send('Input.dispatchMouseEvent', { type: 'mouseWheel', x, y, deltaX: 0, deltaY: Math.sign(steps) * 100 }); await pump(200); }
  };
  const count = (re, from = 0) => logs.slice(from).filter((l) => re.test(l)).length;
  const waitLog = async (re, from, ms) => { for (const t = Date.now(); Date.now() - t < ms && count(re, from) === 0;) { await sleep(60); await frame(); } return count(re, from) > 0; };
  const audio = () => ev('(() => { const a = window.__audio; return { states: a.ctx.map((c) => c.state), started: a.started, stopped: a.stopped, live: a.live.size }; })()');
  const NOT_ALLOWED = /AudioContext was not allowed to start/;

  await send('Page.navigate', { url });
  let loaded = false;
  for (let i = 0; i < 240 && !loaded; i++) { await sleep(500); loaded = await ev("document.querySelector('#loading') === null").catch(() => false); }
  if (!loaded) throw new Error('the build did not load in 120 s');
  await pump(4000);

  if (mode === 'audio') {
    const before = await audio();
    console.log('before any click', JSON.stringify(before), '| not-allowed warnings so far', count(NOT_ALLOWED));
    await shot('audio_title_before_click');
    const fromClick = logs.length;
    await click(8, 200, 3000);                           // a click on nothing: the first user gesture
    const after = await audio();
    console.log('after the first click', JSON.stringify(after));
    check('no "AudioContext was not allowed to start" after the first click', count(NOT_ALLOWED, fromClick) === 0, `(${count(NOT_ALLOWED)} before it)`);
    check('an AudioContext runs after the first click', after.states.includes('running'), JSON.stringify(after.states));
    await pump(3000);
    const playing = await audio();
    check('the title plays something (live sources)', playing.live > 0, JSON.stringify(playing));
    // the tab is hidden: document.hidden true and the visibilitychange event the game listens to (Athanor.jslib)
    await ev("Object.defineProperty(document, 'hidden', { configurable: true, get: () => true }); Object.defineProperty(document, 'visibilityState', { configurable: true, get: () => 'hidden' }); document.dispatchEvent(new Event('visibilitychange')); true");
    await pump(1500);
    const hidden = await audio();
    check('a hidden tab stops every playing source', hidden.live === 0 && hidden.stopped > playing.stopped, JSON.stringify(hidden));
    await ev("delete document.hidden; delete document.visibilityState; document.dispatchEvent(new Event('visibilitychange')); true");
    await pump(2500);
    const shown = await audio();
    check('a shown tab starts sound again', shown.started > hidden.started && shown.live > 0, JSON.stringify(shown));
    await shot('audio_title_after_shown');
  } else {
    const F9 = { key: 'F9', code: 'F9', windowsVirtualKeyCode: 120, nativeVirtualKeyCode: 120 };
    const AUTO = /\[auto\] /;
    const autoOn = () => (logs.filter((l) => AUTO.test(l)).at(-1) ?? '').includes('[auto] on');
    const setAuto = async (want) => {
      for (let k = 0; k < 3 && autoOn() !== want; k++) {
        const n = logs.length;
        await send('Input.dispatchKeyEvent', { type: 'rawKeyDown', ...F9 }); await pump(120); await send('Input.dispatchKeyEvent', { type: 'keyUp', ...F9 });
        await waitLog(AUTO, n, 3000);
      }
      if (autoOn() !== want) throw new Error('the scripted player did not turn ' + (want ? 'on' : 'off'));
    };
    const PAUSE = [26, 162], RESUME = [244, 138], QUIT = [244, 210], QUIT_YES = [392, 238];
    const settings = async (lang) => {                  // Title > Settings: top, scrolled to the end, back to the top
      await click(320, 317, 900); await shot(`settings_${lang}_top`);
      await wheel(2); await shot(`settings_${lang}_scrolled`);
      await wheel(-2);
    };
    const toBench = async () => {                       // Begin, then through intro / aspect offer / event with the scripted player on
      const from0 = logs.length;
      await setAuto(true);
      await click(320, 227, 1500);
      for (let i = 0; i < 22 && count(/\[start\] (aspects|ready)/, from0) === 0; i++) await click(60, 180, 450);
      if (!await waitLog(/\[start\] (aspects|ready)/, from0, 20000)) throw new Error('neither the aspect offer nor the bench appeared');
      if (count(/\[start\] aspects/, from0) > 0) {
        if (!await waitLog(/\[cards\] open/, from0, 20000)) throw new Error('the cards never took a click');
        await pump(400); await click(320, 200, 300);
        for (let t = 0; t < 20000 && count(/\[event\] options/, from0) === 0 && count(/\[start\] ready/, from0) === 0; t += 150) await pump(150);
        if (count(/\[event\] options/, from0) > 0) {
          await pump(500); await click(320, 165, 300);
          await waitLog(/\[event\] result/, from0, 5000); await pump(500);
          await click(320, 260, 300); await waitLog(/\[event\] closed/, from0, 5000);
        }
      }
      if (!await waitLog(/\[start\] ready/, from0, 15000)) throw new Error('the bench was never handed over');
    };
    const pauseShot = async (lang) => {
      await setAuto(false); await pump(4000);
      for (let i = 0; i < 3; i++) await click(60, 180, 700);   // a result page the scripted player left open
      await click(...PAUSE, 900); await shot(`pause_menu_${lang}`);
    };

    await click(20, 20, 300);                            // the first gesture
    if (process.env.FILM_ONLY) { await toBench(); }      // FILM_ONLY=1: straight to the filmed Ignites, as fast pictures (jpeg 95) catch the implosion frames
    else {
    await settings('en');
    const nLoc = count(/\[loc\]/);
    await click(375, 142, 900);                          // Language: Vietnamese
    check('the Language row is at (375,142)', count(/\[loc\] vi/, 0) > 0 && count(/\[loc\]/) > nLoc);
    await shot('settings_vi_top'); await wheel(2); await shot('settings_vi_scrolled'); await wheel(-2);
    await click(320, 244, 900);                          // Back
    await toBench(); await pauseShot('vi');
    const nQuit = count(/\[pause\] quit/);
    await click(...QUIT, 800); await click(...QUIT_YES, 300);
    check('Quit at (244,210) reaches the game', await waitLog(/\[pause\] quit/, logs.length - 1, 8000) || count(/\[pause\] quit/) > nQuit);
    await pump(4000);
    await click(320, 317, 900); await click(375, 142, 900); await click(320, 244, 900);   // back to English
    await toBench(); await pauseShot('en');
    await click(...RESUME, 900);
    await setAuto(true);
    }
    const film = process.env.FILM_ONLY
      ? async (f, name) => writeFileSync(join(outDir, 'raw', name + '.jpg'), Buffer.from((await send('Page.captureScreenshot', { format: 'jpeg', quality: 95 })).data, 'base64'))
      : async (f, name) => writeFileSync(join(outDir, 'raw', name + '.png'), await png());
    // film the Ignites: every picture after an "[ignite]" line until the bench takes input again (or 25 s)
    let k = 0, lastDiscover = 0;
    for (const t0 = Date.now(); Date.now() - t0 < 12 * 60 * 1000 && k < (process.env.FILM_ONLY ? 2 : 8);) {
      const from = logs.length;
      if (!await waitLog(/\[ignite\]/, from, 90000)) break;
      k++;
      const line = logs.slice(from).find((l) => /\[ignite\]/.test(l));
      console.log('ignite', k, line);
      // the scripted player skips every cutscene (GameManager: reaction.RequestSkip each autoPace), and a skip jumps over the
      // implosion: FILM_ONLY turns the player off while the Ignite plays, then on again
      if (process.env.FILM_ONLY) await setAuto(false);
      for (let f = 0, t = Date.now(); Date.now() - t < 25000 && f < 400; f++) await film(f, `ign${k}_${String(f).padStart(3, '0')}`);
      if (process.env.FILM_ONLY) await setAuto(true);
      if (/\[ignite\].* \S+,|\[ignite\] .* [a-z_]+$/.test(line)) lastDiscover = k;
      if (count(/\[runover\]/, from) > 0) break;
    }
    check('at least three Ignites filmed', k >= 3, `${k} (last with a result: ${lastDiscover})`);
  }
} catch (e) {
  check('run', false, e.message);
} finally {
  const bad = logs.filter((l) => /\[(error|exception|log:error)\]/.test(l));
  check('no console errors', bad.length === 0, bad.slice(0, 6).join(' | '));
  writeFileSync(join(outDir, 'console.txt'), logs.join('\n'));
  writeFileSync(join(outDir, 'report.json'), JSON.stringify({ mode, url, checks }, null, 2));
  process.exitCode = checks.every((c) => c.ok) ? 0 : 1;
  clearTimeout(watchdog);
  try { ws?.close(); } catch { /* closing */ }
  chrome.kill();
}
