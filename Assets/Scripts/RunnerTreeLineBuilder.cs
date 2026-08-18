using System.Collections.Generic;
using UnityEngine;

public static class RunnerTreeLineBuilder
{
    private const float LaneWidth = 2.5f;
    private const int LaneCount = 3;
    private const float ShoulderWidth = 1.1f;
    private const float RoadLength = 120f;
    private const float RoadCenterZ = 25f;
    private const float RoadSurfaceY = 0f;
    private const float TreeSpacing = 9f;
    private const float TreeScaleMin = 0.32f;
    private const float TreeScaleMax = 0.48f;

    private static readonly string[] TreeResourceNames =
    {
        "RunnerTrees/Oak_Tree",
        "RunnerTrees/Poplar_Tree",
        "RunnerTrees/Fir_Tree",
        "RunnerTrees/Palm_Tree"
    };

    public static GameObject Build()
    {
        GameObject root = new GameObject("RoadSideTrees");
        root.AddComponent<RunnerRoadSideTrees>();

        List<GameObject> treePrefabs = LoadTreePrefabs();
        if (treePrefabs.Count == 0)
        {
            Debug.LogWarning("Lane Runner: Tree prefabs not found. In Unity use Lane Runner > Setup Scene once.");
            return root;
        }

        float asphaltHalfWidth = LaneWidth * LaneCount * 0.5f;
        float leftShoulderX = -(asphaltHalfWidth + ShoulderWidth * 0.5f);
        float rightShoulderX = asphaltHalfWidth + ShoulderWidth * 0.5f;

        float roadStartZ = RoadCenterZ - RoadLength * 0.5f + 2f;
        float roadEndZ = RoadCenterZ + RoadLength * 0.5f - 2f;

        int treeIndex = 0;
        for (float z = roadStartZ; z <= roadEndZ; z += TreeSpacing)
        {
            float leftZ = z + Random.Range(-1.5f, 1.5f);
            float rightZ = z + TreeSpacing * 0.5f + Random.Range(-1.5f, 1.5f);
            float leftX = leftShoulderX + Random.Range(-ShoulderWidth * 0.2f, ShoulderWidth * 0.2f);
            float rightX = rightShoulderX + Random.Range(-ShoulderWidth * 0.2f, ShoulderWidth * 0.2f);

            SpawnTree(root.transform, treePrefabs, leftX, leftZ, treeIndex++);
            SpawnTree(root.transform, treePrefabs, rightX, rightZ, treeIndex++);
        }

        return root;
    }

    private static List<GameObject> LoadTreePrefabs()
    {
        List<GameObject> prefabs = new List<GameObject>();

        RunnerTreeCatalog catalog = Resources.Load<RunnerTreeCatalog>("RunnerTreeCatalog");
        if (catalog != null && catalog.treePrefabs != null)
        {
            for (int i = 0; i < catalog.treePrefabs.Length; i++)
            {
                if (catalog.treePrefabs[i] != null && !prefabs.Contains(catalog.treePrefabs[i]))
                {
                    prefabs.Add(catalog.treePrefabs[i]);
                }
            }
        }

        if (prefabs.Count > 0)
        {
            return prefabs;
        }

        for (int i = 0; i < TreeResourceNames.Length; i++)
        {
            GameObject prefab = Resources.Load<GameObject>(TreeResourceNames[i]);
            if (prefab != null && !prefabs.Contains(prefab))
            {
                prefabs.Add(prefab);
            }
        }

        return prefabs;
    }

    private static void SpawnTree(Transform parent, List<GameObject> prefabs, float x, float z, int index)
    {
        GameObject prefab = prefabs[Random.Range(0, prefabs.Count)];
        GameObject tree = Object.Instantiate(prefab, parent);
        tree.name = prefab.name + "_" + index;
        tree.transform.position = new Vector3(x, RoadSurfaceY, z);
        tree.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        float scale = Random.Range(TreeScaleMin, TreeScaleMax);
        tree.transform.localScale = Vector3.one * scale;

        AlignTreeBaseToGround(tree, RoadSurfaceY);
        RemoveColliders(tree);
    }

    private static void AlignTreeBaseToGround(GameObject tree, float groundY)
    {
        Renderer[] renderers = tree.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            return;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        float lift = groundY - bounds.min.y;
        tree.transform.position += new Vector3(0f, lift, 0f);
    }

    private static void RemoveColliders(GameObject tree)
    {
        Collider[] colliders = tree.GetComponentsInChildren<Collider>(includeInactive: true);
        for (int i = 0; i < colliders.Length; i++)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(colliders[i]);
            }
            else
            {
                Object.DestroyImmediate(colliders[i]);
            }
        }
    }
}
