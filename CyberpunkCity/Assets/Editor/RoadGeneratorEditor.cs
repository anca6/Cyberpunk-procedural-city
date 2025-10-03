#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Demo;

[CustomEditor(typeof(RoadGenerator))]
public class RoadGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        RoadGenerator gen = (RoadGenerator)target;

        GUILayout.Space(8);

        //center the buttons
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Generate Roads", GUILayout.Width(160)))
        {
            gen.Generate();
        }

        if (GUILayout.Button("Delete All Roads", GUILayout.Width(160)))
        {
            gen.DeleteGenerated();
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUILayout.Space(8);

        //drawing the default inspector
        DrawDefaultInspector();


    }
}
#endif
