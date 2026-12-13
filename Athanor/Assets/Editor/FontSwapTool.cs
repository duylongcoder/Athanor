using System.Collections.Generic;
using System.Linq;
using Athanor.Game;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Gives every Label stored in the prefabs and in Main.unity the font, size and bias of its kind (<see cref="Fonts"/>), then applies <see cref="Fits"/>. Labels are
    /// found by component, so it does not matter how the hierarchy is grouped. A text without a Label stops it: nothing says which font it
    /// wants. Idempotent: only what differs is written. Batch: -executeMethod Athanor.EditorTools.FontSwapTool.Run
    /// </summary>
    public static class FontSwapTool
    {
        const string ScenePath = "Assets/Scenes/Main.unity";

        /// <summary>
        /// What the taller Vietnamese marks and the wider words needed: a number in a view, or (Label) a label's height, width or line
        /// spacing. Written only while it still holds the old value, so a later redesign of the view is left alone.
        /// </summary>
        static readonly (System.Type view, string path, string property, float from, float to)[] Fits =
        {
            (typeof(HudView), "depth", "m_LocalPosition.y", 171, 168),              // the marks stay inside the panel
            (typeof(HudView), "igniteText", "m_LocalPosition.y", -126, -133),       // centred on the button's face
            (typeof(HudView), "trials", "m_LocalPosition.y", 132, 127),             // clear of the sockets above
            (typeof(HudView), "redraws", "m_LocalPosition.y", 132, 127),
            (typeof(EventView), "rows.Array.data[0].summary", "m_LocalPosition.y", -13, -16),      // clear of the button above
            (typeof(EventView), "rows.Array.data[1].summary", "m_LocalPosition.y", -13, -16),
            (typeof(EventView), "rows.Array.data[2].summary", "m_LocalPosition.y", -13, -16),
            (typeof(EventView), "text", "m_lineSpacing", -30, 0),
            (typeof(EventView), "outcome", "m_lineSpacing", -30, 0),
            (typeof(CatalystChoiceView), "cards.Array.data[0].text", "m_lineSpacing", -30, 0),
            (typeof(CatalystChoiceView), "cards.Array.data[1].text", "m_lineSpacing", -30, 0),
            (typeof(CatalystChoiceView), "cards.Array.data[2].text", "m_lineSpacing", -30, 0),
            (typeof(TitleView), "resetLabel", "m_LocalPosition.y", -29, -31),         // the same place as resetY
            (typeof(TitleView), "layout.resetY", null, 144, 146),                   // clear of the divider
            (typeof(TitleView), "layout.progressYVi", null, 332, 334),              // Vietnamese sits where English does
            (typeof(TitleView), "layout.creditYVi", null, 346, 348),
            (typeof(Tooltip), "size.width", null, 176, 204),                        // "Borrowed Hourglass (Uncommon)" on one line
            (typeof(Tooltip), "body", "m_SizeDelta.x", 162, 190),
            (typeof(Tooltip), "layout.tightSpacing", null, -30, -10),               // three lines at 11 px
        };

        [MenuItem("Athanor/Fix/Swap Fonts")]
        public static void Run()
        {
            EditorGlobals.Inject();
            // Parts first: the views nest them and should inherit their labels, not override them
            foreach (var path in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p.Contains("/Parts/") ? 0 : 1).ThenBy(p => p))
            {
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    int changed = Swap(new[] { root }, path);
                    if (changed > 0) PrefabUtility.SaveAsPrefabAsset(root, path);
                    Debug.Log("[FontSwapTool] " + path + ": " + changed + " changes");
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            int inScene = Swap(scene.GetRootGameObjects(), ScenePath);
            if (inScene > 0) { EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); }
            Debug.Log("[FontSwapTool] " + ScenePath + ": " + inScene + " changes");
        }

        static int Swap(IEnumerable<GameObject> roots, string where)
        {
            var labels = roots.SelectMany(r => r.GetComponentsInChildren<Label>(true)).ToList();
            var owned = new HashSet<TMP_Text>(labels.SelectMany(l => new TMP_Text[] { l.main, l.shadow }).Where(t => t != null));
            var loose = roots.SelectMany(r => r.GetComponentsInChildren<TMP_Text>(true)).Where(t => !owned.Contains(t)).Select(t => t.name).ToList();
            if (loose.Count > 0) throw new System.InvalidOperationException(where + ": texts without a Label: " + string.Join(", ", loose));

            int changed = 0;
            foreach (var label in labels)
            {
                var font = Fonts.FontFor(label.kind); int points = Fonts.SizeFor(label.kind, label.size);
                var parts = new[] { label.main, label.shadow }.Where(t => t != null).ToList();
                var before = parts.Select(t => t.rectTransform.anchoredPosition).ToList();
                label.ApplyBias();
                bool moved = !before.SequenceEqual(parts.Select(t => t.rectTransform.anchoredPosition));
                if (!moved && parts.All(t => t.font == font && t.fontSharedMaterial == font.material && t.fontSize == points)) continue;
                foreach (var t in parts)
                {
                    t.font = font; t.fontSharedMaterial = font.material; t.fontSize = points;
                    // the atlas is also on the renderer; records the change where the label sits in a nested prefab
                    t.GetComponent<MeshRenderer>().sharedMaterial = font.material;
                    foreach (var o in new Object[] { t, t.transform, t.GetComponent<MeshRenderer>() }) { EditorUtility.SetDirty(o); PrefabUtility.RecordPrefabInstancePropertyModifications(o); }
                }
                changed++;
            }
            foreach (var view in roots.SelectMany(r => r.GetComponentsInChildren<MonoBehaviour>(true)))
                foreach (var fit in Fits)
                    if (view != null && view.GetType() == fit.view) changed += Fit(view, fit.path, fit.property, fit.from, fit.to);
            return changed;
        }

        static int Fit(MonoBehaviour view, string path, string property, float from, float to)
        {
            var so = new SerializedObject(view);
            if (property == null) return Set(so, path, from, to);
            var label = (Label)so.FindProperty(path).objectReferenceValue;
            if (property == "m_LocalPosition.y") return Set(new SerializedObject(label.transform), property, from, to);
            return new[] { label.main, label.shadow }.Where(t => t != null)
                .Sum(t => Set(new SerializedObject(property == "m_lineSpacing" ? t : (Object)t.rectTransform), property, from, to));
        }

        static int Set(SerializedObject so, string path, float from, float to)
        {
            var p = so.FindProperty(path);
            bool whole = p.propertyType == SerializedPropertyType.Integer;
            if ((whole ? p.intValue : p.floatValue) != from) return 0;
            if (whole) p.intValue = (int)to; else p.floatValue = to;
            so.ApplyModifiedPropertiesWithoutUndo();
            return 1;
        }
    }
}
