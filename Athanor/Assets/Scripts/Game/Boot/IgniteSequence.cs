using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Athanor.Gameplay;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Athanor.Game
{
    /// <summary>
    /// The choreography of one Ignite: the chain of reactions (pull in, squeeze, hold, burst, light into the potency bar, the
    /// number runs up; in three sizes, <see cref="Tier"/>), the moment the target is met, the discovery beat and cutscene, the flight of what was made to the rack, the spent tiles and the final potency.
    /// The Ignite is settled before this plays (<see cref="RunManager.SettleIgnite"/>); nothing here decides a rule.
    /// All pace, wait and look numbers are fields of <see cref="Timing"/>, <see cref="Look"/> and <see cref="Beat"/>.
    /// </summary>
    public sealed class IgniteSequence : MonoBehaviour
    {
        /// <summary>Stops what this component started so nothing runs on into the next Play (domain reload off).</summary>
        void OnDestroy() { StopAllCoroutines(); Motion.StopOn(this); }

        /// <summary>Paces, waits and durations, in seconds unless the name says otherwise.</summary>
        [System.Serializable]
        public struct Timing
        {
            /// <summary>Pace of a link: fixed when hurried or auto, else max(paceFloor, 1 - n * paceDecay).</summary>
            public float paceHurry, paceFloor, paceDecay;
            /// <summary>Pace of the flights to the rack, hurried or auto, and not.</summary>
            public float endPaceHurry, endPace;
            /// <summary>The discovery cutscene's hurry factor: base + step * min(discoveries so far, cap).</summary>
            public float discoverHurryBase, discoverHurryStep;
            public int discoverHurryCap;
            /// <summary>The held breath before the discovery cutscene.</summary>
            public float discoverBeat;
            /// <summary>Fizzle: wait with and without a hint, and how long the hint text floats.</summary>
            public float fizzleHintWait, fizzleWait, fizzleHintText;
            /// <summary>Sputter: wait and text duration.</summary>
            public float sputterWait, sputterText;
            /// <summary>The discovery's shake length.</summary>
            public float discoverShake;
            /// <summary>Rack flight: pop, fly, hold between them (each times the end pace), stagger between flights.</summary>
            public float rackPop, rackFly, rackHold, rackStagger;
            /// <summary>The wait after the flights: with something kept (times end pace), and without.</summary>
            public float rackWaitKept, rackWaitNone;
            /// <summary>How long the "lost" text of a dropped item floats.</summary>
            public float lostText;
            /// <summary>Chance per frame of a trail spark on a flying icon.</summary>
            public float rackTrailChance;
        }

        /// <summary>Bursts, offsets, sizes and colours.</summary>
        [System.Serializable]
        public struct Look
        {
            public BurstSpec fizzleBurst, sputterBurst, discoverBurst, pointsLand, rackLand;
            /// <summary>Tile flash colours (alpha included): fizzle, sputter.</summary>
            public Color fizzleFlash, sputterFlash;
            /// <summary>Multiplied by the material's glow: the rack trail; rackLand.color too.</summary>
            public Color rackTrailTint;
            /// <summary>The glow of a material that has none.</summary>
            public Color defaultGlow;
            /// <summary>Texts: new hint, spoiled, lost.</summary>
            public Color hintText, spoiledText, lostText;
            /// <summary>Where a reaction shows relative to its hub, and the offsets of the texts and streaks from it.</summary>
            public Vector3 hubLift, hintTextLift, spoilTileLift, spoilTextLift, drawLift, rackLift, rackUp;
            /// <summary>Where the "lost" text floats.</summary>
            public Vector2 lostAt;
            public float discoverShake;
            /// <summary>Trail sparks of a flight to the rack: jitter, life, sort order.</summary>
            public float rackJitter, rackLife;
            public int rackTrailOrder;
            /// <summary>The rack icon: halo size, halo alpha, pop scale, order of halo and icon, arc height.</summary>
            public float haloSize, haloAlpha, popScale, arcHeight;
            public int haloOrder, iconOrder;
            /// <summary>The size and the link of the chain (from 0) that make a reaction big (see <see cref="IsBig"/>).</summary>
            public int bigSize, bigChain;
        }

        /// <summary>One size of reaction. Seconds are at pace 1; shake is in pixels and dies away at shakeFade pixels a second.</summary>
        [Serializable]
        public struct Tier
        {
            /// <summary>How long the neighbours are pulled in, and how long everything stands still before the burst.</summary>
            public float charge, hold;
            public float shake, flash;
            /// <summary>How dark the room gets while it charges (0..1) and how much the candles flare.</summary>
            public float dim, heat;
            /// <summary>The burst's sparks and their speed, and the lights that fly into the potency bar.</summary>
            public int sparks; public float speed; public int lights;
        }

        /// <summary>The numbers of the approved mock (visual-2026-12, linkNew and met).</summary>
        [Serializable]
        public sealed class Beat
        {
            public Tier[] tiers =
            {
                new Tier { charge = 0.22f, hold = 0, shake = 1.5f, flash = 0.08f, dim = 0.17f, heat = 0.4f, sparks = 14, speed = 70, lights = 10 },
                new Tier { charge = 0.32f, hold = 0.06f, shake = 4, flash = 0.2f, dim = 0.33f, heat = 0.8f, sparks = 30, speed = 120, lights = 20 },
                new Tier { charge = 0.5f, hold = 0.12f, shake = 7, flash = 0.32f, dim = 0.55f, heat = 1.3f, sparks = 54, speed = 170, lights = 34 },
            };
            public Tier blast = new Tier { charge = 0.5f, hold = 0.14f, shake = 9, flash = 0.4f, dim = 0.55f, heat = 1.4f, sparks = 16, speed = 90 };
            /// <summary>A reaction worth this share of the depth's target is a very large one.</summary>
            public float hugeShare = 0.4f;
            /// <summary>Each link of a chain charges this much faster, down to chargeFloor, and waits this much less at its end.</summary>
            public float chargeStep = 0.02f, chargeFloor = 0.16f, waitStep = 0.05f, waitFloor = 0.2f;
            /// <summary>From the burst to the counter, from there to the next link, after a Blast, before and after the target's moment.</summary>
            public float scoreWait = 0.42f, linkWait = 0.42f, blastWait = 1.5f, metBefore = 0.3f, metWait = 1;
            public float shakeFade = 14, flashSeconds = 0.25f, wordSeconds = 1, bigWordSeconds = 1.3f, tick = 0.07f;
            /// <summary>The target's moment: shake, flash and candle flare.</summary>
            public float metShake = 4, metFlash = 0.25f, metHeat = 1.6f;
            public Color points = Hex(0xffe27a), combo = Hex(0xff9a5a), surge = Hex(0xffb04a), blastWord = Hex(0xff6a3a), blastFlash = Hex(0xffb070),
                gold = Hex(0xffd35a), ember = Hex(0xff7a2a), shadow = Hex(0x1a0c06);
            /// <summary>The chain's word, warmer with each link (the last one stays).</summary>
            public Color[] chain = { Hex(0x6ee6c8), Hex(0x6ee6c8), Hex(0x8fb4ff), Hex(0xffb0e8) };
            /// <summary>Past 1, so sparks bloom.</summary>
            public float sparkGlow = 2.2f;
            /// <summary>The wicks of the four candles on the bench and the wall (art pixels), and where the target's word stands.</summary>
            public Vector2[] candles = { new Vector2(211, 80), new Vector2(425, 80), new Vector2(158, 228), new Vector2(500, 226) };
            public Vector2 metWord = new Vector2(320, 108);
            /// <summary>The words keep between the HUD's two panels (art x).</summary>
            public Vector2 wordSpan = new Vector2(176, 464);
            public int dimOrder = 60, orbOrder = 140, sparkOrder = 150, wordOrder = 170, lightOrder = 172;

            static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        }

        /// <summary>
        /// How big a reaction plays, 1 to 3: a Surge, a Blast and one worth hugeShare of the target are 3; three tiles or more,
        /// or the third link of a chain, are 2 (<see cref="IsBig"/>).
        /// </summary>
        public static int TierOf(ReactionEvent e, int chain, long target, float hugeShare, int bigSize, int bigChain) =>
            e.Surge || e.Exploded || (target > 0 && e.Potency >= (decimal)hugeShare * target) ? 3 : IsBig(e.Tiles.Length, chain, bigSize, bigChain) ? 2 : 1;   // decimal: float 0.4f * 100 is not exactly 40

        /// <summary>A reaction that earns the bigger look: bigSize tiles or more, or the link of the chain numbered bigChain (from 0) or later.</summary>
        public static bool IsBig(int size, int chain, int bigSize, int bigChain) => size >= bigSize || chain >= bigChain;

        /// <summary>The points that just landed took the potency over the target for the first time. The final depth has no target.</summary>
        public static bool CrossedTarget(long before, long after, long target, bool finalDepth) => !finalDepth && target > 0 && before < target && after >= target;

        [SerializeField] Timing timing;
        [SerializeField] Look look;
        [SerializeField] Beat beat = new Beat();

        BenchView bench;
        ReactionCutscene reaction;
        FxRefs fx;
        ScreenFlow flow;
        ContentDb db;
        RunState run;
        WindowView window;
        SpriteRenderer dim;
        long shownPotency;
        bool auto, exploded;
        float pace = 1;

        /// <summary>True once the player pressed during the Ignite: what is left of it, the wait now running too, plays fast. GameManager sets it.</summary>
        public bool Hurry { get; set; }

        /// <summary>Hands the sequence what it plays on.</summary>
        public void Bind(BenchView bench, ReactionCutscene reaction, FxRefs fx, ScreenFlow flow, WindowView window)
        {
            this.bench = bench; this.reaction = reaction; this.fx = fx; this.flow = flow; this.window = window;
        }

        /// <summary>Calls step (if any) with 0..1 over the seconds at the link's pace; a press speeds up the rest of it at once.</summary>
        IEnumerator Over(float seconds, Action<float> step = null)
        {
            for (float t = 0; t < seconds; t += Time.deltaTime / (Hurry || auto ? timing.paceHurry : pace)) { step?.Invoke(t / seconds); yield return null; }
            step?.Invoke(1);
        }

        /// <summary>
        /// Plays an Ignite that is already settled: the chain, the flights to the rack, the dropped items and the final
        /// potency, then the tutorial's lines. potencyBefore is the counter's value before the Ignite.
        /// </summary>
        public IEnumerator Play(IgniteOutcome outcome, RunState run, ContentDb db, long potencyBefore, TutorialManager tutorial, bool auto)
        {
            this.run = run; this.db = db; this.auto = auto;
            exploded = outcome.Exploded;
            Hurry = false;
            shownPotency = potencyBefore;
            int n = 0, shows = 0;
            foreach (var e in outcome.Events)
            {
                pace = Mathf.Max(timing.paceFloor, 1 - n * timing.paceDecay);
                if (e.Sputter) { bench.Hud.Note(e, db); yield return Sputter(e); }
                else if (e.Result == null) { bench.Hud.Note(e, db); yield return Fizzle(e); if (tutorial != null) yield return tutorial.AfterEvent(e, n); }
                else
                {
                    if (e.Discovery) yield return Discover(e, timing.discoverHurryBase + timing.discoverHurryStep * Mathf.Min(shows++, timing.discoverHurryCap));
                    bench.Hud.Note(e, db);
                    yield return React(e, n);
                    if (tutorial != null) yield return tutorial.AfterEvent(e, n);
                    n++;
                }
            }
            // what the chain made and left standing flies to the rack; everything else on the bench is spent
            int kept = outcome.Made.Count(m => m);
            int slot = Mathf.Max(0, run.Hand.Count(IsDiscovery) - kept);
            float endPace = Hurry || auto ? timing.endPaceHurry : timing.endPace;
            for (int i = 0; i < Gameplay.Bench.TileCount; i++)
            {
                var tile = bench.Tile(i);
                if (tile.Material == null) continue;
                if (outcome.Made[i] && outcome.Final[i] != null)
                {
                    var m = db.Material(outcome.Final[i]);
                    tile.Clear();
                    StartCoroutine(ToRack(m, GlowOf(m), tile.centre + look.rackLift, slot++, endPace));
                    yield return Anim.Wait(timing.rackStagger);
                }
                else StartCoroutine(tile.Consume());
            }
            yield return Anim.Wait(kept > 0 ? timing.rackWaitKept * endPace : timing.rackWaitNone);
            foreach (var id in outcome.Dropped)
                StartCoroutine(bench.FloatText(Loc.T("ui.bench.lost", ("item", db.Material(id).name)), Px.At(look.lostAt.x, look.lostAt.y), look.lostText, timing.lostText));
            shownPotency = run.Potency;
            bench.Hud.SetPotency(shownPotency);
            if (tutorial != null) yield return tutorial.AfterIgnite(new TutorialManager.IgniteOutcomeView { Events = outcome.Events });
        }

        bool IsDiscovery(string id) => db.Material(id).tier > 0;

        Color GlowOf(MaterialData m) => string.IsNullOrEmpty(m.glow) ? look.defaultGlow : Px.Hex(m.glow);

        static Color Mul(Color a, Color b) => new Color(a.r * b.r, a.g * b.g, a.b * b.b, a.a);

        /// <summary>Where a reaction shows: over its hub; for a pair that did nothing, between the two.</summary>
        Vector3 Between(ReactionEvent e) => e.Result != null
            ? bench.TileCentre(e.Hub) + look.hubLift
            : (bench.TileCentre(e.Tiles[0]) + bench.TileCentre(e.Tiles[e.Tiles.Length - 1])) / 2 + look.hubLift;

        void FlashTiles(ReactionEvent e, Color c) { foreach (int t in e.Tiles) bench.Tile(t).Flash(c); }

        /// <summary>A pair with no recipe: a grey puff, and a hint if there was something new to say.</summary>
        IEnumerator Fizzle(ReactionEvent e)
        {
            var mid = Between(e);
            FlashTiles(e, look.fizzleFlash);
            look.fizzleBurst.Play(fx.Sparks, mid);
            Fx.Spawn("poof", mid, fx.Sparks.Group, look.fizzleBurst.order);
            Sfx.Play(Cue.ReactFizzle);      // same frame as the sheet: the clip's transient sits at the poof's peak
            if (e.Hint != null) Sfx.Play(Cue.ReactHint);
            // a plain fizzle is over quickly; one that taught something lingers and says so
            if (e.Hint != null) StartCoroutine(bench.FloatText(Loc.T("ui.bench.new_hint"), mid + look.hintTextLift, look.hintText, timing.fizzleHintText, true));
            yield return Over(e.Hint != null ? timing.fizzleHintWait : timing.fizzleWait);
        }

        /// <summary>A combo that stood ready and lost a material to a livelier reaction: a dull cough over its tiles.</summary>
        IEnumerator Sputter(ReactionEvent e)
        {
            FlashTiles(e, look.sputterFlash);
            foreach (int t in e.Tiles) look.sputterBurst.Play(fx.Sparks, bench.TileCentre(t) + look.spoilTileLift);
            Sfx.Play(Cue.ReactSputter);
            StartCoroutine(bench.FloatText(Loc.T("ui.bench.spoiled"), bench.TileCentre(e.Hub) + look.spoilTextLift, look.spoiledText, timing.sputterText, true));
            yield return Over(timing.sputterWait);
        }

        /// <summary>A recipe nobody has seen before: a beat of held breath on the bench, then the full cutscene.</summary>
        IEnumerator Discover(ReactionEvent e, float hurry)
        {
            Haptics.Pulse(Haptics.Discovery);
            var mid = Between(e);
            FlashTiles(e, Color.white);
            fx.Screen.Shake(look.discoverShake, timing.discoverShake);
            look.discoverBurst.Play(fx.Sparks, mid);
            yield return Anim.Wait(timing.discoverBeat);
            reaction.Setup(e, db, hurry);
            flow.InCutscene = true;
            yield return reaction.Play();
            flow.InCutscene = false;
        }

        /// <summary>
        /// A reaction on the bench: the neighbours are pulled into the hub while the room dims, everything holds for a moment, then
        /// the new material bursts out (ready for the next link of the chain), its light flies into the potency bar and the number
        /// runs up. A Blast empties the bench instead.
        /// </summary>
        IEnumerator React(ReactionEvent e, int chain)
        {
            var m = db.Material(e.Result);
            var mid = Between(e);
            int size = e.Tiles.Length, tier = TierOf(e, chain, run.Target, beat.hugeShare, look.bigSize, look.bigChain);
            var t = e.Exploded ? beat.blast : beat.tiers[tier - 1];
            var colour = e.Exploded ? beat.ember : GlowOf(m);
            float note = Sfx.ChainPitch(chain);
            var hub = bench.Tile(e.Hub);

            Sfx.Play(Cue.ReactPull, note);
            yield return PullIn(e, mid, colour, t, Mathf.Max(beat.chargeFloor, t.charge - chain * beat.chargeStep), tier);
            var orb = Spawn.Glow(fx.Sparks.Group, mid, 20 + 8 * tier, Color.Lerp(colour, Color.white, 0.6f), beat.orbOrder);
            if (!e.Exploded) { hub.Clear(); hub.Show(m, false); }
            hub.Icon.transform.localScale = new Vector3(1.5f, 0.7f, 1);
            if (t.hold > 0) yield return Over(t.hold);
            StartCoroutine(Fade(orb, 0.25f));

            fx.Screen.Shake(t.shake, t.shake / beat.shakeFade);
            fx.Screen.Flash(t.flash, beat.flashSeconds, e.Exploded ? beat.blastFlash : e.Surge ? beat.gold : colour);
            Flame.Flare(t.heat);
            if (e.Exploded) { yield return Blast(mid, t); yield break; }

            StartCoroutine(Lighten(0.12f));
            StartCoroutine(Settle(hub.Icon.transform));
            Fx.Spawn(e.Surge ? "plasma-explosion" : tier == 3 ? "implosion" : tier == 2 ? "crit-hit" : "collect-burst", mid, fx.Sparks.Group, beat.sparkOrder,
                tier == 3 && !e.Surge ? ImplosionFlash : 0);
            if (tier == 3) Fx.Spawn("crit-hit", mid, fx.Sparks.Group, beat.sparkOrder);
            fx.Sparks.Burst(mid, t.sparks / 3, Color.white.Times(beat.sparkGlow), t.speed, 0.8f, beat.sparkOrder, 60, 0.7f);
            fx.Sparks.Burst(mid, t.sparks - t.sparks / 3, colour.Times(beat.sparkGlow), t.speed, 0.8f, beat.sparkOrder, 60, 0.7f);
            Sfx.Play(Cue.ReactPop, note);      // same frame as the sheet (transient at its flash disc)
            if (size >= 3) Sfx.Play(Cue.ReactCombo, note);
            if (e.Surge) Sfx.Play(Cue.Surge);
            else if (tier > 1) { Sfx.Play(Cue.ReactThump); if (tier == 3) Sfx.Play(Cue.ReactBig); }

            // every event of an Ignite that blew up scores 0: no number and no light for those
            int steps = tier > 1 ? 2 : 1;
            var tile = bench.TileCentre(e.Hub);
            if (e.Potency > 0)
            {
                StartCoroutine(Word("+" + HudView.Number(e.Potency), tile + new Vector3(0, 30, 0), beat.points, steps, beat.wordSeconds));
                fx.Sparks.Stream(mid, bench.Hud.PotencyPosition, t.lights, beat.gold.Times(beat.sparkGlow), 60, 0.7f, beat.lightOrder, 0.12f);
            }
            var above = tile + new Vector3(0, 34 + 14 * steps, 0);
            if (e.Surge) StartCoroutine(Word(Loc.T("ui.bench.surge", ("n", db.Rules.risk.surgeMult)), above, beat.surge, 3, beat.bigWordSeconds));
            else if (chain > 0) StartCoroutine(Word(Loc.T("ui.bench.chain", ("n", chain + 1)), above, beat.chain[Mathf.Min(chain, beat.chain.Length - 1)], chain > 1 ? 2 : 1, beat.wordSeconds));
            else if (size > 2) StartCoroutine(Word(Loc.T("ui.bench.combo", ("n", size)), above, beat.combo, 2, beat.wordSeconds));

            yield return Over(beat.scoreWait);
            if (e.Potency > 0)
            {
                long before = shownPotency;
                shownPotency += e.Potency;
                bench.Hud.SetPotency(shownPotency);
                bench.Hud.Bump();
                look.pointsLand.Play(fx.Sparks, bench.Hud.PotencyPosition);
                StartCoroutine(Ticks());
                if (!exploded && CrossedTarget(before, shownPotency, run.Target, run.Depth >= db.FinalDepth)) yield return TargetMet();
            }
            yield return Over(Mathf.Max(beat.waitFloor, beat.linkWait - chain * beat.waitStep));
        }

        /// <summary>The frame of the implosion sheet where its flash goes off: the bench uses the burst after it.</summary>
        const int ImplosionFlash = 30;

        /// <summary>The breath in: the neighbours' pictures slide into the hub and shrink, the hub's is squeezed, the room goes dim.</summary>
        IEnumerator PullIn(ReactionEvent e, Vector3 mid, Color colour, Tier t, float seconds, int tier)
        {
            var pulled = new List<SpriteRenderer>();
            var from = new List<Vector3>();
            var hub = bench.Tile(e.Hub);
            foreach (int i in e.Tiles)
            {
                var tile = bench.Tile(i);
                if (i == e.Hub || tile.Material == null) continue;
                from.Add(tile.centre + look.drawLift);
                pulled.Add(Spawn.Sprite(fx.Sparks.Group, tile.Material, tile.centre + look.drawLift, beat.orbOrder));
                tile.Clear();
            }
            yield return Over(seconds, s =>
            {
                float near = s * s * s;
                FlashTiles(e, colour.Times(s));
                Dim(s * t.dim);
                hub.Icon.transform.localScale = new Vector3(1 + 0.15f * near, 1 - 0.35f * near, 1);
                for (int k = 0; k < pulled.Count; k++)
                {
                    pulled[k].transform.position = Px.Snap(Vector3.Lerp(from[k], mid, near) + new Vector3(0, Mathf.Sin(s * 3) * 6, 0));
                    pulled[k].transform.localScale = new Vector3(1 - 0.3f * s, 1 - 0.3f * s, 1);
                }
                if (tier > 1 && s < 0.8f)
                    for (int k = Sparks.TrailCount(Time.deltaTime, Random.value) * (tier - 1); k > 0; k--)
                        fx.Sparks.Stream((Vector2)mid + new Vector2(Random.Range(-40f, 40f), Random.Range(-20f, 30f)), mid, 1, colour.Times(beat.sparkGlow), 10, 0.3f, beat.sparkOrder);
            });
            foreach (var p in pulled) Destroy(p.gameObject);
        }

        /// <summary>The Ignite is lost: everything on the bench flies apart in smoke and embers, and the light comes back slowly.</summary>
        IEnumerator Blast(Vector3 mid, Tier t)
        {
            for (int i = 0; i < Gameplay.Bench.TileCount; i++)
            {
                var tile = bench.Tile(i);
                tile.Icon.transform.localScale = Vector3.one;
                if (tile.Material == null) continue;
                fx.Sparks.Burst(tile.centre + look.drawLift, t.sparks / 2, beat.ember.Times(beat.sparkGlow), t.speed, 1, beat.sparkOrder, 120);
                fx.Sparks.Burst(tile.centre + look.drawLift, t.sparks / 2, beat.gold, t.speed, 1, beat.sparkOrder, 120);
                tile.Clear();
            }
            var smoke = Fx.Spawn("small-explosion", mid + new Vector3(0, -22, 0), fx.Sparks.Group, beat.orbOrder, solid: true);
            if (smoke != null) StartCoroutine(Fade(smoke.GetComponent<SpriteRenderer>(), 0.4f, 0.6f));
            Sfx.Play(Cue.Blast);
            StartCoroutine(Word(Loc.T("ui.bench.blast"), mid + new Vector3(0, 40, 0), beat.blastWord, 3, beat.bigWordSeconds));
            StartCoroutine(Lighten(beat.blastWait));
            yield return Over(beat.blastWait);
        }

        /// <summary>The depth's target is met: the bar, the candles and the window all answer.</summary>
        IEnumerator TargetMet()
        {
            yield return Over(beat.metBefore);
            fx.Screen.Shake(beat.metShake, beat.metShake / beat.shakeFade);
            fx.Screen.Flash(beat.metFlash, beat.flashSeconds, beat.gold);
            Flame.Flare(beat.metHeat);
            Sfx.Play(Cue.TargetMet);
            var bar = bench.Hud.PotencyPosition;
            foreach (var c in new[] { Color.white, beat.gold, beat.ember }) fx.Sparks.Burst(bar, 20, c.Times(beat.sparkGlow), 150, 1.1f, beat.lightOrder, 110);
            foreach (var at in beat.candles)
                foreach (var c in new[] { beat.gold, beat.ember }) fx.Sparks.Burst(Px.At(at.x, at.y), 7, c.Times(beat.sparkGlow), 70, 0.9f, beat.sparkOrder, -30);
            StartCoroutine(Word(Loc.T("ui.bench.target"), Px.At(beat.metWord.x, beat.metWord.y), beat.gold, 2, 1.8f, 8));
            window.PlayEvent();
            yield return Over(beat.metWait);
        }

        /// <summary>The rising ticks while the number runs up.</summary>
        IEnumerator Ticks()
        {
            for (int n = 0; n < 5; n++) { Sfx.Play(Cue.ScoreTick, Sfx.ChainPitch(n)); yield return Over(beat.tick); }
        }

        /// <summary>The made material springs back from its squeeze.</summary>
        static IEnumerator Settle(Transform icon) => Motion.Custom(icon, 0, 1, 0.35f, (i, p) =>
        {
            float o = 1 - Mathf.Pow(1 - p, 3) * Mathf.Cos(p * 9), z = 0.7f + 0.3f * o + (1 - p) * 0.5f;
            if (i != null) i.localScale = new Vector3(z, z * (0.7f + 0.3f * o), 1);
        }).ToYieldInstruction();

        /// <summary>A word that pops in white, rises and goes. steps: 1 to 3 times the font's size; bottom: where its foot starts.</summary>
        IEnumerator Word(string text, Vector3 bottom, Color colour, int steps, float seconds, float rise = 14)
        {
            var label = Spawn.Text(fx.Sparks.Group, text, 0, 0, FontKind.Title, 16 * steps, Color.white, beat.wordOrder, Align.Centre, beat.shadow);
            label.name = "Word " + text;
            float half = label.Width / 2, x = Mathf.Clamp(bottom.x + Px.W / 2f, beat.wordSpan.x + half, Mathf.Max(beat.wordSpan.x + half, beat.wordSpan.y - half)) - Px.W / 2f;
            var top = new Vector3(Mathf.Round(x), bottom.y + 12 * steps, 0);
            yield return Motion.Seq()
                .Group(Motion.Move(label.transform, top, top + new Vector3(0, rise, 0), seconds / 3, Ease.OutCubic))
                .Group(Motion.Scale(label.transform, 1 + 0.5f / steps, 1, 0.12f))
                .Insert(0.07f, Motion.Custom(label, 0, 1, 0.05f, (l, k) => { if (l != null) l.Color = Color.Lerp(Color.white, colour, k); }))
                .Insert(0.8f * seconds, Motion.Fade(label, 1, 0, 0.2f * seconds))
                .ToYieldInstruction();
            Destroy(label.gameObject);
        }

        /// <summary>Fades a spawned sprite out after a wait, and removes it.</summary>
        static IEnumerator Fade(SpriteRenderer r, float seconds, float after = 0)
        {
            yield return Motion.Seq().Insert(after, Motion.Fade(r, r.color.a, 0, seconds)).ToYieldInstruction();
            if (r != null) Destroy(r.gameObject);
        }

        /// <summary>The dark over the room and under the HUD, 0..1.</summary>
        void Dim(float alpha)
        {
            if (dim == null) { dim = Spawn.Rect(fx.Sparks.Group, 0, 0, Px.W, Px.H, Color.clear, beat.dimOrder); dim.name = "Room Dim"; }
            dim.color = new Color(0.02f, 0.01f, 0.03f, alpha);
        }

        IEnumerator Lighten(float seconds) => Motion.Custom(this, dim.color.a, 0, seconds, (s, a) => s.Dim(a)).ToYieldInstruction();

        /// <summary>The new material pops out between the two tiles, then arcs down into its well on the rack.</summary>
        IEnumerator ToRack(MaterialData m, Color colour, Vector3 from, int slot, float pace)
        {
            var halo = Spawn.Glow(bench.FlyIns, from, look.haloSize, colour.Alpha(look.haloAlpha), look.haloOrder);
            var icon = Spawn.Sprite(bench.FlyIns, m.id, from, look.iconOrder);
            float pop = timing.rackPop * pace, fly = timing.rackFly * pace;
            var up = from + look.rackUp;
            yield return Motion.Seq()
                .Group(Motion.Scale(icon.transform, 0, look.popScale, pop, Ease.OutBack))
                .Group(Motion.Move(icon.transform, from, up, pop))
                .Group(Motion.Move(halo.transform, from, up, pop))
                .ToYieldInstruction();
            yield return Anim.Wait(timing.rackHold * pace);
            Vector3 start = icon.transform.position, to = bench.RackSlot(slot);
            var flight = Motion.Seq()
                .Group(Motion.Arc(icon.transform, start, to, look.arcHeight, fly, Ease.InOutSine))
                .Group(Motion.Arc(halo.transform, start, to, look.arcHeight, fly, Ease.InOutSine))
                .Group(Motion.Scale(icon.transform, look.popScale, 1, fly, Ease.InOutSine))
                .Group(Motion.Fade(halo, look.haloAlpha, 0, fly));
            while (flight.IsActive())
            {
                if (Random.value < timing.rackTrailChance) fx.Sparks.Trail(icon.transform.position, Random.insideUnitCircle * look.rackJitter, Mul(colour, look.rackTrailTint), look.rackLife, look.rackTrailOrder);
                yield return null;
            }
            Destroy(icon.gameObject); Destroy(halo.gameObject);
            Sfx.Play(Cue.RackCollect);
            bench.PreviewOnRack(slot, m.id);
            var land = look.rackLand;
            land.color = Mul(colour, land.color);
            land.Play(fx.Sparks, to);
        }
    }
}
