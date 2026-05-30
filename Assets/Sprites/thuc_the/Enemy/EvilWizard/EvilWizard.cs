
using Unity.VisualScripting;
using UnityEngine;

public class EvilWizard : MonoBehaviour
{
    [Header("Refs")]
    public Transform player;
    public Animator animator;
    public Rigidbody2D rb;

    [Header("Stats")]
    public float moveSpeed = 2.5f;
    public float chaseRange = 8f;
    public float stopDistance = 1f;
    public float returnDistance = 10f;

    [Header("Attack Settings")]
    public float attackDuration = 0.5f;    // thời gian animation attack
    public float attackCooldown = 1.2f;
    private float attackTimer = 0f;
    private float attackAnimTimer = 0f;
    private bool isAttacking = false;

    [Header("Summon")]
    public float summonChance = 0.2f; // 20%
    public GameObject summonPrefab;

    private Vector3 homePos;

    void Start()
    {
        homePos = transform.position;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        player = FindAnyObjectByType<Player>().transform;
    }

    void Update()
    {
        attackTimer -= Time.deltaTime;

        if (isAttacking)
        {
            AttackUpdate();
            return;
        }

        MovementAndLogic();
    }

    // ----------------------------
    //        ATTACK LOGIC
    // ----------------------------
    void StartAttack()
    {
        isAttacking = true;
        attackAnimTimer = attackDuration;
        attackTimer = attackCooldown;

        // Random attack1 / attack2
        if (Random.value < 0.5f)
            animator.SetTrigger("Attack1");
        else
            animator.SetTrigger("Attack2");

        rb.linearVelocity = Vector2.zero;

        // Summon prefab gan
        if (Random.value < summonChance)
        {
            Instantiate(summonPrefab, transform.position, Quaternion.identity);
        }
    }

    void AttackUpdate()
    {
        attackAnimTimer -= Time.deltaTime;

        // đứng yên khi tấn công
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        if (attackAnimTimer <= 0)
        {
            isAttacking = false;
        }
    }


    void MovementAndLogic()
    {
        float distToPlayer = Vector2.Distance(transform.position, player.position);
        float distToHome = Vector2.Distance(transform.position, homePos);

        // --- Player quá xa → về nhà ---
        if (distToPlayer > chaseRange)
        {
            // đủ gần home thì đứng im (không wobble qua lại)
            if (distToHome > 0.8f)
            {
                MoveTowards(homePos);
                animator.SetBool("isRun", true);
            }
            else
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                animator.SetBool("isRun", false);
            }
            return;
        }

        // --- Chase player ---
        if (distToPlayer > stopDistance)
        {
            MoveTowards(player.position);
            animator.SetBool("isRun", true);
        }
        else
        {
            // --- Tới gần thì đứng lại ---
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            animator.SetBool("isRun", false);

            // --- Attack ---
            if (attackTimer <= 0)
            {
                StartAttack();
            }
        }
    }

    // ----------------------------
    //         MOVE FUNCTION
    // ----------------------------
    void MoveTowards(Vector3 target)
    {
        Vector2 dir = (target - transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);

        // flip hướng nhìn
        if (dir.x != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(dir.x), 1, 1);
        }
    }
}