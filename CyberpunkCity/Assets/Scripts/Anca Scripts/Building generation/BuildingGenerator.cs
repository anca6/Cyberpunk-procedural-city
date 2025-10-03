using Demo;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Procedurally spawns buildings in empty grid cells based on district rules
/// </summary>
public class BuildingGenerator : Shape
{
    [Header("Districts")]
    public DistrictType[] districtTypes;

    [Header("Building Spacing")]
    [Tooltip("Empty cells to leave between buildings (0 = edge-to-edge, 1 = one cell gap, etc.)")]
    public int minBuildingSpacing = 0;

    [Header("Cell & Scale Settings")]
    [Tooltip("World-space size of one building cell (e.g. wall width).")]
    [SerializeField] private float cellSize = 3.35f;
    [Tooltip("Uniform scale multiplier for the entire building.")]
    [SerializeField] private int buildingScale = 1;

    private int[,] _roadMap;

    // keep track of every building’s world‐bounds
    private List<Bounds> placedBounds = new List<Bounds>();

    /// <summary>
    /// Called by the Shape class to generate buildings in available cells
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

        SpawnBuildings(roadMap, grid); //spawning buildings based on the road map

        SetupLODs();
    }

    /// <summary>
    /// Goes through every cell in the grid and places buildings where allowed
    /// </summary>
    public void SpawnBuildings(int[,] roadMap, Grid grid)
    {
        _roadMap = roadMap;

        int rows = grid.rows;
        int cols = grid.cols;
        float gridCellSize = grid.cellSize;
        Vector3 origin = grid.origin;

        var planeBounds = grid.groundPlane.bounds;
        float minX = planeBounds.min.x;
        float maxX = planeBounds.max.x;
        float minZ = planeBounds.min.z;
        float maxZ = planeBounds.max.z;

        //building an "occupied" mask around a street and its neighbours
        bool[,] occupied = BuildOccupiedMask(roadMap, rows, cols);

        //trying to spawn buildings in empty cells
        for (int row = 0; row < rows; row++)
            for (int col = 0; col < cols; col++)
            {
                if (!CanPlaceBuilding(row, col, rows, cols, occupied, out int areaWidth, out int areaDepth, out var dt))
                    continue;

                //marking the area and margin as occupied
                MarkOccupied(row, col, areaWidth, areaDepth, occupied);

                //spawning the building at (row,col)
                Vector3 worldPos = origin + new Vector3(col * gridCellSize, 0, row * gridCellSize);
                CreateAndConfigureBuilding(row, col, worldPos, areaWidth, areaDepth, dt);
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
    private bool CanPlaceBuilding(int row, int col, int rows, int cols, bool[,] occupied, out int areaWidth, out int areaDepth, out DistrictType chosenDistrict)
    {
        areaWidth = areaDepth = 0;
        chosenDistrict = null;

        if (_roadMap[row, col] == 1)
            return false;

        if (occupied[row, col])
            return false;  //skipping it if occupied by another street or neighbour

        var district = districtTypes[Random.Range(0, districtTypes.Length)];
        chosenDistrict = district;
        if (Random.value > district.density)
            return false;

        //determining the area size (witdh x depth)
        areaWidth = district.floorWidthRange.GetRandom();
        areaDepth = district.floorWidthRange.GetRandom();

        //skipping if area goes out of grid bounds
        if (col + areaWidth > cols || row + areaDepth > rows)
            return false;

        //checking margin spacing around the proposed area
        for (int r = row - minBuildingSpacing; r < row + areaDepth + minBuildingSpacing; r++)
            for (int c = col - minBuildingSpacing; c < col + areaWidth + minBuildingSpacing; c++)
            {
                if (r < 0 || r >= rows || c < 0 || c >= cols) continue;
                if (occupied[r, c])
                    return false;
            }

        return true;
    }


    /// <summary>
    /// Marks the area + its margin as occupied
    /// </summary>
    private void MarkOccupied(int row, int col, int width, int depth, bool[,] occupied)
    {
        int rows = occupied.GetLength(0);
        int cols = occupied.GetLength(1);
        for (int r = row - minBuildingSpacing; r < row + depth + minBuildingSpacing; r++)
            for (int c = col - minBuildingSpacing; c < col + width + minBuildingSpacing; c++)
                if (r >= 0 && r < rows && c >= 0 && c < cols)
                    occupied[r, c] = true;
    }

/// <summary>
/// Creating buildings based on the set parameters
/// </summary>
    private void CreateAndConfigureBuilding(int row, int col, Vector3 worldPos, int width, int depth, DistrictType dt)
    {
        var b = CreateSymbol<Building>($"b_{row}_{col}", worldPos);

        //storing the district type of each building for later roof decoration
        var holder = b.gameObject.AddComponent<DistrictHolder>();
        holder.district = dt;

        b.cellSize = this.cellSize;
        b.buildingScale = buildingScale;

        //scaling the whole building
        b.transform.localScale = Vector3.one * buildingScale;

        b.segmentCount = dt.segmentsRange.GetRandom();
        int fh = dt.floorHeightRange.GetRandom();

        b.floorsPerSegmentRange = new Vector2Int(fh, fh);
        b.segmentWidth = width;
        b.segmentDepth = depth;
        b.horizontalOffsetRange = Random.Range(dt.horizontalOffsetRange.x, dt.horizontalOffsetRange.y);

        b.Generate(0f);
    }

    /// <summary>
    /// Set up a simple LODGroup so everything culls nicely
    /// </summary>
    private void SetupLODs()
    {
        //getting or adding the LODGroup        
        if (!gameObject.TryGetComponent<LODGroup>(out var lod)) lod = gameObject.AddComponent<LODGroup>();

        //collecting every Renderer under this generator
        var renderers = GetComponentsInChildren<Renderer>();

        //defining LODs:
        //    LOD0: everything visible when > 50% screen height
        //    LOD1: nothing (culled) when < 50% screen height
        var lods = new LOD[2];
        lods[0] = new LOD(0.5f, renderers);  //full detail above 50% of the screen
        lods[1] = new LOD(0.1f, new Renderer[0]);  //cull completely below that

        lod.SetLODs(lods);
        lod.RecalculateBounds();
    }
}
