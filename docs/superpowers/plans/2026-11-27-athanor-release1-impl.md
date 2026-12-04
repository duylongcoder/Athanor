# Athanor Release 1 — implementation plan (2026-11-27)

**Spec:** the decisions 1–15 of the planning session, to be written into `docs/ATHANOR.md` *Decisions in force* by Task 0 (the spec is binding; this plan is its argument).
**Scope:** world seeds (assets), journal book (rarity order, pages, recipe icons, seed page), window background per depth, depth-transition animation, intro cutscene frames.
**Out of scope (Release 2):** 100-depth score curve, checkpoints 10/30/60 rules, 5×5 bench, depth names 6–100, event spread over 100 depths.

## Decisions binding this plan

- Rarity by tier: tier 0–1 Common, 2–3 Uncommon, 4–5 Rare, 6–7 Epic, 8–9 Legendary, 10–11 Mythic, 12 WorldSeed. Names are the existing `Rarities` strings (`Mythic`, not `Mythical`).
- Starters: `tier 0`, field `starter: true`, no `rarity` field. They unlock only through achievements. Journal shows them in a "Khởi đầu" sub-group inside the Common band, with no star.
- Three world seeds: Flowing, Burning, Keeping. Each is one material at tier 12 with rarity WorldSeed, each fed by one of the three existing recipe paths (`033_worldseed`, `034_worldseed`, `054_worldseed`).
- Making any WorldSeed wins the run at once (any depth). Depth 100 without a WorldSeed loses. (Release 2 for depth 100; Release 1 only needs "WorldSeed = win, end run".)
- Seed page: a separate Journal-style page that stays locked until the first WorldSeed is made. It records only WorldSeeds. Stored under a new profile key; old saves still load.
- Window backgrounds: reuse `window_d1`…`window_d5`, chosen at random per run. Two consecutive depths may match. The transition's intermediate frame is `WindowView.ShowNight()` (existing).
- Depth transition: keep the total duration of today's `SimpleCutscene.Descent`. The UI slides out of the UI camera frame, the window goes night → random window, then the new depth comes in. Animate with `Motion` (DOTween), never directly.
- Intro: static comic panels, each sliding up from below the screen edge to show its text. Reuse `SimpleCutscene.Intro`. No new animation system.

## Global constraints (copy into every brief)

- C#: rules live in `Athanor.Gameplay` (plain models); views/managers never decide rules. Test first for any rule.
- Every player-visible string is a `Lang` key in both `en.json` and `vi.json` (`Athanor/Assets/Resources/lang/`). Item names stay English in Vietnamese.
- A new material needs an icon with the same id in `tools/art/icons.mjs`.
- Content change: `unity test Athanor --mode EditMode` and `--mode PlayMode`, `BalanceReports.RunBatch` numbers quoted, fresh `tools/content/snapshot.json` (`Athanor > Content > Write Snapshot`).
- Do NOT run `node tools/art/export.mjs` (re-encodes 61 PNGs). Use `node tools/art/export-depth.mjs` only.
- After any C# change: `python3 tools/vault/build_vault.py` and `/graphify Athanor/Assets --update` (run by the controller at the end of each task group).
- `obj/` and `Athanor/Build` are build output: never edit, never stage.
- Commits: Conventional Commits, body names the task id (`Story: REL1-T<N>`).
- UI or animation change: retained screenshot in `production/qa/evidence/` (per coding standards).
- Before pushing: `tools/ci/run.sh all` and `tools/ci/run.sh unity`. Never weaken a check.
- The Unity Editor is currently open on `Athanor/`. Batch `unity` CLI runs may require it closed: the first implementer that needs tests checks this and reports; the controller decides how to proceed.

## Tasks

### Task 0 — Record decisions
Files: `docs/ATHANOR.md` (Decisions in force, carry-over §7 item 1).
Acceptance: the decisions above are written with date `2026-11-27` and source "owner, planning session". Carry-over item 1 is marked decided. No code change.
Agent: main session (doc).

### Task 1 — Rarity model and starter flag (rules)
Files: `Athanor/Assets/Scripts/Gameplay/Content/MaterialDefinition.cs`, `Athanor/Assets/Scripts/Gameplay/ContentData.cs` (Rarities), `Athanor/Assets/Scripts/Gameplay/ContentDb.cs`, `Athanor/Assets/Tests/EditMode/RarityTests.cs`, `Athanor/Assets/Tests/EditMode/Phase3Tests.cs` (if it asserts starter rarity), the ContentEnum tests.
Work: add `RarityOf(tier)` (tier 0–1 Common … 10–11 Mythic, 12 WorldSeed, derived, one place). Add `starter` bool; starters are tier 0. Drop the material `rarity` field for starters. Migration of the 5 starters that carry Uncommon/Rare today: ruling in ledger. Validation: `tier` in 0..12; WorldSeed tier only 12; starter only tier 0.
Tests first: RarityOf table test, starter-has-no-rarity test, WorldSeed-tier validation test.
Acceptance: EditMode green for the touched tests; no view reads tier→rarity itself.
Agent: rules-engineer.

### Task 2 — Content: three world seeds, recipes, icons
Files: `Athanor/Assets/Content/Materials/worldseed.asset` (keep as one of the three or replace; ruling), new `worldseed_flowing.asset`, `worldseed_burning.asset`, `worldseed_keeping.asset` (tier 12, rarity WorldSeed), `Athanor/Assets/Content/Recipes/033_worldseed.asset`, `034_worldseed.asset`, `054_worldseed.asset` (result field), `tools/art/icons.mjs` (three ids), `Athanor/Assets/Content/ContentDatabase.asset` (if it lists materials), `tools/content/snapshot.json`.
Work: decide which recipe path is Flowing / Burning / Keeping by looking at their ingredients (kind and name); ledger the mapping with the reason. Display names in English. Check which id the `ultimate` field of `GameRules.asset` names and point it correctly.
Acceptance: three distinct WorldSeed materials, each reachable by exactly one recipe, none duplicating another's id; icons exist; `ContentValidation` passes; snapshot regenerated.
Agent: content-designer.

### Task 3 — Content: re-tier 67 materials and potency table
Files: `Athanor/Assets/Content/Materials/*.asset` (tier field only), `Athanor/Assets/Content/GameRules.asset` (`potencyByTier`, 13 entries), `vault/Data/Data Design.md` (potency table), `tools/content/snapshot.json`, `docs/ATHANOR.md` (content counts, potency line).
Work: spread the 67 non-starter, non-WorldSeed materials over tiers 1–11 (two tiers per rarity). Starters stay at tier 0. Choose a potency curve for tiers 0–12 with the reason. Run `BalanceReports.RunBatch` (`balance-matrix`, `balance`, `events`, `newcomer`) before and after; quote numbers. Keep the depth goals working (`g_depth*`) or list the ones that break.
Acceptance: every material has a tier 0–12 consistent with Task 1; EditMode green; balance numbers quoted in the report; snapshot regenerated; breaks listed for the owner.
Agent: content-designer (judgment), qa-engineer for the balance run.

### Task 4 — Journal: order, title bands, paging, recipe icons
Files: `Athanor/Assets/Scripts/Game/Ui/JournalView.cs`, `Athanor/Assets/Scripts/Game/Ui/JournalCell.cs`, the Journal prefab / scene object (find via the vault: `python3 tools/vault/q.py find JournalView`), `Athanor/Assets/Editor/layout.json` (layout data for editor tools), `Athanor/Assets/Resources/lang/en.json` and `vi.json`, `Athanor/Assets/Tests/EditModeGame/` (new `JournalOrderTests.cs`).
Work:
1. Sort materials rarity → tier → id; a pure function in `Athanor.Gameplay` (test it), the view only displays it.
2. Title band per rarity: each rarity starts a new page group. Starter sub-group "Khởi đầu" first in the Common band, no stars.
3. Two buttons Prev and Next replace the cycling `pageClick`. Disabled at the ends. Page label stays.
4. Each recipe line shows the result's icon in front of its name (one `Image` per line, sized to the text line; or an inline sprite if the Label supports it — decide and ledger).
5. Remove the star code in `SetUpCell`.
Tests first: order test, paging test (Prev/Next bounds), recipe line has an icon id.
Acceptance: EditMode green; screenshot of page 1 (Common band with Starter sub-group), a middle rarity band, and the recipe list, in `production/qa/evidence/`; `layout.json` updated; en/vi keys for band titles and button labels.
Agent: ui-ux-designer (spec first: band height, button size at 1x), then unity-gameplay-engineer (code), localizer-vi (keys).

### Task 5 — Seed page (locked until first WorldSeed)
Files: `Athanor/Assets/Scripts/Gameplay/Profile.cs` (or the journal model), `Athanor/Assets/Scripts/Game/Boot/Save.cs`, `Athanor/Assets/Scripts/Game/Managers/ProgressManager.cs`, `Athanor/Assets/Scripts/Game/Ui/JournalView.cs` (a second page, shown only when unlocked), `Athanor/Assets/Tests/EditModeGame/SaveTests.cs`.
Work: a new profile key `planted` (set of WorldSeed ids). Keep the old save readable: a save without `planted` loads as empty. Making a WorldSeed adds it to `planted` and unlocks the page. Win = end run (check whether the rule exists in `Athanor.Gameplay`; add it test-first if not).
Tests first: old save loads; first WorldSeed unlocks page; page lists only WorldSeeds.
Acceptance: EditMode green including `SaveTests`; screenshot of the locked state and the unlocked state.
Agent: rules-engineer (profile and win rule), then unity-gameplay-engineer (page view), then localizer-vi keys.

### Task 6 — Window background per depth and transition animation
Files: `Athanor/Assets/Scripts/Game/Cutscene/SimpleCutscene.cs` (`Descent`, lines ~205–263), `Athanor/Assets/Scripts/Game/Cutscene/WindowView.cs` (`Show(depth)`, `ShowNight()`), `Athanor/Assets/Scripts/Game/Boot/GameManager.cs` (`midway` → `Mood(next)`, line ~531), `Athanor/Assets/Scripts/Game/Cutscene/DepthLook.cs`, `Athanor/Assets/Tests/EditModeGame/DepthLookTests.cs`.
Work:
1. Window choice per run: a random pick from `window_d1..d5` drawn once per depth from the run's RNG (seeded by the run seed, so tests are deterministic). Consecutive depths may match.
2. Descent order, same total time as today: (a) "depth cleared" banner over the bench; (b) the UI (bench, HUD, banner) slides out of the UI camera frame; the window goes to `ShowNight()` at the midpoint; (c) the window shows the new random depth picture; (d) the depth name and line come in and the room arrives. Use `Motion` for every tween.
Tests first: `DepthLookTests` for the random choice (seeded, consecutive equal allowed); a test that the total scripted duration equals the old one.
Acceptance: EditMode green; PlayMode run of one descent (no soft-lock); screenshots at start, mid (night), end, in `production/qa/evidence/`.
Agent: unity-gameplay-engineer.

### Task 7 — Intro cutscene: static panels
Files: `Athanor/Assets/Scripts/Game/Cutscene/SimpleCutscene.cs` (`Intro()`, `IntroPage`), `Athanor/Assets/Art/` (new frame sprites; find the storyboard via `docs/ATHANOR.md` §7 item 3), `tools/art/` (frame generator, if the frames are generated), `Athanor/Assets/Resources/lang/en.json` and `vi.json` (intro lines), `Athanor/Assets/Scripts/Game/Support/Anim.cs`.
Work:
1. Script the 7 scenes (lore-writer, English; keys for every line; ≤ 56 characters per line).
2. Produce the 6 new frames (pixel-artist, via `tools/art`); reuse `cellar_stair` for the Descent scene.
3. Each page: the frame slides up from below the screen edge into place (Motion), then the text types in (existing `Type`), then the existing hold and fade.
Tests first: intro page count and key parity (every line has en and vi); no line over 56 characters.
Acceptance: EditMode green; screenshot of each of the 7 scenes in `production/qa/evidence/`.
Agent: lore-writer (script), pixel-artist (frames), localizer-vi (keys), unity-gameplay-engineer (player code).

### Task 8 — Integration and evidence
Work: `tools/ci/run.sh all`, `tools/ci/run.sh unity`, `python3 tools/vault/build_vault.py`, `/graphify Athanor/Assets --update`, a PlayMode autoplay trace to confirm a run reaches the new WorldSeed path, list of evidence files, ledger rulings collected for the final report.
Agent: qa-engineer.

## Order

0 → 1 → 2 → 3 → 4 → 5 (both touch `JournalView.cs`, so sequential) → 6 → 7 (the script can start after 0) → 8.
One implementer per file at a time. No parallel implementers touching the same file.

## Stop conditions

Only: an irreversible operation (deleting assets, rewriting history), a publish or push to a shared branch, or a plan defect that leaves every path a guess. Everything else is a ruling in the ledger.
