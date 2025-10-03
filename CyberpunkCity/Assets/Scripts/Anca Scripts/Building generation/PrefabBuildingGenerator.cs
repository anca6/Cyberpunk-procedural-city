using Demo;
using UnityEngine;

/// <summary>
/// Procedurally spawns building prefabs in empty grid cells based on building type rules
/// </summary>
public class PrefabBuildingGenerator : Shape
{
    [Header("Building Types")]
    public BuildingType[] buildingTypes;

    [Header("Building Spacing")]
    [Tooltip("Empty cells to leave between buildings (0 = edge‐to‐edge, 1 = one cell gap, etc.)")]
    public int minBuildingSpacing = 0;

    [Header("Cell & Scale Settings")]
    [Tooltip("World‐space size of one building cell (e.g. wall width).")]
    [SerializeField] private float cellSize = 3.35f;
    [Tooltip("Uniform scale multiplier for every spawned prefab.")]
    [SerializeField] private int buildingScale = 1;

    /// <summary>
    /// Called by the Shape class to generate building prefabs in available cells
    /// </summary>
    protected override void Execute()
    {
        var roadGen = Root.GetComponent<RoadGenerator>();
        if (roadGen == null)
        {
            Debug.LogError($"[{name}] needs a RoadGenerator on root '{Root.name}'");
            return;
        }
        DeleteGenerated(); //removing previously generated buildings
        roadGen.DeleteGenerated(); //removing previously generated roads

        roadGen.Generate();

        //retrieving the road map (1 = road, 0 = empty)
        int[,] roadMap = roadGen.Map;

        //getting the Grid component on the root
        var grid = Root.GetComponent<Grid>();
        if (grid == null)
        {
            Debug.LogError($"[{name}] needs a Grid on root '{Root.name}'");
            return;
        }

        bool[,] occupied = BuildOccupiedMask(roadMap, grid.rows, grid.cols);
        SpawnBuildings(occupied, grid); //spawning buildings based on the road map

        SetupLODs();
    }

    /// <summary>
    /// Goes through every cell in the grid and spawns a prefab where allowed
    /// </summary>
    public void SpawnBuildings(bool[,] occupied, Grid grid)
    {
        int rows = grid.rows;
        int cols = grid.cols;
        float gridCellSize = grid.cellSize;
        Vector3 origin = grid.origin;

        //trying to spawn buildings in empty cells
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (occupied[row, col]) continue;

                //picking a random building type
                var type = buildingTypes[Random.Range(0, buildingTypes.Length)];
                if (Random.value > type.density)
                    continue;

                //calculating the building's area on the map
                int width = type.area.x;
                int depth = type.area.y;

                if (!CanPlaceBuilding(row, col, width, depth, rows, cols, occupied))
                    continue;

                //marking the area and margin as occupied
                MarkOccupied(row, col, width, depth, occupied);

                //spawning the building at (row,col)
                Vector3 worldPos = origin + new Vector3(col * gridCellSize, 0, row * gridCellSize);

                var prefab = type.prefabVariants[Random.Range(0, type.prefabVariants.Length)];
                Quaternion rotation = Quaternion.Euler(0f, 90f * Random.Range(0, 4), 0f);

                //spawning the building at (row,col)
                var go = SpawnPrefab(prefab, worldPos, rotation, transform);
                go.transform.localScale = buildingScale * type.scale * Vector3.one;
            }
        }
    }

    /// <summary>
    /// Builds an "occupied" mask around roads so we never place prefabs too close
    /// </summary>
    private bool[,] BuildOccupiedMask(int[,] roadMap, int rows, int cols)
    {
        var occupied = new bool[rows, cols];
        for (int row = 0; row < rows; row++)
            for (int col = 0; col < cols; col++)
            {
                if (roadMap[row, col] != 1) continue;

                //marking street and its 8 neighbors so buildings can't touch
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int neighbourRow = row + dr;
                        int neighbourCol = col + dc;
                        if (neighbourRow >= 0 && neighbourRow < rows
                         && neighbourCol >= 0 && neighbourCol < cols)
                        {
                            occupied[neighbourRow, neighbourCol] = true;
                        }
                    }
            }
        return occupied;
    }


    /// <summary>
    /// Checks bounds + spacing margin around the proposed area
    /// </summary>
    private bool CanPlaceBuilding(int row, int col, int width, int depth, int rows, int cols, bool[,] occupied)
    {
        //skipping if area goes out of grid bounds
        if (col + width > cols || row + depth > rows)
            return false;

        //checking margin spacing around the proposed area
        for (int r = row - minBuildingSpacing; r < row + depth + minBuildingSpacing; r++)
            for (int c = col - minBuildingSpacing; c < col + width + minBuildingSpacing; c++)
            {
                if (r >= 0 && r < rows && c >= 0 && c < cols && occupied[r, c])
                    return false;
            }

        return true;
    }

    /// <summary>
    /// Marks the footprint + its margin as occupied
    /// </summary>
    private void MarkOccupied(int row, int col, int width, int depth, bool[,] occupied)
    {
        int rows = occupied.GetLength(0), cols = occupied.GetLength(1);
        for (int r = row - minBuildingSpacing; r < row + depth + minBuildingSpacing; r++)
            for (int c = col - minBuildingSpacing; c < col + width + minBuildingSpacing; c++)
                if (r >= 0 && r < rows && c >= 0 && c < cols)
                    occupied[r, c] = true;
    }

    /// <summary>
    /// Set up a simple LODGroup so everything culls nicely
    /// </summary>
    private void SetupLODs()
    {
        //getting or adding the LODGroup        
        if (!gameObject.TryGetComponent<LODGroup>(out var lod))
            lod = gameObject.AddComponent<LODGroup>();

        //collecting every Renderer under this generator
        var renderers = GetComponentsInChildren<Renderer>();

        //defining LODs:
        // LOD0: everything visible when > 50% screen height
        // LOD1: nothing (culled) when < 50% screen height
        var lods = new LOD[2];
        lods[0] = new LOD(0.5f, renderers); //full detail above 50% of the screen
        lods[1] = new LOD(0.1f, new Renderer[0]); //cull completely below that

        lod.SetLODs(lods);
        lod.RecalculateBounds();
    }
}
