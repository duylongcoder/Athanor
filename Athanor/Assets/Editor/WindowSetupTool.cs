using System.Linq;
using Athanor.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Sets Main.unity up for the window scenes drawn in code: gives the room's mood its dust, puts the glow behind the pane and removes the sprites of the old window effects
    /// (motes, drips, the point) around the window's glow. Finds everything by component; idempotent.
    /// Batch: -executeMethod Athanor.EditorTools.WindowSetupTool.Run
    /// </summary>
    public static class WindowSetupTool
    {
        const string Main = "Assets/Scenes/Main.unity";

        [MenuItem("Athanor/Fix/Set Up Window Scenes")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(Main, OpenSceneMode.Single);
            T One<T>() where T : Component => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).Single();
            One<DepthMood>().dust = One<Dust>();
            EditorUtility.SetDirty(One<DepthMood>());

            var view = new SerializedObject(One<WindowView>());
            var glow = (SpriteRenderer)view.FindProperty("glow").objectReferenceValue;
            glow.name = "Window glow";
            glow.sortingOrder = ((SpriteRenderer)view.FindProperty("pane").objectReferenceValue).sortingOrder - 1;      // on the wall, behind the glass: in front it washes the scene out
            // the old effects lie with the glow under one depth layer, whatever groups are between them
            var old = glow.GetComponentInParent<DepthLayer>(true).GetComponentsInChildren<SpriteRenderer>(true).Where(r => r != glow).ToArray();
            foreach (var r in old)
            {
                var group = r.transform.parent;
                Object.DestroyImmediate(r.gameObject);
                if (group != null && group.childCount == 0 && group.GetComponents<Component>().Length == 1) Object.DestroyImmediate(group.gameObject);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("WindowSetupTool: removed " + old.Length + " old window sprites");
        }
    }
}
