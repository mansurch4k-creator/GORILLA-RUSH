using UnityEngine;

public class CosmeticsManager : MonoBehaviour
{
    public Transform headAnchor;
    public Transform faceAnchor;
    public Transform backAnchor;
    public Transform handsAnchor;

    public void EquipCosmetic(CosmeticItem item)
    {
        if (item == null || item.prefab == null) return;

        Transform anchor = GetAnchor(item.slot);
        if (anchor == null) return;

        ClearSlot(anchor);

        GameObject cosmetic = Instantiate(item.prefab, anchor);
        cosmetic.transform.localPosition = Vector3.zero;
        cosmetic.transform.localRotation = Quaternion.identity;
        cosmetic.transform.localScale = Vector3.one;
    }

    Transform GetAnchor(CosmeticSlot slot)
    {
        switch (slot)
        {
            case CosmeticSlot.Head: return headAnchor;
            case CosmeticSlot.Face: return faceAnchor;
            case CosmeticSlot.Back: return backAnchor;
            case CosmeticSlot.Hands: return handsAnchor;
            default: return null;
        }
    }

    void ClearSlot(Transform anchor)
    {
        for (int i = anchor.childCount - 1; i >= 0; i--)
        {
            Destroy(anchor.GetChild(i).gameObject);
        }
    }
}
