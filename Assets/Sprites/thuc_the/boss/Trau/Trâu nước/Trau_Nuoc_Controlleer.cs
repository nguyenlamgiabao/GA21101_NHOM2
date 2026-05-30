using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trau_Nuoc_Controlleer : MonoBehaviour
{
    public Transform player;
    public float followRange = 8f;
    public float attackRange = 3f;
    public float moveSpeed = 2f;

    private Rigidbody2D rb;
    private Animator anim;
    private TrauNuocAttackSystem attackController;

    private Vector2 spawnPoint;
    private bool isReturningHome = false;

    public AudioClip cackSound;
    public AudioClip AxeVooSound;
    public AudioClip footStepSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        attackController = GetComponent<TrauNuocAttackSystem>();
        player = FindObjectOfType<Player>().transform;
        spawnPoint = transform.position;
    }

    void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= followRange)
        {
            isReturningHome = false;

            // Nếu còn xa thì vừa di chuyển vừa tấn công (cho phép skill bắn trong lúc chạy)
            if (distanceToPlayer > 1f)
            {
                MoveTowards(player.position);
                attackController.HandleAttack(distanceToPlayer);
            }
            else // Nếu đủ gần thì có thể đánh thường
            {
                StopMoving();
                attackController.HandleAttack(distanceToPlayer);
            }
        }
        else
        {
            ReturnHome();
        }

        anim.SetBool("isRun", rb.linearVelocity != Vector2.zero);
    }

    void MoveTowards(Vector2 target)
    {
        Vector2 direction = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);
        Flip(direction.x);
    }

    void StopMoving()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    void ReturnHome()
    {
        float distanceHome = Vector2.Distance(transform.position, spawnPoint);
        if (distanceHome > 0.1f)
            MoveTowards(spawnPoint);
        else
            StopMoving();
    }

    void Flip(float dirX)
    {
        if (dirX != 0)
            FlipX(dirX);
    }

    void FlipX(float dir)
    {
        int face = dir > 0 ? 1 : -1;
        Vector3 lo = transform.localScale;
        lo.x = face * Mathf.Abs(lo.x);
        transform.localScale = lo;
    }

    public void PlayFootStepSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(footStepSound, 1f);
    }

    public void PlayAxeVooSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(AxeVooSound, 1f);
    }

    public void PlayCackSound()
    {
        FindObjectOfType<Audio_Management>().Play_VFX_Sound(cackSound, 1f);
    }
}
