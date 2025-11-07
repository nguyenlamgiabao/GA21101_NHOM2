using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class Player : MonoBehaviour
{
    float oldspeed;
    [Header("WallJump")]
    [SerializeField] private Transform wallCheck;
    public float checkRadius = 0.1f;
    public LayerMask wallLayer;
    public float wallJumpForce = 5f;
    public float wallJumpHorizontal = 8f;
    bool isOnWall;
    bool isWallGrab;

    [Header("Attack")]
    public float Crouch_Attack_CD = 2f;
    public float currentAttackCDTime;
    public float Attack_Damage;
    public float Attack1_Damage = 10f;
    public float Attack2_Damage = 12f;
    public float Attack3_Damage = 15f;
    public float Attack4_Damage = 20f;
    [SerializeField]int count = 0;
    [SerializeField] float timeBetweenAttack = 0.1f;
    [SerializeField] float currentTimeBetweenAttack;
    [SerializeField] private AudioClip[] AttackComboSounds;

    [Header("Climbing")]
    private bool isClimbing;
    [SerializeField] private float ClimbSpeed = 3f;

    [Header("Jump Attack")]
    private bool isJumpAttack;
    private float JumpAttack_Force = 10f;
    private float JumpAttack_Damage = 45f;

    [Header("Pray")]
    private bool isPraying;
    [SerializeField] float Damage_Blessing = 1.3f;
    [SerializeField] float Damage_Blessing_Root;
    [SerializeField] private float currentBlessingTime; 
    [SerializeField] private float blessingTime;
    [SerializeField] private float currentPrayCD; 
    [SerializeField] private float PrayCD;
    [SerializeField] private float PrayingTime;
    [SerializeField] private float currentPrayingTime;

    [Header("Roll")]
    [SerializeField] private float currentRollCD;
    [SerializeField] private float RollingTime = 0.25f;
    [SerializeField] private float currentRollingTime;
    [SerializeField] private float RollCD = 3f;
    [SerializeField] private float RollForce = 8f;
    private bool isRolling;

    [Header("Health")]
    [SerializeField]  private float Health = 1000;
    [SerializeField] private float maxHealth;
    [SerializeField] float healingTime = 0f;

    [Header("Healing Bottle")]
    private int HealAmount = 300;
    [SerializeField] private float HealingCD = 60f;
    [SerializeField] private float currentHealingCD;
    private bool isHealing;

    [Header("Crouch")]
    private bool isCrouch;
    private float crouch_Attack_Damage = 30f;

    private float InputX;

    [Header("Player Movement")]
    public float Player_Speed = 5f;
    public AudioClip Player_FootStep_Sound;
    private bool isRight;

    [Header("Dust control")]
    public GameObject dustPrefab_Run;
    public Transform dustPoint;
    public GameObject dustPrefab_Jump;

    [Header("Player Jump")]
    private bool isGrounded;
    public float Player_Jump_Force = 6f;
    public AudioClip Player_Landing_Sound;
    public AudioClip Player_Jumping_Sound;
    
    [Header("Khai Bao")]
    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource audioSource;

    [Header("Player_Dead")]
    public GameObject GameOverUI;
    public AudioClip DeadSound;

    [Header("FlameSkill")]
    public GameObject FlamePrefabs;
    public Transform FlamePoint;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        //pull_push_speed = Player_Speed;
        oldspeed = Player_Speed;
        maxHealth = 100000;
        Damage_Blessing_Root = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMovement();
        PlayerJump();
        PlayerCrouch();
        PlayerCrouchAttack();
        PlayerUsingHealthBottle();
        PlayerRolling();
        PlayerPray();
        PlayerJumpAttack();
        PlayerClimb();
        PlayerAttack();
        PlayerWallJump();
        //PlayerPull_Push();
    }
    
    void PlayerMovement()
    {
        
        InputX = Input.GetAxisRaw("Horizontal");
        if (isRolling || isPraying || isJumpAttack || isClimbing || isWallGrab) return;
        rb.velocity = new Vector2(InputX * Player_Speed, rb.velocity.y);

        if (InputX > 0 && isRight) { FLipX(); isRight = false; }
        else if (InputX < 0 && !isRight) { FLipX(); isRight = true; }

        animator.SetBool("isRun", InputX != 0 && isGrounded && !isCrouch && !isHealing && !isRolling && !isClimbing);

        

    }
    void PlayerClimb()
    {
        animator.SetBool("isClimb", isClimbing);
        if (isClimbing)
        {
            Vector2 inputVector = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
            rb.velocity = inputVector * ClimbSpeed;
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

    void PlayerWallJump()
    {
        animator.SetBool("isHanging", isWallGrab);
        
        isOnWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, wallLayer);
        if (isOnWall)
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
                int JumpDir = isRight ? 1 : -1;
                rb.velocity = new Vector2(JumpDir * wallJumpHorizontal, wallJumpForce);
                
            }
        }
        else
        {
            isWallGrab = false;
            rb.gravityScale = 1f;
        }
    }
    void FLipX()
    {
        Vector3 lo = transform.localScale;
        lo.x *= -1;
        transform.localScale = lo;
    }
    void PlayerCrouch()
    {
        
        animator.SetBool("isCrouch", Input.GetKey(KeyCode.LeftShift));
        if (Input.GetKeyDown(KeyCode.LeftShift) && !isClimbing && !isWallGrab)
        {
            isCrouch = true;
            Player_Speed = 0f;
        }
        else if (!Input.GetKey(KeyCode.LeftShift))
        {
            isCrouch = false;
            Player_Speed = oldspeed;
        }
    }
    void PlayerCrouchAttack()
    {
        if(currentAttackCDTime > 0)
        {
            currentAttackCDTime -= Time.deltaTime;
        }
        if (isCrouch && Input.GetMouseButtonDown(0) && currentAttackCDTime <= 0 && !isClimbing)
        {
            Attack_Damage = crouch_Attack_Damage;
            animator.SetTrigger("crouchAttack");
            currentAttackCDTime = Crouch_Attack_CD;
        }
    }
    void PlayerUsingHealthBottle()
    {
        
        animator.SetBool("isHealing", isHealing);
        if (Input.GetKeyDown(KeyCode.F) && rb.velocity == Vector2.zero && !isClimbing)
        {
            if (Health <= maxHealth && currentHealingCD <= 0 && !isCrouch)
            {
                Health += (maxHealth - Health < HealAmount) ? maxHealth - Health : HealAmount;
                isHealing = true;
                healingTime = 0.4f;
                currentHealingCD = HealingCD;
            }
        }
        
        if (healingTime > 0f)
        {
            Player_Speed = 0f;
            healingTime -= Time.deltaTime;
        }
        if (healingTime <= 0f && !isCrouch)
        {
            Player_Speed = oldspeed;
            isHealing = false;
        }
        if (currentHealingCD > 0f)
        {
            currentHealingCD -= Time.deltaTime;
        }
    }
    void PlayerPray()
    {
        
        float dmgwithoutBlessing = 1f;
        if (Input.GetKeyDown(KeyCode.P) && currentPrayCD <= 0 && !isClimbing && !isWallGrab)
        {
            animator.SetBool("isRun", false);
            animator.SetTrigger("pray");
            
            isPraying = true;
            Damage_Blessing_Root = Damage_Blessing;
            currentBlessingTime = blessingTime;
            currentPrayCD = PrayCD;
            currentPrayingTime = PrayingTime;
        }
        if (currentPrayingTime > 0f)
        {
            currentPrayingTime -= Time.deltaTime;
        }
        if (currentPrayingTime <= 0f)
        {
            isPraying = false;
        }

        if (currentPrayCD > 0f)
        {
            currentPrayCD -= Time.deltaTime;
        }

        if (currentBlessingTime > 0f)
        {
            currentBlessingTime -= Time.deltaTime;
        }
        if (currentBlessingTime <= 0f)
        {
            Damage_Blessing_Root = dmgwithoutBlessing;
        }

    }
    void PlayerRolling()
    {
        if (Input.GetKeyDown(KeyCode.R) && currentRollCD <= 0f && !isClimbing && !isWallGrab)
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
    void PlayerAttack()
    {
        

        if (Input.GetMouseButtonDown(0) && !isClimbing && !isCrouch && !isHealing && !isPraying && !isRolling && !isJumpAttack && !isWallGrab)
        {
            if (currentAttackCDTime > 0f)
            {
                currentAttackCDTime -= Time.deltaTime;
            }
            if (currentAttackCDTime <= 0f)
            {
                count++;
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
        }
    }
    void PlayerJumpAttack()
    {
        if (Input.GetKey(KeyCode.S) && isGrounded != true && Input.GetMouseButtonDown(0) && !isClimbing)
        {
            Attack_Damage = JumpAttack_Damage;
            animator.SetTrigger("jumpAttack");
            isJumpAttack = true;
            rb.AddForce(new Vector2(0f, Vector2.down.y * JumpAttack_Force), ForceMode2D.Impulse);
        }
        else if (isGrounded)
        {
            isJumpAttack = false;
        }
    }
    //Dieu khien player di chuyen trai phai
    void PlayerTakeDamage(float EnemyDamage)
    {
        Health -= EnemyDamage;
        animator.SetTrigger("Hurt");
        if (Health <= 0)
        {
            Player_Death();
        }
    }
    public void SpawnFlame()
    {
        GameObject dust = Instantiate(FlamePrefabs, FlamePoint.position, Quaternion.identity);
        Destroy(dust, 0.6f);
    }
    public void SpawnDust()
    {
        GameObject dust = Instantiate(dustPrefab_Run, dustPoint.position, Quaternion.identity);
        Destroy(dust, 0.6f);
    }
    public void SpawnLandingDust()
    {
        GameObject dust = Instantiate(dustPrefab_Jump, dustPoint.position, Quaternion.identity);
        Destroy(dust, 0.9f);
    }
    
    //Dieu khien player nhay
    void PlayerJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isClimbing && !isWallGrab)
        {
            rb.AddForce(Player_Jump_Force * Vector2.up, ForceMode2D.Impulse);
            Play_Jump_Sound();
            
        }
    }
    //set dieu kien Ground
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("isJump", false);
            SpawnLandingDust();
            Play_Landing_Sound();
        }
    }
    public void Play_Landing_Sound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(Player_Landing_Sound, 1f);
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            animator.SetBool("isJump", true);
            SpawnLandingDust();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ladder"))
        {
            isClimbing = true;
            rb.gravityScale = 0f;
            rb.velocity = Vector2.zero;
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
    //nguoi choi chet
    public void Player_Death()
    {
        GameOverUI.SetActive(true);
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(DeadSound, 1);
        animator.SetBool("isDead", true);
        
        //gameObject.SetActive(false);
    }

    //am thanh jump
    public void Play_Jump_Sound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(Player_Jumping_Sound, 1);
    }

    //am thanh tieng buoc chan
    public void Play_PlayerFootStep_Sound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(Player_FootStep_Sound, 1f);
    }    
    public void PlayerAttackComboSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(AttackComboSounds[count - 1], 1f);
    }
    public void PlayerCrouchAttackSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(AttackComboSounds[3], 1f);
    }
}
