using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class necromancer : MonoBehaviour
{
    [Header("Ranges")]
    public float detectRange = 8f;   // tầm phát hiện
    public float attackRange = 3f;   // tầm đánh

    [Header("Move")]
    public float moveSpeed = 2f;

    [Header("Attack")]
    public float attackCooldown = 2f;
    private float attackTimer = 0f;

    [Header("Refs")]
    public Transform player;
    public Animator anim;
    public GameObject attackPrefab; // chỉ 1 skill

    void Start()
    {
        if (!anim) anim = GetComponent<Animator>();
        if (!player) player = FindAnyObjectByType<Player>().GetComponent<Transform>();
    }

    void Update()
    {
        if (GetComponent<AllEnemyHealth>().GetDeadStatus()) { anim.Play("dead"); };
        if (player == null || GetComponent<AllEnemyHealth>().GetDeadStatus()) return;

        float dist = Vector2.Distance(transform.position, player.position);

        // giảm cooldown
        if (attackTimer > 0f) attackTimer -= Time.deltaTime;

        if (dist > detectRange)
        {
            // ngoài tầm → idle
            anim.SetBool("Move", false);
            return;
        }

        if (dist <= attackRange)
        {
            // trong tầm đánh
            if (attackTimer <= 0f)
            {
                DoAttack();
            }
            else
            {
                // skill đang hồi → đứng im
                anim.SetBool("Move", false);
                FacePlayer();
            }
            return;
        }

        // ngoài tầm đánh nhưng trong tầm phát hiện → di chuyển
        MoveTowardsPlayer();
    }

    void MoveTowardsPlayer()
    {
        anim.SetBool("Move", true);

        Vector2 dir = (player.position - transform.position).normalized;
        transform.position += (Vector3)dir * moveSpeed * Time.deltaTime;

        FacePlayer();
    }

    void FacePlayer()
    {
        float dirX = player.position.x - transform.position.x;
        if ((dirX > 0 && transform.localScale.x < 0) ||
            (dirX < 0 && transform.localScale.x > 0))
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1f;
            transform.localScale = scale;
        }
    }

    void DoAttack()
    {
        // random animation 1,2,3
        int attackIndex = Random.Range(1, 4);
        anim.SetTrigger("attack" +  attackIndex);

        attackTimer = attackCooldown; // reset cooldown
    }

    // animation event gọi
    public void SpawnAttack()
    {
        if (player == null || attackPrefab == null) return;

        Instantiate(attackPrefab, player.position, Quaternion.identity);
    }
}
