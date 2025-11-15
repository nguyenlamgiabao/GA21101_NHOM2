using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GordonHP : MonoBehaviour
{
    public float Health;
    public float MaxHealth;
    public float DamageTaken;
    private Animator animator;
    private void Start()
    {
        animator = GetComponent<Animator>();
        Health = MaxHealth;
    }
    private void Update()
    {
        testHealth();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("SwordBox"))
        {
            DamageTaken = collision.GetComponent<PlayerAttack>().GetDamage();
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
        if (Health < 0f)
        {
            Dead();
        }
    }
    void Dead()
    {
        Destroy(gameObject, 0.5f);
        animator.Play("dead");
    }
    void testHealth()
    {
        Health -= Time.deltaTime;
        if (Health < 0f)
        {
            Dead();
        }
    }
}
