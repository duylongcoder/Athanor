# Changelog

Player-facing notes for each release of Athanor. Newest first.

## 0.6.0 - 2026-12-03

Release 2: the long run.

### New
- **A hundred depths.** A run now goes down to depth 100, each depth with its own name. Making a Worldseed still wins at once, at
  any depth; reaching depth 100 without one ends the run.
- **Landings.** Coming down to depth 10, 30 or 60 marks a landing. Next time, Begin offers to start from the deepest landing you
  have reached, with the catalysts you carried there, or from the top.
- **Events all the way down.** The events of the first depths now come at every depth.

### Changed
- **Six catalysts at most.** With six catalysts held, clearing a depth offers no more, and a gift from an event brings nothing.
- **Targets.** The first four depths ask what they always did (300 to 37,500); past them each depth asks 5% more than the one
  before.
- **Hand of eight.** In a full hand, every card's name stays on its own card.

## 0.5.0 - 2026-12-03

The first numbered release. It brings together Phase 5a (below, never published on its own), Release 1 and the work of the
handover (`docs/handover/BACKLOG.md`).

### New
- **Stop any time, carry on later.** Your run is saved after every move. Quit to the title from the pause menu (or just close the
  tab), and Begin on the title offers to continue it where you were, or to start a new one.
- **Run codes.** The pause menu and the run summary show a short code for the run you are playing. Anyone who opens the game
  with `?seed=<code>` in the address plays the same run: the same draws, the same events.
- **Run of the week.** Once a week (from Monday, 00:00 UTC) Begin offers a run that is the same for everyone. Take it, or play
  a new run as usual.
- **Your level.** The title shows your level next to your Journal and goals. Each goal you complete raises it by one.
- **Three Worldseeds, three endings.** Making any of the three Worldseeds wins the run. Each has its own colour and its own
  line in the ending, and the Journal keeps a page of the seeds you have planted.
- **Twelve tiers and six rarities.** Materials now run from Common to Mythic, with stars in the Journal, the offers and your hand.
- **Effects switch.** Settings has an Effects row: turn it off for a sharper picture without the blur, fog and dust of the depths.
- **Sound and music.** Sound effects and music, each with its own volume in Settings.
- **The intro** is a short comic of seven panels.

### Changed
- **Quitting keeps your run.** Quit to title in the pause menu now asks "Leave this run?", and Leave puts the run away to
  wait on the title. It used to be thrown away.
- **Depth transition.** Between depths the bench slides away, the window goes dark, and the next depth comes in with its name.
- **Tutorial.** Each step lights only what it names and waits for that click.
- **Download size:** the game now downloads at 13.4 MiB (it was 10.2 MiB), most of it the new sound, music and effects.

## Phase 5a (folded into 0.5.0)

Build date 2026-11-16, not published on its own.

### New
- **Settings.** A new Settings button on the title screen: choose the language and vibration. Reset progress has moved in here.
- **Vietnamese.** The whole game can now be played in Vietnamese, with a font that shows Vietnamese text cleanly. On first launch the game follows your browser's language.
- **Pause menu.** Pause a run with the button on the HUD or Esc: resume, turn vibration on or off, or quit to the title. Quitting ends the run without counting it; your journal is kept.
- **Tutorial: skip and "How to play".** If you already have journal entries you can skip the tutorial, and "How to play" on the title plays it again without touching your save. "Watch intro" replays the story.
- **Rarity stars.** Starting materials, catalyst offers and your hand show stars for how rare they are; the Journal shows them once you have discovered the material.
- **Depth intros and window views.** Each depth opens with a short intro line under its name, and the cellar window shows a view for the depth you are on.
- **Won screen.** After a win the summary shows where you planted the seed: "Planted at depth N".
- **Rotate your phone.** On a phone held upright, a message asks you to turn it sideways.
- **New effects.** New effects when you collect a result, when a new reaction is discovered, and when a pair does nothing.
- **Vibration on Android.** A short pulse on a discovery, a cleared depth and the end of a run (can be turned off).

### Changed
- **Smaller download.** The game downloads at 10.2 MiB, about 52 KB smaller than before these changes.
