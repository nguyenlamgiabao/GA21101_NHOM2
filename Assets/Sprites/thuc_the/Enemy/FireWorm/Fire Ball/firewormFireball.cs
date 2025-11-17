using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class firewormFireball : MonoBehaviour
{
    public float Damage;
    public float LifeTime = 5f;
    Animator animator;
    Rigidbody2D rb;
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
            rb.velocity = Vector2.zero;
            Destroy(gameObject, 0.1f);
            animator.SetTrigger("Explosion");
        }
    }
}
