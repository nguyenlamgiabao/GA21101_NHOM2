using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Index : MonoBehaviour
{
    public GameObject isOpenIndex;
    private bool isOpen = false;

    void Start()
    {
        if (isOpenIndex != null)
        {
            isOpenIndex.SetActive(isOpen);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (isOpen)
            {
                closeIndex();
            }
            else
            {
                openIndex();
            }
        }
    }

    public void openIndex()
    {
        isOpen = true;

        Time.timeScale = 0f;

        // Tắt script điều khiển player
        Player player = FindObjectOfType<Player>();
        if (player != null)
            player.enabled = false;

        isOpenIndex.SetActive(true);
    }

    public void closeIndex()
    {
        isOpen = false;
        if (isOpenIndex != null)
        {
            Time.timeScale = 1f;

            Player player = FindObjectOfType<Player>();
            if (player != null)
                player.enabled = true;

            isOpenIndex.SetActive(isOpen);
        }
    }
}
