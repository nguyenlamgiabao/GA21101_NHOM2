using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float Health;
    private Animator Animator;
    void Start()
    {
        Animator = GetComponent<Animator>();
    }

    void Update()
    {

    }
    void dead()
    {
        Animator.SetTrigger("Dead");
        Destroy(gameObject, 0.5f);
    }
    void ChangeHealth()
    {
        Animator.SetTrigger("takehit");
        if (Health < 0)
        {
            dead();
        }
    }
<<<<<<< HEAD
=======
    public float GetEnemyHealth()
    {
        return Health;
    }
>>>>>>> 6f3bdad299b93cdd6e1b8fe638baa7a0c980774a
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            float damageTaken = FindAnyObjectByType<PlayerAttack>().GetDamage();
            Health -= damageTaken;
            ChangeHealth();
        }
        if (collision.gameObject.CompareTag("fireball"))
        {
            float damageTaken = FindAnyObjectByType<fireBall>().GetDamage();
            Health -= damageTaken;
            ChangeHealth();
        }
    }
}
