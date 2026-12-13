using System;
using Athanor.Game;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Builds the bench screen after the 2026-12 mock (index.html, world() and hud()): Hud.prefab from the shared UI kit, the hand card's lettering,
    /// and Bench.prefab with its Overheat marks, every object in a named group. The Hud's parts and the marks are made anew on every run, the
    /// rest is found through the views' own fields. Idempotent. Batch: -executeMethod Athanor.EditorTools.HudPrefabTool.Run
    /// </summary>
    public static class HudPrefabTool
    {
        const string HudPath = "Assets/Prefabs/Parts/Hud.prefab", CardPath = "Assets/Prefabs/Parts/Card.prefab", BenchPath = "Assets/Prefabs/Views/Bench.prefab";
        const int At = 100, On = At + UiKit.Step;      // the sorting orders of a panel and of what stands on it
        const UiKit.TextStyle Small = UiKit.TextStyle.Small, Medium = UiKit.TextStyle.Medium, Big = UiKit.TextStyle.Big;
        static readonly Color Caption = Px.Hex("#d8b27a"), Number = Px.Hex("#f0dcc0"), Ink = Px.Hex("#3a2212"), Cream = Px.Hex("#f6e3c0");
        static Material glow;

        [MenuItem("Athanor/Fix/Rebuild Hud And Bench")]
        public static void Run()
        {
            EditorGlobals.Inject();
            glow = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Shaders/Glow.mat");
            Edit(HudPath, Hud); Edit(CardPath, Card); Edit(BenchPath, BenchScreen);
            Debug.Log("HudPrefabTool: done");
        }

        static void Edit(string path, Action<GameObject> build)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try { build(root); CheckNoHoles(root); UiKit.Save(root, path); }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        // ---- the Hud --------------------------------------------------------------------------------

        static void Hud(GameObject root)
        {
            for (int i = root.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(root.transform.GetChild(i).gameObject);
            var hud = new SerializedObject(root.GetComponent<HudView>());
            void Ref(string field, Object value) => HudPrefabTool.Ref(hud, field, value);
            void Number_(string field, float value) => hud.FindProperty("layout." + field).floatValue = value;
            void Whole(string field, int value) => hud.FindProperty("layout." + field).intValue = value;
            void Colour(string field, string hex) => hud.FindProperty("layout." + field).colorValue = Px.Hex(hex);
            Transform Area(string name, Transform under = null) => Spawn.Root(name, under != null ? under : root.transform);

            // top left: the depth, its potency, the aspects and what this depth's event left
            var left = Area("Depth Panel");
            UiKit.WoodPanel(left, "Frame", 8, 8, 164, 86, At);
            var title = Area("Depth", left);
            Ref("depth", UiKit.Text(title, "Depth Number", Big, 17, 38, On, "", Cream));
            Ref("depthName", UiKit.Text(title, "Depth Name", Small, 17, 53, On, "", Art.Palette.kit.muted));
            var potency = Area("Potency", left);
            Ref("potencyWord", UiKit.Text(potency, "Potency Word", Small, 17, 70, On, "ui.hud.potency", Caption));
            Ref("potency", UiKit.Text(potency, "Potency Number", Small, 110, 70, On, "", Number, Align.Right));
            Ref("target", UiKit.Text(potency, "Target", Small, 163, 70, On, "", Number, Align.Right));
            var bar = UiKit.Gauge(potency, "Potency Bar", 16, 76, 148, 10, On);
            Ref("bar", bar);
            Ref("barTip", Glow(bar.transform, "Bar Tip", 17, 81, 12, On + 4));

            var aspects = Area("Aspects");
            for (int i = 0; i < HudView.MaxAspects; i++) Ref("aspectSlot.Array.data[" + i + "]", UiKit.Slot(aspects, "Aspect " + i, 8 + i * 30, 99, 27, At));
            var notes = UiKit.WoodPanel(Area("Depth Effects"), "Depth Notes", 8, 130, 150, 54, At);
            Ref("depthNotes", notes);
            Ref("depthNotesWord", UiKit.Text(notes.transform, "Caption", Small, 16, 143, On, "ui.hud.this_depth", Caption));
            for (int i = 0; i < 3; i++) Ref("depthNote.Array.data[" + i + "]", UiKit.Text(notes.transform, "Note " + i, Small, 16, 155 + i * 12, On, "", Number));
            notes.gameObject.SetActive(false);

            // top right: catalysts, trials, Redraw
            var right = Area("Run Panel");
            UiKit.WoodPanel(right, "Frame", 468, 8, 164, 86, At);
            var catalysts = Area("Catalysts", right);
            UiKit.Text(catalysts, "Caption", Small, 477, 22, On, "ui.hud.catalysts", Caption);
            for (int i = 0; i < HudView.MaxCatalysts; i++) Ref("catalystSlot.Array.data[" + i + "]", UiKit.Slot(catalysts, "Catalyst " + i, 473 + i * 26, 27, 24, On));
            var trials = Area("Trials", right);
            Rect(trials, "Well", 473, 57, 74, 30, "#170d0a", On);
            UiKit.Text(trials, "Caption", Small, 479, 76, On + 2, "ui.hud.trials", Caption);
            Ref("trials", UiKit.Text(trials, "Trials Left", Big, 541, 83, On + 2, "", Px.Hex("#ff7a4a"), Align.Right));
            var redraw = UiKit.RowButton(Area("Redraw", right), "Redraw Button", 552, 57, 75, 30, On, "ui.hud.redraws");
            UiKit.Style(redraw.Button.Text, Small, Align.Left, Number, true, On + 3, 0, 0);
            UiKit.Style(redraw.Detail, Big, Align.Right, Px.Hex("#6ee6c8"), true, On + 3, 0, 0);
            Offset(redraw, 1, 5, 4); Offset(redraw, 2, -5, 10);
            Ref("redraw", redraw.Button); Ref("redraws", redraw.Detail);

            // below it, only while they have something to say: the seed slot and the legend of the Overheat marks
            var seed = Area("Seed Slot");
            UiKit.WoodPanel(seed, "Frame", 468, 99, 164, 36, At);
            Ref("seedSlot", UiKit.Slot(seed, "Seed", 473, 104, 26, On));
            Ref("seedScore", UiKit.Text(seed, "Score Multiplier", Small, 506, 114, On, "", Art.Palette.kit.value));
            Ref("seedCrack", UiKit.Text(seed, "Next Crack", Small, 506, 128, On, "", Px.Hex("#ff9a6a")));
            Ref("seedHit", Area_(seed, "Seed Area", 468, 99, 164, 36, On + UiKit.Step));
            Ref("seedGroup", seed.gameObject); seed.gameObject.SetActive(false);

            var legend = Area("Overheat Legend");
            UiKit.WoodPanel(legend, "Frame", 524, 140, 108, 72, At);
            UiKit.Text(legend, "Caption", Small, 533, 154, On, "ui.heat.caption", Caption);
            Label Row(string name, string sprite, int y, string key, string colour)
            {
                var row = Area(name, legend);
                Icon(row, "Mark", sprite, 538, y - 4, On);
                return UiKit.Text(row, "Meaning", Small, 548, y, On, key, Px.Hex(colour));
            }
            Ref("surgeWord", Row("Surge", "risk_surge", 168, "", "#ffcf8a"));
            Row("Blast", "risk_blast", 180, "ui.heat.legend_blast", "#ff9a6a");
            Row("Lost", "risk_lost", 192, "ui.heat.lost", "#f0dcc0");
            Row("Returns", "risk_returns", 204, "ui.heat.returns", "#f0dcc0");
            Ref("overheatHit", Area_(legend, "Legend Area", 524, 140, 108, 72, On + UiKit.Step));
            Ref("overheatGroup", legend.gameObject); legend.gameObject.SetActive(false);

            // bottom left: pause over the note
            var pause = Area("Pause");
            var button = UiKit.SecondaryButton(pause, "Pause Button", 12, 202, 28, 20, HudView.PauseOrder, "");
            Rect(button.transform, "Bar Left", 20, 206, 4, 10, "#f0dcc0", HudView.PauseOrder + 3); Rect(button.transform, "Bar Right", 28, 206, 4, 10, "#f0dcc0", HudView.PauseOrder + 3);
            Ref("pause", button);
            Ref("pauseHit", Area_(pause, "Pause Area", 4, 190, 44, 44, HudView.PauseOrder + UiKit.Step));
            Ref("pauseGroup", pause.gameObject);

            var paper = Area("Note");
            Icon(paper, "Paper", "note", 68, 296.5f, At);
            var last = Area("Last Reaction", paper);
            UiKit.Text(last, "Caption", Small, 13, 252, On, "ui.hud.last_reaction", Px.Hex("#7a5a34"), Align.Left, false);
            Ref("note", UiKit.Text(last, "Reaction", Small, 13, 264, On, "", Ink, Align.Left, false, 110, 11));
            var hint = Area("Hint", paper);
            UiKit.Text(hint, "Caption", Small, 13, 313, On, "ui.hud.hint", Px.Hex("#7a5a34"), Align.Left, false);
            Ref("hintText", UiKit.Text(hint, "Hint Text", Small, 13, 324, On, "", Px.Hex("#5a2a80"), Align.Left, false, 110, 11));

            // bottom right: the journal and Ignite
            var corner = Area("Action Panel");
            UiKit.WoodPanel(corner, "Frame", 518, 262, 114, 92, At);
            var journal = Area("Journal", corner);
            Icon(journal, "Book", "book", 531, 277, On);
            Ref("journalWord", UiKit.Text(journal, "Journal Word", Medium, 543, 283, On, "ui.hud.journal", Art.Palette.kit.text));
            Ref("journalCount", UiKit.Text(journal, "Recipes Found", Small, 626, 283, On, "", Art.Palette.kit.muted, Align.Right));
            Ref("journalHit", Area_(journal, "Journal Area", 519, 265, 112, 25, On));
            var ignite = Area("Ignite", corner);
            Ref("ignite", UiKit.PrimaryButton(ignite, "Ignite Button", 524, 292, 102, 55, On, "ui.hud.ignite", true));
            Ref("ignitePulse", Glow(ignite, "Ignite Glow", 575, 320, 60, On + UiKit.Step));

            Number_("potencyRight", 163); Number_("potencyGap", 4); Number_("nearTarget", 0.75f);
            hud.FindProperty("layout.potencyAnchor").vector2Value = new Vector2(90, 81);
            hud.FindProperty("layout.pulseAlpha").vector2Value = new Vector2(0, 0.25f);
            Whole("noteTopAspects", 130); Whole("noteTop", 99); Whole("noteHead", 18); Whole("noteRow", 12); Whole("notePad", 16);
            Colour("pulseColor", "#ff6a2a"); Colour("tipColor", "#ffcf5a"); Colour("catalystFrame", "#6b4528"); Colour("aspectFrame", "#c8903c");
            Colour("potencyColor", "#f0dcc0"); Colour("metColor", "#ffe27a"); Colour("bumpColor", "#ffffff");
            hud.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---- the hand card --------------------------------------------------------------------------

        static void Card(GameObject root)
        {
            var so = new SerializedObject(root.GetComponent<CardView>());
            T Part<T>(string field) where T : Object => (T)so.FindProperty(field).objectReferenceValue;
            Put(Part<SpriteRenderer>("frame"), root.transform, "Frame/Card Face");
            var lettering = Part<Transform>("lettering"); lettering.name = "Lettering";
            var picture = Part<Transform>("picture"); picture.name = "Picture";
            Part<SpriteRenderer>("glow").name = "Material Glow"; Part<SpriteRenderer>("icon").name = "Material Icon";
            Part<Transform>("stars.root").name = "Rarity Stars";

            // baselines in the mock, from the card's top: the name at 47 (43 and 51 on two lines), the kind at 64 on its plate
            float Local(Label label, int baseline) => CardView.H / 2f - baseline + KitPart.Ascent(label);
            Label Letter(string field, string name, Color colour)
            {
                var label = Part<Label>(field);
                label.name = name; label.kind = FontKind.Body;
                UiKit.Style(label, Small, Align.Centre, colour, false, 3, 0, 0);
                return label;
            }
            var line1 = Letter("line1", "Name", Ink); var line2 = Letter("line2", "Name Second Line", Ink); var kind = Letter("kind", "Kind", Cream);
            line2.transform.localPosition = new Vector3(0, Local(line2, 51), 0);
            kind.transform.localPosition = new Vector3(0, Local(kind, 64), 0);
            so.FindProperty("layout.nameOneLine").floatValue = Local(line1, 47);
            so.FindProperty("layout.nameTwoLines").floatValue = Local(line1, 43);
            so.FindProperty("layout.nameMargin").floatValue = 8;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---- the bench ------------------------------------------------------------------------------

        static void BenchScreen(GameObject root)
        {
            var bench = new SerializedObject(root.GetComponent<BenchView>());
            T Part<T>(string field) where T : Object => (T)bench.FindProperty(field).objectReferenceValue;
            PrefabUtility.RemoveUnusedOverrides(new[] { Part<HudView>("hud").gameObject }, InteractionMode.AutomatedAction);

            for (int i = 0; i < Athanor.Gameplay.Bench.TileCount; i++)
            {
                var tile = Part<TileView>("tiles.Array.data[" + i + "]"); var parts = new SerializedObject(tile);
                foreach (var (field, path) in new[] { ("face", "Stone/Face Light"), ("lid", "Stone/Lid"), ("cross", "Stone/Cross"), ("mark", "Stone/Marker"), ("ring", "Material/Ring"),
                    ("shadow", "Material/Shadow"), ("halo", "Material/Halo"), ("icon", "Material/Material Icon"), ("glowLight", "Material/Material Light") })
                    Put((Component)parts.FindProperty(field).objectReferenceValue, tile.transform, path);
            }
            Put(Part<LinkView>("links"), root.transform, "Tile Links/Known Recipes");
            Put(Part<LinkView>("joins"), root.transform, "Tile Links/Joined Tiles");

            var rack = root.transform.Find("Rack");
            var frame = rack.Find("rack"); if (frame != null) frame.name = "Rack Frame";
            for (int i = 0; i < 12; i++)
            {
                string slot = "slots.Array.data[" + i + "].", well = "Wells/Well " + i + "/";
                Put(Part<SpriteRenderer>(slot + "lit"), rack, well + "Picked"); Put(Part<SpriteRenderer>(slot + "icon"), rack, well + "Material Icon");
            }
            foreach (var old in new[] { "text", "Full Notice" }) { var t = rack.Find(old); if (t != null) Object.DestroyImmediate(t.gameObject); }
            var full = UiKit.Chip(rack, "Full Notice", 320, 240, At, Align.Centre);
            Ref(bench, "rackFull", full); full.gameObject.SetActive(false);
            bench.FindProperty("rackFullFace").colorValue = Px.Hex("#7c1f1f"); bench.FindProperty("rackFullText").colorValue = Px.Hex("#fff4d8");

            Ref(bench, "floatTexts", Group(root.transform, "Effects/Float Texts")); Ref(bench, "flyIns", Group(root.transform, "Effects/Fly-ins"));
            Put(Part<SpriteRenderer>("ghost"), root.transform, "Effects/Dragged Material");
            var tip = new SerializedObject(Part<Tooltip>("tip")); var tipRoot = Part<Tooltip>("tip").transform;
            foreach (var (field, path) in new[] { ("panel", "Frame/Panel"), ("title", "Words/Title"), ("body", "Words/Body"), ("tier", "Rarity/Rarity Word"), ("stars.root", "Rarity/Rarity Stars") })
                Put((Component)tip.FindProperty(field).objectReferenceValue, tipRoot, path);

            // the Overheat marks, one over each tile
            var marks = root.transform.Find("Overheat Marks");
            if (marks != null) Object.DestroyImmediate(marks.gameObject);
            marks = Spawn.Root("Overheat Marks", root.transform);
            marks.SetSiblingIndex(root.transform.Find("Rack").GetSiblingIndex());
            for (int i = 0; i < Athanor.Gameplay.Bench.TileCount; i++)
            {
                var c = Part<TileView>("tiles.Array.data[" + i + "]").centre;
                Ref(bench, "heatMarks.Array.data[" + i + "]", Mark(marks, "Overheat Mark " + i, Mathf.RoundToInt(c.x + Px.W / 2f), Mathf.RoundToInt(Px.H / 2f - c.y)));
            }

            bench.FindProperty("layout.cardY").floatValue = 289; bench.FindProperty("layout.handMaxPitch").floatValue = 75;
            bench.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>The marks of the tile whose centre is x, y: the chances stand beside the material, its fate under it.</summary>
        static OverheatMark Mark(Transform parent, string name, int x, int y)
        {
            const int order = 60;
            var root = Spawn.Root(name, parent);
            root.position = Px.At(x, y);
            var mark = root.gameObject.AddComponent<OverheatMark>(); var so = new SerializedObject(mark);
            var light = Glow(root, "Hot Glow", x, y - 6, 34, order);
            light.color = Px.Hex("#ff6a2a", 0.07f);
            Ref(so, "glow", light);
            var chances = Spawn.Root("Chances", root);
            Label Side(string side, string sprite, int left, string colour)
            {
                var group = Spawn.Root(side, chances);
                Rect(group, "Plate", left, y - 18, 20, 19, "#1a0d08", order + 1); Rect(group, "Plate Edge", left, y - 18, 20, 1, "#ff8a3c", order + 2);
                Icon(group, "Mark", sprite, left + 10, y - 12, order + 3);
                return UiKit.Text(group, "Chance", Small, left + 10, y, order + 5, "", Px.Hex(colour), Align.Centre);
            }
            Ref(so, "surge", Side("Surge", "risk_surge", x - 34, "#ffe0a0")); Ref(so, "blast", Side("Blast", "risk_blast", x + 14, "#ff9a7a"));
            Ref(so, "chances", chances.gameObject);
            Ref(so, "fate", Icon(root, "Fate In A Blast", "risk_lost", x, y + 7, order + 4));
            Ref(so, "lost", Ui("risk_lost")); Ref(so, "returns", Ui("risk_returns"));
            so.FindProperty("pulse").vector3Value = new Vector3(0.07f, 0.04f, 5);
            so.ApplyModifiedPropertiesWithoutUndo();
            light.enabled = false; chances.gameObject.SetActive(false); ((SpriteRenderer)so.FindProperty("fate").objectReferenceValue).enabled = false;
            return mark;
        }

        // ---- helpers --------------------------------------------------------------------------------

        static void Ref(SerializedObject so, string field, Object value)
        {
            var p = so.FindProperty(field);
            if (p == null && field.Contains(".Array."))      // the array was saved shorter than it is now
            {
                string name = field.Substring(0, field.IndexOf(".Array.", StringComparison.Ordinal));
                so.FindProperty(name).arraySize++; p = so.FindProperty(field);
            }
            p.objectReferenceValue = value;
            if (p.objectReferenceValue != value || value == null) throw new InvalidOperationException("HudPrefabTool: cannot set " + field);
        }

        /// <summary>A sprite of Art/UI, by file: new ones need not be in the art library for a prefab to hold them.</summary>
        static Sprite Ui(string name) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/" + name + ".png") ?? throw new InvalidOperationException("no sprite " + name);

        /// <summary>A sprite centred on a point of the art, its edges on whole pixels.</summary>
        static SpriteRenderer Icon(Transform parent, string name, string sprite, float x, float y, int order)
        {
            var r = Spawn.Sprite(parent, "dot", Vector3.zero, order);
            r.name = name; r.sprite = Ui(sprite);
            var size = r.sprite.rect.size;
            r.transform.position = Px.Mid(Mathf.Round(x - size.x / 2), Mathf.Round(y - size.y / 2), size.x, size.y);
            return r;
        }

        static void Rect(Transform parent, string name, int x, int y, int w, int h, string colour, int order) => Spawn.Rect(parent, x, y, w, h, Px.Hex(colour), order).name = name;

        /// <summary>An additive glow that is dark until the view lights it.</summary>
        static SpriteRenderer Glow(Transform parent, string name, int x, int y, int radius, int order)
        {
            var r = Spawn.Glow(parent, Px.At(x, y), radius, Color.clear, order);
            r.name = name; r.sharedMaterial = glow;
            return r;
        }

        static Clickable Area_(Transform parent, string name, int x, int y, int w, int h, int order)
        {
            var t = Spawn.Root(name, parent);
            t.position = Px.Mid(x, y, w, h);
            return Spawn.Click(t.gameObject, new Vector2(w, h), order);
        }

        /// <summary>Moves a piece of a kit part (an anchor of its text) by whole pixels from its edge.</summary>
        static void Offset(KitPart part, int piece, int x, int y)
        {
            var so = new SerializedObject(part);
            foreach (var end in new[] { "fromPx", "toPx" }) so.FindProperty("pieces.Array.data[" + piece + "]." + end).vector2IntValue = new Vector2Int(x, y);
            so.ApplyModifiedPropertiesWithoutUndo();
            part.Layout();
        }

        static Transform Group(Transform parent, string path)
        {
            foreach (var name in path.Split('/')) { var t = parent.Find(name); parent = t != null ? t : Spawn.Root(name, parent); }
            return parent;
        }

        /// <summary>Names the object after the last part of path and puts it in the group the rest names. The groups stand at their parent's origin, so nothing moves.</summary>
        static void Put(Component what, Transform under, string path)
        {
            int cut = path.LastIndexOf('/');
            var group = Group(under, path.Substring(0, cut));
            what.name = path.Substring(cut + 1);
            if (what.transform.parent != group) what.transform.SetParent(group, false);
        }

        /// <summary>No script of the prefab is missing and no field of its views is empty.</summary>
        static void CheckNoHoles(GameObject root)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0) throw new InvalidOperationException("missing script on " + t.name);
            foreach (var view in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (!(view is HudView || view is BenchView || view is CardView || view is TileView || view is OverheatMark)) continue;
                var p = new SerializedObject(view).GetIterator();
                while (p.NextVisible(true))
                    if (p.propertyType == SerializedPropertyType.ObjectReference && p.objectReferenceValue == null) throw new InvalidOperationException(view.name + "." + p.propertyPath + " is empty");
            }
        }
    }
}
