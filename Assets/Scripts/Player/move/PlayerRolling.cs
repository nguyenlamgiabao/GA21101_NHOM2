using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRolling : MonoBehaviour
{

    [Header("Roll")]
    [SerializeField] private float currentRollCD;
    [SerializeField] private float RollingTime = 0.25f;
    [SerializeField] private float currentRollingTime;
    [SerializeField] private float RollCD = 3f;
    [SerializeField] private float RollForce = 8f;
    private bool isRolling;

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
        Player_Rolling();
    }
    void Player_Rolling()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && currentRollCD <= 0f && !GetComponent<PlayerClimbing>().GetClimbStatus() && !GetComponent<WallJump>().GetWallJumpStatus())
        {
            animator.SetTrigger("Roll");
            isRolling = true;
            float rollDir = (transform.localScale.x > 0) ? 1f : -1f;
            //rb.velocity = new Vector2(0f, rb.velocity.y);

            rb.AddForce(new Vector2(RollForce * rollDir, 0f), ForceMode2D.Impulse);
            currentRollingTime = RollingTime;
            currentRollCD = RollCD;
        }

        if (currentRollingTime > 0f)
        {
            currentRollingTime -= Time.deltaTime;
        }
        if (currentRollingTime <= 0f)
        {
            isRolling = false;
        }
        if (currentRollCD > 0f)
        {
            currentRollCD -= Time.deltaTime;
        }
    }
    public bool GetRollingStatus()
    {
        return isRolling;
    }
}
