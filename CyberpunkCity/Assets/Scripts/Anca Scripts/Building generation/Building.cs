using Demo;
using UnityEngine;

public class Building : Shape
{
    [Header("Segment Count")]
    public int segmentCount = 4;

    [Header("Per-Segment Randomization")]
    public Vector2Int floorsPerSegmentRange = new Vector2Int(2, 6);
    public float horizontalOffsetRange = 1f;

    [Header("Global Dimensions")]
    public int segmentWidth = 6;
    public int segmentDepth = 4;

    [HideInInspector] public float cellSize = 1f;
    [HideInInspector] public int buildingScale = 1;

    protected override void Execute()
    {
        DeleteGenerated();

        float totalHeight = 0;

        for (int i = 0; i < segmentCount; i++)
        {
            //setting random values for this segment
            int floors = RandomIntRange(floorsPerSegmentRange);
            float floorHeight = 1f;

            //converting full segment height in world units
            float segmentHeight = floors * floorHeight;

            //random horizontal offset for extrusion effect
            float offsetX = Random.Range(-horizontalOffsetRange, horizontalOffsetRange);
            float offsetZ = Random.Range(-horizontalOffsetRange, horizontalOffsetRange);
            Vector3 segmentOffset = new Vector3(offsetX, totalHeight, offsetZ);

            //creating the segment
            var segment = CreateSymbol<BuildingBase>($"segment_{i}", segmentOffset);

            segment.cellSize = cellSize;
            segment.buildingScale = buildingScale;

            segment.Initialize(floors, segmentWidth, segmentDepth, i);
            segment.Generate(buildDelay);

            //updating the height for the next segment
            totalHeight += segmentHeight;
        }

        RooftopDecorator.Decorate(this.gameObject);
    }

    /// <summary>
    /// Helper method
    /// </summary>
    int RandomIntRange(Vector2Int range)
    {
        return Random.Range(range.x, range.y + 1);
    }

}

