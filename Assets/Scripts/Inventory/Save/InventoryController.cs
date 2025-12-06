using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary;

    [Header("Inventory Settings")]
    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotcount;

    void Awake()
    {
        itemDictionary = FindObjectOfType<ItemDictionary>();
    }

    void Start()
    {
        SpawnSlots();
    }

    private void SpawnSlots()
    {
        if (inventoryPanel == null) return;

        foreach (Transform child in inventoryPanel.transform)
            Destroy(child.gameObject);

        for (int i = 0; i < slotcount; i++)
            Instantiate(slotPrefab, inventoryPanel.transform);
    }

    public bool AddItem(GameObject itemPrefab)
    {
        if (itemPrefab.GetComponent<Item>() == null)
        {
            Debug.LogError("Prefab này chưa gắn component Item!");
            return false;
        }

        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem == null)
            {
                GameObject newItem = Instantiate(itemPrefab, slotTransform);
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = newItem;
                return true;
            }
        }

        Debug.Log("Kho đầy, không thể thêm vật phẩm mới.");
        return false;
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>();

        if (inventoryPanel == null)
        {
            Debug.LogWarning("InventoryPanel chưa gán!");
            return invData;
        }

        for (int i = 0; i < inventoryPanel.transform.childCount; i++)
        {
            Transform slotTransform = inventoryPanel.transform.GetChild(i);
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot == null) continue;

            if (slot.currentItem == null) continue;

            Item item = slot.currentItem.GetComponent<Item>();
            if (item == null)
            {
                Debug.LogWarning($"Slot {i}: currentItem không có component Item");
                continue;
            }

            invData.Add(new InventorySaveData
            {
                itemID = item.itemID,
                slotIndex = i
            });
        }

        return invData;
    }

    public void SetInventoryItems(List<InventorySaveData> loadedData)
    {
        if (inventoryPanel == null || itemDictionary == null)
        {
            Debug.LogError("InventoryPanel hoặc ItemDictionary chưa gán!");
            return;
        }

        // Xóa item cũ
        foreach (Transform slot in inventoryPanel.transform)
        {
            Slot s = slot.GetComponent<Slot>();
            if (s?.currentItem != null)
            {
                Destroy(s.currentItem);
                s.currentItem = null;
            }
        }

        // Load item mới
        foreach (var data in loadedData)
        {
            if (data.slotIndex < 0 || data.slotIndex >= inventoryPanel.transform.childCount)
            {
                Debug.LogWarning("Slot index không hợp lệ: " + data.slotIndex);
                continue;
            }

            Transform slotTransform = inventoryPanel.transform.GetChild(data.slotIndex);
            Slot slot = slotTransform.GetComponent<Slot>();
            GameObject prefab = itemDictionary.GetItemPrefab(data.itemID);

            if (prefab == null)
            {
                Debug.LogError("Không tìm thấy prefab cho itemID: " + data.itemID);
                continue;
            }

            GameObject newItem = Instantiate(prefab, slotTransform);
            newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            slot.currentItem = newItem;
        }
    }
}
