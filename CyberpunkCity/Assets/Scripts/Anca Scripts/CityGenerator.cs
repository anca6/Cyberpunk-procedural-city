using UnityEngine;

public class CityGenerator : MonoBehaviour
{
    [Tooltip("Drag in your BuildingGenerator component here")]
    [SerializeField] private BuildingGenerator cityGenerator;

    [Tooltip("Generate automatically when play begins")]
    [SerializeField] private bool generateOnStart = true;

    void Start()
    {
        if (generateOnStart && cityGenerator != null)
        {
            cityGenerator.Generate();
        }
    }
}
