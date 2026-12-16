using System.Collections.Generic;
using System.Linq;
using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>The words and colours the Phase 3 screens share: rarities, aspects, event effects and goal rewards.</summary>
    public static class Wording
    {
        public static Color RarityColor(string rarity)
        {
            switch (Rarities.Of(rarity))
            {
                case Rarities.Uncommon: return Art.Palette.rarityText.uncommon;
                case Rarities.Rare: return Art.Palette.rarityText.rare;
                case Rarities.Epic: return Art.Palette.rarityText.epic;
                case Rarities.Legendary: return Art.Palette.rarityText.legendary;
                case Rarities.Mythic: return Art.Palette.rarityText.mythic;
                default: return Art.Palette.rarityText.common;
            }
        }

        /// <summary>The dark tone of a rarity: the catalyst strip, the tooltip's tier word and the Journal page's tier word (SPEC 22).</summary>
        public static Color RarityTone(string rarity)
        {
            switch (Rarities.Of(rarity))
            {
                case Rarities.Uncommon: return Art.Palette.rarityTone.uncommon;
                case Rarities.Rare: return Art.Palette.rarityTone.rare;
                case Rarities.Epic: return Art.Palette.rarityTone.epic;
                case Rarities.Legendary: return Art.Palette.rarityTone.legendary;
                case Rarities.Mythic: return Art.Palette.rarityTone.mythic;
                default: return Art.Palette.rarityTone.common;
            }
        }

        /// <summary>The tier word as the strip, tooltip and Journal show it: "RARE" / "HIẾM".</summary>
        public static string RarityWord(string rarity) => Loc.Upper(Loc.Rarity(rarity));

        /// <summary>The colour of an aspect's marker on its tile and of its link.</summary>
        public static Color AspectColor(string effect)
        {
            switch (effect)
            {
                case AspectEffects.Doubled: case AspectEffects.Bridge: case AspectEffects.OpenBench: return Art.Palette.gold;
                case AspectEffects.Anchor: return Art.Palette.anchor;
                case AspectEffects.Heated: return Art.Palette.warm;
                case AspectEffects.Echo: case AspectEffects.Crossroads: return Art.Palette.echo;
                case AspectEffects.Attuned: return Art.Palette.attuned;
                case AspectEffects.Seed: return Art.Palette.seed;
                case AspectEffects.Fallow: return Art.Palette.fallow;
                case AspectEffects.Heavy: return Art.Palette.heavy;
                case AspectEffects.Cold: return Art.Palette.cold;
                case AspectEffects.Volatile: return Art.Palette.volatileTile;
                case AspectEffects.Kiln: return Art.Palette.kiln;
                case AspectEffects.Pivot: return Art.Palette.pivot;
                default: return Art.Palette.defaultGlow;
            }
        }

        public static Color Warm => Art.Palette.warm;

        /// <summary>An aspect's rule, with the kind an attuned tile drew written in. cost: false leaves the trade-off's price out.</summary>
        public static string AspectRule(AspectInstance a, bool cost = true)
        {
            string text = RuleText(a);
            if (!string.IsNullOrEmpty(a.Kind))
            {
                string kind = Loc.Indef(a.Kind);
                text = text.Replace("the attuned kind", kind).Replace("loại đã hòa hợp", "loại " + kind);
            }
            int at = text.IndexOf(Marker, System.StringComparison.Ordinal);
            return at < 0 || cost ? text : text.Substring(0, at).TrimEnd();
        }

        static string Marker => Loc.T("ui.aspect.cost_marker");

        static string RuleText(AspectInstance a)
        {
            string text = Loc.C("aspect." + a.Data.id + ".text", a.Data.text ?? "");
            // the content assets writes the price after "COST:"; the language writes it after its own marker (vi.json already does)
            return text.Replace("COST:", Marker);
        }

        /// <summary>"COST: this tile is shut for the run.", or null for an aspect that costs nothing.</summary>
        public static string AspectCost(AspectInstance a)
        {
            string text = RuleText(a);
            int at = text.IndexOf(Marker, System.StringComparison.Ordinal);
            return at < 0 ? null : text.Substring(at);
        }

        /// <summary>A few words for one event effect, as it is shown under an option before it is taken.</summary>
        public static string Effect(EffectData fx, ContentDb db, bool brief = false)
        {
            int n = fx.amount;
            switch (fx.op)
            {
                case Ops.Trials: return Loc.P("effect.trials", n);
                case Ops.Hand: return Loc.P("effect.hand", n);
                case Ops.Redraws: return Loc.P("effect.redraws", n);
                case Ops.RiShift: return Loc.T("effect.ri_shift", ("n", n));
                case Ops.GiveDiscovery: return Loc.T("effect.give_discovery");
                case Ops.LoseRack: return Loc.P("effect.lose_rack", n > 1 ? n : 1);
                case Ops.LoseCard: return Loc.T("effect.lose_card");
                case Ops.FirstTriple: return Loc.T("effect.first_triple");
                case Ops.Hint: return Loc.T("effect.hint");
                case Ops.BlockTile: return Loc.T("effect.block_tile");
                case Ops.HeatTile: return Loc.T("effect.heat_tile");
                case Ops.CatalystUpgrade: return Loc.T("effect.catalyst_upgrade");
                case Ops.CatalystGift: return Loc.T("effect.catalyst_gift");
                case Ops.TempAspect:
                    string aspect = System.Linq.Enumerable.First(db.Aspects, a => a.id == fx.arg).name;
                    return brief ? aspect : Loc.P("note.temp_aspect", System.Math.Max(1, n), ("item", aspect));
                default: return null;
            }
        }

        /// <summary>One piece of what an option costs or gives: its words, whether it is a good thing, and its chance in percent in a gamble (0: certain).</summary>
        public struct EffectChip { public string words; public bool good; public int percent; }

        /// <summary>An option in pieces: what it costs first, then what it gives; in a gamble every outcome with its chance.</summary>
        public static List<EffectChip> OptionChips(EventOption o, ContentDb db)
        {
            var chips = new List<EffectChip>();
            foreach (var fx in o.cost ?? new EffectData[0]) { var w = Effect(fx, db); if (w != null) chips.Add(new EffectChip { words = w }); }
            int total = 0;
            foreach (var x in o.outcomes) total += x.weight;
            bool gamble = o.outcomes.Length > 1;
            foreach (var x in o.outcomes)
            {
                int percent = gamble ? Mathf.RoundToInt(100f * x.weight / total) : 0;
                bool any = false;
                foreach (var fx in x.gain ?? new EffectData[0])
                {
                    var w = Effect(fx, db, gamble);
                    if (w == null) continue;
                    chips.Add(new EffectChip { words = w, good = Good(fx.op, fx.amount, fx.arg, db), percent = percent }); any = true;
                }
                if (gamble && !any) chips.Add(new EffectChip { words = Loc.T("effect.nothing"), percent = percent });
            }
            return chips;
        }

        /// <summary>Whether an effect helps the player (green) or hurts (red).</summary>
        static bool Good(string op, int n, string aspect, ContentDb db)
        {
            switch (op)
            {
                case Ops.Trials: case Ops.Hand: case Ops.Redraws: case Ops.RiShift: return n > 0;
                case Ops.LoseRack: case Ops.LoseCard: case Ops.BlockTile: return false;
                case Ops.TempAspect: return !Burden(db.Aspects.FirstOrDefault(a => a.id == aspect));
                default: return true;
            }
        }

        static bool Burden(AspectData a) => a != null && a.tradeOff;

        /// <summary>Whether what an event did helped the player.</summary>
        public static bool Good(EventNote note, ContentDb db)
        {
            switch (note.key)
            {
                case "note.gave_up": case "note.lost": case "note.block_tile": return false;
                case "note.trials": case "note.hand": case "note.redraws": case "note.ri_shift": return note.n > 0;
                case "note.temp_aspect": return !Burden(db.Aspects.FirstOrDefault(a => a.name == note.item));
                default: return true;
            }
        }

        /// <summary>A goal's text in this language.</summary>
        public static string GoalText(GoalData g) => Loc.C("goal." + g.id + ".text", g.text);

        /// <summary>The label of an event option in this language.</summary>
        public static string OptionLabel(EventData e, EventOption o) =>
            Loc.C(Lang.OptionKey(e.id, System.Array.IndexOf(e.options, o)), o.label);

        /// <summary>What came of an option, in this language: the outcome the core drew (English text) found among the option's outcomes.</summary>
        public static string OutcomeText(EventData e, EventOption o, string english)
        {
            if (string.IsNullOrEmpty(english)) return "";
            int i = System.Array.IndexOf(e.options, o), j = System.Array.FindIndex(o.outcomes, x => x.text == english);
            return i < 0 || j < 0 ? english : Loc.C(Lang.OutcomeKey(e.id, i, j), english);
        }

        /// <summary>An event note (a key and its arguments from the core) in this language.</summary>
        public static string NoteText(EventNote note) =>
            note.plural
                ? Loc.P(note.key, note.n, ("item", note.item))
                : Loc.T(note.key, ("n", note.n), ("item", note.item), ("a", note.item), ("b", note.other),
                    ("kind", Loc.Vi ? Loc.Indef(note.kind) : note.kind));

        /// <summary>"New Rare catalyst": the kind and rarity of a goal's reward, never the item. Short, so it ends before the progress bar.</summary>
        public static string RewardLine(GoalData g) =>
            Loc.T(g.rewardKind == RewardKinds.Starter ? "ui.goals.reward_starter" : "ui.goals.reward_catalyst", ("rarity", Loc.Rarity(g.rewardRarity)));

        /// <summary>The name of a starting material or catalyst won from a goal.</summary>
        public static string ItemName(ContentDb db, string id)
        {
            if (string.IsNullOrEmpty(id)) return Loc.T("effect.nothing");
            if (db.Has(id)) return db.Material(id).name;
            var c = db.Catalyst(id);
            return c != null ? c.name : id;
        }

        /// <summary>The sprite of an item won from a goal: a material's icon, or a catalyst's.</summary>
        public static string ItemSprite(ContentDb db, string id) => db.Has(id) ? id : "cat_" + id;

        public static string Number(long n) => Loc.Number(n);
    }
}
