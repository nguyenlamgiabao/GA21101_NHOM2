using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyWhenTouchTrap : MonoBehaviour
{
    Animator animator;
    public string DeadAnimatorName;
    Rigidbody2D rb;

    [SerializeField] private int isTouchTrap = 0;
    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap"))
        {
            rb.linearVelocity = Vector2.zero;
            if (isTouchTrap == 0)
            {
                isTouchTrap = 1;
                animator.SetTrigger(DeadAnimatorName);
            }
            
            Destroy(gameObject, 0.5f);
        }
    }
}
