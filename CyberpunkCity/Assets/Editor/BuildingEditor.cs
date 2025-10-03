#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Building))]
public class BuildingEditor : Editor
{
    SerializedProperty segmentCountProp;
    SerializedProperty floorsPerSegmentRangeProp;
    SerializedProperty horizontalOffsetRangeProp;
    SerializedProperty segmentWidthProp;
    SerializedProperty segmentDepthProp;
    SerializedProperty cellSizeProp;
    SerializedProperty buildingScaleProp;

    void OnEnable()
    {
        //grabbing all the serialized fields ([HideInInspector] ones too!)
        segmentCountProp = serializedObject.FindProperty("segmentCount");
        floorsPerSegmentRangeProp = serializedObject.FindProperty("floorsPerSegmentRange");
        horizontalOffsetRangeProp = serializedObject.FindProperty("horizontalOffsetRange");
        segmentWidthProp = serializedObject.FindProperty("segmentWidth");
        segmentDepthProp = serializedObject.FindProperty("segmentDepth");
        cellSizeProp = serializedObject.FindProperty("cellSize");
        buildingScaleProp = serializedObject.FindProperty("buildingScale");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        //drawing all the props
        EditorGUILayout.PropertyField(segmentCountProp);
        EditorGUILayout.PropertyField(floorsPerSegmentRangeProp);
        EditorGUILayout.PropertyField(horizontalOffsetRangeProp);
        EditorGUILayout.PropertyField(segmentWidthProp);
        EditorGUILayout.PropertyField(segmentDepthProp);

        //exposing cellSize & buildingScale even though they were hidden
        EditorGUILayout.PropertyField(cellSizeProp);
        EditorGUILayout.PropertyField(buildingScaleProp);

        serializedObject.ApplyModifiedProperties();

        GUILayout.Space(8);

        //regenerate button
        if (GUILayout.Button("Regenerate This Building"))
        {
            var b = (Building)target;
            b.Generate(0f);
        }
    }
}
#endif
