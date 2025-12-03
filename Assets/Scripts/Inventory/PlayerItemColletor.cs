using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemColletor : MonoBehaviour
{
    private InventoryController inventoryController;

    // Start is called before the first frame update
    void Start()
    {
        inventoryController = FindAnyObjectByType<InventoryController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            Item item = collision.GetComponent<Item>();
            if (item != null)
            {

            }
        }
    }
}
