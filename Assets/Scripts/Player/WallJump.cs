using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallJump : MonoBehaviour
{
    [Header("WallJump")]
    [SerializeField] private Transform wallCheck;
    public float checkRadius = 0.1f;
    public LayerMask wallLayer;

    public float wallJumpForce = 5f;
    public float wallJumpHorizontal = 8f;

    public float wallPushStrength = 2f;

    public float wallCoyoteTime = 0.12f;
    float wallCoyoteCounter = 0;

    public float jumpBufferTime = 0.18f;
    float jumpBufferCounter = 0;

    // NEW: prevent sticky wall after jump
    float noStickTime = 0.1f;
    float noStickCounter = 0;

    bool isOnWall;
    bool isWallGrab;

    Animator animator;
    Rigidbody2D rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (GetComponent<PlayerHealth>().GetDeadStatus()) return;

        if (Input.GetKeyDown(KeyCode.Space))
            jumpBufferCounter = jumpBufferTime;

        // giảm thời gian không bám tường
        if (noStickCounter > 0)
            noStickCounter -= Time.deltaTime;

        if (isOnWall)
            wallCoyoteCounter = wallCoyoteTime;
        else
            wallCoyoteCounter -= Time.deltaTime;

        PlayerWallJump();

        jumpBufferCounter -= Time.deltaTime;
    }

    void PlayerWallJump()
    {
        animator.SetBool("isHanging", isWallGrab);

        // nếu đang trong "no stick", không cho bám tường
        bool wallCheckAllowed = noStickCounter <= 0;

        if (wallCheckAllowed)
            isOnWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, wallLayer);
        else
            isOnWall = false;

        bool canWallJump = wallCoyoteCounter > 0;

        if (isOnWall)
        {
            isWallGrab = true;
            rb.gravityScale = 0f;
            rb.velocity = Vector2.zero;
        }
        else
        {
            isWallGrab = false;
            rb.gravityScale = 1f;
        }

        // thực hiện nhảy
        if (jumpBufferCounter > 0 && canWallJump)
        {
            jumpBufferCounter = 0;
            wallCoyoteCounter = 0;

            // --- NEW: buộc detach khỏi tường ngay khi nhảy
            isWallGrab = false;
            isOnWall = false;
            noStickCounter = noStickTime; // không cho bám lại tường trong 0.1s

            // hướng tường
            float dirToWall = wallCheck.position.x - transform.position.x;
            int jumpDir = dirToWall > 0 ? -1 : 1;

            rb.gravityScale = 1f;

            // lực nhảy qua tường
            rb.velocity = new Vector2(
                jumpDir * (wallJumpHorizontal + wallPushStrength),
                wallJumpForce
            );
        }
    }

    public bool GetWallJumpStatus()
    {
        return isWallGrab;
    }
}