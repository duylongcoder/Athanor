# Settings scroll view and pause audio rows: layout spec

Source decision: `docs/ATHANOR.md` § 4, 2026-11-30 "Settings dialog scrolls". Hand-built sprites only (2026-11-20 line).
All numbers are art px on the 640x360 canvas, y down. "rel" = relative to `panelBox.y` (75); "abs" = canvas.
Measured from `production/qa/evidence/phase7/baseline/golden/title.settings.*.png` and `pause.menu.*.png`.

## 1. Title Settings dialog

**No new sprite.** The dialog keeps its 320x210 frame at (160, 75). The viewport mask, scroll bar and volume pips all use
the 1 px sprite that `divider2`, `swayBox` and `swayFill` already use (guid `6c28ebb1…`), scaled.

### 1.1 Fixed parts (outside the scroll, never move)

| Part | Box (abs) | Note |
|---|---|---|
| Frame | 160,75 320x210 | unchanged |
| Title "Settings" / "Cài đặt" + upper divider | unchanged (prefab) | upper divider at about rel 49 |
| Viewport (SpriteMask) | **184,127 268x86** (rel x 24, y 52) | rows clip here |
| Scroll bar | x 455..457, y 129..211 | see 1.4 |
| Lower divider | 184,215 272x1 (rel 140) | `dividerY` 140, always |
| "Reset progress" link | centre x 320, top 219 (rel 144) | `resetY` 144, always |
| Back button | 260,231 120x26 | unchanged (web tests click 320,244) |

If the upper divider's bottom is below rel 51, set the viewport top to its bottom + 1 and keep the viewport bottom at rel 138.

### 1.2 Rows (inside the scroll)

Order (top to bottom; a row that does not apply is skipped, no gap):

| # | Row | Shown when | Key | Value |
|---|---|---|---|---|
| 1 | Language | always | `ui.settings.language` | `Loc.NativeName`, centred in cell |
| 2 | Sound effects | always | `ui.settings.sfx` | level 0–10 (1.3) |
| 3 | Music | always | `ui.settings.music` | level 0–10 (1.3) |
| 4 | Camera sway | always | `ui.settings.sway` | check box + On/Off |
| 5 | Vibration | `Haptics.Supported` | `ui.settings.vibration` | check box + On/Off |
| 6 | Dev mode | `Dev.Available` | `ui.settings.dev` | check box + On/Off |

Language is first so a player who cannot read English finds it without scrolling. Dev mode no longer depends on vibration (remove the
"four rows do not fit" shortcut at `TitleView.cs:206`): up to 6 rows.

- Row k (0-based) cell top = rel **54 + 28k − scroll** (`firstRow` 54, `pitch` 28: today's 3-row numbers). Cell 150x26 at x 300 (unchanged).
  Label at x 188, `labelDy` 4; value `valueDy` 3; check box/fill insets unchanged.
- Content height H = 28n + 2 (2 px pad above the first and below the last cell). Viewport 86 = exactly 3 rows.
- Max scroll S = max(0, 28n + 2 − 86) = 28(n − 3): **n 4 → 28, n 5 → 56, n 6 → 84**.
- Desktop release (Language, Sfx, Music, Sway): n = 4, always scrolls 28. Phone with vibration: n = 5. Dev build: +1.
- On open: scroll = 0. On language change (`Relayout`): keep scroll, clamp to [0, S].

### 1.3 Volume value (Sound effects, Music)

Inside the 150x26 cell (cellX = 300), row top = r:

- Number `0`..`10`, value font, **centred at x cellX+14**, y r+`valueDy`. Carries the level without colour.
- 10 pips, 8x8, x = cellX + 26 + 10i (i 0..9), y r+9 (= `fillInset`, `fillSize`). Pips 0..level−1 `Art.Palette.gold`
  (as `swayFill`), the rest `Art.Palette.edge`. Last pip ends cellX+124; 26 px right margin.
- Press (tap, see 1.5) = `StepSfx` / `StepMusic` as built: +1, 10 wraps to 0, plays `ui.click`. Hover paints the cell as today.

```
cell 300..450, row r
 300   308 314 320  326                          424      450
  +-----------------------------------------------------------+
  |        7        [#][#][#][#][#][#][#][.][.][.]             |   # gold 8x8, . edge 8x8, pitch 10
  +-----------------------------------------------------------+
```

### 1.4 Scroll indicator

Shown only when S > 0. Not interactive (no click, no drag on it).

- Track: 1x82 at x 456, y 129..211 (viewport top+2 to bottom−2), `Art.Palette.edge`.
- Thumb: 3 wide at x 455..457, `Art.Palette.gold`. Height T = max(8, round(82 · 86 / H)): **n 4 → 62, n 5 → 50, n 6 → 41**.
  Top = 129 + round((82 − T) · scroll / S). Integers only.

```
 x 455 456 457          scroll 0 (n 4)       scroll 28 (n 4)
        |               ###  y 129          .|.  y 129
        |               ###                 .|.
        |               ...  (62 tall)      ###  y 149
        |               ###  y 190          ...  (62 tall)
        |                |   y 191..211     ###  y 210
```

### 1.5 Input (`PointerInput`, mouse primary, touch partial)

| Input | Rule |
|---|---|
| Wheel | Pointer anywhere in the frame (160..480, 75..285): each frame with `scroll.y != 0` moves **14 px** (half a row) by its sign only (wheel down = content up). Trackpad bursts are one step per frame. |
| Drag | Press inside the viewport (on a cell or a gap), mouse or touch. Content follows 1:1: scroll = clamp(round(s0 + (y0 − y)), 0, S), from the press, so no jump at the threshold. |
| Tap vs drag | **4 art px**: once max(\|dx\|, \|dy\|) ≥ 4 from the press point, the press is a drag: release changes nothing, cell hover paint is cleared until release. Under 4 px a release on the same cell clicks it (today's rule). |
| Clamp | Hard stop at 0 and S; no rubber band. |
| Inertia | None: the list is at most 84 px of travel, and inertia would fight pixel snapping and tap precision. |
| Pixel snap | scroll is an int; every row element lands on whole px (`Px.At`/`Px.Mid` with int rows). |
| Hits | A cell's click area is its rect ∩ viewport. A row wholly outside the viewport has its `Clickable` disabled. |
| Outside click | Unchanged (closes). A drag that started inside and ends outside does not close (true today: the press belongs to the cell). |
| Keys / Esc | Unchanged. No keyboard scrolling added. |
| S = 0 (n ≤ 3) | No bar, wheel and drag ignored, taps as today. |

**Text clipping.** Labels are TextMeshPro, which a SpriteMask may not clip. Required look: text clipped at the viewport edge
like the sprites. Accepted fallback: a row's label and value text are hidden while their text box is not fully inside the viewport
(the cell sprite still clips). Use a SpriteMask custom sorting range so only the panel's rows are affected.

### 1.6 Mockups (1x, schematic; abs y on the left)

English, desktop release (n 4), scroll 0:

```
 75 +==============================================================+
 88 |                         Settings                             |
124 |   ----------------------------------------------------------  |
127 |  .viewport 184..452.................................... |    |
129 |   Language            [            English            ] #    |
157 |   Sound effects       [  7  ########...               ] #    |
185 |   Music               [  5  #####.....                ] #    |
211 |  ..................................(Camera sway hidden).. |    |
215 |   ----------------------------------------------------------  |
219 |                       RESET PROGRESS                          |
231 |                       [   Back   ]                            |
285 +==============================================================+
```

English, scrolled to the end (scroll 28): rows Sound effects 129, Music 157, Camera sway 185 `[ # On ]`; thumb at y 149..210.

Vietnamese, phone with vibration (n 5), scroll 0 (labels 12 px tall, Coder's Crux 6 px/char):

```
129 |   Ngôn ngữ            [          Tiếng Việt           ] #    |
157 |   Âm thanh            [  7  ########...               ] #    |
185 |   Nhạc                [  5  #####.....                ] |    |
    |   (Lắc camera, Rung below; thumb 50 tall)                    |
219 |                (erase link: text as shipped)                  |
```

### 1.7 Vietnamese and overflow

Label slot 188..296 (108 px, 4 px before the cell). Widest: en "Sound effects" 78, "Camera sway" 66; vi "Lắc camera" 60, "Chế độ dev" 60,
"Âm thanh" 48, "Ngôn ngữ" 48, "Nhạc" 24, "Rung" 24. All fit; ≥ 30 px spare. Values: "Tiếng Việt" 60 in 150 centred; "10" 12 px in the
number slot 308..320; "Bật"/"Tắt" 18. A Vietnamese diacritic on a row cut by the viewport edge is clipped with its row (or hidden, fallback).

## 2. Pause menu

Today one column: Resume dy 50, Vibration 80, How to play 110, hint 137, Quit 152 (dy from `dialogTop` 75), button 120x26.
**Five buttons plus the hint do not fit one column** (pitch 28 from dy 40 ends at dy 220 > 210). So: **two columns, no scrolling.**
Left = the run, right = settings. Same 320x210 dialog, no new sprite.

| Element | x (left edge) | dy | Key |
|---|---|---|---|
| Resume | 184 | 50 | `ui.pause.resume` |
| How to play (greyed) | 184 | 80 | `ui.title.how_to_play` |
| hint, centred | centre 244 | 107 | `ui.pause.how_to_play_locked` |
| Quit to title | 184 | 122 | `ui.pause.quit` |
| Sound | 336 | 50 | **new** `ui.pause.sfx` en "Sound: {level}", vi "Âm thanh: {level}" |
| Music | 336 | 80 | **new** `ui.pause.music` en "Music: {level}", vi "Nhạc: {level}" |
| Vibration | 336 | 110 | `ui.pause.vibration` (only `Haptics.Supported`; nothing moves when hidden) |

Columns: 184..304 and 336..456, 32 px gap, 24 px side margins (as the Settings divider). Lowest edge abs 75+148 = 223, as today without vibration.
Sound/Music press: +1, 10 wraps to 0, plays `ui.click`, writes `settings.sfx` / `settings.music` (and `Sfx.Volume`) at once, saved as Vibration is.

Why "Sound" not "Sound effects": Alagard button text, calibrated on "Quit to title" = 85 px: "Sound effects: 10" = 126 px > 120 button;
"Sound: 10" 68, "Music: 10" 65, "Vibration: Off" 103 (ships today). Vi in Coder's Crux: "Âm thanh: 10" 72, "Nhạc: 10" 54, "Về trang chủ" 72,
"Chỉ có ở trang chủ" 108 (fits the 120 column).

```
 75 +==============================================================+
 85 |                           Paused                             |
125 |      [   Resume   ]                [  Sound: 7  ]             |
155 |      [How to play ]                [  Music: 5  ]             |
182 |    Only from the title             [Vibration: On]  (phones)  |
197 |      [Quit to title]                                          |
285 +==============================================================+
```

## 3. Numbered change list (`unity-gameplay-engineer`)

1. `Title.prefab` > Settings panel: add a `Rows` transform holding every row's label, value, cell, box, fill; add a `SpriteMask` at 184,127 268x86
   (1 px sprite scaled, custom sorting range covering the rows only); rows' SpriteRenderers `VisibleInsideMask`; text clipped or hidden per 1.5.
2. Add the Sound effects and Music rows (label, cell, number label, 10 pips) using the existing cell parts; wire `cellHit` to `StepSfx`/`StepMusic`,
   then refresh the row's number and pips.
3. `RefreshSettings`: build the visible row list in 1.2 order, place row k at rel 54 + 28k − scroll; divider at rel 140, reset at rel 144 always.
   Delete the `three`/no-vibration branch and the dev-vs-vibration shortcut.
4. Scroll: int `scroll`, S from 1.2; wheel, drag, threshold, clamp, hit clipping per 1.5; reset to 0 in `OpenSettings`.
5. Scroll bar: track + thumb sprites per 1.4; hidden when S = 0.
6. `TitleView.Layout`: remove `pitchNoVib`, `firstRowNoVib`, `dividerYNoVib`, `resetYNoVib`; add `viewX` 24, `viewY` 52, `viewW` 268, `viewH` 86,
   `barX` 295 (rel to `panelBox.x`), `barW` 3, `barMin` 8, `wheelStep` 14, `dragSlop` 4, `numberDx` 14, `pipStep` 10
   (pips reuse `valueDx` 26, `fillInset` 9, `fillSize` 8).
7. `Pause.prefab` / `PauseMenu.cs`: two columns per § 2; add Sound and Music `UiButton`s (cue `ui.click`); Vibration hides without moving others;
   drop `noVibrationUp` and the `PlaceButtons` shift.
8. `PauseMenu.Layout`: `dialogTop` 75, `buttonX` 184, `settingsX` 336 (new), `howToDy` 80, `quitDy` 122, `hintX` 244, `hintDy` 107,
   `sfxDy` 50, `musicDy` 80, `vibDy` 110 (new); remove `noVibrationUp`. Resume placed at (184, 75+50).

## 4. Test pins (`LayoutPinTests`)

- `TitleView_Prefab_KeepsTodaysLayout`: keep `pitch` 28, `firstRow` 54, `dividerX` 24, `dividerW` 272, `dividerH` 1, `dividerY` 140, `resetY` 144,
  `labelX` 188 and the rest; **remove** `pitchNoVib` 32, `firstRowNoVib` 58, `dividerYNoVib` 126, `resetYNoVib` 134; **add** `viewX` 24, `viewY` 52,
  `viewW` 268, `viewH` 86, `barX` 295, `barW` 3, `barMin` 8, `wheelStep` 14, `dragSlop` 4, `numberDx` 14, `pipStep` 10. `panelBox` unchanged
  (160, 75, 300, 150, 26).
- `PauseMenu_Prefab_KeepsTodaysLayout`: `dialogTop` 75, `buttonX` 184, `settingsX` 336, `howToDy` 80, `quitDy` 122, `hintX` 320 → **244**,
  `hintDy` 107, `sfxDy` 50, `musicDy` 80, `vibDy` 110; remove `noVibrationUp`.
- New rule tests (engineer's call where): S = 28(n−3) clamped at 0; thumb heights 62/50/41; a 4 px move turns a press into a drag
  that does not step the value; a 3 px move still steps it.

## 5. Web checks that click by position

- Settings rows on open: Language 129..155 (click 375,142), Sound effects 157..183 (375,170), Music 185..211 (375,198). Back 320,244 unchanged.
- `tools/web/descents.mjs:87` (375,146) still hits Language. `tools/web/mainhd2d.mjs:108` (Camera sway) must scroll first: two wheel-down
  steps (28 px), then click 375,198.
- Golden screenshots `title.settings.*`, `pause.menu.*` change and must be re-taken.
