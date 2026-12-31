
using UnityEngine;

public class CosmeticsManager : MonoBehaviour
{
    [Header("Cosmetic Anchors")]
    public Transform headAnchor;
    public Transform faceAnchor;
    public Transform backAnchor;
    public Transform handsAnchor;
    public Transform badgeAnchor;

    public void EquipCosmetic(CosmeticItem item)
    {
        if (item == null || !item.IsValid())
            return;

        Transform anchor = GetAnchor(item.slot);

        if (anchor == null)
            return;

        ClearSlot(anchor);

        GameObject cosmetic = Instantiate(
            item.prefab,
            anchor
        );

        cosmetic.transform.localPosition = Vector3.zero;
        cosmetic.transform.localRotation = Quaternion.identity;
        cosmetic.transform.localScale = Vector3.one;
    }

    public void UnequipCosmetic(CosmeticSlot slot)
    {
        Transform anchor = GetAnchor(slot);

        if (anchor != null)
            ClearSlot(anchor);
    }

    Transform GetAnchor(CosmeticSlot slot)
    {
        switch (slot)
        {
            case CosmeticSlot.Head:
                return headAnchor;

            case CosmeticSlot.Face:
                return faceAnchor;

            case CosmeticSlot.Back:
                return backAnchor;

            case CosmeticSlot.Hands:
                return handsAnchor;

            case CosmeticSlot.Badge:
                return badgeAnchor;

            default:
                return null;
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
