using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerClimbing : MonoBehaviour
{
    [Header("Climbing")]
    private bool isClimbing;
    [SerializeField] private float ClimbSpeed = 3f;

    Animator animator;
    Rigidbody2D rb;
    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        if (GetComponent<PlayerHealth>().GetDeadStatus()) { return; }
        PlayerClimb();
    }
    void PlayerClimb()
    {
        animator.SetBool("isClimb", isClimbing);
        if (isClimbing)
        {
            Vector2 inputVector = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
            rb.linearVelocity = inputVector * ClimbSpeed;
            animator.SetBool("isRun", false);
            animator.SetBool("isJump", false);
            if (inputVector == Vector2.zero)
            {
                animator.speed = 0f;
            }
            else
            {
                animator.speed = 1f;
            }
        }

    }
    public bool GetClimbStatus()
    {
        return isClimbing;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ladder"))
        {
            isClimbing = true;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ladder"))
        {
            isClimbing = false;
            rb.gravityScale = 1f;
        }
    }
}
