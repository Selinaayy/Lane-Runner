#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class RunnerCarAssetSetup
{
    private const string SourceFolder = "Assets/source";
    private const string SourceFbx = SourceFolder + "/Car.fbx";
    private const string ResourcesFolder = "Assets/Resources/RunnerCar";
    private const string ResourcesFbx = ResourcesFolder + "/Car.fbx";
    private const string PrefabPath = ResourcesFolder + "/Car.prefab";

    private static readonly Color BodyRed = new Color(0.93f, 0.18f, 0.14f);
    private static readonly Color WindowWhite = Color.white;
    private static readonly Color WheelBlack = new Color(0.12f, 0.12f, 0.12f);

    public static void EnsureCarAssets()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }

        if (!AssetDatabase.IsValidFolder(ResourcesFolder))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "RunnerCar");
        }

        CopySourceModelIfNeeded();

        Material bodyMaterial = CreateSolidColorMaterial("CarBodySolid", BodyRed);
        Material windowMaterial = CreateSolidColorMaterial("CarWindowSolid", WindowWhite);
        Material wheelMaterial = CreateSolidColorMaterial("CarWheelSolid", WheelBlack);

        BuildCarPrefab(bodyMaterial, windowMaterial, wheelMaterial);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void CopySourceModelIfNeeded()
    {
        if (!File.Exists(SourceFbx))
        {
            Debug.LogWarning("Lane Runner: Car model not found at " + SourceFbx);
            return;
        }

        if (!File.Exists(ResourcesFbx))
        {
            AssetDatabase.CopyAsset(SourceFbx, ResourcesFbx);
            AssetDatabase.Refresh();
        }
    }

    private static Material CreateSolidColorMaterial(string materialName, Color color)
    {
        string materialPath = ResourcesFolder + "/" + materialName + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, materialPath);
        }
        else
        {
            material.shader = shader;
        }

        if (material.HasProperty("_BaseMap"))
        {
            material.SetTexture("_BaseMap", null);
        }

        if (material.HasProperty("_MainTex"))
        {
            material.SetTexture("_MainTex", null);
        }

        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", color);
        }

        EditorUtility.SetDirty(material);
        return material;
    }

    private static void BuildCarPrefab(Material bodyMaterial, Material windowMaterial, Material wheelMaterial)
    {
        GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(ResourcesFbx);
        if (modelAsset == null)
        {
            Debug.LogWarning("Lane Runner: Could not load car model at " + ResourcesFbx);
            return;
        }

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
        if (instance == null)
        {
            instance = Object.Instantiate(modelAsset);
        }

        instance.name = "Car";
        instance.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        ApplyCarMaterials(instance, bodyMaterial, windowMaterial, wheelMaterial);
        RemoveColliders(instance);

        PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath);
        Object.DestroyImmediate(instance);
    }

    private static void ApplyCarMaterials(
        GameObject root,
        Material bodyMaterial,
        Material windowMaterial,
        Material wheelMaterial)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];
            Material[] materials = renderer.sharedMaterials;

            for (int j = 0; j < materials.Length; j++)
            {
                materials[j] = ResolveMaterial(materials[j], bodyMaterial, windowMaterial, wheelMaterial);
            }

            renderer.sharedMaterials = materials;
        }
    }

    private static Material ResolveMaterial(
        Material currentMaterial,
        Material bodyMaterial,
        Material windowMaterial,
        Material wheelMaterial)
    {
        string slotName = currentMaterial != null ? currentMaterial.name.ToLowerInvariant() : string.Empty;

        if (slotName.Contains("wheels_left") || slotName.Contains("wheels_right") || slotName.Contains("wheel"))
        {
            return wheelMaterial;
        }

        if (slotName.Contains("ground"))
        {
            return windowMaterial;
        }

        if (slotName.Contains("body"))
        {
            return bodyMaterial;
        }

        return bodyMaterial;
    }

    private static void RemoveColliders(GameObject root)
    {
        Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
        for (int i = 0; i < colliders.Length; i++)
        {
            Object.DestroyImmediate(colliders[i]);
        }
    }
}
#endif
