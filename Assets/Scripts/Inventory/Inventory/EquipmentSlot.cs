using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlot : MonoBehaviour
{
    public EquipmentSlotType slotType;   // Head / Chest / Legs...
    public GameObject currentItem;       // Item đang được trang bị trong slot này

    public void RemoveItem()
    {
        if (currentItem != null)
        {
            currentItem.GetComponent<ChỉSốTrangBị>()?.UnEquip();
            currentItem = null;
        }
    }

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
