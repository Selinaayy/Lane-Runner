using UnityEngine;

public static class RunnerRoadBuilder
{
    private const float LaneWidth = 2.5f;
    private const int LaneCount = 3;
    private const float RoadLength = 120f;
    private const float RoadCenterZ = 25f;
    private const float ShoulderWidth = 1.1f;
    private const float RoadThickness = 0.12f;
    private const float LineThickness = 0.14f;
    private const float LineHeight = 0.03f;
    private const float DashLength = 3f;
    private const float DashGap = 3f;

    private static readonly Color AsphaltColor = new Color(0.17f, 0.17f, 0.19f);
    private static readonly Color ShoulderColor = new Color(0.58f, 0.58f, 0.60f);
    private static readonly Color LineColor = new Color(0.96f, 0.96f, 0.96f);

    public static GameObject Build()
    {
        float asphaltWidth = LaneWidth * LaneCount;
        float asphaltHalfWidth = asphaltWidth * 0.5f;
        float roadBodyCenterY = -RoadThickness * 0.5f;

        GameObject roadRoot = new GameObject("Ground");
        roadRoot.AddComponent<RunnerRoad>();

        Material asphaltMaterial = RunnerMaterialUtility.LoadRoadMaterial("Asphalt", AsphaltColor);
        Material shoulderMaterial = RunnerMaterialUtility.LoadRoadMaterial("Shoulder", ShoulderColor);
        Material lineMaterial = RunnerMaterialUtility.LoadRoadMaterial("Line", LineColor);

        CreateSegment(roadRoot.transform, "Asphalt", new Vector3(0f, roadBodyCenterY, RoadCenterZ), new Vector3(asphaltWidth, RoadThickness, RoadLength), asphaltMaterial, true);
        CreateSegment(roadRoot.transform, "ShoulderLeft", new Vector3(-(asphaltHalfWidth + ShoulderWidth * 0.5f), roadBodyCenterY, RoadCenterZ), new Vector3(ShoulderWidth, RoadThickness, RoadLength), shoulderMaterial, false);
        CreateSegment(roadRoot.transform, "ShoulderRight", new Vector3(asphaltHalfWidth + ShoulderWidth * 0.5f, roadBodyCenterY, RoadCenterZ), new Vector3(ShoulderWidth, RoadThickness, RoadLength), shoulderMaterial, false);

        float lineY = LineHeight * 0.5f;
        CreateSolidLine(roadRoot.transform, "EdgeLineLeft", -asphaltHalfWidth, lineY, lineMaterial);
        CreateSolidLine(roadRoot.transform, "EdgeLineRight", asphaltHalfWidth, lineY, lineMaterial);
        CreateDashedLine(roadRoot.transform, "LaneLineLeft", -LaneWidth * 0.5f, lineY, lineMaterial);
        CreateDashedLine(roadRoot.transform, "LaneLineRight", LaneWidth * 0.5f, lineY, lineMaterial);

        return roadRoot;
    }

    private static void CreateSegment(Transform parent, string name, Vector3 worldPosition, Vector3 scale, Material material, bool addCollider)
    {
        GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
        segment.name = name;
        segment.transform.SetParent(parent, worldPositionStays: true);
        segment.transform.position = worldPosition;
        segment.transform.localScale = scale;
        if (material != null)
        {
            segment.GetComponent<Renderer>().sharedMaterial = material;
        }
        if (!addCollider) DestroyObject(segment.GetComponent<Collider>());
    }

    private static void CreateSolidLine(Transform parent, string name, float x, float y, Material material)
    {
        GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
        line.name = name;
        line.transform.SetParent(parent, worldPositionStays: true);
        line.transform.position = new Vector3(x, y, RoadCenterZ);
        line.transform.localScale = new Vector3(LineThickness, LineHeight, RoadLength);
        line.GetComponent<Renderer>().sharedMaterial = material;
        DestroyObject(line.GetComponent<Collider>());
    }

    private static void CreateDashedLine(Transform parent, string name, float x, float y, Material material)
    {
        GameObject dashedRoot = new GameObject(name);
        dashedRoot.transform.SetParent(parent, worldPositionStays: true);
        float roadStartZ = RoadCenterZ - RoadLength * 0.5f + DashLength * 0.5f;
        float roadEndZ = RoadCenterZ + RoadLength * 0.5f - DashLength * 0.5f;
        int dashIndex = 0;
        for (float z = roadStartZ; z <= roadEndZ; z += DashLength + DashGap)
        {
            GameObject dash = GameObject.CreatePrimitive(PrimitiveType.Cube);
            dash.name = name + "_Dash_" + dashIndex;
            dash.transform.SetParent(dashedRoot.transform, worldPositionStays: true);
            dash.transform.position = new Vector3(x, y, z);
            dash.transform.localScale = new Vector3(LineThickness, LineHeight, DashLength);
            dash.GetComponent<Renderer>().sharedMaterial = material;
            DestroyObject(dash.GetComponent<Collider>());
            dashIndex++;
        }
    }

    private static void DestroyObject(Object target)
    {
        if (Application.isPlaying) Object.Destroy(target);
        else Object.DestroyImmediate(target);
    }
}
