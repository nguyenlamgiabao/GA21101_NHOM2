using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;

    // Start is called before the first frame update
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (originalParent == null)
        {
            originalParent = transform.parent;
        }
        GetComponent<ItemData>().originalParent = originalParent;    // <-- FIX QUAN TRỌNG

        transform.SetParent(transform.root);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position; //Follow the mouse
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        // Thử lấy Slot thường
        Slot dropSlot = eventData.pointerEnter?.GetComponent<Slot>();

        // Nếu không phải Slot thì thử lấy EquipmentSlot
        EquipmentSlot equipSlot = null;
        if (dropSlot == null)
            equipSlot = eventData.pointerEnter?.GetComponent<EquipmentSlot>();

        Slot originalSlot = originalParent.GetComponent<Slot>();

        // Nếu thả vào EquipmentSlot
        if (equipSlot != null)
        {
            ItemData item = GetComponent<ItemData>();

            // Kiểm tra loại item có phù hợp slot không
            if (item.itemType == equipSlot.slotType)
            {
                // -------------------------
                // 1) XÓA ITEM KHỎI SLOT CŨ
                // -------------------------
                originalSlot.currentItem = null;

                // -------------------------
                // 2) Nếu slot trang bị đang có item
                //    -> Trả về slot cũ
                // -------------------------
                if (equipSlot.currentItem != null)
                {
                    equipSlot.currentItem.transform.SetParent(originalSlot.transform);
                    originalSlot.currentItem = equipSlot.currentItem;
                    originalSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                }

                // -------------------------
                // 3) Đặt item mới vào equipment
                // -------------------------
                transform.SetParent(equipSlot.transform);
                equipSlot.currentItem = gameObject;

                GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                // GỌI EQUIP — TRUYỀN STAT 
                GetComponent<ChỉSốTrangBị>()?.Equip();

                return;
            }
            else
            {
                // loại không hợp
                transform.SetParent(originalParent);
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                return;
            }
        }

        // Nếu thả vào Slot thường (inventory)
        if (dropSlot != null)
        {
            if (dropSlot.currentItem != null)
            {
                dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                originalSlot.currentItem = dropSlot.currentItem;
                originalSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }
            else
            {
                originalSlot.currentItem = null;
            }

            transform.SetParent(dropSlot.transform);
            dropSlot.currentItem = gameObject;


            if (originalSlot is EquipmentSlot)
            {
                // GỌI UNEQUIP — TRUYỀN STAT 
                GetComponent<ChỉSốTrangBị>()?.UnEquip();
            }
        }
        else
        {
            transform.SetParent(originalParent);
        }

        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }


}

