using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConTrauLonAttackBox : MonoBehaviour
{
    public float AttackDamage = 100f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().PlayerTakeDamage(AttackDamage);
        }
    }
}
