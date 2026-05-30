using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class firewormFireball : MonoBehaviour
{
    public float Damage;
    public float LifeTime = 5f;
    Animator animator;
    Rigidbody2D rb;

    private bool isPlayerAttackThis = false;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        Destroy(gameObject, LifeTime);
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().PlayerTakeDamage(Damage);
            rb.linearVelocity = Vector2.zero;
            Destroy(gameObject, 0.1f);
            animator.SetTrigger("Explosion");
        }
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            Vector2 reverseVel = -rb.linearVelocity.normalized * rb.linearVelocity.magnitude;

            // lực bật lại gâp 1.2 lần 
            reverseVel *= 1.2f; 

            rb.linearVelocity = reverseVel;
            isPlayerAttackThis = true;
        }
        if (collision.gameObject.CompareTag("Enemy") && isPlayerAttackThis)
        {
            Destroy(collision.gameObject, 0.1f);
            Destroy(gameObject, 0.1f);
            animator.SetTrigger("Explosion");
        }

    }
}
