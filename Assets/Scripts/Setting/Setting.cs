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

        // Dừng game nếu không phải Menu
        if (SceneManager.GetActiveScene().name != "Menu")
            Time.timeScale = 0f;

        // Tắt script điều khiển player
        Player player = FindObjectOfType<Player>();
        if (player != null)
            player.enabled = false;

        isOpenSetting.SetActive(true);
    }

    public void closeSetting()
    {
        isOpen = false;
        if (isOpenSetting != null)
        {
            Time.timeScale = 1f;
            Player player = FindObjectOfType<Player>();
            if (player != null)
                player.enabled = true;

            isOpenSetting.SetActive(isOpen);
        }
    }
}
