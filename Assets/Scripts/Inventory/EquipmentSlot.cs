using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlot : MonoBehaviour
{
    public EquipmentSlotType slotType;   // Head / Chest / Legs...
    public GameObject currentItem;       // Item đang được trang bị trong slot này
}
public enum EquipmentSlotType
{
    Head,
    Chest,
    Legs,
    Hands,
    Necklace,
    Ring
}
