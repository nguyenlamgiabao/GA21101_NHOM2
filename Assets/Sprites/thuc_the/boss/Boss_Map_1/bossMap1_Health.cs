using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bossMap1_Health : MonoBehaviour
{
    public float bossMap1Health = 600f;
    private void Update()
    {
        Dead();
    }
    void TakeDamage()
    {
        float damageTaken = FindObjectOfType<PlayerAttack>().GetDamage();
        bossMap1Health -= damageTaken;
    }
    void TakeFireBallDamage()
    {
        float FireBallDamageTaken = FindObjectOfType<fireBall>().GetDamage();
        bossMap1Health -= FireBallDamageTaken;
    }
    void Dead()
    {
        if (bossMap1Health <= 0f)
        {
            gameObject.SetActive(false);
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
}
