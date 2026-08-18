using UnityEngine;

public static class RunnerCarBuilder
{
    private const float TargetCarLength = 2.15f;
    private const float CarYawDegrees = 90f;
    private static readonly Color BodyRed = new Color(0.93f, 0.18f, 0.14f);
    private static readonly Color WindowWhite = Color.white;
    private static readonly Color WheelBlack = new Color(0.12f, 0.12f, 0.12f);
    private static readonly Color TireBlack = new Color(0.12f, 0.12f, 0.12f);
    private static readonly Color HubGray = new Color(0.78f, 0.78f, 0.78f);
    private static readonly Color HeadlightYellow = new Color(1f, 0.88f, 0.22f);
    private static readonly Color TaillightOrange = new Color(1f, 0.42f, 0.12f);
    private static readonly Color BumperGray = new Color(0.24f, 0.24f, 0.24f);

    public static void Build(Transform playerRoot)
    {
        RemoveDefaultCubeMesh(playerRoot);

        Transform existingVisual = playerRoot.Find("CarVisual");
        if (existingVisual != null)
        {
            DestroyObject(existingVisual.gameObject);
        }

        playerRoot.localScale = Vector3.one;

        if (TryBuildModelCar(playerRoot))
        {
            return;
        }

        if (TryBuildSpriteCar(playerRoot))
        {
            return;
        }

        BuildPrimitiveCar(playerRoot);
    }

    private static bool TryBuildModelCar(Transform playerRoot)
    {
        GameObject carPrefab = Resources.Load<GameObject>("RunnerCar/Car");
        if (carPrefab == null)
        {
            return false;
        }

        GameObject visualRoot = Object.Instantiate(carPrefab, playerRoot);
        visualRoot.name = "CarVisual";
        visualRoot.transform.localPosition = Vector3.zero;
        visualRoot.transform.localRotation = Quaternion.Euler(0f, CarYawDegrees, 0f);
        visualRoot.transform.localScale = Vector3.one;

        RemoveColliders(visualRoot);
        FitModelToPlayer(visualRoot.transform, playerRoot);
        ApplyCarPartColors(visualRoot.transform);
        AddExhaustSmoke(visualRoot.transform);
        return true;
    }

    private static void ApplyCarPartColors(Transform visualRoot)
    {
        Material bodyMaterial = LoadCarMaterial("RunnerCar/CarBodySolid", BodyRed);
        Material windowMaterial = LoadCarMaterial("RunnerCar/CarWindowSolid", WindowWhite);
        Material wheelMaterial = LoadCarMaterial("RunnerCar/CarWheelSolid", WheelBlack);

        Renderer[] renderers = visualRoot.GetComponentsInChildren<Renderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] materials = renderers[i].materials;
            bool changed = false;

            for (int j = 0; j < materials.Length; j++)
            {
                Material replacement = ResolvePartMaterial(materials[j], bodyMaterial, windowMaterial, wheelMaterial);
                if (replacement == null)
                {
                    continue;
                }

                materials[j] = new Material(replacement);
                changed = true;
            }

            if (changed)
            {
                renderers[i].materials = materials;
            }
        }
    }

    private static Material LoadCarMaterial(string resourcePath, Color fallbackColor)
    {
        Material saved = Resources.Load<Material>(resourcePath);
        if (saved != null)
        {
            return saved;
        }

        return RunnerMaterialUtility.CreateVisibleMaterial(fallbackColor);
    }

    private static Material ResolvePartMaterial(
        Material currentMaterial,
        Material bodyMaterial,
        Material windowMaterial,
        Material wheelMaterial)
    {
        if (currentMaterial == null)
        {
            return bodyMaterial;
        }

        string slotName = currentMaterial.name.ToLowerInvariant();
        if (slotName.Contains("wheels_left") || slotName.Contains("wheels_right") || slotName.Contains("wheel"))
        {
            return wheelMaterial;
        }

        if (slotName.Contains("ground") || slotName.Contains("window"))
        {
            return windowMaterial;
        }

        if (slotName.Contains("body"))
        {
            return bodyMaterial;
        }

        return bodyMaterial;
    }

    private static void AddExhaustSmoke(Transform visualRoot)
    {
        Transform existing = visualRoot.Find("ExhaustSmoke");
        if (existing != null)
        {
            DestroyObject(existing.gameObject);
        }

        Vector3 rearLocal = GetRearExhaustLocalPosition(visualRoot);
        GameObject exhaustObject = new GameObject("ExhaustSmoke");
        exhaustObject.transform.SetParent(visualRoot, false);
        exhaustObject.transform.localPosition = rearLocal;

        Transform playerRoot = visualRoot.parent;
        if (playerRoot != null)
        {
            Vector3 localBackward = visualRoot.InverseTransformDirection(-playerRoot.forward);
            if (localBackward.sqrMagnitude > 0.0001f)
            {
                exhaustObject.transform.localRotation = Quaternion.LookRotation(localBackward.normalized, Vector3.up);
            }
        }
        else
        {
            exhaustObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        }

        try
        {
            ParticleSystem particles = exhaustObject.GetComponent<ParticleSystem>();
            if (particles == null)
            {
                particles = exhaustObject.AddComponent<ParticleSystem>();
            }

            exhaustObject.AddComponent<RunnerCarExhaust>();
            particles.Play();
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning("Lane Runner: Exhaust smoke could not start. " + exception.Message);
            DestroyObject(exhaustObject);
        }
    }

    private static Vector3 GetRearExhaustLocalPosition(Transform visualRoot)
    {
        Renderer[] bodyRenderers = GetBodyRenderers(visualRoot);
        if (bodyRenderers.Length == 0)
        {
            return new Vector3(0f, 0.18f, -1f);
        }

        Transform playerRoot = visualRoot.parent;
        Vector3 forward = playerRoot != null ? playerRoot.forward : Vector3.forward;
        Vector3 origin = playerRoot != null ? playerRoot.position : visualRoot.position;

        Bounds combined = bodyRenderers[0].bounds;
        for (int i = 1; i < bodyRenderers.Length; i++)
        {
            combined.Encapsulate(bodyRenderers[i].bounds);
        }

        Vector3[] corners =
        {
            new Vector3(combined.min.x, combined.min.y, combined.min.z),
            new Vector3(combined.min.x, combined.min.y, combined.max.z),
            new Vector3(combined.min.x, combined.max.y, combined.min.z),
            new Vector3(combined.min.x, combined.max.y, combined.max.z),
            new Vector3(combined.max.x, combined.min.y, combined.min.z),
            new Vector3(combined.max.x, combined.min.y, combined.max.z),
            new Vector3(combined.max.x, combined.max.y, combined.min.z),
            new Vector3(combined.max.x, combined.max.y, combined.max.z)
        };

        float rearForward = float.PositiveInfinity;
        for (int i = 0; i < corners.Length; i++)
        {
            rearForward = Mathf.Min(rearForward, Vector3.Dot(corners[i] - origin, forward));
        }

        Vector3 rearSum = Vector3.zero;
        int rearCount = 0;
        const float rearFaceTolerance = 0.08f;

        for (int i = 0; i < corners.Length; i++)
        {
            float cornerForward = Vector3.Dot(corners[i] - origin, forward);
            if (cornerForward <= rearForward + rearFaceTolerance)
            {
                rearSum += corners[i];
                rearCount++;
            }
        }

        Vector3 rearWorld = rearCount > 0 ? rearSum / rearCount : combined.center;
        rearWorld.x = combined.center.x;
        rearWorld.y = combined.min.y + combined.size.y * 0.16f;
        rearWorld -= forward * 0.04f;

        return visualRoot.InverseTransformPoint(rearWorld);
    }

    private static Renderer[] GetBodyRenderers(Transform visualRoot)
    {
        Renderer[] allRenderers = visualRoot.GetComponentsInChildren<Renderer>();
        int count = 0;
        for (int i = 0; i < allRenderers.Length; i++)
        {
            if (IsBodyRendererMaterial(allRenderers[i]))
            {
                count++;
            }
        }

        if (count == 0)
        {
            return allRenderers;
        }

        Renderer[] bodyRenderers = new Renderer[count];
        int index = 0;
        for (int i = 0; i < allRenderers.Length; i++)
        {
            if (IsBodyRendererMaterial(allRenderers[i]))
            {
                bodyRenderers[index++] = allRenderers[i];
            }
        }

        return bodyRenderers;
    }

    private static bool IsBodyRendererMaterial(Renderer renderer)
    {
        Material[] materials = renderer.sharedMaterials;
        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i] == null)
            {
                continue;
            }

            string name = materials[i].name.ToLowerInvariant();
            if (name.Contains("body"))
            {
                return true;
            }
        }

        return false;
    }

    private static void FitModelToPlayer(Transform visualRoot, Transform playerRoot)
    {
        Renderer[] renderers = visualRoot.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            ConfigurePlayerCollider(playerRoot);
            return;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        float currentLength = Mathf.Max(bounds.size.z, bounds.size.x, 0.01f);
        float scale = TargetCarLength / currentLength;
        visualRoot.localScale = Vector3.one * scale;

        renderers = visualRoot.GetComponentsInChildren<Renderer>();
        bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        Vector3 localBottom = playerRoot.InverseTransformPoint(new Vector3(bounds.center.x, bounds.min.y, bounds.center.z));
        visualRoot.localPosition = new Vector3(0f, -localBottom.y + 0.05f, 0f);

        ConfigurePlayerColliderFromBounds(playerRoot, bounds);
    }

    private static void ConfigurePlayerColliderFromBounds(Transform playerRoot, Bounds worldBounds)
    {
        BoxCollider collider = playerRoot.GetComponent<BoxCollider>();
        if (collider == null)
        {
            collider = playerRoot.gameObject.AddComponent<BoxCollider>();
        }

        Vector3 localCenter = playerRoot.InverseTransformPoint(worldBounds.center);
        Vector3 localSize = worldBounds.size;
        localSize.x = Mathf.Clamp(localSize.x * 0.82f, 0.7f, 1.8f);
        localSize.y = Mathf.Clamp(localSize.y * 0.82f, 0.45f, 1.2f);
        localSize.z = Mathf.Clamp(localSize.z * 0.82f, 0.9f, 2.4f);

        collider.center = localCenter;
        collider.size = localSize;
    }

    private static bool TryBuildSpriteCar(Transform playerRoot)
    {
        Texture2D carTexture = Resources.Load<Texture2D>("PlayerCar");
        if (carTexture == null)
        {
            return false;
        }

        GameObject visualRoot = new GameObject("CarVisual");
        visualRoot.transform.SetParent(playerRoot, false);
        visualRoot.transform.localPosition = new Vector3(0f, 0.1f, 0f);

        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "CarSprite";
        quad.transform.SetParent(visualRoot.transform, false);
        quad.transform.localRotation = Quaternion.identity;

        float aspect = carTexture.width / (float)carTexture.height;
        quad.transform.localScale = new Vector3(1.55f * aspect, 1.55f, 1f);

        DestroyObject(quad.GetComponent<Collider>());

        Material material = RunnerMaterialUtility.CreateTexturedMaterial(carTexture);
        quad.GetComponent<Renderer>().sharedMaterial = material;
        visualRoot.AddComponent<RunnerCarBillboard>();
        ConfigurePlayerCollider(playerRoot);

        return true;
    }

    private static void BuildPrimitiveCar(Transform playerRoot)
    {
        GameObject visualRoot = new GameObject("CarVisual");
        visualRoot.transform.SetParent(playerRoot, false);
        visualRoot.transform.localPosition = Vector3.zero;

        Material bodyMaterial = RunnerMaterialUtility.CreateVisibleMaterial(BodyRed);
        Material windowMaterial = RunnerMaterialUtility.CreateVisibleMaterial(WindowWhite);
        Material tireMaterial = RunnerMaterialUtility.CreateVisibleMaterial(TireBlack);
        Material hubMaterial = RunnerMaterialUtility.CreateVisibleMaterial(HubGray);
        Material headlightMaterial = RunnerMaterialUtility.CreateVisibleMaterial(HeadlightYellow);
        Material taillightMaterial = RunnerMaterialUtility.CreateVisibleMaterial(TaillightOrange);
        Material bumperMaterial = RunnerMaterialUtility.CreateVisibleMaterial(BumperGray);

        CreatePart(visualRoot.transform, "Body", new Vector3(0f, 0.05f, 0f), new Vector3(1.7f, 0.65f, 2.35f), bodyMaterial);
        CreatePart(visualRoot.transform, "Cabin", new Vector3(0f, 0.55f, -0.05f), new Vector3(1.35f, 0.55f, 1.35f), bodyMaterial);
        CreatePart(visualRoot.transform, "RoofWindow", new Vector3(0f, 0.62f, -0.05f), new Vector3(1.05f, 0.18f, 1.05f), windowMaterial);
        CreatePart(visualRoot.transform, "WindowLeft", new Vector3(-0.72f, 0.55f, -0.05f), new Vector3(0.08f, 0.42f, 1.05f), windowMaterial);
        CreatePart(visualRoot.transform, "WindowRight", new Vector3(0.72f, 0.55f, -0.05f), new Vector3(0.08f, 0.42f, 1.05f), windowMaterial);
        CreatePart(visualRoot.transform, "Hood", new Vector3(0f, 0.18f, 0.85f), new Vector3(1.55f, 0.28f, 0.75f), bodyMaterial);
        CreatePart(visualRoot.transform, "FrontBumper", new Vector3(0f, -0.05f, 1.2f), new Vector3(1.55f, 0.18f, 0.18f), bumperMaterial);
        CreatePart(visualRoot.transform, "RearBumper", new Vector3(0f, -0.05f, -1.18f), new Vector3(1.55f, 0.18f, 0.18f), bumperMaterial);
        CreatePart(visualRoot.transform, "HeadlightLeft", new Vector3(-0.55f, 0.02f, 1.12f), new Vector3(0.22f, 0.22f, 0.08f), headlightMaterial);
        CreatePart(visualRoot.transform, "HeadlightRight", new Vector3(0.55f, 0.02f, 1.12f), new Vector3(0.22f, 0.22f, 0.08f), headlightMaterial);
        CreatePart(visualRoot.transform, "TaillightLeft", new Vector3(-0.62f, 0.08f, -1.12f), new Vector3(0.18f, 0.18f, 0.08f), taillightMaterial);
        CreatePart(visualRoot.transform, "TaillightRight", new Vector3(0.62f, 0.08f, -1.12f), new Vector3(0.18f, 0.18f, 0.08f), taillightMaterial);
        CreatePart(visualRoot.transform, "Mirror", new Vector3(-0.92f, 0.45f, 0.15f), new Vector3(0.12f, 0.08f, 0.08f), bodyMaterial);

        CreateWheel(visualRoot.transform, "WheelFrontLeft", new Vector3(-0.82f, -0.18f, 0.72f), tireMaterial, hubMaterial);
        CreateWheel(visualRoot.transform, "WheelFrontRight", new Vector3(0.82f, -0.18f, 0.72f), tireMaterial, hubMaterial);
        CreateWheel(visualRoot.transform, "WheelRearLeft", new Vector3(-0.82f, -0.18f, -0.72f), tireMaterial, hubMaterial);
        CreateWheel(visualRoot.transform, "WheelRearRight", new Vector3(0.82f, -0.18f, -0.72f), tireMaterial, hubMaterial);

        visualRoot.transform.localScale = Vector3.one * 0.68f;
        ConfigurePlayerCollider(playerRoot);
        AddExhaustSmoke(visualRoot.transform);
    }

    private static void ConfigurePlayerCollider(Transform playerRoot)
    {
        BoxCollider collider = playerRoot.GetComponent<BoxCollider>();
        if (collider == null)
        {
            collider = playerRoot.gameObject.AddComponent<BoxCollider>();
        }

        collider.size = new Vector3(0.95f, 0.65f, 1.35f);
        collider.center = new Vector3(0f, 0.08f, 0f);
    }

    private static void CreateWheel(Transform parent, string name, Vector3 localPosition, Material tireMaterial, Material hubMaterial)
    {
        CreatePart(parent, name + "_Tire", localPosition, new Vector3(0.34f, 0.34f, 0.18f), tireMaterial);
        CreatePart(parent, name + "_Hub", localPosition, new Vector3(0.18f, 0.18f, 0.2f), hubMaterial);
    }

    private static void CreatePart(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().sharedMaterial = material;
        DestroyObject(part.GetComponent<Collider>());
    }

    private static void RemoveColliders(GameObject root)
    {
        Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
        for (int i = 0; i < colliders.Length; i++)
        {
            DestroyObject(colliders[i]);
        }
    }

    private static void RemoveDefaultCubeMesh(Transform playerRoot)
    {
        MeshRenderer meshRenderer = playerRoot.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            DestroyObject(meshRenderer);
        }

        MeshFilter meshFilter = playerRoot.GetComponent<MeshFilter>();
        if (meshFilter != null)
        {
            DestroyObject(meshFilter);
        }
    }

    private static void DestroyObject(Object target)
    {
        if (target == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Object.Destroy(target);
        }
        else
        {
            Object.DestroyImmediate(target);
        }
    }
}
