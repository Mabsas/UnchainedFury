using UnityEngine;

[DisallowMultipleComponent]
public class AcidVisuals : MonoBehaviour
{
    [Header("Color & Emission")]
    public Color acidColor = new Color(0.0f, 1.0f, 0.0f, 1f);   // bright green
    [Range(0f, 10f)] public float emissionIntensity = 3f;       // crank up for bloom

    [Header("Bubbles")]
    public Vector3 bubblesArea = new Vector3(1.0f, 0.2f, 1.0f);
    public float bubblesRate = 35f;
    public float bubblesLifetime = 1.3f;
    public float bubblesStartSize = 0.08f;
    public float bubblesUpwardSpeed = 0.6f;

    [Header("Toxic Fumes")]
    public Vector3 fumesArea = new Vector3(1.2f, 0.1f, 1.2f);
    public float fumesRate = 18f;
    public float fumesLifetime = 2.0f;
    public float fumesStartSize = 0.25f;
    public float fumesRiseSpeed = 0.3f;
    [Range(0f, 1f)] public float fumesStartAlpha = 0.25f;

    [Header("Lighting")]
    public bool addPointLight = true;
    public float lightRange = 3.5f;
    public float lightIntensity = 2.2f;
    public Vector3 lightOffset = new Vector3(0, 0.35f, 0);

    [Header("Flicker")]
    public bool flicker = true;
    public float flickerSpeed = 5f;
    [Range(0f, 1f)] public float flickerAmount = 0.25f;

    [Header("Audio (optional)")]
    public AudioClip bubbleLoop;
    [Range(0f, 1f)] public float audioVolume = 0.35f;

    Transform vfxRoot;
    Light pLight;
    float baseLightIntensity;

    void Awake()
    {
        // 1) Boost emission on any renderers so acid looks radioactive
        ApplyEmissionToAllRenderers();

        // 2) Create a VFX root (keeps your prefab tidy)
        vfxRoot = new GameObject("VFX").transform;
        vfxRoot.SetParent(transform, false);

        // 3) Bubbles (upward popping)
        CreateBubbles();

        // 4) Fumes (wispy rising haze)
        CreateFumes();

        // 5) Green point light with subtle flicker
        if (addPointLight)
        {
            var lightObj = new GameObject("AcidLight");
            lightObj.transform.SetParent(vfxRoot, false);
            lightObj.transform.localPosition = lightOffset;

            pLight = lightObj.AddComponent<Light>();
            pLight.type = LightType.Point;
            pLight.range = lightRange;
            pLight.intensity = lightIntensity;
            pLight.color = acidColor;
            baseLightIntensity = lightIntensity;
        }

        // 6) Optional bubbling loop
        if (bubbleLoop)
        {
            var a = gameObject.GetComponent<AudioSource>();
            if (!a) a = gameObject.AddComponent<AudioSource>();
            a.clip = bubbleLoop;
            a.loop = true;
            a.spatialBlend = 1f;
            a.minDistance = 1.2f;
            a.maxDistance = 8f;
            a.volume = audioVolume;
            a.Play();
        }


    }

    void Update()
    {
        if (flicker && pLight)
        {
            // Simple Perlin-noise flicker (stable and nice)
            float t = Time.time * flickerSpeed;
            float n = Mathf.PerlinNoise(t, t * 0.37f); // 0..1
            float f = Mathf.Lerp(1f - flickerAmount, 1f + flickerAmount, n);
            pLight.intensity = baseLightIntensity * f;
        }
    }

    void ApplyEmissionToAllRenderers()
    {
        var renderers = GetComponentsInChildren<Renderer>(true);
        foreach (var r in renderers)
        {
            // Use per-renderer instance so we don’t modify shared asset in edit time unexpectedly
            foreach (var mat in r.materials)
            {
                if (!mat) continue;

                // Try common emission keywords across pipelines
                if (mat.HasProperty("_EmissionColor"))
                {
                    Color final = acidColor * Mathf.LinearToGammaSpace(emissionIntensity);
                    mat.SetColor("_EmissionColor", final);
                    mat.EnableKeyword("_EMISSION");
                }
                // Tint base color too for consistency
                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", acidColor);
                else if (mat.HasProperty("_Color"))
                    mat.SetColor("_Color", acidColor);
            }
        }
    }

    void CreateBubbles()
    {
        var go = new GameObject("Bubbles");
        go.transform.SetParent(vfxRoot, false);

        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = bubblesLifetime;
        main.startSize = bubblesStartSize;
        main.startSpeed = bubblesUpwardSpeed;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = bubblesRate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = bubblesArea;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(acidColor, 0f),
                new GradientColorKey(acidColor, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.1f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(g);

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        var curve = new AnimationCurve(
            new Keyframe(0f, 0.6f),
            new Keyframe(0.7f, 1.0f),
            new Keyframe(1f, 0.0f)
        );
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = MakeSimpleUnlit(acidColor, 0.8f);
    }

    void CreateFumes()
    {
        var go = new GameObject("Fumes");
        go.transform.SetParent(vfxRoot, false);
        go.transform.localPosition = new Vector3(0, 0.05f, 0);

        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = fumesLifetime;
        main.startSpeed = fumesRiseSpeed;
        main.startSize = fumesStartSize;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = fumesRate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = fumesArea;

        var velocityOverLifetime = ps.velocityOverLifetime;
        velocityOverLifetime.enabled = true;
        velocityOverLifetime.space = ParticleSystemSimulationSpace.Local;
        velocityOverLifetime.x = new ParticleSystem.MinMaxCurve(-0.1f, 0.1f);
        velocityOverLifetime.z = new ParticleSystem.MinMaxCurve(-0.1f, 0.1f);

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient g = new Gradient();
        Color faint = new Color(acidColor.r, acidColor.g, acidColor.b, fumesStartAlpha);
        g.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(faint, 0f),
                new GradientColorKey(acidColor, 0.4f),
                new GradientColorKey(acidColor, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(fumesStartAlpha, 0f),
                new GradientAlphaKey(fumesStartAlpha * 0.6f, 0.4f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(g);

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        var curve = new AnimationCurve(
            new Keyframe(0f, 0.6f),
            new Keyframe(0.5f, 1.2f),
            new Keyframe(1f, 1.6f)
        );
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.25f;
        noise.frequency = 0.3f;
        noise.scrollSpeed = 0.2f;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingFudge = 2f;
        renderer.material = MakeSimpleUnlit(acidColor, fumesStartAlpha);
    }

    // Builds a very simple unlit, transparent material at runtime (works in Built-in/URP/HDRP unlit)
    Material MakeSimpleUnlit(Color tint, float alpha)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        if (!m.shader) m.shader = Shader.Find("Unlit/Color"); // fallback for Built-in
        Color c = new Color(tint.r, tint.g, tint.b, alpha);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        m.renderQueue = 3000; // Transparent
        return m;
    }

#if UNITY_EDITOR
    // Handy right-click action to build VFX in edit mode
    [ContextMenu("Rebuild VFX")]
    void RebuildVFX()
    {
        if (vfxRoot) DestroyImmediate(vfxRoot.gameObject);
        Awake();
        UnityEditor.EditorUtility.SetDirty(gameObject);
    }
#endif
}
