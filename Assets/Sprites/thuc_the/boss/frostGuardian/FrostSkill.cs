using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrostSkill : MonoBehaviour
{
    public float Damage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().PlayerTakeDamage(Damage);
        }
    }
}
