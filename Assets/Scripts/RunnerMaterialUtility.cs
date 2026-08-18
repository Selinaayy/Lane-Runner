using UnityEngine;
using UnityEngine.Rendering;

public static class RunnerMaterialUtility
{
    private static Material shaderTemplate;

    public static Material CreateColorMaterial(Color color)
    {
        return CreateVisibleMaterial(color);
    }

    public static Material CreateVisibleMaterial(Color color)
    {
        Material fromTemplate = CreateFromTemplate(color);
        if (fromTemplate != null)
        {
            return fromTemplate;
        }

        return CreateMaterial(color, preferUnlit: true);
    }

    public static Material LoadRoadMaterial(string materialName, Color fallbackColor)
    {
        Material savedMaterial = Resources.Load<Material>("RunnerMaterials/" + materialName);
        if (IsValidMaterial(savedMaterial))
        {
            Material instance = new Material(savedMaterial);
            ApplyColor(instance, fallbackColor);
            return instance;
        }

        return CreateVisibleMaterial(fallbackColor);
    }

    public static bool IsValidMaterial(Material material)
    {
        if (material == null || material.shader == null)
        {
            return false;
        }

        string shaderName = material.shader.name;
        if (shaderName.Contains("InternalError") || shaderName.Contains("Hidden/"))
        {
            return false;
        }

        if (GraphicsSettings.currentRenderPipeline != null)
        {
            return shaderName.StartsWith("Universal Render Pipeline/")
                || shaderName.StartsWith("Shader Graphs/");
        }

        return true;
    }

    private static Material CreateFromTemplate(Color color)
    {
        EnsureShaderTemplate();
        if (shaderTemplate == null || !IsValidMaterial(shaderTemplate))
        {
            return null;
        }

        Material material = new Material(shaderTemplate);
        ApplyColor(material, color);
        return material;
    }

    private static void EnsureShaderTemplate()
    {
        if (shaderTemplate != null)
        {
            return;
        }

        shaderTemplate = Resources.Load<Material>("RunnerMaterials/Asphalt");
        if (shaderTemplate == null)
        {
            shaderTemplate = Resources.Load<Material>("RunnerMaterials/Line");
        }
    }

    private static Material CreateMaterial(Color color, bool preferUnlit)
    {
        Shader shader = FindShader(preferUnlit);
        if (shader == null)
        {
            Debug.LogWarning("Lane Runner: No compatible shader found for road materials.");
            return null;
        }

        Material material = new Material(shader);
        ApplyColor(material, color);
        return material;
    }

    private static void ApplyColor(Material material, Color color)
    {
        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", color);
        }

        material.color = color;
    }

    private static Shader FindShader(bool preferUnlit)
    {
        EnsureShaderTemplate();
        if (shaderTemplate != null && shaderTemplate.shader != null)
        {
            return shaderTemplate.shader;
        }

        string[] shaderNames = preferUnlit
            ? new[]
            {
                "Universal Render Pipeline/Unlit",
                "Universal Render Pipeline/Lit",
                "Sprites/Default",
                "Unlit/Color"
            }
            : new[]
            {
                "Universal Render Pipeline/Unlit",
                "Universal Render Pipeline/Lit",
                "Unlit/Color",
                "Standard"
            };

        for (int i = 0; i < shaderNames.Length; i++)
        {
            Shader shader = Shader.Find(shaderNames[i]);
            if (shader != null)
            {
                return shader;
            }
        }

        return null;
    }

    public static Material CreateTexturedMaterial(Texture2D texture)
    {
        EnsureShaderTemplate();
        Shader shader = shaderTemplate != null ? shaderTemplate.shader : null;
        shader ??= Shader.Find("Universal Render Pipeline/Unlit");
        shader ??= Shader.Find("Sprites/Default");

        if (shader == null)
        {
            return null;
        }

        Material material = new Material(shader);
        material.mainTexture = texture;

        if (material.HasProperty("_BaseMap"))
        {
            material.SetTexture("_BaseMap", texture);
        }

        return material;
    }
}
