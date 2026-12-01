# Sound sign-off, 2026-12-01 (plan `docs/superpowers/plans/2026-11-29-athanor-sound-design.md` Task 11)

Verdict: **NOT READY TO MERGE.** Lint is fixed: `tools/ci/run.sh all` is green since the 18:50 re-check (see 7). The Unity
suites fail only where the brief said they would. Web checks pass. The owner's human gates below are still open.
The rest of this report is the morning run; section 7 holds the re-check.
Tree: `feature/phase7-unity-conversion`, nothing committed. The tree also holds the owner's unrelated work (tutorial, release-1 content).

## 1. Commands and counts

| Command | Result |
|---|---|
| `tools/ci/run.sh all` | morning: **FAIL (exit 1)** at `lint`: `unity-lint: 50 lỗi, 0 cảnh báo`. lint's own unit tests: 71 OK. `run.sh repo` run on its own: 0 problems (BUILD-OUTPUT, CONTENT, ICONS, LANG, META ok). `run.sh rotate` run on its own: OK |
| `unity test Athanor --mode EditMode` | 870 total, **867 passed, 3 failed** (all expected, see 2) |
| `unity test Athanor --mode PlayMode` | 23 total, **22 passed, 1 failed** (expected) |
| `python3 tools/vault/build_vault.py` | 262 types, 764 tests, 563 notes. Content Health: Problems: none |

`run.sh unity` stops after EditMode (`set -e`), so PlayMode was run on its own with `-o`.

## 2. Failures and causes

Expected (not caused by the sound work; do not re-record):
- EditMode `GoldenShotTests.Render_Shot_MatchesTheGoldenImage("title.settings")`: title.settings.en differs by 5.307 (expected 0). Cause: the intended Settings scroll layout. Waits for owner approval of the screenshots in 4.
- EditMode `GoldenShotTests.Render_Shot_MatchesTheGoldenImage("pause.menu")`: pause.menu.en differs by 6.796. Cause: the intended two-column pause layout. Waits for owner approval.
- EditMode `TutorialStepsBakeTests.EveryStep_Rects_EqualTheBaseline`: "areas of 1.4, expected 3 but was 1". Cause: the owner's tutorial work in progress.
- PlayMode `TutorialTraceTests.Tutorial_AutoDriven_MatchesBaseline`: line 6 of tutorial_trace.txt, `(holes 3)` expected, `(holes 0)` actual. Same cause.

**Unexpected: lint (CI gate red), 50 errors, none in the baseline.** Owner: unity-gameplay-engineer. **Fixed, see 7.**
- UL004 (`??` on a UnityEngine.Object; Unity's fake null defeats it): `Athanor/Assets/Editor/Shared/SfxLibraryBuilder.cs:49`, `:62`, `:66`
  (`host.GetComponent<X>() ?? host.AddComponent<X>()`).
- UL001 (component lookup in Update): `Athanor/Assets/Scripts/Game/Support/SoundDirector.cs:36` (`game = GetComponent<GameManager>()` inside `Update`).
- UL101 (test without an assertion; the asserts are in a helper the lint does not see): `Athanor/Assets/Tests/EditModeGame/SoundPlanTests.cs:20, 29, 41, 60, 71, 83`.
- UL100 (test name is not Method_Condition_Result), 40 tests: `AmbienceSpotsTests.cs:43,60,68`; `LoopPlayerTests.cs:32,49,57,65,73,80`;
  `PauseTests.cs:142`; `ScrollRowsTests.cs:84`; `SettingsScrollViewTests.cs:52,72`; `SfxBakeTests.cs:10`; `SfxPlayerTests.cs:31,44,52,62`;
  `SfxTests.cs:14,23,42,56,68,78,87,95`; `SoundBakeTests.cs:10`; `SoundPlanTests.cs:29,41,50,60,71,83,90,102`;
  `TutorialStepsBakeTests.cs:81,91`; PlayMode `SfxTraceTests.cs:61,84,100`.
  Full list: `tools/ci/run.sh lint`.

## 3. Build and web checks

- Release build `Athanor/Build/web`: `WebBuild.Build --allow-dirty-build` exit 0, "13 MB in 1 s". Bee found it up to date: the 00:17–00:19 build is newer than every runtime source (newest: Main.unity 00:18:52).
  The "1 errors" in the summary line comes from the build report; the log shows no error line.
- **Size: Build/ + index.html = 13,786,984 B, under the 14,000,000 B ceiling with 213,016 B to spare.** (data 6,285,058; wasm 7,372,028; framework 74,558; loader 48,779; index.html 6,561)
- Dev build `Athanor/Build/web-dev`: `WebBuild.BuildDev` exit 0, rebuilt 06:34.
- `node tools/web/loadsmoke.mjs http://127.0.0.1:8765/web/ …/loadsmoke 6`: loaded in 0.7 s, 67 messages, **0 errors**, exit 0.
- `node tools/web/soundcheck.mjs audio http://127.0.0.1:8765/web/ …/audio` (release, Chrome `--autoplay-policy=user-gesture-required`). All checks ok:
  - No "AudioContext was not allowed to start" before or after the first click (0 and 0). The player logs "Audio context resumed after 0.155 seconds."
    Caveat: headless Chrome reported the context `running` before any click, so this flag does not enforce the autoplay block in headless. The phone and desktop playtest must confirm it on a real browser.
  - No source starts before the first click (started 0). After the click, 1 live source.
  - Hidden tab (`document.hidden` and the `visibilitychange` that `Athanor.jslib` listens to): live sources 1 → 0, via a `stop`. Shown again: one new `start`, live 1. AudioMute pauses and resumes as specified.
- `soundcheck.mjs evidence` (dev build): the Language row at (375,142) logs `[loc] vi`. Two wheel steps scroll the list by one row (Camera sway shows). Quit at (244,210) reaches the game (`[pause] quit`). Resume at (244,138) closes the menu. No console errors.

## 4. Evidence (`production/qa/evidence/sound-2026-12-01/`, 1280x720, from the web builds)

| File | What I saw |
|---|---|
| `title_settings_en_top.png` | Language "English", Sound effects 8 (8 gold pips), Music 7. Scroll thumb at the top of the bar, Reset progress and Back below the lower divider |
| `title_settings_en_scrolled.png` | after 2 wheel steps: Sound effects, Music, Camera sway "On". Thumb moved down |
| `title_settings_vi_top.png`, `title_settings_vi_scrolled.png` | "Cài đặt": Ngôn ngữ / Âm thanh / Nhạc, then Lắc camera "Bật". "XÓA TIẾN TRÌNH", "Quay lại". No clipping |
| `pause_menu_en.png` | two columns: Resume / How to play (greyed) / "Only from the title" / Quit to title; Sound: 8, Music: 7. No Vibration on desktop |
| `pause_menu_vi.png` | Tiếp tục / Cách chơi / "Chỉ có ở trang chủ" / Về trang chủ; Âm thanh: 8, Nhạc: 7 |
| `effect_poof_fizzle_peak_en.png` | two grey poof clouds over a fizzled pair with "NEW HINT" (depth 1) |
| `effect_collect-burst_reaction_start_en.png`, `effect_collect-burst_reaction_peak_en.png` | gold ring burst with rays over the Sulfur hub, "+132" |
| `effect_implosion_discovery_peak_en.png`, `effect_implosion_discovery_late_en.png` | Dragon Blood discovery, cutscene not skipped: a white implosion ring with sparks at the cauldron rim, under the screen flash |
| `effect_holy-pillar_discovery_rise_en.png`, `effect_holy-pillar_discovery_peak_en.png` | the orange light pillar rising from the rim under the bottle, rays behind it, "New Discovery / Dragon Blood" |

The effect shots are English only, because the effects carry no text. The implosion and pillar shots are PNG files converted from jpeg q95 frames: fast capture was the only way to catch the implosion frames.
Side observation for localizer-vi / content-designer: in `pause_menu_vi.png` the hand cards still show the English names "Wyrm Fang", "Sunbloom", "Deep Tear", "Moondust". This is probably the release-1 content in progress.

Raw frames (about 700 MB): `evidence/raw/`, `film/raw/`, `film2/raw/`. **Deleted** (checked 2026-12-01 18:58; the empty `audio/raw/` was removed too).
The folder now holds 6.4 MB: the shots above plus `report.json` and `console.txt` per run.

## 5. Web scripts changed (tools/web)

- `webtest.mjs`: Language (375,178) → (375,142) everywhere; Reset progress (320,213) → (320,223) (top 219, spec 1.1);
  `RESUME` (320,138) → (244,138), `QUIT` (320,210) → (244,210). `QUIT_YES`/`QUIT_NO` and Back (320,244) are unchanged.
- `mainhd2d.mjs:108`: SWAY_OFF now sends two wheel-down steps over the dialog, takes `settings-scrolled-<vp>`, then clicks Camera sway at (375,198).
- `descents.mjs:87` (375,146): Language cell 129..155, so it still hits Language. Left unchanged.
- New `soundcheck.mjs` (modes `audio`, `evidence`; `FILM_ONLY=1` films Ignites with the scripted player off during the chain, because it skips every cutscene).
- `webtest.mjs`, `mainhd2d.mjs` and `descents.mjs` were **not** run end to end after the edit. `soundcheck.mjs` exercised the same coordinates, except the Camera sway click at (375,198).

## 6. Owner human gates still open

1. **Listening pass**: every file listed in `design/audio/sfx-cues.md` and `design/audio/sound-direction.md` (the cues plus the music and bed tracks). Check levels, loops, the stinger landing on the implosion peak, and the scene-driven intro music (silent in scene 5).
2. **Approve the new effect look**: poof, collect-burst, implosion, holy-pillar (the shots in 4).
3. **Approve the Settings and Pause screenshots** (in 4). After that, re-record the goldens `title.settings.*` and `pause.menu.*`, and the two GoldenShotTests go green.
   **Done 2026-12-01 evening:** the owner asked to re-record; `GoldenShots.WriteAll` rewrote only `title.settings.{en,vi}` and `pause.menu.{en,vi}` (the other 30 are byte-identical). `GoldenShotTests`: 17/17 pass.
4. **Playtest depth 1–5 on desktop and on a phone**: audio unlock on the first tap, tab switch mutes, vibration on descent (phone only), the Vibration row in Settings and Pause, drag-scroll of Settings on touch.

## 7. Re-check, 2026-12-01 evening

| Command | Result |
|---|---|
| `tools/ci/run.sh lint` | `unity-lint: sạch` |
| `tools/ci/run.sh all` | **exit 0** (repo: 0 problems; rotate OK) |
| `unity test <abs>/Athanor --mode EditMode` | 870 total, **867 passed, 3 failed**: the same three as in 2 |
| same, after the golden re-record (gate 3) | 870 total, **869 passed, 1 failed**: `TutorialStepsBakeTests.EveryStep_Rects_EqualTheBaseline` (tutorial in progress) |
| `unity test <abs>/Athanor --mode PlayMode` | 23 total, **22 passed, 1 failed**: `TutorialTraceTests`, `(holes 3)` expected, `(holes 0)` actual, as in 2 |
| `python3 tools/vault/build_vault.py` | 262 types, 764 tests, 563 notes |

- 48 of the 50 lint errors were already fixed in the tree before the re-check. The last two (UL100) were renamed in
  `TutorialStepsBakeTests.cs`: `Holes_HaveOneObjectPerRegion` → `HoleOf_EveryRegion_IsNamedAfterIt`,
  `Slots_AreTheBenchTiles` → `SlotOf_BenchRegion_IsItsTileIndex`. Both pass.
- Still nothing committed, by the owner's choice. The lint fixes cannot go in a commit of their own: the two renamed tests belong to the
  tutorial work in progress, and the other 48 are in the uncommitted sound code. They go with those commits.
- The index already holds a staged rename `worldseed.asset.meta` → `worldseed_flowing.asset.meta` (not part of this work). Check the index before committing.
- `run.sh unity` stays red until the owner finishes the tutorial (`TutorialStepsBakeTests`, `TutorialTraceTests`). The two golden failures are fixed (gate 3).
