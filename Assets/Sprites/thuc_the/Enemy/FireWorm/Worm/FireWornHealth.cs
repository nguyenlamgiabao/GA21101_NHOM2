using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireWornHealth : MonoBehaviour
{
    public float Health;
    public float DamageTaken;
    private Animator animator;
    private bool isDead = false;
    private void Start()
    {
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
    public void TakeDamage()
    {
        Health -= DamageTaken;
        if (Health < 0f )
        {
            Dead();
        }
    }
    public void Dead()
    {
        isDead = true;
        Destroy(gameObject, 0.3f);
        if (!isDead)
        {
            animator.Play("dead");
        }
    }
    public bool GetDeadStatus()
    {
        return isDead;
    }
}
