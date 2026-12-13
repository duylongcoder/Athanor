using System;
using Athanor.Game;
using UnityEditor;
using UnityEngine;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Puts parts of the shared UI kit into a prefab from an Editor tool. Every method takes the parent group, the object's name, its place on the
    /// 640x360 canvas (whole pixels, y down, top-left corner) and its base sorting order, and returns the part's component.
    /// A part uses the orders order .. order + 4; put what stands on it at order + <see cref="Step"/>.
    /// Finish with <see cref="Save"/>, which keeps what was changed on the parts.
    /// </summary>
    public static class UiKit
    {
        /// <summary>Orders to leave between a part and what stands on it.</summary>
        public const int Step = KitPart.Layers;

        /// <summary>Big: screen titles. Medium: names, buttons, dialog text. Small: everything else.</summary>
        public enum TextStyle { Big, Medium, Small }

        static (FontKind kind, int size) FontOf(TextStyle style) =>
            style == TextStyle.Big ? (FontKind.Title, 32) : style == TextStyle.Medium ? (FontKind.Title, 16) : (FontKind.Body, 16);

        // ---------------------------------------------------------------- parts

        /// <summary>A wooden window.</summary>
        public static KitPart WoodPanel(Transform parent, string name, int x, int y, int w, int h, int order) => Place<KitPart>("WoodPanel", parent, name, x, y, w, h, order);

        /// <summary>A sheet of parchment.</summary>
        public static KitPart PaperPanel(Transform parent, string name, int x, int y, int w, int h, int order) => Place<KitPart>("PaperPanel", parent, name, x, y, w, h, order);

        /// <summary>The red button: the one thing to do on a screen. big uses the title size (height 34 or more).</summary>
        public static UiButton PrimaryButton(Transform parent, string name, int x, int y, int w, int h, int order, string key, bool big = false) =>
            Keyed(Place<UiButton>(big ? "PrimaryButtonBig" : "PrimaryButton", parent, name, x, y, w, h, order), b => b.Text, key);

        /// <summary>The wooden button: every other choice.</summary>
        public static UiButton SecondaryButton(Transform parent, string name, int x, int y, int w, int h, int order, string key) =>
            Keyed(Place<UiButton>("SecondaryButton", parent, name, x, y, w, h, order), b => b.Text, key);

        /// <summary>A wooden button with its words on the left and a quiet detail on the right (Detail; empty until set).</summary>
        public static KitRow RowButton(Transform parent, string name, int x, int y, int w, int h, int order, string key) =>
            Keyed(Place<KitRow>("RowButton", parent, name, x, y, w, h, order), r => r.Button.Text, key);

        /// <summary>A tab whose bottom edge stands on a page's top edge. Height 26 in the mock.</summary>
        public static KitTab Tab(Transform parent, string name, int x, int y, int w, int h, int order, string key, bool open = false)
        {
            var tab = Keyed(Place<KitTab>("Tab", parent, name, x, y, w, h, order), t => t.Text, key);
            tab.Open = open;
            return tab;
        }

        /// <summary>A section caption with a rule under it; height 14, the words' baseline is at y + 9. paper: the colours for parchment.</summary>
        public static KitPart Header(Transform parent, string name, int x, int y, int w, int order, string key, bool paper = false) =>
            Keyed(Place<KitPart>(paper ? "PaperHeader" : "Header", parent, name, x, y, w, 14, order), p => p.Text, key);

        /// <summary>A one-pixel rule.</summary>
        public static KitPart Divider(Transform parent, string name, int x, int y, int w, int order, bool paper = false) =>
            Place<KitPart>(paper ? "PaperDivider" : "Divider", parent, name, x, y, w, 1, order);

        /// <summary>A bar in a dark track (potency). It turns gold when full.</summary>
        public static KitGauge Gauge(Transform parent, string name, int x, int y, int w, int h, int order) => Place<KitGauge>("Gauge", parent, name, x, y, w, h, order);

        /// <summary>The two-pixel bar under a line on parchment (goals); KitGauge.Paint gives it its colour.</summary>
        public static KitGauge ThinGauge(Transform parent, string name, int x, int y, int w, int order) => Place<KitGauge>("ThinGauge", parent, name, x, y, w, 2, order);

        /// <summary>A dark square for one icon; empty until KitSlot.Show.</summary>
        public static KitSlot Slot(Transform parent, string name, int x, int y, int size, int order) => Place<KitSlot>("Slot", parent, name, x, y, size, size, order);

        /// <summary>A badge, 14 high and as wide as its words (KitChip.Show). side is the edge x names and that stays in place.</summary>
        public static KitChip Chip(Transform parent, string name, int x, int y, int order, Align side = Align.Left)
        {
            var chip = Place<KitChip>("Chip", parent, name, x, y, 40, 14, order);
            Anchor(chip, side, 40, x, 0);
            return chip;
        }

        /// <summary>A text link. x is the text's edge named by side and baseline its baseline, as in <see cref="Text"/>.</summary>
        public static KitLink Link(Transform parent, string name, int x, int baseline, int order, string key, Align side = Align.Left)
        {
            var link = Keyed(Place<KitLink>("Link", parent, name, x, baseline - 11, 60, 16, order), l => l.Text, key);
            Anchor(link, side, 60, x, 3);
            return link;
        }

        /// <summary>The face of a choice card (126x178 in the mock); fill it with KitCard.Show.</summary>
        public static KitCard CardFace(Transform parent, string name, int x, int y, int w, int h, int order) => Place<KitCard>("CardFace", parent, name, x, y, w, h, order);

        /// <summary>The sealed card, the same size as a face; fill it with KitCardBack.Show.</summary>
        public static KitCardBack CardBack(Transform parent, string name, int x, int y, int w, int h, int order) => Place<KitCardBack>("CardBack", parent, name, x, y, w, h, order);

        /// <summary>Darkens the whole screen under a window and keeps clicks from what is below. Its Clickable is the "click outside".</summary>
        public static SpriteRenderer Shade(Transform parent, string name, float alpha, int order)
        {
            Ready();
            var r = Spawn.Rect(parent, 0, 0, Px.W, Px.H, Px.Hex("#060308", alpha), order);
            r.name = name;
            Spawn.Click(r.gameObject, new Vector2(Px.W, Px.H), order);
            return r;
        }

        // ---------------------------------------------------------------- text

        /// <summary>
        /// A line of text. x is its left edge, centre or right edge (align), baseline the pixel row the letters stand on (the mock's T).
        /// key may be empty for text set at run time. width above 0 wraps, with lineHeight pixels from line to line (0: 12, 16 or 28 by style). shadow: on for wood, off for paper.
        /// </summary>
        public static Label Text(Transform parent, string name, TextStyle style, int x, int baseline, int order, string key, Color color, Align align = Align.Left, bool shadow = true, int width = 0, int lineHeight = 0)
        {
            Ready();
            var label = NewLabel(parent, name, style, align, color, shadow, order, width, lineHeight);
            label.transform.position = Px.At(x, baseline - KitPart.Ascent(label));
            if (!string.IsNullOrEmpty(key)) label.SetKey(key);
            return label;
        }

        internal static Label NewLabel(Transform parent, string name, TextStyle style, Align align, Color color, bool shadow, int order, int width, int lineHeight)
        {
            var (kind, size) = FontOf(style);
            var label = Spawn.Text(parent, "", 0, 0, kind, size, color, order, align, shadow ? Art.Palette.kit.shadow : (Color?)null, width);
            label.name = name;
            label.transform.localPosition = Vector3.zero;
            Style(label, style, align, color, shadow, order, width, lineHeight);
            return label;
        }

        internal static Label NewOrStyled(Transform group, string name, TextStyle style, Align align, Color color, bool shadow, int order, int width, int lineHeight)
        {
            var label = group.GetComponentInChildren<Label>(true);
            if (label == null) return NewLabel(group, name, style, align, color, shadow, order, width, lineHeight);
            Style(label, style, align, color, shadow, order, width, lineHeight);
            return label;
        }

        /// <summary>Gives a label the style's font and size again (after a font change), its colour, order, wrap width and line height.</summary>
        internal static void Style(Label label, TextStyle style, Align align, Color color, bool shadow, int order, int width, int lineHeight)
        {
            (label.kind, label.size) = FontOf(style);
            var font = Fonts.FontFor(label.kind);
            label.main.font = font; if (label.shadow != null) label.shadow.font = font;
            label.SetSize(label.size);
            label.Color = color; label.Order = order;
            if (label.shadow != null) label.shadow.color = Art.Palette.kit.shadow;
            int step = lineHeight > 0 ? lineHeight : style == TextStyle.Small ? 12 : style == TextStyle.Medium ? 16 : 28;
            float own = font.faceInfo.lineHeight * label.main.fontSize / font.faceInfo.pointSize;
            foreach (var t in new[] { label.main, label.shadow })
            {
                if (t == null) continue;
                t.lineSpacing = (step - own) * 100f / t.fontSize;      // TextMeshPro counts it in hundredths of the size
                EditorUtility.SetDirty(t);
            }
            label.ApplyBias();
            EditorUtility.SetDirty(label);
        }

        // ---------------------------------------------------------------- saving

        /// <summary>Saves the prefab being edited, with everything changed on the kit parts in it (text, size, state).</summary>
        public static void Save(GameObject root, string path)
        {
            foreach (var part in root.GetComponentsInChildren<KitPart>(true)) Record(part.gameObject);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }

        static void Record(GameObject part)
        {
            if (!PrefabUtility.IsPartOfPrefabInstance(part)) return;
            foreach (var t in part.GetComponentsInChildren<Transform>(true))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(t.gameObject);
                foreach (var c in t.GetComponents<Component>()) if (c != null) PrefabUtility.RecordPrefabInstancePropertyModifications(c);
            }
        }

        // ---------------------------------------------------------------- helpers

        static void Ready() { if (Art.Lib == null || Art.Palette == null) EditorGlobals.Inject(); }

        static T Place<T>(string prefab, Transform parent, string name, int x, int y, int w, int h, int order) where T : Component
        {
            Ready();
            string path = UiKitBuilder.PrefabDir + "/" + prefab + ".prefab";
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path) ?? throw new Exception("No " + path + ": run UiKitBuilder.Run");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            go.name = name;
            go.transform.position = Px.At(x, y);
            if (parent != null) foreach (var child in go.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = parent.gameObject.layer;
            foreach (var r in go.GetComponentsInChildren<Renderer>(true)) 
                if (r.TryGetComponent<TMPro.TextMeshPro>(out var t)) t.sortingOrder += order; else r.sortingOrder += order;
            if (go.TryGetComponent<Clickable>(out var click)) click.order = order;
            go.GetComponent<KitPart>().Resize(w, h);
            return go.GetComponent<T>();
        }

        static T Keyed<T>(T part, Func<T, Label> label, string key)
        {
            if (!string.IsNullOrEmpty(key)) label(part).SetKey(key);
            return part;
        }

        /// <summary>Moves an auto-wide part so that x is the named edge of its text (pad: from the part's edge to the text), and fits it.</summary>
        static void Anchor(KitPart part, Align side, int width, int x, int pad)
        {
            var fit = part.GetComponent<KitFit>();
            var so = new SerializedObject(fit);
            so.FindProperty("side").enumValueIndex = (int)side;
            so.ApplyModifiedPropertiesWithoutUndo();
            float y = part.transform.position.y;
            int left = side == Align.Left ? x - pad : side == Align.Right ? x + pad - width : x - width / 2;
            part.transform.position = new Vector3(Px.At(left, 0).x, y, 0);
            fit.Fit();
        }
    }
}
