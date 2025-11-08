using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fireBall : MonoBehaviour
{
    private Animator animator;
    public float LifeTime = 5f;
    Rigidbody2D rb;
    private void Start()
    {
        animator = GetComponent<Animator>();
        Destroy(gameObject, LifeTime);
        rb = GetComponent<Rigidbody2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("fireball"))
        {
            rb.velocity = Vector3.zero;
            animator.SetTrigger("explosion");
            LifeTime = 0.5f;
            Destroy(gameObject, LifeTime);
        }
    }
}
