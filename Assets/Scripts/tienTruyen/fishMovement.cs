using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fishMovement : MonoBehaviour
{
    public float pointA;
    public float pointB;
    public float moveSpeed = 2f;
    public float fleeSpeed = 4f;

    public Transform player;
    public float fearRange = 3f;

    Vector3 targetPoint;

    void Start()
    {
        targetPoint.x = pointA;
        player = FindObjectOfType<playerJustMoveAttack>().transform;
    }

    void Update()
    {
        float distToPlayer = Vector2.Distance(transform.position, player.position);

        // Nếu player đến gần → cá chạy trốn
        if (distToPlayer < fearRange)
        {
            FleeFromPlayer();
        }
        else
        {
            Patrol();
        }

        FlipDirection();
    }

    void Patrol()
    {
        transform.position = Vector2.MoveTowards(transform.position, targetPoint, moveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, new Vector3(pointA, transform.position.y, transform.position.z)) < 0.1f)
            targetPoint.x = pointB;

        if (Vector2.Distance(transform.position, new Vector3(pointB, transform.position.y, transform.position.z)) < 0.1f)
            targetPoint.x = pointA;
    }

    void FleeFromPlayer()
    {
        // Hướng ngược lại player
        Vector2 dir = (transform.position - player.position).normalized;
        transform.position += (Vector3)(dir * fleeSpeed * Time.deltaTime);
    }

    void FlipDirection()
    {
        if (targetPoint.x > transform.position.x)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);
    }
}
