using UnityEngine;

[CreateAssetMenu(fileName = "DistrictType", menuName = "Procedural/District Type", order = 1)]
[System.Serializable]
public class DistrictType: ScriptableObject
{
    [Header("Building Segments")]
    [Tooltip("How many segments (chunks) in each building")]
    public IntRange segmentsRange = new IntRange(1, 1);

    [Header("Floor Dimensions")]
    [Tooltip("Number of floors per segment")]
    public IntRange floorHeightRange = new IntRange(1, 1);
    [Tooltip("Width (and depth) of each segment in cells")]
    public IntRange floorWidthRange = new IntRange(1, 1);

    [Header("Offsets & Density")]
    [Tooltip("Horizontal offset of each segment")]
    public Vector2 horizontalOffsetRange = Vector2.zero;
    [Range(0f, 1f)]
    [Tooltip("Chance a cell actually spawns a building")]
    public float density = 1f;

    [Header("Facade & Roof Prefabs")]
    [Tooltip("Per-district wall styles")]
    public GameObject[] wallPrefabs;

    [Tooltip("Per-district floor prefab")]
    public GameObject floorPrefab;

    [Tooltip("Per-district ceiling prefab")]
    public GameObject ceilingPrefab;

    [Header("Future: Wall Styles")]
    public GameObject[] billboardPrefabs;
    [Tooltip("Chance a building will spawn with a billboard on it")]
    [Range(0f, 1f)]
    public float billboardChance = 1f;

    public GameObject[] antennaPrefabs;
    [Tooltip("Chance a building will spawn with a billboard on it")]
    [Range(0f, 1f)]
    public float antennaChance = 1f;

}

/// <summary>
/// Helper method
/// </summary>
[System.Serializable]
public struct IntRange
{
    public int min, max;
    public IntRange(int min, int max) { this.min = min; this.max = max; }
    public int GetRandom() => Random.Range(min, max + 1);
}
