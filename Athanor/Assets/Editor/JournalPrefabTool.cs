using Athanor.Game;
using UnityEditor;
using UnityEngine;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Builds the Journal's title band and page buttons in Journal.prefab (the prefab stays the source of truth; this only edits it, once).
    /// The band title copies the "Close" label's look, the starter sub-title and the two page buttons copy the page label; the old
    /// page-label click goes. Idempotent: it stops when the view already has its buttons. Batch: -executeMethod Athanor.EditorTools.JournalPrefabTool.Run
    /// </summary>
    public static class JournalPrefabTool
    {
        const string Path = "Assets/Prefabs/Views/Journal.prefab";

        // Local positions under the book (art px from the canvas centre, y up): the title band over the grid, the sub-title between
        // the page row and the first grid row, the page buttons either side of the page label (at -131, 122).
        static readonly Vector3 BandAt = new Vector3(-131, 138, 0), StarterAt = new Vector3(-131, 111, 0), PrevAt = new Vector3(-192, 122, 0), NextAt = new Vector3(-70, 122, 0);

        /// <summary>
        /// Second pass: the starter sub-title is the grid's own "MATERIALS" header (it reads "STARTERS" over the starters), so the extra
        /// copy goes, and the band title sits a little higher to clear the page row.
        /// </summary>
        [MenuItem("Athanor/Journal/Rewire Group Label")]
        public static void Rewire()
        {
            var root = PrefabUtility.LoadPrefabContents(Path);
            try
            {
                var so = new SerializedObject(root.GetComponent<JournalView>());
                var extra = root.transform.Find("bandStarter") ?? FindDeep(root.transform, "bandStarter");
                if (extra != null) Object.DestroyImmediate(extra.gameObject);
                foreach (var l in root.GetComponentsInChildren<Label>(true))
                    if (new SerializedObject(l).FindProperty("key").stringValue == "ui.journal.materials") so.FindProperty("groupLabel").objectReferenceValue = l;
                FindDeep(root.transform, "bandTitle").localPosition = new Vector3(-131, 122, 0);
                FindDeep(root.transform, "prev").localPosition = new Vector3(-250, 121, 0);     // clear of the longer Vietnamese "NGUYÊN LIỆU" header
                FindDeep(root.transform, "next").localPosition = new Vector3(-14, 121, 0);
                var band = FindDeep(root.transform, "bandTitle").GetComponent<Label>();     // dark ink on parchment: the black drop shadow only muddies it
                band.main.horizontalAlignment = TMPro.HorizontalAlignmentOptions.Center; band.main.rectTransform.pivot = new Vector2(0.5f, 1); EditorUtility.SetDirty(band.main);   // the Close label it was copied from is right-aligned
                var bandSo = new SerializedObject(band);
                bandSo.FindProperty("key").stringValue = ""; bandSo.FindProperty("kind").enumValueIndex = (int)FontKind.Tiny; bandSo.FindProperty("size").intValue = 16; bandSo.ApplyModifiedPropertiesWithoutUndo();     // Run() forgot to apply the key it set on the copies
                foreach (var n in new[] { "prev", "next" })
                {
                    var ls = new SerializedObject(FindDeep(root.transform, n).GetComponent<Label>());
                    ls.FindProperty("key").stringValue = "ui.journal." + n; ls.ApplyModifiedPropertiesWithoutUndo();
                }
                var shadow = bandSo.FindProperty("shadow").objectReferenceValue as Component;
                if (shadow != null) { bandSo.FindProperty("shadow").objectReferenceValue = null; bandSo.ApplyModifiedPropertiesWithoutUndo(); Object.DestroyImmediate(shadow.gameObject); }
                // two rows over the grid: small meta row (header, page n of N, counter) at art y ~50, then the pager row (Prev, band title, Next) at ~63
                foreach (var (n, x) in new[] { ("groupLabel", -267f), ("pageLabel", -131f), ("materialsCount", 1f) })
                    ((Label)so.FindProperty(n).objectReferenceValue).transform.localPosition = new Vector3(x, 133, 0);
                foreach (var n in new[] { "prevClick", "nextClick" })
                {
                    var c = (Clickable)so.FindProperty(n).objectReferenceValue;
                    c.size = new Vector2(34, 14); c.offset = new Vector2(0, -4);
                    EditorUtility.SetDirty(c);
                }
                // the red button of tools/art/ui.mjs (painter.mjs: red 0-3), and its grey "off" state
                Color[] on = { Hex("#3b0d1e"), Hex("#7a1626"), Hex("#c22b2b"), Hex("#ee6a3c") }, off = { Hex("#1c1a26"), Hex("#3a3646"), Hex("#514c5c"), Hex("#6e6878") };
                var lay = so.FindProperty("layout");
                SetColors(lay.FindPropertyRelative("btnOn"), on); SetColors(lay.FindPropertyRelative("btnOff"), off);
                lay.FindPropertyRelative("bandSize").intValue = 16; lay.FindPropertyRelative("bandSizeVi").intValue = 12;                    // Tiny doubles in Vietnamese (Crux): 12 reads as 24
                lay.FindPropertyRelative("btnText").colorValue = Hex("#ffe48a");       // 4.55 : 1 on the red body
                lay.FindPropertyRelative("btnTextOff").colorValue = Hex("#8a8498");    // 2.30 : 1 on the grey body: readable, plainly off
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, Path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

        static void SetColors(SerializedProperty array, Color[] colors)
        {
            array.arraySize = colors.Length;
            for (int i = 0; i < colors.Length; i++) array.GetArrayElementAtIndex(i).colorValue = colors[i];
        }

        static Transform FindDeep(Transform t, string name)
        {
            foreach (var c in t.GetComponentsInChildren<Transform>(true)) if (c.name == name) return c;
            return null;
        }

        /// <summary>
        /// Task 5b: the Seeds / Back button in the top bar (a copy of the Next button: label, 64 x 14 click box), between the reactions count and Close.
        /// The view hides it until a seed is planted. Idempotent. Batch: -executeMethod Athanor.EditorTools.JournalPrefabTool.AddSeedsButton
        /// </summary>
        [MenuItem("Athanor/Journal/Add Seeds Button")]
        public static void AddSeedsButton()
        {
            var root = PrefabUtility.LoadPrefabContents(Path);
            try
            {
                var so = new SerializedObject(root.GetComponent<JournalView>());
                if (so.FindProperty("seeds").objectReferenceValue != null) { Debug.Log("JournalPrefabTool: seeds button already there"); return; }
                var next = (Label)so.FindProperty("next").objectReferenceValue;
                var go = Object.Instantiate(next.gameObject, next.transform.parent);
                go.name = "seeds"; go.transform.localPosition = new Vector3(190, 155, 0);      // text centre art (510, 29): the top bar's line, clear of "N OF 84 REACTIONS FOUND" and Close
                var key = new SerializedObject(go.GetComponent<Label>()); key.FindProperty("key").stringValue = "ui.journal.seeds"; key.ApplyModifiedPropertiesWithoutUndo();
                var c = go.GetComponent<Clickable>(); c.size = new Vector2(64, 14); c.offset = new Vector2(0, -4); EditorUtility.SetDirty(c);
                so.FindProperty("seeds").objectReferenceValue = go.GetComponent<Label>();
                so.FindProperty("seedsClick").objectReferenceValue = c;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, Path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        [MenuItem("Athanor/Journal/Build Band And Page Buttons")]
        public static void Run()
        {
            var root = PrefabUtility.LoadPrefabContents(Path);
            try
            {
                var view = root.GetComponent<JournalView>();
                var so = new SerializedObject(view);
                if (so.FindProperty("prev").objectReferenceValue != null) { Debug.Log("JournalPrefabTool: already built"); return; }
                var page = (Label)so.FindProperty("pageLabel").objectReferenceValue;
                var oldClick = page.GetComponent<Clickable>();
                var close = ((Clickable)so.FindProperty("closeClick").objectReferenceValue).GetComponent<Label>();
                var parent = page.transform.parent;
                if (oldClick != null) Object.DestroyImmediate(oldClick);

                Label Copy(Label from, string name, Vector3 at, string key)
                {
                    var go = Object.Instantiate(from.gameObject, parent);
                    go.name = name; go.transform.localPosition = at;
                    var c = go.GetComponent<Clickable>(); if (c != null) Object.DestroyImmediate(c);
                    var label = go.GetComponent<Label>();
                    var ks = new SerializedObject(label); ks.FindProperty("key").stringValue = key; ks.ApplyModifiedPropertiesWithoutUndo();
                    return label;
                }
                Clickable Button(Label on)
                {
                    var c = on.gameObject.AddComponent<Clickable>();
                    c.size = new Vector2(36, 12); c.offset = new Vector2(0, -4); c.order = 443;
                    return c;
                }

                var band = Copy(close, "bandTitle", BandAt, "");
                var starter = Copy(page, "bandStarter", StarterAt, "");
                var prev = Copy(page, "prev", PrevAt, "ui.journal.prev");
                var next = Copy(page, "next", NextAt, "ui.journal.next");
                so.FindProperty("bandTitle").objectReferenceValue = band;
                so.FindProperty("bandStarter").objectReferenceValue = starter;
                so.FindProperty("prev").objectReferenceValue = prev;
                so.FindProperty("next").objectReferenceValue = next;
                so.FindProperty("prevClick").objectReferenceValue = Button(prev);
                so.FindProperty("nextClick").objectReferenceValue = Button(next);
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, Path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
    }
}
