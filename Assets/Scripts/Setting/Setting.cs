using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Setting : MonoBehaviour
{
    public GameObject isOpenSetting;
    private bool isOpen = false;

    void Start()
    {
        if (isOpenSetting != null)
        {
            isOpenSetting.SetActive(isOpen);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isOpen)
            {
                closeSetting();
            }
            else
            {
                openSetting();
            }
        }
    }

    public void openSetting()
    {
        isOpen = true;
        if (isOpenSetting != null)
        {
            isOpenSetting.SetActive(isOpen);
        }
    }

    public void closeSetting()
    {
        isOpen = false;
        if (isOpenSetting != null)
        {
            isOpenSetting.SetActive(isOpen);
        }
    }
}
