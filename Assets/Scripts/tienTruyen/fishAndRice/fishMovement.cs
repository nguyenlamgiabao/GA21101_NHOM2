using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fishMovement : MonoBehaviour
{
    public float pointA;
    public float pointB;

    public float moveSpeed = 2f;    // tốc độ bơi bình thường
    public float fleeSpeed = 4f;    // tốc độ chạy trốn
    public float fearRange = 3f;    // khoảng phát hiện player

    public Transform player;

    private Rigidbody2D rb;
    private Vector3 targetPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // điểm bắt đầu là point A
        targetPoint = new Vector3(pointA, transform.position.y, transform.position.z);

        // tự tìm player
        player = FindObjectOfType<playerJustMoveAttack>().transform;
    }

    void Update()
    {
        float dist = Vector2.Distance(transform.position, player.position);

        if (dist < fearRange)
        {
            FleeFromPlayer();
        }
        else
        {
            Patrol();
        }

        FlipDirection();   // giữ nguyên flip style của bạn
    }

    void Patrol()
    {
        // hướng bơi theo target
        float dir = Mathf.Sign(targetPoint.x - transform.position.x);

        rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);

        // đổi hướng tại 2 điểm
        if (Mathf.Abs(transform.position.x - pointA) < 0.1f)
            targetPoint.x = pointB;

        if (Mathf.Abs(transform.position.x - pointB) < 0.1f)
            targetPoint.x = pointA;
    }

    void FleeFromPlayer()
    {
        // chạy ngược lại player
        float dir = Mathf.Sign(transform.position.x - player.position.x);

        rb.linearVelocity = new Vector2(dir * fleeSpeed, rb.linearVelocity.y);
    }

    void FlipDirection()
    {
        if (targetPoint.x > transform.position.x)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }
        else
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }
    }
}
