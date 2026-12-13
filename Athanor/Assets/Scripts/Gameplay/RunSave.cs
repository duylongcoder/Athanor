using System;
using System.Collections.Generic;
using System.Linq;

namespace Athanor.Gameplay
{
    /// <summary>The moves a player can make in a run; each one RunState records when it succeeds.</summary>
    public enum RunActionKind { Place, Unplace, Redraw, Deal, Ignite, ChooseCatalyst, ChooseAspect, ChooseEvent, Cheat, PlantSeed, CarrySeed, FlipSealed, SetOverheat }

    /// <summary>One recorded move. a and b are its numbers (hand index and tile, option index, cheat, overheat mode), id its content id or the dealt ids,
    /// drop the held catalyst a swap gave up (null: none).</summary>
    [Serializable]
    public struct RunAction
    {
        public RunActionKind kind;
        public int a, b;
        public string id;
        public string drop;
    }

    /// <summary>
    /// A run put down to be picked up later: its seed, its options, the journal as the run found it, and every move made.
    /// Plain fields only, so the Game layer can store it as JSON.
    /// </summary>
    [Serializable]
    public class RunSaveData
    {
        public int version = RunSave.Version;
        public int seed;
        public bool aspects, events;
        public int quietBefore, pouchMode, overheat;
        public string lastLore;
        public string[] firstOffer = new string[0];
        public string[] unlocks = new string[0];
        public JournalData journal;
        public RunAction[] actions = new RunAction[0];
    }

    /// <summary>
    /// Puts a run down and picks it up again by replaying its moves on the same seed (hard rule H7: the same seed and the same moves
    /// make the same run). Nothing of the run's inner state is stored, so a save stays small and cannot hold an impossible state.
    /// </summary>
    public static class RunSave
    {
        /// <summary>Shape: bump when RunSaveData or the meaning of a move changes; a save older than BeforeRisk is not restored.</summary>
        public const int Version = 3;   // 2: catalyst swaps (RunAction.drop), event cadence (release 0.7.0); 3: the risk rules
        /// <summary>A save from before the risk rules: its moves only fit the old rules, so the run is restored, and ends, under them.</summary>
        const int BeforeRisk = 2;

        public static RunSaveData Capture(RunState run) => new RunSaveData
        {
            version = run.Options.OldRules ? BeforeRisk : Version,
            seed = run.Seed,
            aspects = run.Options.Aspects, events = run.Options.Events,
            quietBefore = run.Options.QuietBefore, pouchMode = run.Options.PouchMode, overheat = (int)run.Options.Overheat,
            lastLore = run.Options.LastLore,
            firstOffer = run.Options.FirstOffer ?? new string[0],
            unlocks = run.OpenIds.ToArray(),
            journal = run.StartJournal,
            actions = run.Log.ToArray(),
        };

        /// <summary>
        /// The run of a save, replayed move by move. Discoveries made from here on go into <paramref name="live"/> (the player's
        /// journal). Null, with the reason, when the save is of another version or a move no longer fits (the content changed).
        /// </summary>
        public static RunState Restore(ContentDb db, RunSaveData save, Journal live, out string why)
        {
            why = null;
            if (save == null) { why = "no save"; return null; }
            if (save.version != Version && save.version != BeforeRisk) { why = "save version " + save.version + ", expected " + Version; return null; }
            var options = new RunOptions
            {
                Unlocks = Unlocks.Of(save.unlocks ?? new string[0]),
                Aspects = save.aspects, Events = save.events, QuietBefore = save.quietBefore, PouchMode = save.pouchMode,
                OldRules = save.version == BeforeRisk, Overheat = (OverheatMode)save.overheat,
                LastLore = string.IsNullOrEmpty(save.lastLore) ? null : save.lastLore,
                FirstOffer = save.firstOffer != null && save.firstOffer.Length > 0 ? save.firstOffer : null,
            };
            var start = save.journal == null ? new Journal() : Journal.FromData(save.journal);
            var run = new RunState(db, start, save.seed, 1, options);
            var actions = save.actions ?? new RunAction[0];
            for (int i = 0; i < actions.Length; i++)
            {
                why = Apply(run, actions[i]);
                if (why != null) { why = "move " + i + " (" + actions[i].kind + "): " + why; return null; }
            }
            run.UseJournal(live);
            return run;
        }

        /// <summary>Plays one recorded move; null when it went through, else why it could not.</summary>
        static string Apply(RunState run, RunAction x)
        {
            switch (x.kind)
            {
                case RunActionKind.Place: return run.Place(x.a, x.b) ? null : "refused";
                case RunActionKind.Unplace: return run.Unplace(x.a) ? null : "refused";
                case RunActionKind.Redraw: return run.Redraw() ? null : "refused";
                case RunActionKind.Deal: return run.Deal((x.id ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)) ? null : "refused";
                case RunActionKind.Cheat: return run.Cheat((DevCheat)x.a) ? null : "refused";
                case RunActionKind.SetOverheat: run.SetOverheat((OverheatMode)x.a); return null;
                case RunActionKind.PlantSeed:
                    if (run.Phase != RunPhase.SeedChoice) return "no seed choice open";
                    run.PlantSeed();
                    return null;
                case RunActionKind.CarrySeed:
                    if (!run.CanCarry) return "the seed cannot be carried";
                    run.CarrySeed();
                    return null;
                case RunActionKind.FlipSealed:
                    if (!run.HasSealed) return "no sealed card";
                    run.FlipSealed();
                    return null;
                case RunActionKind.Ignite:
                    if (!run.CanIgnite) return "nothing can react";
                    run.Ignite();
                    return null;
                case RunActionKind.ChooseCatalyst:
                    if (run.Phase != RunPhase.DepthCleared && run.Phase != RunPhase.GiftOffer) return "no catalyst choice open";
                    string id = string.IsNullOrEmpty(x.id) ? null : x.id, drop = string.IsNullOrEmpty(x.drop) ? null : x.drop;
                    if (id == null ? run.CatalystOffer.Count > 0 && !run.CatalystSlotsFull : run.CatalystOffer.All(c => c.id != id)) return "not on offer";
                    if ((drop != null) != (id != null && run.CatalystSlotsFull) || drop != null && run.Catalysts.All(c => c.id != drop)) return "bad swap";
                    run.ChooseCatalyst(id, drop);
                    return null;
                case RunActionKind.ChooseAspect:
                    if (run.Phase != RunPhase.AspectOffer || run.AspectOffer.All(a => a.Data.id != x.id)) return "not on offer";
                    run.ChooseAspect(x.id);
                    return null;
                case RunActionKind.ChooseEvent:
                    if (run.Phase != RunPhase.EventOffer || x.a < 0 || x.a >= run.EventOptions.Count) return "no such option";
                    run.ChooseEventOption(x.a);
                    return null;
            }
            return "unknown move";
        }
    }
}
