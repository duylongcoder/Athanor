using System;
using Athanor.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Athanor.Game
{
    /// <summary>The title, shown over the candlelit workshop. Runs after PointerInput, so a press and a release are seen in their own frame.</summary>
    [DefaultExecutionOrder(10)]
    public sealed class TitleView : MonoBehaviour
    {
        const int O = 420;
        public bool BeginPressed { get; private set; }
        /// <summary>How to play or Watch intro was pressed (GameManager reads them while the title waits).</summary>
        public bool HowToPressed { get; private set; }
        public bool IntroPressed { get; private set; }
        /// <summary>Forgets a Begin that was answered by the skip question.</summary>
        public void ClearBegin() => BeginPressed = false;
        /// <summary>Presses Begin as a click would (PlayMode tests).</summary>
        public void RequestBegin() => PressBegin();
        public event Action JournalClicked, GoalsClicked, ResetConfirmed, SettingsClosed;
        /// <summary>The Settings panel or the "erase progress?" question is up: the buttons under it do nothing.</summary>
        public bool Asking => (confirm != null && confirm.gameObject.activeSelf) || (skip != null && skip.gameObject.activeSelf) || (panel != null && panel.gameObject.activeSelf);

        [SerializeField] Label logo, sub, progress, credit;
        [SerializeField] Transform confirm, panel, skip;
        Action<bool> skipAnswer;
        // the two-answer dialog serves two questions: skip the tutorial, and continue a put-down run. Its three lines, found by their keys.
        static readonly string[] SkipLines = { "ui.title.skip_prompt_title", "ui.title.skip_prompt_body1", "ui.title.skip_prompt_body2" };
        Label[] askLines;
        Settings settings;
        bool wired;
        // the six buttons under the logo (tools/web/webtest.mjs clicks them by position), then the two dialogs' buttons
        [SerializeField] UiButton begin, journal, goals, howTo, settingsButton, watchIntro;
        [SerializeField] UiButton eraseNo, eraseYes, skipTutorial, skipPlay, back;
        // Settings panel parts
        [SerializeField] Label langValue, vibValue, swayLabel, swayValue, resetLabel, vibLabel, langLabel;
        [SerializeField] Label sfxLabel, sfxNumber, musicLabel, musicNumber;
        [SerializeField] SpriteRenderer divider2, swayBox, swayFill, vibFill, vibBox;
        [SerializeField] SpriteRenderer[] cellEdge = new SpriteRenderer[5], cellFill = new SpriteRenderer[5];
        [SerializeField] Transform[] cell = new Transform[5];
        [SerializeField] Clickable[] cellHit = new Clickable[5];       // the Row indexes below: Vibration, Language, Sway, Sound effects, Music (Effects and Dev mode are added at run time)
        [SerializeField] Clickable settingsOutside, resetLink;
        /// <summary>The Settings viewport: a SpriteMask over the rows' box. The rows' sprites show only inside it.</summary>
        [SerializeField] SpriteMask viewport;
        /// <summary>The scroll bar: a 1 px track and a 3 px thumb, shown only when the rows overflow.</summary>
        [SerializeField] SpriteRenderer barTrack, barThumb;
        /// <summary>The volume rows' ten pips each: 0-9 Sound effects, 10-19 Music.</summary>
        [SerializeField] SpriteRenderer[] pips = new SpriteRenderer[20];
        const int RowVib = 0, RowLang = 1, RowSway = 2, RowSfx = 3, RowMusic = 4, RowFx = 5, RowDev = 6, Rows = 7;
        const int Pips = 10;
        readonly bool[] cellOver = new bool[Rows];
        // the Effects row (always) and the Dev mode row (when Dev.Available): copies of the Camera sway row, RowFx and RowDev of the cell arrays
        Label fxLabel, fxValue, devLabel, devValue; SpriteRenderer fxBox, fxFill, devBox, devFill;
        // per row: its label and its value (or number) text, and for the check-box rows the box and the tick
        readonly Label[] rowLabel = new Label[Rows], rowValue = new Label[Rows];
        readonly SpriteRenderer[] rowBox = new SpriteRenderer[Rows], rowTick = new SpriteRenderer[Rows];
        readonly int[] order = new int[Rows];       // the shown rows, top to bottom
        int shown, scroll;
        readonly ScrollDrag drag = new ScrollDrag();
        [SerializeField] Label[] outline = new Label[4];
        /// <summary>The title's positions and colours (art px, y down), stored in Title.prefab.</summary>
        [Serializable]
        public struct Layout
        {
            /// <summary>The screen's centre line, the logo's rest height and how far it rises from, and how far the four outline copies sit from it.</summary>
            public float centerX, logoY, logoRise, outlineSpread;
            /// <summary>The line under the buttons and the credit line, English and Vietnamese (the 12 px rows leave 2 px at the 360 px edge).</summary>
            public float progressY, progressYVi, creditY, creditYVi;
            /// <summary>The erase link's colour at rest and pointed at; the settings cells' fill at rest and pointed at, and how far the fill is inset.</summary>
            public Color resetRest, resetOver, cellRest, cellOver; public float cellInset;
            /// <summary>The settings rows: pitch and first row's drop, the lower divider's left, width and height and its drop, the erase link's drop.</summary>
            public float pitch, firstRow, dividerX, dividerW, dividerH, dividerY, resetY;
            /// <summary>Inside a row: label left, label and value drops, value left, check box inset and size, its fill's inset and size.</summary>
            public float labelX, labelDy, valueDy, valueDx, boxInset, boxSize, fillInset, fillSize;
            /// <summary>The scroll viewport (left and top from the panel, width, height), the bar's left from the panel and its width, the thumb's least height,
            /// the wheel step, the drag slop (all art px), a volume number's centre from the cell's left, and the pips' pitch.</summary>
            public float viewX, viewY, viewW, viewH, barX, barW, barMin, wheelStep, dragSlop, numberDx, pipStep;
        }
        /// <summary>The title's motion: logo fade-in, the sub-title's delay and fade, the glow's colour, base, swing and speed.</summary>
        [Serializable]
        public struct Timing
        {
            public float fadeIn, subDelay, subFade, glowBase, glowSwing, glowSpeed;
            public Color glow;
            /// <summary>Embers: sparks a second, x range, start height, speed ranges, colour, size and the share that fall.</summary>
            public float emberRate, emberY, emberSize, emberFall; public Vector2 emberX, emberVx, emberVy; public Color ember;
        }
        [SerializeField] Layout layout;
        [SerializeField] Timing timing;
        Vector3 Edge(int i) => i == 0 ? new Vector3(-layout.outlineSpread, 0, 0) : i == 1 ? new Vector3(layout.outlineSpread, 0, 0) : i == 2 ? new Vector3(0, layout.outlineSpread, 0) : new Vector3(0, -layout.outlineSpread, 0);
        [SerializeField] SpriteRenderer glow, shade;
        float age;

        FxRefs fx;

        /// <summary>Takes the player's settings (the title edits them and raises SettingsClosed when the panel closes) and hooks every
        /// click. GameManager calls it once at start.</summary>
        public void Bind(Settings playerSettings, FxRefs effects)
        {
            if (effects == null) throw new System.ArgumentNullException(nameof(effects));
            fx = effects;
            settings = playerSettings;
            if (wired) return;
            wired = true;
            // their Awake runs only when a hidden dialog first opens
            begin.Bind(); journal.Bind(); goals.Bind(); howTo.Bind(); settingsButton.Bind(); watchIntro.Bind();
            eraseNo.Bind(); eraseYes.Bind(); skipTutorial.Bind(); skipPlay.Bind(); back.Bind();
            var lines = skip.GetComponentsInChildren<Label>(true);
            askLines = Array.ConvertAll(SkipLines, k => Array.Find(lines, l => l.Key == k)
                ?? throw new InvalidOperationException("TitleView: the Skip dialog has no line bound to " + k));
            journal.ClickCue = goals.ClickCue = back.ClickCue = null;     // Journal and Goals play ui.open, CloseSettings ui.back
            settingsButton.ClickCue = Cue.UiOpen;
            begin.Clicked += PressBegin;
            journal.Clicked += PressJournal;
            goals.Clicked += PressGoals;
            howTo.Clicked += PressHowTo;
            settingsButton.Clicked += OpenSettings;
            watchIntro.Clicked += PressIntro;
            eraseNo.Clicked += CancelErase;
            eraseYes.Clicked += ConfirmErase;
            skipTutorial.Clicked += SkipTutorial;
            skipPlay.Clicked += PlayTutorial;
            back.Clicked += CloseSettings;
            settingsOutside.onClick = CloseSettings;                        // a click outside closes
            CopySwayRow(RowFx, "effects", "ui.settings.effects", out fxLabel, out fxValue, out fxBox, out fxFill);
            if (Dev.Available) CopySwayRow(RowDev, "dev", "ui.settings.dev", out devLabel, out devValue, out devBox, out devFill);
            // a press that became a drag changes no value
            cellHit[RowVib].onClick = Tap(ToggleVibration);
            cellHit[RowLang].onClick = Tap(ToggleLanguage);
            cellHit[RowSway].onClick = Tap(ToggleSway);
            cellHit[RowSfx].onClick = Tap(StepSfx);
            cellHit[RowMusic].onClick = Tap(StepMusic);
            cellHit[RowFx].onClick = Tap(ToggleEffects);
            if (cellHit.Length > RowDev) cellHit[RowDev].onClick = Tap(ToggleDev);
            for (int i = 0; i < cellHit.Length; i++)
            {
                int k = i;
                cellHit[k].onEnter = () => { cellOver[k] = !drag.Dragging; PaintCell(k); };
                cellHit[k].onExit = () => { cellOver[k] = false; PaintCell(k); };
            }
            MapRows();
            // a volume number is centred on its pips (the face and its shadow), whatever the font's own ascent
            foreach (var n in new[] { sfxNumber, musicNumber })
            {
                n.main.verticalAlignment = TMPro.VerticalAlignmentOptions.Middle; n.main.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                if (n.shadow != null) { n.shadow.verticalAlignment = TMPro.VerticalAlignmentOptions.Middle; n.shadow.rectTransform.pivot = new Vector2(0.5f, 0.5f); }
            }
            barTrack.color = Art.Palette.edge; barThumb.color = Art.Palette.gold;
            viewport.transform.position = Px.Mid(panelBox.x + layout.viewX, panelBox.y + layout.viewY, layout.viewW, layout.viewH);
            viewport.transform.localScale = new Vector3(layout.viewW / Px.DotSize, layout.viewH / Px.DotSize, 1);
            resetLink.onClick = AskErase;
            resetLink.onEnter = () => resetLabel.Color = layout.resetOver;
            resetLink.onExit = () => resetLabel.Color = layout.resetRest;
            Loc.Changed += Relayout;
        }

        void OnDestroy()
        {
            Loc.Changed -= Relayout;
            if (!wired) return;
            begin.Clicked -= PressBegin;
            journal.Clicked -= PressJournal;
            goals.Clicked -= PressGoals;
            howTo.Clicked -= PressHowTo;
            settingsButton.Clicked -= OpenSettings;
            watchIntro.Clicked -= PressIntro;
            eraseNo.Clicked -= CancelErase;
            eraseYes.Clicked -= ConfirmErase;
            skipTutorial.Clicked -= SkipTutorial;
            skipPlay.Clicked -= PlayTutorial;
            back.Clicked -= CloseSettings;
        }

        void PressBegin() { if (!Asking) BeginPressed = true; }
        void PressJournal() => JournalClicked?.Invoke();
        void PressGoals() => GoalsClicked?.Invoke();
        void PressHowTo() { if (!Asking) HowToPressed = true; }
        void PressIntro() { if (!Asking) IntroPressed = true; }
        void AskErase() => confirm.gameObject.SetActive(true);
        void CancelErase() => confirm.gameObject.SetActive(false);
        void ConfirmErase() { confirm.gameObject.SetActive(false); ResetConfirmed?.Invoke(); }
        void SkipTutorial() => AnswerSkip(false);
        void PlayTutorial() => AnswerSkip(true);

        /// <summary>Asks "Skip the tutorial?"; answer(true) = play it, answer(false) = skip.</summary>
        public void AskSkip(Action<bool> answer)
        {
            for (int i = 0; i < askLines.Length; i++) askLines[i].SetKey(SkipLines[i]);
            skipTutorial.Text.SetKey("ui.title.skip_tutorial"); skipPlay.Text.SetKey("ui.title.skip_prompt_play");
            skipAnswer = answer; skip.gameObject.SetActive(true);
        }

        /// <summary>Offers the run of the week (WeeklyRun) with the dialog of the skip question; answer(true) = play it, answer(false) = a new run.</summary>
        public void AskWeekly(string code, Action<bool> answer)
        {
            askLines[0].SetKey("ui.title.weekly_title"); askLines[1].SetKey("ui.title.weekly_body1"); askLines[2].SetKey("ui.run.code", ("code", code));
            skipTutorial.Text.SetKey("ui.title.new_run"); skipPlay.Text.SetKey("ui.title.weekly_play");
            skipAnswer = answer; skip.gameObject.SetActive(true);
        }

        /// <summary>Asks "A run is waiting" with the dialog of the skip question; answer(true) = continue it, answer(false) = a new run.</summary>
        public void AskResume(int depth, Action<bool> answer)
        {
            askLines[0].SetKey("ui.title.resume_title"); askLines[1].SetKey("ui.title.resume_body1", ("depth", depth)); askLines[2].SetKey("ui.title.resume_body2");
            skipTutorial.Text.SetKey("ui.title.new_run"); skipPlay.Text.SetKey("ui.title.continue");
            skipAnswer = answer; skip.gameObject.SetActive(true);
        }

        /// <summary>Offers the kept checkpoint (Release 2) with the dialog of the skip question; answer(true) = start at that depth, answer(false) = from the top.</summary>
        public void AskCheckpoint(int depth, Action<bool> answer)
        {
            askLines[0].SetKey("ui.title.checkpoint_title"); askLines[1].SetKey("ui.title.checkpoint_body1", ("depth", depth)); askLines[2].SetKey("ui.title.checkpoint_body2");
            skipTutorial.Text.SetKey("ui.title.from_top"); skipPlay.Text.SetKey("ui.title.from_depth", ("depth", depth));
            skipAnswer = answer; skip.gameObject.SetActive(true);
        }

        void AnswerSkip(bool play) { skip.gameObject.SetActive(false); var a = skipAnswer; skipAnswer = null; a?.Invoke(play); }

        // Vietnamese rows are 12 px, so the lines under the buttons sit 2 px higher (the 360 px edge leaves 2 px).
        float ProgressY => Loc.Vi ? layout.progressYVi : layout.progressY;
        float CreditY => Loc.Vi ? layout.creditYVi : layout.creditY;

        /// <summary>The language changed: move what depends on it and rewrite the Settings values.</summary>
        void Relayout()
        {
            progress.transform.position = Px.At(layout.centerX, ProgressY);
            credit.transform.position = Px.At(layout.centerX, CreditY);
            RefreshSettings();
        }

        // ---- Settings panel ----------------------------------------------------------------------

        const int P = O + 20;
        /// <summary>The panel's top-left corner and the value cells' left edge, width and height (art px), stored in Title.prefab.</summary>
        [Serializable]
        public struct PanelBox { public int x, y, cellX, cellW, cellH; }
        [SerializeField] PanelBox panelBox;
        float CellMid => panelBox.cellX + panelBox.cellW / 2f;

        void PaintCell(int i)
        {
            cellEdge[i].color = cellOver[i] ? Art.Palette.gold : Art.Palette.edge;
            cellFill[i].color = cellOver[i] ? layout.cellOver : layout.cellRest;
        }

        /// <summary>Wraps a click so it does nothing when the press turned into a drag.</summary>
        Action Tap(Action click) => () => { if (!drag.Dragging) click(); };

        /// <summary>The cell's box and its hit area, which is the part of the cell inside the viewport (none: the hit is off).</summary>
        void PlaceCell(int i, int rowY)
        {
            cellEdge[i].transform.position = Px.Mid(panelBox.cellX, rowY, panelBox.cellW, panelBox.cellH);
            float fillW = panelBox.cellW - 2 * layout.cellInset, fillH = panelBox.cellH - 2 * layout.cellInset;
            cellFill[i].transform.position = Px.Mid(panelBox.cellX + layout.cellInset, rowY + layout.cellInset, fillW, fillH);
            bool hit = ScrollRows.Clip(rowY, panelBox.cellH, ViewTop, layout.viewH, out float top, out float h);
            cellHit[i].enabled = hit;
            if (!hit) return;
            cellHit[i].transform.position = Px.Mid(panelBox.cellX, top, panelBox.cellW, h);
            cellHit[i].size = new Vector2(panelBox.cellW, h); cellHit[i].offset = Vector2.zero;
        }

        float ViewTop => panelBox.y + layout.viewY;
        /// <summary>The gap between the viewport's top and the first row (also below the last): 2 art px.</summary>
        int Pad => Mathf.RoundToInt(layout.firstRow - layout.viewY);
        int Pitch => Mathf.RoundToInt(layout.pitch);
        int MaxScroll => ScrollRows.Max(shown, Pitch, Pad, Mathf.RoundToInt(layout.viewH));

        /// <summary>
        /// Adds an on/off row as a copy of the Camera sway row (the Effects row; the Dev mode row in dev builds), so the prefab stays
        /// as shipped and a release build has no trace of the Dev row.
        /// </summary>
        void CopySwayRow(int row, string name, string key, out Label label, out Label value, out SpriteRenderer box, out SpriteRenderer fill)
        {
            var parent = cell[RowSway].parent;
            label = Instantiate(swayLabel, parent); label.SetKey(key);
            value = Instantiate(swayValue, parent);
            box = Instantiate(swayBox, parent); fill = Instantiate(swayFill, parent);
            var c = Instantiate(cell[RowSway], parent);
            c.name = "cell " + name;
            int e = cellEdge[RowSway].transform.GetSiblingIndex(), f = cellFill[RowSway].transform.GetSiblingIndex(), h = cellHit[RowSway].transform.GetSiblingIndex();
            int size = Math.Max(cell.Length, row + 1);
            Array.Resize(ref cell, size); Array.Resize(ref cellEdge, size); Array.Resize(ref cellFill, size); Array.Resize(ref cellHit, size);
            cell[row] = c;
            cellEdge[row] = c.GetChild(e).GetComponent<SpriteRenderer>();
            cellFill[row] = c.GetChild(f).GetComponent<SpriteRenderer>();
            cellHit[row] = c.GetChild(h).GetComponent<Clickable>();
        }

        void MapRows()
        {
            rowLabel[RowVib] = vibLabel; rowLabel[RowLang] = langLabel; rowLabel[RowSway] = swayLabel; rowLabel[RowSfx] = sfxLabel; rowLabel[RowMusic] = musicLabel; rowLabel[RowFx] = fxLabel; rowLabel[RowDev] = devLabel;
            rowValue[RowVib] = vibValue; rowValue[RowLang] = langValue; rowValue[RowSway] = swayValue; rowValue[RowSfx] = sfxNumber; rowValue[RowMusic] = musicNumber; rowValue[RowFx] = fxValue; rowValue[RowDev] = devValue;
            rowBox[RowVib] = vibBox; rowBox[RowSway] = swayBox; rowBox[RowFx] = fxBox; rowBox[RowDev] = devBox;
            rowTick[RowVib] = vibFill; rowTick[RowSway] = swayFill; rowTick[RowFx] = fxFill; rowTick[RowDev] = devFill;
        }

        /// <summary>Lists the rows (Language, Sound effects, Music, Camera sway, Effects, then Vibration where the device can and Dev mode in dev builds), clamps the
        /// scroll to them and writes every value.</summary>
        void RefreshSettings()
        {
            if (panel == null) return;
            shown = 0;
            order[shown++] = RowLang; order[shown++] = RowSfx; order[shown++] = RowMusic; order[shown++] = RowSway; order[shown++] = RowFx;
            if (Haptics.Supported) order[shown++] = RowVib;
            if (devBox != null) order[shown++] = RowDev;
            scroll = ScrollRows.Clamp(scroll, MaxScroll);
            langValue.Text = Loc.NativeName;
            WriteToggle(RowSway, settings.sway); WriteToggle(RowFx, settings.effects); WriteToggle(RowVib, settings.haptics);
            if (devBox != null) WriteToggle(RowDev, settings.devMode);
            WriteVolume(RowSfx); WriteVolume(RowMusic);
            LayoutRows();
        }

        /// <summary>Puts every shown row at its place for the current scroll (no value is written): the viewport and the lower parts do not move.</summary>
        void LayoutRows()
        {
            divider2.transform.position = Px.Mid(panelBox.x + layout.dividerX, panelBox.y + layout.dividerY, layout.dividerW, layout.dividerH);
            resetLabel.transform.position = Px.At(layout.centerX, panelBox.y + layout.resetY);
            for (int i = 0; i < Rows; i++)
            {
                bool on = false;
                for (int k = 0; k < shown; k++) if (order[k] == i) on = true;
                if (devBox == null && i == RowDev) continue;
                cell[i].gameObject.SetActive(on);
                if (!on) { rowLabel[i].gameObject.SetActive(false); rowValue[i].gameObject.SetActive(false); }
                if (rowBox[i] != null) rowBox[i].gameObject.SetActive(on);
                if (rowTick[i] != null && !on) rowTick[i].gameObject.SetActive(false);
                if (i == RowSfx || i == RowMusic) for (int p = 0; p < Pips; p++) pips[(i - RowSfx) * Pips + p].gameObject.SetActive(on);
            }
            int pitch = Pitch, view = Mathf.RoundToInt(layout.viewH);
            for (int k = 0; k < shown; k++)
            {
                int i = order[k], top = Mathf.RoundToInt(panelBox.y + layout.firstRow) + k * pitch - scroll;
                PlaceCell(i, top);
                rowLabel[i].transform.position = Px.At(layout.labelX, top + layout.labelDy);
                // text is not clipped by the mask: a row's words show only while the whole row is inside the viewport
                bool whole = ScrollRows.Inside(top, panelBox.cellH, ViewTop, view);
                rowLabel[i].gameObject.SetActive(whole); rowValue[i].gameObject.SetActive(whole);
                if (i == RowLang) rowValue[i].transform.position = Px.At(CellMid, top + layout.valueDy);
                else if (i == RowSfx || i == RowMusic)
                {
                    rowValue[i].transform.position = Px.At(panelBox.cellX + layout.numberDx, top + layout.fillInset + layout.fillSize / 2f);
                    for (int p = 0; p < Pips; p++)
                        pips[(i - RowSfx) * Pips + p].transform.position = Px.Mid(panelBox.cellX + layout.valueDx + p * layout.pipStep, top + layout.fillInset, layout.fillSize, layout.fillSize);
                }
                else
                {
                    rowBox[i].transform.position = Px.Mid(panelBox.cellX + layout.boxInset, top + layout.boxInset, layout.boxSize, layout.boxSize);
                    rowTick[i].transform.position = Px.Mid(panelBox.cellX + layout.fillInset, top + layout.fillInset, layout.fillSize, layout.fillSize);
                    rowValue[i].transform.position = Px.At(panelBox.cellX + layout.valueDx, top + layout.valueDy);
                }
            }
            for (int i = 0; i < cell.Length; i++) PaintCell(i);
            PlaceBar();
        }

        /// <summary>The scroll bar: a track the height of the viewport less 2 px at each end and a thumb that travels it; hidden when nothing scrolls.</summary>
        void PlaceBar()
        {
            int max = MaxScroll, view = Mathf.RoundToInt(layout.viewH), pad = Pad;
            bool bar = max > 0;
            barTrack.gameObject.SetActive(bar); barThumb.gameObject.SetActive(bar);
            if (!bar) return;
            int track = view - 2 * pad, top = Mathf.RoundToInt(panelBox.y + layout.viewY) + pad;
            int thumb = ScrollRows.ThumbH(track, view, shown * Pitch + pad, Mathf.RoundToInt(layout.barMin));
            float mid = panelBox.x + layout.barX + (layout.barW - 1) / 2f;
            barTrack.transform.position = Px.Mid(mid, top, 1, track);
            barTrack.transform.localScale = new Vector3(1 / Px.DotSize, track / Px.DotSize, 1);
            barThumb.transform.position = Px.Mid(panelBox.x + layout.barX, top + ScrollRows.ThumbTop(track, thumb, scroll, max), layout.barW, thumb);
            barThumb.transform.localScale = new Vector3(layout.barW / Px.DotSize, thumb / Px.DotSize, 1);
        }

        /// <summary>One on/off row's text and tick.</summary>
        void WriteToggle(int i, bool on)
        {
            if (rowValue[i] == null) return;
            rowTick[i].gameObject.SetActive(on && IsShown(i));
            rowValue[i].SetKey(on ? "ui.settings.on" : "ui.settings.off");
        }

        bool IsShown(int row) { for (int k = 0; k < shown; k++) if (order[k] == row) return true; return false; }

        /// <summary>A volume row's number and its ten pips: gold up to the level, dark after.</summary>
        void WriteVolume(int i)
        {
            int level = i == RowSfx ? settings.sfx : settings.music;
            rowValue[i].Text = level.ToString();
            for (int p = 0; p < Pips; p++) pips[(i - RowSfx) * Pips + p].color = p < level ? Art.Palette.gold : Art.Palette.edge;
        }

        void ToggleSway() { Sfx.Play(Cue.UiToggle); settings.sway = !settings.sway; RefreshSettings(); }

        /// <summary>The Effects row: the depth effects on or off (GameManager shows the change at once; saved when the panel closes).</summary>
        void ToggleEffects() { Sfx.Play(Cue.UiToggle); settings.effects = !settings.effects; RefreshSettings(); }

        /// <summary>One press of the Sound effects row: +1, 10 wraps to 0. Applies at once and clicks at the new level; saved when the panel closes.</summary>
        public void StepSfx()
        {
            settings.sfx = Next(settings.sfx);
            Sfx.Volume = settings.sfx;
            Sfx.Play(Cue.UiClick);
            WriteVolume(RowSfx);
        }

        /// <summary>One press of the Music row: +1, 10 wraps to 0. The music player reads <c>Settings.music</c> and fades to it; the click is the sound-effects level.</summary>
        public void StepMusic()
        {
            settings.music = Next(settings.music);
            Sfx.Play(Cue.UiClick);
            WriteVolume(RowMusic);
        }

        static int Next(int volume) => (Settings.MaxVolume < volume + 1) ? 0 : volume + 1;

        void ToggleDev() { Sfx.Play(Cue.UiToggle); settings.devMode = !settings.devMode; RefreshSettings(); }

        /// <summary>How far the rows are scrolled (0..the most the rows allow).</summary>
        public int Scroll => scroll;

        /// <summary>Scrolls the rows to this offset (clamped), as the wheel or a drag does.</summary>
        public void ScrollTo(int offset)
        {
            scroll = ScrollRows.Clamp(offset, MaxScroll);
            LayoutRows();
        }

        void OpenSettings() { scroll = 0; drag.Press(0, 0, 0); drag.Release(); RefreshSettings(); panel.gameObject.SetActive(true); }

        void CloseSettings()
        {
            if (confirm.gameObject.activeSelf) return;
            panel.gameObject.SetActive(false);
            Sfx.Play(Cue.UiBack);
            SettingsClosed?.Invoke();
        }

        void ToggleVibration()
        {
            Sfx.Play(Cue.UiToggle);
            settings.haptics = !settings.haptics;
            Haptics.Enabled = settings.haptics;
            if (settings.haptics) Haptics.Pulse(Haptics.Discovery);      // the toggle pulses once when turned on
            RefreshSettings();
        }

        /// <summary>A tap anywhere on the value: English and Vietnamese take turns. Applies at once.</summary>
        void ToggleLanguage()
        {
            Sfx.Play(Cue.UiToggle);
            string next = Loc.Vi ? Loc.English : Loc.Vietnamese;
            settings.language = next;
            Dev.Hook("[loc] " + next);
            Loc.Set(next);                  // Relayout (a Loc.Changed handler) refreshes the panel
        }

        /// <summary>Shows the title with its progress line (level is the player's, Profile.Level).</summary>
        public void Open(int known, int total, int goalsDone, int goals, int level = 1)
        {
            BeginPressed = HowToPressed = IntroPressed = false; age = 0;
            skip.gameObject.SetActive(false);
            confirm.gameObject.SetActive(false); panel.gameObject.SetActive(false);
            Progress(known, total, goalsDone, goals, level);
            gameObject.SetActive(true);
            Update();
        }

        /// <summary>The line under the buttons: the player's level, and how much of the journal and of the goals is done.</summary>
        public void Progress(int known, int total, int goalsDone, int goals, int level = 1)
        {
            // bound to its key, so a language switch rewrites it after the font swap (an unbound label kept Vietnamese text under the English font)
            if (known > 0 || goalsDone > 0) progress.SetKey("ui.title.progress", ("level", level), ("known", known), ("total", total), ("done", goalsDone), ("goals", goals));
            else { progress.Bind(null); progress.Text = ""; }
        }

        public void Close() => gameObject.SetActive(false);

        /// <summary>The wheel (anywhere over the dialog) and a press-drag on the viewport scroll the rows; the thumb only shows where they are.</summary>
        void ScrollInput()
        {
            int max = MaxScroll;
            if (max <= 0 || confirm.gameObject.activeSelf) return;
            var w = PointerInput.World;
            float x = w.x + Px.W / 2f, y = Px.H / 2f - w.y;
            int now = scroll;
            var mouse = Mouse.current;
            if (mouse != null && x >= panelBox.x && x < panelBox.x + 320 && y >= panelBox.y && y < panelBox.y + 210)
                now = ScrollRows.Wheel(now, mouse.scroll.ReadValue().y, Mathf.RoundToInt(layout.wheelStep), max);
            float vx = panelBox.x + layout.viewX, vy = ViewTop;
            if (PointerInput.Down && x >= vx && x < vx + layout.viewW && y >= vy && y < vy + layout.viewH) drag.Press(x, y, scroll);
            if (drag.Held)
            {
                if (PointerInput.Held) now = drag.Move(x, y, Mathf.RoundToInt(layout.dragSlop), max, now);
                else drag.Release();
            }
            if (drag.Dragging) for (int i = 0; i < cellOver.Length; i++) if (cellOver[i]) { cellOver[i] = false; PaintCell(i); }
            if (now == scroll) return;
            scroll = now;
            LayoutRows();
        }

        void Update()
        {
            if (panel.gameObject.activeSelf) ScrollInput();
            age += Time.deltaTime;
            float k = Mathf.Clamp01(age / timing.fadeIn), pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * timing.glowSpeed);
            logo.Alpha = k; sub.Alpha = Mathf.Clamp01((age - timing.subDelay) / timing.subFade);
            var at = Px.At(layout.centerX, layout.logoY + Mathf.Round((1 - Anim.OutCubic(k)) * layout.logoRise));
            logo.transform.position = at;
            for (int i = 0; i < outline.Length; i++) { outline[i].transform.position = at + Edge(i); outline[i].Alpha = k; }
            glow.color = new Color(timing.glow.r, timing.glow.g, timing.glow.b, k * (timing.glowBase + timing.glowSwing * pulse));
            // embers drifting up past the title
            if (fx != null && UnityEngine.Random.value < timing.emberRate * Time.deltaTime)
                fx.Sparks.Emit(Px.At(UnityEngine.Random.Range(timing.emberX.x, timing.emberX.y), timing.emberY), new Vector2(UnityEngine.Random.Range(timing.emberVx.x, timing.emberVx.y), UnityEngine.Random.Range(timing.emberVy.x, timing.emberVy.y)),
                    timing.ember, timing.emberSize, O + 2, -2, UnityEngine.Random.value < timing.emberFall);
        }
    }
}
