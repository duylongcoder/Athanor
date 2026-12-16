# BUG-1: tutorial line 3_6 prints numbers the new potency curve no longer produces

- Build: working tree on feature/phase7-unity-conversion (Release 1, uncommitted), 2026-11-27.
- Steps: play the tutorial to depth 1 step 2 (Steam Wisp, then the chain with Moondust), read the line after "Step 2 counts twice ...".
- Expected: the line quotes the score the player just saw.
- Actual: `tutorial.3_6` is fixed text "Without Moondust the chain stops at step 1: 40, not 280." (en.json:266, vi.json:256). The tutorial now shows 46 for step 1 and 322 for the depth (PlayMode trace, Tutorial_AutoDriven, `[tut] ... | 46 (holes 1)`; the live potency is 66 / 46 / 276 / 132 in the `[shown]` line).
- Seed: the tutorial is scripted (no seed). Repro: `unity test Athanor --mode PlayMode --filter TutorialTraceTests` with ATHANOR_RECORD unset prints the new numbers beside the old text in Baselines/tutorial_trace.txt lines 28-29.
- Suspected owner: lore-writer / content-designer (text with numbers), localizer-vi for vi.json:256. Fix: make the line a format with the two numbers, or retune the tutorial so the numbers are 40/280 again.

## Status: CLOSED (2026-12-03, docs/handover/BACKLOG.md B03)
- Fixed in the tree before the handover: `tutorial.3_6` reads "... 46, not 322." (en.json, vi.json), the numbers the tutorial now shows. `TutorialTraceTests` line 29 pins it (PlayMode passes 2026-12-03).
