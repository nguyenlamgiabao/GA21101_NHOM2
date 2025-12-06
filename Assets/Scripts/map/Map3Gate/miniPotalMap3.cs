using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class miniPotalMap3 : MonoBehaviour
{
    public Transform teleportTarget;   // chỗ dịch chuyển tới
    public Transform player;           // player
    public TextMeshProUGUI hintText;   // Text "Ấn E..."

    private bool isPlayerIn = false;

    void Start()
    {
        if (hintText != null)
            hintText.gameObject.SetActive(false);

        // nếu chưa gán player thì tự tìm
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (isPlayerIn && Input.GetKeyDown(KeyCode.E))
        {
            player.position = teleportTarget.position;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerIn = true;
            if (hintText != null)
            {
                hintText.text = "Ấn E để dịch chuyển";
                hintText.gameObject.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerIn = false;
            if (hintText != null)
                hintText.gameObject.SetActive(false);
        }
    }
}
