using UnityEngine;

public class FacadeParameters : MonoBehaviour
{
    [Header("Segment Planes")]
    public GameObject floorPrefab;
    public GameObject ceilingPrefab;

    [Header("Wall Styles & Patterns")]
    public GameObject[] wallStyle;
	public int[] wallPattern;
    public int[] regularPattern = { 0, 1, 0, 1 };
}
