using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (originalParent == null)
            originalParent = transform.parent;

        // nếu kéo khỏi equipment → hủy trang bị
        EquipmentSlot eq = transform.parent.GetComponent<EquipmentSlot>();
        if (eq != null)
        {
            eq.RemoveItem();
        }

        GetComponent<ItemData>().originalParent = originalParent;

        transform.SetParent(transform.root);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.65f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        Slot originalSlot = originalParent.GetComponent<Slot>();

        // tìm slot thả vào
        Slot dropSlot = eventData.pointerEnter?.GetComponent<Slot>();
        EquipmentSlot equipSlot = eventData.pointerEnter?.GetComponent<EquipmentSlot>();

        //------------------------------
        // 1) TRƯỜNG HỢP TRANG BỊ
        //------------------------------
        if (equipSlot != null)
        {
            ItemData data = GetComponent<ItemData>();

            // Loại item không phù hợp slot
            if (data.itemType != equipSlot.slotType)
            {
                ReturnToOriginal();
                return;
            }

            // xóa item khỏi slot cũ
            originalSlot.currentItem = null;

            // nếu slot trang bị đang có item → trả về slot cũ
            if (equipSlot.currentItem != null)
            {
                equipSlot.currentItem.transform.SetParent(originalSlot.transform);
                originalSlot.currentItem = equipSlot.currentItem;
                originalSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }

            // đặt item mới
            transform.SetParent(equipSlot.transform);
            equipSlot.currentItem = gameObject;
            GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            // Cộng chỉ số
            GetComponent<ChỉSốTrangBị>()?.Equip();
            return;
        }

        //------------------------------
        // 2) Ô inventory thường
        //------------------------------
        if (dropSlot != null)
        {
            // nếu slot có item → swap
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

            // nếu từ equipment → trừ stat
            if (originalSlot is EquipmentSlot)
            {
                GetComponent<ChỉSốTrangBị>().UnEquip();
            }

            GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            return;
        }

        //------------------------------
        // 3) Không thả vào slot nào
        //------------------------------
        ReturnToOriginal();
    }

    void ReturnToOriginal()
    {
        transform.SetParent(originalParent);
        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }
}
