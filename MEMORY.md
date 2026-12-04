# MEMORY: Athanor change history

Running change log for the owner and for Claude sessions that open this repo cold. Newest entry first. Facts only; every line
traces to a commit, a file in the tree or a decision in `docs/ATHANOR.md`. "Unverified" means no evidence was found in files or git.

To add an entry (after every task group):
1. Put a dated block at the top of the Change log: commit hash and one line, or "uncommitted" with the touched areas.
2. Update Current state if a plan task changed status; add any new decision to `docs/ATHANOR.md` § 4 and point to it from here.
3. Run the update procedure at the bottom (vault, graphify).

## Current state (as of 2026-12-04)

- Branch `feature/handover-completion` (not pushed). The handover backlog is the source of truth: `docs/handover/BACKLOG.md`
  (every row DONE or BLOCKED) with its decisions in `docs/handover/DECISIONS.md` (D01-D20).
- Version 0.6.0 (Release 2: 100 depths, landings at 10/30/60, 6 catalysts at most, events to depth 100; `CHANGELOG.md`).
  Tests on 2026-12-04: EditMode 957/957, PlayMode 26/26 (`results/r2-final-editmode.xml`, `results/r2-final-playmode.xml`);
  `tools/ci/run.sh all` green.
- Release build 13,808,834 B, under the 14,000,000 B ceiling (measured on this Mac; D13: another machine measured 224 KB more).
  Balance, target-curve sweeps and size: `production/qa/evidence/r2-balance/`; web checks: `production/qa/evidence/r2-web/`.
- Target curve: 300/1,500/7,500/37,500 then x1.05 a depth (D18, D20): only the steep start keeps the owner's 60-70% win target;
  making long runs common is the owner's call (D20).
- Blocked on the owner: the 5x5 bench and top-down camera (B22, D19) and the human-only checks H01-H06 (H06: rerun mainhd2d
  shake and autoplay on an idle machine; the B32 build failed the same way on the same night).
- Graphify map `graphify-out/GRAPH_REPORT.md` 2026-12-03: 3722 nodes, 13585 edges, 138 communities.

### State at 2026-11-26 (template refactor, kept for history)

- Branch `feature/phase7-unity-conversion`, HEAD at `58c5eb4b` (2026-11-26, tutorial dim blocks clicks; on `8da87681` and `efd6a699`, the art-library fix) on top of the automation-set commits. The Unity template refactor is **committed**:
  stages 0-3 in `2d7cb831`, stages 4-7 in `0d14b2d3` (605 paths, most of them `vault/` and `graphify-out/`). Tests were re-run on 2026-11-26 after the fix:
  EditMode 681/681, PlayMode 12/12, `tools/ci/run.sh all` green (see the change log; the remote CI run is not confirmed).
- Plan: `.claude/2026-11-24-unity-template-refactor.md` (stages 0-7, tasks 0-29; a copy is at
  `docs/superpowers/plans/2026-11-24-unity-template-refactor.md`). Decision record: `docs/architecture/adr-0001-unity-managers-and-content-assets.md`
  (status: Accepted, owner, 2026-11-24).
- What the refactor replaced:
  - `Athanor.Core` assembly -> `Athanor.Gameplay` (`Athanor/Assets/Scripts/Gameplay`, rule models stay plain C#). `Scripts/Core` and `Scripts/Data` are gone.
  - `GameFlow` -> `GameManager` (`Scripts/Game/Boot/GameManager.cs`, staged rename) plus five managers in `Scripts/Game/Managers/`
    (`ContentManager`, `SaveManager`, `LocalizationManager`, `ProgressManager`, `RunManager`, base `Singleton.cs`).
  - `Resources/content.json` -> one ScriptableObject asset per entry under `Athanor/Assets/Content/` (+ `GameRules.asset`, `ContentDatabase.asset`);
    `tools/content/snapshot.json` is the generated copy for Python/Node tools.
  - Scene-object tutorial steps (`TutorialStep`, `TutorialArea`) -> `Athanor/Assets/Content/Tutorial/Tutorial.asset` run by `TutorialManager`.
  - dotnet retired: `tools/CoreTests` and `tools/CoreReports` deleted; balance reports are `Athanor/Assets/Editor/Balance/BalanceReports.cs`; CI job `unity-tests` (`.github/workflows/ci.yml`; `MIN_TESTS: 600` is the CI minimum-pass setting, not a test result).

Plan tasks against the tree (evidence = file or git; the suites passed on 2026-11-26 at `efd6a699`, see the change log):

| Tasks | Status | Evidence |
|---|---|---|
| 0 ADR | done, committed | ADR file added in `2d7cb831`; decisions in ATHANOR.md § 4 (2026-11-24) |
| 1-3 report and trace baselines | done, committed | `production/qa/evidence/refactor/baseline/*.txt` (6 reports), `Tests/PlayMode/Baselines/*` (autoplay seeds 11/22/33, `tutorial_trace.txt`) |
| 4 delete Data prototype | done, committed | `Scripts/Data` and `Editor/TempImport` absent |
| 5 Core -> Gameplay | done, committed | renames R099 in `2d7cb831`; `Scripts/Core` absent |
| 6-8 Unity-only tests, balance in Editor, dotnet deleted | done, committed | `Editor/Balance`, `Editor/Simulation`, `tools/CoreTests` absent, `ci.yml` job `unity-tests` |
| 9-13 content assets, snapshot, content.json deleted | done, committed | `Content/` asset folders, `Tests/EditMode/Content*Tests.cs`, `tools/content/snapshot.json`, `Resources/content.json` absent |
| 14-18 Singleton, GameManager, 5 managers | present, in `0d14b2d3` | `Scripts/Game/Managers/` untracked; `GameFlow.cs -> GameManager.cs` staged; `Managers` object in `Main.unity` |
| 19 PlayMode second-session / clean boot | present, in `0d14b2d3` | `Tests/PlayMode/ManagerBootTests.cs`, `SingletonTests.cs` (PlayMode 12/12 passed on 2026-11-26) |
| 20-24 tutorial as data | present, in `0d14b2d3` | `Tutorial.asset`, `TutorialSequence.cs`, `TutorialTypes.cs`, `TutorialManager.cs`; `TutorialStep.cs`, `TutorialArea.cs`, `TutorialStepsMigration.cs` deleted (staged); `Main.unity` has 0 `Step ...` objects (30 at HEAD) |
| 25 Inspectors | present, in `0d14b2d3` | `Editor/ManagerInspectors.cs`, `Editor/Content/ContentInspectors.cs`, `Editor/TutorialSequenceEditor.cs`, `Scripts/Gameplay/Content/ContentValidation.cs` |
| 26-27 tooltip and view grids in the Inspector | partly, in `0d14b2d3` | `Tooltip.cs` and other `Ui/*View.cs` modified; which grids moved is unverified |
| 28 documents, agents, vault | present, in `0d14b2d3` | `CLAUDE.md`, `README.md`, `docs/ATHANOR.md`, six `.claude/agents/*.md`, `.claude/docs/agent-roster.md`, `vault/` modified. `Athanor/Execution_Plan.md` still exists (plan says ask the owner before deleting) |
| 29 final gate | partly done | test counts recorded (EditMode 681/681, PlayMode 12/12, 2026-11-26); still no web-build size or web-check evidence; ATHANOR.md § 6 figures not updated by this refactor as far as seen |

Other state: `production/session-state/active.md` is stale (2026-11-18, Phase 6 Task 5); do not trust its "current task". Graphify map
`graphify-out/GRAPH_REPORT.md` is dated 2026-11-26: 2947 nodes, 10151 edges, 120 communities.

## Change log

### 2026-12-04 (handover phase 2, branch `feature/handover-completion`)
- Rules: `ContentDb.TargetFor` grows past the listed targets by `targetGrowth` (long, saturating; H10), `catalystSlots` (H9),
  `checkpointDepths` and `Checkpoint`; 100 depth names (en asset, vi `depth.N.name`).
- Game: Begin asks "From the top / From depth n" when a landing is kept (`Save.CheckpointKey`); fanned 8-card hand keeps its
  lettering on its own card (B34, `CardView.TextInset`).
- Balance: new `depths` report; `events` report bounded to the depths runs reach; per-depth lines trimmed (`ByDepth`).
- Commits `c2483c29`, `c6414ba9` (B20), `eaed62ff` (B23), `47677fb9` (B21), then docs and version.

### 2026-12-03 (handover: `docs/handover/BACKLOG.md`, branch `feature/handover-completion`)
- Rules: free-mixing invariants fuzzed with fixed seeds (`RunInvariants`), a run as recorded moves (`RunAction`, `RunSave`), run codes
  (`SeedCode`), the run of the week (`WeeklyRun`, `GameClock`), `Profile.Level`; hint events draw once from the event dice.
- Game: save after every move and Continue on the title; run code in pause and summary, `?seed=`; weekly ask; Effects switch in
  Settings; an ending line per WorldSeed; five empty TMP font assets removed; vi "hạt giống" in the ending.
- Release: 0.5.0 and its changelog; six balance reports and size (B31, over the ceiling, D13); five web checks green (B32).
- Tests: EditMode 934/934, PlayMode 25/25. Commits `6ce2522e`..HEAD on the branch, one per backlog row.

### 2026-12-01 (sound in game, four effect sheets redrawn; uncommitted)
- Plan `docs/superpowers/plans/2026-11-29-athanor-sound-design.md`; decisions `docs/ATHANOR.md` § 4 2026-11-30 and 2026-12-01 (sound in scope, ceiling 14,000,000 B, Settings scroll view, pause rows, `DepthCleared` pulse in `Descend()`, intro music by scene index, sheets redrawn with beanfx).
- Code: `Support/Sfx.cs`, `SoundPlan.cs`, `SfxPlayer.cs`, `LoopPlayer.cs`, `SoundDirector.cs`, `AmbienceSpots.cs`, `Ui/ScrollRows.cs`; call sites in `IgniteSequence`, `ReactionCutscene`, `GameManager`, `BenchView`, views; `Editor/Shared/SfxLibraryBuilder.cs`, `Editor/SettingsScrollTool.cs`, `Editor/FlipbookImporter.cs` (reads `meta.beanfx`).
- Assets: 38 WAVs in `Athanor/Assets/Audio` from `tools/sound` (SFX via vendored beanfx `sfx.py`, music/beds via `synth.mjs`); `Art/Fx/Sheets` poof, collect-burst, implosion, holy-pillar from `tools/fx/*.py`.
- Tests: EditMode 867/870, PlayMode 22/23. Failing: goldens `title.settings`, `pause.menu` (intended, awaiting owner approval), `TutorialStepsBakeTests.EveryStep_Rects_EqualTheBaseline` and `TutorialTraceTests.Tutorial_AutoDriven_MatchesBaseline` (owner's in-progress tutorial work). Lint 2 left, both `TutorialStepsBakeTests:81,91`.
- Build 13,786,984 B (ceiling 14,000,000); audio 2,306.6 KiB at Unity's Vorbis floor. Sign-off `production/qa/sound-signoff-2026-12-01.md`.
- Graphify rebuilt: 3496 nodes, 12461 edges, 128 communities.

### 2026-11-26 (tutorial: a dark step always blocks clicks)
- `58c5eb4b` feat(tutorial): `TutorialManager.Blocks(step)` = `dark || lockPad`; `lockPad` and `readPad` switch on it, so the dim never lets a click through outside the `TutorialHole` windows.
  No current step changes (all 28 dark steps already had `lockPad` on; 2.7 and 5.3 are the only light steps). `TutorialFlowTests` gained 2 `Blocks_*` tests; the `lockPad` hint in `TutorialTypes.cs` was reworded.
  The commit also carries the owner's `Tutorial.asset` edit: steps 1.1-1.3 light `Fixed` areas instead of `View`/`ScriptTile` (1.3 went from 3 lit windows to 2).
  Baselines re-recorded to match: `tutorial_lit_baseline.json` (1.1, 1.2, 1.3, read from `TutorialManager.Holes()` at run time) and `tutorial_trace.txt` line 5 (`holes 3` -> `holes 2`).
- Tests: EditMode filter `Tutorial` 50 passed / 0 failed (it was 49/50 on the stale baseline); PlayMode 12 passed / 0 failed. Full EditMode, `tools/ci/run.sh all` and `tools/ci/run.sh unity` not run; no screenshot of steps 1.1-1.3 yet.
- uncommitted: `python3 tools/vault/build_vault.py` run (231 code types, 617 tests, 511 notes; touched `TutorialManager.md`, `TutorialStepDef.md`, `TutorialFlowTests.md`, `Tests Index.md`, `_index/Symbols.md`).
  Graphify `--update` of `Athanor/Assets`, code-only (4 changed files re-extracted: `TutorialManager.cs`, `TutorialTypes.cs`, `TutorialFlowTests.cs`, `tutorial_lit_baseline.json`; 98 old nodes replaced by 133):
  2947 nodes, 10151 edges, 120 communities (was 2930 / 10218 / 110). Edges fell by 67 while nodes rose by 17; the cause is not checked (replace-on-re-extract drops the old edges of the re-extracted files). Communities were re-clustered and named by majority of the old names.
  263 sprites and docs reported as changed got no semantic pass (project rule). `Athanor/Assets/graphify-out/` cache deleted.
- Left alone on purpose: `Athanor/Assets/Settings/UniversalRenderPipelineGlobalSettings.asset` was changed by Unity when the Editor reopened and is not part of this work.

### 2026-11-26 (art library fix, task-group close)
- `efd6a699` fix(art): `ArtLibrary.asset` had lost all five font refs (`title`, `body`, `label`, `tiny`, `crux`) since `49ebb63a`; rebuilt with `ArtLibraryBuilder.RefreshBatch` (269 sprites).
  15 stray placeholder PNGs (13 in `Art/Fx`, 2 in `Art/Icons`, added by `3bcd3c40`) duplicated UI sprite names and were removed (library 284 -> 269 distinct names).
  The 844c6937 golden-shot baselines had been recorded with the font-less library (unreadable text), so 22 PNGs under `production/qa/evidence/phase7/baseline/golden/` were re-recorded;
  9 of them are byte-identical to the 2026-11-19 baselines (`606f6967`). Fixes `DepthLayerTests.ArtLibrary_MainScene_HasEveryDepthArtSpriteOnce`, `HotPathTests.Tick_PotencyRunsIntoTarget_SwapsTheWordAwayAndBack`,
  and the two `LabelLineBoxTests` Vietnamese half-leading tests.
- Tests after the fix: EditMode 681 passed / 0 failed / 0 skipped; PlayMode 12 passed / 0 failed; `tools/ci/run.sh all` green (71 lint unit tests, lint clean, `check_repo` 0 problems, rotate in sync).
  Before the fix: EditMode 677/681 (those 4 failures). Remote CI (`unity-tests`) not run.
- uncommitted: `python3 tools/vault/build_vault.py` run (231 code types, 615 tests, 511 notes; touched `vault/Agents/Agents Index.md`, `Skills Index.md`, `Phases/Phases.md`, new `agent.scene-diff-reviewer.md`,
  which the vault had not picked up since the automation-set commit). Graphify `--update` of `Athanor/Assets`, code-only (2 changed C# files re-extracted, 1 deleted file pruned: `ContentFieldMigration.cs`):
  2930 nodes, 10218 edges, 110 communities (was 2932 / 10233 / 116); needed the force write because the pruned file shrank the graph. Images and docs got no semantic pass (project rule).

### 2026-11-26 (automation set, DOTween decision, this file)
- `MEMORY.md` created; `.gitignore` now ignores `Athanor/.claude/` (nested worktrees; the root pattern `.claude/worktrees/` is anchored to the repo root).
- Scene refresh (Unity CLI): `ManagerSceneMigration.RunBatch` made no scene change (Managers already complete), `Main.unity` is unchanged; `Reserialize.All` rewrote the 7 view prefabs
  (block order and float rounding only, checked by a diff reviewer). EditMode filter `SceneBakeTests|GoldenShotTests|LayoutPinTests|PrefabBakeTests|MainDepthTests`: 101 passed, golden shots 0 %.
  Evidence: `production/qa/evidence/scene-update-2026-11-26/` (copies of the baseline golden PNGs, EN and VI).
- Hooks added in `.claude/settings.json`: `guard-scene-files.sh` (PreToolUse Write|Edit; blocks text edits to `.unity` / `.prefab`, override `ATHANOR_ALLOW_SCENE_EDIT=1`) and
  `unity_lint.py --hook` (PostToolUse Write|Edit; exit 2 on lint errors in the edited file). Both were run with a passing and a failing input.
- Skills `/scene-refresh` and `/log-change`, agent `scene-diff-reviewer`, and `.mcp.json` (context7; github over HTTP, needs `GITHUB_PERSONAL_ACCESS_TOKEN` in the environment).
- 2026-11-27: **DOTween migration done** (decision 2026-11-26, `docs/ATHANOR.md` § 4). DOTween comes from the owner's Asset Store download (`DOTween HOTween v2.unitypackage`, GUIDs kept) into
  `Assets/Plugins/Demigiant/DOTween` (DLL, XML, readme, `Modules/DOTweenModuleUtils.cs`). `Support/Motion.cs` was rewritten (`Seq`, `Group`, `Delay`, `Custom`, `Wait`, `ToYieldInstruction`, `StopOn`, `ResetStatics`);
  the views, `IgniteSequence`, `SimpleCutscene`, `GameManager`, `GoldenShots` and 5 test files moved over; PrimeTween is gone from code, three asmdefs, `manifest.json`, `packages-lock.json` and the `.tgz` was deleted.
  `Assets/csc.rsp` defines `DOTWEEN_NOPHYSICS` / `DOTWEEN_NOPHYSICS2D`. EditMode 683 passed, 0 failed; PlayMode 12 passed, 0 failed; golden shots and the three autoplay traces plus the tutorial trace unchanged.
  Not done: a WebGL build and its size against the 11,824,672 B ceiling; `CREDITS.md` says the DOTween licence text was not read. Not edited: the two frozen 2026-11-24 refactor plans, which still name PrimeTween.
- Not done on purpose: the SessionStart `detect-gaps.sh` warnings ("sparse design docs", "no production planning") are expected for a project documented in `docs/ATHANOR.md` and `vault/`; switching them off means
  changing `modes.workflow` in `project.yaml`, an owner decision.

### 2026-11-26 (`0d14b2d3`): refactor stages 4-7
- Stage 4: `Singleton<T>`, `GameManager` (renamed from `GameFlow`, same GUID), `ContentManager`, `SaveManager`, `LocalizationManager`,
  `ProgressManager`, `RunManager`; edits to `Boot/IgniteSequence.cs`, `Boot/Save.cs`, `Support/Loc.cs`, `Support/Art.cs`, `Support/Palette.cs`, `Support/Anim.cs`, `Ui/*View.cs`.
- Stage 5: `TutorialSequence` asset and types; `Tutorial/TutorialManager.cs` (was `Cutscene/TutorialController.cs`), `Tutorial/TutorialHole.cs`, `TutorialSettings.cs` moved; `TutorialTests.cs` moved to `Tests/EditModeGame`.
- Stage 6: Inspectors (`ManagerInspectors`, `ContentInspectors`, `TutorialSequenceEditor`), `ContentValidation` + `ContentValidationTests`.
- Stage 7: `CLAUDE.md`, `README.md`, `docs/ATHANOR.md`, agents and roster updated; vault and graphify regenerated.
- Tests touched: `Tests/EditModeGame/*` (Tutorial*, Scene*, Pause, Loc, LayoutPin, MainDepth, GameTestSetup), `Tests/PlayMode/AutoplayTraceTests.cs`, `TutorialTraceTests.cs`.
- Editor/prefab side effects in the same tree: `Prefabs/Views/{Bench,CatalystChoice,Goals,Journal,RunOver,Title}.prefab`, `Scenes/Main.unity`,
  `Art/Depth/*.png.meta` (19), `Editor/{ArtLibraryBuilder,AtlasBuilder,FontBuilder}.cs`, `Settings/UniversalRenderPipelineGlobalSettings.asset`. Camera drift (y 0.125, height 0.75) was in the `Main.unity` diff earlier on 2026-11-26; it is not in commit `0d14b2d3` (checked with `git diff -U0 HEAD~1 HEAD -- Athanor/Assets/Scenes/Main.unity`). See Gotchas.
- Evidence retained: `production/qa/evidence/refactor/autoplay/`, `production/qa/evidence/refactor/web/` (untracked).

### 2026-11-25: `2d7cb831` refactor stages 0-3 (commit message is generic: "Refactor code structure...")
- ADR-0001 and the refactor plan files; `Core` -> `Gameplay`, `Scripts/Data` deleted, `content.json` replaced by definition assets (254 `.asset` files under `Content/` today)
  (materials, recipes, catalysts, aspects, events, goals) + `GameRules`/`ContentDatabase`; `BalanceReports` and `Sim` moved into the Editor;
  `tools/CoreTests` and `tools/CoreReports` deleted; `ci.yml` and `tools/ci/run.sh` moved to Unity tests; baselines recorded.
  1,116 paths (mostly assets and vault).

### 2026-11-24
- `844c6937` feat(refactor): core C# refactoring priority plan; CI-blocking test failures fixed; golden-shot baselines under `production/qa/evidence/phase7/baseline/golden/`; lint `assertion_regex` updated.
- `49ebb63a` Texture import settings: Depth textures Bilinear -> Point, fog wrap Clamp; added `CheckSprites`, `FixCandleImport`; removed `DiagTest`.

### 2026-11-23
- `7dba5cef` "update": vault regeneration, vault notes for the editor-side Json* import types (157 files).
- `ebfa3a22` feat(rarity): 6 material tiers plus WorldSeed.
- `12bf3612` Arrange/Act/Assert markers in all Unity tests; `3bcd3c40` test commands -> `unity test EditMode`, art roots moved to `Assets/Art/...`; `95c8be51` code refactor.

### 2026-11-19 to 2026-11-20 (Phase 7 Unity conversion, before this refactor)
- 2026-11-20: tutorial steps became scene objects (`6622f350`, `4099d480`; later superseded by `Tutorial.asset`); Phase 7 merged into ATHANOR.md (`cbce4090`); layout and depth numbers into prefabs and the scene (`af3f1f11`, `0a47bc64`, `4c2d7992`); idle frames allocate nothing (`e4e28d75`).
- 2026-11-19: `ScreenFlow` (`96d9c19e`), `IgniteSequence` (`14141ecd`), `GameRules` block (`334c1fb7`), lint rules (`a4d33092`), statics reset at play start (`a0c4808e`); devlogs folded into ATHANOR.md (`51042948`, vault `7a7c3041`).

## Decisions and rulings

Dated decisions live in `docs/ATHANOR.md` § 4 "Decisions in force"; not duplicated here. The ones this refactor relies on:
- ADR-0001: `docs/architecture/adr-0001-unity-managers-and-content-assets.md`; its three ATHANOR.md lines are dated 2026-11-24 (Gameplay assembly + managers; content as assets; dotnet retired + `TutorialSequence`).
- 2026-11-19 Phase 7 lines (rule numbers in `GameRules`, statics only from the lint allowlist) and 2026-11-20 Phase 7 close / non-goals.
- 2026-11-18: the owner commits, agents never do (also in CLAUDE.md "Collaboration Protocol").
- CI rules and the case-to-check map: `docs/ATHANOR.md` § 5; the lint rules that actually exist are UL000-008, UL100-105, UL200-204, UL300-301.

## Gotchas

- Tween library: DOTween, through `Motion` only. Without `Modules/DOTweenModuleUtils.cs` DOTween logs `[Error] Couldn't load Modules system` at its first `Init`, which fails the first PlayMode test that logs; keep that file and the `csc.rsp` physics defines. Every helper must call `SetEase` (DOTween's default ease is OutQuad, not Linear).
- `unity test` / `unity run` with the bare project name `Athanor` may open a different checkout (found in a worktree: 0 tests found and reported as pass). Pass the absolute project path, `/Users/bunker/Desktop/New Folder/Athanor`. The refactor worktree named in earlier notes (`unity-template-refactor-32f3f3`) is no longer registered in `git worktree list`; the work is in the main checkout.
- The `unity run` wrapper adds `-quit`; passing `-quit` again exits with code 6. Batch form: `unity run Athanor -- -executeMethod <Type.Method>`. Editor must be closed (project lock). Unity wipes `Temp/` on start: write batch reports elsewhere.
- Batch saves of `Athanor/Assets/Scenes/Main.unity` rewrite Camera `y: 0.125` / `height: 0.75` and four light `m_LocalPosition` values. After every scene-migration batch run `git diff -U0 Athanor/Assets/Scenes/Main.unity` and revert those lines. It was present in the uncommitted `Main.unity` diff on 2026-11-26 and is gone from commit `0d14b2d3`; the rule still holds for the next batch run.
- Enter Play Mode Options has domain reload off: statics survive Stop/Play, so singletons and allowlisted statics reset at `SubsystemRegistration`.
- Art exporter drift: do not run `node tools/art/export.mjs` (re-encodes PNGs, changes `layout.json`); use `node tools/art/export-depth.mjs` alone (from `production/session-state/active.md`; re-check before relying on it, the file is stale).
- Never edit `.unity`/`.prefab` as text; move scripts with `git mv` of the `.cs` and `.meta`; renamed serialized fields need `[FormerlySerializedAs]` (UL301).
- `unity test` writes `test-results.xml` at the repo root (gitignored) and EditMode then PlayMode overwrite the same file; pass `-o <path>` per mode to keep both reports. It prints only a one-line summary, so read the XML for counts.
- Batch `-executeMethod` needs the full namespaced name for editor tools, e.g. `Athanor.EditorShared.GoldenShots.WriteAll` (`GoldenShots.WriteAll` alone exits 1: class not found). `ArtLibraryBuilder.RefreshBatch` has no namespace.
- `ArtLibraryBuilder` writes null fonts without any warning when the font assets fail to load, which is how the library lost its fonts unnoticed (see `efd6a699`). After any refresh, check that `ArtLibrary.asset` `title/body/label/tiny/crux` are not `{fileID: 0}`.
- Golden baselines can silently bake in a broken state: when the four Vietnamese or any text shot changes, look at the image before re-recording.
- Graphify drops a cache folder `Athanor/Assets/graphify-out/` (untracked) on every scan of that root; Unity would import it, so delete it after each run. A full-corpus report header needs a full `detect`, not the incremental one (the incremental run says "2 files").
- A `[SerializeField]` added with an initializer is not in prefabs saved before it: the prefab's imported copy keeps the default of
  its last import, so changing the initializer later moves nothing, in tests or in builds (`RunOverView.codeAt`, B32). Write the
  value into the prefab (`SerializedObject` in a one-off batch script, or `Athanor > Reserialize Views and Data`).
- Run full suites once per task group (groups 1-4, 5-8, 9-13, 14-18, 19, 20-24, 25-27, 28, 29), not per task; baseline-recording tests stay in their task.

## Update procedure

After every task group:
1. Add an entry at the top of the Change log (hash or "uncommitted", touched areas, test counts if the group ran them) and fix Current state.
2. `python3 tools/vault/build_vault.py` (generated notes are never hand-edited).
3. `/graphify Athanor/Assets --update` (full `/graphify Athanor/Assets` after renames or moves, add `--force` after deletions); record node/edge counts in the entry.
4. Before pushing: `tools/ci/run.sh all` and `tools/ci/run.sh unity`. The owner commits; agents do not.
