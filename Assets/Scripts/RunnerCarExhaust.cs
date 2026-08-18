using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class RunnerCarExhaust : MonoBehaviour
{
    private void Awake()
    {
        Configure(GetComponent<ParticleSystem>());
    }

    public static void Configure(ParticleSystem particles)
    {
        if (particles == null)
        {
            return;
        }

        var main = particles.main;
        main.loop = true;
        main.playOnAwake = true;
        main.startLifetime = 1.1f;
        main.startSpeed = 1.1f;
        main.startSize = 0.22f;
        main.startColor = new Color(0.8f, 0.8f, 0.8f, 0.4f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = -0.04f;
        main.maxParticles = 40;

        var emission = particles.emission;
        emission.rateOverTime = 18f;

        var shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 6f;
        shape.radius = 0.03f;
        shape.position = Vector3.zero;
        shape.rotation = Vector3.zero;

        var colorOverLifetime = particles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(0.85f, 0.85f, 0.85f), 0f),
                new GradientColorKey(new Color(0.55f, 0.55f, 0.55f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0.4f, 0f),
                new GradientAlphaKey(0f, 1f)
            });
        colorOverLifetime.color = gradient;

        var sizeOverLifetime = particles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.4f, 1f, 1.4f));

        ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = CreateSmokeMaterial();
    }

    private static Material CreateSmokeMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit")
            ?? Shader.Find("Particles/Standard Unlit")
            ?? Shader.Find("Sprites/Default");

        Material material = new Material(shader);
        material.color = new Color(0.85f, 0.85f, 0.85f, 0.4f);

        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", material.color);
        }

        return material;
    }
}
