using Athanor.Game;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Select the Tutorial object in Main.unity, pick a step in the Inspector, and the fixed regions it lights are drawn in the Scene view
/// (green: clicks pass, amber: highlight only) with a move handle each. The rect is written to the region's TutorialHole.
/// </summary>
[CustomEditor(typeof(TutorialManager))]
public sealed class TutorialSequenceEditor : Editor
{
    static readonly Color Pass = Color.green, Lit = new Color(1f, 0.7f, 0.2f);
    static int stepIndex;

    TutorialSequence Seq => (TutorialSequence)serializedObject.FindProperty("sequence").objectReferenceValue;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        var seq = Seq;
        if (seq == null || seq.steps.Count == 0) return;
        EditorGUILayout.Space();
        var names = seq.steps.ConvertAll(s => s.id + "  (" + s.textKey + ")").ToArray();
        stepIndex = Mathf.Clamp(EditorGUILayout.Popup("Preview step", stepIndex, names), 0, names.Length - 1);
        if (GUILayout.Button("Select Tutorial.asset")) Selection.activeObject = seq;
        SceneView.RepaintAll();
    }

    /// <summary>Art pixels (top-left origin) to the world centre of the rect.</summary>
    static Vector3 Centre(Rect r) => new Vector3(r.x + r.width / 2f - Px.W / 2f, Px.H / 2f - (r.y + r.height / 2f), 0);

    void OnSceneGUI()
    {
        var seq = Seq;
        if (seq == null || stepIndex >= seq.steps.Count) return;
        var step = seq.steps[stepIndex];
        var manager = (TutorialManager)target;
        foreach (var a in step.areas)
        {
            if (!TutorialRect.IsFixed(a.region)) continue;
            var hole = manager.HoleOf(a.region);
            var so = new SerializedObject(hole);
            var rectProp = so.FindProperty("rect");
            var rect = rectProp.rectValue;
            Handles.color = a.clicksPass ? Pass : Lit;
            var c = Centre(rect);
            Handles.DrawWireCube(c, new Vector3(rect.width, rect.height, 0));
            Handles.Label(c + new Vector3(-rect.width / 2f, rect.height / 2f, 0), step.id + " " + a.region);
            EditorGUI.BeginChangeCheck();
            var moved = Handles.PositionHandle(c, Quaternion.identity);
            if (EditorGUI.EndChangeCheck())
            {
                rect.x = Mathf.Round(moved.x + Px.W / 2f - rect.width / 2f);
                rect.y = Mathf.Round(Px.H / 2f - moved.y - rect.height / 2f);
                rectProp.rectValue = rect; so.ApplyModifiedProperties();
            }
        }
    }
}
