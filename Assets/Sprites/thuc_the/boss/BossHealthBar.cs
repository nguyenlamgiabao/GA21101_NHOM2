using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    [Header("Boss Settings")]
    public AllBossHealth boss;          // Tham chiếu tới script Boss
    public Image healthFillImage;       // Image type = Filled

    [Header("UI Animation Settings")]
    public float fillSpeed = 0.5f;      // tốc độ fill lúc bắt đầu

    private float displayedFill = 0f;   // fill hiện tại trên UI
    private bool isFillRising = true;   // đang hiệu ứng tăng fill
    private float maxHealth;

    private void Start()
    {

        if (boss == null)
        {
            boss = GetComponent<AllBossHealth>();
        }

        maxHealth = boss.thisBossHealth;
        displayedFill = 0f;
        healthFillImage.fillAmount = 0f;
    }

    private void Update()
    {
        if (boss == null) return;

        if (isFillRising)
        {
            // hiệu ứng fill lúc bắt đầu
            displayedFill += fillSpeed * Time.deltaTime;
            if (displayedFill >= 1f)
            {
                displayedFill = 1f;
                isFillRising = false; // đã đầy, bắt đầu hiển thị máu thật
            }
        }
        else
        {
            // fill theo máu thật
            displayedFill = boss.thisBossHealth / maxHealth;
        }

        healthFillImage.fillAmount = displayedFill;
    }
}
