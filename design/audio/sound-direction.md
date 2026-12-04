# Sound direction: music, beds and mix (final for the first listening pass)

Source of truth: `tools/sound/tracks.json` (rendered by `tools/sound/synth.mjs`, checked by `tools/sound/check.mjs`). SFX: `design/audio/sfx-cues.md`. Plan: `docs/superpowers/plans/2026-11-29-athanor-sound-design.md`. Lore voice: `docs/ATHANOR.md` § 8.

One rule across the three layers: the louder the moment, the quieter everything underneath. Music is the slowest layer, the bed sits under it, SFX sit on top. Depth 5 has no music and no hum ("No hum now."), only its bed.

## Music (`Athanor/Assets/Audio/Music/<id>.wav`, 22,050 Hz mono 16-bit, peak -6 to -8 dBFS, low-passed under 4.5 kHz)

| Track | Plays in | Length | What was built |
|---|---|---|---|
| `music.title` | Title, and Journal or Goals from it | 20 s loop | A2 pad (110 Hz pair beating at 0.5 Hz, fifth, octave) with six glass notes (A, C, E, D) and a 0.45 s echo |
| `music.intro` | Intro | 20 s loop | the title's character with its own notes: A2 pad (110 Hz pair, fifth, octave) and five glass notes (A, C, E, D, C); the game cuts it out on entering scene 5 and brings it back on scene 6 |
| `music.depth1` | depth 1 | 20 s loop | four dry plucks (D4, A3, F4, C4) with 4 to 5 s gaps over a very quiet D3 |
| `music.depth2` | depth 2 | 20 s loop | two plucks and two soft falling figures of glass notes (D5 down to E4) |
| `music.depth3` | depth 3 | 20 s loop | the slow warm note: 110 Hz pair beating 0.5 Hz with its octave, a fifth, a breath of noise, one faint E5 |
| `music.depth4` | depth 4 | 20 s loop | lower and thicker, no melody: 55 Hz sub, E2, a thin 110 Hz and dark noise |
| (none) | depth 5 | | silence under the bed |
| `music.ending` | Ending | 12 s one-shot | the hum returns once (110 Hz pair), moves up to D3, two glass notes, and fades to silence by 12 s |

### Intro: scene-driven cut-out (owner decision 2026-11-30, `docs/ATHANOR.md` § 4)

The intro music follows the scene index, not a clock. `music.intro` is a plain seamless 20 s loop with no silence baked in. The game (`SoundDirector`, `unity-gameplay-engineer`) drops it out on entering scene 5 ("The last Keeper went down and did not come back up.") and brings it back on scene 6, using the music fade. Because the loop is looped, it covers any intro length, with or without clicks, in English or Vietnamese. For reference only, the clock timings were: scene starts (English) 0.9, 4.45, 8.18, 12.05, **15.90**, 19.77, 23.42 s, whole intro 40.45 s (Vietnamese 39.92 s, scene 5 at 15.72 s).

## Beds (`Athanor/Assets/Audio/Ambience/amb.bed1..5.wav`, 16,000 Hz mono 16-bit, 12 s loops)

| Bed | Depth | What was built | Peak (dBFS) |
|---|---|---|---|
| `amb.bed1` | 1 | cold stone (low-passed noise) and faint air | -10.5 |
| `amb.bed2` | 2 | slow water, close: modulated noise and five drops | -10.5 |
| `amb.bed3` | 3 | deep room: 55 Hz and 82 Hz drones, a low breath every 6 s | -10.5 |
| `amb.bed4` | 4 | settling wood and roots: dark noise, three creaks, five ticks | -11.1 |
| `amb.bed5` | 5 | near silence: very low noise and one faint tone; the quietest bed (checked) | -21.9 |

## Mix rules

Unchanged from the plan (`SoundPlan` returns them; the level is multiplied by the volume setting at play time).

| Screen state | Music | Bed |
|---|---|---|
| Boot | none | none |
| Title | `music.title` 1.0 | none |
| Intro | `music.intro` 1.0 | none |
| Bench, Resolving, CatalystChoice, AspectChoice, Event | `music.depth<v>` 1.0 (none when v = 5) | `amb.bed<v>` 1.0 |
| Journal, Goals | in a run: as Bench at 0.6; from Title: `music.title` 0.6 | in a run: bed at 0.6; from Title: none |
| Descent | none (fade 1.0 s) | `amb.bed<new v>` crossfade 3 s |
| Ending | `music.ending` 1.0 | none |
| RunOver | none (fade 1.5 s; `run.lose` or `run.win` then silence) | none |

Modifiers: paused x0.35 on music and bed; discovery cutscene x0.25 music, x0.5 bed. Default fades: music 2 s, bed 3 s.

## How loops are made seamless

Every sustained tone and LFO has a whole number of cycles in the loop (frequencies are snapped to k/length, at most 0.05 Hz), notes and filters wrap round the loop end, and the start is rotated within 0.3 s (beds: anywhere) to the quietest step. `check.mjs` verifies first and last samples within 0.01 of full scale, first and last 50 ms within 3 dB, and that the join is no bigger than any step inside.

## Budget (estimate from WAV bytes, `node tools/sound/check.mjs`)

D3 revised 2026-12-01 (`docs/ATHANOR.md` § 4): SFX ≤ 270 KiB, music ≤ 1,400 KiB, beds ≤ 730 KiB, total ≤ 2.4 MiB (2,457.6 KiB), measured in the build; ceiling 14,000,000 B. check.mjs estimates the compressed size as WAV bytes divided by a factor calibrated on the 2026-12-01 build (Unity Vorbis at its quality floor; SFX 22,050 Hz, music 16 kHz, beds 11,025 Hz), and fails if a group or the total goes over. The real number is always the build.

| Group | Seconds | WAV bytes | Factor | Estimate (KiB) | Budget (KiB) | Used |
|---|---|---|---|---|---|---|
| SFX | 13.3 | 586,626 | 2.206 | 259.7 | 270 | 96 % |
| Music | 132 | 5,821,508 | 4.233 | 1,343.0 | 1,400 | 96 % |
| Beds | 60 | 1,920,220 | 2.664 | 703.9 | 730 | 96 % |
| Total | | 8,328,354 | | 2,306.6 | 2,457.6 | 94 % |

Headroom is about 4 % per group: a new or longer clip needs a matching trim elsewhere or a new owner decision.

## Listening pass (owner, Task 7 step 6)

Play in depth order, then the intro against the scene-driven cut-out. If the music fails the pass, D2's fallback applies (CC0 music under the same names, credited in `CREDITS.md`).

| File | Verdict | Note |
|---|---|---|
| `music.title` | | |
| `music.depth1` | | |
| `music.depth2` | | |
| `music.depth3` | | |
| `music.depth4` | | |
| `music.ending` | | |
| `music.intro` (loop it twice; then watch the intro, where the game cuts it out on scene 5 and returns it on scene 6) | | |
| `amb.bed1` to `amb.bed5` (loop each twice to hear the seam) | | |
