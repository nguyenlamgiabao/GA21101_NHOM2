using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllEnemyHealth : MonoBehaviour
{
    public float Health;
    public float DamageTaken;
    private Animator animator;
    private Rigidbody2D rb;

    public string DeadAnimatorString = "Dead";
    public float DeadTime;

    public int Award;
    private int isDeadHappen = 0;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            DamageTaken = collision.GetComponentInParent<PlayerAttack>().GetDamage();
            TakeDamage();
        }
        if (collision.gameObject.CompareTag("fireball"))
        {
            DamageTaken = collision.GetComponent<fireBall>().GetDamage();
            TakeDamage();
        }
    }
    void TakeDamage()
    {
        Health -= DamageTaken;
        if (Health <= 0f)
        {
            Dead();
        }
    }
    void Dead()
    {
        rb.linearVelocity = Vector2.zero;
        Destroy(gameObject, DeadTime);
        if (isDeadHappen == 0)
        {
            isDeadHappen ++;
            animator.SetTrigger(DeadAnimatorString);
            int ramdomBetweenAward = Random.Range(Award / Award, Award * Award);
            GetComponent<SpawnCoin>().SpawnCoins(transform.position, ramdomBetweenAward);
        }
    }
    public bool GetDeadStatus()
    {
        return Health <= 0f;
    }
}
