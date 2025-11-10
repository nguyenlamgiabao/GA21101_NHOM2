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

    public float attackTimer = 0f;
    public float stunTimer = 0f;
    private bool isStunned = false;
    private bool isAttacking = false;
    private bool isRight;

    //sound
    public AudioSource AudioSource;
    public AudioClip SwordSound;

    void Start()
    {
        AudioSource = GetComponent<AudioSource>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null) return;
        Vector2 dir = (player.position - transform.position).normalized;
        // Nếu boss đang bị stun
        if (isStunned)
        {
            
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0)
            {
                isStunned = false;
                if (dir.x > 0f && isRight)
                {
                    isRight = false;
                    flip();
                }
                else if (dir.x < 0f && !isRight)
                {
                    isRight = true;
                    flip();
                }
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
                anim.SetBool("isRun", false);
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
        if (dir.x > 0f && isRight)
        {
            isRight = false;
            flip();
        }
        else if (dir.x < 0f && !isRight)
        {
            isRight = true;
            flip();
        }

            anim.SetBool("isRun", true);
    }

    void flip()
    {
        Vector3 lo = transform.localScale;
        lo.x *= -1;
        transform.localScale = lo;
    }
    void Attack()
    {
        isAttacking = true;
        rb.velocity = Vector2.zero;
        anim.SetTrigger("bonk");

        // Reset thời gian giữa các đòn đánh
        attackTimer = attackCooldown;

        // Sau khi đánh thì boss bị stun
        isStunned = true;
        stunTimer = stunDuration;
        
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
            
        }
    }
    public void StunForSeconds(float time)
    {
        isStunned = true;
        stunTimer = time;
        
        rb.velocity = Vector2.zero;
    }
    public void PlaySwordSound()
    {
        AudioSource.PlayOneShot(SwordSound);
    }
}
