using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
    public float Health;

    private void Update()
    {
        Dead();
    }

    void Dead()
    {
        if (Health <= 0f)
        {
            Destroy(gameObject);
        }
    }
    void TakeDamage()
    {
        Health -= FindObjectOfType<PlayerAttack>().GetDamage();
    }
    void TakeFireBallDamage()
    {
        Health -= FindObjectOfType<fireBall>().GetDamage();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("SwordBox"))
        {
            TakeDamage();
        }
        else if (collision.gameObject.CompareTag("fireball"))
        {
            TakeFireBallDamage();
        }
    }
}
