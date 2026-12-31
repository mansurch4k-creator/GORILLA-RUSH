
using UnityEngine;

public enum CosmeticSlot
{
    Head,
    Face,
    Back,
    Hands,
    Badge
}

[CreateAssetMenu(
    fileName = "NewCosmetic",
    menuName = "Gorilla Rush/Cosmetic"
)]
public class CosmeticItem : ScriptableObject
{
    [Header("Cosmetic Info")]
    public string cosmeticName = "New Cosmetic";

    public CosmeticSlot slot;

    [Header("Appearance")]
    public GameObject prefab;

    [Header("Shop")]
    [Min(0)]
    public int price = 100;

    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(cosmeticName)
            && prefab != null
            && price >= 0;
    }
}
