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
    bool isOnWall;
    bool isWallGrab;

    Animator animator;
    Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<PlayerHealth>().GetDeadStatus()) { return; }
        PlayerWallJump();
    }
    void PlayerWallJump()
    {
        animator.SetBool("isHanging", isWallGrab);

        isOnWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, wallLayer);
        if (isOnWall && !GetComponent<PlayerClimbing>().GetClimbStatus())
        {
            animator.SetBool("isJump", false);
            if (rb.gravityScale > 0f)
            {
                rb.velocity = Vector2.zero;
            }
            rb.gravityScale = 0f;
            isWallGrab = true;

            if (Input.GetKey(KeyCode.Space))
            {
                rb.gravityScale = 1f;
                int JumpDir = GetComponent<Player>().GetIsRight() ? 1 : -1;
                rb.velocity = new Vector2(JumpDir * wallJumpHorizontal, wallJumpForce);

            }
        }
        else if (!isOnWall && !GetComponent<PlayerClimbing>().GetClimbStatus())
        {
            isWallGrab = false;
            rb.gravityScale = 1f;
        }
    }
    public bool GetWallJumpStatus()
    {
        return isWallGrab;
    }
}
