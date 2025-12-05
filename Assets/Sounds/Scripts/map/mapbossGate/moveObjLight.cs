using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class moveObjLight : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 1f;          // tốc độ nhích
    public float changeDirTime = 2f;      // bao lâu đổi hướng
    public float radius = 2f;             // phạm vi lượn lờ (vẽ gizmo)

    private Vector2 originPos;
    private Vector2 targetDir;
    private float timer;

    void Start()
    {
        originPos = transform.position;
        PickNewDirection();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
            PickNewDirection();

        // di chuyển nhẹ nhàng
        transform.position += (Vector3)(targetDir * moveSpeed * Time.deltaTime);

        // giữ trong bán kính
        if (Vector2.Distance(transform.position, originPos) > radius)
        {
            // quay đầu lại
            targetDir = (originPos - (Vector2)transform.position).normalized;
        }
    }

    void PickNewDirection()
    {
        timer = changeDirTime;

        // random hướng 360 độ
        float angle = Random.Range(0f, 360f);
        float rad = angle * Mathf.Deg2Rad;

        targetDir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && gameObject.activeInHierarchy)
        {
            collision.collider.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && gameObject.activeInHierarchy)
        {
            collision.collider.transform.SetParent(null);
        }
    }


    // vẽ gizmo để debug
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        if (Application.isPlaying)
            Gizmos.DrawWireSphere(originPos, radius);
        else
            Gizmos.DrawWireSphere(transform.position, radius);
    }
}
