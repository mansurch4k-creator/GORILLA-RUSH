using UnityEngine;
using System.Collections.Generic;

public class CosmeticsManager : MonoBehaviour
{
    public Transform headAnchor;
    public Transform faceAnchor;
    public Transform backAnchor;
    public Transform handAnchor;
    public Transform badgeAnchor;

    private Dictionary<CosmeticSlot, GameObject> equipped =
        new Dictionary<CosmeticSlot, GameObject>();

    public void Equip(CosmeticItem item)
    {
        if (item == null || item.prefab == null)
            return;

        Unequip(item.slot);

        Transform anchor = GetAnchor(item.slot);

        if (anchor == null)
            return;

        GameObject cosmetic =
            Instantiate(item.prefab, anchor);

        cosmetic.transform.localPosition = Vector3.zero;
        cosmetic.transform.localRotation = Quaternion.identity;

        equipped[item.slot] = cosmetic;
    }

    public void Unequip(CosmeticSlot slot)
    {
        if (equipped.ContainsKey(slot))
        {
            Destroy(equipped[slot]);
            equipped.Remove(slot);
        }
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
                return handAnchor;

            case CosmeticSlot.Badge:
                return badgeAnchor;
        }

        return null;
    }
}
