using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [Header("Player Jump")]
    private bool isGrounded;
    public float Player_Jump_Force = 6f;

    Rigidbody2D rb;
    Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        if (GetComponent<PlayerHealth>().GetDeadStatus()) { return; }
        Player_Jump();
    }
    void Player_Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space)
            && isGrounded
            && !GetComponent<PlayerClimbing>().GetClimbStatus()
            && !GetComponent<WallJump>().GetWallJumpStatus()
            && GetComponent<WallJump>().noStickCounter <= 0)
        {
            rb.AddForce(Player_Jump_Force * Vector2.up, ForceMode2D.Impulse);
            FindObjectOfType<PlaySound>().Play_Jump_Sound();
            FindObjectOfType<SpawnParticle>().SpawnLandingDust();
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("OneWayPlatform"))
        {
            isGrounded = true;
            animator.SetBool("isJump", false);
            //FindObjectOfType<PlaySound>().Play_Landing_Sound();
            //FindObjectOfType<SpawnParticle>().SpawnLandingDust();
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("OneWayPlatform"))
        {
            isGrounded = false;
            animator.SetBool("isJump", Input.GetKey(KeyCode.Space));
        }
    }
    public bool GetGroundStatus()
    {
        return isGrounded;
    }
}
