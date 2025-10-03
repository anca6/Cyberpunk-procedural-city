using UnityEngine;

/// <summary>
/// Defines a 2D grid over a ground plane for road and buildings placement
/// </summary>
[ExecuteAlways]

public class Grid : MonoBehaviour
{
    [SerializeField] public Renderer groundPlane;

    [Header("Cell Settings")]
    [Tooltip("World-space size of one cell.")]
    public float cellSize = 1f;

    [Header("Debug")]
    [Tooltip("Draw grid gizmos in the Scene view.")]
    [SerializeField] private bool drawGizmos = false;

    [HideInInspector] public int cols;
    [HideInInspector] public int rows;
    [HideInInspector] public Vector3 origin;

    /// <summary>
    /// Changes columns, rows and origin whenever the ground plane or cell size is changed
    /// </summary>
    void OnValidate()
    {
        if (groundPlane == null || cellSize <= 0f) return;

        var b = groundPlane.bounds;
        cols = Mathf.Max(1, Mathf.FloorToInt(b.size.x / cellSize));
        rows = Mathf.Max(1, Mathf.FloorToInt(b.size.z / cellSize));
        origin = new Vector3(b.min.x, b.center.y, b.min.z);
    }

    /// <summary>
    /// Draws the grid lines in the scene view on drawGizmos = true
    /// </summary>
    private void OnDrawGizmos()
    {
        if (!drawGizmos || groundPlane == null) return;
        Gizmos.color = Color.green;
        //horizontal lines
        for (int r = 0; r <= rows; r++)
        {
            Vector3 start = origin + Vector3.forward * r * cellSize;
            Vector3 end = start + Vector3.right * cols * cellSize;
            Gizmos.DrawLine(start, end);
        }
        //vertical lines
        for (int c = 0; c <= cols; c++)
        {
            Vector3 start = origin + Vector3.right * c * cellSize;
            Vector3 end = start + Vector3.forward * rows * cellSize;
            Gizmos.DrawLine(start, end);
        }
    }
}