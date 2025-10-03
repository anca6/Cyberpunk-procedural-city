#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Demo;

[CustomEditor(typeof(BuildingGenerator))]
public class BuildingGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        BuildingGenerator gen = (BuildingGenerator)target;

        GUILayout.Space(8);

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Generate Roads", GUILayout.Width(160)))
        {
            if (!Application.isPlaying)
                if(gen.Root.GetComponent<RoadGenerator>() != null) gen.Root.GetComponent<RoadGenerator>().Generate();
            else
                Debug.LogWarning("Roads auto-generate in Play mode.");
        }

        if (GUILayout.Button("Generate Buildings", GUILayout.Width(160)))
        {
            gen.Generate();
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUILayout.Space(2);

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        if (GUILayout.Button("Delete All", GUILayout.Width(160)))
        {
            //delete buildings
            gen.DeleteGenerated();

            //also delete roads on the same root object
            var roadGen = gen.Root.GetComponent<RoadGenerator>();
            if (roadGen != null)
                roadGen.DeleteGenerated();
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUILayout.Space(8);

        //drawing the default inspector
        DrawDefaultInspector();
    }
}
#endif
