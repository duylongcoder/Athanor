# Sound build check, 2026-12-01

Release build: `unity build Athanor --target WebGL --execute-method WebBuild.Build --allow-dirty-build` (exit 0, "Web build Succeeded: 13 MB in 66 s"). Output `Athanor/Build/web` (gitignored, not staged). Working tree of `feature/phase7-unity-conversion`, uncommitted.

## Size (Build/ + index.html)

| File | Bytes |
|---|---|
| web.data.unityweb | 7,010,810 |
| web.wasm.unityweb | 7,372,028 |
| web.framework.js.unityweb | 74,558 |
| web.loader.js | 48,779 |
| index.html | 6,561 |
| **Total** | **14,512,736** |

- Ceiling 12,873,248 B: **over by 1,639,488 B (+12.7%)**.
- Last release 10,998,694 B: **+3,514,042 B (+31.9%)**. Growth is above 10%: flagged.
- Without the audio stream (3,077,876 B) the build is 11,434,860 B: +436,166 B (+4.0%) over 10,998,694 B, under the old 11,824,672 B ceiling.

## Audio (real, from the build)

`sharedassets0.resource` inside `web.data.unityweb` holds all clips: **3,077,876 B** (Vorbis does not shrink under Gzip). The Build Report "Sounds" line says 2.9 mb. Per clip numbers are from the Build Report (KiB, one decimal).

| Group | Clips | Compressed | Budget | Over |
|---|---|---|---|---|
| SFX | 26 | 297.9 KiB | 250 KB | +47.9 (+19%) |
| Music | 7 | 1,770.5 KiB | 520 KB | +1,250 (3.4x) |
| Beds | 5 | 940.7 KiB | 220 KB | +721 (4.3x) |
| **All** | 38 | 3,009.1 KiB = 3.08 MB | 1 MiB (1,048,576 B) | +2,029,300 B (2.9x) |

Top 10 clips: music.depth4 316.0, music.depth3 314.3, music.depth1 291.4, music.depth2 259.5, music.title 232.6, music.intro 231.9, amb.bed2 192.2, amb.bed1 189.9, amb.bed3 186.7, amb.bed4 186.4 (KiB). Then amb.bed5 185.5, music.ending 124.8.

SFX, largest first (KiB): discover.stinger 47.5, run.win 28.0, amb.breath 21.5, run.lose 19.7, run.descend 17.8, amb.root 17.0, react.big 13.5, bench.ignite 10.1, react.sputter 8.9, bench.redraw 8.7, then 16 clips of 5.5 to 7.7.

Source and settings: music 20 s mono 22,050 Hz (882,044 B WAV, ending 529,244 B), Vorbis quality 0.3, rate kept. Beds 12 s mono 16,000 Hz, quality 0.3. SFX quality 0.4, rate kept. Compressed is 30% of WAV for music and 49% for beds, about 126 kbps for both: the clips are dense (noise-like), so Vorbis gains little.

Smallest fix, **not applied and not tested** (no libvorbis here, so no offline estimate; each trial build takes about 75 s). To pass the ceiling alone, audio must drop to at most 1,438,388 B (-53%); to meet the audio budget, to 1 MiB (-66%). Quality and rate trade size for sound, so in order of cost:
1. Music, the largest group (58% of audio): quality 0.3 to 0.1 and rate 22,050 to 16,000 in `SfxLibraryBuilder.cs:52` (`Import(..., 30, isBed ? 16000f : 0f, true)`).
2. Beds: rate 16,000 to 11,025 and quality 30 to 10.
3. SFX: 47.9 KiB over; quality 40 to 30 should be enough, and discover.stinger (47.5 KiB) is the one clip worth a look.
Meeting the per-group budgets (music 74 KB per 20 s track, about 30 kbps; beds 44 KB per 12 s bed, about 29 kbps) probably needs shorter loops as well, which is a content call.

## Sheet textures (build report, uncompressed in memory, RGBA32)

| Sheet | Now | Before (from git dimensions, same import) |
|---|---|---|
| holy-pillar | 1536x1380, 8.1 MiB | 1536x1610, 9.4 MiB |
| implosion | 1352x1176, 6.1 MiB | 1352x1176, 6.1 MiB |
| poof | 637x532, 1.3 MiB | 637x532, 1.3 MiB |
| collect-burst | 546x528, 1.1 MiB | 546x528, 1.1 MiB |
| Total | 16.6 MiB | 17.9 MiB |

Texture memory of the sheets went down by 1.3 MiB (holy-pillar is shorter). The old build report is gone (the build was overwritten), so "before" is computed. Sheets are 8.1 + 6.1 MiB of the 36.5 MiB texture total; they are the biggest assets in the report, and the PNG source files grew (implosion 339 KB from 69 KB, poof 101 KB from 24 KB, collect-burst 52 KB from 17 KB, holy-pillar 190 KB from 128 KB).

## Load smoke

`node tools/web/loadsmoke.mjs http://127.0.0.1:8080/ production/qa/evidence/sound-build-2026-12-01`: loaded in 4.7 s, 69 console messages, **0 errors**, exit 0. Two warnings, both `Edge Adaptive Spatial Upsampling` shader stripped (not audio, not new). Evidence: `evidence/sound-build-2026-12-01/title.png`, `console.txt`. Headless Chrome is muted (`--mute-audio`), so this does not prove the sound plays.

## Build log

- No audio warning in the build log.
- Editor log: `Script error (LoopPlayer): Start() can not take parameters.` (4 times, on every script reload). `Athanor/Assets/Scripts/Game/Support/LoopPlayer.cs:100` has `void Start(int i)` in a MonoBehaviour: Unity treats the name `Start` as the message and complains. Not a failure, but a rename (for example `Begin(int i)`) removes the noise.
- Summary says "1 errors": an `UnassignedReferenceException` for `m_AtlasTextures` of a `TMP_FontAsset`, raised from `URPPreprocessBuild`. The build still succeeds. I did not check whether it is new.
