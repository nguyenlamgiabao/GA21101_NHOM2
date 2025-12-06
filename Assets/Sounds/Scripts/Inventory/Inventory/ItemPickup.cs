using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public string itemID; // hoặc WeaponData nếu dùng ScriptableObject
    private bool playerInRange = false;

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            PlayerInventory.instance.PickupWeapon(itemID);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player"))
            playerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D c)
    {
        if (c.CompareTag("Player"))
            playerInRange = false;
    }
}
