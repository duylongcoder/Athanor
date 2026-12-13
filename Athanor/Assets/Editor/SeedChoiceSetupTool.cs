using System.Linq;
using Athanor.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Puts SeedChoice.prefab under Screens in Main.unity, switched off like the other screens, and hands it to the GameManager. Idempotent.
    /// Batch: -executeMethod Athanor.EditorTools.SeedChoiceSetupTool.Run
    /// </summary>
    public static class SeedChoiceSetupTool
    {
        [MenuItem("Athanor/Fix/Set Up Seed Choice")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);
            var roots = scene.GetRootGameObjects();
            var game = new SerializedObject(roots.SelectMany(g => g.GetComponentsInChildren<GameManager>(true)).Single());
            var view = roots.SelectMany(g => g.GetComponentsInChildren<SeedChoiceView>(true)).SingleOrDefault();
            if (view == null)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Views/SeedChoice.prefab");
                var beside = ((Component)game.FindProperty("choice").objectReferenceValue).transform;
                view = ((GameObject)PrefabUtility.InstantiatePrefab(prefab, beside.parent)).GetComponent<SeedChoiceView>();
                view.transform.SetSiblingIndex(beside.GetSiblingIndex() + 1);
            }
            view.gameObject.SetActive(false);
            game.FindProperty("seedChoice").objectReferenceValue = view;
            game.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("SeedChoiceSetupTool: " + view.transform.parent?.name + "/" + view.name + " set on the GameManager");
        }
    }
}
