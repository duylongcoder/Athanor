using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Athanor.Game;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Pictures of the shared UI kit for a look by eye, in English and Vietnamese, in results/shots (not golden files): every part in every state,
    /// and two windows of the mock built from the parts. Also checks that a part changed after it was placed survives UiKit.Save.
    /// Batch: -executeMethod Athanor.EditorTools.UiKitShots.Run
    /// </summary>
    public static class UiKitShots
    {
        static string Dir => Path.Combine(Directory.GetParent(Directory.GetParent(Application.dataPath).FullName).FullName, "results", "shots");
        static KitColors C => Art.Palette.kit;

        [MenuItem("Athanor/UI Kit/Write Shots")]
        public static void Run()
        {
            EditorGlobals.Inject();
            CheckSave();
            try
            {
                foreach (var lang in new[] { Loc.English, Loc.Vietnamese })
                {
                    Loc.Set(lang);
                    Shoot("kit-states." + lang, States);
                    Shoot("kit-settings." + lang, Settings);
                    Shoot("kit-cards." + lang, Cards);
                }
            }
            finally { Loc.Set(Loc.English); }
            Debug.Log("UiKitShots: wrote " + Dir);
        }

        static void Shoot(string name, Action<Transform> build)
        {
            var root = new GameObject(name);
            try
            {
                build(root.transform);
                foreach (var b in root.GetComponentsInChildren<UiButton>(true)) b.Tick(0);
                foreach (var p in root.GetComponentsInChildren<KitPart>(true)) p.Layout();
                foreach (var f in root.GetComponentsInChildren<KitFit>(true)) f.Fit();
                ViewCapture.Save(ViewCapture.RenderAsShown(root), Path.Combine(Dir, name + ".png"));
            }
            finally { Object.DestroyImmediate(root); }
        }

        static string Vi(string vi, string en) => Loc.Vi ? vi : en;

        static Transform Group(Transform parent, string name) => Spawn.Root(name, parent);

        static void Point(KitTouch part) { part.Clicked += () => { }; part.Bind(); part.GetComponent<Clickable>().onEnter(); }

        static void States(Transform root)
        {
            Spawn.Rect(root, 0, 0, Px.W, Px.H, Px.Hex("#2a2430"), -10).name = "Backdrop";
            var wood = Group(root, "Wood"); var on = UiKit.Step;
            UiKit.WoodPanel(wood, "Panel", 8, 8, 400, 168, 0);
            string[] states = { "normal", "hover", "pressed", "disabled" };
            string[] keys = { "ui.title.begin", "ui.title.settings", "ui.common.continue", "ui.common.cancel" };
            for (int i = 0; i < 4; i++)
            {
                int x = 18 + i * 97;
                UiKit.Text(wood, "State", UiKit.TextStyle.Small, x + 44, 24, on, "", C.muted, Align.Centre).Text = states[i];
                Press(UiKit.PrimaryButton(wood, "Primary " + states[i], x, 32, 89, 24, on, keys[i]), i);
                Press(UiKit.SecondaryButton(wood, "Secondary " + states[i], x, 62, 89, 24, on, keys[i]), i);
            }
            for (int i = 0; i < 2; i++)
            {
                var row = UiKit.RowButton(wood, "Row", 18 + i * 194, 92, 186, 24, on, i == 0 ? "ui.title.journal" : "ui.title.goals");
                row.Detail.Text = i == 0 ? "17/88" : "3/22"; Press(row.Button, i);
            }
            UiKit.Header(wood, "Header", 18, 124, 120, on, "ui.journal.latest_hints");
            UiKit.Divider(wood, "Divider", 18, 146, 120, on);
            UiKit.Link(wood, "Link", 18, 162, on, "ui.title.how_to_play");
            Point(UiKit.Link(wood, "Link hover", 138, 162, on, "ui.title.watch_intro", Align.Right));
            for (int i = 0; i < 4; i++)
            {
                var slot = UiKit.Slot(wood, "Slot " + i, 152 + i * 31, 126, 26, on);
                if (i > 0) slot.Show(Art.Lib.Sprite(new[] { "cat_bellows", "cat_heart_tile", "cat_first_spark" }[i - 1]), C.Rarity(new[] { "Common", "Uncommon", "Rare" }[i - 1]));
                if (i == 3) Point(slot);
            }
            int at = 0;
            foreach (float v in new[] { 0.06f, 0.5f, 1f }) UiKit.Gauge(wood, "Gauge " + v, 284, 124 + at++ * 14, 112, 10, on).Value = v;

            var paper = Group(root, "Paper");
            UiKit.PaperPanel(paper, "Page", 8, 212, 400, 140, 0);
            UiKit.Tab(paper, "Open tab", 22, 188, 90, 26, on, "ui.title.journal", true);
            UiKit.Tab(paper, "Closed tab", 118, 188, 90, 26, on, "ui.title.goals");
            Point(UiKit.Tab(paper, "Hover tab", 214, 188, 90, 26, on, "ui.title.settings"));
            UiKit.Header(paper, "Header", 22, 222, 234, on, "ui.journal.latest_hints", true);
            UiKit.Divider(paper, "Divider", 22, 244, 234, on, true);
            int cx = 22;
            foreach (var r in new[] { "Common", "Uncommon", "Rare", "Epic" }) { var chip = UiKit.Chip(paper, "Chip " + r, cx, 254, on); chip.Show(Wording.RarityWord(r), C.Rarity(r), Px.Hex("#fff4d8")); cx += chip.Size.x + 4; }
            UiKit.Chip(paper, "Right chip", 256, 274, on, Align.Right).Show(Wording.RarityWord("Legendary"), C.Rarity("Legendary"), Px.Hex("#fff4d8"));
            foreach (var r in new[] { ("Uncommon", 0.3f), ("Legendary", 1f) }) { var g = UiKit.ThinGauge(paper, "Goal " + r.Item1, 22, 294 + (r.Item2 < 1 ? 0 : 8), 234, on); g.Paint(C.Rarity(r.Item1)); g.Value = r.Item2; }
            UiKit.Text(paper, "Name", UiKit.TextStyle.Medium, 22, 322, on, "ui.title.weekly_title", Art.Palette.ink, Align.Left, false);
            UiKit.Text(paper, "Text", UiKit.TextStyle.Small, 22, 336, on, "ui.title.weekly_body1", C.paperText, Align.Left, false, 234, 12);
            UiKit.WoodPanel(paper, "Small wood", 276, 226, 40, 40, on); UiKit.PaperPanel(paper, "Small paper", 326, 226, 70, 41, on);
            UiKit.WoodPanel(paper, "Odd wood", 276, 276, 121, 63, on);

            var cards = Group(root, "Cards");
            UiKit.Text(paper, "Title", UiKit.TextStyle.Big, 336, 316, on * 2, "ui.title.settings", C.title, Align.Centre);
            Card(UiKit.CardFace(cards, "Face", 414, 4, 108, 150, 0), "bellows");
            var small = UiKit.CardFace(cards, "Face hover", 526, 4, 108, 150, 0); Card(small, "bestiary"); Point(small);
            Sealed(UiKit.CardBack(cards, "Back", 414, 178, 108, 178, 0)); var lit = UiKit.CardBack(cards, "Back hover", 526, 178, 108, 178, 0); Sealed(lit); Point(lit);
        }

        static void Press(UiButton b, int state)
        {
            b.Bind();
            var c = b.GetComponent<Clickable>();
            if (state == 1) c.onEnter(); else if (state == 2) c.onDown(); else if (state == 3) b.Disabled = true;
        }

        static void Card(KitCard card, string id)
        {
            var c = ContentAssets.Data().catalysts.First(x => x.id == id);
            card.Show(c.name, Loc.C("catalyst." + c.id + ".text", c.text), c.rarity, Art.Lib.Sprite("cat_" + c.id));
        }

        static void Sealed(KitCardBack back) => back.Show(Vi("Lá úp", "Sealed"), Vi("Hiếm hơn một bậc.", "One rarity higher."), Vi("15% là Tro tàn: không được gì.", "15% is Ash: you get nothing."));

        /// <summary>The mock's settings window (screens.js, settings): its frame, captions, buttons and link at the mock's own numbers.</summary>
        static void Settings(Transform root)
        {
            var window = Group(root, "Window"); int y = 62, on = UiKit.Step;
            UiKit.WoodPanel(window, "Frame", 60, y, 520, 236, 0);
            UiKit.Text(window, "Title", UiKit.TextStyle.Big, 320, y + 30, on, "ui.settings.title", C.title, Align.Centre);
            UiKit.Header(window, "Sound header", 80, y + 47, 230, on, "ui.settings.sound");
            UiKit.Header(window, "Language header", 80, y + 145, 230, on, "ui.settings.language");
            UiKit.Header(window, "Picture header", 330, y + 47, 230, on, "ui.settings.effects");
            string[] names = { "ui.settings.music", "ui.settings.sfx", "ui.settings.ambience" };
            for (int i = 0; i < 3; i++) UiKit.Text(window, "Volume name", UiKit.TextStyle.Small, 80, y + 78 + i * 24, on, names[i], C.text);
            UiKit.PrimaryButton(window, "Vietnamese", 80, y + 166, 112, 22, on, "").Text.Text = "Tiếng Việt";
            UiKit.SecondaryButton(window, "English", 198, y + 166, 112, 22, on, "").Text.Text = "English";
            UiKit.Link(window, "Reset progress", 80, y + 218, on, "ui.title.reset");
            for (int i = 0; i < 2; i++) Press(UiKit.PrimaryButton(window, "Begin " + i, 356, y + 72 + i * 50, 176, 36, on, "ui.title.begin", true), i);      // the menu's big button, at rest and pointed at
            UiKit.PrimaryButton(window, "Done", 456, y + 203, 106, 24, on, "ui.common.close");
        }

        /// <summary>The mock's catalyst choice (screens.js, cards).</summary>
        static void Cards(Transform root)
        {
            UiKit.Shade(root, "Shade", 0.76f, -5);
            var cards = Group(root, "Cards");
            string[] ids = { "quick_hands", "crooked_shard", "first_light_lens" };
            var known = ContentAssets.Data().catalysts;
            for (int i = 0; i < 3; i++) Card(UiKit.CardFace(cards, "Card " + i, 50 + i * 138, 82, 126, 178, 0), known.Any(c => c.id == ids[i]) ? ids[i] : known[i].id);
            Sealed(UiKit.CardBack(cards, "Sealed card", 50 + 3 * 138, 82, 126, 178, 0));
            var held = Group(root, "Held");
            UiKit.WoodPanel(held, "Frame", 218, 296, 204, 46, 0);
            string[] icons = { "bellows", "bestiary", "heart_tile", "first_spark", "resonant_slab" };
            for (int i = 0; i < 6; i++)
            {
                var slot = UiKit.Slot(held, "Slot " + i, 229 + i * 31, 305, 26, UiKit.Step);
                if (i < 5) slot.Show(Art.Lib.Sprite("cat_" + icons[i]), C.Rarity(known.First(c => c.id == icons[i]).rarity));
            }
        }

        /// <summary>Places parts in a throwaway prefab, changes them after that, saves, loads, and compares.</summary>
        static void CheckSave()
        {
            const string path = "Assets/kit-check.prefab";
            var root = new GameObject("check");
            try
            {
                UiKit.PrimaryButton(root.transform, "Button", 11, 13, 77, 21, 440, "ui.title.begin").Disabled = true;
                UiKit.Gauge(root.transform, "Gauge", 5, 6, 50, 10, 300).Value = 0.25f;
                UiKit.Save(root, path);
                var saved = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var b = saved.transform.Find("Button").GetComponent<UiButton>(); var g = saved.transform.Find("Gauge").GetComponent<KitGauge>();
                var face = b.transform.Find("Frame/Face").GetComponent<SpriteRenderer>();
                var problems = new List<string>();
                if (!b.Disabled) problems.Add("disabled");
                if (b.Text.Key != "ui.title.begin" || b.Text.Text != Loc.T("ui.title.begin")) problems.Add("key");
                if (b.GetComponent<KitPart>().Size != new Vector2Int(77, 21) || face.size != new Vector2(79, 25)) problems.Add("size");
                if (face.sortingOrder != 441 || b.GetComponent<Clickable>().order != 440 || b.Text.main.sortingOrder != 444) problems.Add("order");
                if (b.transform.localPosition != Px.At(11, 13)) problems.Add("place");
                if (g.Value != 0.25f || g.FillEnd != 13) problems.Add("gauge");
                if (PrefabUtility.GetCorrespondingObjectFromSource(b.gameObject) == null) problems.Add("link to the kit prefab");
                foreach (var t in saved.GetComponentsInChildren<Transform>(true)) if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0) problems.Add("missing script on " + t.name);
                if (problems.Count > 0) throw new Exception("UiKit.Save lost: " + string.Join(", ", problems));
                Debug.Log("UiKitShots: a saved part keeps its changes");
            }
            finally { Object.DestroyImmediate(root); AssetDatabase.DeleteAsset(path); }
        }
    }
}
