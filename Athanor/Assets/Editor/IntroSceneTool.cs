using System.IO;
using Athanor.Game;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Adds the intro's two frame renderers and its three text-band labels to the Story Cutscene of Main.unity and sets the new
    /// intro numbers (the scene stays the source of truth; this edits it once). Idempotent: stops when the frames exist.
    /// Batch: -executeMethod Athanor.EditorTools.IntroSceneTool.Run
    /// </summary>
    public static class IntroSceneTool
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        // world y (art px from the canvas centre, y up) of the first band line's top: the band is the lower 120 px, y -60 .. -180
        const float BandTop = -72, Pitch = 22, BandWidth = 600;

        [MenuItem("Athanor/Cutscene/Add Intro Frames")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var story = Object.FindFirstObjectByType<SimpleCutscene>(FindObjectsInactive.Include);
            var so = new SerializedObject(story);
            var report = new StringWriter();
            var root = (Transform)so.FindProperty("root").objectReferenceValue;
            var shade = (SpriteRenderer)so.FindProperty("shade").objectReferenceValue;
            var lines = so.FindProperty("lines");
            report.WriteLine("shade order " + shade.sortingOrder);
            for (int i = 0; i < 3; i++) report.WriteLine("line " + i + " order " + ((Label)lines.GetArrayElementAtIndex(i).objectReferenceValue).main.sortingOrder);
            if (so.FindProperty("frames").GetArrayElementAtIndex(0).objectReferenceValue == null)
            {
                for (int i = 0; i < 2; i++)
                {
                    var f = Object.Instantiate(shade.gameObject, root);
                    f.name = "intro frame " + (i + 1);
                    f.transform.localScale = Vector3.one; f.transform.localPosition = new Vector3(0, -300, 0);
                    var sr = f.GetComponent<SpriteRenderer>();
                    sr.sprite = null; sr.color = Color.white; sr.sortingOrder = shade.sortingOrder + 1; sr.enabled = false;
                    so.FindProperty("frames").GetArrayElementAtIndex(i).objectReferenceValue = sr;
                }
                for (int i = 0; i < 3; i++)
                {
                    var src = (Label)lines.GetArrayElementAtIndex(i).objectReferenceValue;
                    var copy = Object.Instantiate(src.gameObject, root);
                    copy.name = "band text " + (i + 1);
                    copy.transform.localPosition = new Vector3(0, BandTop - i * Pitch, 0);
                    var label = copy.GetComponent<Label>();
                    foreach (var t in new[] { label.main, label.shadow })
                    {
                        if (t == null) continue;
                        t.textWrappingMode = TextWrappingModes.Normal;
                        t.horizontalAlignment = HorizontalAlignmentOptions.Center;
                        var rt = t.rectTransform; rt.sizeDelta = new Vector2(BandWidth, rt.sizeDelta.y);
                    }
                    so.FindProperty("bandLines").GetArrayElementAtIndex(i).objectReferenceValue = label;
                }
            }
            var page = so.FindProperty("introPage");
            page.FindPropertyRelative("slide").floatValue = 0.7f;
            page.FindPropertyRelative("restY").floatValue = 120;
            page.FindPropertyRelative("fromY").floatValue = 480;
            page.FindPropertyRelative("exitY").floatValue = -240;
            page.FindPropertyRelative("lastHold").floatValue = 2.4f;
            ColorUtility.TryParseHtmlString("#0b0a12", out var back);
            page.FindPropertyRelative("backdrop").colorValue = back;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.WriteAllText("/private/tmp/claude-501/-Users-bunker-Desktop-New-Folder/05a02df8-79a7-4702-b499-90b9a93b5b8e/scratchpad/intro-tool.txt", report.ToString());
        }
    }
}
