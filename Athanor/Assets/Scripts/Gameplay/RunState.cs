using System;
using System.Collections.Generic;
using System.Linq;

namespace Athanor.Gameplay
{
    public enum RunPhase { Playing, DepthCleared, Lost, Won, AspectOffer, EventOffer, GiftOffer, SeedChoice }

    /// <summary>What the dev-mode cheat menu can do to a run.</summary>
    public enum DevCheat { ClearDepth, AddTrials, AddRedraws }

    public sealed class IgniteOutcome
    {
        public List<ReactionEvent> Events;
        public long Gained;
        public List<string> Dropped = new List<string>();   // discoveries pushed off a full rack
        public string[] Final;                              // the bench as the chain left it
        public bool[] Made;                                 // true where a material made this Ignite stood at the end
        public bool Exploded;                               // an overheated reaction blew up: 0 potency, every discovery on the bench lost
        public string SeedMade;                             // the WorldSeed that went into the seed slot, or null
        public RunPhase PhaseAfter;
    }

    /// <summary>One run: descending through depths, spending trials, collecting catalysts.</summary>
    public sealed partial class RunState
    {
        readonly ContentDb db;
        /// <summary>The content this run plays on.</summary>
        public ContentDb Db => db;
        readonly Unlocks unlocks;
        Journal journal;
        readonly List<RunAction> log = new List<RunAction>();
        readonly Satchel satchel, pouch;
        readonly Rng rng;
        readonly List<string> hand = new List<string>();
        readonly List<CatalystData> catalysts = new List<CatalystData>();
        readonly Dictionary<string, int> catalystUntil = new Dictionary<string, int>();   // a timed catalyst held: the last depth it acts in
        readonly HashSet<string> fired = new HashSet<string>();
        List<CatalystData> offer = new List<CatalystData>();
        bool firstOfferMade;
        int carried;   // trials left unspent at the last depth; they are added to the next

        public RunState(ContentDb db, Journal journal, int seed, int startDepth = 1, RunOptions options = null)
        {
            this.db = db; this.journal = journal;
            Seed = seed;
            StartJournal = journal.ToData();
            this.options = options ?? RunOptions.Legacy;
            unlocks = this.options.Unlocks ?? Unlocks.Fresh(db);   // no profile: what the content leaves open
            rng = new Rng(seed ^ 0x5bd1e995);
            aspectRng = new Rng(seed ^ 0x2545F491);
            eventRng = new Rng(seed ^ 0x7F4A7C15);
            risk = this.options.OldRules ? null : db.Rules.risk;
            Overheat = this.options.Overheat;
            heatRng = new Rng(seed ^ 0x1B873593); crackRng = new Rng(seed ^ 0x38495AB5); sealRng = new Rng(seed ^ 0x52DCE729);
            // Starters won from goals do not thin the satchel: they wait in a pouch of their own, and each hand
            // takes rules.pouchCards of them on top of the usual draw. (Mode 0 and 1 put them in the satchel; kept for the balance report.)
            var own = db.Starters.Where(m => IsOpen(m.id) && (this.options.PouchMode < 2 || !m.locked));
            satchel = new Satchel(own.SelectMany(m => Enumerable.Repeat(m.id, m.locked && this.options.PouchMode == 1 ? 1 : db.Rules.starterCopies)), seed);
            pouch = new Satchel(db.Starters.Where(m => IsOpen(m.id) && m.locked && this.options.PouchMode == 2).SelectMany(m => Enumerable.Repeat(m.id, db.Rules.starterCopies)), seed ^ 0x3C6EF372);
            Depth = Math.Max(1, Math.Min(db.FinalDepth, startDepth));
            BeginDepth();
        }

        /// <summary>The seed the run started from.</summary>
        public int Seed { get; }
        /// <summary>The journal as the run found it (a save replays the moves on it, so each discovery is a discovery again).</summary>
        public JournalData StartJournal { get; }
        /// <summary>Every move made so far, in order (RunSave stores them).</summary>
        public IReadOnlyList<RunAction> Log => log;
        /// <summary>The ids this run may use (its unlocks), for a save.</summary>
        public IEnumerable<string> OpenIds => unlocks.Ids;

        /// <summary>From now on discoveries go into this journal (RunSave.Restore hands over the player's own after the replay).</summary>
        public void UseJournal(Journal live) { if (live != null) journal = live; }

        void Record(RunActionKind kind, int a = 0, int b = 0, string id = null, string drop = null) => log.Add(new RunAction { kind = kind, a = a, b = b, id = id, drop = drop });

        public int Depth { get; private set; }
        public long Potency { get; private set; }
        public long Target => db.TargetFor(Depth);
        public int TrialsLeft { get; private set; }
        public int RedrawsLeft { get; private set; }
        public int DiscoveriesThisRun { get; private set; }
        public RunPhase Phase { get; private set; }
        /// <summary>The id of the first WorldSeed made this run, or null (none, or a named low-tier ultimate). Callers fall back to ContentDb.Ultimate.</summary>
        public string MadeSeed { get; private set; }
        public Bench Bench { get; } = new Bench();
        public IReadOnlyList<string> Hand => hand;
        public IReadOnlyList<CatalystData> Catalysts => catalysts;
        public IReadOnlyList<CatalystData> CatalystOffer => offer;
        /// <summary>Every catalyst slot is held (hard rule H9): taking an offered catalyst then needs one held named to drop.</summary>
        /// <summary>Depths a timed catalyst held still acts in, this one included (for the HUD); 0 for a whole-run one or one not held.</summary>
        public int CatalystDepthsLeft(CatalystData c) =>
            c != null && catalystUntil.TryGetValue(c.id, out int last) && catalysts.Any(h => h.id == c.id) ? last - Depth + 1 : 0;
        public bool CatalystSlotsFull => catalysts.Count >= db.Rules.catalystSlots;
        public int HandSize => Math.Max(db.Rules.handMin, db.Rules.handBase + Sum(Effects.ExtraHand) + (HasAspect(AspectEffects.Greedy) ? 1 : 0) + handDelta);
        public bool Diagonals => Has(Effects.Diagonals);
        public bool CanIgnite => Phase == RunPhase.Playing && IgniteResolver.HasAnyPair(Bench, Rules);
        /// <summary>How many times the hand was redrawn this run.</summary>
        public int RedrawsUsed { get; private set; }
        public RunOptions Options => options;
        public bool IsOpen(string id) => unlocks.IsOpen(id);
        /// <summary>Nothing (a volatile tile, an event) takes the satchel below this many cards.</summary>
        int MinSatchel => HandSize + 2;
        /// <summary>Copies of a material in the hand or on the bench.</summary>
        public int Owned(string id) => hand.Count(h => h == id) + Bench.Tiles.Count(t => t == id);
        bool IsStarter(string id) => db.Material(id).tier == 0;
        /// <summary>A starting material that was won from a goal: it is drawn from the pouch, not the satchel.</summary>
        bool IsPouch(string id) => options.PouchMode == 2 && db.Material(id).tier == 0 && db.Material(id).locked;
        bool IsMain(string id) => IsStarter(id) && !IsPouch(id);
        Satchel DeckOf(string id) => IsPouch(id) ? pouch : satchel;
        public bool HasFired(string a, string b) => fired.Contains(ContentDb.PairKey(a, b));
        public bool HasFired(RecipeData recipe) => fired.Contains(db.KeyOf(recipe));
        public int SatchelSize => satchel.Total + pouch.Total;

        bool Has(string effect) => IgniteResolver.Has(catalysts, effect);

        /// <summary>The amounts of every held catalyst with this effect, added up; one that names no amount counts 1.</summary>
        int Sum(string effect)
        {
            float sum = 0;
            foreach (var c in catalysts) if (c.effect == effect) sum += c.amount > 0 ? c.amount : 1;
            return (int)sum;
        }

        /// <summary>
        /// Holds a catalyst from depth <paramref name="from"/> on, in a new slot or (slot) in place of the one there. A timed one
        /// (depths above 0) acts until from + depths - 1 and is removed at the start of the depth after (Expire).
        /// </summary>
        void Hold(CatalystData c, int from, int slot = -1)
        {
            if (slot >= 0) { catalystUntil.Remove(catalysts[slot].id); catalysts[slot] = c; }
            else catalysts.Add(c);
            if (c.depths > 0) catalystUntil[c.id] = from + c.depths - 1;
        }

        /// <summary>The start of a depth: timed catalysts and timed aspects past their last depth go, and their slots and tiles free.</summary>
        void Expire()
        {
            catalysts.RemoveAll(c => catalystUntil.TryGetValue(c.id, out int last) && Depth > last);
            foreach (var id in catalystUntil.Where(kv => Depth > kv.Value).Select(kv => kv.Key).ToList()) catalystUntil.Remove(id);
            aspects.RemoveAll(a => a.LastDepth > 0 && Depth > a.LastDepth);
        }

        void BeginDepth()
        {
            Expire();
            Potency = 0;
            handDelta = 0; riShift = 0; tripleFirst = false; freeDiscoveryUsed = false;
            depthBlocked.Clear(); depthHeated.Clear();
            TrialsLeft = (Depth == db.FinalDepth ? db.Rules.trialsFinalDepth : db.Rules.trials) + Sum(Effects.ExtraTrial) + carried + aspects.Count(a => a.Data.effect == AspectEffects.Cold);
            carried = 0;
            RedrawsLeft = Math.Max(0, db.Rules.redraws + Sum(Effects.ExtraRedraw) - (HasAspect(AspectEffects.Greedy) ? 1 : 0));
            RebuildRules();
            bool quiet = Depth < options.QuietBefore;
            aspectPending = options.Aspects && !quiet && Array.IndexOf(db.Rules.aspectDepths, Depth) >= 0;
            eventPending = options.Events && !quiet && (options.ForceEvent != null || EventDue(Depth));
            Advance();
        }

        /// <summary>The start of a depth: the aspect offer where there is one, then the event, then the bench.</summary>
        void Advance()
        {
            if (aspectPending)
            {
                aspectPending = false;
                BuildAspectOffer();
                if (aspectOffer.Count > 0) { Phase = RunPhase.AspectOffer; return; }
            }
            if (eventPending)
            {
                eventPending = false;
                FillHand();
                DrawEvent();
                if (CurrentEvent != null) { Phase = RunPhase.EventOffer; return; }
            }
            Phase = RunPhase.Playing;
            FillHand();
        }

        /// <summary>Draws starting materials until the hand holds its full count of them. Discoveries do not count.</summary>
        void FillHand()
        {
            int want = HandSize + fallowPending - hand.Count(IsMain) - Bench.Tiles.Count(t => t != null && IsMain(t));
            fallowPending = 0;
            if (want > 0) hand.AddRange(satchel.Draw(want));
            int more = (pouch.Total > 0 ? db.Rules.pouchCards : 0) - hand.Count(IsPouch) - Bench.Tiles.Count(t => t != null && IsPouch(t));
            if (more > 0) hand.AddRange(pouch.Draw(more));
        }

        /// <summary>Dev cheats (Settings > Dev mode, F11). Only while the bench is being played; false when refused. They go through
        /// the run's own fields, so a cleared depth, a lost run and the offers still follow the normal path.</summary>
        public bool Cheat(DevCheat cheat)
        {
            if (Phase != RunPhase.Playing) return false;
            switch (cheat)
            {
                case DevCheat.ClearDepth: Potency = Math.Max(Potency, Target); break;      // the next Ignite clears the depth
                case DevCheat.AddTrials: TrialsLeft += DevCheatAmount; break;
                case DevCheat.AddRedraws: RedrawsLeft += DevCheatAmount; break;
            }
            Record(RunActionKind.Cheat, (int)cheat);
            return true;
        }
        /// <summary>How many trials or redraws a cheat adds.</summary>
        public const int DevCheatAmount = 3;

        public bool Place(int handIndex, int tile)
        {
            if (Phase != RunPhase.Playing || handIndex < 0 || handIndex >= hand.Count) return false;
            if (tile < 0 || tile >= Bench.TileCount || Bench.Tiles[tile] != null || Rules.Blocked[tile]) return false;
            Bench.Tiles[tile] = hand[handIndex];
            hand.RemoveAt(handIndex);
            Record(RunActionKind.Place, handIndex, tile);
            return true;
        }

        public bool Unplace(int tile)
        {
            if (Phase != RunPhase.Playing || tile < 0 || tile >= Bench.TileCount || Bench.Tiles[tile] == null) return false;
            hand.Add(Bench.Tiles[tile]);
            Bench.Tiles[tile] = null;
            Record(RunActionKind.Unplace, tile);
            return true;
        }

        /// <summary>Throws away the starting materials in hand (not the bench, not discoveries) and draws again.</summary>
        public bool Redraw()
        {
            if (Phase != RunPhase.Playing || RedrawsLeft <= 0) return false;
            RedrawsLeft--; RedrawsUsed++;
            satchel.Discard(hand.Where(IsMain));
            pouch.Discard(hand.Where(IsPouch));
            hand.RemoveAll(IsStarter);
            FillHand();
            Record(RunActionKind.Redraw);
            return true;
        }

        /// <summary>
        /// The tutorial: puts the starting materials in hand back and deals exactly these instead. Discoveries on the
        /// rack stay. Only while playing, on an empty bench. False, and nothing changed, when an id is not an open
        /// starting material or the satchel has too few copies of it.
        /// </summary>
        public bool Deal(IReadOnlyList<string> ids)
        {
            if (Phase != RunPhase.Playing || Bench.Count > 0 || ids == null) return false;
            foreach (var g in ids.GroupBy(i => i))
                if (!db.Has(g.Key) || !IsMain(g.Key) || satchel.Available(g.Key) + hand.Count(h => h == g.Key) < g.Count()) return false;
            satchel.Discard(hand.Where(IsMain));
            hand.RemoveAll(IsMain);
            foreach (var id in ids) satchel.Take(id);
            hand.AddRange(ids);
            Record(RunActionKind.Deal, id: string.Join(",", ids));
            return true;
        }

        /// <summary>What a reaction's score depends on here and now (also used by the scripted player to plan).</summary>
        public ScoreContext NewContext() => new ScoreContext { Depth = Depth, Rules = Rules, TripleFirst = tripleFirst,
            Overheat = Overheat == OverheatMode.Off ? null : risk, NoBlast = Overheat == OverheatMode.NoBlast, Carry = CarryMult };

        /// <summary>
        /// What this layout (9 tiles, null where empty) would do if ignited now. Nothing changes: the journal and the
        /// recipes fired this run are copied. The tutorial uses it to show a broken chain beside the real one.
        /// </summary>
        public List<ReactionEvent> Preview(string[] tiles)
        {
            var bench = new Bench();
            for (int t = 0; t < Bench.TileCount && t < tiles.Length; t++) bench.Tiles[t] = tiles[t];
            var copy = Journal.FromData(journal.ToData());
            return IgniteResolver.Resolve(bench, db, copy, new HashSet<string>(fired), catalysts, NewContext()).Events;
        }

        public IgniteOutcome Ignite()
        {
            if (!CanIgnite) throw new InvalidOperationException("nothing on the bench can react");
            Record(RunActionKind.Ignite);
            var placed = (string[])Bench.Tiles.Clone();
            var context = NewContext();
            context.Dice = heatRng;
            var resolved = IgniteResolver.Resolve(Bench, db, journal, fired, catalysts, context);
            var events = resolved.Events;
            long gained = 0; bool madeUltimate = false, discovered = false, reacted = false;
            string seedMade = null;
            var made = new List<string>();
            foreach (var e in events)
            {
                gained += e.Potency;
                if (e.Discovery) { DiscoveriesThisRun++; discovered = true; }
                if (e.Result == null) continue;
                reacted = true;
                if (e.Exploded) continue;                                                // it made nothing
                if (db.IsUltimate(e.Result))
                {
                    madeUltimate = true;
                    if (MadeSeed == null && Rarities.RarityOf(db.Material(e.Result)) == Rarities.WorldSeed) MadeSeed = e.Result;
                    // into its slot as it is made: an explosion later in the chain does not take it
                    if (risk != null && SeedHeld == null) { SeedHeld = seedMade = e.Result; SeedDepth = Depth; }
                }
                else if (HasAspectOn(AspectEffects.Echo, e.Hub)) made.Add(e.Result);      // an echo keeps a copy
            }
            if (reacted) tripleFirst = false;
            // everything placed is spent: starting materials go back to the satchel, discoveries are used up.
            // Only what the chain made, and left standing, is kept.
            for (int t = 0; t < Bench.TileCount; t++)
            {
                string id = placed[t];
                if (id == null) continue;
                if (IsStarter(id))
                {
                    // burnt up for the rest of the run; but the satchel is never thinned below a hand, or the run could not go on
                    if (!resolved.Exploded && HasAspectOn(AspectEffects.Volatile, t) && DeckOf(id).Total > MinSatchel) DeckOf(id).Lose(id);
                    else DeckOf(id).Discard(new[] { id });
                }
                else if (HasAspectOn(AspectEffects.Anchor, t)) made.Add(id);          // an anchored discovery comes back
                else if (Has(Effects.Salvage) && !resolved.Made[t] && resolved.Final[t] == id) made.Add(id);   // left standing, untouched
            }
            for (int t = 0; t < Bench.TileCount; t++)
                if (resolved.Made[t] && resolved.Final[t] != null) made.Add(resolved.Final[t]);
            if (resolved.Exploded) made.Clear();                                         // no Echo, Anchor or Salvage saves anything
            if (risk != null) made.RemoveAll(db.IsUltimate);                             // a seed has its own slot
            foreach (var a in aspects)
                if (a.Data.effect == AspectEffects.Fallow && placed[a.Tiles[0]] == null) fallowPending++;
            var dropped = new List<string>();
            foreach (var id in made) AddToRack(id, dropped);
            Bench.Clear();
            Potency = gained >= long.MaxValue - Potency ? long.MaxValue : Potency + gained;   // hard rule H1: never wraps round
            if (!resolved.Exploded && discovered && Has(Effects.FreeDiscovery) && !freeDiscoveryUsed) freeDiscoveryUsed = true;   // this one costs no trial
            else TrialsLeft--;

            bool cleared = Depth < db.FinalDepth && Potency >= Target;
            if (risk == null ? madeUltimate : SeedHeld != null && Depth >= db.FinalDepth) Plant();   // at the last depth there is nowhere left to carry it
            else if (seedMade != null || SeedHeld != null && cleared) { clearedWithSeed = cleared; Phase = RunPhase.SeedChoice; }
            else GoOn(cleared);
            return new IgniteOutcome { Events = events, Gained = gained, PhaseAfter = Phase, Dropped = dropped, Final = resolved.Final, Made = resolved.Made,
                Exploded = resolved.Exploded, SeedMade = seedMade };
        }

        bool HasSecondChance => Has(Effects.SecondChance) && !secondChanceUsed;

        /// <summary>After an Ignite (and the seed choice, when it opened one): the offer of a cleared depth, the next trial, or the end.</summary>
        void GoOn(bool cleared)
        {
            if (cleared) { Phase = RunPhase.DepthCleared; BuildOffer(); return; }
            if (TrialsLeft <= 0)
            {
                if (!HasSecondChance) { Phase = RunPhase.Lost; return; }
                secondChanceUsed = true; TrialsLeft = Sum(Effects.SecondChance);
            }
            Phase = RunPhase.Playing;
            FillHand();
        }

        /// <summary>Puts a discovery on the rack; when the rack is full the weakest one already there makes room.</summary>
        void AddToRack(string id, List<string> dropped)
        {
            if (hand.Count(h => !IsStarter(h)) >= db.Rules.rackSize && !db.IsUltimate(id))
            {
                // the weakest discovery already held makes room (oldest first among equals)
                var weakest = hand.Where(h => !IsStarter(h)).OrderBy(h => db.Material(h).tier).First();
                hand.Remove(weakest); dropped?.Add(weakest);
            }
            hand.Add(id);
        }

        void BuildOffer()
        {
            if (options.FirstOffer != null && !firstOfferMade)
            {
                firstOfferMade = true;
                offer = options.FirstOffer.Select(id => db.Catalysts.FirstOrDefault(c => c.id == id))
                    .Where(c => c != null && IsOpen(c.id) && catalysts.All(o => o.id != c.id)).ToList();
                if (offer.Count > 0) return;
            }
            var pool = db.Catalysts.Where(c => IsOpen(c.id) && catalysts.All(o => o.id != c.id)).ToList();
            offer = db.DrawCatalysts(pool, db.Rules.offerSize, rng);
            Seal();
        }

        /// <summary>
        /// Takes one of the offered catalysts and descends (DepthCleared), or settles an event's gift and opens the bench (GiftOffer).
        /// With every slot held (hard rule H9) the one taken needs <paramref name="drop"/>, a held catalyst whose slot it takes, and
        /// null skips (owner 2026-12-04, the swap). With a slot free, one must be taken (null only when nothing was left to offer)
        /// and nothing is dropped.
        /// </summary>
        public void ChooseCatalyst(string id, string drop = null)
        {
            if (Phase != RunPhase.DepthCleared && Phase != RunPhase.GiftOffer) throw new InvalidOperationException("no catalyst choice is open");
            var pick = offer.FirstOrDefault(c => c.id == id);
            bool full = CatalystSlotsFull;
            if (id != null && pick == null || pick == null && offer.Count > 0 && !full) throw new ArgumentException("not on offer: " + id);
            int slot = -1;
            if (drop != null)
            {
                if (pick == null || !full) throw new ArgumentException("a catalyst is dropped only to make room, with every slot held: " + drop);
                slot = catalysts.FindIndex(c => c.id == drop);
                if (slot < 0) throw new ArgumentException("not held: " + drop);
            }
            else if (pick != null && full) throw new ArgumentException("every slot is held: name the catalyst " + id + " replaces");
            // taken after a cleared depth it first acts in the next one; an event's gift acts in this one
            int handWas = HandSize;
            if (pick != null) Hold(pick, Phase == RunPhase.GiftOffer ? Depth : Depth + 1, slot);
            Record(RunActionKind.ChooseCatalyst, id: id, drop: drop);
            offer = new List<CatalystData>(); sealedPool = null;
            if (Phase == RunPhase.GiftOffer)
            {
                // the event's gift: the same depth goes on
                TrimHand(handWas);
                RebuildRules();
                Advance();
                return;
            }
            carried = TrialsLeft;
            Depth++;
            BeginDepth();
        }
    }
}
