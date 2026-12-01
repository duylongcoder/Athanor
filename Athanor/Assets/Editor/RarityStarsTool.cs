using Athanor.Game;
using UnityEditor;
using UnityEngine;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Gives every stored RarityStars row in the prefabs the slots up to RarityStars.Max (Epic 4, Legendary 5, Mythic 6 stars, owner 2026-11-28).
    /// New slots are copies of slot 0 (same sprite, order, scale) set on the 8 px pitch. Idempotent. Batch: -executeMethod Athanor.EditorTools.RarityStarsTool.Run
    /// </summary>
    public static class RarityStarsTool
    {
        static readonly string[] Prefabs =
        {
            "Assets/Prefabs/Parts/Card.prefab", "Assets/Prefabs/Views/Bench.prefab", "Assets/Prefabs/Views/Journal.prefab", "Assets/Prefabs/Views/CatalystChoice.prefab",
        };
        static readonly Vector2[] Offsets = { new Vector2(-1, 0), new Vector2(1, 0), new Vector2(0, -1), new Vector2(0, 1) };

        [MenuItem("Athanor/Fix/Grow Rarity Stars")]
        public static void Run()
        {
            foreach (var path in Prefabs)
            {
                var root = PrefabUtility.LoadPrefabContents(path);
                int grown = 0;
                try
                {
                    foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
                    {
                        if (mb == null) continue;
                        var so = new SerializedObject(mb);
                        var it = so.GetIterator(); bool any = false;
                        while (it.NextVisible(true))
                        {
                            if (it.propertyType != SerializedPropertyType.Generic || it.isArray) continue;
                            var fill = it.FindPropertyRelative("fill"); var edge = it.FindPropertyRelative("edge"); var rootProp = it.FindPropertyRelative("root");
                            if (fill == null || edge == null || rootProp == null || fill.arraySize >= RarityStars.Max) continue;
                            Grow(fill, edge, (Transform)rootProp.objectReferenceValue); any = true; grown++;
                        }
                        if (any) so.ApplyModifiedPropertiesWithoutUndo();
                    }
                    if (grown > 0) PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
                Debug.Log("RarityStarsTool: " + path + " rows grown " + grown);
            }
        }

        static void Grow(SerializedProperty fill, SerializedProperty edge, Transform row)
        {
            var fill0 = ((SpriteRenderer)fill.GetArrayElementAtIndex(0).objectReferenceValue).gameObject;
            var edge0 = ((SpriteRenderer)edge.GetArrayElementAtIndex(0).objectReferenceValue).gameObject;
            for (int i = fill.arraySize; i < RarityStars.Max; i++)
            {
                var corner = new Vector3(i * RarityStars.Pitch, 0, 0);
                for (int k = 0; k < 4; k++)
                {
                    var e = Object.Instantiate(edge0, row); e.name = "star"; e.transform.localPosition = corner + (Vector3)Offsets[k];
                    edge.InsertArrayElementAtIndex(i * 4 + k); edge.GetArrayElementAtIndex(i * 4 + k).objectReferenceValue = e.GetComponent<SpriteRenderer>();
                }
                var f = Object.Instantiate(fill0, row); f.name = "star"; f.transform.localPosition = corner;
                fill.InsertArrayElementAtIndex(i); fill.GetArrayElementAtIndex(i).objectReferenceValue = f.GetComponent<SpriteRenderer>();
            }
        }
    }
}
