# MEMORY: Athanor change history

Running change log for the owner and for Claude sessions that open this repo cold. Newest entry first. Facts only; every line
traces to a commit, a file in the tree or a decision in `docs/ATHANOR.md`. "Unverified" means no evidence was found in files or git.
Older history is in git (`git log`); lasting decisions are in `docs/ATHANOR.md` § 4 (trimmed 2026-12-07, RULES.md § 1).

To add an entry (after every task group):
1. Put a dated block at the top of the Change log: commit hash and one line, or "uncommitted" with the touched areas.
2. Update Current state if a plan task changed status; add any new decision to `docs/ATHANOR.md` § 4 and point to it from here.
3. Run the update procedure at the bottom (vault, graphify).

## Current state (as of 2026-12-07)

- Branch `chore/cleanup-2026-12` (not pushed), cut from `feature/handover-completion` at `73238d0f`; working through the cleanup
  plan `/Users/bunker/Documents/SecondBrain/03-Projects/Athanor/Plans/cleanup-plan-2026-12-06.md`. The handover backlog `docs/handover/BACKLOG.md` (decisions D01-D20 in
  `docs/handover/DECISIONS.md`) has every row DONE, BLOCKED or cancelled.
- Version 0.6.0 (`project.yaml`, `bundleVersion`, `CHANGELOG.md`). The data sheets label the content 0.7.0; the version number is
  not changed (`docs/ATHANOR.md` § 4, 2026-12-05).
- Tests on 2026-12-07: EditMode 1009/1009, PlayMode 28/28; `tools/ci/check_repo.py` 0 problems.
- Release build 13,808,834 B (2026-12-04), under the 14,000,000 B ceiling (D13: another machine measured 224 KB more).
  Evidence: `production/qa/evidence/r2-balance/`, `production/qa/evidence/r2-web/`.
- Several 2026-12-04 owner decisions in `docs/ATHANOR.md` § 4 are marked "to be implemented" (run-based only, swap screen, Descent
  cap, rarity floor, timed catalysts/aspects); check the code before relying on any of them. Some are in (`GameRules.asset`
  `eventEvery: 5`, `targetGrowth: 1.1`). The 5x5 bench (B22) is cancelled (owner, 2026-12-04).
- Blocked on the owner: the human-only checks H01-H06 in `docs/handover/BACKLOG.md` (H05 push/PR/CI; H06 rerun mainhd2d shake and
  autoplay on an idle machine).
- `Athanor/Execution_Plan.md` and the two tutorial-steps plan/spec files were deleted 2026-12-07 (owner yes; history in git).
  Commit `87512c7f` has a non-conventional title (UL300); it is on the remote, so it stays.
- Graphify map `graphify-out/GRAPH_REPORT.md` 2026-12-05: 3782 nodes, 14372 edges, 130 communities.

## Change log

### 2026-12-07 (cleanup branch `chore/cleanup-2026-12`)
- Pending work committed on `feature/handover-completion`: `b74bc011` (sound listener, storm glass recipe, catalyst icons,
  `pinned_note` depth), `bb18114e` (sim source), `d26b6e4c` (docs), `73238d0f` (12 golden shots re-recorded).
- `ed730a2f`: `*.pyc` and `graphify-out/cache/` no longer tracked (files stay on disk).
- uncommitted: `MEMORY.md` trimmed (193 -> under 100 lines); one tutorial line moved to `docs/ATHANOR.md` § 4; § 7 item 4 says 0.6.0.

## Decisions and rulings

Dated decisions live in `docs/ATHANOR.md` § 4 "Decisions in force" (ADR-0001: `docs/architecture/adr-0001-unity-managers-and-content-assets.md`);
not duplicated here. CI rules and the case-to-check map: `docs/ATHANOR.md` § 5.

## Gotchas

- Tween library: DOTween, through `Motion` only. Without `Modules/DOTweenModuleUtils.cs` DOTween logs `[Error] Couldn't load Modules system` at its first `Init`, which fails the first PlayMode test that logs; keep that file and the `csc.rsp` physics defines. Every helper must call `SetEase` (DOTween's default ease is OutQuad, not Linear).
- `unity test` / `unity run` with the bare project name `Athanor` may open a different checkout (0 tests found and reported as pass). Pass the absolute project path, `/Users/bunker/Desktop/New Folder/Athanor`.
- The `unity run` wrapper adds `-quit`; passing `-quit` again exits with code 6. Batch form: `unity run Athanor -- -executeMethod <Type.Method>`. Editor must be closed (project lock). Unity wipes `Temp/` on start: write batch reports elsewhere.
- Batch saves of `Athanor/Assets/Scenes/Main.unity` rewrite Camera `y: 0.125` / `height: 0.75` and four light `m_LocalPosition` values. After every scene-migration batch run `git diff -U0 Athanor/Assets/Scenes/Main.unity` and revert those lines.
- Enter Play Mode Options has domain reload off: statics survive Stop/Play, so singletons and allowlisted statics reset at `SubsystemRegistration`.
- Art exporter drift: do not run `node tools/art/export.mjs` (re-encodes PNGs, changes `layout.json`); use `node tools/art/export-depth.mjs` alone (RULES.md § 2).
- Never edit `.unity`/`.prefab` as text: `guard-scene-files.sh` blocks it; for a deliberate one-line revert set `ATHANOR_ALLOW_SCENE_EDIT=1`. Move scripts with `git mv` of the `.cs` and `.meta`; renamed serialized fields need `[FormerlySerializedAs]` (UL301).
- `unity test` writes `test-results.xml` at the repo root (gitignored) and EditMode then PlayMode overwrite the same file; pass `-o <path>` per mode to keep both reports. It prints only a one-line summary, so read the XML for counts.
- Batch `-executeMethod` needs the full namespaced name for editor tools, e.g. `Athanor.EditorShared.GoldenShots.WriteAll` (`GoldenShots.WriteAll` alone exits 1: class not found). `ArtLibraryBuilder.RefreshBatch` has no namespace.
- `ArtLibraryBuilder` writes null fonts without any warning when the font assets fail to load (`efd6a699`). After any refresh, check that `ArtLibrary.asset` `title/body/label/tiny/crux` are not `{fileID: 0}`.
- Golden baselines can silently bake in a broken state: when the four Vietnamese or any text shot changes, look at the image before re-recording.
- Graphify drops a cache folder `Athanor/Assets/graphify-out/` (untracked) on every scan of that root; Unity would import it, so delete it after each run. A full-corpus report header needs a full `detect`, not the incremental one.
- A `[SerializeField]` added with an initializer is not in prefabs saved before it: the prefab's imported copy keeps the default of
  its last import, so changing the initializer later moves nothing, in tests or in builds (`RunOverView.codeAt`, B32). Write the
  value into the prefab (`SerializedObject` in a one-off batch script, or `Athanor > Reserialize Views and Data`).
- The SessionStart `detect-gaps.sh` warnings ("sparse design docs", "no production planning") are expected for a project documented in `docs/ATHANOR.md` and `vault/`; switching them off means changing `modes.workflow` in `project.yaml`, an owner decision.
- Run full suites once per task group of a plan, not per task; baseline-recording tests stay in their task (RULES.md § 3).

## Update procedure

After every task group:
1. Add an entry at the top of the Change log (hash or "uncommitted", touched areas, test counts if the group ran them) and fix Current state.
2. `python3 tools/vault/build_vault.py` (generated notes are never hand-edited).
3. `/graphify Athanor/Assets --update` (full `/graphify Athanor/Assets` after renames or moves, add `--force` after deletions); record node/edge counts in the entry.
4. Before pushing: `tools/ci/run.sh all` and `tools/ci/run.sh unity`. The owner commits; agents do not.
