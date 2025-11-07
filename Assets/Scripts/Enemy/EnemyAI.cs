using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float Speed = 5f;

    [Header("Position Settings")]
    public float PosStart;
    public float PosEnd;
    private bool movingRight = true;

    [Header("Component Settings")]
    private Animator animator;


    private bool SeePlayer;
    private Transform PlayerTransform;
    private float distanceToAttack= 1f;
    private Rigidbody2D rb;
    private Vector2 startPosition;
    private float distanceToGoHome= 3f;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
    }

    void Update()
    {
        MoveAfterSeePlayer();
        Move();
    }


    void Move()
    {
        // Nếu đang đuổi player hoặc đang quay về thì không tuần tra
        if (SeePlayer || IsReturningHome()) return;

        animator.SetBool("IsWalk", true);
        int dir = movingRight ? 1 : -1;
        rb.velocity = new Vector2(dir * Speed, rb.velocity.y);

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

    void Flip()
    {
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

    bool IsReturningHome()
    {
        // Kiểm tra xem enemy có đang ở xa vị trí gốc không
        float distance = Vector2.Distance(transform.position, startPosition);
        return distance > 10f && !SeePlayer;
    }

    void MoveAfterSeePlayer()
    {
        // Nếu không thấy player thì quay về nhà
        if (!SeePlayer)
        {
            float distanceFromEnemyToHome = Vector2.Distance(startPosition, transform.position);

            if (distanceFromEnemyToHome > 10f)
            {
                float dir = Mathf.Sign(startPosition.x - transform.position.x);
                rb.velocity = new Vector2(dir * Speed, rb.velocity.y);
                animator.SetBool("IsWalk", true);

                // Đảo hướng nếu cần
                if (movingRight && dir < 0)
                {
                    movingRight = false;
                    Flip();
                }
                else if (!movingRight && dir > 0)
                {
                    movingRight = true;
                    Flip();
                }
            }
            else
            {
                // Đã về nhà -> dừng lại và tiếp tục tuần tra
                rb.velocity = Vector2.zero;
                animator.SetBool("IsWalk", false);
                SeePlayer = false;
            }

            return;
        }

        // Nếu đang thấy player thì đuổi
        if (PlayerTransform == null) return;

        float dirToPlayer = Mathf.Sign(PlayerTransform.position.x - transform.position.x);
        float distanceFromEnemyToPlayer = Vector2.Distance(PlayerTransform.position, transform.position);

        if (distanceFromEnemyToPlayer > distanceToAttack)
        {
            rb.velocity = new Vector2(dirToPlayer * Speed, rb.velocity.y);
            animator.SetBool("IsWalk", true);

            if (movingRight && dirToPlayer < 0)
            {
                movingRight = false;
                Flip();
            }
            else if (!movingRight && dirToPlayer > 0)
            {
                movingRight = true;
                Flip();
            }
        }
        else
        {
            rb.velocity = Vector2.zero;
            animator.SetBool("IsWalk", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SeePlayer = true;
            PlayerTransform = collision.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SeePlayer = false;
        }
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
