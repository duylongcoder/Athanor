using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Athanor.Game;
using Athanor.Gameplay;
using DG.Tweening;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Pictures of the event, the card choice, the seed choice and the run summary for a look by eye, in English and Vietnamese, in
    /// results/shots (not golden files). The views are played through their own coroutines on runs put into the state each picture needs.
    /// Batch: -executeMethod Athanor.EditorTools.ChoiceShots.Run
    /// </summary>
    public static class ChoiceShots
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        static ContentDb db;
        static GameObject root;
        static string lang;

        [MenuItem("Athanor/UI Kit/Write Choice Shots")]
        public static void Run()
        {
            EditorGlobals.Inject();
            db = new ContentDb(ContentAssets.Data());
            try
            {
                foreach (var l in new[] { Loc.English, Loc.Vietnamese })
                {
                    Loc.Set(lang = l);
                    Events(); Choices(); Aspects(); Seeds(); Summaries();
                }
            }
            finally { Loc.Set(Loc.English); Close(); }
            Debug.Log("ChoiceShots: done");
        }

        // ---------------------------------------------------------------- the pictures

        static void Events()
        {
            foreach (var type in new[] { ("Choice", "cracked_altar", 5), ("Gamble", "dripping_well", 1), ("Find", "glinting_seam", 3), ("Shrine", "quiet_shrine", 3), ("Hazard", "damp_air", 2), ("Boon", "warm_stone", 1), ("Lore", "quiet_room", 1) })
            {
                var run = EventRun(type.Item2, type.Item3);
                var view = Open<EventView>("Event"); view.Bind(Fx());
                var show = new Player(view.Show(run, null));
                show.Until(() => Get<bool>(view, "choosing"));
                view.Niche.Tick(1.3f);
                Shoot("event-" + type.Item1.ToLowerInvariant());
                view.OptionLabel(0).GetComponentInParent<Clickable>().onClick();
                show.Until(() => Get<UiButton>(view, "proceed").gameObject.activeSelf);
                view.Niche.Tick(2.2f);
                Shoot("event-" + type.Item1.ToLowerInvariant() + "-result");
            }
        }

        static RunState EventRun(string id, int depth)
        {
            for (int seed = 1; seed < 400; seed++)
            {
                var run = new RunState(db, new Journal(), seed, depth, new RunOptions { Unlocks = Unlocks.Fresh(db), Events = true, ForceEvent = id, ForceEventAt = depth });
                if (run.Phase == RunPhase.EventOffer && run.CurrentEvent.id == id) return run;
            }
            throw new InvalidOperationException("no run meets " + id + " at depth " + depth);
        }

        static void Choices()
        {
            foreach (int held in new[] { 0, 6 })
            {
                var run = Cleared(11, 7, held);
                var view = Open<CatalystChoiceView>("CatalystChoice"); view.Bind(Fx());
                var show = new Player(view.Choose(run, (a, b) => { }));
                show.Until(() => Get<bool>(view, "open"));
                Shoot("choice-" + held + "-held");
                if (held == 0) continue;
                view.HeldSlot(2).GetComponent<Clickable>().onEnter();
                Shoot("choice-held-hover");
                view.HeldSlot(2).GetComponent<Clickable>().onExit();
                view.CardFace(1).GetComponent<Clickable>().onClick();
                show.Until(() => Get<bool>(view, "swapping"));
                Shoot("choice-swap");
            }
            foreach (bool ash in new[] { false, true })
            {
                int seed = 1;
                RunState run;
                do run = Cleared(seed++, 7, 3); while (Get<object>(run, "under") == null != ash);
                var view = Open<CatalystChoiceView>("CatalystChoice"); view.Bind(Fx());
                var show = new Player(view.Choose(run, (a, b) => { }));
                show.Until(() => Get<bool>(view, "open"));
                view.SealedBack.GetComponent<Clickable>().onClick();
                if (ash) show.Until(() => view.Continue.gameObject.activeSelf);
                else show.Until(() => Get<KitCard>(view, "sealedFace").gameObject.activeSelf && Get<Transform>(view, "sealedTurn").localScale.x > 0.99f);
                Shoot(ash ? "choice-sealed-ash" : "choice-sealed-flipped");
            }
        }

        /// <summary>A run with its depth cleared and an offer on the table, some catalysts held.</summary>
        static RunState Cleared(int seed, int depth, int held)
        {
            var run = new RunState(db, new Journal(), seed, depth, new RunOptions { Unlocks = Unlocks.Fresh(db) });
            var list = Get<List<CatalystData>>(run, "catalysts");
            foreach (var r in Rarities.All) list.AddRange(db.Catalysts.Where(c => Rarities.Of(c.rarity) == r && list.Count < held).Take(2));
            run.Cheat(DevCheat.ClearDepth);
            if (run.Phase == RunPhase.Playing) { var bot = new AutoPlayer(db); while (bot.Decide(run) != AutoMove.ReadyToIgnite) { } run.Ignite(); }
            if (run.Phase != RunPhase.DepthCleared) throw new InvalidOperationException("seed " + seed + " is in " + run.Phase);
            return run;
        }

        static void Aspects()
        {
            var view = Open<CatalystChoiceView>("CatalystChoice"); view.Bind(Fx());
            string[] ids = { "echo_tile", "volatile_tile", "open_bench" };
            int[][] tiles = { new[] { 1 }, new[] { 5 }, new[] { 0, 2, 6, 8 } };
            var offer = ids.Select((id, i) => new AspectInstance { Data = db.Aspects.First(a => a.id == id), Tiles = tiles[i] }).ToList();
            new Player(view.Choose(offer, _ => { })).Until(() => Get<bool>(view, "open"));
            Shoot("choice-aspects");
        }

        static RunState Seeded(string seed, int made, int depth, bool cleared, int trials, int rolls)
        {
            var run = new RunState(db, new Journal(), 5, depth, new RunOptions { Unlocks = Unlocks.Fresh(db) });
            Put(run, "SeedHeld", seed); Put(run, "MadeSeed", seed); Put(run, "SeedDepth", made); Put(run, "CrackRolls", rolls); Put(run, "TrialsLeft", trials); Put(run, "Phase", RunPhase.SeedChoice);
            typeof(RunState).GetField("clearedWithSeed", Any).SetValue(run, cleared);
            return run;
        }

        static void Seeds()
        {
            foreach (var (name, run) in new[]
            {
                ("seed-just-made", Seeded("worldseed_burning", 6, 6, false, 2, 0)),
                ("seed-no-roll-yet", Seeded("worldseed_flowing", 6, 8, true, 2, 0)),
                ("seed-roll-now", Seeded("worldseed_keeping", 6, 40, true, 1, 6)),
                ("seed-cannot-carry", Seeded("worldseed_burning", 9, 9, false, 0, 0)),
                ("seed-last-depth", Seeded("worldseed_flowing", 30, 49, true, 2, 3)),
            })
            {
                var view = Open<SeedChoiceView>("SeedChoice"); view.Bind(Fx());
                var show = new Player(view.Show(run, null));
                show.Until(() => Get<bool>(view, "open"));
                Shoot(name);
                if (name != "seed-roll-now") continue;
                foreach (bool cracked in new[] { false, true })
                {
                    RunState tried; int dice = 1;
                    do
                    {
                        tried = Seeded("worldseed_keeping", 6, 40, true, 1, 6);
                        typeof(RunState).GetField("crackRng", Any).SetValue(tried, new Rng(dice++));
                        view = Open<SeedChoiceView>("SeedChoice"); view.Bind(Fx());
                        show = new Player(view.Show(tried, null));
                        show.Until(() => Get<bool>(view, "open"));
                        view.Carry.GetComponent<Clickable>().onClick();
                        show.Until(() => Get<Label>(view, "heading").Text.Length > 0 && !Get<GameObject>(view, "options").activeSelf);
                    } while (tried.Cracked != cracked);
                    Shoot(cracked ? "seed-cracked" : "seed-holds");
                }
            }
        }

        static void Summaries()
        {
            var book = new Journal(); foreach (var r in db.Recipes.Take(30)) book.Learn(r.items);
            var goals = db.Goals.Take(4).Select(g => new GoalReward { Goal = g }).ToList();
            foreach (var name in new[] { "lost", "cracked", "planted", "planted-three" })
            {
                bool won = name.StartsWith("planted");
                var run = Seeded("worldseed_burning", 9, name == "planted" ? 14 : 45, true, 1, 2);
                if (name == "lost") Put(run, "MadeSeed", null);
                Put(run, "Phase", won ? RunPhase.Won : RunPhase.Lost);
                if (name == "cracked") Put(run, "Cracked", true);
                if (won) Put(run, "PlantDepth", run.Depth);
                var profile = new Profile(1); profile.RunEnded(run);
                if (name == "planted-three") Put(profile, "LastChapters", new[] { (1, Rarities.Common, false), (6, Rarities.Rare, true), (8, Rarities.Legendary, true) }
                    .Select(c => new ChapterDraw { Seed = run.MadeSeed, Number = c.Item1, Rarity = c.Item2, New = c.Item3 }).ToArray());
                var view = Open<RunOverView>("RunOver"); view.Bind();
                var show = new Player(view.Show(won, run, book, db, profile, name == "planted-three" ? goals : goals.Take(won ? 1 : 0).ToList()));
                for (int i = 0; i < 4; i++) show.Step();
                view.ShowCode("7KQ2-M9XA-0C4T");
                Shoot("runover-" + name);
            }
        }

        // ---------------------------------------------------------------- helpers

        static T Open<T>(string name) where T : Component
        {
            Close();
            root = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Views/" + name + ".prefab"));
            return root.GetComponent<T>();
        }

        static void Close() { DOTween.KillAll(); if (root != null) Object.DestroyImmediate(root); }

        static void Shoot(string name)
        {
            // what the parts do on their own in play mode, when they wake
            foreach (var b in root.GetComponentsInChildren<UiButton>()) b.Tick(0);
            foreach (var p in root.GetComponentsInChildren<KitPart>()) p.Layout();
            foreach (var f in root.GetComponentsInChildren<KitFit>()) f.Fit();
            string dir = Path.Combine(Directory.GetParent(Directory.GetParent(Application.dataPath).FullName).FullName, "results", "shots");
            ViewCapture.Save(ViewCapture.RenderAsShown(root), Path.Combine(dir, name + "." + lang + ".png"));
        }

        /// <summary>Effect players for the views (as GoldenShots): a ScreenFx with its two sprites and a Sparks, under the view.</summary>
        static FxRefs Fx()
        {
            var go = new GameObject("fx");
            go.transform.SetParent(root.transform, false);
            var screen = go.AddComponent<ScreenFx>();
            var so = new SerializedObject(screen);
            foreach (var n in new[] { "flash", "black" })
            {
                var g = new GameObject(n); g.transform.SetParent(go.transform, false);
                so.FindProperty(n).objectReferenceValue = g.AddComponent<SpriteRenderer>();
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return new FxRefs(screen, go.AddComponent<Sparks>());
        }

        static T Get<T>(object owner, string field) => (T)owner.GetType().GetField(field, Any).GetValue(owner);
        static void Put(object owner, string property, object value) => owner.GetType().GetProperty(property, Any).SetValue(owner, value);

        /// <summary>Steps a coroutine, and those it waits for, outside play mode; every tween it starts ends at once.</summary>
        sealed class Player
        {
            readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
            public Player(IEnumerator first) => stack.Push(first);

            public void Step()
            {
                if (stack.Count == 0) return;
                if (!stack.Peek().MoveNext()) stack.Pop();
                else if (stack.Peek().Current is IEnumerator inner) stack.Push(inner);
                DOTween.CompleteAll();
            }

            public void Until(Func<bool> done)
            {
                for (int i = 0; i < 20000 && !done(); i++) Step();
                if (!done()) throw new InvalidOperationException("the view never got there");
            }
        }
    }
}
