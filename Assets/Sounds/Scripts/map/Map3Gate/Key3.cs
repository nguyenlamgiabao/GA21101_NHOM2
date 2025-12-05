using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Key3 : MonoBehaviour
{
    public TextMeshProUGUI PressEText;
    public GameObject pressEObj;

    public float TimeShowEndText = 1f;
    public bool isEndTimeShowEndText = false;

    private bool isPlayerIn = false;

    private void Update()
    {
        // Player đứng trong vùng → mới cho nhấn E
        if (isPlayerIn && Input.GetKeyDown(KeyCode.E))
        {
            PressEText.text = "Bạn đã nhặt quả cầu mana!";
            isEndTimeShowEndText = true;

            // Cho phép cái thứ 2 trở đi xuất hiện
            FindAnyObjectByType<BiaDa>().AllowIndex = 1;

            // Ẩn vật phẩm
            Destroy(gameObject, TimeShowEndText);
        }

        // Đếm thời gian tắt text
        if (isEndTimeShowEndText)
        {
            TimeShowEndText -= Time.deltaTime;

            if (TimeShowEndText <= 0f)
            {
                if (PressEText != null) PressEText.text = "";
                if (pressEObj != null) pressEObj.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerIn = true;

            if (pressEObj != null)
            {
                pressEObj.SetActive(true);
                PressEText.text = "Ấn E để nhặt!";
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerIn = false;

            if (pressEObj != null)
            {
                pressEObj.SetActive(false);
                PressEText.text = "";
            }
        }
    }
}
