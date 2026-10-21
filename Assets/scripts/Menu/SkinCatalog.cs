using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LepeshkaSkinCatalog", menuName = "Lepeshka/Skin Catalog")]
public sealed class SkinCatalog : ScriptableObject
{
    private const string SelectedSkinKey = "Lepeshka.SelectedSkin";

    [SerializeField] private List<LepeshkaSkin> skins = new List<LepeshkaSkin>();

    public IReadOnlyList<LepeshkaSkin> Skins => skins;

    public LepeshkaSkin FindById(string id)
    {
        if (string.IsNullOrEmpty(id))
            return null;

        foreach (LepeshkaSkin skin in skins)
        {
            if (skin != null && skin.Id == id)
                return skin;
        }

        return null;
    }

    public int IndexOf(LepeshkaSkin skin)
    {
        return skin == null ? -1 : skins.IndexOf(skin);
    }

    public LepeshkaSkin GetSelectedOrFirstUnlocked()
    {
        LepeshkaSkin saved = FindById(PlayerPrefs.GetString(SelectedSkinKey, string.Empty));
        if (saved != null && saved.IsUnlocked)
            return saved;

        foreach (LepeshkaSkin skin in skins)
        {
            if (skin != null && skin.IsUnlocked)
                return skin;
        }

        return skins.Count > 0 ? skins[0] : null;
    }

    public bool TrySelect(LepeshkaSkin skin)
    {
        if (skin == null || !skin.IsUnlocked || !skins.Contains(skin))
            return false;

        PlayerPrefs.SetString(SelectedSkinKey, skin.Id);
        PlayerPrefs.Save();
        return true;
    }
}
