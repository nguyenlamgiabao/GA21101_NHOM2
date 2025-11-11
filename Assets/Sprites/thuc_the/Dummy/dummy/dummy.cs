using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dummy : MonoBehaviour
{
    [SerializeField] private float Health = 1000f;
    float damageTaken;
    void TakeDamage()
    {
        if (FindObjectOfType<Player>() != null)
        {
            damageTaken =  FindObjectOfType<PlayerAttack>().GetDamage();
        }
        if (Health > 0)
        {
            Health -= damageTaken;
            Debug.Log("EnemyHealth -= " + damageTaken);
            Dead();
        }
       
    }
    void Dead()
    {
        if (Health <= 0)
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
    }
}
