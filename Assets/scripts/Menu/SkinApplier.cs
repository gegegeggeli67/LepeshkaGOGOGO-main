using System.Collections.Generic;
using UnityEngine;

public sealed class SkinApplier : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    [SerializeField] private Renderer[] targetRenderers;

    private readonly Dictionary<Renderer, Material[]> originalMaterials =
        new Dictionary<Renderer, Material[]>();
    private readonly List<Material> createdMaterials = new List<Material>();

    private void Awake()
    {
        CacheRenderers();
    }

    public void CacheRenderers()
    {
        if (targetRenderers == null || targetRenderers.Length == 0)
            targetRenderers = GetComponentsInChildren<Renderer>(true);

        originalMaterials.Clear();
        foreach (Renderer target in targetRenderers)
        {
            if (target != null && !originalMaterials.ContainsKey(target))
                originalMaterials.Add(target, target.sharedMaterials);
        }
    }

    public void Apply(LepeshkaSkin skin)
    {
        if (skin == null)
            return;

        if (originalMaterials.Count == 0)
            CacheRenderers();

        ReleaseCreatedMaterials();

        foreach (KeyValuePair<Renderer, Material[]> entry in originalMaterials)
        {
            Renderer target = entry.Key;
            if (target == null)
                continue;

            target.SetPropertyBlock(null);

            if (skin.MaterialOverride != null)
            {
                Material[] original = entry.Value;
                Material[] replacement = new Material[original.Length];
                for (int i = 0; i < replacement.Length; i++)
                {
                    replacement[i] = new Material(skin.MaterialOverride);
                    createdMaterials.Add(replacement[i]);
                }

                target.sharedMaterials = replacement;
            }
            else
            {
                target.sharedMaterials = entry.Value;
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                target.GetPropertyBlock(block);
                block.SetColor(BaseColorId, skin.Tint);
                block.SetColor(ColorId, skin.Tint);
                target.SetPropertyBlock(block);
            }
        }
    }

    private void ReleaseCreatedMaterials()
    {
        foreach (Material material in createdMaterials)
        {
            if (material == null)
                continue;

            if (Application.isPlaying)
                Destroy(material);
            else
                DestroyImmediate(material);
        }

        createdMaterials.Clear();
    }

    private void OnDestroy()
    {
        ReleaseCreatedMaterials();
    }
}
