using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThangMay : MonoBehaviour
{
    [Header("Move Settings")]
    public float topY = 3f;
    public float bottomY = 0f;

    public float minSpeed = 1f;   // tốc bắt đầu
    public float maxSpeed = 6f;   // tốc nhanh nhất

    [Header("UI")]
    public GameObject pressHTip;

    private bool isPlayerInside = false;
    private bool isMoving = false;
    private bool isUp = false;

    private float targetY = 0f;
    private float startY = 0f;
    private float totalDistance = 0f;

    private void Start()
    {
        pressHTip.SetActive(false);
        targetY = bottomY;
    }

    private void Update()
    {
        if (isMoving)
        {
            float currentY = transform.position.y;
            float remaining = Mathf.Abs(currentY - targetY);
            float half = totalDistance * 0.5f;

            float currentSpeed;

            if (remaining > half)
            {
                // Nửa đầu → tăng dần từ min → max
                float t = 1f - (remaining - half) / half; // 0 → 1
                currentSpeed = Mathf.Lerp(minSpeed, maxSpeed, t);
            }
            else
            {
                // Nửa sau → giữ tốc max
                currentSpeed = maxSpeed;
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                new Vector3(transform.position.x, targetY, transform.position.z),
                currentSpeed * Time.deltaTime
            );

            if (Mathf.Abs(currentY - targetY) < 0.01f)
                isMoving = false;

            return; // không hiện UI khi đang chạy
        }

        // UI
        if (isPlayerInside)
        {
            pressHTip.SetActive(true);

            if (Input.GetKeyDown(KeyCode.H))
            {
                pressHTip.SetActive(false);
                isUp = !isUp;

                startY = transform.position.y;
                targetY = isUp ? topY : bottomY;
                totalDistance = Mathf.Abs(startY - targetY);

                isMoving = true;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            isPlayerInside = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerInside = false;
            pressHTip.SetActive(false);
        }
    }
}
