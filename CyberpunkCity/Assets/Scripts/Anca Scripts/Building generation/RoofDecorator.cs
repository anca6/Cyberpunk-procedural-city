using System.Collections.Generic;
using UnityEngine;
using Demo;

public static class RooftopDecorator
{
    /// <summary>
    /// Spawns a billboard and/or antenna at random positions on the top ceiling of a building
    /// </summary>
    public static void Decorate(GameObject buildingGo)
    {
        var holder = buildingGo.GetComponent<DistrictHolder>();
        if (holder == null || holder.district == null)
            return;
        var district = holder.district;

        //finding the highest “ceiling” child
        Transform topCeiling = null;
        float maxY = float.MinValue;
        foreach (var t in buildingGo.GetComponentsInChildren<Transform>(true))
        {
            if (t.name != "ceiling") continue;
            if (t.position.y > maxY)
            {
                maxY = t.position.y;
                topCeiling = t;
            }
        }

        if (topCeiling == null) return;

        //getting the world‐space bounds of that ceiling
        if (!topCeiling.TryGetComponent<Renderer>(out var rend)) return;
        Bounds ceilingBounds = rend.bounds;

        //spawning a billboard somewhere on it
        if (district.billboardPrefabs.Length > 0 && Random.value < district.billboardChance)
        {
            var prefab = district.billboardPrefabs[Random.Range(0, district.billboardPrefabs.Length)];
            Vector3 centerPos = new Vector3(ceilingBounds.center.x, ceilingBounds.max.y, ceilingBounds.center.z);
            float yToration = Random.Range(0f, 360f);
            var go = Object.Instantiate(prefab, centerPos, Quaternion.Euler(0f, yToration, 0f));
            go.name = "billboard";
            go.transform.SetParent(topCeiling, worldPositionStays: true);
        }

        //spawning an antenna somewhere on it
        if (district.antennaPrefabs.Length > 0 && Random.value < district.antennaChance)
        {
            var prefab = district.antennaPrefabs[Random.Range(0, district.antennaPrefabs.Length)];

            float x = Random.Range(ceilingBounds.min.x, ceilingBounds.max.x);
            float z = Random.Range(ceilingBounds.min.z, ceilingBounds.max.z);
            float y = ceilingBounds.max.y;

            var go = Object.Instantiate(prefab, new Vector3(x, y, z), topCeiling.rotation);
            go.name = "antenna";
            go.transform.SetParent(topCeiling, worldPositionStays: true);
        }
    
}

}
