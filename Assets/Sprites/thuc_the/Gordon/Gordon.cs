using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.XR;

public class Gordon : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public SpriteRenderer PlayerSpriteRenderer;
    public Animator animator;
    public Rigidbody2D rb;

    [Header("Player Freeze")]
    private RigidbodyConstraints2D originalPlayerConstraints;
    private Color originalPlayerColor;

    [Header("Home System")]
    public Vector3 homePos;
    public float returnDistance = 20f;
    private bool isReturningHome = false;

    [Header("Special Attack")]
    public GameObject petrifyWarningPrefab;
    public float petrifyRange = 12f;
    public float petrifyCastTime = 0.5f;  // <<< 0.5s animation
    public float petrifyFreezeTime = 4f;  // 4s freeze (guaranteed)
    public float petrifyCooldown = 10f;
    private float petrifyCDTimer = 0f;

    [Header("Combat")]
    public float attackRange = 2.5f;
    public float walkRange = 6f;
    public float runRange = 15f;
    public float moveSpeedWalk = 2f;
    public float moveSpeedRun = 4f;
    public float moveSpeedReturn = 4f;
    private bool isAttacking = false;
    public float postAttackIdleDelay = 0.5f;

    [Header("AI Timers")]
    public float timeBetweenAttacks = 0.5f;
    private float attackCooldown = 0f;
    private Rigidbody2D playerRB;

    // ---------- IDLE ----------
    private float idleTimer = 0f;
    private float idleChangeTime = 4f;
    private string currentIdle = "idle1";
    private bool playerIsFrozen = false;

    // ---------- PETRIFY ----------
    private enum PetrifyPhase { None, Warning, Cast, FreezeAttack }
    private PetrifyPhase petrifyPhase = PetrifyPhase.None;
    private float petrifyTimer = 0f;
    private GameObject petrifyWarningObj;

    // control hit rate during FreezeAttack (separate from petrifyTimer)
    private float freezeAttackInterval = 0.3f;
    private float freezeAttackTimer = 0f;

    // ---------- ATTACK ----------
    private enum AttackPhase { None, Playing, IdleDelay }
    private AttackPhase attackPhase = AttackPhase.None;
    private float attackTimer = 0f;
    private string currentAttackAnim = "";

    public AudioClip HisinngSound;
    public AudioClip[] RopingSounds;
    public AudioClip whipSound;
    public AudioClip[] PsstSounds;


    public bool isDead = false;
    void Start()
    {
        player = FindObjectOfType<Player>().transform;
        PlayerSpriteRenderer = FindObjectOfType<Player>().GetComponent<SpriteRenderer>();
        playerRB = player.GetComponent<Rigidbody2D>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        homePos = transform.position;
    }

    void Update()
    {
        Dead();
        // ----- Cooldowns -----
        petrifyCDTimer = Mathf.Max(petrifyCDTimer - Time.deltaTime, 0f);
        attackCooldown = Mathf.Max(attackCooldown - Time.deltaTime, 0f);

        // ----- Petrify state machine (ƯU TIÊN CAO NHẤT) -----
        if (petrifyPhase != PetrifyPhase.None)
        {
            HandlePetrify();
            return;
        }

        // ----- Attack state machine -----
        if (attackPhase != AttackPhase.None)
        {
            HandleAttack();
            return;
        }

        // ----- Normal AI -----
        float distToPlayer = Vector2.Distance(transform.position, player.position);
        FlipToPlayer();

        // ----- Return home -----
        if (distToPlayer > returnDistance)
        {
            ReturnHome();
            return;
        }
        if (isReturningHome && distToPlayer <= runRange)
            isReturningHome = false;
        if (isReturningHome)
        {
            ReturnHome();
            return;
        }

        // ----- Petrify attempt (CHỈ KHI KHÔNG GẦN ĐỂ ĐÁNH) -----
        if (distToPlayer <= petrifyRange && distToPlayer > attackRange &&
            petrifyCDTimer <= 0f && IsPlayerFacingGordon())
        {
            StartPetrifyWarning();
            return;
        }

        // ----- Normal attack (LUÔN CÓ THỂ ĐÁNH) -----
        if (petrifyPhase == PetrifyPhase.FreezeAttack)
            return;

        if (distToPlayer <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            if (attackCooldown <= 0f)
            {
                StartNormalAttack();
            }
            return;
        }

        // ----- Movement -----
        if (distToPlayer <= walkRange)
        {
            PlayAnim("walk");
            MoveTowards(player.position, moveSpeedWalk);
        }
        else if (distToPlayer <= runRange)
        {
            PlayAnim("run");
            MoveTowards(player.position, moveSpeedRun);
        }
        else
        {
            IdleState();
        }
    }

    //=================================================================
    //========================== PETRIFY ==============================
    //=================================================================
    void StartPetrifyWarning()
    {
        petrifyPhase = PetrifyPhase.Warning;
        petrifyTimer = 1f; // warning time
        rb.linearVelocity = Vector2.zero;
        PlayAnim("special");

        petrifyWarningObj = Instantiate(petrifyWarningPrefab,
                                        transform.position + new Vector3(0f, 0.25f, 0f),
                                        Quaternion.identity);
        petrifyWarningObj.transform.localScale /= 3f;
        petrifyWarningObj.transform.SetParent(transform);
    }

    void HandlePetrify()
    {
        petrifyTimer -= Time.deltaTime;

        // ---- Warning phase ----
        if (petrifyPhase == PetrifyPhase.Warning)
        {
            if (petrifyTimer <= 0f)
            {
                // final check
                float d = Vector2.Distance(transform.position, player.position);
                if (d > petrifyRange || !IsPlayerFacingGordon())
                {
                    EndPetrifyEarly();
                    return;
                }

                if (petrifyWarningObj) Destroy(petrifyWarningObj);
                FreezePlayer(true);
                petrifyPhase = PetrifyPhase.Cast;
                petrifyTimer = petrifyCastTime; // 0.5s
                return;
            }

            // cancel if out of range or facing wrong
            float dist = Vector2.Distance(transform.position, player.position);
            if (dist > petrifyRange || !IsPlayerFacingGordon())
            {
                EndPetrifyEarly();
                return;
            }
            return;
        }

        // ---- Cast phase (0.5s animation) ----
        if (petrifyPhase == PetrifyPhase.Cast)
        {
            if (petrifyTimer <= 0f)
            {
                petrifyPhase = PetrifyPhase.FreezeAttack;
                petrifyTimer = petrifyFreezeTime; // 4s
                // reset hit timer so attacks start immediately (or set to interval if want delay)
                freezeAttackTimer = 0f;
            }
            return;
        }

        // ---- FreezeAttack phase (ĐÁNH LIÊN TỤC 4s) ----
        if (petrifyPhase == PetrifyPhase.FreezeAttack)
        {
            float dist = Vector2.Distance(transform.position, player.position);

            // handle hit timing separately — DO NOT modify petrifyTimer here
            freezeAttackTimer -= Time.deltaTime;

            if (dist <= attackRange)
            {
                rb.linearVelocity = Vector2.zero;
                if (freezeAttackTimer <= 0f)
                {
                    PerformFreezeAttack();
                    freezeAttackTimer = freezeAttackInterval; // next hit after interval
                }
            }
            else
            {
                PlayAnim("run");
                Vector2 dir = (player.position - transform.position).normalized;
                rb.linearVelocity = new Vector2(dir.x * moveSpeedRun, rb.linearVelocity.y);
            }

            if (petrifyTimer <= 0f)
            {
                FreezePlayer(false);
                petrifyCDTimer = petrifyCooldown;
                attackCooldown = 0f;
                petrifyPhase = PetrifyPhase.None;
            }
            return;
        }
    }

    void EndPetrifyEarly()
    {
        if (petrifyWarningObj) Destroy(petrifyWarningObj);
        petrifyCDTimer = 0f;
        petrifyPhase = PetrifyPhase.None;
        petrifyTimer = 0f;
    }

    //=================================================================
    //========================== ATTACK ==============================
    //=================================================================
    void StartNormalAttack()
    {
        if (playerIsFrozen) return;  // <=== CHẶN ĐÁNH THƯỜNG KHI PLAYER ĐANG HÓA ĐÁ

        int atk = Random.Range(1, 4);
        currentAttackAnim = "attack" + atk;

        attackCooldown = timeBetweenAttacks;
        attackPhase = AttackPhase.Playing;
        attackTimer = GetAnimationLength(currentAttackAnim);

        rb.linearVelocity = Vector2.zero;
        PlayAnim(currentAttackAnim);
    }

    void HandleAttack()
    {
        attackTimer -= Time.deltaTime;

        if (attackPhase == AttackPhase.Playing)
        {
            if (attackTimer <= 0f)
            {
                PlayAnim("idle1");
                attackPhase = AttackPhase.IdleDelay;
                attackTimer = playerIsFrozen ? postAttackIdleDelay * 0.6f : postAttackIdleDelay;
            }
            return;
        }

        if (attackPhase == AttackPhase.IdleDelay)
        {
            if (attackTimer <= 0f)
            {
                attackPhase = AttackPhase.None;
            }
        }
    }

    void PerformFreezeAttack()
    {
        int atk = Random.Range(1, 4);
        string anim = "attack" + atk;
        PlayAnim(anim);
        // damage x2 here
    }

    //=================================================================
    //========================== UTILS ===============================
    //=================================================================
    void FlipToPlayer()
    {
        if (!player) return;
        Vector3 s = transform.localScale;
        float abs = Mathf.Abs(s.x);
        s.x = player.position.x > transform.position.x ? abs : -abs;
        transform.localScale = s;
    }

    void IdleState()
    {
        rb.linearVelocity = Vector2.zero;
        idleTimer += Time.deltaTime;
        if (idleTimer >= idleChangeTime)
        {
            idleTimer = 0f;
            currentIdle = Random.value < 0.8f ? "idle1" : "idle2";
        }
        PlayAnim(currentIdle);
    }

    void MoveTowards(Vector2 target, float speed)
    {
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * speed, rb.linearVelocity.y);
    }

    void ReturnHome()
    {
        isReturningHome = true;
        float dist = Vector2.Distance(transform.position, homePos);
        if (dist <= 0.2f)
        {
            isReturningHome = false;
            IdleState();
            return;
        }
        PlayAnim("run");
        MoveTowards(homePos, moveSpeedReturn);
    }

    void PlayAnim(string anim)
    {
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName(anim))
            animator.Play(anim);
    }

    float GetAnimationLength(string animName)
    {
        switch (animName)
        {
            case "attack1": return 1.017f;
            case "attack2":
            case "attack3": return 0.517f;
            default: return 0.6f;
        }
    }

    void FreezePlayer(bool state)
    {
        if (!playerRB || !PlayerSpriteRenderer) return;

        if (state)
        {
            originalPlayerConstraints = playerRB.constraints;
            originalPlayerColor = PlayerSpriteRenderer.color;

            playerRB.linearVelocity = new Vector2(0f, playerRB.linearVelocity.y);
            playerRB.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

            PlayerSpriteRenderer.color = Color.gray;
            playerIsFrozen = true;

            var pa = player.GetComponent<Animator>();
            if (pa) pa.speed = 0f;
        }
        else
        {
            playerRB.constraints = originalPlayerConstraints;
            PlayerSpriteRenderer.color = originalPlayerColor;
            playerIsFrozen = false;

            var pa = player.GetComponent<Animator>();
            if (pa) pa.speed = 1f;
        }
    }

    bool IsPlayerFacingGordon()
    {
        if (!player || !PlayerSpriteRenderer) return false;
        bool pRight = player.localScale.x > 0;
        bool gRight = transform.position.x > player.position.x;
        return (pRight && gRight) || (!pRight && !gRight);
    }

    void Dead()
    {
        
        if (GetComponent<AllEnemyHealth>().GetDeadStatus() && !isDead)
        {
            isDead = true;
            // Nếu Gorgon đang trong quá trình hóa đá → hủy
            petrifyPhase = PetrifyPhase.None;
            petrifyTimer = 0f;

            if (petrifyWarningObj)
                Destroy(petrifyWarningObj);

            // Giải băng player nếu đang bị hóa đá
            if (playerIsFrozen)
            {
                FreezePlayer(false);
            }
            rb.linearVelocity = Vector2.zero;
        }
      
    }
    public void PlayHisingSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(HisinngSound, 1f);
    }
    public void PlayRopeSound()
    {
        int randomNumber = Random.Range(0, 2);
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(RopingSounds[randomNumber], 1f);
    }
    public void PlayWhipSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(whipSound, 1f);
    }
    public void PlayPsstSound()
    {
        int randomNumber = Random.Range(0, 3);
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(PsstSounds[randomNumber], 1f);
    }
}