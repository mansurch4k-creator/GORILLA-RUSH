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
    menuName = "GORILLA RUSH/Cosmetic"
)]
public class CosmeticItem : ScriptableObject
{
    public string itemId;
    public string displayName;

    public CosmeticSlot slot;

    public GameObject prefab;

    public int coinPrice = 100;
}
