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

    [Header("Home System")]
    public Vector3 homePos;
    public float returnDistance = 20f;
    private bool isReturningHome = false;

    [Header("Special Attack")]
    public GameObject petrifyWarningPrefab;
    public float petrifyRange = 12f;
    public float petrifyCastTime = 1.5f;
    public float petrifyFreezeTime = 2f;
    public float petrifyCooldown = 10f;
    private float petrifyCDTimer = 0;

    [Header("Combat")]
    public float attackRange = 2.5f;
    public float walkRange = 6f;
    public float runRange = 15f;
    public float moveSpeedWalk = 2f;
    public float moveSpeedRun = 4f;
    public float moveSpeedReturn = 4f;
    private bool isAttacking = false; 


    [Header("AI Timers")]
    public float timeBetweenAttacks = 1f;
    private float attackCooldown = 0f;
    private bool isPetrifying = false;
    private Rigidbody2D playerRB;

    // ================== IDLE FIX ==================
    private float idleTimer = 0f;
    private float idleChangeTime = 4f; // Chuyển idle mỗi 4s
    private string currentIdle = "idle1"; // Theo dõi idle hiện tại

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
        if (isPetrifying) return;

        petrifyCDTimer -= Time.deltaTime;
        attackCooldown -= Time.deltaTime;

        float distToPlayer = Vector2.Distance(transform.position, player.position);
        FlipToPlayer(); // Dùng vị trí player để flip

        // Quá xa → về nhà
        if (distToPlayer > returnDistance)
        {
            ReturnHome();
            return;
        }

        // Đang về nhà nhưng player gần → hủy
        if (isReturningHome && distToPlayer <= runRange)
            isReturningHome = false;

        if (isReturningHome)
        {
            ReturnHome();
            return;
        }

        // Ưu tiên: Hóa đá
        if (distToPlayer <= petrifyRange && distToPlayer > attackRange && petrifyCDTimer <= 0)
        {
            StartCoroutine(PetrifyRoutine());
            return;
        }

        // Ưu tiên cao: Đánh thường
        if (distToPlayer <= attackRange)
        {
            rb.velocity = Vector2.zero;
            if (!isAttacking)
                HandleAttack();
            return;
        }

        // DỪNG KHI GẦN QUÁ (tránh jitter)
        if (distToPlayer <= attackRange)
        {
            rb.velocity = Vector2.zero;
            PlayAnim("idle1");
            return;
        }

        // Di chuyển theo khoảng cách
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

    void FlipToPlayer()
    {
        if (player == null) return;

        Vector3 scale = transform.localScale;
        float originalAbs = Mathf.Abs(scale.x);

        if (player.position.x > transform.position.x)
            scale.x = originalAbs;      // Phải
        else
            scale.x = -originalAbs;     // Trái

        transform.localScale = scale;
    }

    // ================== IDLE FIX ==================
    void IdleState()
    {
        rb.velocity = Vector2.zero;

        // Cập nhật timer
        idleTimer += Time.deltaTime;

        // Đủ thời gian → random idle mới
        if (idleTimer >= idleChangeTime)
        {
            idleTimer = 0f;

            // 80% idle1, 20% idle2
            if (Random.value < 0.8f)
                currentIdle = "idle1";
            else
                currentIdle = "idle2";
        }

        PlayAnim(currentIdle);
    }

    void HandleAttack()
    {
        if (attackCooldown > 0 || isAttacking) return;

        attackCooldown = timeBetweenAttacks;
        int atk = Random.Range(1, 4);
        string attackAnim = "attack" + atk;
        StartCoroutine(AttackRoutine(attackAnim));
    }
    IEnumerator AttackRoutine(string attackAnim)
    {
        isAttacking = true;
        rb.velocity = Vector2.zero;

        // Bắt đầu animation
        PlayAnim(attackAnim);

        // Đợi animation kết thúc (lấy thời gian từ Animator)
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        float animLength = stateInfo.length;

        yield return new WaitForSeconds(animLength);

        // === NGHỈ 1 GIÂY TẠI CHỖ SAU KHI ĐÁNH XONG ===
        PlayAnim("idle1"); // hoặc để idle hiện tại
        yield return new WaitForSeconds(1f);

        isAttacking = false;
    }
    void MoveTowards(Vector2 target, float speed)
    {
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        rb.velocity = new Vector2(dir.x * speed, rb.velocity.y);
    }

    // ===================== PETRIFY =====================
    IEnumerator PetrifyRoutine()
    {
        isPetrifying = true;
        rb.velocity = Vector2.zero;
        PlayAnim("special");

        // Tạo warning
        GameObject warn = Instantiate(petrifyWarningPrefab, transform.position + new Vector3(0f, 1f, 0f), Quaternion.identity);
        warn.transform.SetParent(transform);

        // Đợi 1s cảnh báo
        yield return new WaitForSeconds(1f);

        // KIỂM TRA player còn trong phạm vi không
        float distToPlayer = Vector2.Distance(transform.position, player.position);
        if (distToPlayer > petrifyRange)
        {
            // Player thoát → hủy skill
            Destroy(warn);
            petrifyCDTimer = petrifyCooldown;
            isPetrifying = false;
            yield break;
        }

        // Player còn trong tầm → THỰC HIỆN HÓA ĐÁ
        Destroy(warn);
        FreezePlayer(true);

        // Cast time (animation)
        yield return new WaitForSeconds(petrifyCastTime);

        // Gordon chạy tới + đánh trong lúc freeze
        float freezeTimer = petrifyFreezeTime;
        while (freezeTimer > 0f)
        {
            freezeTimer -= Time.deltaTime;
            float dist = Vector2.Distance(transform.position, player.position);

            if (dist <= attackRange)
            {
                rb.velocity = Vector2.zero;
                HandleAttack();
            }
            else
            {
                PlayAnim("run");
                Vector2 dir = (player.position - transform.position).normalized;
                rb.velocity = new Vector2(dir.x * moveSpeedRun, rb.velocity.y);
            }
            yield return null;
        }

        FreezePlayer(false);

        // Reset CD
        petrifyCDTimer = petrifyCooldown;
        attackCooldown = 0f;
        isPetrifying = false;
    }


    void FreezePlayer(bool state)
    {
        if (playerRB == null) return;
        if (state)
        {
            playerRB.velocity = Vector2.zero;
            if (PlayerSpriteRenderer != null)
            {
                PlayerSpriteRenderer.color = Color.gray;
            }
            playerRB.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        }
        else
        {
            if (PlayerSpriteRenderer != null)
            {
                PlayerSpriteRenderer.color = Color.white;
            }
            playerRB.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    void ReturnHome()
    {
        isReturningHome = true;
        float distHome = Vector2.Distance(transform.position, homePos);
        if (distHome <= 0.2f)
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
}
