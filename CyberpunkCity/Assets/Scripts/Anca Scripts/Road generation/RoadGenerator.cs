using Demo;
using UnityEngine;

/// <summary>
/// Procedurally spawns roads from a grid
/// </summary>
public class RoadGenerator : Shape
{
    [Header("Road Layout")]
    [Tooltip("Rows between each main horizontal street")]
    [SerializeField] private int rowSpacing = 3;
    [Tooltip("0–1 chance to spawn a vertical branch on each main cell")]
    [SerializeField, Range(0f, 1f)] private float verticalChance = 0.2f;
    [Tooltip("Enforce an n×n empty margin around each branch seed")]
    [SerializeField] private int minBlockMargin = 2;

    [Header("Road Prefab")]
    [Tooltip("Drag your 1×1 road segment prefab here")]
    [SerializeField] private GameObject roadPrefab;

    //internal 2D road map (0 = empty, 1 = road)
    private int[,] map;

    //read-only accessor so you can do: var roads = Root.GetComponent<RoadGenerator>().Map;
    public int[,] Map => map;

    //reference the Grid component
    private Grid grid;

    /// <summary>
    /// Called by the Shape base class to generate roads
    /// </summary>
    protected override void Execute()
    {
        //making sure we have a Grid on this same GameObject
        grid = GetComponent<Grid>();
        if (grid == null)
        {
            Debug.LogError("RoadGenerator needs a Grid component on the same object");
            return;
        }

        //creating a fresh map
        map = new int[grid.rows, grid.cols];

        CreateHorizontalStreets();
        CreateVerticalStreets();

        if (roadPrefab == null)
        {
            Debug.LogWarning("No roadPrefab assigned, skipping instantiation.");
            return;
        }
        SpawnStreetSegments();
    }

    /// <summary>
    /// Creates primary horixontal streets with rowSpacing spacing and enforces at least a minBlockMargin between rows
    /// </summary>
    private void CreateHorizontalStreets()
    {
        int last = -minBlockMargin - 1;
        for (int row = 0; row < grid.rows; row += rowSpacing)
        {
            if (row - last < minBlockMargin) continue;
            for (int col = 0; col < grid.cols; col++)
                map[row, col] = 1;
            last = row;
        }
    }

    /// <summary>
    /// Adds vertical streets randomly - guaranteed upward & downward street per segment
    /// </summary>
    private void CreateVerticalStreets()
    {
        for (int row = 0; row < grid.rows; row += rowSpacing)
        {
            bool branchedUp = false, branchedDown = false;

            //random attempts
            for (int col = 0; col < grid.cols; col++)
            {
                //if the random value is smaller than the set spawn chance - ignore
                if (RandomFloat() > verticalChance) continue;
                if (HasNearby(row, col)) continue;

                bool goUp = RandomFloat() < .5f;
                int dest = row + (goUp ? +rowSpacing : -rowSpacing);
                if (TryVertical(row, col, dest))
                    if (goUp) branchedUp = true; else branchedDown = true;
            }

            //forcing at least one up branch
            if (!branchedUp && row + rowSpacing < grid.rows)
                ForceVertical(row, +rowSpacing, ref branchedUp);

            //forcing at least one down branch
            if (!branchedDown && row - rowSpacing >= 0)
                ForceVertical(row, -rowSpacing, ref branchedDown);
        }
    }

    /// <summary>
    /// Checks for any road within the minBlockMargin cells
    /// </summary>
    private bool HasNearby(int row, int col)
    {
        // Scan every neighbor offset in the square [-minBlockMargin … +minBlockMargin]
        for (int rowOffset = -minBlockMargin; rowOffset <= minBlockMargin; rowOffset++)
        {
            if (rowOffset == 0) continue;         // skip the center cell itself
            int neighborRow = row + rowOffset;
            if (neighborRow < 0 || neighborRow >= grid.rows)
                continue;

            for (int colOffset = -minBlockMargin; colOffset <= minBlockMargin; colOffset++)
            {
                int neighborCol = col + colOffset;
                if (neighborCol < 0 || neighborCol >= grid.cols)
                    continue;
                if (map[neighborRow, neighborCol] == 1)
                    return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Tries every column to create a single vertical street
    /// </summary>
    private void ForceVertical(int startRow, int endRow, ref bool branched)
    {
        for (int col = 0; col < grid.cols; col++)
        {
            if (!HasNearby(startRow, col) && TryVertical(startRow, col, startRow + endRow))
            {
                branched = true;
                break;
            }
        }
    }

    /// <summary>
    /// Checks if there's no neighbour street to it's left/right and returns true if a vertical street can be created here
    /// </summary>
    private bool TryVertical(int startRow, int col, int endRow)
    {
        if (endRow < 0 || endRow >= grid.rows || endRow == startRow) return false;
        int step = (endRow > startRow) ? +1 : -1;

        //side-collision guard
        for (int row = startRow + step; row != endRow + step; row += step)
        {
            if (row == endRow) continue;
            if ((col > 0 && map[row, col - 1] == 1) ||
                (col < grid.cols - 1 && map[row, col + 1] == 1))
                return false;
        }

        //creating the street
        for (int row = startRow + step; row != endRow + step; row += step)
            map[row, col] = 1;

        return true;
    }

    /// <summary>
    /// Instantiate a roadPrefab at every map[r,c]==1 cell, oriented horizontally or vertically based on neighbors
    /// </summary>
    private void SpawnStreetSegments()
    {
        Vector3 origin = grid.origin;

        for (int row = 0; row < grid.rows; row++)
        {
            for (int col = 0; col < grid.cols; col++)
            {
                if (map[row, col] != 1) continue;

                //detecting the direction of the road
                bool left = col > 0 && map[row, col - 1] == 1;
                bool right = col < grid.cols - 1 && map[row, col + 1] == 1;
                bool up = row < grid.rows - 1 && map[row + 1, col] == 1;
                bool down = row > 0 && map[row - 1, col] == 1;

                //choosing rotation
                Quaternion rotation = (left || right)
                    ? Quaternion.Euler(0, 90, 0)
                    : Quaternion.identity;

                //world position of this cell
                Vector3 worldPos = origin + new Vector3(col * grid.cellSize + grid.cellSize / 2, 0.1f, row * grid.cellSize);

                //directly instantiating under this Shape’s transform
                var go = Instantiate(roadPrefab, worldPos, rotation, transform);
                //go.transform.localScale = Vector3.one;
                AddGenerated(go);
            }
        }
    }
}
