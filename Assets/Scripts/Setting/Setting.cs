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

    public void openSetting()
    {
        if (isOpenSetting != null)
        {
            isOpen = !isOpen; // đảo trạng thái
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
