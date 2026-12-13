using System;
using System.Collections;
using Athanor.Gameplay;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Athanor.Game
{
    /// <summary>
    /// The short story beats built from text and a few effects: the intro, the descent between depths, and the ending.
    /// A click finishes the line being written, then moves on.
    /// </summary>
    public sealed class SimpleCutscene : Cutscene
    {
        /// <summary>Stops what this component started so nothing runs on into the next Play (domain reload off).</summary>
        void OnDestroy() { StopAllCoroutines(); Motion.StopOn(this); RestoreFrame(); }

        const float CX = 320;

        // ---- the numbers of the choreography, grouped by beat; Main.unity holds the values (see LayoutPinTests) ----

        /// <summary>The opening story: the fades round it and the holds between its lines, in seconds.</summary>
        [Serializable]
        public struct IntroPage
        {
            /// <summary>Fade in from black; a page's fade out between pages; the fade out to black at the end.</summary>
            public float fadeIn, lineFade, fadeOut;
            /// <summary>Hold after a line; after the last line of the last page; after the last line of an earlier page.</summary>
            public float hold, lastHold, finalHold;
            /// <summary>How long "click to begin" waits for a click.</summary>
            public float promptHold;
            /// <summary>A frame slides in from below (and the one before leaves upward, one strip of frame plus text band behind it) in this long.</summary>
            public float slide;
            /// <summary>Art y of a frame's centre: at rest in the top 240 px; waiting below the canvas bottom; gone above the top.</summary>
            public float restY, fromY, exitY;
            /// <summary>The colour behind the frames and the text band.</summary>
            public Color backdrop;
        }

        /// <summary>Descent beat 1, the win over the bench: "depth cleared" rises into place, with a flash, a shake and a burst.</summary>
        [Serializable]
        public struct DescentBanner
        {
            public float flash, flashSeconds, shake, shakeSeconds;
            /// <summary>The banner fades in and rises from art y fromY to toY in this long, then holds.</summary>
            public float rise, fromY, toY, hold;
            /// <summary>The burst over the bench: where (art y), and its flattening (see Sparks.Burst).</summary>
            public BurstSpec burst;
            public float burstY, burstSquash;
        }

        /// <summary>Descent beat 2, down the stair: the banner fades while the UI leaves the frame upward by scroll pixels; the window stays and goes to night halfway.</summary>
        [Serializable]
        public struct DescentLeave { public float fade, seconds, scroll; }

        /// <summary>Descent beat 3, the name of the place: fades in while the name rises from art y fromY to toY, then the line under it, then a hold.</summary>
        [Serializable]
        public struct DescentName { public float fade, rise, fromY, toY, introFade, hold; }

        /// <summary>Descent beat 4, arriving: the texts and the rune fade; streaks is the motes' strength meanwhile.</summary>
        [Serializable]
        public struct DescentArrive { public float streaks, fade, runeFade, seconds; }

        /// <summary>The depth's line at the start of a run: fade in, hold, fade out; the bench is dimmed by shade.</summary>
        [Serializable]
        public struct DepthLine { public float fade, hold; public Color shade; }

        /// <summary>The ending: the fades round the story, the hold after a line, the final flash and burst, the banner's place.</summary>
        [Serializable]
        public struct EndingBeat
        {
            public float fadeOut, fadeIn, hold, flash, flashSeconds, promptHold;
            /// <summary>The burst over the prize: where (art y); its colour is multiplied by the prize's glow.</summary>
            public BurstSpec burst;
            public float burstY, bannerY;
        }

        /// <summary>What Update draws each frame: the floating prize and its rays, the rune circle and its ring, the colours of the streams.</summary>
        [Serializable]
        public struct Look
        {
            /// <summary>The prize floats about art y prizeY (bobbing by bobAmplitude at bobSpeed); its glow and light at full strength.</summary>
            public float prizeY, bobSpeed, bobAmplitude, glowAlpha, lightIntensity;
            /// <summary>Rays: angle step, spin speed, scale of every other ray, colour (alpha at full strength).</summary>
            public float rayStep, raySpin, shortRay;
            public Color rayColor;
            /// <summary>Rune: brightness (also the ring's), pulse = base + amplitude * sin(speed * t), glow alpha.</summary>
            public float runeBright, pulseBase, pulseAmplitude, pulseSpeed, runeGlow;
            /// <summary>Ring: cycles per second; width and height at birth and how much each grows; alpha.</summary>
            public float ringSpeed, ringWidth, ringGrowW, ringHeight, ringGrowH, ringAlpha;
            /// <summary>Streams: the embers' colour; the streaks' and motes' brightness (the depth's colour times it) and the streaks' alpha.</summary>
            public Color emberColor;
            public float streakBright, streakAlpha, moteBright;
        }

        /// <summary>One looping stream: sort order, particles a second, life, where they are born (art x, y), their speed, gravity and chance to sparkle.</summary>
        [Serializable]
        public struct LoopSpec
        {
            public int order;
            public float rate, life, x0, x1, y0, y1, vx0, vx1, vy0, vy1, gravity, sparkle;
        }

        [SerializeField] IntroPage introPage;
        [SerializeField] DescentBanner descentBanner;
        [SerializeField] DescentLeave descentLeave;
        [SerializeField] DescentName descentName;
        [SerializeField] DescentArrive descentArrive;
        [SerializeField] DepthLine depthLine;
        [SerializeField] EndingBeat ending;
        [SerializeField] Look look;
        [SerializeField] LoopSpec emberSpec, streakSpec, moteSpec;
        /// <summary>Letters a second when a line is written out.</summary>
        [SerializeField] float typeRate;

        // the parts below are the Story Cutscene object of Main.unity (authored in the scene); the three loops are made at run time
        [SerializeField] GameObject room, workshop, bench;
        [SerializeField] Transform root;
        /// <summary>The group under root that the three particle loops are made in.</summary>
        [SerializeField] Transform streams;
        [SerializeField] SpriteRenderer shade, glow, ring, rune, icon, iconGlow;
        [SerializeField] SpriteRenderer[] bars = new SpriteRenderer[4];
        [SerializeField] Transform[] rays = new Transform[12];
        /// <summary>The sprite under each ray, found once, in the scene, so that Update does not look for it every frame.</summary>
        [SerializeField] SpriteRenderer[] rayFaces = new SpriteRenderer[12];
        [SerializeField] Label[] lines = new Label[3];
        /// <summary>The intro's own three lines in the text band under the frames (Main.unity; the ending keeps <see cref="lines"/> in its top slots).</summary>
        [SerializeField] Label[] bandLines = new Label[3];
        /// <summary>The two frames of the intro, used in turn: one rests while the other comes in.</summary>
        [SerializeField] SpriteRenderer[] frames = new SpriteRenderer[2];
        [SerializeField] Label small, big, banner, prompt, intro;
        [SerializeField] Light2D iconLight;
        Color tint = Color.white;
        FxRefs fx;

        /// <summary>Takes the effect players. GameManager calls it once at start.</summary>
        public void Bind(FxRefs effects)
        {
            if (effects == null) throw new System.ArgumentNullException(nameof(effects));
            fx = effects;
        }
        DepthRig rig;
        Vector3 displayRest, rootRest;      // the two things the UI slide moves itself, as they rest (the camera is ScreenFx's)
        bool tilesHidden;
        Vector3[] tileRest;      // where the tiles rest while they are off or sliding in (the world camera draws them, see SetSlide)
        bool tilesSliding;
        float raysOn, runeOn, embers, streaks;      // strengths of the looping effects, driven by the scripts below

        /// <summary>
        /// Takes the camera rig the descent slides the UI with and remembers where its parts rest. The UI camera draws every UI view
        /// (they place themselves in world coordinates, so moving them one by one would be undone each frame); the world picture and
        /// this cutscene's own objects are moved the same way so that they stay in the frame. Null: the slide is skipped.
        /// </summary>
        public void BindRig(DepthRig depthRig)
        {
            rig = depthRig;
            if (rig == null || rig.uiCamera == null) return;
                        displayRest = rig.worldDisplay != null ? rig.worldDisplay.transform.position : Vector3.zero;
            rootRest = root.position;
        }

        /// <summary>Shifts the UI camera, the world picture and this cutscene's root down by this many whole pixels (the UI then seems to go up); 0 is rest.</summary>
        public void SetSlide(float pixels)
        {
            if (rig == null || rig.uiCamera == null) return;
            var d = new Vector3(0, -Mathf.Round(pixels), 0);
            if (fx != null) fx.Screen.Slide = d;     // ScreenFx owns the camera position: it rewrites it every LateUpdate
            if (rig.worldDisplay != null) rig.worldDisplay.transform.position = displayRest + d;
            root.position = rootRest + d;
            if (!tilesSliding) return;
            // the tiles are drawn by the world camera, whose picture stays in the frame: they slide by their own transforms (world y is up)
            var view = bench.GetComponent<BenchView>();
            for (int i = 0; i < Bench.TileCount; i++) { var tile = view.Tile(i); if (tile != null) tile.transform.position = tileRest[i] - d; }
        }

        /// <summary>Everything the slide and the bench-hiding touched back at rest (also when a descent is cut off).</summary>
        public void RestoreFrame()
        {
            SetSlide(0);
            if (!tilesHidden) return;
            tilesHidden = tilesSliding = false;
            var view = bench != null ? bench.GetComponent<BenchView>() : null;
            if (view == null) return;
            for (int i = 0; i < Bench.TileCount; i++)
            {
                var tile = view.Tile(i);      // destroyed already when the scene unloads mid-descent
                if (tile == null) continue;
                tile.gameObject.SetActive(true);
                tile.transform.position = tileRest[i];
            }
        }

        public void HideTiles()
        {
            // the tiles are drawn by the world camera, which does not slide: they would stay behind, so they go with the first frame
            var view = bench.GetComponent<BenchView>();
            if (view == null) return;
            tilesHidden = true;
            tileRest = new Vector3[Bench.TileCount];
            for (int i = 0; i < Bench.TileCount; i++) { tileRest[i] = view.Tile(i).transform.position; view.Tile(i).gameObject.SetActive(false); }
        }

        /// <summary>The tiles come back at the start of the arrival, on whatever the slide is at, and slide in with the rest.</summary>
        void ShowTiles()
        {
            if (!tilesHidden) return;
            tilesSliding = true;
            var view = bench.GetComponent<BenchView>();
            for (int i = 0; i < Bench.TileCount; i++) view.Tile(i).gameObject.SetActive(true);
        }

        public override IEnumerator Play() => Intro();

        int introScene;
        /// <summary>The intro panel being shown (1..7); 0 before the first panel and once the intro is closed. The intro music follows it.</summary>
        public int IntroScene => introScene;

        /// <summary>Clears the stage. inRoom swaps the workshop for the cauldron room; letterbox adds the black bars.</summary>
        void Stage(bool inRoom, bool letterbox)
        {
            root.gameObject.SetActive(true);
            if (inRoom) { workshop.SetActive(false); bench.SetActive(false); room.SetActive(true); }
            foreach (var b in bars) b.enabled = letterbox;
            shade.color = glow.color = rune.color = ring.color = iconGlow.color = Color.clear;
            icon.enabled = false;
            foreach (var l in lines) { l.Text = ""; l.Alpha = 1; Visible(l, 99999); }
            foreach (var l in bandLines) { l.Text = ""; l.Alpha = 1; Visible(l, 99999); }
            foreach (var f in frames) { f.enabled = false; f.sprite = null; }
            small.Text = big.Text = banner.Text = prompt.Text = intro.Text = "";
            raysOn = runeOn = embers = streaks = 0;
            Update();
        }

        /// <summary>Puts the workshop back and hides everything this cutscene drew.</summary>
        public void Close()
        {
            introScene = 0;
            root.gameObject.SetActive(false);
            room.SetActive(false); workshop.SetActive(true);
            workshop.transform.position = Vector3.zero;
            RestoreFrame();
            raysOn = runeOn = embers = streaks = 0;
        }

        // ---- the three stories ---------------------------------------------------------------------

        /// <summary>The beats of <see cref="Intro"/> as seconds, from the serialized timings and the lines of the language now in use.</summary>
        public IntroTimeline IntroBeats() => new IntroTimeline(introPage, typeRate, k => Loc.T(k).Length);

        /// <summary>
        /// The opening story: seven static frames (<see cref="IntroPanels"/>). Each slides up from below the canvas into the top
        /// 240 px (the one before leaves upward at the same pace), then its line or lines are typed in the band under it, then a
        /// hold. A click finishes a slide, a line or a hold. Starts and ends on a black screen.
        /// </summary>
        public IEnumerator Intro()
        {
            introScene = 0;
            Begin();
            fx.Screen.SetBlack(1);
            Stage(true, false);
            shade.color = introPage.backdrop;
            embers = 0;
            yield return fx.Screen.FadeIn(introPage.fadeIn);
            ClearSkip();
            var panels = IntroPanels.All;
            for (int p = 0; p < panels.Length; p++)
            {
                introScene = p + 1;
                if (p > 0)
                {
                    // the page before fades its text out, then the lines are reused
                    yield return Anim.Over(introPage.lineFade, t => { foreach (var l in bandLines) l.Alpha = 1 - t; });
                    foreach (var l in bandLines) { l.Text = ""; l.Alpha = 1; }
                    ClearSkip();
                }
                var coming = frames[p % 2]; var going = p > 0 ? frames[(p - 1) % 2] : null;
                coming.sprite = Art.Lib.Sprite(panels[p].Frame); coming.enabled = true;
                var slide = Motion.Seq().Group(Motion.Move(coming.transform, Px.At(CX, introPage.fromY), Px.At(CX, introPage.restY), introPage.slide, Ease.OutCubic));
                if (going != null) slide.Group(Motion.Move(going.transform, Px.At(CX, introPage.restY), Px.At(CX, introPage.exitY), introPage.slide, Ease.OutCubic));
                yield return Motion.Wait(slide, () => Skipped);
                ClearSkip();
                if (going != null) going.enabled = false;
                var keys = panels[p].Keys;
                for (int i = 0; i < keys.Length; i++)
                {
                    yield return Type(bandLines[i], Loc.T(keys[i]));
                    yield return Hold(i < keys.Length - 1 ? introPage.hold : p == panels.Length - 1 ? introPage.lastHold : introPage.finalHold);
                }
            }
            prompt.Text = Loc.T("ui.common.click_to_begin");
            yield return Hold(introPage.promptHold);
            End();
            yield return fx.Screen.FadeOut(introPage.fadeOut);
            Close();
        }

        /// <summary>
        /// "Depth cleared" over the bench; the UI slides up out of the frame while the window stays, goes to night halfway
        /// (<paramref name="night"/>) and, when the UI is out, shows the new picture (<paramref name="midway"/>, which the flow uses to change
        /// the lighting and the picture); the next depth is named over it; then the frame is whole again. Times: <see cref="DescentTimeline"/>.
        /// <paramref name="arrive"/> sets the HUD to the next depth just before the UI slides back in (tiles included); the bench is whole when it returns.
        /// </summary>
        public IEnumerator Descent(int depth, string depthName, Color colour, Action night, Action midway, Action arrive = null)
        {
            Begin();
            Stage(false, false);
            tint = colour;
            // 1. the win, over the bench
            banner.Text = Loc.T("cutscene.depth_cleared");
            var win = descentBanner;
            fx.Screen.Flash(win.flash, win.flashSeconds); fx.Screen.Shake(win.shake, win.shakeSeconds);
            fx.Sparks.Burst(Px.At(CX, win.burstY), win.burst.count, win.burst.color, win.burst.speed, win.burst.life, win.burst.order, win.burst.gravity, win.burstSquash);
            yield return Motion.Seq()
                .Group(Motion.Fade(banner, 0, 1, win.rise))
                .Group(Motion.Move(banner.transform, Px.At(CX, win.fromY), Px.At(CX, win.toY), win.rise, Ease.OutBack))
                .ToYieldInstruction();
            yield return Hold(win.hold);
            // 2. down the stair: the UI slides up out of the frame, the window stays and goes dark halfway
            HideTiles();
            streaks = 1;
            bool dark = false;
            yield return Motion.Seq()
                .Group(Motion.Fade(banner, 1, 0, descentLeave.fade))
                .Group(Motion.Custom(this, 0f, descentLeave.scroll, descentLeave.seconds, (s, v) => s.SetSlide(v), Ease.InCubic))
                .Group(Motion.Custom(this, 0f, 1f, descentLeave.seconds, (s, k) => { if (!dark && k >= DescentTimeline.NightFraction) { dark = true; night?.Invoke(); } }, Ease.Linear))
                .ToYieldInstruction();
            if (!dark) night?.Invoke();
            banner.Text = "";
            bench.SetActive(false);
            RestoreFrame();
            midway?.Invoke();
            // 3. the name of the place, over the new picture
            small.Text = Loc.T("cutscene.depth", ("n", depth)); big.Text = depthName;
            string introKey = DepthLook.IntroKey(depth);       // Phase 5 UI mockup SPEC (f): the line under the name; none past depth 5
            intro.Text = introKey != null ? Loc.T(introKey) : "";
            intro.Alpha = 0;
            big.SetSize(depthName.Length > 20 ? 32 : 48);
            runeOn = 1;
            ClearSkip();
            yield return Motion.Seq()
                .Group(Motion.Fade(small, 0, 1, descentName.fade))
                .Group(Motion.Fade(big, 0, 1, descentName.fade))
                .Group(Motion.Move(big.transform, Px.At(CX, descentName.fromY), Px.At(CX, descentName.toY), descentName.rise, Ease.OutCubic))
                .ToYieldInstruction();
            if (introKey != null) yield return Motion.Seq().Group(Motion.Fade(intro, 0, 1, descentName.introFade)).ToYieldInstruction();
            yield return Hold(descentName.hold);
            // 4. arriving: the texts and the rune fade out over the room while the UI slides back in, on the next depth's HUD
            streaks = descentArrive.streaks;
            arrive?.Invoke();
            bench.SetActive(true);
            SetSlide(descentLeave.scroll);
            ShowTiles();
            yield return Motion.Seq()
                .Group(Motion.Fade(small, 1, 0, descentArrive.fade))
                .Group(Motion.Fade(big, 1, 0, descentArrive.fade))
                .Group(Motion.Fade(intro, 1, 0, descentArrive.fade))
                .Group(Motion.Custom(this, 1f, 0f, descentArrive.runeFade, (s, v) => s.runeOn = v, Ease.Linear))
                .Group(Motion.Custom(this, descentLeave.scroll, 0f, descentArrive.seconds, (s, v) => s.SetSlide(v), Ease.OutCubic))
                .ToYieldInstruction();
            End();
            RestoreFrame();
            root.gameObject.SetActive(false);
            streaks = runeOn = 0;
        }

        /// <summary>The beats of <see cref="Descent"/> as seconds, from the serialized timings (the depth has a line under its name or not).</summary>
        public DescentTimeline Timeline(bool hasIntro) => new DescentTimeline(descentBanner, descentLeave, descentName, descentArrive, hasIntro);

        /// <summary>
        /// The depth's line over the bench at the start of a run (depth 1 has no descent): fades in, holds, fades out, about 2.2 s
        /// at most; a click shortens the hold. Leaves the bench as it was; the caller keeps its input off meanwhile.
        /// </summary>
        public IEnumerator DepthIntro(string key)
        {
            Begin();
            Stage(false, false);
            shade.color = depthLine.shade;
            intro.Text = Loc.T(key); intro.Alpha = 0;
            ClearSkip();
            yield return Motion.Seq().Group(Motion.Fade(intro, 0, 1, depthLine.fade)).ToYieldInstruction();
            yield return Hold(depthLine.hold);
            yield return Motion.Seq().Group(Motion.Fade(intro, 1, 0, depthLine.fade)).ToYieldInstruction();
            intro.Text = "";
            End();
            root.gameObject.SetActive(false);
        }

        /// <summary>The ultimate substance over the cauldron. Stays on screen afterwards (the summary goes on top) until Close.</summary>
        public IEnumerator Ending(MaterialData ultimate)
        {
            Begin();
            yield return fx.Screen.FadeOut(ending.fadeOut);
            Stage(true, true);
            tint = Px.Hex(string.IsNullOrEmpty(ultimate.glow) ? "#fff6b8" : ultimate.glow);
            icon.sprite = Art.Lib.Sprite(ultimate.id); icon.enabled = true;
            raysOn = 1; embers = 1;
            yield return fx.Screen.FadeIn(ending.fadeIn);
            ClearSkip();
            string[] text = EndingLines(ultimate.id);
            for (int i = 0; i < text.Length; i++)
            {
                yield return Type(lines[i], text[i]);
                yield return Hold(ending.hold);
            }
            fx.Screen.Flash(ending.flash, ending.flashSeconds);
            var finale = ending.burst; finale.color = Mul(tint, finale.color);
            finale.Play(fx.Sparks, Px.At(CX, ending.burstY));
            foreach (var l in lines) l.Text = "";
            banner.Text = Loc.T("cutscene.great_work"); banner.Alpha = 1; banner.transform.position = Px.At(CX, ending.bannerY);
            prompt.Text = Loc.T("ui.common.click_to_continue");
            yield return Hold(ending.promptHold);
            prompt.Text = banner.Text = "";
            End();
        }

        /// <summary>The key of a WorldSeed's own second ending line (DECISIONS D09).</summary>
        public static string SeedLineKey(string seedId) => "story.ending.2." + seedId;

        /// <summary>
        /// The three ending lines for the seed a win made (DECISIONS D09): lines 1 and 3 are shared, line 2 is the seed's own,
        /// else the shared line 2 (a fixture's ultimate).
        /// </summary>
        public static string[] EndingLines(string seedId)
        {
            string own = SeedLineKey(seedId);
            return new[] { Loc.T("story.ending.1"), Loc.T(Loc.Has(own) ? own : "story.ending.2"), Loc.T("story.ending.3") };
        }

        // ---- pieces --------------------------------------------------------------------------------

        /// <summary>The colour times a glow, channel by channel; the alpha is the colour's.</summary>
        static Color Mul(Color a, Color b) => new Color(a.r * b.r, a.g * b.g, a.b * b.b, a.a);

        static void Visible(Label l, int characters)
        {
            l.main.maxVisibleCharacters = characters;
            if (l.shadow != null) l.shadow.maxVisibleCharacters = characters;
        }

        /// <summary>Writes a line out letter by letter; a click shows the rest at once.</summary>
        IEnumerator Type(Label label, string text)
        {
            label.Text = text;
            for (float n = 0; n < text.Length; n += Time.deltaTime * typeRate)
            {
                if (Skipped) { ClearSkip(); break; }
                Visible(label, (int)n);
                yield return null;
            }
            Visible(label, 99999);
        }

        /// <summary>Waits; a click ends the wait.</summary>
        IEnumerator Hold(float seconds)
        {
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                if (Skipped) { ClearSkip(); yield break; }
                yield return null;
            }
        }

        void Update()
        {
            if (root == null || !root.gameObject.activeSelf) return;
            float t = Time.time;
            // the floating prize and its rays
            var at = Px.Snap(Px.At(CX, look.prizeY + Mathf.Sin(t * look.bobSpeed) * look.bobAmplitude));
            icon.transform.position = at; iconGlow.transform.position = at;
            iconGlow.color = tint.Alpha(look.glowAlpha * raysOn);
            iconLight.transform.position = at; iconLight.color = tint; iconLight.intensity = look.lightIntensity * raysOn;
            for (int k = 0; k < rays.Length; k++)
            {
                rays[k].position = at;
                rays[k].rotation = Quaternion.Euler(0, 0, k * look.rayStep + t * look.raySpin);
                float spread = (k % 2 == 0 ? look.shortRay : 1) * raysOn;
                rays[k].localScale = new Vector3(spread, 1, 1);
                rayFaces[k].color = look.rayColor.Alpha(look.rayColor.a * raysOn);
            }
            // the rune circle and its widening ring under a depth's name
            rune.color = tint.Times(look.runeBright).Alpha(runeOn * (look.pulseBase + look.pulseAmplitude * Mathf.Sin(t * look.pulseSpeed)));
            float r = t * look.ringSpeed % 1;
            float ringX = (look.ringWidth + r * look.ringGrowW) / look.ringWidth, ringY = (look.ringHeight + r * look.ringGrowH) / look.ringHeight;
            ring.transform.localScale = new Vector3(ringX, ringY, 1);
            ring.color = tint.Times(look.runeBright).Alpha(runeOn * (1 - r) * look.ringAlpha);
            glow.color = tint.Alpha(look.runeGlow * runeOn);
            // the looping streams: embers off the fire, motes rushing upward while descending, motes off the rune
            if (emberLoop == null)
            {
                emberLoop = new Loop(streams, "embers", emberSpec);
                streakLoop = new Loop(streams, "streaks", streakSpec);
                runeLoop = new Loop(streams, "rune motes", moteSpec);
            }
            emberLoop.Draw(t, embers, look.emberColor);
            streakLoop.Draw(t, streaks, tint.Times(look.streakBright).Alpha(look.streakAlpha));
            runeLoop.Draw(t, runeOn, tint.Times(look.moteBright));
        }

        // ---- looping particle streams (drawn by Update) ---------------------------------------------------

        Loop emberLoop, streakLoop, runeLoop;

        /// <summary>
        /// A stream of glowing particles played as a loop instead of emitted: rate x life fixed slots, each reborn every
        /// life seconds at a hashed place and speed, so its position is a function of the clock. A slot shows for a
        /// life when it is reborn while the stream is on (with probability strength), so turning a stream on fills it
        /// from its source and turning it off lets the particles in flight finish, as an emitter would. One SparkMesh.
        /// </summary>
        sealed class Loop
        {
            readonly SparkMesh mesh;
            readonly int[] cycle;
            readonly bool[] on;
            readonly float life, x0, x1, y0, y1, vx0, vx1, vy0, vy1, gravity, sparkle;

            public Loop(Transform parent, string name, LoopSpec s)
            {
                int n = Mathf.CeilToInt(s.rate * s.life);
                cycle = new int[n]; on = new bool[n];
                for (int i = 0; i < n; i++) cycle[i] = int.MinValue;
                life = s.life; x0 = s.x0; x1 = s.x1; y0 = s.y0; y1 = s.y1;
                vx0 = s.vx0; vx1 = s.vx1; vy0 = s.vy0; vy1 = s.vy1; gravity = s.gravity; sparkle = s.sparkle;
                mesh = SparkMesh.Create(parent, name, s.order, Art.Lib.Sprite("dot"), Art.Lib.Sprite("sparkle"));
            }

            public void Draw(float t, float strength, Color color)
            {
                int n = cycle.Length;
                mesh.Begin();
                for (int i = 0; i < n; i++)
                {
                    float clock = t / life + (i + 0.5f + (Hash(i, 0, 9) - 0.5f) * 0.9f) / n;
                    int c = Mathf.FloorToInt(clock);
                    // reborn this frame: shown for this life if the stream is on now (a missed birth stays dark)
                    if (cycle[i] != c) { on[i] = cycle[i] == c - 1 && Hash(i, c, 0) < strength; cycle[i] = c; }
                    if (!on[i]) continue;
                    float a = (clock - c) * life;
                    float bornX = Mathf.Lerp(x0, x1, Hash(i, c, 1)), bornY = Mathf.Lerp(y0, y1, Hash(i, c, 2));
                    var p = Px.At(bornX, bornY);
                    float vx = Mathf.Lerp(vx0, vx1, Hash(i, c, 3)), vy = Mathf.Lerp(vy0, vy1, Hash(i, c, 4));
                    float fall = 0.5f * gravity * a * a;
                    var pos = new Vector2(p.x + vx * a, p.y + vy * a - fall);
                    mesh.Add(pos, color.Alpha(color.a * Mathf.Clamp01((life - a) / life * 2)), Hash(i, c, 5) < sparkle);
                }
                mesh.End();
            }

            static float Hash(int i, int c, int k)
            {
                unchecked
                {
                    uint h = (uint)i * 0x9E3779B1u ^ (uint)c * 0x85EBCA77u ^ (uint)k * 0xC2B2AE3Du;
                    h ^= h >> 15; h *= 0x2C1B3C6Du; h ^= h >> 12; h *= 0x297A2D39u; h ^= h >> 15;
                    return (h & 0xFFFFFF) / 16777216f;
                }
            }
        }
    }
}
