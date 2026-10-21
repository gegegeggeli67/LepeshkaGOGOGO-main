using UnityEngine;

[DisallowMultipleComponent]
public sealed class LepeshkaHeatState : MonoBehaviour
{
    private Renderer[] renderers;
    private Material[][] renderMaterials;
    private Color[][] originalColors;
    private string[][] colorProperties;
    private bool capturedAppearance;
    private float lastAppliedHeat = -1f;

    private void Awake()
    {
        CaptureOriginalAppearance();
    }

    public void SetHeatLevel(float normalizedHeat)
    {
        if (!capturedAppearance)
        {
            CaptureOriginalAppearance();
        }

        float heat = Mathf.Clamp01(normalizedHeat);
        if (Mathf.Abs(heat - lastAppliedHeat) < 0.001f)
        {
            return;
        }

        lastAppliedHeat = heat;
        for (int rendererIndex = 0; rendererIndex < renderMaterials.Length; rendererIndex++)
        {
            Material[] materials = renderMaterials[rendererIndex];
            for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
            {
                Material material = materials[materialIndex];
                if (material == null || string.IsNullOrEmpty(colorProperties[rendererIndex][materialIndex]))
                {
                    continue;
                }

                Color original = originalColors[rendererIndex][materialIndex];
                material.SetColor(colorProperties[rendererIndex][materialIndex], GetToastedColor(original, heat));
            }
        }
    }

    public void ResetAppearance()
    {
        SetHeatLevel(0f);
    }

    private void CaptureOriginalAppearance()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        renderMaterials = new Material[renderers.Length][];
        originalColors = new Color[renderers.Length][];
        colorProperties = new string[renderers.Length][];

        for (int rendererIndex = 0; rendererIndex < renderers.Length; rendererIndex++)
        {
            Renderer renderer = renderers[rendererIndex];
            if (renderer is ParticleSystemRenderer)
            {
                renderMaterials[rendererIndex] = new Material[0];
                originalColors[rendererIndex] = new Color[0];
                colorProperties[rendererIndex] = new string[0];
                continue;
            }

            Material[] materials = renderer.materials;
            renderMaterials[rendererIndex] = materials;
            originalColors[rendererIndex] = new Color[materials.Length];
            colorProperties[rendererIndex] = new string[materials.Length];

            for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
            {
                Material material = materials[materialIndex];
                if (material == null)
                {
                    continue;
                }

                string property = material.HasProperty("_BaseColor")
                    ? "_BaseColor"
                    : material.HasProperty("_Color") ? "_Color" : string.Empty;
                colorProperties[rendererIndex][materialIndex] = property;
                if (!string.IsNullOrEmpty(property))
                {
                    originalColors[rendererIndex][materialIndex] = material.GetColor(property);
                }
            }
        }

        capturedAppearance = true;
        lastAppliedHeat = -1f;
    }

    private static Color GetToastedColor(Color original, float heat)
    {
        float lightToast = Mathf.InverseLerp(0.08f, 0.32f, heat);
        Color result = Color.Lerp(original, new Color(1f, 0.68f, 0.34f, original.a), lightToast * 0.4f);

        float goldenBrown = Mathf.InverseLerp(0.34f, 0.68f, heat);
        result = Color.Lerp(result, new Color(0.58f, 0.27f, 0.09f, original.a), goldenBrown * 0.72f);

        float charred = Mathf.InverseLerp(0.72f, 1f, heat);
        result = Color.Lerp(result, new Color(0.1f, 0.075f, 0.055f, original.a), charred * 0.94f);
        result.a = original.a;
        return result;
    }
}
