using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirePet : MonoBehaviour
{
    [Header("References")]
    public Transform lookPoint;     // Điểm cần bám theo (con của player)

    [Header("Settings")]
    public float moveSpeed = 1f;    // Tốc độ bay theo
    public float rotateSpeed = 10f; // Tốc độ xoay mượt

    private Animator animator;
    private void Start()
    {
        animator = GetComponent<Animator>();
    }
    private void Update()
    {
        if (lookPoint == null) return;

        // 1️⃣ Di chuyển mượt về vị trí của lookPoint
        transform.position = Vector2.Lerp(
            transform.position,
            lookPoint.position,
            moveSpeed * Time.deltaTime
        );

        // 2️⃣ Tính hướng từ object tới lookPoint
        Vector2 direction = (lookPoint.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 3️⃣ Xoay mượt về hướng đó
        animator.SetBool("isMove", transform.position != lookPoint.position);
        if (transform.position != lookPoint.position)
        { 
            Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                rotateSpeed * Time.deltaTime
            );
        }
    }
}
