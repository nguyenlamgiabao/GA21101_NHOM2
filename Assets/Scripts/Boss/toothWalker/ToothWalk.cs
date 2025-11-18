using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToothWalk : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator animator;
    public Rigidbody2D rb;

    [Header("Stats")]
    public float moveSpeed = 2.5f;
    public float aggroRange = 6f;
    public float attackRange = 1.2f;
    public float attackCooldown = 1f;

    Vector3 homePos;
    float attackTimer = 0f;

    bool isAttacking = false;
    bool isDead = false;

    public AudioClip AttackSound;
    public AudioClip AttackSound_2;
    public AudioClip DeadSound;

    public float baseLocalScale_x = 1f;
    void Start()
    {
        homePos = transform.position;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        player = FindObjectOfType<Player>().transform;
    }

    void Update()
    {
        isDead = GetComponent<ToothWalkerHealth>().GetDeadStatus();
        if (isDead) return;
        attackTimer -= Time.deltaTime;

        float dis = Vector2.Distance(transform.position, player.position);

        // Nếu đang tấn công → đứng im → return
        if (isAttacking)
        {
            animator.SetBool("isRun", false);
            return;
        }

        // Trong tầm phát hiện
        if (dis <= aggroRange)
        {
            if (dis <= attackRange)
                Attack();
            else
                Chase();
        }
        else
        {
            ReturnHome();
        }

        Flip();
    }

    void Chase()
    {
        animator.SetBool("isRun", true);

        Vector2 target = new Vector2(player.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
    }

    void Attack()
    {
        animator.SetBool("isRun", false);

        if (attackTimer <= 0f)
        {
            animator.SetTrigger("Attack");
            attackTimer = attackCooldown;

            isAttacking = true; // khóa di chuyển lại

            // mở khóa sau 0.35–0.6s tùy animation
            StartCoroutine(EndAttack());
        }
    }

    IEnumerator EndAttack()
    {
        // thời gian animation (tự chỉnh)
        yield return new WaitForSeconds(0.6f);

        isAttacking = false;
    }

    void ReturnHome()
    {
        if (Vector2.Distance(transform.position, homePos) < 0.1f)
        {
            animator.SetBool("isRun", false);
            return;
        }

        animator.SetBool("isRun", true);
        Vector2 target = new Vector2(homePos.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
    }

    void Flip()
    {
        Vector3 lo = transform.localScale;
        
        if (player == null) return;

        if (player.position.x > transform.position.x)
        {
            lo.x = Mathf.Abs(lo.x) * 1 * baseLocalScale_x;
            transform.localScale = lo;
        }
        else
        {
            lo.x = Mathf.Abs(lo.x) * -1 * baseLocalScale_x;
            transform.localScale = lo;
        }

    }
    public void PlayAttackSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(AttackSound, 1f);
    }
    public void PlayAttack_2Sound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(AttackSound_2, 1f);
    }
    public void PlayDeadSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(DeadSound, 1f);
    }
}
