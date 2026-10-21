using UnityEngine;

[CreateAssetMenu(fileName = "LepeshkaSkin", menuName = "Lepeshka/Skin")]
public sealed class LepeshkaSkin : ScriptableObject
{
    [SerializeField] private string id = "classic";
    [SerializeField] private string displayName = "Классическая";
    [TextArea(2, 4)]
    [SerializeField] private string description = "Тёплая, румяная и готовая к приключениям.";
    [SerializeField] private string rarity = "Обычный";
    [SerializeField] private Color tint = Color.white;
    [SerializeField] private Material materialOverride;
    [Min(0)]
    [SerializeField] private int requiredCoins;
    [SerializeField] private bool unlockedByDefault;

    public string Id => id;
    public string DisplayName => displayName;
    public string Description => description;
    public string Rarity => rarity;
    public Color Tint => tint;
    public Material MaterialOverride => materialOverride;
    public int RequiredCoins => requiredCoins;
    public bool UnlockedByDefault => unlockedByDefault;
    public bool IsUnlocked => unlockedByDefault || GameProgress.TotalCoins >= requiredCoins;
}
