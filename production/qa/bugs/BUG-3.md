# BUG-3: Clicks on the tutorial's dark area still reach the bench

- Build: `feature/visual-1`, 2026-12-16 (working tree with uncommitted changes in Athanor.jslib, Save.cs, SaveManager.cs).
- Steps: start the first-run tutorial; on an "Ignite." step, click a placed material in the dark area (or a hand card).
- Expected: the click is blocked; only the lit windows react.
- Actual: the material goes back to the hand, or the card is selected.
- Seed: the tutorial seed (20261113). Repro: `unity test Athanor --mode PlayMode --filter TutorialBlockTests` (about 9.5 minutes).
- Suspected cause (from reading the code): `BenchView.Tick` reads `PointerInput.Down` directly; the dim's lock only stops `Clickable` objects.

## Test result (30 blocking steps probed, step numbers in the order shown)
| Dark click did | Steps |
|---|---|
| Removed a placed material | 3, 5, 10, 18, 19, 29 |
| Selected a hand card | 1, 5, 9, 10, 12, 16, 17, 18, 19, 28, 29, 31 |
| Opened the pause menu (probably intended: the button sits above the dim) | every step that had a leak |

No dark click moved the tutorial on. Not tested: placing a card with two dark clicks (card, then empty tile).

## Status: OPEN
- Not fixed. `TutorialBlockTests` fails until it is, and also counts the pause button as a leak until that is decided.
