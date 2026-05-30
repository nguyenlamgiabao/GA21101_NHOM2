using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConTrauLonDiChuyen : MonoBehaviour
{
    [Header("Cài đặt di chuyển")]
    public float moveSpeed = 3f;
    //public Transform groundCheck;        // optional: kiểm tra đất (nếu cần)

    [Header("Tầm nhìn & tấn công")]
    public float detectionRange = 8f;     // tầm phát hiện player
    public float attackRange = 1.5f;      // tầm đánh
    public float attackCooldown = 1.2f;   // thời gian giữa các đòn đánh
    public int damage = 20;
    public float currentAttackCoolDown;

    [Header("Vị trí ban đầu")]
    public Vector3 startPosition;        // sẽ tự lấy ở Start()

    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    private bool isFacingRight = true;
    private bool canAttack = true;
    private bool returningHome = false;

    public AudioClip footStepSound;
    public AudioClip BreathingSound;
    public AudioClip AttackSound;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        startPosition = transform.position; // nhớ vị trí spawn
    }

    void Update()
    {
        if (currentAttackCoolDown > 0f)
        {
            currentAttackCoolDown -= Time.deltaTime;
            rb.linearVelocity = Vector2.zero;

        }

        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // 1. Player trong tầm phát hiện → đuổi theo
        if (distanceToPlayer <= detectionRange)
        {
            returningHome = false;

            // Di chuyển tới player
            Vector2 direction = (player.position - transform.position).normalized;
            if (currentAttackCoolDown <= 0f)
            {
                rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);
            }

            // Flip sprite
            if (direction.x > 0 && !isFacingRight) Flip();
            if (direction.x < 0 && isFacingRight) Flip();

            // Vào tầm đánh → tấn công
            if (distanceToPlayer <= attackRange)
            {
                rb.linearVelocity = Vector2.zero; // dừng lại
                if (canAttack)
                    StartCoroutine(Attack());
            }
            else
            {
                // Đang đuổi nhưng chưa tới tầm đánh
                anim.SetBool("isRun", rb.linearVelocity != Vector2.zero);
            }
        }
        // 2. Player ra khỏi tầm → về nhà
        else
        {
            if (!returningHome)
            {
                returningHome = true;
                anim.SetBool("isRun", rb.linearVelocity != Vector2.zero);
            }

            ReturnToStartPosition();
        }
    }

    void ReturnToStartPosition()
    {
        Vector2 direction = (startPosition - transform.position).normalized;
        float distanceToHome = Vector2.Distance(transform.position, startPosition);

        if (distanceToHome > 0.2f)
        {
            rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);

            if (direction.x > 0 && !isFacingRight) Flip();
            if (direction.x < 0 && isFacingRight) Flip();
        }
        else
        {
            // Đã về tới nơi
            transform.position = startPosition;
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("isRun", rb.linearVelocity != Vector2.zero);
            returningHome = false;
        }
    }

    IEnumerator Attack()
    {
        canAttack = false;
        anim.SetTrigger("attack");
        rb.linearVelocity = Vector2.zero;

        currentAttackCoolDown = attackCooldown;
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, 1);
    }

    // Vẽ gizmos trong Scene view để dễ chỉnh tầm
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(startPosition, 0.3f);
    }
    public void PlayerFootStepSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(footStepSound, 1f);
    }
    public void PlayBreathingSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(BreathingSound, 1f);
    }
    public void PlayerAttackSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(AttackSound, 1f);
    }
}
