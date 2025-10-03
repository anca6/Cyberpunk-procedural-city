using UnityEngine;

[CreateAssetMenu(fileName = "BuildingType", menuName = "Procedural/Building Type", order = 2)]
public class BuildingType : ScriptableObject
{
    [Header("Prefab Variants")]
    [Tooltip("Different prefab variants for this building type")]
    public GameObject[] prefabVariants;

    [Header("Spawn Settings")]
    [Range(0f, 1f), Tooltip("Chance this building type spawns in any valid cell")]
    public float density = 1f;

    [Header("Scale & Footprint")]
    [Tooltip("Uniform scale multiplier applied to the prefab")]
    public float scale = 1f;
    [Tooltip("Width (X) and depth (Z) in grid cells")]
    public Vector2Int area = Vector2Int.one;
}
