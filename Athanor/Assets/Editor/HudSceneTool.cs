using System.Linq;
using Athanor.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Fits Main.unity to the bench screen HudPrefabTool builds: the tutorial's lit regions that moved, the air of the room (14 motes of one
    /// strength, as the mock), and the overrides the Bench prefab no longer has a target for. Finds everything by component; idempotent.
    /// Batch: -executeMethod Athanor.EditorTools.HudSceneTool.Run
    /// </summary>
    public static class HudSceneTool
    {
        const string Main = "Assets/Scenes/Main.unity";
        static readonly (TutorialRegion region, Rect rect)[] Regions =
        {
            (TutorialRegion.Catalyst, new Rect(472, 26, 156, 26)),
            (TutorialRegion.IgniteButton, new Rect(522, 290, 106, 59)),
            (TutorialRegion.JournalButton, new Rect(519, 265, 112, 25)),
        };

        [MenuItem("Athanor/Fix/Fit Scene To Hud")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(Main, OpenSceneMode.Single);
            T[] All<T>() where T : Component => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();
            foreach (var (region, rect) in Regions)
            {
                var hole = new SerializedObject(All<TutorialHole>().Single(h => h.Region == region));
                hole.FindProperty("rect").rectValue = rect;
                hole.ApplyModifiedPropertiesWithoutUndo();
            }
            var dust = All<Dust>().Single();
            dust.count = 14; dust.alphaBase = 0.67f; dust.alphaSwing = 0;
            EditorUtility.SetDirty(dust);
            PrefabUtility.RemoveUnusedOverrides(new[] { All<BenchView>().Single().gameObject }, InteractionMode.AutomatedAction);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("HudSceneTool: done");
        }
    }
}
