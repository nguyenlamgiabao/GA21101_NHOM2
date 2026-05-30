using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float Speed = 5f;

    [Header("Position Settings")]
    [SerializeField] private float PosStart;
    [SerializeField] private float PosEnd;
    private bool movingRight = true;
    private Vector2 startPosition;

    [Header("Component Settings")]
    private Animator animator;
    private Rigidbody2D rb;

    [Header("Player Detection")]
    private Transform PlayerTransform;
    private bool SeePlayer;
    [SerializeField] private float distanceToDetect = 8f;
    [SerializeField] private float distanceToAttack = 1f;
    [SerializeField] private float distanceToGoHome = 3f;

    public float Damage = 10f;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
    }

    void Update()
    {
        // Kiểm tra khoảng cách với player (nếu đang có)
        if (PlayerTransform != null && !GetComponent<AllEnemyHealth>().GetDeadStatus())
        {
            float distance = Vector2.Distance(transform.position, PlayerTransform.position);
            SeePlayer = distance < distanceToDetect;
        }
    }

    void FixedUpdate()
    {
        if (SeePlayer)
            ChasePlayer();
        else if (IsFarFromHome())
            ReturnHome();
        else
            Patrol();
    }

    // --- Tuần tra ---
    void Patrol()
    {
        animator.SetBool("IsWalk", true);
        int dir = movingRight ? 1 : -1;
        rb.linearVelocity = new Vector2(dir * Speed, rb.linearVelocity.y);

        if (movingRight && transform.position.x >= PosEnd)
        {
            movingRight = false;
            Flip();
        }
        else if (!movingRight && transform.position.x <= PosStart)
        {
            movingRight = true;
            Flip();
        }
    }

    // --- Đuổi theo player ---
    void ChasePlayer()
    {
        if (PlayerTransform == null) return;

        float dirToPlayer = PlayerTransform.position.x - transform.position.x;
        float distance = Mathf.Abs(dirToPlayer);
        dirToPlayer = Mathf.Sign(dirToPlayer);

        if (distance > distanceToAttack)
        {
            rb.linearVelocity = new Vector2(dirToPlayer * Speed, rb.linearVelocity.y);
            animator.SetBool("IsWalk", true);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsWalk", false);
            animator.SetTrigger("Attack1");
        }

        // Cập nhật hướng
        if ((movingRight && dirToPlayer < 0) || (!movingRight && dirToPlayer > 0))
        {
            movingRight = !movingRight;
            Flip();
        }
    }

    // --- Quay về nhà ---
    void ReturnHome()
    {
        float dir = startPosition.x - transform.position.x;
        float distance = Mathf.Abs(dir);

        if (distance > 0.1f)
        {
            dir = Mathf.Sign(dir);
            rb.linearVelocity = new Vector2(dir * Speed, rb.linearVelocity.y);
            animator.SetBool("IsWalk", true);

            if ((movingRight && dir < 0) || (!movingRight && dir > 0))
            {
                movingRight = !movingRight;
                Flip();
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsWalk", false);
            // Quay về hướng ban đầu để tuần tra
            movingRight = true;
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    bool IsFarFromHome()
    {
        return Vector2.Distance(transform.position, startPosition) > distanceToGoHome && !SeePlayer;
    }

    void Flip()
    {
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SeePlayer = true;
            PlayerTransform = collision.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SeePlayer = false;
        }
    }
    public float GetDamage()
    {
        return Damage;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector2(PosStart, transform.position.y - 0.5f), new Vector2(PosStart, transform.position.y + 0.5f));
        Gizmos.DrawLine(new Vector2(PosEnd, transform.position.y - 0.5f), new Vector2(PosEnd, transform.position.y + 0.5f));

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(startPosition == Vector2.zero ? transform.position : startPosition, distanceToGoHome);
    }
}
