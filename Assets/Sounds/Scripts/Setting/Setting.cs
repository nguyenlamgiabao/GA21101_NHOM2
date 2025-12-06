using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Setting : MonoBehaviour
{
    public GameObject isOpenSetting;
    private SceneManager scene;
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
            Time.timeScale = 0f;
            if (SceneManager.GetActiveScene().name == "Menu")
                Time.timeScale = 1f;
            isOpenSetting.SetActive(isOpen);
        }
    }

    public void closeSetting()
    {
        isOpen = false;
        if (isOpenSetting != null)
        {
            Time.timeScale = 1f;
            isOpenSetting.SetActive(isOpen);
        }
    }
}
