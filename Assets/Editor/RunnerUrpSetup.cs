#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class RunnerUrpSetup
{
    private const string SettingsFolder = "Assets/Settings";

    [InitializeOnLoadMethod]
    private static void Register()
    {
        EditorApplication.delayCall += () => EnsureUrpPipelineAssets(false);
    }

    [MenuItem("Lane Runner/Fix Render Pipeline")]
    public static void FixRenderPipelineFromMenu()
    {
        EnsureUrpPipelineAssets(true);
        RunnerSceneSetup.EnsureRoadMaterialAssets();
        RunnerCarAssetSetup.EnsureCarAssets();
        RunnerBootstrap.RebuildRoad();
        Debug.Log("Lane Runner: Render pipeline repaired. Press Play.");
    }

    public static void EnsureUrpPipelineAssets(bool forceRecreate)
    {
        if (Application.isPlaying && !forceRecreate)
        {
            return;
        }

        RenderPipelineAsset activePipeline = GraphicsSettings.defaultRenderPipeline;
        if (!forceRecreate && activePipeline != null)
        {
            ConvertTreeMaterialsToUrp();
            return;
        }

        EnsureSettingsFolder();

        UniversalRenderPipelineAsset performant = LoadOrCreatePipeline("Performant_PipelineAsset", forceRecreate);
        UniversalRenderPipelineAsset balanced = LoadOrCreatePipeline("Balanced_PipelineAsset", forceRecreate);
        UniversalRenderPipelineAsset highFidelity = LoadOrCreatePipeline("HighFidelity_PipelineAsset", forceRecreate);

        AssignPipelineToQuality(0, performant);
        AssignPipelineToQuality(1, balanced);
        AssignPipelineToQuality(2, highFidelity);
        AssignDefaultPipeline(highFidelity);
        ConvertTreeMaterialsToUrp();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void EnsureSettingsFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Settings"))
        {
            AssetDatabase.CreateFolder("Assets", "Settings");
        }
    }

    private static UniversalRenderPipelineAsset LoadOrCreatePipeline(string assetName, bool forceRecreate)
    {
        string pipelinePath = SettingsFolder + "/" + assetName + ".asset";
        string rendererPath = SettingsFolder + "/" + assetName + "_Renderer.asset";

        UniversalRenderPipelineAsset existing = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
        if (existing != null && !forceRecreate)
        {
            return existing;
        }

        if (existing != null)
        {
            AssetDatabase.DeleteAsset(pipelinePath);
        }

        UniversalRendererData existingRenderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
        if (existingRenderer != null)
        {
            AssetDatabase.DeleteAsset(rendererPath);
        }

        UniversalRendererData rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
        AssetDatabase.CreateAsset(rendererData, rendererPath);

        UniversalRenderPipelineAsset pipeline = UniversalRenderPipelineAsset.Create(rendererData);
        pipeline.name = assetName.Replace("_PipelineAsset", string.Empty);

        AssetDatabase.CreateAsset(pipeline, pipelinePath);
        EditorUtility.SetDirty(pipeline);
        EditorUtility.SetDirty(rendererData);
        return pipeline;
    }

    private static void AssignDefaultPipeline(RenderPipelineAsset pipeline)
    {
        GraphicsSettings.defaultRenderPipeline = pipeline;

        Object graphicsSettings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0];
        SerializedObject serializedGraphics = new SerializedObject(graphicsSettings);
        serializedGraphics.FindProperty("m_CustomRenderPipeline").objectReferenceValue = pipeline;
        serializedGraphics.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AssignPipelineToQuality(int qualityIndex, RenderPipelineAsset pipeline)
    {
        Object qualitySettings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0];
        SerializedObject serializedQuality = new SerializedObject(qualitySettings);
        SerializedProperty levels = serializedQuality.FindProperty("m_QualitySettings");
        SerializedProperty level = levels.GetArrayElementAtIndex(qualityIndex);
        level.FindPropertyRelative("customRenderPipeline").objectReferenceValue = pipeline;
        serializedQuality.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void ConvertTreeMaterialsToUrp()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null)
        {
            return;
        }

        string[] materialGuids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/Darth_Artisan", "Assets/Resources/RunnerTrees" });
        for (int i = 0; i < materialGuids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(materialGuids[i]);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null || material.shader == null)
            {
                continue;
            }

            if (material.shader.name.StartsWith("Universal Render Pipeline"))
            {
                continue;
            }

            Color color = material.color;
            Texture mainTexture = material.mainTexture;
            material.shader = urpLit;

            if (mainTexture != null)
            {
                material.SetTexture("_BaseMap", mainTexture);
                material.mainTexture = mainTexture;
            }

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            EditorUtility.SetDirty(material);
        }
    }
}
#endif
