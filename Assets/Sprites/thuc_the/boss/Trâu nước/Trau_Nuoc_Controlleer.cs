using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trau_Nuoc_Controlleer : MonoBehaviour
{
    public Transform player; // tham chiếu đến player
    public float followRange = 8f; // khoảng cách boss bắt đầu dí theo player
    public float attackRange = 3f; // khoảng cách boss dừng lại và tấn công
    public float moveSpeed = 2f; // tốc độ di chuyển
    public Transform homePoint; // vị trí ban đầu để boss quay về


    private Rigidbody2D rb;
    private Animator anim;
    private TrauNuocAttackSystem attackController; // script tấn công


    private Vector2 moveDirection;
    private bool isReturningHome = false;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        attackController = GetComponent<TrauNuocAttackSystem>();
    }


    void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);


        // Nếu player trong tầm thì dí theo
        if (distanceToPlayer <= followRange)
        {
            isReturningHome = false;
            if (distanceToPlayer > attackRange)
            {
                // di chuyển về phía player
                MoveTowards(player.position);
            }
            else
            {
                // dừng và tấn công
                StopMoving();
                attackController.HandleAttack(distanceToPlayer);
            }
        }
        else
        {
            // Player ra khỏi tầm thì boss quay về nhà
            ReturnHome();
        }


        // Cập nhật animation
        anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
    }


    void MoveTowards(Vector2 target)
    {
        Vector2 direction = (target - (Vector2)transform.position).normalized;
        rb.velocity = new Vector2(direction.x * moveSpeed, rb.velocity.y);
        Flip(direction.x);
    }


    void StopMoving()
    {
        rb.velocity = new Vector2(0, rb.velocity.y);
    }


    void ReturnHome()
    {
        float distanceHome = Vector2.Distance(transform.position, homePoint.position);


        if (distanceHome > 0.1f)
        {
            MoveTowards(homePoint.position);
        }
        else
        {
            StopMoving();
        }
    }


    void Flip(float dirX)
    {
        if (dirX > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (dirX < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }
}
