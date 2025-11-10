using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bossMapController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float attackRange = 1.5f;
    public float attackCooldown = 2f;
    public float stunDuration = 1f;

    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;

    private float attackTimer = 0f;
    private float stunTimer = 0f;
    private bool isStunned = false;
    private bool isAttacking = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null) return;

        // Nếu boss đang bị stun
        if (isStunned)
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0)
            {
                isStunned = false;
                anim.SetBool("isStunned", false);
            }
            return;
        }

        // Tính khoảng cách giữa boss và player
        float distance = Vector2.Distance(transform.position, player.position);
        attackTimer -= Time.deltaTime;

        if (distance <= attackRange)
        {
            // Trong tầm đánh
            if (attackTimer <= 0)
            {
                Attack();
            }
            else
            {
                rb.velocity = Vector2.zero;
                anim.SetBool("isMoving", false);
            }
        }
        else
        {
            // Di chuyển về phía player
            MoveTowardPlayer();
        }
    }

    void MoveTowardPlayer()
    {
        if (isAttacking) return;

        Vector2 dir = (player.position - transform.position).normalized;
        rb.velocity = new Vector2(dir.x * moveSpeed, rb.velocity.y);

        // Lật mặt boss theo hướng di chuyển
        if (dir.x != 0)
            transform.localScale = new Vector3(Mathf.Sign(dir.x), 1, 1);

        anim.SetBool("isMoving", true);
    }

    void Attack()
    {
        isAttacking = true;
        rb.velocity = Vector2.zero;
        anim.SetTrigger("Attack");

        // Reset thời gian giữa các đòn đánh
        attackTimer = attackCooldown;

        // Sau khi đánh thì boss bị stun
        isStunned = true;
        stunTimer = stunDuration;
        anim.SetBool("isStunned", true);
        isAttacking = false;
    }

    // Gọi hàm này khi boss bị player đánh (vd. từ script player)
    public void OnHitByPlayer()
    {
        if (isStunned)
        {
            // Hủy stun liền để boss di chuyển tiếp
            isStunned = false;
            stunTimer = 0;
            anim.SetBool("isStunned", false);
        }
    }
    public void StunForSeconds(float time)
    {
        isStunned = true;
        stunTimer = time;
        anim.SetBool("isStunned", true);
        rb.velocity = Vector2.zero;
    }
}
