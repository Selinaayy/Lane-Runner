using UnityEngine;

public static class RunnerObstacleBuilder
{
    private const float SpriteHeight = 1.85f;

    private static readonly Color UniformBlue = new Color(0.12f, 0.28f, 0.62f);
    private static readonly Color UniformDarkBlue = new Color(0.08f, 0.16f, 0.38f);
    private static readonly Color SkinTone = new Color(0.96f, 0.78f, 0.62f);
    private static readonly Color StopSignRed = new Color(0.92f, 0.12f, 0.12f);
    private static readonly Color BeltBlack = new Color(0.12f, 0.12f, 0.12f);

    public static GameObject Build(Vector3 position, Transform parent, Vector3 colliderSize)
    {
        GameObject obstacle = new GameObject("Obstacle");
        obstacle.transform.SetParent(parent, worldPositionStays: true);
        obstacle.transform.position = position;

        BoxCollider collider = obstacle.AddComponent<BoxCollider>();
        collider.size = colliderSize;
        collider.center = Vector3.zero;

        Rigidbody body = obstacle.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;

        obstacle.AddComponent<RunnerObstacle>();
        TryAssignObstacleTag(obstacle);

        if (!TryBuildSpriteObstacle(obstacle.transform))
        {
            BuildPrimitivePolice(obstacle.transform);
        }

        return obstacle;
    }

    private static bool TryBuildSpriteObstacle(Transform obstacleRoot)
    {
        Texture2D policeTexture = Resources.Load<Texture2D>("ObstaclePolice");
        if (policeTexture == null)
        {
            return false;
        }

        GameObject visualRoot = new GameObject("PoliceVisual");
        visualRoot.transform.SetParent(obstacleRoot, false);
        visualRoot.transform.localPosition = Vector3.zero;

        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "PoliceSprite";
        quad.transform.SetParent(visualRoot.transform, false);
        quad.transform.localRotation = Quaternion.identity;

        float aspect = policeTexture.width / (float)policeTexture.height;
        quad.transform.localScale = new Vector3(SpriteHeight * aspect, SpriteHeight, 1f);

        Object.Destroy(quad.GetComponent<Collider>());
        quad.GetComponent<Renderer>().sharedMaterial = RunnerMaterialUtility.CreateTexturedMaterial(policeTexture);
        visualRoot.AddComponent<RunnerCarBillboard>();

        return true;
    }

    private static void BuildPrimitivePolice(Transform obstacleRoot)
    {
        GameObject visualRoot = new GameObject("PoliceVisual");
        visualRoot.transform.SetParent(obstacleRoot, false);
        visualRoot.transform.localPosition = Vector3.zero;

        Material uniformMaterial = RunnerMaterialUtility.CreateVisibleMaterial(UniformBlue);
        Material darkUniformMaterial = RunnerMaterialUtility.CreateVisibleMaterial(UniformDarkBlue);
        Material skinMaterial = RunnerMaterialUtility.CreateVisibleMaterial(SkinTone);
        Material stopMaterial = RunnerMaterialUtility.CreateVisibleMaterial(StopSignRed);
        Material beltMaterial = RunnerMaterialUtility.CreateVisibleMaterial(BeltBlack);

        CreatePart(visualRoot.transform, "Legs", new Vector3(0f, -0.35f, 0f), new Vector3(0.42f, 0.55f, 0.28f), darkUniformMaterial);
        CreatePart(visualRoot.transform, "Torso", new Vector3(0f, 0.18f, 0f), new Vector3(0.62f, 0.72f, 0.32f), uniformMaterial);
        CreatePart(visualRoot.transform, "Belt", new Vector3(0f, -0.02f, 0f), new Vector3(0.64f, 0.1f, 0.34f), beltMaterial);
        CreatePart(visualRoot.transform, "Head", new Vector3(0f, 0.72f, 0f), new Vector3(0.38f, 0.38f, 0.34f), skinMaterial);
        CreatePart(visualRoot.transform, "Cap", new Vector3(0f, 0.98f, 0f), new Vector3(0.44f, 0.16f, 0.36f), darkUniformMaterial);
        CreatePart(visualRoot.transform, "CapVisor", new Vector3(0f, 0.92f, 0.12f), new Vector3(0.46f, 0.06f, 0.12f), darkUniformMaterial);
        CreatePart(visualRoot.transform, "StopSign", new Vector3(0.48f, 0.35f, 0f), new Vector3(0.42f, 0.42f, 0.06f), stopMaterial);
        CreatePart(visualRoot.transform, "StopPole", new Vector3(0.48f, 0.02f, 0f), new Vector3(0.05f, 0.55f, 0.05f), beltMaterial);
        CreatePart(visualRoot.transform, "RaisedHand", new Vector3(-0.34f, 0.52f, 0f), new Vector3(0.16f, 0.16f, 0.12f), skinMaterial);
        CreatePart(visualRoot.transform, "Badge", new Vector3(0.08f, 0.28f, 0.16f), new Vector3(0.1f, 0.1f, 0.04f), RunnerMaterialUtility.CreateVisibleMaterial(new Color(0.95f, 0.82f, 0.2f)));

        visualRoot.transform.localScale = Vector3.one * 0.95f;
    }

    private static void CreatePart(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().sharedMaterial = material;
        Object.Destroy(part.GetComponent<Collider>());
    }

    private static void TryAssignObstacleTag(GameObject obstacle)
    {
        try
        {
            obstacle.tag = "Obstacle";
        }
        catch (UnityException)
        {
        }
    }
}
