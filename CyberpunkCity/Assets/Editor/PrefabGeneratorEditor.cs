#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PrefabBuildingGenerator))]
public class PrefabGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var gen = (PrefabBuildingGenerator)target;

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();


        GUILayout.BeginVertical();

        if (GUILayout.Button("Delete All", GUILayout.Width(160)))
        {
            // delete previously spawned buildings
            gen.DeleteGenerated();

            // also delete roads on the same root
            var roadGen = gen.Root.GetComponent<RoadGenerator>();
            if (roadGen != null)
                roadGen.DeleteGenerated();
        }

        if (GUILayout.Button("Generate Roads", GUILayout.Width(160)))
        {
            var roadGen = gen.Root.GetComponent<RoadGenerator>();
            if (roadGen == null)
            {
                Debug.LogWarning("No RoadGenerator found on root.");
            }
            else if (!Application.isPlaying)
            {
                roadGen.Generate();
            }
            else
            {
                Debug.LogWarning("Roads auto-generate in Play mode.");
            }
        }

        if (GUILayout.Button("Generate Buildings", GUILayout.Width(160)))
        {
            gen.Generate();
        }
        GUILayout.EndVertical();

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        //drawing the default inspector
        GUILayout.Space(8);
        DrawDefaultInspector();


    }
}
#endif
