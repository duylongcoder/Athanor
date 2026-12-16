# Release 1 evidence index

Status as of 2026-11-28 (Task 14). "Live" = rendered from the real prefabs/scene by an Editor method or a PlayMode test; "posed" = a view built in a fixed state by an Editor tool, not a frame of a played game. Nothing here is a screenshot of the WebGL build.

## production/qa/evidence/release1-journal/ (Tasks 4b, 4c, 5b; posed, JournalShots.cs, UI camera rendered to a texture)
- page1-common.png / .vi.png (+ .header4x.png): band page 1, header row with band label, PREV / PAGE n OF 6 / NEXT and band title; proves the paged layout in en and vi.
- page2-uncommon-middle.png, page3-rare.png: middle bands; proves band title and page counter on other pages.
- page6-mythic-last.png / .vi.png: last page, NEXT disabled; proves the vi header and button look.
- recipes-2lines.png, recipes-wrapped.png, recipes.vi.png (+ .recipes4x.png): recipe lines with 8 px ingredient icons, a wrapped line and the vi line; proves icons align and wrap.
- seed-locked.png (+ .bar4x, .list4x): no seed tab before any planting.
- seed-tab-main.png: the seed tab on the main page after a planting.
- seed-page-1.png, seed-page-3.png, seed-page.vi.png (+ .bar4x, .list4x): seed page with one and three planted seeds, en and vi, 84 total.

## production/qa/evidence/release1-descent/ (Task 6b; posed, UI camera texture at fixed times of the descent timeline)
- 1-banner.png: depth banner. 2-leave-night.png: UI half moved out upward over the night window. 3-name-new-picture.png: depth name over a different window picture. 4-arriving.png: mid arrival, the UI half way back (Task 11 re-capture; 4-arriving.old.png is the Task 6b frame with no UI, kept for comparison). 5-arrived.png (Task 11, new): everything at rest, Depth 2 / The Dripping Stair, bench back in place. Proves the order night, new picture, arrival and the bench sliding back in (owner decision, Task 11). All five are UI-camera renders into a 1280x720 texture at render time (ScreenFx.Tick(0)), not true screen frames; live in the sense that DescentTests (PlayMode) plays the real descent and samples renders, but the bench state is a fresh run with empty tiles.

## production/qa/evidence/release1-stars/ (Task 12)
- cards-6-rarities.2x.png: six cards side by side at 2x, 1 to 6 stars (grey, green, blue, purple, orange, red) for Common to Mythic; proves count, colour and that 6 stars fit the card corner. Posed (Editor tool).
- tooltip-mythic.en.2x.png, tooltip-mythic.vi.2x.png: the Mythic tooltip with its stars in en and vi. Posed.

## production/qa/evidence/release1-intro/ (Task 7a, 7b)
- frames-contact.png: contact sheet of the 7 frames (art, not a screen).
- panel1.png, panel2.png, panel3.png, panel4.png, panel5.png, panel6.png, panel7.png: the seven panels with their text in en (live: written by IntroTests in PlayMode from the real intro, UI camera texture).
- panel3.vi.png, panel7.vi.png: vi text in the text band, line 7 on one row.
- panel1-slide.png, panel3-slide.png, panel6-slide.png: mid conveyor transition, frame leaving upward as the next rises.

## production/qa/evidence/phase7/baseline/golden/ (Task 8c)
- journal.fresh/known and bench.tutorial/crowded (en, vi): regenerated 2026-11-27 for the Release 1 content, layout and star removal (posed, GoldenShots.WriteAll); other 24 goldens unchanged.
- Release 1 balance reports of this sign-off are in the Task 8c report, not copied here.
- production/qa/evidence/release1-signoff/: the six balance report outputs after the final state (events, newcomer, roles, balance-matrix, balance, trace; live: BalanceReports.RunBatch, 200 seeds) and lint-new-violations.txt (21 lint errors).

## Live versus posed (Release 1)
- Live (driven by PlayMode tests on the real scene/prefabs): release1-descent (DescentTests), release1-intro panels panel1..7 (IntroTests); the autoplay traces (AutoplayTraceTests, seeds 11/22/33) and release1-signoff balance outputs (BalanceReports.RunBatch, 200 seeds, simulation not the UI).
- Posed (a view built in a fixed state by an Editor tool, not a frame of a played game): release1-journal, release1-stars, the frames-contact sheet and the *.vi / *-slide intro shots, and the phase7 goldens (GoldenShots).
- Nothing is a screenshot of the WebGL build; no webtest.mjs run is part of this index.
