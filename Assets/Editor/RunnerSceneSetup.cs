using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class RunnerSceneSetup
{
    private const string SpritePath = "Assets/Resources/RunnerWhiteSprite.png";
    private const string MaterialsFolder = "Assets/Resources/RunnerMaterials";
    private const string SourceTreeFolder = "Assets/Darth_Artisan/Free_Trees/Prefabs";
    private const string ResourcesTreeFolder = "Assets/Resources/RunnerTrees";
    private const string TreeCatalogPath = "Assets/Resources/RunnerTreeCatalog.asset";

    [MenuItem("Lane Runner/Setup Scene")]
    public static void SetupSceneFromMenu()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Lane Runner: Stop Play mode before setting up the scene.");
            return;
        }

        RunnerUrpSetup.EnsureUrpPipelineAssets(true);
        EnsureWhiteSpriteAsset();
        EnsureRoadMaterialAssets();
        RunnerCarAssetSetup.EnsureCarAssets();
        EnsureTreeAssets();
        RunnerBootstrap.RebuildRoad();
        RunnerBootstrap.SetupScene();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Lane Runner: Scene setup complete. Press Ctrl+S to save the scene.");
    }

    [MenuItem("Lane Runner/Add Road Trees")]
    public static void AddRoadTreesFromMenu()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Lane Runner: Stop Play mode before adding road trees.");
            return;
        }

        EnsureTreeAssets();
        RunnerBootstrap.RebuildSideTrees();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Lane Runner: Road trees added.");
    }

    [MenuItem("Lane Runner/Fix Missing Scripts")]
    public static void FixMissingScriptsFromMenu()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Lane Runner: Stop Play mode before fixing missing scripts.");
            return;
        }

        int removedCount = RemoveMissingScriptsInScene();
        CleanupBrokenTreeObjects();

        RunnerUrpSetup.EnsureUrpPipelineAssets(true);
        EnsureWhiteSpriteAsset();
        EnsureRoadMaterialAssets();
        RunnerCarAssetSetup.EnsureCarAssets();
        EnsureTreeAssets();
        RunnerBootstrap.RebuildRoad();
        RunnerBootstrap.SetupScene();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Lane Runner: Missing scripts fixed. Removed " + removedCount + " broken component(s). Road rebuilt. Press Ctrl+S to save.");
    }

    private static int RemoveMissingScriptsInScene()
    {
        int removedCount = 0;
        GameObject[] rootObjects = EditorSceneManager.GetActiveScene().GetRootGameObjects();

        for (int i = 0; i < rootObjects.Length; i++)
        {
            removedCount += RemoveMissingScriptsRecursive(rootObjects[i]);
        }

        return removedCount;
    }

    private static int RemoveMissingScriptsRecursive(GameObject target)
    {
        int removedCount = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(target);
        if (removedCount > 0)
        {
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(target);
        }

        for (int i = 0; i < target.transform.childCount; i++)
        {
            removedCount += RemoveMissingScriptsRecursive(target.transform.GetChild(i).gameObject);
        }

        return removedCount;
    }

    private static void CleanupBrokenTreeObjects()
    {
        GameObject roadSideTrees = GameObject.Find("RoadSideTrees");
        if (roadSideTrees == null)
        {
            return;
        }

        bool treePackageExists = AssetDatabase.IsValidFolder("Assets/Darth_Artisan/Free_Trees/Prefabs");
        bool resourceTreesExist = AssetDatabase.IsValidFolder(ResourcesTreeFolder);

        if (!treePackageExists && !resourceTreesExist)
        {
            Object.DestroyImmediate(roadSideTrees);
            return;
        }

        for (int i = roadSideTrees.transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = roadSideTrees.transform.GetChild(i).gameObject;
            if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child) > 0)
            {
                Object.DestroyImmediate(child);
            }
        }
    }

    [MenuItem("Lane Runner/Setup Car Model")]
    public static void SetupCarModelFromMenu()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Lane Runner: Stop Play mode before setting up the car model.");
            return;
        }

        RunnerUrpSetup.EnsureUrpPipelineAssets(false);
        RunnerCarAssetSetup.EnsureCarAssets();

        RunnerPlayer player = Object.FindObjectOfType<RunnerPlayer>();
        if (player != null)
        {
            RunnerCarBuilder.Build(player.transform);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Lane Runner: Car model setup complete.");
    }

    [MenuItem("Lane Runner/Rebuild Road")]
    public static void RebuildRoadFromMenu()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Lane Runner: Stop Play mode before rebuilding the road.");
            return;
        }

        RunnerUrpSetup.EnsureUrpPipelineAssets(false);
        EnsureRoadMaterialAssets();
        RunnerBootstrap.RebuildRoad();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Lane Runner: Road rebuilt.");
    }

    [InitializeOnLoadMethod]
    private static void RegisterEditorHooks()
    {
        EditorApplication.delayCall += TryAutoSetup;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode)
        {
            return;
        }

        EnsureRoadMaterialAssets();
        RunnerCarAssetSetup.EnsureCarAssets();
        EnsureTreeAssets();
        RunnerUrpSetup.EnsureUrpPipelineAssets(true);
    }

    private static void TryAutoSetup()
    {
        if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        if (Object.FindObjectOfType<RunnerGameManager>() != null)
        {
            return;
        }

        EnsureWhiteSpriteAsset();
        EnsureRoadMaterialAssets();
        RunnerCarAssetSetup.EnsureCarAssets();
        EnsureTreeAssets();
        RunnerUrpSetup.EnsureUrpPipelineAssets(false);
        RunnerBootstrap.SetupScene();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    public static void EnsureRoadMaterialAssets()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }

        if (!AssetDatabase.IsValidFolder(MaterialsFolder))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "RunnerMaterials");
        }

        CreateOrUpdateMaterial("Asphalt", new Color(0.17f, 0.17f, 0.19f));
        CreateOrUpdateMaterial("Shoulder", new Color(0.58f, 0.58f, 0.60f));
        CreateOrUpdateMaterial("Line", new Color(0.96f, 0.96f, 0.96f));
        EnsureRoadShaderIncluded();
        AssetDatabase.SaveAssets();
    }

    private static void EnsureRoadShaderIncluded()
    {
        Shader roadShader = Shader.Find("Universal Render Pipeline/Unlit");
        if (roadShader == null)
        {
            return;
        }

        SerializedObject graphicsSettings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
        SerializedProperty alwaysIncluded = graphicsSettings.FindProperty("m_AlwaysIncludedShaders");
        if (alwaysIncluded == null)
        {
            return;
        }

        for (int i = 0; i < alwaysIncluded.arraySize; i++)
        {
            if (alwaysIncluded.GetArrayElementAtIndex(i).objectReferenceValue == roadShader)
            {
                return;
            }
        }

        alwaysIncluded.InsertArrayElementAtIndex(alwaysIncluded.arraySize);
        alwaysIncluded.GetArrayElementAtIndex(alwaysIncluded.arraySize - 1).objectReferenceValue = roadShader;
        graphicsSettings.ApplyModifiedProperties();
    }

    public static void EnsureTreeAssets()
    {
        EnsureTreePrefabsInResources();
        EnsureTreeCatalog();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void EnsureTreeCatalog()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }

        RunnerTreeCatalog catalog = AssetDatabase.LoadAssetAtPath<RunnerTreeCatalog>(TreeCatalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<RunnerTreeCatalog>();
            AssetDatabase.CreateAsset(catalog, TreeCatalogPath);
        }

        List<GameObject> treePrefabs = new List<GameObject>();
        string[] treeNames = { "Oak_Tree", "Poplar_Tree", "Fir_Tree", "Palm_Tree" };

        for (int i = 0; i < treeNames.Length; i++)
        {
            string sourcePath = SourceTreeFolder + "/" + treeNames[i] + ".prefab";
            string resourcePath = ResourcesTreeFolder + "/" + treeNames[i] + ".prefab";

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath);
            if (prefab == null)
            {
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(resourcePath);
            }

            if (prefab != null && !treePrefabs.Contains(prefab))
            {
                treePrefabs.Add(prefab);
            }
        }

        catalog.treePrefabs = treePrefabs.ToArray();
        EditorUtility.SetDirty(catalog);
    }

    public static void EnsureTreePrefabsInResources()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }

        if (!AssetDatabase.IsValidFolder(ResourcesTreeFolder))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "RunnerTrees");
        }

        string[] treeNames = { "Oak_Tree", "Poplar_Tree", "Fir_Tree", "Palm_Tree" };
        for (int i = 0; i < treeNames.Length; i++)
        {
            string sourcePath = SourceTreeFolder + "/" + treeNames[i] + ".prefab";
            string targetPath = ResourcesTreeFolder + "/" + treeNames[i] + ".prefab";

            if (AssetDatabase.LoadAssetAtPath<GameObject>(targetPath) != null)
            {
                continue;
            }

            if (AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath) == null)
            {
                continue;
            }

            AssetDatabase.CopyAsset(sourcePath, targetPath);
        }
    }

    private static void CreateOrUpdateMaterial(string materialName, Color color)
    {
        string path = MaterialsFolder + "/" + materialName + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit")
            ?? Shader.Find("Unlit/Color")
            ?? Shader.Find("Sprites/Default");

        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            material.shader = shader;
        }

        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", color);
        }

        material.color = color;
        EditorUtility.SetDirty(material);
    }

    private static void EnsureWhiteSpriteAsset()
    {
        if (File.Exists(SpritePath))
        {
            return;
        }

        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }

        Texture2D texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }

        texture.SetPixels(pixels);
        texture.Apply();
        File.WriteAllBytes(SpritePath, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);

        AssetDatabase.Refresh();

        TextureImporter importer = AssetImporter.GetAtPath(SpritePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 100f;
            importer.SaveAndReimport();
        }
    }
}
