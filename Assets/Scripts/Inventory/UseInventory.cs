using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UseInventory : MonoBehaviour
{
    public GameObject CanvasInventory;
    private bool isOpen = false;
    void Start()
    {
        CanvasInventory.SetActive(isOpen);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            isOpen = !isOpen;
            CanvasInventory.SetActive(isOpen);
        }
    }   
}
