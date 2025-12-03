using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{

    private ItemDictionary itemDictionary;

    [Header("Inventory Settings")]
    public GameObject inventoryPanel;   // Bảng điều khiển kho hàng
    public GameObject slotPrefab;       // Prefab của ô kho hàng
    public int slotcount;
    public GameObject[] itemPriefabs; // Mảng các prefab của vật phẩm


    // Start is called before the first frame update
    void Start()
    {
        itemDictionary = FindObjectOfType<ItemDictionary>();
        SpawnSlots();
    }

    private void SpawnSlots()
    {
        // Xóa sạch slot cũ (nếu load lại hoặc mở inventory nhiều lần)
        foreach (Transform child in inventoryPanel.transform)
        {
            Destroy(child.gameObject);
        }

        // Tạo slot mới
        for (int i = 0; i < slotcount; i++)
        {
            Instantiate(slotPrefab, inventoryPanel.transform);
        }
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> saveData = new List<InventorySaveData>(); // luôn tạo list mới

        for (int i = 0; i < inventoryPanel.transform.childCount; i++)
        {
            Slot slot = inventoryPanel.transform.GetChild(i).GetComponent<Slot>();

            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();

                saveData.Add(new InventorySaveData
                {
                    itemID = item.itemID,
                    slotIndex = i
                });
            }
        }

        return saveData;
    }


    public void SetInventoryItems(List<InventorySaveData> loadedData)
    {
        // Xóa item cũ nếu có
        foreach (Transform slot in inventoryPanel.transform)
        {
            Slot s = slot.GetComponent<Slot>();
            if (s.currentItem != null)
            {
                Destroy(s.currentItem);
                s.currentItem = null;
            }
        }

        // Load item vào slot
        foreach (var data in loadedData)
        {
            Transform slotTransform = inventoryPanel.transform.GetChild(data.slotIndex);
            Slot slot = slotTransform.GetComponent<Slot>();

            GameObject prefab = itemDictionary.GetItemPrefab(data.itemID);
            GameObject newItem = Instantiate(prefab, slotTransform);

            slot.currentItem = newItem;
        }
    }
}