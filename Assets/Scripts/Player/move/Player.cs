using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Player : MonoBehaviour
{
    float oldspeed;

    private float InputX;

    [Header("Player Movement")]
    public float Player_Speed = 5f;
    private bool isRight;

    [Header("Khai Bao")]
    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource audioSource;

    bool isRolling;
    bool isPraying;
    bool isJumpAttack;
    bool isClimbing;
    bool isWallGrab;
    bool isGrounded;
    bool isCrouch;
    bool isHealing;
    bool isOneWayPlatform;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        oldspeed = Player_Speed;
        

    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<PlayerHealth>().GetDeadStatus()) { animator.Play("death_player"); return; }
        isRolling = GetComponent<PlayerRolling>().GetRollingStatus();
        isPraying = GetComponent<PlayerPraying>().GetPrayingStatus();
        isJumpAttack = GetComponent<PlayerAttack>().GetJumpAttackStatus();
        isClimbing = GetComponent<PlayerClimbing>().GetClimbStatus();
        isWallGrab = GetComponent<WallJump>().GetWallJumpStatus();
        isGrounded = GetComponent<PlayerJump>().GetGroundStatus();
        isCrouch = GetComponent<PlayerCrouch>().GetCrouchStatus();
        isHealing = GetComponent<PlayerHealth>().GetHealingStatus();
        isOneWayPlatform = GetComponent<PlayerOneWayPlatform>().GetOneWayPlatformStatus();
        if (!GetComponent<PlayerHealth>().GetDeadStatus())
        {
            PlayerMovement();
        }
    }
    
    void PlayerMovement()
    {
        
        InputX = Input.GetAxisRaw("Horizontal");
        if (isRolling || isPraying || isJumpAttack || isClimbing || isWallGrab) return;
        rb.linearVelocity = new Vector2(InputX * Player_Speed, rb.linearVelocity.y);

        if (InputX > 0 && isRight) { FLipX(); isRight = false; }
        else if (InputX < 0 && !isRight) { FLipX(); isRight = true; }

        animator.SetBool("isRun", InputX != 0  && !isCrouch && !isHealing && !isRolling && !isClimbing);
        //&& (isGrounded || isOneWayPlatform)
    }
    public int GetPlayerFace()
    {
        return isRight ? -1 : 1;
    }

    
    void FLipX()
    {
        Vector3 lo = transform.localScale;
        lo.x *= -1;
        transform.localScale = lo;
    }
    
    //nguoi choi chet
 
    public float GetPlayerSpeed()
    {
        return Player_Speed;
    }
    public void SetPlayerSpeed(float Speed)
    {
        Player_Speed = Speed;
    }
    public float GetOldSpeed()
    {
        return oldspeed;
    }
    public bool GetIsRight()
    {
        return isRight;
    }
}
