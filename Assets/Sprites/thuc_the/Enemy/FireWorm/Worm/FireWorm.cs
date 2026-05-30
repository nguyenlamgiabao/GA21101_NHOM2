using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireWorm : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject fireballPrefab;
    public Transform firePoint;
    public Animator animator;
    public Rigidbody2D rb;

    [Header("Stats")]
    public float moveSpeed = 2f;
    public float aggroRange = 6f;
    public float attackRange = 4f;
    public float attackCooldown = 2f;
    private float attackTimer = 0f;

    [Header("Fireball Stats")]
    public float fireballSpeed = 7f;

    [Header("Home System")]
    private Vector3 homePos;
    public float maxHomeDistance = 10f;

    private bool isFacingRight = true;
    private bool isAttacking = false;
    public AudioClip ShootSound;

    private bool DeadStatus;
    void Start()
    {
        homePos = transform.position;
        rb = GetComponent<Rigidbody2D>();
        player = FindObjectOfType<Player>().transform;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        DeadStatus = GetComponent<AllEnemyHealth>().GetDeadStatus();
        if (DeadStatus) return;
        attackTimer -= Time.deltaTime;

        if (isAttacking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return; // lock movement during attack
        }

        float distToHome = Vector2.Distance(transform.position, homePos);
        float distToPlayer = Vector2.Distance(transform.position, player.position);

        // Ưu tiên số 1: về nhà
        if (distToHome > maxHomeDistance)
        {
            ReturnHome();
            return;
        }

        // Gặp player
        if (distToPlayer <= aggroRange)
        {
            if (distToPlayer <= attackRange)
                TryAttack(distToPlayer);
            else
                ChasePlayer();
        }
        else
        {
            ReturnHome();
        }
    }

    // ------------ ATTACK ------------
    void TryAttack(float dist)
    {
        if (attackTimer <= 0f)
        {
            StartCoroutine(AttackCoroutine());
        }
        else
        {
            StayAtRange(dist);
        }
    }

    IEnumerator AttackCoroutine()
    {
        isAttacking = true;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        FlipTowardsPlayer();

        animator.SetBool("walk", false);
        animator.SetTrigger("attack");

        yield return new WaitForSeconds(0.3f); // little delay before bullet

        ShootFireball();
        attackTimer = attackCooldown;

        yield return new WaitForSeconds(0.4f); // prevent movement after shot

        isAttacking = false;
    }

    // ------------ RANGE CONTROL ------------
    void StayAtRange(float dist)
    {
        float ideal = attackRange;
        float margin = 0.2f;

        if (dist < ideal - margin)
        {
            // Lùi ra
            Vector2 dir = (transform.position - player.position).normalized;
            rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
            animator.SetBool("walk", true);

            FlipByVelocity();
        }
        else if (dist > ideal + margin)
        {
            // Tiến vào
            Vector2 dir = (player.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
            animator.SetBool("walk", true);

            FlipByVelocity();
        }
        else
        {
            // Idle và quay mặt player
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            animator.SetBool("walk", false);

            FlipTowardsPlayer();
        }
    }

    // ------------ MOVEMENT ------------
    void ChasePlayer()
    {
        animator.SetBool("walk", true);

        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);

        FlipByVelocity();
    }

    void ReturnHome()
    {
        float dist = Vector2.Distance(transform.position, homePos);

        if (dist <= 0.2f)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            animator.SetBool("walk", false);
            FlipTowardsPlayer();
            return;
        }

        animator.SetBool("walk", true);

        Vector2 dir = (homePos - transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);

        FlipByVelocity();
    }

    // ------------ FIREBALL ------------
    void ShootFireball()
    {
        GameObject ball = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);

        Vector2 dir = (player.position - firePoint.position).normalized;
        Rigidbody2D rbb = ball.GetComponent<Rigidbody2D>();
        rbb.linearVelocity = dir * fireballSpeed;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        ball.transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    // ------------ FLIP UTILS ------------
    void FlipByVelocity()
    {
        if (rb.linearVelocity.x > 0.05f && !isFacingRight)
            FlipCharacter();
        else if (rb.linearVelocity.x < -0.05f && isFacingRight)
            FlipCharacter();
    }

    void FlipTowardsPlayer()
    {
        float dir = player.position.x - transform.position.x;
        if (dir > 0 && !isFacingRight)
            FlipCharacter();
        else if (dir < 0 && isFacingRight)
            FlipCharacter();
    }

    void FlipCharacter()
    {
        isFacingRight = !isFacingRight;
        Vector3 s = transform.localScale;
        s.x *= -1;
        transform.localScale = s;
    }
    public void PlayShootSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(ShootSound, 1f);
    }
}
