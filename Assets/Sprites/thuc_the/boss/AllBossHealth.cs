using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllBossHealth : MonoBehaviour
{
    public float thisBossHealth = 600f;
    public GameObject ObjectToSpawnWhenDead;
    public string DeadAnimation = "Dead";
    private Animator animator;

    public float deadTime = 1f;

    Rigidbody2D rb;
    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        Dead();
    }
    void TakeDamage()
    {
        float damageTaken = FindObjectOfType<PlayerAttack>().GetDamage();
        thisBossHealth -= damageTaken;
    }
    void TakeFireBallDamage()
    {
        float FireBallDamageTaken = FindObjectOfType<fireBall>().GetDamage();
        thisBossHealth -= FireBallDamageTaken;
    }
    void Dead()
    {
        if (thisBossHealth <= 0f)
        {
            if (ObjectToSpawnWhenDead != null)
            {
                ObjectToSpawnWhenDead.SetActive(true);
            }
            
            animator.SetTrigger(DeadAnimation);

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
            
            Destroy(gameObject, deadTime);
            
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            TakeDamage();
        }
        if (collision.gameObject.CompareTag("fireball"))
        {
            TakeFireBallDamage();
        }
    }

    public bool GetDeadStatus()
    {
        return thisBossHealth <= 0f;
    }
}
