using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    [Header("Inventory Settings")]
    public GameObject inventoryPanel;   // Bảng điều khiển kho hàng
    public GameObject slotPrefab;       // Prefab của ô kho hàng
    public int slotcount;
    public GameObject[] itemPriefabs; // Mảng các prefab của vật phẩm


    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < slotcount; i++)
        {
            Slot slot = Instantiate(slotPrefab, inventoryPanel.transform).GetComponent<Slot>();
            slot.name = "Slot " + i; // Đặt tên cho ô kho hàng
            // Bạn có thể thêm logic để gán vật phẩm vào ô kho hàng nếu cần
            if (i < itemPriefabs.Length)
            {
                GameObject item = Instantiate(itemPriefabs[i], slot.transform);
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Đặt vị trí của vật phẩm trong ô
                slot.currentItem = item; // Gán vật phẩm vào ô kho hàng
            }
            else
            {
                slot.currentItem = null; // Nếu không có vật phẩm, gán là null
            }
        }
    }


}