using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float attackRange = 2f;
    public float detectionRange = 10f;

    [Header("Attack Settings")]
    public float attackDamage = 40f;
    public float attackCooldown = 0.3f;
    private float currentAttackCooldown = 0f;

    private Animator animator;
    private Transform player;
    private Rigidbody2D rb;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (player == null) return;

        // Tính khoảng cách tới player
        float distance = Vector2.Distance(transform.position, player.position);

        // Nếu player trong tầm phát hiện
        if (distance <= detectionRange)
        {
            MoveToPlayer(distance);
        }

        // Xử lý cooldown tấn công
        if (currentAttackCooldown > 0)
            currentAttackCooldown -= Time.deltaTime;
    }

    private void MoveToPlayer(float distance)
    {
        // Nếu player trong tầm đánh
        if (distance <= attackRange)
        {
            TryAttack();
            rb.velocity = Vector2.zero;
        }
        else
        {
            // Di chuyển về phía player
            Vector2 dir = (player.position - transform.position).normalized;
            rb.velocity = dir * moveSpeed;
        }

        // Lật mặt theo hướng player
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);
    }

    private void TryAttack()
    {
        if (currentAttackCooldown <= 0)
        {
            // Giả lập hành động tấn công
            animator.SetTrigger("Attack");

            // Reset cooldown
            currentAttackCooldown = attackCooldown;
        }

    }
}