---
generated: true
type: moc
tags: [moc/tools]
---

# Tools
Scripts outside Unity (art, fx, web tests, rule tests, this vault).

- `tools/art/blur.mjs` — Gaussian blur on premultiplied alpha, so transparent pixels never darken the edge.
- `tools/art/export-depth.mjs` — HD-2D DepthTest layer art (task 5b-04): pre-blurred far layers, two near foreground corners, two mist layers.
- `tools/art/export-intro.mjs` — Writes only the six NEW intro comic frames (Background/intro_*.png, 640x240) and an optional 2x contact sheet; no layout.json, no other PNG.
- `tools/art/export.mjs` — Writes every sprite the game uses into the Unity project, plus Editor/layout.json and a contact sheet.
- `tools/art/icons.mjs` — The material and catalyst icon set (24x24), drawn in code.
- `tools/art/painter.mjs` — Pixel-art painter: palette ramps, the Spr sprite buffer and an RGBA Canvas. No dependencies.
- `tools/art/png.mjs` — Minimal PNG writer: 8-bit RGBA, no dependencies beyond node:zlib.
- `tools/art/scene.mjs` — The workshop and cutscene scenery, as unlit albedo layers. Lighting is added in Unity.
- `tools/art/ui.mjs` — HUD and menu pieces, each drawn at the exact size it is shown (no stretching).
- `tools/ci/check_repo.py` — 
- `tools/ci/run.sh` — The one rule set for CI. The workflow and a developer both call this, so "green locally" means "green in CI".
- `tools/content/export_sheets.py` — 
- `tools/fx/collect-burst.py` — 
- `tools/fx/holy-pillar.py` — 
- `tools/fx/implosion.py` — 
- `tools/fx/poof.py` — 
- `tools/lint/tests/test_unity_lint.py` — 
- `tools/lint/unity_lint.py` — 
- `tools/setup/protect-branch.sh` — Bật branch protection: bắt buộc PR + status check "ci-gate" xanh (gom lint, repo-guard, unity-tests) + nhánh phải cập nhật,
- `tools/sim/Chapters.cs` — <summary>
- `tools/sim/Program.cs` — Athanor balance simulator. From the repo root:
- `tools/sim/Risk.cs` — <summary>
- `tools/sim/Simulation.cs` — <summary>What one simulation is asked to do. A null value means "as the content has it".</summary>
- `tools/sim/patch.py` — 
- `tools/sound/check.mjs` — Sound checks (plan Task 2 step 1 and Task 7 step 2). Reads cues.json, tracks.json (when present) and the WAVs, and
- `tools/sound/make_sfx.py` — 
- `tools/sound/reference_takes.py` — 
- `tools/sound/sfx.py` — Vendored from beanfx, unchanged below this header (2026-11-30, Athanor sound plan Task 2, D2).
- `tools/sound/synth.mjs` — Music and beds (plan Task 7; SFX are tools/sound/make_sfx.py, D2). Reads tracks.json, writes
- `tools/vault/build_vault.py` — 
- `tools/vault/q.py` — 
- `tools/web/autoplay.mjs` — Lets the scripted player play a development web build in headless Chrome and photographs it (no dependencies; Node 22+).
- `tools/web/descents.mjs` — Photographs each Descent cutscene (5a-14: the depth intro line and the window view) of a development build in headless Chrome.
- `tools/web/loadsmoke.mjs` — Load smoke for a RELEASE web build (the release-gate's size-checked build has none of the dev-only hooks webtest.mjs needs).
- `tools/web/mainhd2d.mjs` — 5b-07b: WebGL player checks of the HD-2D bench in Main (development build from WebBuild.BuildDev, dev keys and hooks).
- `tools/web/rotate.mjs` — Renders the WebGL template (macros replaced by dummy values, a stub Unity loader) in headless Chrome and checks the rotate-device
- `tools/web/rotate_sync.mjs` — Fails when the rotate-device table in the WebGL template differs from ui.rotate.title / ui.rotate.body in lang/en.json and lang/vi.json
- `tools/web/soundcheck.mjs` — Sound sign-off checks in headless Chrome (no dependencies; Node 22+). Two modes:
- `tools/web/webtest.mjs` — Drives the web build in headless Chrome over the DevTools protocol (no dependencies; Node 22+).
