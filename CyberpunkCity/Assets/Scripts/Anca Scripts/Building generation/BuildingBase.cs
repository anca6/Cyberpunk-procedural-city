using Demo;
using UnityEngine;
using UnityEngine.WSA;

/// <summary>
/// Base shape for a single building block - spawns 4 facades with a floor and a ceiling
/// </summary>
public class BuildingBase : Shape
{
    [Header("Dimensions")]
    [SerializeField] private int floors = 8;
    [SerializeField] private int width = 6;   // X
    [SerializeField] private int depth = 4;   // Z

    [Header("Floor & Ceiling Prefabs")]
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject ceilingPrefab;

    [HideInInspector] public float cellSize = 3.35f;
    [HideInInspector] public int buildingScale = 150;
    [HideInInspector] public int segmentIndex;

    public void Initialize(int floors, int width, int depth, int segmentIndex)
    {
        this.floors = Mathf.Max(1, floors);
        this.width = Mathf.Max(1, width);
        this.depth = Mathf.Max(1, depth);
        this.segmentIndex = segmentIndex;
    }

    /// <summary>
    /// Draws four facades (front/right/back/left) then a floor and a ceiling
    /// </summary>
    protected override void Execute()
    {
        DeleteGenerated();
        Debug.Log("BuildingBase Execute called");

        float halfW = width / 2f;
        float halfD = depth / 2f;

        // FRONT (facing -x)
        Vector3 frontPos = new Vector3(-halfD, 0, 0);
        Quaternion frontRot = Quaternion.identity;
        SpawnFacade("front", frontPos, frontRot, width);

        // RIGHT (facing -z)
        Vector3 leftPos = new Vector3(0, 0, halfW);
        Quaternion leftRot = Quaternion.Euler(0, 90, 0);
        SpawnFacade("left", leftPos, leftRot, depth);

        // BACK (facing +x)
        Vector3 backPos = new Vector3(halfD, 0, 0);
        Quaternion backRot = Quaternion.Euler(0, 180, 0);
        SpawnFacade("back", backPos, backRot, width);

        // LEFT (facing +z)
        Vector3 rightPos = new Vector3(0, 0, -halfW);
        Quaternion rightRot = Quaternion.Euler(0, -90, 0);
        SpawnFacade("right", rightPos, rightRot, depth);


        // fetch this building's district data
        var holder = GetComponentInParent<DistrictHolder>();
        var dt = holder != null ? holder.district : null;

        if (dt != null)
        {
            //floor plane at y = 0
            CreatePlane("floor", dt.floorPrefab, 0.1f);
            //ceiling plane at y = floors
            CreatePlane("ceiling", dt.ceilingPrefab, floors);
        }

    }

    /// <summary>
    /// Spawns one wall facade row
    /// </summary>
    void SpawnFacade(string name, Vector3 position, Quaternion rotation, int wallWidth)
    {
        var facade = CreateSymbol<Facade>(name, position, rotation);
        int initialHeightParam = (segmentIndex == 0)
            ? -1           //ground floor enabled
            : floors + 1; //never equals HeightRemaining, so no ground floor

        facade.Initialize(floors, wallWidth, initialHeightParam); //passing full floor count here
        facade.Generate(buildDelay);
    }

    /// <summary>
    /// Instantiates a horizontal plane at a given height scaled to the building's area
    /// </summary> 
    private void CreatePlane(string planeName, GameObject prefab, float yHeight)
    {
        if (prefab == null) return;

        var plane = Instantiate(prefab, transform);
        plane.name = planeName;
        //positioning at center of building area
        plane.transform.localPosition = new Vector3(0f, yHeight, 0f);
        plane.transform.localScale = new Vector3(depth * cellSize, 1f, width * cellSize);
        AddGenerated(plane);
    }

}





