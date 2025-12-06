using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UseInventory : MonoBehaviour
{

    public GameObject CanvasInventory;
    private bool isOpen = false;
    void Start()
    {
        if (CanvasInventory != null)
        {
            CanvasInventory.SetActive(isOpen);
        }
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            if (isOpen)
            {
                CloseInventoryEnableAttack();
            }
            else
            {
                OpenInventoryDisableAttack();
            }
        }
    }

    // MỞ TÚI ĐỒ PLAYER SẼ KHÔNG TẤN CÔNG ĐƯỢC
    public void OpenInventoryDisableAttack()
    {
        isOpen = true;
        if (CanvasInventory != null)
        {
            CanvasInventory.SetActive(isOpen);
        }
        // Disable player attack here
        PlayerAttack playerAttack = FindObjectOfType<PlayerAttack>();
        if (playerAttack != null)
        {
            playerAttack.enabled = false;
        }

    }

    public void CloseInventoryEnableAttack()
    {
        isOpen = false;
        CanvasInventory.SetActive(isOpen);
        // Enable player attack here
        PlayerAttack playerAttack = FindObjectOfType<PlayerAttack>();
        if (playerAttack != null)
        {
            playerAttack.enabled = true;
        }
    }
}
