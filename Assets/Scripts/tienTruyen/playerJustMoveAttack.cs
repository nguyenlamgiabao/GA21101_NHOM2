using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerJustMoveAttack : MonoBehaviour
{
    [Header("Move / Jump")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("Attack")]
    public float attackCooldown = 0.4f;

    [Header("Water Settings")]
    public float waterMoveSpeed = 3f;
    public float waterGravity = 0.3f;
    public float normalGravity = 1f;

    public Animator animator;

    Rigidbody2D rb;
    float horizontal;
    float vertical;
    float lastAttackTime = -999f;

    bool isGrounded = false;
    bool isInWater = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        rb.gravityScale = normalGravity;
    }

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        // Allow vertical movement only in water
        if (isInWater)
            vertical = Input.GetAxisRaw("Vertical");
        else
            vertical = 0f;

        // Flip
        if (horizontal > 0.01f)
            transform.localScale = new Vector3(1, 1, 1);
        else if (horizontal < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);

        // Jump (only outside water)
        if (Input.GetButtonDown("Jump") && isGrounded && !isInWater)
            Jump();

        // Attack
        if (Input.GetMouseButtonDown(0) && Time.time >= lastAttackTime + attackCooldown)
            Attack();

        // Animation
        UpdateAnimationState();
    }

    void FixedUpdate()
    {
        if (isInWater)
        {
            // swimming movement
            rb.linearVelocity = new Vector2(horizontal * waterMoveSpeed, vertical * waterMoveSpeed);
        }
        else
        {
            // normal movement
            rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);
        }
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        animator.Play("Jump");
    }

    void Attack()
    {
        lastAttackTime = Time.time;
        animator.Play("Attack");
    }

    void UpdateAnimationState()
    {
        if (Time.time - lastAttackTime < 0.1f)
            return;

        if (isInWater)
        {
            animator.Play("Run"); // hoặc "Swim" nếu có
            return;
        }

        if (!isGrounded)
        {
            animator.Play("Jump");
            return;
        }

        if (Mathf.Abs(horizontal) > 0.1f)
            animator.Play("Run");
        else
            animator.Play("Idle");
    }

    //========== GROUND CHECK ==========
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
            isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
            isGrounded = false;
    }

    //========== WATER CHECK ==========
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Water"))
        {
            isInWater = true;
            rb.gravityScale = waterGravity;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Water"))
        {
            isInWater = false;
            rb.gravityScale = normalGravity;
        }
    }
}
