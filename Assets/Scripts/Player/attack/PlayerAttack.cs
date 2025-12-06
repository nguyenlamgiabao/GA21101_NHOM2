using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Script References")]
    public ChỉSốTrangBị chỉSốTrangBị;

    [Header("Attack")]
    public float Crouch_Attack_CD = 1f;
    public float Jump_Attack_CD = 1f;
    public float currentAttackCDTime;
    public float Attack_Damage;
    public float Attack1_Damage = 10f;
    public float Attack2_Damage = 12f;
    public float Attack3_Damage = 15f;
    public float Attack4_Damage = 20f;
    private float crouch_Attack_Damage = 25f;
    [SerializeField] int count = 0;
    [SerializeField] float timeBetweenAttack = 0.1f;
    [SerializeField] float currentTimeBetweenAttack;

    [Header("Jump Attack")]
    private float JumpAttack_Force = 10f;
    private float JumpAttack_Damage = 45f;


    bool isRolling;
    bool isPraying;
    bool isJumpAttack;
    bool isClimbing;
    bool isWallGrab;
    bool isGrounded;
    bool isCrouch;
    bool isHealing;
    private Animator animator;
    private Rigidbody2D rb;

    private bool isAttacking;
    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        chỉSốTrangBị = FindObjectOfType<ChỉSốTrangBị>();
    }

    private void Update()
    {
        if (GetComponent<PlayerHealth>().GetDeadStatus()) { return; }
        isRolling = GetComponent<PlayerRolling>().GetRollingStatus();
        isPraying = GetComponent<PlayerPraying>().GetPrayingStatus();
        isJumpAttack = GetComponent<PlayerAttack>().GetJumpAttackStatus();
        isClimbing = GetComponent<PlayerClimbing>().GetClimbStatus();
        isWallGrab = GetComponent<WallJump>().GetWallJumpStatus();
        isGrounded = GetComponent<PlayerJump>().GetGroundStatus();
        isCrouch = GetComponent<PlayerCrouch>().GetCrouchStatus();
        isHealing = GetComponent<PlayerHealth>().GetHealingStatus();
        if (currentAttackCDTime > 0f)
        {
            currentAttackCDTime -= Time.deltaTime;
        }
        PlayerAttackCombo();
        PlayerCrouchAttack();
        PlayerJumpAttack();
    }

    void PlayerAttackCombo()
    {

        if (Input.GetMouseButtonDown(0) && !isClimbing && !isCrouch && !isHealing && !isPraying && !isRolling && !isJumpAttack && !isWallGrab && !Input.GetKey(KeyCode.S))
        {
            //if (currentAttackCDTime > 0f)
            //{
            //    currentAttackCDTime -= Time.deltaTime;
            //}
            if (currentAttackCDTime <= 0f)
            {
                count++;
                isAttacking = true;
            }
            if (count > 4)
            {
                count = 1;
            }
            if (count == 1 && currentAttackCDTime <= 0)
            {
                Attack_Damage = Attack1_Damage;
                currentAttackCDTime = 0.33f;
                currentTimeBetweenAttack = timeBetweenAttack;
                animator.SetTrigger("Attack1");
            }
            if (count == 2 && currentAttackCDTime <= 0)
            {
                Attack_Damage = Attack2_Damage;
                currentAttackCDTime = 0.24f;
                currentTimeBetweenAttack = timeBetweenAttack;
                animator.SetTrigger("Attack2");
            }
            if (count == 3 && currentAttackCDTime <= 0)
            {
                Attack_Damage = Attack3_Damage;
                currentAttackCDTime = 0.11f;
                currentTimeBetweenAttack = timeBetweenAttack;
                animator.SetTrigger("Attack3");
            }
            if (count == 4 && currentAttackCDTime <= 0)
            {
                Attack_Damage = Attack4_Damage;
                currentAttackCDTime = 0.35f;
                currentTimeBetweenAttack = timeBetweenAttack;
                animator.SetTrigger("Attack4");
            }
        }
        if (currentTimeBetweenAttack > 0f && currentAttackCDTime <= 0f)
        {
            currentTimeBetweenAttack -= Time.deltaTime;
        }
        if (currentTimeBetweenAttack <= 0f)
        {
            animator.SetBool("isIdle", true);
            count = 0;
            isAttacking = false;
        }
    }
    void PlayerCrouchAttack()
    {
        //if (currentAttackCDTime > 0)
        //{
        //    currentAttackCDTime -= Time.deltaTime;
        //}
        if (isCrouch && Input.GetMouseButtonDown(0) && currentAttackCDTime <= 0 && !isClimbing)
        {
            Attack_Damage = crouch_Attack_Damage;
            animator.SetTrigger("crouchAttack");
            currentAttackCDTime = Crouch_Attack_CD;
        }
    }
    void PlayerJumpAttack()
    {
        if (Input.GetKey(KeyCode.S) && !isGrounded && Input.GetKey(KeyCode.Space) && !isClimbing && currentAttackCDTime <= 0f)
        {
            Attack_Damage = JumpAttack_Damage;
            animator.SetTrigger("jumpAttack");
            isJumpAttack = true;
            rb.AddForce(new Vector2(0f, Vector2.down.y * JumpAttack_Force), ForceMode2D.Impulse);
            currentAttackCDTime = Jump_Attack_CD;
        }
        else if (isGrounded)
        {
            isJumpAttack = false;
        }
    }
    public float GetDamage()
    {
        float currentDamageBuff = FindObjectOfType<Chouse>()?.GetDamageBuff() ?? 0f;
        float Damage_Blessing_Root = GetComponent<PlayerPraying>()?.GetBelssingDamage() ?? 0f;
        float WeaponDamage = FindAnyObjectByType<StatPlayer>()?.GetDamageWeapon() ?? 0f;
        return (Attack_Damage + WeaponDamage) * Damage_Blessing_Root * currentDamageBuff;
    }
    public float GetAttack1Damage()
    {
        float currentDamageBuff = FindObjectOfType<Chouse>().GetDamageBuff();
        float Damage_Blessing_Root = GetComponent<PlayerPraying>().GetBelssingDamage();
        return (Attack1_Damage + FindAnyObjectByType<StatPlayer>().GetDamageWeapon()) * Damage_Blessing_Root * currentDamageBuff;
    }
    public bool GetJumpAttackStatus()
    {
        return isJumpAttack;
    }
    public int GetAttackCount()
    {
        return count;
    }
    public bool GetAttackStatus()
    {
        return isAttacking;
    }
}
