using UnityEngine;

public enum CosmeticSlot
{
    Head,
    Face,
    Back,
    Hands,
    Badge
}

[CreateAssetMenu(fileName = "NewCosmetic", menuName = "Gorilla Rush/Cosmetic")]
public class CosmeticItem : ScriptableObject
{
    public string cosmeticName;
    public CosmeticSlot slot;
    public GameObject prefab;
    public int price;
}
