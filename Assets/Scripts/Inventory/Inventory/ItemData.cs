using UnityEngine;

public class ItemData : MonoBehaviour
{
    public EquipmentSlotType itemType;   // Head / Chest / Hands...
    public Transform originalParent;     // Inventory slot để trả về khi kéo sai
}